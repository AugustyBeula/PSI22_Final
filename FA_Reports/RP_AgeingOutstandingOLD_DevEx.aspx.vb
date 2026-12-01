Imports System.Data
Imports DevExpress.Web
Imports System.Globalization
Imports DevExpress.Utils
Imports DevExpress.XtraPrinting
Imports DevExpress.Data

Partial Class FA_Reports_RP_AgeingOutstandingOLD_DevEx
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim strparam As String
    Dim strfinyear As String
    Dim strCompAddress As String = ""
    Dim ds As New DataSet


    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If

            If Not Session("FinYear") Is Nothing Then
                hidFinStartDate.Value = Format(DateSerial(Session("FinYear"), 4, 1), "dd-MMM-yyyy")
                hidFinEndDate.Value = Format(DateSerial(Session("FinYear") + 1, 3, 31), "dd-MMM-yyyy")
            End If

            'usrctrlCustomer.UsrCtrlValue = hidCusGroupLedgerID.Value
            usrctrlCustomer.UsrCtrlText = hidCusGroupLedger.Value
            usrctrlCustomer.UsrCtrl_AcceptChanges()

            'usrctrlLedger.UsrCtrlText = hidLedger.Value
            'usrctrlLedger.UsrCtrlValue = hidLedgerID.Value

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


            End If


            Session("Fdate") = txtDate.Value
            Grd_AgeingOutstandingOLD.DataBind()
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
        dbac.ModuleId = ModuleRights.ModuleEnumtype.FA_AGEINGOUTSTANDINGS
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

            hidrights.Value = dbac.fn_Get2DTString(ds.Tables("ModulesUserRights"), ds.Tables("ModulesUserRights1"), ds.Tables("ModulesUserRights2"), Session("isSupervisor"))
            Dim strRights As String = hidrights.Value
            Dim arRights = strRights.Split("_")
            If arRights(3) = "N" Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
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

            Grd_AgeingOutstandingOLD.AutoGenerateColumns = True
            Sql_DSAgeingOutstandingOLD.SelectParameters("CompanyID").DefaultValue = Session("companyid")
            Sql_DSAgeingOutstandingOLD.SelectParameters("FA_BranchID").DefaultValue = IIf(cboBranch.SelectedValue = -1, "", cboBranch.SelectedValue)
            Sql_DSAgeingOutstandingOLD.SelectParameters("Date").DefaultValue = IIf(txtDate.Value = "", hidFinEndDate.Value, txtDate.Value)
            Sql_DSAgeingOutstandingOLD.SelectParameters("Basic_FA_LedgerTypeID").DefaultValue = IIf(cboShow.SelectedValue = -1, "", cboShow.SelectedValue)
            Sql_DSAgeingOutstandingOLD.SelectParameters("FA_LedgerGroupID").DefaultValue = IIf(cboLedgerGroup.SelectedValue = -1, "", cboLedgerGroup.SelectedValue)
            Sql_DSAgeingOutstandingOLD.SelectParameters("FA_LedgerID").DefaultValue = ""
            Sql_DSAgeingOutstandingOLD.SelectParameters("FA_LedgerName").DefaultValue = txtLedgerName.Text
            Sql_DSAgeingOutstandingOLD.SelectParameters("Outstandings").DefaultValue = cboOutstandings.SelectedValue

            'Sql_DSAgeingOutstanding.SelectParameters("CustomerGroupID").DefaultValue = hidCusGroupLedgerID.Value
            Sql_DSAgeingOutstandingOLD.SelectParameters("CustGroup").DefaultValue = hidCusGroupLedger.Value
            Sql_DSAgeingOutstandingOLD.SelectParameters("AgeBucketID").DefaultValue = IIf(cboAgedefinition.SelectedValue = -1, "", cboAgedefinition.SelectedValue)



        Catch ex As Exception

        End Try
    End Sub

    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click

        Grd_AgeingOutstandingOLD.SettingsPager.Visible = True
        cboExport.SelectedValue = 1
        Sb_Clear()
        Grd_AgeingOutstandingOLD.FilterExpression = ""
        Grd_AgeingOutstandingOLD.FilterEnabled = False
        Grd_AgeingOutstandingOLD.ClearSort()
        Grd_AgeingOutstandingOLD.PageIndex = 0
        Grd_AgeingOutstandingOLD.FilterEnabled = False

        Grd_AgeingOutstandingOLD.DataSourceID = "Sql_DSAgeingOutstandingOLD"
        Sb_LoadReport()
        Grd_AgeingOutstandingOLD.DataBind()

        Grd_AgeingOutstandingOLD.Columns("CompanyID").Visible = False
        Grd_AgeingOutstandingOLD.Columns("FA_LedgerID").Visible = False

        Grd_AgeingOutstandingOLD.Columns("LedgerName").Width = 400

        If cboOrderBy.SelectedValue = 1 Then
            Grd_AgeingOutstandingOLD.SortBy(Grd_AgeingOutstandingOLD.Columns("LedgerName"), DevExpress.Data.ColumnSortOrder.Ascending)
        ElseIf cboOrderBy.SelectedValue = 2 Then
            Grd_AgeingOutstandingOLD.SortBy(Grd_AgeingOutstandingOLD.Columns("Total"), DevExpress.Data.ColumnSortOrder.Ascending)
        ElseIf cboOrderBy.SelectedValue = 3 Then
            Grd_AgeingOutstandingOLD.SortBy(Grd_AgeingOutstandingOLD.Columns("Total"), DevExpress.Data.ColumnSortOrder.Descending)
        End If

        For Each column As GridViewColumn In Grd_AgeingOutstandingOLD.Columns
            Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
            If col IsNot Nothing Then
                For inti As Integer = 0 To Grd_AgeingOutstandingOLD.VisibleRowCount - 1
                    Dim value As Object = Grd_AgeingOutstandingOLD.GetRowValues(inti, col.FieldName)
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

    Protected Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        Try
            SetDefaultDate()
            Sb_Clear()
            Sb_AutoClear()
            cboBranch.SelectedValue = Session("BranchID")
            cboLedgerGroup.SelectedValue = -1
            cboOutstandings.SelectedValue = 1
            cboShow.SelectedValue = -1
            cboOrderBy.SelectedValue = 1
            txtLedgerName.Text = ""
            hidLedger.Value = ""
            hidLedgerID.Value = ""
            lblerrmsg.Text = ""
            cboExport.SelectedValue = 1
            cboAgedefinition.SelectedValue = -1
            Grd_AgeingOutstandingOLD.PageIndex = 0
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


            Grd_AgeingOutstandingOLD.DetailRows.CollapseAllRows()
            Grd_AgeingOutstandingOLD.FilterEnabled = False
            Grd_AgeingOutstandingOLD.FilterExpression = ""
            Dim i As Integer
            For i = 0 To Grd_AgeingOutstandingOLD.Columns.Count - 1
                Grd_AgeingOutstandingOLD.UnGroup(Grd_AgeingOutstandingOLD.Columns(i))
            Next
            'For i = 0 To gvwSalesOrderReport.Columns.Count - 1
            '    gvwSalesOrderReport.Columns(i).Visible = True
            '    gvwSalesOrderReport.Columns(i).VisibleIndex = i
            'Next
            Grd_AgeingOutstandingOLD.PageIndex = 0
            'Grd_AgeingOutstanding.Dispose()
            'Sb_LoadReport()
            Grd_AgeingOutstandingOLD.SettingsDetail.ShowDetailRow = False
            Grd_AgeingOutstandingOLD.SettingsPager.Visible = False

        Catch ex As Exception

        End Try
    End Sub
    Protected Sub Sb_Clear()
        If Grd_AgeingOutstandingOLD.Columns.Count > 0 Then
            Grd_AgeingOutstandingOLD.Columns.Clear()
            Grd_AgeingOutstandingOLD.PageIndex = 0
            Grd_AgeingOutstandingOLD.DataSourceID = ""
            Grd_AgeingOutstandingOLD.DataBind()
        End If
    End Sub



    Protected Sub Grd_AgeingOutstandingOLD_CustomColumnDisplayText(sender As Object, e As ASPxGridViewColumnDisplayTextEventArgs) Handles Grd_AgeingOutstandingOLD.CustomColumnDisplayText
        Dim HiIn As CultureInfo = New CultureInfo("hi-In")

        'If e.Value Is DBNull.Value Then
        '    e.DisplayText = "0.00"
        '    If e.Column.FieldName = "<=30" Or e.Column.FieldName = "1-30" Then
        '    End If
        'Else
        '    If e.Column.FieldName = "<=30" Or e.Column.FieldName = "1-30" Then
        '        Dim Price As Decimal
        '        Price = Convert.ToDecimal(e.Value)
        '        Dim Pre As Int16
        '        Pre = Price.ToString.IndexOf(".") + 1
        '        If e.Value = "0" Then
        '            e.DisplayText = "0.00"
        '        ElseIf e.Value.ToString.Substring(Pre) = "0000" Or Pre = 0 Then
        '            e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", Price)
        '        Else
        '            If e.Value.ToString.Substring(Pre + 1) = "0" Or e.Value.ToString.Substring(Pre + 1) = "" Then
        '                e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
        '            Else
        '                e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", Price)
        '            End If
        '        End If
        '    End If
        'End If



        'If e.Value Is DBNull.Value Then
        '    If e.Column.FieldName = "31-60" Then
        '        e.DisplayText = "0.00"
        '    End If

        'Else
        '    If e.Column.FieldName = "31-60" Then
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


        'If e.Value Is DBNull.Value Then
        '    If e.Column.FieldName = "61-88" Then
        '        e.DisplayText = "0.00"
        '    End If

        'Else
        '    If e.Column.FieldName = "61-88" Then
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

        'If e.Value Is DBNull.Value Then
        '    If e.Column.FieldName = ">=89" Then
        '        e.DisplayText = "0.00"
        '    End If

        'Else
        '    If e.Column.FieldName = ">=89" Then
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

        'If e.Value Is DBNull.Value Then
        '    If e.Column.FieldName = "Total" Then
        '        e.DisplayText = "0.00"
        '    End If

        'Else
        '    If e.Column.FieldName = "Total" Then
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
            If e.Column.FieldName <> "LedgerName" Then
                e.DisplayText = "0.00"
            End If

        Else
            If e.Column.FieldName <> "LedgerName" Then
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

        'Grd_AgeingOutstandingOLD.TotalSummary.Clear()
        'For Each column As GridViewDataColumn In Grd_AgeingOutstandingOLD.Columns
        '    Dim summaryItemType As DevExpress.Data.SummaryItemType = DevExpress.Data.SummaryItemType.Custom
        '    Dim Name As String = column.FieldName

        '    If column.FieldName = "LedgerName" Then
        '        summaryItemType = DevExpress.Data.SummaryItemType.Count
        '    Else
        '        summaryItemType = DevExpress.Data.SummaryItemType.Sum
        '    End If

        '    ' Clear existing total summaries for the column
        '    'Grd_AgeingOutstandingOLD.TotalSummary.Clear()

        '    Dim totalSummaryItem As ASPxSummaryItem = New ASPxSummaryItem(column.FieldName, summaryItemType)

        '    ' Customize display format if needed
        '    If column.FieldName = "LedgerName" Then
        '        totalSummaryItem.DisplayFormat = "Total :"
        '    Else
        '        totalSummaryItem.DisplayFormat = "{0:n2}"
        '        'totalSummaryItem.DisplayFormat = "{0:#,##,##,##0.00}"
        '        'totalSummaryItem.DisplayFormat = "{0:#,#.#0;;""}"
        '    End If


        '    ' Set the column where the summary should be displayed
        '    totalSummaryItem.ShowInColumn = Name

        '    ' Add the total summary item to the collection
        '    Grd_AgeingOutstandingOLD.TotalSummary.Add(totalSummaryItem)
        'Next

    End Sub


    Protected Sub btn_Export_Click(sender As Object, e As EventArgs) Handles btn_Export.Click
        Try
            gvExport_AgeingOutstanding.GridViewID = "Grd_AgeingOutstandingOLD"
            gvExport_AgeingOutstanding.FileName = "Ageing Outstanding OLD DevEx"



            If cboExport.SelectedItem.Value = "1" Then
                gvExport_AgeingOutstanding.Landscape = True
                gvExport_AgeingOutstanding.PageHeader.Right = String.Format("{0}  {1}", DateTime.Now.ToString("dd-MMM-yyyy"), DateTime.Now.ToString(" h:mm tt"))
                gvExport_AgeingOutstanding.PageFooter.Right = "[Page # of Pages #]"
                gvExport_AgeingOutstanding.WritePdfToResponse()
            ElseIf cboExport.SelectedItem.Value = "2" Then
                gvExport_AgeingOutstanding.Landscape = True
                'Dim opts As XlsExportOptions = New XlsExportOptions()
                'opts.Suppress256ColumnsWarning = True
                'gvExport_SalesOrder.WriteXlsToResponse(opts)

                Dim options As New DevExpress.XtraPrinting.XlsxExportOptionsEx
                options.ExportType = DevExpress.Export.ExportType.WYSIWYG
                options.SuppressMaxColumnsWarning = True
                options.TextExportMode = TextExportMode.Text
                gvExport_AgeingOutstanding.WriteXlsxToResponse(options)

            End If



        Catch ex As Exception

        End Try
    End Sub


    Protected Sub btn_Export_Load(sender As Object, e As EventArgs) Handles btn_Export.Load
        Try

            Dim dsPrincipalAddr As New DataSet
            Dim Address As String = ""
            Dim PrincipalAddress As String = ""
            Dim Strheading As String = ""
            Dim str As String = ""
            Dim strName As String = ""
            Dim strReportName As String = ""
            Dim strSubscriber As String = ""
            Dim strparam As String = ""
            strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchId"), 0)

            dsPrincipalAddr = dbac.fn_sp_DataSet("USP_S_10067_S_CompanyaddressExport", strparam)

            If dsPrincipalAddr.Tables(0).Rows().Count > 0 Then
                If dsPrincipalAddr.Tables(0).Rows(0)("ComanyName") <> "" Then
                    strSubscriber &= dsPrincipalAddr.Tables(0).Rows(0)("ComanyName")
                End If
                If dsPrincipalAddr.Tables(0).Rows(0)("Address1") <> "" And dsPrincipalAddr.Tables(0).Rows(0)("Address2") <> "" Then
                    Strheading = dsPrincipalAddr.Tables(0).Rows(0)("Address1") & "," & dsPrincipalAddr.Tables(0).Rows(0)("Address2")
                ElseIf dsPrincipalAddr.Tables(0).Rows(0)("Address1") = "" And dsPrincipalAddr.Tables(0).Rows(0)("Address2") <> "" Then
                    Strheading = dsPrincipalAddr.Tables(0).Rows(0)("Address2")
                ElseIf dsPrincipalAddr.Tables(0).Rows(0)("Address1") <> "" And dsPrincipalAddr.Tables(0).Rows(0)("Address2") = "" Then
                    Strheading = dsPrincipalAddr.Tables(0).Rows(0)("Address1")
                End If
                If dsPrincipalAddr.Tables(0).Rows(0)("City") <> "" And dsPrincipalAddr.Tables(0).Rows(0)("Pincode") <> "" Then
                    Strheading &= "\par " & dsPrincipalAddr.Tables(0).Rows(0)("City") & "-" & dsPrincipalAddr.Tables(0).Rows(0)("Pincode")
                ElseIf dsPrincipalAddr.Tables(0).Rows(0)("City") = "" And dsPrincipalAddr.Tables(0).Rows(0)("Pincode") <> "" Then
                    Strheading &= "\par " & dsPrincipalAddr.Tables(0).Rows(0)("Pincode")
                ElseIf dsPrincipalAddr.Tables(0).Rows(0)("City") <> "" And dsPrincipalAddr.Tables(0).Rows(0)("Pincode") = "" Then
                    Strheading &= "\par " & dsPrincipalAddr.Tables(0).Rows(0)("City")
                End If
            End If

            strReportName = "Ageing Outstanding OLD"
            Dim expVno As String
            expVno = ""

            If txtDate.Value <> "" Then
                expVno &= " As on Date : " + txtDate.Value + ", "
            End If

            If cboBranch.SelectedValue <> "-1" Then
                expVno &= " Branch : " + cboBranch.SelectedItem.Text + ", "
            End If


            expVno &= " Outstandings : " + cboOutstandings.SelectedItem.Text + ", "

            If cboShow.SelectedValue <> "-1" Then
                expVno &= " Show : " + cboShow.SelectedItem.Text + ", "
            End If

            If cboLedgerGroup.SelectedValue <> "-1" Then
                expVno &= " Ledger Group : " + cboLedgerGroup.SelectedItem.Text + ", "
            End If


            If txtLedgerName.Text <> "" Then
                expVno &= " Ledger : " + txtLedgerName.Text + ", "
            Else
                expVno &= " Ledger : " + txtLedgerName.Text + ", "
            End If


            If usrctrlCustomer.UsrCtrlText <> "" Then
                expVno &= " Customer Group : " + usrctrlCustomer.UsrCtrlText + ", "
            Else
                expVno &= " Customer Group: " + usrctrlCustomer.UsrCtrlText + ", "
            End If

            If cboAgedefinition.SelectedValue <> "-1" Then
                expVno &= " Age Definition : " + cboAgedefinition.SelectedItem.Text
            End If

            expVno &= " Order By : " + cboOrderBy.SelectedItem.Text + ", "


            Dim ReportHeader As String
            ReportHeader = "{\rtf1\ansi\ansicpg1252\deff0\deflang1033{\fonttbl{\f0\fnil\fcharset0 Times New Roman;}}\viewkind4\uc1\pard\qc\b\fs28 " & strSubscriber & "\fs32\par\b0\fs22 " & Strheading & "\par\fs10\par\b\fs24 " & strReportName & "\par\b0\fs20\par " & expVno & " \par\par}"
            gvExport_AgeingOutstanding.ReportHeader = ReportHeader

        Catch ex As Exception

        End Try
    End Sub


    Protected Sub Grd_AgeingOutstandingOLD_HtmlDataCellPrepared(sender As Object, e As ASPxGridViewTableDataCellEventArgs) Handles Grd_AgeingOutstandingOLD.HtmlDataCellPrepared

        If e.DataColumn.FieldName = "LedgerName" Then
            Dim strDate As String = txtDate.Value
            Dim LedgerName As String = e.GetValue("LedgerName")
            Dim EncodedLedgerName As String = HttpUtility.UrlEncode(LedgerName)
            Dim BranchId As String = IIf(cboBranch.SelectedValue = -1, "", cboBranch.SelectedValue)
            Dim toDate As String = Format(CDate(strDate), "dd-MMM-yyyy")
            Dim url As String = String.Format("../FA_Reports/RP_FinYearWiseBooksAndLedgers.aspx?AOpathflag=3&LedgerName={0}&BranchID={1}&ToDate={2}&FALFlag=1", EncodedLedgerName, BranchId, toDate)
            e.Cell.Text = String.Format("<a href='{0}' target='_blank'>{1}</a>", url, LedgerName)
        End If



        If e.DataColumn.FieldName = "LedgerName" Then
            e.Cell.Style("word-wrap") = "break-word"
        End If



    End Sub

    'Protected Sub Grd_AgeingOutstandingOLD_HtmlRowPrepared(sender As Object, e As ASPxGridViewTableRowEventArgs) Handles Grd_AgeingOutstandingOLD.HtmlRowPrepared
    '    Try
    '        If e.RowType <> GridViewRowType.Data Then
    '            Return
    '        End If

    '        Dim ledgername As String = ""
    '        If e.GetValue("LedgerName") Is DBNull.Value Then
    '            ledgername = ""
    '        ElseIf e.GetValue("LedgerName") = "Total" Then
    '            ledgername = e.GetValue("LedgerName")
    '        End If

    '        If ledgername <> "" Then
    '            e.Row.Font.Bold = True
    '        Else
    '            e.Row.Font.Bold = False
    '        End If

    '    Catch ex As Exception

    '    End Try
    'End Sub




    'Protected Sub Grd_AgeingOutstandingOLD_SummaryDisplayText(sender As Object, e As ASPxGridViewSummaryDisplayTextEventArgs) Handles Grd_AgeingOutstandingOLD.SummaryDisplayText
    '    If e.Item.FieldName <> "LedgerName" Then
    '        Dim price As Decimal = Convert.ToDecimal(e.Value)
    '        Dim HiIn As CultureInfo = New CultureInfo("hi-IN")

    '        Dim Pre As Int16 = price.ToString().IndexOf(".") + 1
    '        If price = 0 Then
    '            e.Text = "0.00"
    '        Else
    '            If price.ToString().Substring(Pre) = "0000" Or Pre = 0 Then
    '                e.Text = String.Format(HiIn, "{0:#,#.00;;""}", price)
    '            Else
    '                If price.ToString().Substring(Pre + 1) = "0" Or price.ToString().Substring(Pre + 1) = "" Then
    '                    e.Text = String.Format(HiIn, "{0:#,#.#0;;""}", price)
    '                Else
    '                    e.Text = String.Format(HiIn, "{0:#,#.##;;""}", price)
    '                End If
    '            End If
    '        End If
    '    End If


    'End Sub
    Protected Sub Grd_AgeingOutstandingOLD_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles Grd_AgeingOutstandingOLD.DataBound
        Try
            For Each c As GridViewDataColumn In Grd_AgeingOutstandingOLD.Columns
                c.Grid.Columns(0).CellStyle.HorizontalAlign = HorizontalAlign.Left
                c.Grid.Columns(1).CellStyle.HorizontalAlign = HorizontalAlign.Left
                c.Grid.Columns(2).CellStyle.HorizontalAlign = HorizontalAlign.Right
            Next c

            Grd_AgeingOutstandingOLD.TotalSummary.Clear()

            Dim totalSummary As ASPxSummaryItem = New ASPxSummaryItem()
            For Each column As GridViewColumn In Grd_AgeingOutstandingOLD.Columns
                Dim dataColumn As GridViewDataColumn = CType(column, GridViewDataColumn)
                Dim FieldName As String = dataColumn.FieldName
                Dim FieldIndex As Integer = dataColumn.Index
                If TypeOf column Is GridViewDataColumn Then

                    If (FieldIndex <> 1) Then
                        Grd_AgeingOutstandingOLD.TotalSummary.Add(SummaryItemType.Sum, FieldName).DisplayFormat = "{0:n2}"
                        Grd_AgeingOutstandingOLD.GroupSummary.Add(SummaryItemType.Sum, FieldName).ShowInGroupFooterColumn = FieldName
                    ElseIf (FieldIndex = 1) Then
                        Grd_AgeingOutstandingOLD.TotalSummary.Add(SummaryItemType.Count, FieldName).DisplayFormat = "Grand Total"
                        Grd_AgeingOutstandingOLD.GroupSummary.Add(SummaryItemType.Count, FieldName).ShowInGroupFooterColumn = FieldName
                    End If

                End If
            Next column
        Catch ex As Exception
        End Try
    End Sub
End Class
