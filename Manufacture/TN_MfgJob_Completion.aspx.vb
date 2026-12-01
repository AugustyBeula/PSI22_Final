Imports System
Imports System.Data
Imports DBAccess.DBAccess
Imports System.Collections
Imports System.Collections.Generic
Imports DevExpress.Web
Partial Class Manufacture_TN_MfgJob_Completion
    Inherits System.Web.UI.Page
    Dim total As Decimal = 0
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim dsUR As New DataSet
    Dim dt_tbl As New DataTable
    Dim dtJobComp As Date
    Dim ds As New DataSet
    Dim dtConsGrid As New DataTable
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            Dim dt_tbl As New DataTable
            Dim dsOptions As New DataSet
            Dim strpram As String
            Dim DtJbDt As Date


            Session("ManufacturIndex") = 16
            Me.RegisterStartupScript("CompletionDate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDate',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
            'Me.RegisterStartupScript("close", "<script language='javascript'>fnCtrlvisible();</script>")


            sb_ModuleDet()
            Dim btnClear As HtmlInputButton
            btnClear = CType(AMDVC.FindControl("btnClear"), HtmlInputButton)
            btnClear.Style("display") = "none"
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            hidmode.Value = "1"
            Me.RegisterStartupScript("close1", "<script language='javascript'>fnload(1);</script>")

            hid_GridFormat.Value = dbac.fnFormatGridVer1("GD_JCConsumableCost", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))

            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrNme As New ArrayList
            'User Rights
            modRights.sb_RightsProc(astrSql, astrNme, astrData, dbac.ModuleId, Session("empid"))

            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)

            strpram = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Request.QueryString("id"), 1)
            strpram &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, cboJobItem.SelectedValue, 0)
            dsOptions = dbac.fn_sp_DataSet("SP_02614_S_JobStatus", strpram)
            If Not dsOptions Is Nothing Then
                If dsOptions.Tables.Count > 0 Then
                    If dsOptions.Tables(0).Rows.Count > 0 Then
                        hidJobStatus.Value = IIf(IsDBNull(dsOptions.Tables(0).Rows(0)("JobStatus")), 0, dsOptions.Tables(0).Rows(0)("JobStatus"))
                        hidFormStatus.Value = IIf(IsDBNull(dsOptions.Tables(1).Rows(0)("FormStatus")), 0, dsOptions.Tables(1).Rows(0)("FormStatus"))
                        hidIsApproved.Value = IIf(IsDBNull(dsOptions.Tables(0).Rows(0)("IsApproved")), 0, dsOptions.Tables(0).Rows(0)("IsApproved"))
                        DtJbDt = IIf(IsDBNull(dsOptions.Tables(0).Rows(0)("JobDate")), 0, dsOptions.Tables(0).Rows(0)("JobDate"))
                        dtJobComp = IIf(IsDBNull(dsOptions.Tables(0).Rows(0)("JobCompDt")), 0, dsOptions.Tables(0).Rows(0)("JobCompDt"))
                        hidJobDt.Value = Format(DtJbDt, "dd-MMM-yyyy")
                        UpdatePanelHidden.Update()
                    End If
                End If
            End If

            If Not ds Is Nothing Then
                sb_Rights()
            End If



            ' If Page.IsPostBack Then Exit Sub

            If Page.IsPostBack = False Then
                'sbAddConsumableGridColumns()
                Dim btnUpdate As HtmlInputButton
                btnUpdate = CType(AMDVC.FindControl("btnMod"), HtmlInputButton)
                'Job Item dropdown fill 24-Jun-2015 umai
                Dim strparam As String
                Dim dsJobItem As New DataSet
                If Request.QueryString("id") <> "" Then
                    strparam = ""
                    strparam = dbac.fn_concat("JobId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("id"), 0)
                    dsJobItem = dbac.fn_sp_DataSet("USP_20351_S_RawMatrJobStages", strparam)
                    dbac.sb_SelectInAssign_SI(cboJobItem, "Name", "ItemId", dsJobItem.Tables(0))
                    cboJobItem.SelectedValue = -1
                    'cboJobItem.SelectedValue = -1
                    'If (cboJobItem.Items.Count > 2) Then
                    '    cboJobItem.SelectedValue = -1
                    'Else
                    '    cboJobItem.SelectedIndex = 1
                    'End If                
                End If
                gvwSummary.Enabled = True
                '
                'If hidFormStatus.Value = 0 Then
                '    btnCanclCompletion.Enabled = False
                '    'btnPrint.Enabled = False
                '    btnUpdate.Disabled = True
                '    Me.RegisterStartupScript("close1", "<script language='javascript'>fnload(1);</script>")
                '    gvwSummary.Enabled = False
                '    btnNew.Enabled = False
                '    gvwProductionExpenses.Enabled = False
                '    divcompdt.Style.Add("display", "none")

                'Else
                '    If hidIsApproved.Value = 1 Then
                '        btnUpdate.Disabled = False
                '    Else
                '        btnUpdate.Disabled = True
                '    End If

                '    If hidJobStatus.Value = 0 Then
                '        btnCanclCompletion.Enabled = False
                '        btnPrint.Enabled = False
                '        btnNew.Enabled = True
                '    Else
                '        btnUpdate.Disabled = True
                '        btnPrint.Enabled = True
                '        btnNew.Enabled = False
                '    End If
                'End If
                'UpdatePanelCtrl.Update()
                ctrlEnable()

                Disable_AMDV()


                If Not Request.QueryString("id") Is Nothing Then
                    hidid.Value = Request.QueryString("id")
                Else
                    hidid.Value = "0"
                End If
                SetDefaultDate(hidJobStatus.Value)
            End If
            btnCanclCompletion.Attributes.Add("onclick", "return fnCall('delete');")
            btnPrint.Attributes.Add("onclick", "return getPdf();")
            sb_ProductionExpensesLoad()

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Public Sub sb_RightsProc(ByRef ArSQL As ArrayList, ByRef ArTblNm As ArrayList, ByRef ArParam As ArrayList, ByVal Moduleid As String, ByVal empid As Integer)
        Dim strparam As String = ""
        ArSQL.Add("SP_00261_S_UserRights")
        ArTblNm.Add("ModulesUserRights")
        strparam = dbac.fn_concat("ModuleId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Moduleid, 1)
        strparam &= dbac.fn_concat("ExecutiveId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, empid, 0)
        ArParam.Add(strparam)
    End Sub
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.MFGJOBCOMPLETION
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)

        Dim ArSQL As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim ArTblNm As ArrayList = New ArrayList()
        Dim strparam As String = ""
        modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
        dsUR = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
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

            Dim HidRights As HiddenField = CType(AMDVC.FindControl("hid_Rights"), HiddenField)
            HidRights.Value = dbac.fn_Get2DTString(ds.Tables("ModulesUserRights"), ds.Tables("ModulesUserRights1"), ds.Tables("ModulesUserRights2"), Session("isSupervisor"))
            Dim strRights As String = HidRights.Value
            Dim arRights = strRights.Split("_")
            Dim strDateRights As String = arRights(ConfigurationManager.AppSettings("dtRightsIndex"))

            'If (strDateRights.ToLower = "y") Then
            '    'divcompdt.Style.Add("Display", "table-cell")
            '    'divInsdt.Style.Add("Display", "table-cell")
            'Else
            '    'divcompdt.Style.Add("Display", "none")
            '    divInsdt.Style.Add("Display", "none")
            'End If

            'If (arRights(6).ToLower = "y") Then
            '    hidreateoverride.Value = "1"
            'Else
            '    hidreateoverride.Value = "0"
            'End If

            'If (arRights(5).ToLower = "y") Then
            '    hidqtyoverride.Value = "1"
            'Else
            '    hidqtyoverride.Value = "0"
            'End If


            If (HidRights.Value.Trim = "") Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Private Sub SetDefaultDate(ByVal jobStatus As Integer)
        Dim odteFrom As Date
        odteFrom = DateAndTime.Now.ToString("dd-MMM-yyyy")
        hidCurDt.Value = Format(odteFrom, "dd-MMM-yyyy")
        If jobStatus = 1 Then
            txtDate.Text = Format(dtJobComp, "dd-MMM-yyyy")
        Else
            txtDate.Text = odteFrom.ToString("dd-MMM-yyyy")
        End If
    End Sub
    Public Sub sb_ProductionExpensesLoad()
        Dim ds As New DataSet
        total = 0
        Dim strparam As String
        strparam = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidid.Value, 1)
        strparam &= dbac.fn_concat("ItemId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboJobItem.SelectedValue, 0)
        ds = dbac.fn_sp_DataSetTblNm("sp_05421_s_ProductionExpenses", strparam, "tblProductionExpenses")
        Session("dtProductionExpenses") = ds.Tables("tblProductionExpenses")
        gvwProductionExpenses.DataSource = ds
        gvwProductionExpenses.DataBind()
        uplProExp.Update()
    End Sub
    Protected Sub gvwProductionExpenses_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvwProductionExpenses.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim lblValue As Label = DirectCast(e.Row.FindControl("lblValue"), Label)
            Dim value As Decimal = Decimal.Parse(lblValue.Text)
            total = total + value
        End If
        If e.Row.RowType = DataControlRowType.Footer Then
            Dim lblTotValue As Label = DirectCast(e.Row.FindControl("lblTotValue"), Label)
            lblTotValue.Text = total.ToString()
        End If
    End Sub

    Protected Sub hidSummaryChange_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidSummaryChange.ValueChanged
        grdCConsumableCostGrid.gridFill()
        UpdatePanelSecond.Update()
        hidSummaryFlag.Value = "0"
        upnlSummaryFlag.Update()
        Disable_AMDV()
    End Sub

    'Protected Sub btnNew_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnNew.Click
    '    Try
    '        'Response.Redirect("../Manufacture/TN_Production_Expenses.aspx")
    '        Response.Redirect("../Manufacture/TN_ProductionDetails.aspx")
    '    Catch ex As Exception
    '        CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
    '    End Try

    'End Sub
    Sub Disable_AMDV()
        Dim btnDelete As HtmlInputButton
        btnDelete = CType(AMDVC.FindControl("btnDel"), HtmlInputButton)
        btnDelete.Style.Add("display", "none")
        Dim btnlist As HtmlInputButton
        btnlist = CType(AMDVC.FindControl("btnSearch"), HtmlInputButton)
        btnlist.Style.Add("display", "none")
        Dim btnreport As HtmlInputButton
        btnreport = CType(AMDVC.FindControl("btnReport"), HtmlInputButton)
        btnreport.Style.Add("display", "none")
        Dim btnPrint As HtmlInputButton
        btnPrint = CType(AMDVC.FindControl("btnPrint"), HtmlInputButton)
        btnPrint.Style.Add("display", "none")
        UpdatePanelCtrl.Update()
    End Sub
    Protected Sub hidcancelcompletion_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Disable_AMDV()

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Protected Sub btnPrint_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnPrint.Click
        Dim btnUpdate As HtmlInputButton
        btnUpdate = CType(AMDVC.FindControl("btnMod"), HtmlInputButton)
        btnUpdate.Style.Add("display", "none")
        UpdatePanelCtrl.Update()
    End Sub

    'Protected Sub btnCanclCompletion_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCanclCompletion.Click
    '    Dim btnUpdate As HtmlInputButton
    '    btnUpdate = CType(AMDVC.FindControl("btnMod"), HtmlInputButton)
    '    btnUpdate.Disabled = False

    '    UpdatePanelCtrl.Update()
    'End Sub

    Protected Sub hidrefresh_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidrefresh.ValueChanged
        grdCConsumableCostGrid.gridFill()
        UpdatePanelSecond.Update()
    End Sub

    Protected Sub hidJobItem_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidJobItem.ValueChanged
        Dim dtSessConsuGrid As DataTable
        Dim intLoop As Integer
        Dim drRow() As DataRow
        Try
            dtSessConsuGrid = Session("SessJC_Consumable")

            dtSessConsuGrid.Rows.Clear()

            Session("SessJC_Consumable") = dtSessConsuGrid

            gvwSummary.DataSource = Nothing
            gvwSummary.DataBind()

            ctrlEnable()

            sb_ProductionExpensesLoad()
            grdCConsumableCostGrid.AfterGridLoad(True)
            grdCConsumableCostGrid.gridFill()



            'dtConsGrid = CType(Session("DT_ConsumableGrid"), DataTable)
            'dtSessConsuGrid = CType(Session("SessJC_Consumable"), DataTable)


            'If Not dtSessConsuGrid Is Nothing Then
            '    dtSessConsuGrid.Rows.Clear()
            'End If

            ''grdPackingPlan.DataSource = Nothing
            ''grdPackingPlan.DataBind()


            'If cboJobItem.SelectedValue <> "-1" Then
            '    If dtConsGrid.Rows.Count > 0 Then
            '        drRow = dtConsGrid.Select("BaseItemID = " & cboJobItem.SelectedValue)
            '    End If
            'End If
            'If drRow.Length > 0 Then
            '    For intLoop = 0 To drRow.Length - 1
            '        dtSessConsuGrid.ImportRow(drRow(intLoop))
            '    Next
            'End If


            'Session("SessJC_Consumable") = dtSessConsuGrid

            'grdCConsumableCostGrid.gridFill()

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    'Private Sub sbAddConsumableGridColumns()
    '    Try
    '        With dtConsGrid
    '            .Columns.Add("Description")
    '            .Columns.Add("Value")
    '            .Columns.Add("ConsumableDetailID")
    '            .Columns.Add("ICURRENT_AMD")
    '            .Columns.Add("BaseItemID")
    '            .Columns.Add("AllowDeletion")
    '            .Columns.Add("ICURRENT_AMD")

    '            .AcceptChanges()

    '            Session("DT_ConsumableGrid") = dtConsGrid
    '        End With
    '    Catch ex As Exception

    '    End Try
    'End Sub
    Public Sub ctrlEnable()
        
        Try
            Dim btnUpdate As HtmlInputButton
            btnUpdate = CType(AMDVC.FindControl("btnMod"), HtmlInputButton)
            Dim dsOptions As New DataSet
            Dim strpram As String

            hidFormStatus.Value = 0
            hidJobStatus.Value = 0

            strpram = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Request.QueryString("id"), 1)
            strpram &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, cboJobItem.SelectedValue, 0)
            dsOptions = dbac.fn_sp_DataSet("SP_02614_S_JobStatus", strpram)

            If Not dsOptions Is Nothing Then
                If dsOptions.Tables.Count > 0 Then
                    If dsOptions.Tables(0).Rows.Count > 0 Then
                        hidJobStatus.Value = IIf(IsDBNull(dsOptions.Tables(0).Rows(0)("JobStatus")), 0, dsOptions.Tables(0).Rows(0)("JobStatus"))
                        hidFormStatus.Value = IIf(IsDBNull(dsOptions.Tables(1).Rows(0)("FormStatus")), 0, dsOptions.Tables(1).Rows(0)("FormStatus"))
                        hidIsApproved.Value = IIf(IsDBNull(dsOptions.Tables(0).Rows(0)("IsApproved")), 0, dsOptions.Tables(0).Rows(0)("IsApproved"))
                    End If
                End If
            End If

            If hidFormStatus.Value = 0 Then
                btnCanclCompletion.Enabled = False
                'btnPrint.Enabled = False
                btnUpdate.Disabled = True
                Me.RegisterStartupScript("close1", "<script language='javascript'>fnload(1);</script>")
                gvwSummary.Enabled = False
                btnNew.Enabled = False
                'gvwProductionExpenses.Enabled = False
                'divcompdt.Style.Add("display", "none")

            Else
                If hidIsApproved.Value = 1 Then
                    btnUpdate.Disabled = False
                    btnNew.Enabled = True
                    gvwSummary.Enabled = True
                Else
                    btnUpdate.Disabled = True
                    btnNew.Enabled = False
                    gvwSummary.Enabled = False
                End If

                If hidJobStatus.Value = 0 Then
                    btnCanclCompletion.Enabled = False
                    btnPrint.Enabled = False
                    btnNew.Enabled = True
                    gvwSummary.Enabled = True
                    'divcompdt.Style.Add("display", "table-cell")
                Else
                    btnCanclCompletion.Enabled = True
                    btnUpdate.Disabled = True
                    btnPrint.Enabled = True
                    btnNew.Enabled = False
                    gvwSummary.Enabled = False
                    'divcompdt.Style.Add("display", "none")
                End If
            End If
            'UpdatePanelSecond.Update()
            upncancelbtn.Update()
            UpdatePanelCtrl.Update()
            upnnewbtn.Update()
        Catch ex As Exception

        End Try
    End Sub
End Class
