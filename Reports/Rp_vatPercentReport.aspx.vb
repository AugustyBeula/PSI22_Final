Imports System.Data
Imports System.Globalization
Imports DevExpress.Web

Partial Class Reports_Rp_vatPercentReport
    Inherits System.Web.UI.Page
    Dim modRights As New ModuleRights
    Dim dbac As New DBAccess.DBAccess
    Dim dsUR As New DataSet
    Dim strdatime As String
    Dim ds As New DataSet

    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        gv_VatPercent.DataSource = Sqlsrc_VatPercent
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
        Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
        strdatime = dbac.fn_LocalDt(Session("offset"))
        If Not Page.IsPostBack Then
            txtDateFrom.Value = "01-Apr-" & Session("finyear")
            txtDateTo.Value = strdatime
            sb_ModuleDet()
            sb_Rights()
            sb_FillBranch()
            Sb_FillTaxArea()
            cboBranch.SelectedValue = Session("BranchId")
            EnableControls()

            'Sb_Load()
        End If
    End Sub
    Private Sub Sb_Load()
        Try
            Sqlsrc_VatPercent.SelectParameters("FromDate").DefaultValue = txtDateFrom.Value
            Sqlsrc_VatPercent.SelectParameters("ToDate").DefaultValue = txtDateTo.Value
            Sqlsrc_VatPercent.SelectParameters("BranchId").DefaultValue = cboBranch.SelectedItem.Value
            Sqlsrc_VatPercent.SelectParameters("TaxAreaId").DefaultValue = cboTaxArea.SelectedItem.Value
            Sqlsrc_VatPercent.SelectParameters("Year").DefaultValue = Session("finyear")
            gv_VatPercent.DataSource = Sqlsrc_VatPercent
            gv_VatPercent.DataBind()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btn_export_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_export.Click
        If Cbo_Export.SelectedItem.Value = 1 Then
            GvExp_VatPercent.WriteCsvToResponse()
        ElseIf Cbo_Export.SelectedItem.Value = 2 Then
            GvExp_VatPercent.WritePdfToResponse()
        ElseIf Cbo_Export.SelectedItem.Value = 3 Then
            GvExp_VatPercent.WriteXlsToResponse()
        ElseIf Cbo_Export.SelectedItem.Value = 4 Then
            GvExp_VatPercent.WriteRtfToResponse()
        End If
    End Sub

    Protected Sub gv_VatPercent_CustomColumnDisplayText(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewColumnDisplayTextEventArgs) Handles gv_VatPercent.CustomColumnDisplayText
        Try
            Dim HiIn As CultureInfo = New CultureInfo("hi-In")
            If e.Column.FieldName = "pur_value" Or e.Column.FieldName = "vat_Cst" Then
                If e.Value Is DBNull.Value Then
                    e.DisplayText = "0.00"
                Else
                    If e.Column.FieldName = "pur_value" Or e.Column.FieldName = "vat_Cst" Then
                        Dim Price As Decimal
                        Price = Convert.ToDecimal(e.Value)
                        Dim Pre As Int16
                        Pre = e.Value.ToString.IndexOf(".") + 1
                        If e.Value = "0" Then
                            e.DisplayText = "0.00"
                        ElseIf e.Value.ToString.Substring(Pre) = "00" Or Pre = 0 Then
                            e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                        Else
                            If e.Value.ToString.Substring(Pre + 1) = "0" Or e.Value.ToString.Substring(Pre + 1) = "" Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                            Else
                                e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", Price)
                            End If
                        End If
                    End If
                End If
            End If

            If e.Column.Caption = "Serial_No" Then
                e.DisplayText = e.VisibleRowIndex.ToString() + 1
            End If
        Catch ex As Exception
        End Try
    End Sub
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.VATPERCENT
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)

        Dim ArSQL As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim ArTblNm As ArrayList = New ArrayList()
        Dim strparam As String = ""
        modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
        dsUR = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
    End Sub
    Private Sub sb_Rights()
        Try
            If (dsUR.Tables("ModulesUserRights").Rows.Count > 0) Then
                dbac.ModuleName = dsUR.Tables("ModulesUserRights").Rows(0)("Name")
                Me.Title = dsUR.Tables("ModulesUserRights").Rows(0)("PageTitle")
            End If
            If (Session("isSupervisor") = False) Then
                If (dsUR.Tables("ModulesUserRights1").Rows.Count = 0 And dsUR.Tables("ModulesUserRights2").Rows.Count = 0) Then
                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                End If
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub sb_FillBranch()
        Dim ds As New DataSet
        ds = dbac.fn_sp_DataSet("RP_00176_S_Branch", "")
        If Not ds Is Nothing Then
            dbac.sb_SelectInAssign(cboBranch, "Name", "BranchID", ds.Tables(0))
            dbac.sb_SelectInList(Me.cboBranch, -1)
            cboBranch.Items(0).Text = "All"
        End If
    End Sub
    Protected Sub Sb_FillTaxArea()
        Dim dsTax As New DataSet
        dsTax = dbac.fn_sp_DataSet("SP_10924_S_GetTaxArea", "")
        If Not dsTax Is Nothing Then
            dbac.sb_SelectInAssign(cboTaxArea, "TaxArea", "TaxAreaID", dsTax.Tables(0))
            dbac.sb_SelectInList(Me.cboTaxArea, -1)
            cboTaxArea.Items(0).Text = "All"
        End If
    End Sub
    Protected Sub EnableControls()
        Dim dsRights As New DataSet
        Dim stlparam As String = dbac.fn_concat("@ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("empid"), 0)

        Dim alSQL As ArrayList = New ArrayList()
        Dim alParam As ArrayList = New ArrayList()
        Dim alTblNm As ArrayList = New ArrayList()

        alSQL.Add("SP_10924_S_ExeBranchWithTaxArea")
        alParam.Add(stlparam)
        alTblNm.Add("BranchRights")
        dsRights = dbac.fn_sp_DataSetTblNm(alSQL, alParam, alTblNm)

        If Not dsRights Is Nothing Then
            If Not dsRights.Tables("BranchRights") Is Nothing Then
                If dsRights.Tables("BranchRights").Rows.Count > 0 Then
                    cboTaxArea.SelectedValue = dsRights.Tables("BranchRights").Rows(0)("TaxAreaID")
                    cboBranch.SelectedValue = dsRights.Tables("BranchRights").Rows(0)("BranchID")
                    cboTaxArea.Enabled = False
                    cboBranch.Enabled = False
                Else
                    cboBranch.Enabled = True
                    cboTaxArea.Enabled = True
                End If
            Else
                cboBranch.Enabled = True
                cboTaxArea.Enabled = True
            End If
        Else
            cboBranch.Enabled = True
            cboTaxArea.Enabled = True
        End If
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            Sb_Load()

            For Each column As GridViewColumn In gv_VatPercent.Columns
                Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
                If col IsNot Nothing Then
                    For inti As Integer = 0 To gv_VatPercent.VisibleRowCount - 1
                        Dim value As Object = gv_VatPercent.GetRowValues(inti, col.FieldName)
                        If value IsNot Nothing Then
                            If Not TypeOf value Is DBNull Then
                                If TypeOf value Is String Then
                                    col.Settings.AutoFilterCondition = AutoFilterCondition.Contains
                                    Exit For
                                Else
                                    Exit For
                                End If
                            End If
                        Else
                            Exit For
                        End If
                    Next
                End If
            Next

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Try
            txtDateFrom.Value = "01-Apr-" & Session("finyear")
            txtDateTo.Value = strdatime
            cboBranch.SelectedValue = Session("BranchId")
            cboTaxArea.SelectedValue = -1
            EnableControls()
            gv_VatPercent.DataSource = Nothing
            gv_VatPercent.DataSourceID = Nothing
            gv_VatPercent.DataBind()
            gv_VatPercent.CollapseAll()
            'Up_GridVat.Update()
            gv_VatPercent.ClearSort()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub
End Class
