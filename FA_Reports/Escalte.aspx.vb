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

Partial Class FA_Reports_Escalte
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim dtEscalateReason As New DataTable
    Dim strcon As String = ConfigurationManager.AppSettings("sqlConnection")
    Dim strParam As String = ""
    Dim astrData As New ArrayList
    Dim astrSql As New ArrayList
    Dim astrNme As New ArrayList
    Dim ds As New DataSet
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not Page.IsPostBack Then
            hidCurrdate.Value = dbac.fn_LocalDt(Session("timeoffset"))
            lblBillRef.Text = Request.QueryString("BillRef")
            lblName.Text = Request.QueryString("LedgerName")
            Gridfill()
        End If
    End Sub
    Protected Sub Gridfill()
        Try
            hidSaleID.Value = Request.QueryString("SaleID")
            strParam = dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidSaleID.Value, 0)
            astrData.Add(strParam)
            astrSql.Add("SP_10073_S_SalesEscalate")
            astrNme.Add("SelPI")
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)

            If Not ds Is Nothing Then
                If ds.Tables.Count > 0 Then
                    gv_Escalate.DataSource = ds.Tables("SelPI")
                    gv_Escalate.DataBind()
                    Session("dtSaleEscalate") = ds.Tables("SelPI")
                End If
            End If

        Catch ex As Exception

        End Try
    End Sub
    Protected Sub gv_Escalate_AfterPerformCallback(ByVal sender As Object, ByVal e As ASPxGridViewAfterPerformCallbackEventArgs) Handles gv_Escalate.AfterPerformCallback
        Dim grid As ASPxGridView = CType(sender, ASPxGridView)
        If Not grid.JSProperties.ContainsKey("cpIsEditing") Then grid.JSProperties.Add("cpIsEditing", Nothing)
        grid.JSProperties("cpIsEditing") = grid.IsEditing

    End Sub
    Protected Sub gv_Escalate_RowInserting(ByVal sender As Object, ByVal e As DevExpress.Web.Data.ASPxDataInsertingEventArgs) Handles gv_Escalate.RowInserting
        Try
            Dim dtEscalateDate As ASPxDateEdit = TryCast(gv_Escalate.FindEditFormTemplateControl("dtEscalateDate"), ASPxDateEdit)
            Dim cboEscalateReason As ASPxComboBox = TryCast(gv_Escalate.FindEditFormTemplateControl("cboEscalateReason"), ASPxComboBox)
            Dim cboEscalateTo As ASPxComboBox = TryCast(gv_Escalate.FindEditFormTemplateControl("cboEscalateTo"), ASPxComboBox)

            dbac.OpenDatabase()
            dbac.BeginDBTransaction()

            strParam = dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidSaleID.Value, 1)
            strParam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dtEscalateDate.Text, 1)
            strParam &= dbac.fn_concat("EscalateToID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, cboEscalateTo.SelectedItem.Value, 1)
            strParam &= dbac.fn_concat("EscalateReasonID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, cboEscalateReason.SelectedItem.Value, 1)
            strParam &= dbac.fn_concat("Created_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Session("Empid"), 0)
            Dim Res = dbac.fn_sp_ExecuteScalar("SP_10076_I_SaleEscalate", strParam)

            dbac.CommitDBTransaction()
            gv_Escalate.CancelEdit()
            e.Cancel = True
            Gridfill()
        Catch ex As Exception
            dbac.RollbackDBTransaction()
        End Try
    End Sub
    Protected Sub gv_Escalate_RowUpdating(ByVal sender As Object, ByVal e As DevExpress.Web.Data.ASPxDataUpdatingEventArgs) Handles gv_Escalate.RowUpdating
        Try
            Dim str As String = e.Keys("SaleEscalateID")
            Dim dtEscalateDate As ASPxDateEdit = TryCast(gv_Escalate.FindEditFormTemplateControl("dtEscalateDate"), ASPxDateEdit)
            Dim cboEscalateReason As ASPxComboBox = TryCast(gv_Escalate.FindEditFormTemplateControl("cboEscalateReason"), ASPxComboBox)
            Dim cboEscalateTo As ASPxComboBox = TryCast(gv_Escalate.FindEditFormTemplateControl("cboEscalateTo"), ASPxComboBox)

            dbac.OpenDatabase()
            dbac.BeginDBTransaction()

            strParam = dbac.fn_concat("SaleEscalateID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, str, 1)
            strParam &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidSaleID.Value, 1)
            strParam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dtEscalateDate.Text, 1)
            strParam &= dbac.fn_concat("EscalateToID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, cboEscalateTo.SelectedItem.Value, 1)
            strParam &= dbac.fn_concat("EscalateReasonID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, cboEscalateReason.SelectedItem.Value, 1)
            strParam &= dbac.fn_concat("Updated_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Session("Empid"), 0)
            Dim Res = dbac.fn_sp_ExecuteScalar("SP_10077_U_SaleEscalate", strParam)


            dbac.CommitDBTransaction()
            gv_Escalate.CancelEdit()
            e.Cancel = True
            Gridfill()

        Catch ex As Exception
            dbac.RollbackDBTransaction()
        End Try
    End Sub
    Protected Sub gv_Escalate_RowDeleting(ByVal sender As Object, ByVal e As DevExpress.Web.Data.ASPxDataDeletingEventArgs) Handles gv_Escalate.RowDeleting
        Try
            Dim del As String = e.Keys("SaleEscalateID")
            Dim strDBResult As String = ""

            dbac.OpenDatabase()
            dbac.BeginDBTransaction()

            strParam = ""
            strParam &= dbac.fn_concat("SaleEscalateID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, del, 0)
            strDBResult = dbac.fn_sp_ExecuteScalar("SP_20375_D_txSales_Escalate", strParam)

            dbac.CommitDBTransaction()
            gv_Escalate.CancelEdit()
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
    Protected Sub gv_Escalate_HtmlRowCreated(ByVal sender As Object, ByVal e As ASPxGridViewTableRowEventArgs) Handles gv_Escalate.HtmlRowCreated

        Try
            Dim dtEscalateDate As ASPxDateEdit = TryCast(gv_Escalate.FindEditFormTemplateControl("dtEscalateDate"), ASPxDateEdit)
            Dim cboEscalateReason As ASPxComboBox = TryCast(gv_Escalate.FindEditFormTemplateControl("cboEscalateReason"), ASPxComboBox)
            Dim cboEscalateTo As ASPxComboBox = TryCast(gv_Escalate.FindEditFormTemplateControl("cboEscalateTo"), ASPxComboBox)

            If Not gv_Escalate.IsNewRowEditing Then
                StatusFill()
                ExecutiveFill()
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
            ds = dbac.fn_sp_DataSet("SP_10075_S_SaleEscalateStatus", strparam)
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
    'Protected Sub upnlBillRef_Unload(sender As Object, e As EventArgs) Handles upnlBillRef.Unload
    '    RegisterUpdatePanel(DirectCast(sender, UpdatePanel))
    'End Sub
    'Private Sub RegisterUpdatePanel(updatePanel As UpdatePanel)
    '    Try
    '        Dim sType = GetType(ScriptManager)
    '        Dim mInfo = sType.GetMethod("System.Web.UI.IScriptManagerInternal.RegisterUpdatePanel", BindingFlags.NonPublic Or BindingFlags.Instance)
    '        If mInfo IsNot Nothing Then
    '            mInfo.Invoke(System.Web.UI.ScriptManager.GetCurrent(Page), New Object() {upnlBillRef})
    '        End If
    '    Catch ex As Exception


    '    End Try
    'End Sub
    'Protected Sub upnlLedgerName_Unload(sender As Object, e As EventArgs) Handles upnlLedgerName.Unload
    '    RegisterUpdatePanelLedger(DirectCast(sender, UpdatePanel))
    'End Sub
    'Private Sub RegisterUpdatePanelLedger(updatePanel As UpdatePanel)
    '    Try
    '        Dim sType = GetType(ScriptManager)
    '        Dim mInfo = sType.GetMethod("System.Web.UI.IScriptManagerInternal.RegisterUpdatePanel", BindingFlags.NonPublic Or BindingFlags.Instance)
    '        If mInfo IsNot Nothing Then
    '            mInfo.Invoke(System.Web.UI.ScriptManager.GetCurrent(Page), New Object() {upnlLedgerName})
    '        End If
    '    Catch ex As Exception


    '    End Try
    'End Sub
End Class
