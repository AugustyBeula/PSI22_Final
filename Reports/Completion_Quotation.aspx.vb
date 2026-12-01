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
Partial Class Reports_Completion_Quotation
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim dtEscalateReason As New DataTable
    Dim strcon As String = ConfigurationManager.AppSettings("sqlConnection")
    Dim strParam As String = ""
    Dim astrData As New ArrayList
    Dim astrSql As New ArrayList
    Dim astrNme As New ArrayList
    Dim ds As New DataSet
    Dim intQuoID As Integer
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If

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
            astrSql.Add("USP_00089_S_QuotationPlanCompletion")
            astrNme.Add("SelPI")
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
            If Not ds Is Nothing Then
                If ds.Tables.Count > 0 Then
                    gv_Completion.DataSource = ds.Tables("SelPI")
                    gv_Completion.DataBind()
                    Session("dtQuotComp") = ds.Tables("SelPI")
                End If
            End If
        Catch ex As Exception
        End Try
    End Sub
    Protected Sub gv_Completion_AfterPerformCallback(ByVal sender As Object, ByVal e As ASPxGridViewAfterPerformCallbackEventArgs) Handles gv_Completion.AfterPerformCallback
        Dim grid As ASPxGridView = CType(sender, ASPxGridView)
        If Not grid.JSProperties.ContainsKey("cpIsEditing") Then grid.JSProperties.Add("cpIsEditing", Nothing)
        grid.JSProperties("cpIsEditing") = grid.IsEditing
    End Sub
    Protected Sub gv_Completion_RowInserting(ByVal sender As Object, ByVal e As DevExpress.Web.Data.ASPxDataInsertingEventArgs) Handles gv_Completion.RowInserting
        Try
            Dim dtEscalateDate As ASPxDateEdit = TryCast(gv_Completion.FindEditFormTemplateControl("dtEscalateDate"), ASPxDateEdit)
            Dim cboClosureStatus As ASPxComboBox = TryCast(gv_Completion.FindEditFormTemplateControl("cboClosureStatus"), ASPxComboBox)
            Dim cboClosedBy As ASPxComboBox = TryCast(gv_Completion.FindEditFormTemplateControl("cboClosedBy"), ASPxComboBox)
            dbac.OpenDatabase()
            dbac.BeginDBTransaction()
            strParam = dbac.fn_concat("QuotationID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidQuotationID.Value, 1)
            strParam &= dbac.fn_concat("ClosureStatusID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, cboClosureStatus.SelectedItem.Value, 1)
            strParam &= dbac.fn_concat("ClosedBy", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, cboClosedBy.SelectedItem.Value, 1)
            strParam &= dbac.fn_concat("ClosedDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dtEscalateDate.Text, 0)
            '    strParam &= dbac.fn_concat("Created_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Session("Empid"), 0)
            Dim Res = dbac.fn_sp_ExecuteScalar("USP_00088_U_QuotationsCompletion", strParam)

            dbac.CommitDBTransaction()
            gv_Completion.CancelEdit()
            e.Cancel = True
            Gridfill()
        Catch ex As Exception
            dbac.RollbackDBTransaction()
        End Try
    End Sub
    Protected Sub gv_Completion_RowUpdating(ByVal sender As Object, ByVal e As DevExpress.Web.Data.ASPxDataUpdatingEventArgs) Handles gv_Completion.RowUpdating
        Try
            Dim str As String = e.Keys("QuotationID")
            Dim dtEscalateDate As ASPxDateEdit = TryCast(gv_Completion.FindEditFormTemplateControl("dtEscalateDate"), ASPxDateEdit)
            Dim cboClosureStatus As ASPxComboBox = TryCast(gv_Completion.FindEditFormTemplateControl("cboClosureStatus"), ASPxComboBox)
            Dim cboClosedBy As ASPxComboBox = TryCast(gv_Completion.FindEditFormTemplateControl("cboClosedBy"), ASPxComboBox)

            dbac.OpenDatabase()
            dbac.BeginDBTransaction()

            ' strParam = dbac.fn_concat("SaleEscalateID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, str, 1)
            strParam = dbac.fn_concat("QuotationID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidQuotationID.Value, 1)
            strParam &= dbac.fn_concat("ClosureStatusID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, cboClosureStatus.SelectedItem.Value, 1)
            strParam &= dbac.fn_concat("ClosedBy", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, cboClosedBy.SelectedItem.Value, 1)
            strParam &= dbac.fn_concat("ClosedDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dtEscalateDate.Text, 0)



            Dim Res = dbac.fn_sp_ExecuteScalar("USP_00088_U_QuotationsCompletion", strParam)


            dbac.CommitDBTransaction()
            gv_Completion.CancelEdit()
            e.Cancel = True
            Gridfill()

        Catch ex As Exception
            dbac.RollbackDBTransaction()
        End Try
    End Sub
    Protected Sub gv_Completion_RowDeleting(ByVal sender As Object, ByVal e As DevExpress.Web.Data.ASPxDataDeletingEventArgs) Handles gv_Completion.RowDeleting
        Try

            Dim strDBResult As String = ""

            dbac.OpenDatabase()
            dbac.BeginDBTransaction()

            strParam = ""


            strParam = dbac.fn_concat("QuotationID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidQuotationID.Value, 0)

            strDBResult = dbac.fn_sp_ExecuteScalar("USP_00093_D_QuotationCompletion", strParam)

            dbac.CommitDBTransaction()
            gv_Completion.CancelEdit()
            e.Cancel = True
            Gridfill()

        Catch ex As Exception
            dbac.RollbackDBTransaction()
        End Try
    End Sub
    Protected Sub cboClosureStatus_Init(ByVal sender As Object, ByVal e As EventArgs)
        Try
            Dim CboClosureStatus As ASPxComboBox = CType(sender, ASPxComboBox)
            Dim container As GridViewEditFormTemplateContainer = TryCast(CboClosureStatus.NamingContainer, GridViewEditFormTemplateContainer)
            If Not (container.Grid.IsNewRowEditing) Then
                CboClosureStatus.Value = (DataBinder.Eval(container.DataItem, "ClosureStatusID"))
                CboClosureStatus.Text = (DataBinder.Eval(container.DataItem, "ClosureStatus"))
            End If


            If (container.Grid.IsNewRowEditing) Then
                CboClosureStatus.DataSource = Session("CboClosureStatus")
                CboClosureStatus.TextField = "ClosureStatus"
                CboClosureStatus.ValueField = "ClosureStatusID"
                CboClosureStatus.DataBind()
                CboClosureStatus.SelectedIndex = -1
            Else
                CboClosureStatus.DataSource = Session("CboClosureStatus")
                CboClosureStatus.TextField = "ClosureStatus"
                CboClosureStatus.ValueField = "ClosureStatusID"
                CboClosureStatus.DataBind()
                CboClosureStatus.Value = (DataBinder.Eval(container.DataItem, "ClosureStatusID"))
                CboClosureStatus.Text = (DataBinder.Eval(container.DataItem, "ClosureStatus"))
            End If

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub gv_Completion_HtmlRowCreated(ByVal sender As Object, ByVal e As ASPxGridViewTableRowEventArgs) Handles gv_Completion.HtmlRowCreated

        Try
            Dim dtEscalateDate As ASPxDateEdit = TryCast(gv_Completion.FindEditFormTemplateControl("dtEscalateDate"), ASPxDateEdit)
            Dim CboClosureStatus As ASPxComboBox = TryCast(gv_Completion.FindEditFormTemplateControl("cboClosureStatus"), ASPxComboBox)
            Dim CboClosedBy As ASPxComboBox = TryCast(gv_Completion.FindEditFormTemplateControl("cboClosedBy"), ASPxComboBox)

            If Not gv_Completion.IsNewRowEditing Then
                StatusFill()
                ExecutiveFill()
            End If
        Catch ex As Exception
        End Try
    End Sub
    Protected Sub StatusFill()
        Try
            dtCompStatus()
            Dim dtcomp As New DataTable
            dtcomp = Session("CboClosureStatus")
            Dim ds As New DataSet
            Dim strparam = ""
            ds = dbac.fn_sp_DataSet("USP_00087_S_ClosureStatus", strparam)
            dtcomp = ds.Tables(0)
            dtcomp.AcceptChanges()
            Session("CboClosureStatus") = dtcomp
        Catch ex As Exception
        End Try
    End Sub
    Protected Sub dtCompStatus()
        Dim dtcomp As New DataTable
        dtcomp.Columns.Add("ClosureStatusID", GetType(Integer))
        dtcomp.Columns.Add("ClosureStatus", GetType(String))
        dtcomp.AcceptChanges()
        Session("CboClosureStatus") = dtcomp
    End Sub

    Protected Sub Date_Init(ByVal sender As Object, ByVal e As EventArgs)
        Dim dtEscalateDate As ASPxDateEdit = CType(sender, ASPxDateEdit)
        Dim container As GridViewEditFormTemplateContainer = TryCast(dtEscalateDate.NamingContainer, GridViewEditFormTemplateContainer)
        If container.Grid.IsNewRowEditing = False Then
            dtEscalateDate.Text = (DataBinder.Eval(container.DataItem, "ClosedDate"))
        End If

    End Sub
    Protected Sub ExecutiveFill()
        Try
            dtExecutives()
            Dim dtExe As New DataTable
            dtExe = Session("CboClosedBy")
            'If Session("isSupervisor") = True Then
            Dim ds As New DataSet
            Dim strparam = ""
            ds = dbac.fn_sp_DataSet("USP_00094_S_QuotationClosedBy", strparam)
            dtExe = ds.Tables(0)
            dtExe.AcceptChanges()
            Session("CboClosedBy") = dtExe
        Catch ex As Exception
        End Try
    End Sub
    Protected Sub dtExecutives()
        Dim dtContact As New DataTable

        dtContact.Columns.Add("ClosedByName", GetType(String))
        dtContact.Columns.Add("ClosedBy", GetType(Integer))
        dtContact.AcceptChanges()
        Session("CboClosedBy") = dtContact
    End Sub
    Protected Sub cboClosedBy_Init(ByVal sender As Object, ByVal e As EventArgs)
        Try
            Dim cboClosedBy As ASPxComboBox = CType(sender, ASPxComboBox)
            Dim container As GridViewEditFormTemplateContainer = TryCast(cboClosedBy.NamingContainer, GridViewEditFormTemplateContainer)
            If Not (container.Grid.IsNewRowEditing) Then
                cboClosedBy.Value = (DataBinder.Eval(container.DataItem, "ClosedBy"))
                cboClosedBy.Text = (DataBinder.Eval(container.DataItem, "ClosedByName"))
            End If


            If (container.Grid.IsNewRowEditing) Then
                cboClosedBy.DataSource = Session("CboClosedBy")
                cboClosedBy.TextField = "ClosedByName"
                cboClosedBy.ValueField = "ClosedBy"
                cboClosedBy.DataBind()
                cboClosedBy.SelectedIndex = -1
            Else
                cboClosedBy.DataSource = Session("CboClosedBy")
                cboClosedBy.TextField = "ClosedByName"
                cboClosedBy.ValueField = "ClosedBy"
                cboClosedBy.DataBind()
                cboClosedBy.Value = (DataBinder.Eval(container.DataItem, "ClosedBy"))
                cboClosedBy.Text = (DataBinder.Eval(container.DataItem, "ClosedByName"))
            End If
        Catch ex As Exception
        End Try
    End Sub
End Class
