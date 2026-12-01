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
Partial Class Reports_Quatation_FeedBack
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

        'hidQuotationID.Value = 217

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
            astrSql.Add("USP_00085_S_QuotationFeedBack")
            astrNme.Add("QuotationPI")
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)

            If Not ds Is Nothing Then
                If ds.Tables.Count > 0 Then
                    gv_FeedBack.DataSource = ds.Tables("QuotationPI")
                    gv_FeedBack.DataBind()
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    Protected Sub gv_FeedBack_AfterPerformCallback(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewAfterPerformCallbackEventArgs) Handles gv_FeedBack.AfterPerformCallback
        Dim grid As ASPxGridView = CType(sender, ASPxGridView)
        If grid.JSProperties.ContainsKey("cpIsEditing") Then grid.JSProperties.Add("cpIsEditing", Nothing)
        grid.JSProperties("cpIsEditing") = grid.IsEditing

    End Sub

    Protected Sub gv_FeedBack_RowInserting(ByVal sender As Object, ByVal e As DevExpress.Web.Data.ASPxDataInsertingEventArgs) Handles gv_FeedBack.RowInserting
        Try
            Dim dtDate As ASPxDateEdit = TryCast(gv_FeedBack.FindEditFormTemplateControl("dtDate"), ASPxDateEdit)
            Dim chkCheck As ASPxCheckBox = TryCast(gv_FeedBack.FindEditFormTemplateControl("chkCheck"), ASPxCheckBox)
            Dim cboFollowupStatus As ASPxComboBox = TryCast(gv_FeedBack.FindEditFormTemplateControl("cboFollowupStatus"), ASPxComboBox)
            Dim dtFollowUpDate As ASPxDateEdit = TryCast(gv_FeedBack.FindEditFormTemplateControl("dtFollowUpDate"), ASPxDateEdit)
            Dim cboContactedPerson As ASPxComboBox = TryCast(gv_FeedBack.FindEditFormTemplateControl("cboContactedPerson"), ASPxComboBox)
            Dim txtContactedPhone As ASPxTextBox = TryCast(gv_FeedBack.FindEditFormTemplateControl("txtContactedPhone"), ASPxTextBox)
            Dim txtFeedbackRemarks As ASPxMemo = TryCast(gv_FeedBack.FindEditFormTemplateControl("txtFeedbackRemarks"), ASPxMemo)
            Dim cboCustomerStatus As ASPxComboBox = TryCast(gv_FeedBack.FindEditFormTemplateControl("cboCustomerStatus"), ASPxComboBox)
            Dim txtCustomerFeedback As ASPxMemo = TryCast(gv_FeedBack.FindEditFormTemplateControl("txtCustomerFeedback"), ASPxMemo)
            Dim dtOrderExpectedDate As ASPxDateEdit = TryCast(gv_FeedBack.FindEditFormTemplateControl("dtOrderExpectedDate"), ASPxDateEdit)

            'Dim ContactPersonID As Integer
            'If cboContactedPerson.SelectedIndex = -1 Then
            '    ContactPersonID = 0
            'Else
            '    ContactPersonID = cboContactedPerson.SelectedItem.Value
            'End If

            'Dim CustomerStatusID As Integer
            'If cboCustomerStatus.SelectedIndex = -1 Then
            '    CustomerStatusID = 0
            'Else
            '    CustomerStatusID = cboCustomerStatus.SelectedItem.Value
            'End If

            dbac.OpenDatabase()
            dbac.BeginDBTransaction()

            strParam = ""
            strParam = dbac.fn_concat("QuotationID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidQuotationID.Value, 1)
            strParam &= dbac.fn_concat("FollowupStatusID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboFollowupStatus.SelectedItem.Value, 1)
            strParam &= dbac.fn_concat("FollowupDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dtDate.Text, 1)
            strParam &= dbac.fn_concat("Competitors", DBAccess.DBAccess.EnumDbtype.DbTypeBoolean, chkCheck.Checked, 1)
            strParam &= dbac.fn_concat("NextFollowupOn", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dtFollowUpDate.Text, 1)
            If cboContactedPerson.SelectedIndex = -1 Then
                strParam &= dbac.fn_concat("ContactPerson", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            Else
                strParam &= dbac.fn_concat("ContactPerson", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboContactedPerson.SelectedItem.Value, 1)
            End If
            strParam &= dbac.fn_concat("ContactedPhone", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, IIf(IsDBNull(txtContactedPhone.Text), "", txtContactedPhone.Text), 1)
            strParam &= dbac.fn_concat("FollowupRemarks", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, IIf(IsDBNull(txtFeedbackRemarks.Text), "", txtFeedbackRemarks.Text), 1)
            If cboCustomerStatus.SelectedIndex = -1 Then
                strParam &= dbac.fn_concat("CustomerStatusID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            Else
                strParam &= dbac.fn_concat("CustomerStatusID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboCustomerStatus.SelectedItem.Value, 1)
            End If
            strParam &= dbac.fn_concat("CustomerRemarks", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, IIf(IsDBNull(txtCustomerFeedback.Text), "", txtCustomerFeedback.Text), 1)
            strParam &= dbac.fn_concat("OrderExpectedDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dtOrderExpectedDate.Text, 1)

            strParam &= dbac.fn_concat("CreatedExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("Empid"), 0)
            Dim Res = dbac.fn_sp_ExecuteScalar("USP_00078_I_txQuotations_FeedBack", strParam)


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

            Dim str As String = e.Keys("QuotationFeedbackID")
            Dim dtDate As ASPxDateEdit = TryCast(gv_FeedBack.FindEditFormTemplateControl("dtDate"), ASPxDateEdit)
            Dim chkCheck As ASPxCheckBox = TryCast(gv_FeedBack.FindEditFormTemplateControl("chkCheck"), ASPxCheckBox)
            Dim cboFollowupStatus As ASPxComboBox = TryCast(gv_FeedBack.FindEditFormTemplateControl("cboFollowupStatus"), ASPxComboBox)
            Dim dtFollowUpDate As ASPxDateEdit = TryCast(gv_FeedBack.FindEditFormTemplateControl("dtFollowUpDate"), ASPxDateEdit)
            Dim cboContactedPerson As ASPxComboBox = TryCast(gv_FeedBack.FindEditFormTemplateControl("cboContactedPerson"), ASPxComboBox)
            Dim txtContactedPhone As ASPxTextBox = TryCast(gv_FeedBack.FindEditFormTemplateControl("txtContactedPhone"), ASPxTextBox)
            Dim txtFeedbackRemarks As ASPxMemo = TryCast(gv_FeedBack.FindEditFormTemplateControl("txtFeedbackRemarks"), ASPxMemo)
            Dim cboCustomerStatus As ASPxComboBox = TryCast(gv_FeedBack.FindEditFormTemplateControl("cboCustomerStatus"), ASPxComboBox)
            Dim txtCustomerFeedback As ASPxMemo = TryCast(gv_FeedBack.FindEditFormTemplateControl("txtCustomerFeedback"), ASPxMemo)
            Dim dtOrderExpectedDate As ASPxDateEdit = TryCast(gv_FeedBack.FindEditFormTemplateControl("dtOrderExpectedDate"), ASPxDateEdit)


            'Dim ContactPersonID As Integer
            'If cboContactedPerson.SelectedIndex = -1 Then
            '    ContactPersonID = ""
            'Else
            '    ContactPersonID = cboContactedPerson.SelectedItem.Value
            'End If

            'Dim CustomerStatusID As Integer
            'If cboCustomerStatus.SelectedIndex = -1 Then
            '    CustomerStatusID = 0
            'Else
            '    CustomerStatusID = cboCustomerStatus.SelectedItem.Value
            'End If

            Dim strDBResult As String = 0
            dbac.OpenDatabase()
            dbac.BeginDBTransaction()

            strParam = ""
            strParam = dbac.fn_concat("QuotationFeedbackID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, str, 1)
            strParam &= dbac.fn_concat("QuotationID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidQuotationID.Value, 1)
            strParam &= dbac.fn_concat("FollowupStatusID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboFollowupStatus.SelectedItem.Value, 1)
            strParam &= dbac.fn_concat("FollowupDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dtDate.Text, 1)
            strParam &= dbac.fn_concat("Competitors", DBAccess.DBAccess.EnumDbtype.DbTypeBoolean, chkCheck.Checked, 1)
            strParam &= dbac.fn_concat("NextFollowupOn", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dtFollowUpDate.Text, 1)
            If cboContactedPerson.SelectedIndex = -1 Then
                strParam &= dbac.fn_concat("ContactPerson", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            Else
                strParam &= dbac.fn_concat("ContactPerson", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboContactedPerson.SelectedItem.Value, 1)
            End If
            strParam &= dbac.fn_concat("ContactedPhone", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, IIf(IsDBNull(txtContactedPhone.Text), "", txtContactedPhone.Text), 1)
            strParam &= dbac.fn_concat("FollowupRemarks", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, IIf(IsDBNull(txtFeedbackRemarks.Text), "", txtFeedbackRemarks.Text), 1)
            If cboCustomerStatus.SelectedIndex = -1 Then
                strParam &= dbac.fn_concat("CustomerStatusID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            Else
                strParam &= dbac.fn_concat("CustomerStatusID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboCustomerStatus.SelectedItem.Value, 1)
            End If
            strParam &= dbac.fn_concat("CustomerRemarks", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, IIf(IsDBNull(txtCustomerFeedback.Text), "", txtCustomerFeedback.Text), 1)
            strParam &= dbac.fn_concat("OrderExpectedDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dtOrderExpectedDate.Text, 1)
            strParam &= dbac.fn_concat("UpdateExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("Empid"), 0)
            Dim Res = dbac.fn_sp_ExecuteScalar("USP_00079_U_txQuotations_FeedBack", strParam)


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
            Dim del As String = e.Keys("QuotationFeedbackID")
            Dim strDBResult As String = ""
            dbac.OpenDatabase()
            dbac.BeginDBTransaction()
            strParam = ""
            strParam = dbac.fn_concat("QuotationFeedbackID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, del, 0)
            strDBResult = dbac.fn_sp_ExecuteScalar("USP_00081_D_txQuotations_FeedBack", strParam)
            dbac.CommitDBTransaction()
            gv_FeedBack.CancelEdit()
            e.Cancel = True
            Gridfill()
        Catch ex As Exception
            dbac.RollbackDBTransaction()
        End Try
    End Sub
    Protected Sub cboFollowupStatus_Init(ByVal sender As Object, ByVal e As EventArgs)
        Try
            Dim cboFollowupStatus As ASPxComboBox = CType(sender, ASPxComboBox)
            Dim container As GridViewEditFormTemplateContainer = TryCast(cboFollowupStatus.NamingContainer, GridViewEditFormTemplateContainer)
            If (container.Grid.IsNewRowEditing) Then
                cboFollowupStatus.DataSource = Session("cboFollowupStatus")
                cboFollowupStatus.TextField = "FollowupStatus"
                cboFollowupStatus.ValueField = "FollowupStatusID"
                cboFollowupStatus.DataBind()
                cboFollowupStatus.SelectedIndex = -1
            Else
                cboFollowupStatus.DataSource = Session("cboFollowupStatus")
                cboFollowupStatus.TextField = "FollowupStatus"
                cboFollowupStatus.ValueField = "FollowupStatusID"
                cboFollowupStatus.DataBind()
                cboFollowupStatus.Value = (DataBinder.Eval(container.DataItem, "FollowupStatusID"))
                cboFollowupStatus.Text = (DataBinder.Eval(container.DataItem, "FollowupStatus"))
            End If
        Catch ex As Exception
        End Try
    End Sub
    Protected Sub cboCustomerStatus_Init(ByVal sender As Object, ByVal e As EventArgs)

        Try
            Dim cboCustomerStatus As ASPxComboBox = CType(sender, ASPxComboBox)
            Dim container As GridViewEditFormTemplateContainer = TryCast(cboCustomerStatus.NamingContainer, GridViewEditFormTemplateContainer)

            If (container.Grid.IsNewRowEditing) Then
                cboCustomerStatus.DataSource = Session("cboCustomerStatus")
                cboCustomerStatus.TextField = "CustomerStatus"
                cboCustomerStatus.ValueField = "CustomerStatusID"
                cboCustomerStatus.DataBind()
                cboCustomerStatus.SelectedIndex = -1
            Else
                cboCustomerStatus.DataSource = Session("cboCustomerStatus")
                cboCustomerStatus.TextField = "CustomerStatus"
                cboCustomerStatus.ValueField = "CustomerStatusID"
                cboCustomerStatus.DataBind()
                cboCustomerStatus.Value = (DataBinder.Eval(container.DataItem, "CustomerStatusID"))
                cboCustomerStatus.Text = (DataBinder.Eval(container.DataItem, "CustomerStatus"))
            End If
        Catch ex As Exception

        End Try

    End Sub
    Protected Sub chkCheck_Init(ByVal sender As Object, ByVal e As EventArgs)

        Try
            Dim chkCheck As ASPxCheckBox = CType(sender, ASPxCheckBox)
            Dim container As GridViewEditFormTemplateContainer = TryCast(chkCheck.NamingContainer, GridViewEditFormTemplateContainer)

            Dim chktext As String = ""

            If container.Grid.IsNewRowEditing = False Then
                chktext = (DataBinder.Eval(container.DataItem, "Competitors"))
            End If

            If chktext = "Yes" Then
                chkCheck.Checked = True
            ElseIf chktext = "No" Then
                chkCheck.Checked = False
            End If


        Catch ex As Exception

        End Try

    End Sub
    Protected Sub gv_FeedBack_HtmlRowCreated(ByVal sender As Object, ByVal e As ASPxGridViewTableRowEventArgs) Handles gv_FeedBack.HtmlRowCreated

        Try
            Dim cboFollowupStatus As ASPxComboBox = TryCast(gv_FeedBack.FindEditFormTemplateControl("cboFollowupStatus"), ASPxComboBox)
            Dim cboContactedPerson As ASPxComboBox = TryCast(gv_FeedBack.FindEditFormTemplateControl("cboContactedPerson"), ASPxComboBox)
            If Not gv_FeedBack.IsNewRowEditing Then
                CustomerStatusFill()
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
            dtStatus = Session("cboFollowupStatus")
            Dim ds As New DataSet
            Dim strparam = ""
            ds = dbac.fn_sp_DataSet("USP_00076_S_QuotationFollowStatus", strparam)
            dtStatus = ds.Tables(0)
            dtStatus.AcceptChanges()
            Session("cboFollowupStatus") = dtStatus

        Catch ex As Exception

        End Try
    End Sub
    Protected Sub CustomerStatusFill()
        Try
            dtCustomerStatusFeed()
            Dim dtCustomerStatus As New DataTable
            dtCustomerStatus = Session("cboCustomerStatus")

            Dim ds As New DataSet
            Dim strparam = ""
            ds = dbac.fn_sp_DataSet("USP_00077_S_CustomerStatus", strparam)
            dtCustomerStatus = ds.Tables(0)
            dtCustomerStatus.AcceptChanges()
            Session("cboCustomerStatus") = dtCustomerStatus

        Catch ex As Exception

        End Try
    End Sub
    Protected Sub dtStatusFeed()
        Dim dtStatus As New DataTable
        dtStatus.Columns.Add("FollowupStatusID", GetType(Integer))
        dtStatus.Columns.Add("FollowupStatus", GetType(String))
        dtStatus.AcceptChanges()
        Session("cboFollowupStatus") = dtStatus
    End Sub
    Protected Sub dtCustomerStatusFeed()

        Dim dtCustomerStatus As New DataTable
        dtCustomerStatus.Columns.Add("CustomerStatusID", GetType(Integer))
        dtCustomerStatus.Columns.Add("CustomerStatus", GetType(String))
        dtCustomerStatus.AcceptChanges()
        Session("cboCustomerStatus") = dtCustomerStatus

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
            strparam = dbac.fn_concat("QuotationID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Request.QueryString("QuotationID"), 0)
            'strparam = dbac.fn_concat("QuotationID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidQuotationID.Value, 0)
            ds = dbac.fn_sp_DataSet("USP_00075_S_ContactList", strparam)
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
            dtDate.Text = (DataBinder.Eval(container.DataItem, "FollowupDate"))
            dtDate.Style.Add("Width", "150")

            dtDate.Width = "150"
        End If

    End Sub
    Protected Sub dtFollowUpDate_Init(ByVal sender As Object, ByVal e As EventArgs)
        Dim dtFollowUpDate As ASPxDateEdit = CType(sender, ASPxDateEdit)
        Dim container As GridViewEditFormTemplateContainer = TryCast(dtFollowUpDate.NamingContainer, GridViewEditFormTemplateContainer)
        If container.Grid.IsNewRowEditing = False Then
            dtFollowUpDate.Text = (DataBinder.Eval(container.DataItem, "NextFollowupOn"))
        End If

    End Sub
    Protected Sub dtOrderExpectedDate_Init(ByVal sender As Object, ByVal e As EventArgs)
        Dim dtOrderExpectedDate As ASPxDateEdit = CType(sender, ASPxDateEdit)
        Dim container As GridViewEditFormTemplateContainer = TryCast(dtOrderExpectedDate.NamingContainer, GridViewEditFormTemplateContainer)
        If container.Grid.IsNewRowEditing = False Then
            dtOrderExpectedDate.Text = (DataBinder.Eval(container.DataItem, "OrderExpectedDate"))
        End If
    End Sub
    Protected Sub gv_FeedBack_InitNewRow(ByVal sender As Object, ByVal e As DevExpress.Web.Data.ASPxDataInitNewRowEventArgs) Handles gv_FeedBack.InitNewRow
        Try
            Dim gv_FeedBack As ASPxGridView
            gv_FeedBack = CType(sender, ASPxGridView)
            Dim dtDate As ASPxComboBox = gv_FeedBack.FindEditFormTemplateControl("dtDate")
            dtDate.Text = DateTime.Now.ToString("dd-MMM-yyyy")
            dtDate.Style.Add("Width", "150")

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub gv_FeedBack_HtmlRowPrepared(ByVal sender As Object, ByVal e As ASPxGridViewTableRowEventArgs) Handles gv_FeedBack.HtmlRowPrepared
        Try
            If e.RowType = GridViewRowType.Data Then
                e.Row.ToolTip = e.GetValue("FollowupRemarks")
            End If
        Catch ex As Exception

        End Try
    End Sub

End Class
