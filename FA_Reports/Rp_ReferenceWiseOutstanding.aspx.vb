Imports System.Data
Imports DevExpress.Web
Imports System.Globalization
Imports DevExpress.Utils
Partial Class FA_Reports_Rp_ReferenceWiseOutstanding
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim strparam As String
    Dim strfinyear As String
    Dim strCompAddress As String = ""
    Dim ds As New DataSet

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            hidCurDate.Value = dbac.fn_LocalDt(Session("offset"))
            If Not Session("FinYear") Is Nothing Then
                hidFinStartDate.Value = Format(DateSerial(Session("FinYear"), 4, 1), "dd-MMM-yyyy")
                hidFinEndDate.Value = Format(DateSerial(Session("FinYear") + 1, 3, 31), "dd-MMM-yyyy")
            End If
            usrctrlCustomer.UsrCtrlText = hidCusGroupLedger.Value
            usrctrlCustomer.UsrCtrl_AcceptChanges()
            Me.ClientScript.RegisterStartupScript(Me.GetType(), "test", "<script language='javascript'>RequestHandlerload();</script>")
            Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDate',ifFormat:'dd-M-y',button:'btndate',singleClick:false});</SCRIPT>")
            'Me.RegisterStartupScript("txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
            Me.btnSearch.Attributes.Add("OnClick", "return fnValidate();")

            If Not Page.IsPostBack Then
                'txtDate.Value = hidFinEndDate.Value
                SetDefaultDate()

                sb_ModuleDet()

                Dim ArSQL As ArrayList = New ArrayList()
                Dim ArParam As ArrayList = New ArrayList()
                Dim ArTblNm As ArrayList = New ArrayList()
                Dim strparam As String = ""
                modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
                ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
                sb_Rights()

                sb_FillCombo()
                sbFillLedgerGroups()
                sbFillAgeBuckets()

                cboBranch.SelectedValue = Session("BranchID")
                If (Session("isSupervisor") = False) Then cboBranch.Enabled = False
                'Else
                '    Sb_LoadReport()
                If Not (Request.QueryString("FA_LedgerID")) Is Nothing Then
                    hidLedger.Value = Request.QueryString("FA_LedgerName")
                    hidLedgerID.Value = Request.QueryString("FA_LedgerID")
                    usrctrlLedger.UsrCtrlText = hidLedger.Value
                    usrctrlLedger.UsrCtrlValue = hidLedgerID.Value
                    usrctrlLedger.UsrCtrl_AcceptChanges()
                    Sb_LoadReport()
                End If

            Else
                usrctrlLedger.UsrCtrlValue = hidLedgerID.Value
                usrctrlLedger.UsrCtrlText = hidLedger.Value
                usrctrlLedger.UsrCtrl_AcceptChanges()
            End If
            Session("Fdate") = txtDate.Value
            Grd_ReferenceWiseOutstanding.DataBind()

            strfinyear = Session("FinYear")
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Private Sub SetDefaultDate()
        Dim dtTodayDate As Date
        dtTodayDate = dbac.fn_LocalDt(Session("offset"))

        If dtTodayDate >= hidFinStartDate.Value And dtTodayDate <= hidFinEndDate.Value Then
            txtDate.Value = Format(dtTodayDate, "dd-MMM-yyyy")
        Else
            txtDate.Value = hidFinEndDate.Value
        End If
    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.ReferencewiseOutstanding
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub
    Sub sb_Rights()
        Try
            If (ds.Tables("ModulesUserRights").Rows.Count > 0) Then
                dbac.ModuleName = ds.Tables("ModulesUserRights").Rows(0)("Name")
                Me.Title = ds.Tables("ModulesUserRights").Rows(0)("PageTitle")
            End If
            If (Session("isSupervisor") = False) Then
                If (ds.Tables("ModulesUserRights1").Rows.Count = 0 And ds.Tables("ModulesUserRights2").Rows.Count = 0) Then
                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                End If
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Private Sub sb_FillCombo()
        Dim dsCombos As DataSet
        Dim alSQL As New ArrayList
        Dim alParam As New ArrayList
        Dim alTblNm As New ArrayList
        Try
            alSQL.Add("SP_FA_01041_S_Branch")
            alParam.Add("")
            alTblNm.Add("Branches")

            dsCombos = dbac.fn_sp_DataSetTblNm(alSQL, alParam, alTblNm)
            If Not dsCombos Is Nothing Then
                dbac.sb_SelectInAssign(cboBranch, "Name", "FA_BranchID", dsCombos.Tables("Branches"))
                Dim lstBrItem As ListItem = cboBranch.Items.FindByValue("-1")

                If Not lstBrItem Is Nothing Then
                    cboBranch.Items.Remove(lstBrItem)

                    lstBrItem.Text = "All"
                    cboBranch.Items.Insert(0, lstBrItem)
                End If
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Private Sub sbFillLedgerGroups()
        Dim dsCombos As DataSet
        Dim alSQL As New ArrayList
        Dim alParam As New ArrayList
        Dim alTblNm As New ArrayList
        Dim strParams As String = ""
        Try
            strParams = dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Session("companyid"), 1)
            strParams &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
            strParams &= dbac.fn_concat("LedgerGroupID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(cboShow.SelectedValue = -1, "", IIf(cboShow.SelectedValue = ModuleEnum.EnumBasicLedgerTypes.bltPayableParty, 5, 8)), 0)
            alSQL.Add("RP_FA_00024_OutstandingLedgerGroups")
            alParam.Add(strParams)
            alTblNm.Add("LedgerGroup")

            dsCombos = dbac.fn_sp_DataSetTblNm(alSQL, alParam, alTblNm)

            If Not dsCombos Is Nothing Then
                dbac.sb_SelectInAssign(cboLedgerGroup, "Name", "FA_LedgerID", dsCombos.Tables("LedgerGroup"))
                Dim lstLG As ListItem = cboLedgerGroup.Items.FindByValue("-1")

                If Not lstLG Is Nothing Then
                    cboLedgerGroup.Items.Remove(lstLG)

                    lstLG.Text = "All"
                    cboLedgerGroup.Items.Insert(0, lstLG)
                End If
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Private Sub sbFillAgeBuckets()
        Dim dsAgeBuckets As DataSet
        Dim alSQL As New ArrayList
        Dim alParam As New ArrayList
        Dim alTblNm As New ArrayList
        Dim strParams As String = ""
        Try

            alSQL.Add("RP_FA_00025_AgeBuckets")
            alParam.Add("")
            alTblNm.Add("Agedefinition")

            dsAgeBuckets = dbac.fn_sp_DataSetTblNm(alSQL, alParam, alTblNm)

            If Not dsAgeBuckets Is Nothing Then
                dbac.sb_SelectInAssign(cboAgedefinition, "AgeBucket", "AgeBucketID", dsAgeBuckets.Tables("Agedefinition"))
                Dim lstLG As ListItem = cboAgedefinition.Items.FindByValue("-1")

                If Not lstLG Is Nothing Then
                    cboAgedefinition.Items.Remove(lstLG)

                    lstLG.Text = "Select"
                    cboAgedefinition.Items.Insert(0, lstLG)
                End If
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Public Sub Sb_LoadReport()
        Try
            Grd_ReferenceWiseOutstanding.DataSourceID = "Sql_DSReferenceWiseOutstanding"
            Grd_ReferenceWiseOutstanding.AutoGenerateColumns = True
            Sql_DSReferenceWiseOutstanding.SelectParameters("CompanyID").DefaultValue = Session("companyid")
            Sql_DSReferenceWiseOutstanding.SelectParameters("FA_BranchID").DefaultValue = IIf(cboBranch.SelectedValue = -1, "", cboBranch.SelectedValue)
            Sql_DSReferenceWiseOutstanding.SelectParameters("Date").DefaultValue = IIf(txtDate.Value = "", hidFinEndDate.Value, txtDate.Value)
            Sql_DSReferenceWiseOutstanding.SelectParameters("Basic_FA_LedgerTypeID").DefaultValue = IIf(cboShow.SelectedValue = -1, "", cboShow.SelectedValue)
            Sql_DSReferenceWiseOutstanding.SelectParameters("FA_LedgerGroupID").DefaultValue = IIf(cboLedgerGroup.SelectedValue = -1, "", cboLedgerGroup.SelectedValue)
            Sql_DSReferenceWiseOutstanding.SelectParameters("FA_LedgerID").DefaultValue = hidLedgerID.Value
            Sql_DSReferenceWiseOutstanding.SelectParameters("FA_LedgerName").DefaultValue = hidLedger.Value
            Sql_DSReferenceWiseOutstanding.SelectParameters("Outstandings").DefaultValue = cboOutstandings.SelectedValue

            'Sql_DSAgeingOutstanding.SelectParameters("CustomerGroupID").DefaultValue = hidCusGroupLedgerID.Value
            Sql_DSReferenceWiseOutstanding.SelectParameters("CustGroup").DefaultValue = hidCusGroupLedger.Value
            Sql_DSReferenceWiseOutstanding.SelectParameters("AgeBucketID").DefaultValue = IIf(cboAgedefinition.SelectedValue = -1, "", cboAgedefinition.SelectedValue)
            'Grd_AgeingOutstanding.Columns(0).Visible = False
            'Grd_AgeingOutstanding.DataSource = Sql_DSAgeingOutstanding
            ' Grd_AgeingOutstanding.DataBind()

            Grd_ReferenceWiseOutstanding.DetailRows.CollapseAllRows()
            Grd_ReferenceWiseOutstanding.DataBind()
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click


        ' Grd_ReferenceWiseOutstanding.SettingsPager.Visible = True
        cboEMode.SelectedValue = 0
        cboExport.SelectedValue = -1
        Sb_Clear()
        'Grd_ReferenceWiseOutstanding.DataSourceID = "Sql_DSReferenceWiseOutstanding"
        'Grd_ReferenceWiseOutstanding.CollapseAll()
        'Grd_ReferenceWiseOutstanding.DataBind()
        Sb_LoadReport()

        For Each column As GridViewColumn In Grd_ReferenceWiseOutstanding.Columns
            Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
            If col IsNot Nothing Then
                For inti As Integer = 0 To Grd_ReferenceWiseOutstanding.VisibleRowCount - 1
                    Dim value As Object = Grd_ReferenceWiseOutstanding.GetRowValues(inti, col.FieldName)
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

    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Try
            SetDefaultDate()
            Sb_Clear()
            Sb_AutoClear()
            cboBranch.SelectedValue = Session("BranchID")
            cboLedgerGroup.SelectedValue = -1
            cboOutstandings.SelectedValue = 1
            cboShow.SelectedValue = -1
            'cboOrderBy.SelectedValue = 1
            usrctrlLedger.UsrCtrlText = ""
            usrctrlLedger.UsrCtrlValue = ""
            usrctrlLedger.UsrCtrl_AcceptChanges()
            hidLedger.Value = ""
            hidLedgerID.Value = ""
            lblerrmsg.Text = ""
            cboEMode.SelectedValue = -1
            cboExport.SelectedValue = -1
            cboAgedefinition.SelectedValue = -1
            Grd_ReferenceWiseOutstanding.PageIndex = 0
            'usrctrlCustomer.UsrCtrlValue = ""
            usrctrlCustomer.UsrCtrlText = ""
            usrctrlCustomer.UsrCtrl_AcceptChanges()
            'Sb_LoadReport()

        Catch ex As Exception

        End Try
    End Sub
    Protected Sub Sb_AutoClear()
        Try

            'Dim Detail As DevExpress.Web.ASPxGridView
            'Detail = Grd_AgeingOutstanding.FindDetailRowTemplateControl(1, "Grd_DetAgeingOutstanding")
            'Detail.Columns.Clear()


            Grd_ReferenceWiseOutstanding.DetailRows.CollapseAllRows()
            Grd_ReferenceWiseOutstanding.FilterEnabled = False
            Grd_ReferenceWiseOutstanding.FilterExpression = ""
            Dim i As Integer
            For i = 0 To Grd_ReferenceWiseOutstanding.Columns.Count - 1
                Grd_ReferenceWiseOutstanding.UnGroup(Grd_ReferenceWiseOutstanding.Columns(i))
            Next
            'For i = 0 To gvwSalesOrderReport.Columns.Count - 1
            '    gvwSalesOrderReport.Columns(i).Visible = True
            '    gvwSalesOrderReport.Columns(i).VisibleIndex = i
            'Next
            'Grd_ReferenceWiseOutstanding.PageIndex = 0
            'Grd_AgeingOutstanding.Dispose()
            'Sb_LoadReport()
            'Grd_ReferenceWiseOutstanding.SettingsDetail.ShowDetailRow = False
            ' Grd_ReferenceWiseOutstanding.SettingsPager.Visible = False

        Catch ex As Exception

        End Try
    End Sub
    Protected Sub Sb_Clear()
        If Grd_ReferenceWiseOutstanding.Columns.Count > 0 Then
            Grd_ReferenceWiseOutstanding.Columns.Clear()
            Grd_ReferenceWiseOutstanding.PageIndex = 0
            Grd_ReferenceWiseOutstanding.DataSourceID = ""
            Grd_ReferenceWiseOutstanding.DataBind()
        End If
    End Sub

    Protected Sub Grd_ReferenceWiseOutstanding_CustomColumnDisplayText(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewColumnDisplayTextEventArgs) Handles Grd_ReferenceWiseOutstanding.CustomColumnDisplayText
        Try

      
            Dim HiIn As CultureInfo = New CultureInfo("hi-In")

            If e.Value Is DBNull.Value Then
                e.DisplayText = "0.00"

                If e.Column.FieldName = "<=15" Or e.Column.FieldName = "16-30" Then
                End If

            Else

                If e.Column.FieldName = "<=15" Or e.Column.FieldName = "16-30" Then
                    Dim Price As Decimal
                    Price = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16
                    Pre = Price.ToString.IndexOf(".") + 1
                    If e.Value = "0" Then
                        e.DisplayText = "0.00"
                    ElseIf e.Value.ToString.Substring(Pre) = "0000" Or Pre = 0 Then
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



            If e.Value Is DBNull.Value Then
                If e.Column.FieldName = "31-60" Then
                    e.DisplayText = "0.00"
                End If

            Else
                If e.Column.FieldName = "31-60" Then
                    Dim price As Decimal = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16 = e.Value.ToString.IndexOf(".") + 1
                    If e.Value = "0" Then
                        e.DisplayText = "0.00"
                    Else

                        If e.Value.ToString.Substring(Pre) = "0000" Or Pre = 0 Then
                            e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)
                        Else
                            If e.Value.ToString.Substring(Pre + 1) = "0" Or e.Value.ToString.Substring(Pre + 1) = "" Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                            Else
                                e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", price)
                            End If
                        End If
                    End If
                End If
            End If


            If e.Value Is DBNull.Value Then
                If e.Column.FieldName = "61-90" Then
                    e.DisplayText = "0.00"
                End If

            Else
                If e.Column.FieldName = "61-90" Then
                    Dim price As Decimal = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16 = e.Value.ToString.IndexOf(".") + 1
                    If e.Value = "0" Then
                        e.DisplayText = "0.00"
                    Else

                        If e.Value.ToString.Substring(Pre) = "0000" Or Pre = 0 Then
                            e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)
                        Else
                            If e.Value.ToString.Substring(Pre + 1) = "0" Or e.Value.ToString.Substring(Pre + 1) = "" Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                            Else
                                e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", price)
                            End If
                        End If
                    End If
                End If
            End If

            'If e.Value Is DBNull.Value Then
            '    If e.Column.FieldName = ">=61" Then
            '        e.DisplayText = "0.00"
            '    End If

            'Else
            '    If e.Column.FieldName = ">=61" Then
            '        Dim price As Decimal = Convert.ToDecimal(e.Value)
            '        Dim Pre As Int16 = e.Value.ToString.IndexOf(".") + 1
            '        If e.Value = "0" Then
            '            e.DisplayText = "0.00"
            '        Else

            '            If e.Value.ToString.Substring(Pre) = "0000" Or Pre = 0 Then
            '                e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)
            '            Else
            '                If e.Value.ToString.Substring(Pre + 1) = "0" Or e.Value.ToString.Substring(Pre + 1) = "" Then
            '                    e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
            '                Else
            '                    e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", price)
            '                End If
            '            End If
            '        End If
            '    End If
            'End If

            If e.Value Is DBNull.Value Then

                e.DisplayText = "0.00"


            Else

                Dim price As Decimal = Convert.ToDecimal(e.Value)
                Dim Pre As Int16 = e.Value.ToString.IndexOf(".") + 1
                If e.Value = "0" Then
                    e.DisplayText = "0.00"
                Else

                    If e.Value.ToString.Substring(Pre) = "0000" Or Pre = 0 Then
                        e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)
                    Else
                        If e.Value.ToString.Substring(Pre + 1) = "0" Or e.Value.ToString.Substring(Pre + 1) = "" Then
                            e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                        Else
                            e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", price)
                        End If
                    End If
                End If

            End If

            If e.Value Is DBNull.Value Then
                If e.Column.FieldName = "91-365" Then
                    e.DisplayText = "0.00"
                End If

            Else
                If e.Column.FieldName = "91-365" Then
                    Dim price As Decimal = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16 = e.Value.ToString.IndexOf(".") + 1
                    If e.Value = "0" Then
                        e.DisplayText = "0.00"
                    Else

                        If e.Value.ToString.Substring(Pre) = "0000" Or Pre = 0 Then
                            e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)
                        Else
                            If e.Value.ToString.Substring(Pre + 1) = "0" Or e.Value.ToString.Substring(Pre + 1) = "" Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                            Else
                                e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", price)
                            End If
                        End If
                    End If
                End If
            End If


            If e.Value Is DBNull.Value Then
                If e.Column.FieldName = ">=366" Then
                    e.DisplayText = "0.00"
                End If

            Else
                If e.Column.FieldName = ">=366" Then
                    Dim price As Decimal = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16 = e.Value.ToString.IndexOf(".") + 1
                    If e.Value = "0" Then
                        e.DisplayText = "0.00"
                    Else

                        If e.Value.ToString.Substring(Pre) = "0000" Or Pre = 0 Then
                            e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)
                        Else
                            If e.Value.ToString.Substring(Pre + 1) = "0" Or e.Value.ToString.Substring(Pre + 1) = "" Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                            Else
                                e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", price)
                            End If
                        End If
                    End If
                End If
            End If


            If e.Value Is DBNull.Value Then
                If Not Grd_ReferenceWiseOutstanding.Columns("Opens: 4/2011") Is Nothing Then
                    If e.Column.FieldName = "Opens: 4/2011" Then
                        e.DisplayText = "0.00"
                    End If
                End If
            Else
                If Not Grd_ReferenceWiseOutstanding.Columns("Opens: 4/2011") Is Nothing Then
                    If e.Column.FieldName = "Opens: 4/2011" Then
                        Dim price As Decimal = Convert.ToDecimal(e.Value)
                        Dim Pre As Int16 = e.Value.ToString.IndexOf(".") + 1
                        If e.Value = "0" Then
                            e.DisplayText = "0.00"
                        Else

                            If e.Value.ToString.Substring(Pre) = "0000" Or Pre = 0 Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)
                            Else
                                If e.Value.ToString.Substring(Pre + 1) = "0" Or e.Value.ToString.Substring(Pre + 1) = "" Then
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                                Else
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", price)
                                End If
                            End If
                        End If
                    End If
                End If
            End If

            If e.Value Is DBNull.Value Then
                If e.Column.FieldName = "UnAdjusted" Then
                    e.DisplayText = "0.00"
                End If

            Else
                If e.Column.FieldName = "UnAdjusted" Then
                    Dim price As Decimal = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16 = e.Value.ToString.IndexOf(".") + 1
                    If e.Value = "0" Then
                        e.DisplayText = "0.00"
                    Else

                        If e.Value.ToString.Substring(Pre) = "0000" Or Pre = 0 Then
                            e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)
                        Else
                            If e.Value.ToString.Substring(Pre + 1) = "0" Or e.Value.ToString.Substring(Pre + 1) = "" Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                            Else
                                e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                            End If
                        End If
                    End If
                End If
            End If


            If e.Value Is DBNull.Value Then
                If e.Column.FieldName = "Receivable Total" Then
                    e.DisplayText = "0.00"
                End If

            Else
                If e.Column.FieldName = "Receivable Total" Then
                    Dim price As Decimal = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16 = e.Value.ToString.IndexOf(".") + 1
                    If e.Value = "0" Then
                        e.DisplayText = "0.00"
                    Else

                        If e.Value.ToString.Substring(Pre) = "0000" Or Pre = 0 Then
                            e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)
                        Else
                            If e.Value.ToString.Substring(Pre + 1) = "0" Or e.Value.ToString.Substring(Pre + 1) = "" Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                            Else
                                e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                            End If
                        End If
                    End If
                End If
            End If
            If e.Value Is DBNull.Value Then
                If e.Column.FieldName = "Net Balance" Then
                    e.DisplayText = "0.00"
                End If

            Else
                If e.Column.FieldName = "Net Balance" Then
                    Dim price As Decimal = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16 = e.Value.ToString.IndexOf(".") + 1
                    If e.Value = "0" Then
                        e.DisplayText = "0.00"
                    Else

                        If e.Value.ToString.Substring(Pre) = "0000" Or Pre = 0 Then
                            e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)
                        Else
                            If e.Value.ToString.Substring(Pre + 1) = "0" Or e.Value.ToString.Substring(Pre + 1) = "" Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                            Else
                                e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                            End If
                        End If
                    End If
                End If
            End If



            'If e.Column.FieldName = "16-30" Then
            '    If e.Value Is DBNull.Value Then
            '        e.DisplayText = "0.00"
            '    Else
            '        Dim Price As Decimal = Convert.ToDecimal(e.Value)
            '        Dim Pre As Int16 = e.Value.ToString.IndexOf(".") + 1
            '        If e.Value.ToString.Substring(Pre) = "00" Then
            '            e.DisplayText = String.Format(hiIn, "{0:#,#.00;;""}", Price)
            '        Else
            '            e.DisplayText = String.Format(hiIn, "{0:#,#.##;;""}", Price)
            '        End If
            '    End If
            'End If
            'If e.Column.FieldName = "31-60" Then
            '    If e.Value Is DBNull.Value Then
            '        e.DisplayText = ""
            '    Else
            '        Dim Price As Decimal = Convert.ToDecimal(e.Value)
            '        Dim Pre As Int16 = e.Value.ToString.IndexOf(".") + 1
            '        If e.Value.ToString.Substring(Pre) = "00" Then
            '            e.DisplayText = String.Format(hiIn, "{0:#,#.00;;""}", Price)
            '        Else
            '            e.DisplayText = String.Format(hiIn, "{0:#,#.##;;""}", Price)
            '        End If
            '    End If
            'End If
            'If e.Column.FieldName = "61-90" Then
            '    If e.Value Is DBNull.Value Then
            '        e.DisplayText = ""
            '    Else
            '        Dim Price As Decimal = Convert.ToDecimal(e.Value)
            '        Dim Pre As Int16 = e.Value.ToString.IndexOf(".") + 1
            '        If e.Value.ToString.Substring(Pre) = "00" Then
            '            e.DisplayText = String.Format(hiIn, "{0:#,#.00;;""}", Price)
            '        Else
            '            e.DisplayText = String.Format(hiIn, "{0:#,#.##;;""}", Price)
            '        End If
            '    End If
            'End If
            'If e.Column.FieldName = "91-365" Then
            '    If e.Value Is DBNull.Value Then
            '        e.DisplayText = ""
            '    Else
            '        Dim Price As Decimal = Convert.ToDecimal(e.Value)
            '        Dim Pre As Int16 = e.Value.ToString.IndexOf(".") + 1
            '        If e.Value.ToString.Substring(Pre) = "00" Then
            '            e.DisplayText = String.Format(hiIn, "{0:#,#.00;;""}", Price)
            '        Else
            '            e.DisplayText = String.Format(hiIn, "{0:#,#.##;;""}", Price)
            '        End If
            '    End If
            'End If
            'If e.Column.FieldName = ">=366" Then
            '    If e.Value Is DBNull.Value Then
            '        e.DisplayText = ""
            '    Else
            '        Dim Price As Decimal = Convert.ToDecimal(e.Value)
            '        Dim Pre As Int16 = e.Value.ToString.IndexOf(".") + 1
            '        If e.Value.ToString.Substring(Pre) = "00" Then
            '            e.DisplayText = String.Format(hiIn, "{0:#,#.00;;""}", Price)
            '        Else
            '            e.DisplayText = String.Format(hiIn, "{0:#,#.##;;""}", Price)
            '        End If
            '    End If
            'End If
            'If e.Column.FieldName = "Opens: 4/2011" Then
            '    If e.Value Is DBNull.Value Then
            '        e.DisplayText = ""
            '    Else
            '        Dim Price As Decimal = Convert.ToDecimal(e.Value)
            '        Dim Pre As Int16 = e.Value.ToString.IndexOf(".") + 1
            '        If e.Value.ToString.Substring(Pre) = "00" Then
            '            e.DisplayText = String.Format(hiIn, "{0:#,#.00;;""}", Price)
            '        Else
            '            e.DisplayText = String.Format(hiIn, "{0:#,#.##;;""}", Price)
            '        End If
            '    End If
            'End If
            'If e.Column.FieldName = "Un Adjust Amt " Then
            '    If e.Value Is DBNull.Value Then
            '        e.DisplayText = ""
            '    Else
            '        Dim Price As Decimal = Convert.ToDecimal(e.Value)
            '        Dim Pre As Int16 = e.Value.ToString.IndexOf(".") + 1
            '        If e.Value.ToString.Substring(Pre) = "00" Then
            '            e.DisplayText = String.Format(hiIn, "{0:#,#.00;;""}", Price)
            '        Else
            '            e.DisplayText = String.Format(hiIn, "{0:#,#.##;;""}", Price)
            '        End If
            '    End If
            'End If
            'If e.Column.FieldName = "Total" Then
            '    If e.Value Is DBNull.Value Then
            '        e.DisplayText = ""
            '    Else
            '        Dim Price As Decimal = Convert.ToDecimal(e.Value)
            '        Dim Pre As Int16 = e.Value.ToString.IndexOf(".") + 1
            '        If e.Value.ToString.Substring(Pre) = "00" Then
            '            e.DisplayText = String.Format(hiIn, "{0:#,#.00;;""}", Price)
            '        Else
            '            e.DisplayText = String.Format(hiIn, "{0:#,#.##;;""}", Price)
            '        End If
            '    End If
            'End If
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub Grd_ReferenceWiseOutstanding_DetailCustomColumnDisplayText(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewColumnDisplayTextEventArgs) Handles Grd_ReferenceWiseOutstanding.CustomColumnDisplayText
        Dim HiIn As CultureInfo = New CultureInfo("Hi-In")
        If e.Column.FieldName = "Amount" Then
            If e.Value Is DBNull.Value Then
                e.DisplayText = ""
            Else
                Dim Price As Decimal = Convert.ToDecimal(e.Value)
                Dim Pre As Int16 = e.Value.ToString.IndexOf(".") + 1
                If e.Value.ToString.Substring(Pre) = "00" Or Pre = 0 Then
                    e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                Else
                    'e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", Price)
                    e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                End If
            End If
        End If
        If e.Column.FieldName = "ReceivedAmount" Then
            If e.Value Is DBNull.Value Then
                e.DisplayText = ""
            Else
                Dim Price As Decimal = Convert.ToDecimal(e.Value)
                Dim Pre As Int16 = e.Value.ToString.IndexOf(".") + 1
                If e.Value.ToString.Substring(Pre) = "00" Or Pre = 0 Then
                    e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                ElseIf e.Value = 0 Then
                    e.DisplayText = "0.00"


                Else
                    ' e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", Price)
                    e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                End If
            End If
        End If
        If e.Column.FieldName = "BalAmount" Then
            If e.Value Is DBNull.Value Then
                e.DisplayText = ""
                If e.Value = 0 Then
                    e.DisplayText = "0.00"
                End If
            Else
               
                Dim Price As Decimal = Convert.ToDecimal(e.Value)
               
                Dim Pre As Int16 = e.Value.ToString.IndexOf(".") + 1
                If e.Value.ToString.Substring(Pre) = "00" Or Pre = 0 Then
                    e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                Else
                    If e.Value.ToString.Substring(Pre) = "00" Or Pre = 0 Then
                        e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                    ElseIf e.Value = 0 Then
                        e.DisplayText = "0.00"

                    Else
                        e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                        '  e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", Price)
                    End If
                End If
            End If
        End If
    End Sub

    Protected Sub Grd_ReferenceWiseOutstanding_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles Grd_ReferenceWiseOutstanding.DataBound
        Try
            If Grd_ReferenceWiseOutstanding.Columns.Count > 0 Then
                Grd_ReferenceWiseOutstanding.Columns("CompanyID").Visible = False
                Grd_ReferenceWiseOutstanding.Columns("FA_LedgerID").Visible = False
                Grd_ReferenceWiseOutstanding.Columns("LAIE").Visible = False
                'DirectCast(Grd_ReferenceWiseOutstanding.Columns("CompanyID"), DevExpress.Web.GridViewDataTextColumn).Visible = False
                'DirectCast(Grd_ReferenceWiseOutstanding.Columns("FA_LedgerID"), DevExpress.Web.GridViewDataTextColumn).Visible = False
                'DirectCast(Grd_ReferenceWiseOutstanding.Columns("LAIE"), DevExpress.Web.GridViewDataTextColumn).Visible = False

                Dim grid As ASPxGridView = CType(sender, ASPxGridView)
                strfinyear = Session("FinYear")
                For Each column As GridViewColumn In grid.Columns
                    If TypeOf column Is GridViewDataColumn Then
                        column.Caption = (CType(column, GridViewDataColumn)).FieldName
                        If column.Caption = "Ledger Name" Then
                            CType(grid.Columns("Ledger Name"), GridViewDataColumn).DataItemTemplate = New MyHyperlinkTemplate()
                        End If
                    End If
                Next

                For Each column As GridViewColumn In grid.Columns
                    If TypeOf column Is GridViewDataColumn Then
                        column.Caption = (CType(column, GridViewDataColumn)).FieldName
                        If column.Caption = "UnAdjusted" Then
                            CType(grid.Columns("UnAdjusted"), GridViewDataColumn).DataItemTemplate = New MyHyperlinkTemplateunadj()
                        End If
                    End If
                Next

                Grd_ReferenceWiseOutstanding.Columns("AgeDate").Visible = False
                'DirectCast(Grd_ReferenceWiseOutstanding.Columns("AgeDate"), DevExpress.Web.GridViewDataTextColumn).Visible = False
            End If
        Catch ex As Exception

        End Try
    End Sub
    
    Protected Sub OnBef_DSReferenceWiseOut(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim Fa_Ledgerid As String
            Dim GvReferenceWiseOutstandingMaster As DevExpress.Web.ASPxGridView
            GvReferenceWiseOutstandingMaster = CType(sender, DevExpress.Web.ASPxGridView)

            'GvAgeingMaster.Columns.Clear()

            Fa_Ledgerid = GvReferenceWiseOutstandingMaster.GetMasterRowKeyValue

           
            Sql_DSDetOutstanding.SelectParameters("Date").DefaultValue = IIf(txtDate.Value = "", hidFinEndDate.Value, txtDate.Value)
           
            Sql_DSDetOutstanding.SelectParameters("FA_LedgerID").DefaultValue = Fa_Ledgerid
            Sql_DSDetOutstanding.SelectParameters("FA_BranchID").DefaultValue = IIf(cboBranch.SelectedValue = -1, "", cboBranch.SelectedValue)
            GvReferenceWiseOutstandingMaster.DataSourceID = "Sql_DSDetOutstanding"
            'GvAgeingMaster.DataBind()
            Dim ColLaieValue As Integer = Grd_ReferenceWiseOutstanding.GetRowValuesByKeyValue(GvReferenceWiseOutstandingMaster.GetMasterRowKeyValue, "LAIE")
            'If ColLaieValue = 65 Then
            '    GvReferenceWiseOutstandingMaster.Columns("ReceivedAmount").Caption = "Received Amount"
            'Else
            '    GvReferenceWiseOutstandingMaster.Columns("ReceivedAmount").Caption = "Paid Amount"
            'End If

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub btn_Export_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_Export.Click
        Try
            If Grd_ReferenceWiseOutstanding.VisibleRowCount > 0 Then
                Dim strSubscriber As String = ""
                Dim Strheading As String = ""
                Dim strReportName As String = ""
                Dim expDate As String = ""
                Dim ds As New System.Data.DataSet
                Dim strParam As String = ""
                strParam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchId"), 0)

                ds = dbac.fn_sp_DataSet("USP_S_10068_CompanyaddressExport", strParam)

                If ds.Tables(0).Rows().Count > 0 Then
                    If ds.Tables(0).Rows(0)("ComanyName") <> "" Then
                        strSubscriber &= ds.Tables(0).Rows(0)("ComanyName")
                    End If
                    If ds.Tables(0).Rows(0)("Address1") <> "" And ds.Tables(0).Rows(0)("Address2") <> "" Then
                        Strheading = ds.Tables(0).Rows(0)("Address1") & "," & ds.Tables(0).Rows(0)("Address2")
                    ElseIf ds.Tables(0).Rows(0)("Address1") = "" And ds.Tables(0).Rows(0)("Address2") <> "" Then
                        Strheading = ds.Tables(0).Rows(0)("Address2")
                    ElseIf ds.Tables(0).Rows(0)("Address1") <> "" And ds.Tables(0).Rows(0)("Address2") = "" Then
                        Strheading = ds.Tables(0).Rows(0)("Address1")
                    End If
                    If ds.Tables(0).Rows(0)("City") <> "" And ds.Tables(0).Rows(0)("Pincode") <> "" Then
                        Strheading &= "\par " & ds.Tables(0).Rows(0)("City") & "-" & ds.Tables(0).Rows(0)("Pincode")
                    ElseIf ds.Tables(0).Rows(0)("City") = "" And ds.Tables(0).Rows(0)("Pincode") <> "" Then
                        Strheading &= "\par " & ds.Tables(0).Rows(0)("Pincode")
                    ElseIf ds.Tables(0).Rows(0)("City") <> "" And ds.Tables(0).Rows(0)("Pincode") = "" Then
                        Strheading &= "\par " & ds.Tables(0).Rows(0)("City")
                    End If
                    strReportName = "Referencewise Outstanding Register"
                    expDate &= " As On : " + txtDate.Value

                    expDate &= " Branch : " + cboBranch.SelectedItem.Text

                    expDate &= " Outstandings : " + cboOutstandings.SelectedItem.Text


                    expDate &= " Show? : " + cboShow.SelectedItem.Text

                    If cboLedgerGroup.SelectedValue <> "-1" Then
                        expDate &= " Ledger Group : " + cboLedgerGroup.SelectedItem.Text
                    Else
                        expDate &= " Ledger Group : All "
                    End If

                    If usrctrlLedger.UsrCtrlText <> "" Then
                        expDate &= " Ledger : " + usrctrlLedger.UsrCtrlText
                        usrctrlLedger.UsrCtrl_AcceptChanges()
                    Else
                        expDate &= " Ledger : All "
                    End If

                    If usrctrlCustomer.UsrCtrlText <> "" Then
                        expDate &= " Customer Group : " + usrctrlCustomer.UsrCtrlText
                        usrctrlCustomer.UsrCtrl_AcceptChanges()
                    Else
                        expDate &= " Customer Group : All "
                    End If

                    If cboAgedefinition.SelectedValue <> "-1" Then
                        expDate &= " Age Definition : " + cboAgedefinition.SelectedItem.Text
                    Else
                        expDate &= " Age Definition : All "
                    End If

                    Dim ReportHeader As String

                    ReportHeader = "{\rtf1\ansi\ansicpg1252\deff0\deflang1033{\fonttbl{\f0\fnil\fcharset0 Times New Roman;}}\viewkind4\uc1\pard\qc\b\fs28 " & strSubscriber & "\fs32\par\b0\fs22 " & Strheading & "\par\fs10\par\b\fs24 " & strReportName & "\par\b0\fs20\par " & expDate & " \par\par}"
                    gvexport_ReferenceWiseOutStanding.ReportHeader = ReportHeader

                    If cboEMode.SelectedValue = 1 Then
                        Grd_ReferenceWiseOutstanding.SettingsDetail.ExportMode = DevExpress.Web.GridViewDetailExportMode.None
                    ElseIf cboEMode.SelectedValue = 2 Then
                        Grd_ReferenceWiseOutstanding.SettingsDetail.ExportMode = DevExpress.Web.GridViewDetailExportMode.All
                    End If

                    If cboExport.SelectedItem.Value = "1" Then
                        gvexport_ReferenceWiseOutStanding.WriteCsvToResponse()
                    ElseIf cboExport.SelectedItem.Value = "2" Then
                        gvexport_ReferenceWiseOutStanding.Landscape = True
                        gvexport_ReferenceWiseOutStanding.WritePdfToResponse()
                    ElseIf cboExport.SelectedItem.Value = "3" Then
                        gvexport_ReferenceWiseOutStanding.WriteXlsToResponse()
                    ElseIf cboExport.SelectedItem.Value = "4" Then
                        gvexport_ReferenceWiseOutStanding.Landscape = True
                        gvexport_ReferenceWiseOutStanding.WriteRtfToResponse()
                    End If
                End If
                End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    'Protected Sub Grd_AgeingOutstanding_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Grd_AgeingOutstanding.Init
    '    Try
    '        Dim GvAgeingMaster As DevExpress.Web.ASPxGridView
    '        GvAgeingMaster = CType(sender, DevExpress.Web.ASPxGridView)
    '        GvAgeingMaster.Columns.Clear()
    '        GvAgeingMaster.Dispose()
    '        GvAgeingMaster.DataBind()
    '    Catch ex As Exception

    '    End Try
    'End Sub


    Protected Sub Sql_DSReferenceWiseOutstanding_Selecting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.SqlDataSourceSelectingEventArgs) Handles Sql_DSReferenceWiseOutstanding.Selecting
        ' e.Command.CommandTimeout = 0
    End Sub
    Friend Class MyHyperlinkTemplate
        Implements ITemplate
        Public Sub InstantiateIn(ByVal container As Control) Implements ITemplate.InstantiateIn
            Dim link As New ASPxHyperLink()
            Dim gridContainer As GridViewDataItemTemplateContainer = CType(container, GridViewDataItemTemplateContainer)
            Dim keyvalues = gridContainer.KeyValue.ToString
            Dim ledger = gridContainer.Grid.GetRowValues(gridContainer.VisibleIndex, "Ledger Name")
            Dim FADate = gridContainer.Grid.GetRowValues(gridContainer.VisibleIndex, "AgeDate")

            link.NavigateUrl = String.Format("../FA_Reports/RP_FinYearWiseBooksAndLedgers.aspx?pathflag=2&TRFlag=1&FA_LedgerID={0}&FDate={1}&LedgerName={2}", keyvalues, FADate, ledger)
            link.Text = String.Format("{0}", ledger)
            link.Target = "_blank"
            container.Controls.Add(link)
        End Sub
    End Class
    Friend Class MyHyperlinkTemplateunadj
        Implements ITemplate
        Public Sub InstantiateIn(ByVal container As Control) Implements ITemplate.InstantiateIn
            Dim link As New ASPxHyperLink()
            Dim gridContainer As GridViewDataItemTemplateContainer = CType(container, GridViewDataItemTemplateContainer)
            Dim keyvalues = gridContainer.KeyValue.ToString
            Dim ledger = gridContainer.Grid.GetRowValues(gridContainer.VisibleIndex, "Ledger Name")
            Dim FADate = gridContainer.Grid.GetRowValues(gridContainer.VisibleIndex, "AgeDate")
            Dim UnAdj = gridContainer.Grid.GetRowValues(gridContainer.VisibleIndex, "UnAdjusted")
          
            link.NavigateUrl = String.Format("../FA/TN_TransactionReconciliation.aspx?FA_LedgerID={0}&FDate={1}&LedgerName={2}", keyvalues, FADate, ledger)
            'link.Text = String.Format("{0}", UnAdj, "#,##0.00")
            Dim CultureInfo = New CultureInfo("hi-IN")
            Dim parsed = Decimal.Parse(UnAdj, CultureInfo.InvariantCulture)
            link.Text = String.Format(CultureInfo, "{0:N}", parsed)
            'String.Format(hindi, "{0:c}", parsed)
            link.Target = "_blank"
            container.Controls.Add(link)
            If UnAdj > 0 Then
                link.Enabled = True
            Else
                link.Enabled = False
            End If
        End Sub
    End Class
    Protected Sub fnColor(ByVal sender As Object, ByVal e As ASPxGridViewTableRowEventArgs)
        If e.GetValue("BalAmount") < 0 Then
            e.Row.ForeColor = System.Drawing.Color.Blue
        Else
            e.Row.ForeColor = System.Drawing.Color.Black
        End If
    End Sub

    Protected Sub Grd_DetReferenceWiseOutstanding_SummaryDisplayText(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewSummaryDisplayTextEventArgs) Handles Grd_ReferenceWiseOutstanding.SummaryDisplayText
        Dim HiIn As CultureInfo = New CultureInfo("HI-In")
        If e.Item.FieldName = "BalAmount" Then
            If e.Value Is DBNull.Value Then
                e.Text = "0.00"

            Else
                If e.Item.FieldName = "BalAmount" Then
                    Dim price As Decimal = Convert.ToDecimal(e.Value)

                    Dim pre As Integer = e.Value.ToString.IndexOf(".") + 1
                    If e.Value = "0" Then
                        e.Text = "0.00"


                    Else
                        If e.Value.ToString.Substring(pre) = "0000" Or pre = 0 Then
                            e.Text = String.Format(HiIn, "Net Balance: {0:#,#.00;;""}", price)

                        Else
                            If e.Value.ToString.Substring(pre + 1) = "0" Or e.Value.ToString.Substring(pre + 1) = "" Then
                                e.Text = String.Format(HiIn, "Net Balance: {0:#,#.#0;;""}", price)

                            Else
                                e.Text = String.Format(HiIn, "Net Balance: {0:#,#.##;;""}", price)

                            End If
                        End If
                    End If
                End If
            End If
        End If
    End Sub
End Class
