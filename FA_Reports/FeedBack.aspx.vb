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

Partial Class FA_Reports_FeedBack
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim dtFeedBack As New DataTable
    Dim strcon As String = ConfigurationManager.AppSettings("sqlConnection")
    Dim strParam As String = ""
    Dim astrData As New ArrayList
    Dim astrSql As New ArrayList
    Dim astrNme As New ArrayList
    Dim ds As New DataSet
    Dim conStr As String = ConfigurationManager.AppSettings("ConnectionInfo").ToString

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
            astrSql.Add("SP_10073_S_SalesFeedBack")
            astrNme.Add("SelPI")
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)

            If Not ds Is Nothing Then
                If ds.Tables.Count > 0 Then
                    gv_FeedBack.DataSource = ds.Tables("SelPI")
                    gv_FeedBack.DataBind()
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    Protected Sub gv_FeedBack_AfterPerformCallback(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewAfterPerformCallbackEventArgs) Handles gv_FeedBack.AfterPerformCallback
        Dim grid As ASPxGridView = CType(sender, ASPxGridView)
        If Not grid.JSProperties.ContainsKey("cpIsEditing") Then grid.JSProperties.Add("cpIsEditing", Nothing)
        grid.JSProperties("cpIsEditing") = grid.IsEditing

    End Sub
    Protected Sub gv_FeedBack_RowInserting(ByVal sender As Object, ByVal e As DevExpress.Web.Data.ASPxDataInsertingEventArgs) Handles gv_FeedBack.RowInserting
        Try
            Dim dtDate As ASPxDateEdit = TryCast(gv_FeedBack.FindEditFormTemplateControl("dtDate"), ASPxDateEdit)
            Dim cboStatus As ASPxComboBox = TryCast(gv_FeedBack.FindEditFormTemplateControl("cboStatus"), ASPxComboBox)
            Dim dtFollowUpDate As ASPxDateEdit = TryCast(gv_FeedBack.FindEditFormTemplateControl("dtFollowUpDate"), ASPxDateEdit)
            Dim cboContactedPerson As ASPxComboBox = TryCast(gv_FeedBack.FindEditFormTemplateControl("cboContactedPerson"), ASPxComboBox)
            Dim txtContactedPhone As ASPxTextBox = TryCast(gv_FeedBack.FindEditFormTemplateControl("txtContactedPhone"), ASPxTextBox)
            Dim txtRemarks As ASPxMemo = TryCast(gv_FeedBack.FindEditFormTemplateControl("txtRemarks"), ASPxMemo)

            Dim ContactPersonID As Integer
            If cboContactedPerson.SelectedIndex = -1 Then
                ContactPersonID = 0
            Else
                ContactPersonID = cboContactedPerson.SelectedItem.Value
            End If

            dbac.OpenDatabase()
            dbac.BeginDBTransaction()

            strParam = ""
            strParam = dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidSaleID.Value, 1)
            strParam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dtDate.Text, 1)
            strParam &= dbac.fn_concat("CollectionStatusID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, cboStatus.SelectedItem.Value, 1)
            strParam &= dbac.fn_concat("NextFollowupOn", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dtFollowUpDate.Text, 1)
            strParam &= dbac.fn_concat("ContactPersonID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, ContactPersonID, 1)
            strParam &= dbac.fn_concat("ContactedPhone", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, IIf(IsDBNull(txtContactedPhone.Text), "", txtContactedPhone.Text), 1)
            strParam &= dbac.fn_concat("Remarks", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, IIf(IsDBNull(txtRemarks.Text), "", txtRemarks.Text), 1)
            strParam &= dbac.fn_concat("CreatedExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Session("Empid"), 0)
            Dim Res = dbac.fn_sp_ExecuteScalar("SP_20372_I_txSales_SalesFeedBack", strParam)
            dbac.CommitDBTransaction()
            gv_FeedBack.CancelEdit()
            e.Cancel = True
            Gridfill()
        Catch ex As Exception
            dbac.RollbackDBTransaction()
        End Try
    End Sub
    Protected Sub gv_FeedBack_RowUpdating(ByVal sender As Object, ByVal e As DevExpress.Web.Data.ASPxDataUpdatingEventArgs) Handles gv_FeedBack.RowUpdating
        Try

            Dim str As String = e.Keys("SaleFeedbackID")
            Dim dtDate As ASPxDateEdit = TryCast(gv_FeedBack.FindEditFormTemplateControl("dtDate"), ASPxDateEdit)
            Dim cboStatus As ASPxComboBox = TryCast(gv_FeedBack.FindEditFormTemplateControl("cboStatus"), ASPxComboBox)
            Dim dtFollowUpDate As ASPxDateEdit = TryCast(gv_FeedBack.FindEditFormTemplateControl("dtFollowUpDate"), ASPxDateEdit)
            Dim cboContactedPerson As ASPxComboBox = TryCast(gv_FeedBack.FindEditFormTemplateControl("cboContactedPerson"), ASPxComboBox)
            Dim txtContactedPhone As ASPxTextBox = TryCast(gv_FeedBack.FindEditFormTemplateControl("txtContactedPhone"), ASPxTextBox)
            Dim txtRemarks As ASPxMemo = TryCast(gv_FeedBack.FindEditFormTemplateControl("txtRemarks"), ASPxMemo)


            Dim ContactPersonID As Integer
            If cboContactedPerson.SelectedIndex = -1 Then
                ContactPersonID = 0
            Else
                ContactPersonID = cboContactedPerson.SelectedItem.Value
            End If

            Dim strDBResult As String = ""
            dbac.OpenDatabase()
            dbac.BeginDBTransaction()

            strParam = ""
            strParam = dbac.fn_concat("SaleFeedbackID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, str, 1)
            strParam &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidSaleID.Value, 1)
            strParam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dtDate.Text, 1)
            strParam &= dbac.fn_concat("CollectionStatusID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, cboStatus.SelectedItem.Value, 1)
            strParam &= dbac.fn_concat("NextFollowupOn", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dtFollowUpDate.Text, 1)
            strParam &= dbac.fn_concat("ContactPersonID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, ContactPersonID, 1)
            strParam &= dbac.fn_concat("ContactedPhone", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, IIf(IsDBNull(txtContactedPhone.Text), "", txtContactedPhone.Text), 1)
            strParam &= dbac.fn_concat("Remarks", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, IIf(IsDBNull(txtRemarks.Text), "", txtRemarks.Text), 1)
            strParam &= dbac.fn_concat("ContactPersonID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Session("Empid"), 0)
            Dim Res = dbac.fn_sp_ExecuteScalar("SP_20373_U_txSales_Feedback", strParam)

            dbac.CommitDBTransaction()
            gv_FeedBack.CancelEdit()
            e.Cancel = True
            Gridfill()
        Catch ex As Exception
            dbac.RollbackDBTransaction()
        End Try
    End Sub
    Protected Sub gv_FeedBack_RowDeleting(ByVal sender As Object, ByVal e As DevExpress.Web.Data.ASPxDataDeletingEventArgs) Handles gv_FeedBack.RowDeleting
        Try
            Dim delstr As String = ""
            Dim del As String = e.Keys("SaleFeedbackID")
            Dim strDBResult As String = ""
            dbac.OpenDatabase()
            dbac.BeginDBTransaction()
            strParam = ""
            strParam = dbac.fn_concat("SaleFeedbackID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, del, 0)
            strDBResult = dbac.fn_sp_ExecuteScalar("SP_20374_D_txSales_FeedBack", strParam)
            dbac.CommitDBTransaction()
            gv_FeedBack.CancelEdit()
            e.Cancel = True
            Gridfill()
        Catch ex As Exception
            dbac.RollbackDBTransaction()
        End Try
    End Sub
    Protected Sub cboStatus_Init(ByVal sender As Object, ByVal e As EventArgs)
        Try
            Dim cboStatus As ASPxComboBox = CType(sender, ASPxComboBox)
            Dim container As GridViewEditFormTemplateContainer = TryCast(cboStatus.NamingContainer, GridViewEditFormTemplateContainer)
            If (container.Grid.IsNewRowEditing) Then
                cboStatus.DataSource = Session("cboStatus")
                cboStatus.TextField = "Status"
                cboStatus.ValueField = "CollectionStatusID"
                cboStatus.DataBind()
                cboStatus.SelectedIndex = -1
            Else
                cboStatus.DataSource = Session("cboStatus")
                cboStatus.TextField = "Status"
                cboStatus.ValueField = "CollectionStatusID"
                cboStatus.DataBind()
                cboStatus.Value = (DataBinder.Eval(container.DataItem, "CollectionStatusID"))
                cboStatus.Text = (DataBinder.Eval(container.DataItem, "Status"))
            End If
        Catch ex As Exception
        End Try
    End Sub
    Protected Sub gv_FeedBack_HtmlRowCreated(ByVal sender As Object, ByVal e As ASPxGridViewTableRowEventArgs) Handles gv_FeedBack.HtmlRowCreated

        Try
            Dim cboStatus As ASPxComboBox = TryCast(gv_FeedBack.FindEditFormTemplateControl("cboStatus"), ASPxComboBox)
            Dim cboContactedPerson As ASPxComboBox = TryCast(gv_FeedBack.FindEditFormTemplateControl("cboContactedPerson"), ASPxComboBox)
            If Not gv_FeedBack.IsNewRowEditing Then

                StatusFill()
                ContactFill()
            End If
        Catch ex As Exception
        End Try
    End Sub
    Protected Sub StatusFill()
        Try
            dtStatusFeed()
            Dim dtStatus As New DataTable
            dtStatus = Session("cboStatus")
            Dim ds As New DataSet
            Dim strparam = ""
            ds = dbac.fn_sp_DataSet("SP_10072_S_SaleFeedbackStatus", strparam)
            dtStatus = ds.Tables(0)
            dtStatus.AcceptChanges()
            Session("cboStatus") = dtStatus

        Catch ex As Exception

        End Try
    End Sub
    Protected Sub dtStatusFeed()
        Dim dtStatus As New DataTable
        dtStatus.Columns.Add("CollectionStatusID", GetType(Integer))
        dtStatus.Columns.Add("Status", GetType(String))
        dtStatus.AcceptChanges()
        Session("cboStatus") = dtStatus
    End Sub
    Protected Sub cboContactedPerson_Init(ByVal sender As Object, ByVal e As EventArgs)

        Try
            Dim cboContactedPerson As ASPxComboBox = CType(sender, ASPxComboBox)
            Dim container As GridViewEditFormTemplateContainer = TryCast(cboContactedPerson.NamingContainer, GridViewEditFormTemplateContainer)
            If (container.Grid.IsNewRowEditing) Then
                cboContactedPerson.DataSource = Session("cboContact")
                cboContactedPerson.TextField = "ContactedPerson"
                cboContactedPerson.ValueField = "ContactedPersonID"
                cboContactedPerson.DataBind()
                cboContactedPerson.SelectedIndex = -1
            Else
                cboContactedPerson.DataSource = Session("cboContact")
                cboContactedPerson.TextField = "ContactedPerson"
                cboContactedPerson.ValueField = "ContactedPersonID"
                cboContactedPerson.DataBind()
                cboContactedPerson.Value = (DataBinder.Eval(container.DataItem, "ContactedPersonID"))
                cboContactedPerson.Text = (DataBinder.Eval(container.DataItem, "ContactedPerson"))
            End If
        Catch ex As Exception
        End Try
    End Sub
    Protected Sub dtContactPerson()
        Dim dtContact As New DataTable
        dtContact.Columns.Add("ContactedPersonID", GetType(Integer))
        dtContact.Columns.Add("ContactedPerson", GetType(String))
        dtContact.AcceptChanges()
        Session("cboContact") = dtContact
    End Sub
    Protected Sub ContactFill()
        Try
            dtContactPerson()
            Dim dtContact As New DataTable
            dtContact = Session("cboContact")
            'If Session("isSupervisor") = True Then
            Dim ds As New DataSet
            Dim strparam = ""
            strparam = dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Request.QueryString("SaleID"), 0)
            ds = dbac.fn_sp_DataSet("SP_10073_S_Contact", strparam)
            dtContact = ds.Tables(0)
            dtContact.AcceptChanges()
            Session("cboContact") = dtContact

        Catch ex As Exception

        End Try
    End Sub
    Protected Sub Date_Init(ByVal sender As Object, ByVal e As EventArgs)
        Dim dtDate As ASPxDateEdit = CType(sender, ASPxDateEdit)
        Dim container As GridViewEditFormTemplateContainer = TryCast(dtDate.NamingContainer, GridViewEditFormTemplateContainer)
        If container.Grid.IsNewRowEditing = False Then
            dtDate.Text = (DataBinder.Eval(container.DataItem, "Date"))
        End If

    End Sub
    Protected Sub dtFollowUpDate_Init(ByVal sender As Object, ByVal e As EventArgs)
        Dim dtFollowUpDate As ASPxDateEdit = CType(sender, ASPxDateEdit)
        Dim container As GridViewEditFormTemplateContainer = TryCast(dtFollowUpDate.NamingContainer, GridViewEditFormTemplateContainer)
        If container.Grid.IsNewRowEditing = False Then
            dtFollowUpDate.Text = (DataBinder.Eval(container.DataItem, "NextFollowupOn"))
        End If

    End Sub
    Protected Sub gv_FeedBack_InitNewRow(ByVal sender As Object, ByVal e As DevExpress.Web.Data.ASPxDataInitNewRowEventArgs) Handles gv_FeedBack.InitNewRow
        Try
            Dim gv_FeedBack As ASPxGridView
            gv_FeedBack = CType(sender, ASPxGridView)
            Dim dtDate As ASPxComboBox = gv_FeedBack.FindEditFormTemplateControl("dtDate")
            dtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy")

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub gv_FeedBack_HtmlRowPrepared(ByVal sender As Object, ByVal e As ASPxGridViewTableRowEventArgs) Handles gv_FeedBack.HtmlRowPrepared
        Try
            If e.RowType = GridViewRowType.Data Then
                e.Row.ToolTip = e.GetValue("Remarks")
            End If
        Catch ex As Exception

        End Try
    End Sub
End Class
