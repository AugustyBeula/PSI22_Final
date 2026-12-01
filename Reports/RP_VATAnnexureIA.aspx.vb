Imports System
Imports System.Data
Imports DevExpress.Web.Export
Imports System.Globalization
Imports DevExpress.Web
Imports DevExpress.Web.ASPxComboBox

Partial Class Reports_ComodityCodeReport
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim odteFrom As Date
    Dim odteTo As Date
    Dim dsUR As New DataSet

    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        gvwComodity.DataSource = MasterDataSource
        gvwComodity.DataBind()
        UplGrid.Update()
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
            If Not Page.IsPostBack Then
                sb_ModuleDet()
                sb_Rights()
                cboBranch.SelectedValue = Session("BranchID")
                EnableCtrls()
                Call db_loaddropdown()
                SetDefaultDate()
            End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Public Sub EnableCtrls()
        Try
            Dim alSQL As ArrayList = New ArrayList()
            Dim alParam As ArrayList = New ArrayList()
            Dim alTblNm As ArrayList = New ArrayList()
            Dim dsCombos As DataSet
            Dim stlparam As String = ""

            stlparam = dbac.fn_concat("@ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("empid"), 0)
            alSQL.Add("SP_10924_S_ExeBranchWithTaxArea")
            alParam.Add(stlparam)
            alTblNm.Add("BranchRights")
            dsCombos = dbac.fn_sp_DataSetTblNm(alSQL, alParam, alTblNm)

            If Not dsCombos Is Nothing Then
                If Not dsCombos.Tables("BranchRights") Is Nothing Then
                    If dsCombos.Tables("BranchRights").Rows.Count > 0 Then
                        cboBranch.Enabled = False
                        cboTaxArea.SelectedValue = dsCombos.Tables("BranchRights").Rows(0)("TaxAreaID")
                        cboTaxArea.Enabled = False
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
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Private Sub db_loaddropdown()
        Try
            Dim ds As DataSet
            Dim stringparam = ""
            Dim lstBrItem As ListItem

            stringparam = ""
            ds = dbac.fn_sp_DataSet("SP_FA_01041_S_Branch", stringparam)
            If Not ds Is Nothing Then
                dbac.sb_SelectInAssign_SI(cboBranch, "Name", "FA_BranchID", ds.Tables(0))
                lstBrItem = cboBranch.Items.FindByValue("-1")
                lstBrItem.Text = "All"
            End If
            stringparam = ""
            ds = dbac.fn_sp_DataSet("SP_10924_S_GetTaxArea", stringparam)
            If Not ds Is Nothing Then
                dbac.sb_SelectInAssign_SI(cboTaxArea, "TaxArea", "TaxAreaID", ds.Tables(0))
                lstBrItem = cboTaxArea.Items.FindByValue("-1")
                lstBrItem.Text = "All"
            End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Private Sub SetDefaultDate()
        odteFrom = "1-Apr-" & Session("FinYear")
        odteTo = "31-Mar-" & Session("FinYear") + 1
        txtDateFrom.Value = odteFrom.ToString("dd-MMM-yyyy")
        txtDateTo.Value = odteTo.ToString("dd-MMM-yyyy")
    End Sub
    Public Sub sb_Load()
        MasterDataSource.SelectParameters("BranchID").DefaultValue = cboBranch.SelectedValue
        MasterDataSource.SelectParameters("FinYear").DefaultValue = Session("FinYear")
        MasterDataSource.SelectParameters("FromDt").DefaultValue = hidFromDate.Value
        MasterDataSource.SelectParameters("ToDt").DefaultValue = hidToDate.Value
        MasterDataSource.SelectParameters("TaxAreaID").DefaultValue = cboTaxArea.SelectedValue
        gvwComodity.DataBind()
    End Sub

    Protected Sub btn_Export_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_Export.Click
        Try
            If cboExport.SelectedItem.Value = "1" Then
                gweComodity.WriteCsvToResponse()
            ElseIf cboExport.SelectedItem.Value = "2" Then
                gweComodity.Landscape = True
                gweComodity.WritePdfToResponse()
            ElseIf cboExport.SelectedItem.Value = "3" Then
                gweComodity.WriteXlsToResponse()
            ElseIf cboExport.SelectedItem.Value = "4" Then
                gweComodity.Landscape = True
                gweComodity.WriteRtfToResponse()
            End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.VATANNEXUREIA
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
            'lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub gvwComodity_CustomColumnDisplayText(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewColumnDisplayTextEventArgs) Handles gvwComodity.CustomColumnDisplayText
        Try
            Dim HiIn As CultureInfo = New CultureInfo("hi-In")
            If e.Column.FieldName = "Purchase_Value" Then
                'If e.Value Is DBNull.Value Then
                e.DisplayText = ""
                Dim Price As Decimal
                Price = Convert.ToDecimal(e.Value)
                Dim Pre As Int16
                Pre = e.Value.ToString.IndexOf(".") + 1
                If e.Value.ToString.Substring(Pre) = "00" Then
                    e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                Else
                    e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", Price)
                End If
            End If

            If e.Column.FieldName = "Tax_Rate" Then
                'If e.Value Is DBNull.Value Then
                e.DisplayText = ""
                Dim Price As Decimal
                Price = Convert.ToDecimal(e.Value)
                Dim Pre As Int16
                Pre = e.Value.ToString.IndexOf(".") + 1
                If e.Value.ToString.Substring(Pre) = "00" Then
                    e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                Else
                    e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", Price)
                End If
            End If

            If e.Column.FieldName = "VAT_CST_paid" Then
                'If e.Value Is DBNull.Value Then
                e.DisplayText = ""
                Dim Price As Decimal
                Price = Convert.ToDecimal(e.Value)
                Dim Pre As Int16
                Pre = e.Value.ToString.IndexOf(".") + 1
                If e.Value.ToString.Substring(Pre) = "00" Then
                    e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                Else
                    e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", Price)
                End If
            End If


            If e.Column.Caption = "S.No" Then
                e.DisplayText = e.VisibleRowIndex.ToString() + 1
            End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            gvwComodity.DetailRows.CollapseAllRows()
            gvwComodity.FilterEnabled = False
            gvwComodity.FilterExpression = ""
            gvwComodity.PageIndex = 0
            UplGrid.Update()

            sb_Load()

            For Each column As GridViewColumn In gvwComodity.Columns
                Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
                If col IsNot Nothing Then
                    For inti As Integer = 0 To gvwComodity.VisibleRowCount - 1
                        Dim value As Object = gvwComodity.GetRowValues(inti, col.FieldName)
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
            lblErrMsg.Text = ex.Message
        End Try

    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Try
            cboBranch.SelectedValue = Session("BranchID")
            cboTaxArea.SelectedValue = -1
            EnableCtrls()
            SetDefaultDate()
            gvwComodity.CollapseAll()
            gvwComodity.DataSource = Nothing
            gvwComodity.DataBind()
            UplGrid.Update()
            gvwComodity.ClearSort()

        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub gvwComodity_CellEditorInitialize(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewEditorEventArgs) Handles gvwComodity.CellEditorInitialize



    End Sub
End Class