Imports DevExpress.Web
Imports System.Data

Partial Class Reports_SaleOrderReview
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
            hidSaleOrderID.Value = Request.QueryString("SaleOrderID")
            hidProcessExecutiveID.Value = Request.QueryString("ProcessExecutiveID")
            Session("SaleOrderIDSOReview") = hidSaleOrderID.Value
            strParam = dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidSaleOrderID.Value, 0)
            astrData.Add(strParam)
            astrSql.Add("SP_S_SaleOrderReview")
            astrNme.Add("SelPI")
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)

            If Not ds Is Nothing Then
                If ds.Tables.Count > 0 Then
                    gv_Review.DataSource = ds.Tables("SelPI")
                    gv_Review.DataBind()
                    Session("dtSaleOrderReview") = ds.Tables("SelPI")
                End If
            End If

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub cboExecutive_Init(ByVal sender As Object, ByVal e As EventArgs)
        Try
            Dim cboEscalateTo As ASPxComboBox = CType(sender, ASPxComboBox)
            Dim container As GridViewEditFormTemplateContainer = TryCast(cboEscalateTo.NamingContainer, GridViewEditFormTemplateContainer)
            If Not (container.Grid.IsNewRowEditing) Then
                If (DataBinder.Eval(container.DataItem, "EscalateToID")) <> 0 Then
                    cboEscalateTo.Value = (DataBinder.Eval(container.DataItem, "EscalateToID"))
                    cboEscalateTo.Text = (DataBinder.Eval(container.DataItem, "EscalateTo"))
                End If
            End If

            cboEscalateTo.ClientInstanceName = "CIcboEscalatedTo"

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
                If (DataBinder.Eval(container.DataItem, "EscalateToID")) <> 0 Then
                    cboEscalateTo.Value = (DataBinder.Eval(container.DataItem, "EscalateToID"))
                    cboEscalateTo.Text = (DataBinder.Eval(container.DataItem, "EscalateTo"))
                End If
                End If

        Catch ex As Exception

        End Try
    End Sub
    Protected Sub cboEscalateReason_Init(ByVal sender As Object, ByVal e As EventArgs)
        Try
            Dim cboEscalateReason As ASPxComboBox = CType(sender, ASPxComboBox)
            Dim container As GridViewEditFormTemplateContainer = TryCast(cboEscalateReason.NamingContainer, GridViewEditFormTemplateContainer)

            If Not (container.Grid.IsNewRowEditing) Then
                If (DataBinder.Eval(container.DataItem, "EscalateReasonID")) <> 0 Then
                    cboEscalateReason.Value = (DataBinder.Eval(container.DataItem, "EscalateReasonID"))
                    cboEscalateReason.Text = (DataBinder.Eval(container.DataItem, "EscalateReason"))
                End If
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
                If (DataBinder.Eval(container.DataItem, "EscalateReasonID")) <> 0 Then
                    cboEscalateReason.Value = (DataBinder.Eval(container.DataItem, "EscalateReasonID"))
                    cboEscalateReason.Text = (DataBinder.Eval(container.DataItem, "EscalateReason"))
                End If
            End If

        Catch ex As Exception
        End Try
    End Sub

    Protected Sub Date_Init(ByVal sender As Object, ByVal e As EventArgs)
        Dim dtEscalateDate As ASPxDateEdit = CType(sender, ASPxDateEdit)
        Dim container As GridViewEditFormTemplateContainer = TryCast(dtEscalateDate.NamingContainer, GridViewEditFormTemplateContainer)
        If container.Grid.IsNewRowEditing = False Then
            dtEscalateDate.Text = (DataBinder.Eval(container.DataItem, "NextReviewDate"))
        End If

    End Sub

    Protected Sub chkEscalate_Init(ByVal sender As Object, ByVal e As EventArgs)
        Dim chkEscalate As ASPxCheckBox = CType(sender, ASPxCheckBox)
        Dim container As GridViewEditFormTemplateContainer = TryCast(chkEscalate.NamingContainer, GridViewEditFormTemplateContainer)
        If container.Grid.IsNewRowEditing = False Then
            chkEscalate.Checked = (DataBinder.Eval(container.DataItem, "IsEscalate"))
        End If

    End Sub


    Protected Sub cboStatus_Init(ByVal sender As Object, ByVal e As EventArgs)
        Try

            Dim cboStatus As ASPxComboBox = CType(sender, ASPxComboBox)
            Dim container As GridViewEditFormTemplateContainer = TryCast(cboStatus.NamingContainer, GridViewEditFormTemplateContainer)
            If Not (container.Grid.IsNewRowEditing) Then
                cboStatus.Value = (DataBinder.Eval(container.DataItem, "StatusID"))
                cboStatus.Text = (DataBinder.Eval(container.DataItem, "Status"))
            End If


            If (container.Grid.IsNewRowEditing) Then
                cboStatus.DataSource = Session("cboReviewStatus")
                cboStatus.TextField = "Status"
                cboStatus.ValueField = "StatusID"
                cboStatus.DataBind()
                cboStatus.SelectedIndex = -1
            Else
                cboStatus.DataSource = Session("cboReviewStatus")
                cboStatus.TextField = "Status"
                cboStatus.ValueField = "StatusID"
                cboStatus.DataBind()
                cboStatus.Value = (DataBinder.Eval(container.DataItem, "StatusID"))
                cboStatus.Text = (DataBinder.Eval(container.DataItem, "Status"))
            End If

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub MemoRemarks_Init(ByVal sender As Object, ByVal e As EventArgs)
        Try
            Dim txtRemarks As ASPxMemo = CType(sender, ASPxMemo)
            Dim container As GridViewEditFormTemplateContainer = TryCast(txtRemarks.NamingContainer, GridViewEditFormTemplateContainer)

            If Not (container.Grid.IsNewRowEditing) Then
                txtRemarks.Text = (DataBinder.Eval(container.DataItem, "Remarks"))
            End If

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub gv_Review_AfterPerformCallback(sender As Object, e As ASPxGridViewAfterPerformCallbackEventArgs) Handles gv_Review.AfterPerformCallback
        Dim grid As ASPxGridView = CType(sender, ASPxGridView)
        If Not grid.JSProperties.ContainsKey("cpIsEditing") Then grid.JSProperties.Add("cpIsEditing", Nothing)
        grid.JSProperties("cpIsEditing") = grid.IsEditing


        
    End Sub

    Protected Sub gv_Review_CustomJSProperties(sender As Object, e As ASPxGridViewClientJSPropertiesEventArgs) Handles gv_Review.CustomJSProperties

    End Sub


    Protected Sub gv_Review_HtmlRowCreated(sender As Object, e As ASPxGridViewTableRowEventArgs) Handles gv_Review.HtmlRowCreated
        If Not gv_Review.IsNewRowEditing Then
            ReasonFill()
            ExecutiveFill()
            StatusFill()
        End If



    End Sub

    Protected Sub ReasonFill()
        Try
            dtEscalateSales()
            Dim dtEscalate As New DataTable
            dtEscalate = Session("cboEscalateReason")
            Dim ds As New DataSet
            Dim strparam = ""
            ds = dbac.fn_sp_DataSet("SP_S_SaleOrderReviewReason", strparam)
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

    Protected Sub StatusFill()
        Try
            dtReviewStatus()
            Dim dtStatus As New DataTable
            dtStatus = Session("cboReviewStatus")
            Dim ds As New DataSet
            Dim strparam = ""
            ds = dbac.fn_sp_DataSet("SP_S_mSaleOrderReviewStatus", strparam)
            dtStatus = ds.Tables(0)
            dtStatus.AcceptChanges()
            Session("cboReviewStatus") = dtStatus

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub dtReviewStatus()
        Dim dtEscalate As New DataTable
        dtEscalate.Columns.Add("StatusID", GetType(Integer))
        dtEscalate.Columns.Add("Status", GetType(String))
        dtEscalate.AcceptChanges()
        Session("cboReviewStatus") = dtEscalate
    End Sub

    Protected Sub gv_Review_HtmlRowPrepared(sender As Object, e As ASPxGridViewTableRowEventArgs) Handles gv_Review.HtmlRowPrepared
        chkEscalate_Checkchanged(sender, e)
    End Sub

    Protected Sub gv_Review_RowDeleting(sender As Object, e As Data.ASPxDataDeletingEventArgs) Handles gv_Review.RowDeleting
        Try
            Dim del As String = e.Keys("SaleOrderReviewID")
            Dim strDBResult As String = ""

            dbac.OpenDatabase()
            dbac.BeginDBTransaction()

            strParam = ""
            strParam &= dbac.fn_concat("SaleOrderReviewID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, del, 0)
            strDBResult = dbac.fn_sp_ExecuteScalar("SP_D_SaleOrderReview", strParam)

            dbac.CommitDBTransaction()
            gv_Review.CancelEdit()
            e.Cancel = True
            Gridfill()

        Catch ex As Exception
            dbac.RollbackDBTransaction()
        End Try
    End Sub

    Protected Sub gv_Review_RowInserting(sender As Object, e As Data.ASPxDataInsertingEventArgs) Handles gv_Review.RowInserting
        Try
            Dim dtEscalateDate As ASPxDateEdit = TryCast(gv_Review.FindEditFormTemplateControl("dtEscalateDate"), ASPxDateEdit)
            Dim cboEscalateReason As ASPxComboBox = TryCast(gv_Review.FindEditFormTemplateControl("cboEscalateReason"), ASPxComboBox)
            Dim cboEscalateTo As ASPxComboBox = TryCast(gv_Review.FindEditFormTemplateControl("cboEscalateTo"), ASPxComboBox)
            Dim cboStatus As ASPxComboBox = TryCast(gv_Review.FindEditFormTemplateControl("cboStatus"), ASPxComboBox)
            Dim txtRemarks As ASPxMemo = TryCast(gv_Review.FindEditFormTemplateControl("Remarks"), ASPxMemo)
            Dim chkEscalate As ASPxCheckBox = TryCast(gv_Review.FindEditFormTemplateControl("chkEscalate"), ASPxCheckBox)

            Dim intEscalate As Integer

            If chkEscalate.Checked Then
                intEscalate = 1
            Else
                intEscalate = 0
            End If

            dbac.OpenDatabase()
            dbac.BeginDBTransaction()

            strParam = dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidSaleOrderID.Value, 1)
            strParam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dtEscalateDate.Text, 1)
            strParam &= dbac.fn_concat("StatusID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboStatus.Value, 1)
            strParam &= dbac.fn_concat("Remarks", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtRemarks.Text, 1)
            strParam &= dbac.fn_concat("IsEscalate", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intEscalate, 1)

            If IsNothing(cboEscalateTo.Value) Then
                strParam &= dbac.fn_concat("EscalateToID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
            Else
                strParam &= dbac.fn_concat("EscalateToID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, cboEscalateTo.Value, 1)
            End If


            If IsNothing(cboEscalateReason.Value) Then
                strParam &= dbac.fn_concat("EscalateReasonID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
            Else
                strParam &= dbac.fn_concat("EscalateReasonID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, cboEscalateReason.Value, 1)
            End If

            strParam &= dbac.fn_concat("ReviewExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidProcessExecutiveID.Value, 1)
            strParam &= dbac.fn_concat("Created_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Session("Empid"), 0)
            Dim Res = dbac.fn_sp_ExecuteScalar("SP_I_SaleOrderReview", strParam)

            dbac.CommitDBTransaction()
            gv_Review.CancelEdit()
            e.Cancel = True
            Gridfill()
        Catch ex As Exception
            dbac.RollbackDBTransaction()
        End Try
    End Sub

    Protected Sub gv_Review_RowUpdating(sender As Object, e As Data.ASPxDataUpdatingEventArgs) Handles gv_Review.RowUpdating
        Try
            Dim str As String = e.Keys("SaleOrderReviewID")
            Dim dtEscalateDate As ASPxDateEdit = TryCast(gv_Review.FindEditFormTemplateControl("dtEscalateDate"), ASPxDateEdit)
            Dim cboEscalateReason As ASPxComboBox = TryCast(gv_Review.FindEditFormTemplateControl("cboEscalateReason"), ASPxComboBox)
            Dim cboEscalateTo As ASPxComboBox = TryCast(gv_Review.FindEditFormTemplateControl("cboEscalateTo"), ASPxComboBox)
            Dim cboStatus As ASPxComboBox = TryCast(gv_Review.FindEditFormTemplateControl("cboStatus"), ASPxComboBox)
            Dim txtRemarks As ASPxMemo = TryCast(gv_Review.FindEditFormTemplateControl("Remarks"), ASPxMemo)
            Dim chkEscalate As ASPxCheckBox = TryCast(gv_Review.FindEditFormTemplateControl("chkEscalate"), ASPxCheckBox)

            Dim intEscalate As Integer

            If chkEscalate.Checked Then
                intEscalate = 1
            Else
                intEscalate = 0
            End If

            dbac.OpenDatabase()
            dbac.BeginDBTransaction()
            strParam = dbac.fn_concat("SaleOrderReviewID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, str, 1)
            strParam &= dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidSaleOrderID.Value, 1)
            strParam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dtEscalateDate.Text, 1)
            strParam &= dbac.fn_concat("StatusID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboStatus.Value, 1)
            strParam &= dbac.fn_concat("Remarks", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtRemarks.Text, 1)
            strParam &= dbac.fn_concat("IsEscalate", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intEscalate, 1)

            If IsNothing(cboEscalateTo.Value) Then
                strParam &= dbac.fn_concat("EscalateToID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
            Else
                strParam &= dbac.fn_concat("EscalateToID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, cboEscalateTo.Value, 1)
            End If


            If IsNothing(cboEscalateReason.Value) Then
                strParam &= dbac.fn_concat("EscalateReasonID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
            Else
                strParam &= dbac.fn_concat("EscalateReasonID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, cboEscalateReason.Value, 1)
            End If

         
            strParam &= dbac.fn_concat("ReviewExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidProcessExecutiveID.Value, 1)
            strParam &= dbac.fn_concat("Updated_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Session("Empid"), 0)
            Dim Res = dbac.fn_sp_ExecuteScalar("SP_U_SaleOrderReview", strParam)

            dbac.CommitDBTransaction()
            gv_Review.CancelEdit()
            e.Cancel = True
            Gridfill()

        Catch ex As Exception
            dbac.RollbackDBTransaction()
        End Try
    End Sub

    Protected Sub chkEscalate_Checkchanged(ByVal sender As Object, ByVal e As EventArgs)
        Dim chkEscalate As ASPxCheckBox = TryCast(gv_Review.FindEditFormTemplateControl("chkEscalate"), ASPxCheckBox)
        Dim cboEscalateReason As ASPxComboBox = TryCast(gv_Review.FindEditFormTemplateControl("cboEscalateReason"), ASPxComboBox)
        Dim cboEscalateTo As ASPxComboBox = TryCast(gv_Review.FindEditFormTemplateControl("cboEscalateTo"), ASPxComboBox)

        Dim lblEscalateTo As ASPxLabel = TryCast(gv_Review.FindEditFormTemplateControl("lblExecutive"), ASPxLabel)
        Dim lblEscalateReason As ASPxLabel = TryCast(gv_Review.FindEditFormTemplateControl("LblEscalateReason"), ASPxLabel)

        If Not IsNothing(chkEscalate) Then
            If chkEscalate.Checked Then

                lblEscalateTo.ClientVisible = True
                lblEscalateReason.ClientVisible = True
                cboEscalateReason.ClientVisible = True
                cboEscalateTo.ClientVisible = True
            Else
                lblEscalateTo.ClientVisible = False
                lblEscalateReason.ClientVisible = False
                cboEscalateReason.ClientVisible = False
                cboEscalateTo.ClientVisible = False

                'cboEscalateReason.SelectedIndex = -1
                'cboEscalateTo.SelectedIndex = -1
                'cboEscalateTo.SelectedItem = Nothing
                'cboEscalateReason.SelectedItem = Nothing

            End If
        End If

    End Sub

    Protected Sub Page_Unload(sender As Object, e As EventArgs) Handles Me.Unload
        Session("cboEscalateReason") = Nothing
        Session("cboReviewStatus") = Nothing
        Session("cboEscalateTo") = Nothing

    End Sub

    Protected Sub gv_Review_RowValidating(sender As Object, e As Data.ASPxDataValidationEventArgs) Handles gv_Review.RowValidating
        Dim dsValidation As New DataSet

        Try

            Dim cboEscalateTo As ASPxComboBox = TryCast(gv_Review.FindEditFormTemplateControl("cboEscalateTo"), ASPxComboBox)
            Dim strMSg As String = ""
            Dim strparam As String = ""

            strparam = dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("SaleOrderIDSOReview"), 1)


            If (gv_Review.IsNewRowEditing = True) Then
                strparam &= dbac.fn_concat("SaleOrderReviewID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
            Else
                strparam &= dbac.fn_concat("SaleOrderReviewID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, e.Keys("SaleOrderReviewID"), 1)
            End If

            strparam &= dbac.fn_concat("EscalateTo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboEscalateTo.Value, 0)

            dsValidation = dbac.fn_sp_DataSet("SP_SV_SaleOrderReview", strparam)

            If Not dsValidation Is Nothing Then
                If dsValidation.Tables(0).Rows.Count > 0 Then
                    strMSg = String.Format("Same Escalate person")
                    'ExecutiveFill()
                    'StatusFill()
                    'ReasonFill()
                End If
            End If

            Dim dtEscalateDate As ASPxDateEdit = TryCast(gv_Review.FindEditFormTemplateControl("dtEscalateDate"), ASPxDateEdit)
            strparam = dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("SaleOrderIDSOReview"), 1)

            If (gv_Review.IsNewRowEditing = True) Then
                strparam &= dbac.fn_concat("SaleOrderReviewID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
            Else
                strparam &= dbac.fn_concat("SaleOrderReviewID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, e.Keys("SaleOrderReviewID"), 1)
            End If

            strparam &= dbac.fn_concat("RDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dtEscalateDate.Date, 0)

            dsValidation = dbac.fn_sp_DataSet("SP_SVDate_SaleOrderReview", strparam)

            If Not dsValidation Is Nothing Then
                If dsValidation.Tables(0).Rows.Count > 0 Then
                    strMSg &= vbCrLf & String.Format("Date should be greater than " & dsValidation.Tables(0).Rows(0)("Date"))
                    'ExecutiveFill()
                    'StatusFill()
                    'ReasonFill()
                End If
            End If

            If strMSg <> "" Then
                e.RowError = strMSg
                ExecutiveFill()
                StatusFill()
                ReasonFill()
            End If

        Catch ex As Exception

        End Try


    End Sub
End Class
