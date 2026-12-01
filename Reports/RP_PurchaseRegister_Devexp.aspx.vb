Imports System
Imports System.Data
Imports DevExpress.Web.ASPxGridView
Imports DevExpress.Web.ASPxGridView.Export
Imports System.Globalization
Imports System.Drawing.Color
Imports DevExpress.XtraReports.UI
Imports DevExpress.Web.ASPxEditors
Imports DevExpress.XtraExport.ExportCacheCellStyle
Imports DevExpress.Web.ASPxTabControl
Imports DevExpress.XtraExport.XlsCell
Imports DBAccess.DBAccess
Imports DevExpress.XtraPrinting
Imports DevExpress.Web
Partial Class Reports_PurchaseRegister_Devexp
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim dsUr As New DataSet
    Dim PurReceipt As DataTable
    Dim modRights As New ModuleRights
    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        hidCurDate.Value = Now.Date.ToString("dd-MMM-yyyy")
        Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
        Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
        'Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDueDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDueDateFrom',ifFormat:'dd-M-y',button:'btnDueDateFrom',singleClick:false});</SCRIPT>")
        'Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDueDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDueDateTo',ifFormat:'dd-M-y',button:'btnDueDateTo',singleClick:false});</SCRIPT>")

        Me.btnSearch.Attributes.Add("OnClick", "return fnvnovalidate();")
        Dim hid_PartNumber As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlPartNumber"), HiddenField)
        Dim hid_ItemId As HiddenField = CType(Me.GRID.FindControl("hidItemID"), HiddenField)
        If hid_PartNumber.Value = "" Then
            hid_ItemId.Value = ""
        End If
        usrctrlSupplier.UsrCtrlText = hidSupplier.Value
        usrctrlSupplier.UsrCtrlValue = hidSupplierID.Value

        If Not Page.IsPostBack Then
            sb_ModuleDet()
            sb_Rights()
            db_loaddropdown()
            If Not Session("FinYear") Is Nothing Then
                hidFinStartDate.Value = Format(DateSerial(Session("FinYear"), 4, 1), "dd-MMM-yyyy")
                hidFinEndDate.Value = Format(DateSerial(Session("FinYear") + 1, 3, 31), "dd-MMM-yyyy")
                hidCurDate.Value = dbac.fn_LocalDt(Session("timeoffset"))
                txtDateFrom.Value = hidFinStartDate.Value
                'txtDueDateFrom.Value = hidFinStartDate.Value
                SetDefaultDate()
            End If
            chkFilters.Checked = True
            Chkdetailed.Checked = False
            hiddetail.Value = 0

            If hiddetail.Value = 0 Then
                ItemGridPanel.Style.Add("display", "none")
            End If
            gv_PurRegisterMaster.DataSourceID = ""
            gv_PurRegisterDetailed.DataSourceID = ""
        ElseIf Not Session("DS_PurRegister") Is Nothing Then
            If hiddetail.Value = 1 Then
                ItemGridPanel.Style.Add("display", "table-cell")
            End If
            sb_Assignvalues_ItemProperty()
            sb_Load()
        End If

        If cboVType.SelectedValue = 2 Then
            cboStockPoint.Enabled = True
            cboAgainst.Enabled = True
            cboE1voucher.Style.Add("display", "table-cell")
            PurVoucherType.Style.Add("display", "table-cell")
        Else
            cboStockPoint.Enabled = False
            cboAgainst.Enabled = False
            cboE1voucher.Style.Add("display", "none")
            PurVoucherType.Style.Add("display", "none")
        End If

        HidFinYear.Value = HttpContext.Current.Session("FinYear")
        Me.ClientScript.RegisterStartupScript(Me.GetType(), "test", "<script language='javascript'>fnchkchange();</script>")
    End Sub
    Private Sub sb_Assignvalues_ItemProperty()
        Dim gvPIndex As Integer
        Dim GVProperties As DataList
        GVProperties = CType(Me.GRID.FindControl("GVProperties"), DataList)
        Dim txt_PartNumber As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlPartNumber"), Usr_Ctrl_SearchListVer2)
        Dim txt_ItemCode As TextBox = CType(txt_PartNumber.FindControl("txtsearch"), TextBox)
        Dim txt_Item As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlItemName"), Usr_Ctrl_SearchListVer2)
        Dim txt_ItemName As TextBox = CType(txt_Item.FindControl("txtsearch"), TextBox)
        Dim hid_PartNumber As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlPartNumber"), HiddenField)
        Dim hid_ItemName As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlItemName"), HiddenField)
        txt_PartNumber.UsrCtrlText = hid_PartNumber.Value
        txt_PartNumber.UsrCtrl_AcceptChanges()
        txt_Item.UsrCtrlText = hid_ItemName.Value
        txt_Item.UsrCtrl_AcceptChanges()

        If hid_PartNumber.Value <> "" Then
            txt_ItemCode.Text = False
        End If

        For gvPIndex = 0 To GVProperties.Items.Count - 1
            Dim propertyvaluetxt As HiddenField = CType(GVProperties.Items(gvPIndex).FindControl("propertyvaluetxt"), HiddenField)
            Dim txt_Propertyusrctrl As Usr_Ctrl_SearchListVer2 = CType(GVProperties.Items(gvPIndex).FindControl("propertyvalue"), Usr_Ctrl_SearchListVer2)
            Dim txt_Propertyusrctrltxt As TextBox = CType(txt_Propertyusrctrl.FindControl("txtsearch"), TextBox)
            txt_Propertyusrctrl.UsrCtrlText = propertyvaluetxt.Value
            txt_Propertyusrctrl.UsrCtrl_AcceptChanges()
        Next
    End Sub

    Private Sub sb_Load()
        Dim hidQuery As New HiddenField
        Dim GVItemProperties As DataList
        Dim cbo_PropertyGroup_PartNumber As DropDownList
        Dim strPropSQL As String = ""
        Dim strTable As String = ""
        Dim strTemp_Customer As String = ""
        Dim strTemp_Item As String = ""
        Dim strSQL As String = ""
        Dim dsSD As New DataSet
        Dim DS As New DataSet

        Dim StrParam As String
        Try
            Session("DS_PurRegister") = Nothing

            Dim strFDate As String = ""
            Dim strTDate As String = ""

            StrParam = ""

            'If hiddetail.Value = 1 Then
            'StrParam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
            'Else
            StrParam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
            'End If
            StrParam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)

            

            If txtVoucherFrom.Text <> "" Then
                StrParam &= dbac.fn_concat("VNoFrom", EnumDbtype.DbTypeInteger, txtVoucherFrom.Text, 1)
            Else
                StrParam &= dbac.fn_concat("VNoFrom", EnumDbtype.DbTypeInteger, "", 1)
            End If

            If txtVoucherTo.Text <> "" Then
                StrParam &= dbac.fn_concat("VNoTo", EnumDbtype.DbTypeInteger, txtVoucherTo.Text, 1)
            Else
                StrParam &= dbac.fn_concat("VNoTo", EnumDbtype.DbTypeInteger, "", 1)
            End If

            StrParam &= dbac.fn_concat("DateFrom", EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", txtDateFrom.Value), 1)
            StrParam &= dbac.fn_concat("DateTo", EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", txtDateTo.Value), 1)

            

          

            'StrParam &= dbac.fn_concat("DueDateFrom", EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", txtDueDateFrom.Value), 1)
            'StrParam &= dbac.fn_concat("DueDateTo", EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", txtDueDateTo.Value), 1)

            StrParam &= dbac.fn_concat("Supplier", EnumDbtype.DbTypeVarChar, hidSupplierID.Value, 1)
            If txtSuppRefNo.Text <> "" Then
                StrParam &= dbac.fn_concat("SuppRefNo", EnumDbtype.DbTypeVarChar, txtSuppRefNo.Text, 1)
            Else
                StrParam &= dbac.fn_concat("SuppRefNo", EnumDbtype.DbTypeVarChar, "", 1)
            End If

            If (cboAgainst.SelectedItem.Value = "-1") Then
                StrParam &= dbac.fn_concat("Against", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            Else
                StrParam &= dbac.fn_concat("Against", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboAgainst.SelectedItem.Value, 1)
            End If
            'If (cboStockPoint.SelectedItem.Value = -1) Then
            '    StrParam &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, "", 1)
            'Else
            '    StrParam &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, cboStockPoint.SelectedValue, 1)
            'End If
            If cboType.SelectedIndex = 0 Then
                StrParam &= dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            Else
                StrParam &= dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboType.SelectedItem.Value, 1)
            End If
            StrParam &= dbac.fn_concat("VType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboVType.SelectedItem.Value, 1)
            'StrParam &= dbac.fn_concat("PurchaseVoucherType", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, cboE1voucher.SelectedValue, 1)

            If hiddetail.Value = 1 Then
                If (cboStockPoint.SelectedItem.Value = "-1") Then
                    StrParam &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                Else
                    StrParam &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboStockPoint.SelectedItem.Value, 1)
                End If
            Else
                If (cboStockPoint.SelectedItem.Value = "-1") Then
                    StrParam &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 0)
                Else
                    StrParam &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboStockPoint.SelectedItem.Value, 0)
                End If
            End If



            Dim txt_PartNumber As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlPartNumber"), Usr_Ctrl_SearchListVer2)
            Dim txt_ItemCode As TextBox = CType(txt_PartNumber.FindControl("txtsearch"), TextBox)
            Dim txt_Item As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlItemName"), Usr_Ctrl_SearchListVer2)
            Dim txt_ItemName As TextBox = CType(txt_Item.FindControl("txtsearch"), TextBox)
            Dim txt_Propertyusrctrl As Usr_Ctrl_SearchListVer2
            Dim txt_Propertyusrctrltxt As TextBox

            Dim hid_PartNumber As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlPartNumber"), HiddenField)
            Dim hid_ItemName As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlItemName"), HiddenField)
            Dim hid_ItemId As HiddenField = CType(Me.GRID.FindControl("hidItemID"), HiddenField)

            txt_ItemCode.Text = hid_PartNumber.Value
            txt_ItemName.Text = hid_ItemName.Value

            GVItemProperties = CType(Me.GRID.FindControl("GVProperties"), DataList)
            cbo_PropertyGroup_PartNumber = CType(Me.GRID.FindControl("cboPropertyGroup"), DropDownList)

            For gvPIndex = 0 To GVItemProperties.Items.Count - 1
                Dim propertyvaluetxt As HiddenField = CType(GVItemProperties.Items(gvPIndex).FindControl("propertyvaluetxt"), HiddenField)
                txt_Propertyusrctrl = CType(GVItemProperties.Items(gvPIndex).FindControl("propertyvalue"), Usr_Ctrl_SearchListVer2)
                txt_Propertyusrctrltxt = CType(txt_Propertyusrctrl.FindControl("txtsearch"), TextBox)
                txt_Propertyusrctrl.UsrCtrlText = propertyvaluetxt.Value
                txt_Propertyusrctrl.UsrCtrl_AcceptChanges()
            Next

            For gvPIndex = 0 To GVItemProperties.Items.Count - 1
                Dim propertyvaluetxt As HiddenField = CType(GVItemProperties.Items(gvPIndex).FindControl("propertyvaluetxt"), HiddenField)
                Dim lbl_Propertyid As HtmlGenericControl = CType(GVItemProperties.Items(gvPIndex).FindControl("lblpropertyid"), HtmlGenericControl)
                Dim lbl_name As HtmlGenericControl = CType(GVItemProperties.Items(gvPIndex).FindControl("lblname"), HtmlGenericControl)

                If (propertyvaluetxt.Value.Trim <> "") Then

                    If strPropSQL.Trim <> "" Then
                        strPropSQL = strPropSQL & " And "
                    End If
                    strPropSQL &= "  mIP.property" & lbl_Propertyid.InnerText.Trim & " = '" & propertyvaluetxt.Value & "' "
                End If
            Next

            If Not cbo_PropertyGroup_PartNumber.SelectedItem Is Nothing Then
                If cbo_PropertyGroup_PartNumber.SelectedItem.Text <> "Select" Then
                    strTemp_Item = cbo_PropertyGroup_PartNumber.SelectedItem.Text
                End If
            End If

            If hiddetail.Value = 1 Then
                StrParam &= dbac.fn_concat("PropertyGroup", CType(EnumDbtype.DbTypeVarChar, String), strTemp_Item, 1)

                If strPropSQL.Trim <> "" Then
                    StrParam &= dbac.fn_concat("PropertyValue", CType(DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, String), strPropSQL, 1)
                Else
                    StrParam &= dbac.fn_concat("PropertyValue", CType(DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, String), "", 1)
                End If

                StrParam &= dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txt_ItemCode.Text.Trim, 1)
                StrParam &= dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txt_ItemName.Text.Trim, 0)
            End If

            If hiddetail.Value = 1 Then
                strSQL = "USP_50081_S_PurchaseRegister_Detail_DevEx"
            Else
                strSQL = "USP_50080_S_PurchaseRegister_Master_DevEx"
            End If

            dbac.fn_ReportDataSet(strSQL, StrParam, DS, "PurRegister", 500)

            If Not DS Is Nothing Then
                If DS.Tables.Count > 0 Then
                    Session("DS_PurRegister") = DS
                End If
            End If

            If Not Session("DS_PurRegister") Is Nothing Then
                sb_LoadReport()
            End If

        Catch ex As Exception
        End Try
    End Sub
#Region "Rights"
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.PURCHASEREGISTER
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)

        Dim ArSQL As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim ArTblNm As ArrayList = New ArrayList()
        Dim strparam As String = ""
        modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
        dsUr = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
    End Sub

    Private Sub sb_Rights()
        Try
            If (dsUr.Tables("ModulesUserRights").Rows.Count > 0) Then
                dbac.ModuleName = dsUr.Tables("ModulesUserRights").Rows(0)("Name")
                Me.Title = dsUr.Tables("ModulesUserRights").Rows(0)("PageTitle")
            End If
            If (Session("isSupervisor") = False) Then
                If (dsUr.Tables("ModulesUserRights1").Rows.Count = 0 And dsUr.Tables("ModulesUserRights2").Rows.Count = 0) Then
                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                End If
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
#End Region

    Private Sub db_loaddropdown()
        Try
            Dim ds As DataSet
            Dim stringparam = ""
            stringparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
            ds = dbac.fn_sp_DataSet("RP_00033_S_StockPoint", stringparam)
            If Not ds Is Nothing Then
                dbac.sb_SelectInAssign(cbostockpoint, "Name", "StockPointID", ds.Tables(0))
                dbac.sb_SelectInList(cbostockpoint, -1)
            End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Private Sub SetDefaultDate()
        Dim dtTodayDate As Date
        dtTodayDate = dbac.fn_LocalDt(Session("date"))

        If dtTodayDate >= hidFinStartDate.Value And dtTodayDate <= hidFinEndDate.Value Then
            txtDateTo.Value = Format(dtTodayDate, "dd-MMM-yyyy")
            'txtDueDateTo.Value = Format(dtTodayDate, "dd-MMM-yyyy")
            hidDefaultEndDate.Value = Format(dtTodayDate, "dd-MMM-yyyy")
        Else
            txtDateTo.Value = hidFinEndDate.Value
            'txtDueDateTo.Value = hidFinEndDate.Value
            hidDefaultEndDate.Value = hidFinEndDate.Value
        End If
    End Sub

    Private Sub sb_LoadReport()
        Try
            If hiddetail.Value = 1 Then
                If Not Session("DS_PurRegister") Is Nothing Then
                    gv_PurRegisterDetailed.DataSource = Session("DS_PurRegister")
                    gv_PurRegisterDetailed.DataBind()
                End If
            Else
                If Not Session("DS_PurRegister") Is Nothing Then
                    gv_PurRegisterMaster.DataSource = Session("DS_PurRegister")
                    gv_PurRegisterMaster.DataBind()
                End If
            End If
        Catch ex As Exception
        End Try
    End Sub

    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Try
            If (chkFilters.Checked) Then
                chkFilters.Checked = False
                PnlDateFilter.Style.Add("display", "none")
            End If

            If chkFilters.Checked = False Then
                PnlDateFilter.Style.Add("display", "none")
            End If
            If hiddetail.Value = 0 Then
                sb_Load()
                'sb_LoadReport()
                gv_PurRegisterMaster.ClearSort()

                gv_PurRegisterMaster.FilterExpression = ""

                gv_PurRegisterMaster.FilterExpression = String.Empty
                gv_PurRegisterMaster.DetailRows.CollapseAllRows()
                gv_PurRegisterMaster.PageIndex = 0

                For i = 0 To gv_PurRegisterMaster.Columns.Count - 1
                    gv_PurRegisterMaster.Columns(i).Visible = True
                    gv_PurRegisterMaster.FilterExpression = ""
                    gv_PurRegisterMaster.Columns(i).VisibleIndex = i
                Next
                '-- Filter Condition Contains --
                For Each column As GridViewColumn In gv_PurRegisterMaster.Columns
                    Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
                    If col IsNot Nothing Then
                        For inti As Integer = 0 To gv_PurRegisterMaster.VisibleRowCount - 1
                            Dim value As Object = gv_PurRegisterMaster.GetRowValues(inti, col.FieldName)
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
                '-- /Filter Condition Contains --

            Else
                sb_Load()
                'sb_LoadReport()
                gv_PurRegisterDetailed.ClearSort()

                gv_PurRegisterDetailed.FilterExpression = ""

                gv_PurRegisterDetailed.FilterExpression = String.Empty
                gv_PurRegisterDetailed.DetailRows.CollapseAllRows()
                gv_PurRegisterDetailed.PageIndex = 0

                For i = 0 To gv_PurRegisterDetailed.Columns.Count - 1
                    gv_PurRegisterDetailed.Columns(i).Visible = True
                    gv_PurRegisterDetailed.FilterExpression = ""
                    gv_PurRegisterDetailed.Columns(i).VisibleIndex = i
                Next

                '-- Filter Condition Contains --
                For Each column As GridViewColumn In gv_PurRegisterDetailed.Columns
                    Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
                    If col IsNot Nothing Then
                        For inti As Integer = 0 To gv_PurRegisterDetailed.VisibleRowCount - 1
                            Dim value As Object = gv_PurRegisterDetailed.GetRowValues(inti, col.FieldName)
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
                '-- /Filter Condition Contains --
            End If
            If hiddetail.Value = 1 Then
                UpnlgrdDetailed.Update()
            Else
                UpnlgrdMaster.Update()
            End If
            uplFilter.Update()
        Catch ex As Exception
        End Try


        If (Chkdetailed.Checked = False) Then
            If cboOrder.SelectedValue = 1 And cboAss.SelectedValue = 1 Then
                gv_PurRegisterMaster.SortBy(gv_PurRegisterMaster.Columns("No"), DevExpress.Data.ColumnSortOrder.Descending)
            ElseIf cboOrder.SelectedValue = 1 And cboAss.SelectedValue = 2 Then
                gv_PurRegisterMaster.SortBy(gv_PurRegisterMaster.Columns("No"), DevExpress.Data.ColumnSortOrder.Ascending)
            ElseIf cboOrder.SelectedValue = 2 And cboAss.SelectedValue = 1 Then
                gv_PurRegisterMaster.SortBy(gv_PurRegisterMaster.Columns("Date"), DevExpress.Data.ColumnSortOrder.Descending)
            ElseIf cboOrder.SelectedValue = 2 And cboAss.SelectedValue = 2 Then
                gv_PurRegisterMaster.SortBy(gv_PurRegisterMaster.Columns("Date"), DevExpress.Data.ColumnSortOrder.Ascending)
            ElseIf cboOrder.SelectedValue = 3 And cboAss.SelectedValue = 1 Then
                gv_PurRegisterMaster.SortBy(gv_PurRegisterMaster.Columns("Supplier"), DevExpress.Data.ColumnSortOrder.Descending)
            ElseIf cboOrder.SelectedValue = 3 And cboAss.SelectedValue = 2 Then
                gv_PurRegisterMaster.SortBy(gv_PurRegisterMaster.Columns("Supplier"), DevExpress.Data.ColumnSortOrder.Ascending)
            End If
        ElseIf (Chkdetailed.Checked = True) Then
            If cboOrder.SelectedValue = 1 And cboAss.SelectedValue = 1 Then
                gv_PurRegisterDetailed.SortBy(gv_PurRegisterDetailed.Columns("VNo"), DevExpress.Data.ColumnSortOrder.Descending)
            ElseIf cboOrder.SelectedValue = 1 And cboAss.SelectedValue = 2 Then
                gv_PurRegisterDetailed.SortBy(gv_PurRegisterDetailed.Columns("VNo"), DevExpress.Data.ColumnSortOrder.Ascending)
            ElseIf cboOrder.SelectedValue = 2 And cboAss.SelectedValue = 1 Then
                gv_PurRegisterDetailed.SortBy(gv_PurRegisterDetailed.Columns("Date"), DevExpress.Data.ColumnSortOrder.Descending)
            ElseIf cboOrder.SelectedValue = 2 And cboAss.SelectedValue = 2 Then
                gv_PurRegisterDetailed.SortBy(gv_PurRegisterDetailed.Columns("Date"), DevExpress.Data.ColumnSortOrder.Ascending)
            ElseIf cboOrder.SelectedValue = 3 And cboAss.SelectedValue = 1 Then
                gv_PurRegisterDetailed.SortBy(gv_PurRegisterDetailed.Columns("Supplier"), DevExpress.Data.ColumnSortOrder.Descending)
            ElseIf cboOrder.SelectedValue = 3 And cboAss.SelectedValue = 2 Then
                gv_PurRegisterDetailed.SortBy(gv_PurRegisterDetailed.Columns("Supplier"), DevExpress.Data.ColumnSortOrder.Ascending)
            End If
        End If
    End Sub

    Protected Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click

        Try
            db_loaddropdown()
            usrctrlSupplier.UsrCtrlText = ""
            usrctrlSupplier.UsrCtrlValue = ""
            hidSupplier.Value = ""
            hidSupplierID.Value = ""
            usrctrlSupplier.UsrCtrl_AcceptChanges()
            'usrctrlSupllierrefno.UsrCtrlText = ""
            'usrctrlSupllierrefno.UsrCtrlValue = ""
            'hidSuppRefNoID.Value = ""
            txtSuppRefNo.Text = ""
            'cboStockPoint.SelectedValue = "-1"
            'usrctrlSupllierrefno.UsrCtrl_AcceptChanges()
            chkFilters.Checked = True
            'Session("DS_Itemlist") = Nothing
            Dim GVProperties As DataList
            Dim gvPIndex As Integer
            Dim txt_PartNumber As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlPartNumber"), Usr_Ctrl_SearchListVer2)
            Dim txt_ItemCode As TextBox = CType(txt_PartNumber.FindControl("txtsearch"), TextBox)
            Dim txt_Item As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlItemName"), Usr_Ctrl_SearchListVer2)
            Dim txt_ItemName As TextBox = CType(txt_Item.FindControl("txtsearch"), TextBox)
            Dim cbo_PropertyGroup As DropDownList

            Dim hid_PartNumber As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlPartNumber"), HiddenField)
            Dim hid_ItemName As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlItemName"), HiddenField)
            Dim hid_ItemId As HiddenField = CType(Me.GRID.FindControl("hidItemID"), HiddenField)
            hid_PartNumber.Value = ""
            hid_ItemName.Value = ""
            hid_ItemId.Value = ""


            GVProperties = CType(Me.GRID.FindControl("GVProperties"), DataList)
            GVProperties.DataSource = Nothing
            GVProperties.DataBind()

            cbo_PropertyGroup = CType(Me.GRID.FindControl("cboPropertyGroup"), DropDownList)


            For gvPIndex = 0 To GVProperties.Items.Count - 1
                Dim propertyvaluetxt As HiddenField = CType(GVProperties.Items(gvPIndex).FindControl("propertyvaluetxt"), HiddenField)
                Dim txt_Propertyusrctrl As Usr_Ctrl_SearchListVer2 = CType(GVProperties.Items(gvPIndex).FindControl("propertyvalue"), Usr_Ctrl_SearchListVer2)
                Dim txt_Propertyusrctrltxt As TextBox = CType(txt_Propertyusrctrl.FindControl("txtsearch"), TextBox)
                txt_Propertyusrctrl.UsrCtrlText = ""
                txt_Propertyusrctrl.UsrCtrl_AcceptChanges()
                propertyvaluetxt.Value = ""
            Next
            cbo_PropertyGroup.SelectedValue = -1
            GRID.cboPropertyGroup_SelectedIndexChanged(sender, e)
            txt_ItemCode.Text = ""
            txt_ItemName.Text = ""
            PnlDateFilter.Style.Add("display", "table-cell")
            uplFilter.Update()
            txtVoucherTo.Text = ""
            txtVoucherTo.Text = ""
            'cboStockPoint.SelectedValue = "-1"
            txtSuppRefNo.Text = ""
            txtDateFrom.Value = hidFinStartDate.Value
            txtDateTo.Value = hidDefaultEndDate.Value
            cboExport.SelectedItem.Value = 1

            Chkdetailed.Checked = False
            Chkdetailed.Enabled = False
            PurVoucherType.Enabled = False
            cboE1voucher.Enabled = False
            hiddetail.Value = 0

            Session("DS_PurRegister") = Nothing

            'If hiddetail.Value = 1 Then
            gv_PurRegisterDetailed.DataSourceID = ""
            gv_PurRegisterDetailed.DataSource = Nothing
            gv_PurRegisterDetailed.DataBind()
            gv_PurRegisterDetailed.FilterEnabled = False
            gv_PurRegisterDetailed.DetailRows.CollapseAllRows()
            gv_PurRegisterDetailed.FilterExpression = String.Empty
            gv_PurRegisterDetailed.ClearSort()

            gv_PurRegisterDetailed.PageIndex = 0

            For i = 0 To gv_PurRegisterDetailed.Columns.Count - 1
                'And gv_PurOrderRegMaster.Columns.Count - 1
                gv_PurRegisterDetailed.Columns(i).Visible = True
                gv_PurRegisterDetailed.Columns(i).VisibleIndex = i
                'gv_PurOrderRegMaster.Columns(i).Visible = True
                'gv_PurOrderRegMaster.Columns(i).VisibleIndex = i
            Next
            'UpnlgrdDetail.Update()

            'Else

            gv_PurRegisterMaster.DataSourceID = ""
            gv_PurRegisterMaster.DataSource = Nothing
            gv_PurRegisterMaster.DataBind()

            gv_PurRegisterMaster.FilterEnabled = False
            gv_PurRegisterMaster.DetailRows.CollapseAllRows()
            gv_PurRegisterMaster.FilterExpression = String.Empty
            gv_PurRegisterMaster.ClearSort()

            gv_PurRegisterMaster.PageIndex = 0

            For i = 0 To gv_PurRegisterMaster.Columns.Count - 1
                'And gv_PurReceiptRegMaster.Columns.Count - 1
                gv_PurRegisterMaster.Columns(i).Visible = True
                gv_PurRegisterMaster.Columns(i).VisibleIndex = i
                'gv_PurOrderRegDetailed.Columns(i).Visible = True
                'gv_PurOrderRegDetailed.Columns(i).VisibleIndex = i
            Next
            'UpnlgrdMaster.Update()
            'End If

            gv_PurRegisterDetailed.DataSourceID = ""
            gv_PurRegisterDetailed.DataSource = Nothing
            gv_PurRegisterDetailed.DataBind()
            UpnlgrdDetailed.Update()
            gv_PurRegisterMaster.DataSourceID = ""
            gv_PurRegisterMaster.DataSource = Nothing
            gv_PurRegisterMaster.DataBind()
            UpnlgrdMaster.Update()

            sb_Clear()

        Catch ex As Exception

        End Try
    End Sub

    Private Sub sb_Clear()

        If hiddetail.Value = 1 Then
            ItemGridPanel.Style.Add("display", "table-cell")
            PnlMaster.Style.Add("display", "none")
            PnlgrdDetailed.Style.Add("display", "table-cell")
            UpnlgrdDetailed.Update()
            upnlproperty.Update()
        Else
            ItemGridPanel.Style.Add("display", "none")
            PnlMaster.Style.Add("display", "table-cell")
            PnlgrdDetailed.Style.Add("display", "none")
            UpnlgrdMaster.Update()

            Dim GVProperties As DataList
            Dim gvPIndex As Integer
            Dim txt_PartNumber As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlPartNumber"), Usr_Ctrl_SearchListVer2)
            Dim txt_ItemCode As TextBox = CType(txt_PartNumber.FindControl("txtsearch"), TextBox)
            Dim txt_Item As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlItemName"), Usr_Ctrl_SearchListVer2)
            Dim txt_ItemName As TextBox = CType(txt_Item.FindControl("txtsearch"), TextBox)
            Dim cbo_PropertyGroup As DropDownList

            Dim hid_PartNumber As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlPartNumber"), HiddenField)
            Dim hid_ItemName As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlItemName"), HiddenField)
            Dim hid_ItemId As HiddenField = CType(Me.GRID.FindControl("hidItemID"), HiddenField)
            hid_PartNumber.Value = ""
            hid_ItemName.Value = ""
            hid_ItemId.Value = ""


            GVProperties = CType(Me.GRID.FindControl("GVProperties"), DataList)
            GVProperties.DataSource = Nothing
            GVProperties.DataBind()

            cbo_PropertyGroup = CType(Me.GRID.FindControl("cboPropertyGroup"), DropDownList)

            cbo_PropertyGroup.SelectedValue = -1
            txt_ItemCode.Text = ""
            txt_ItemName.Text = ""
            upnlproperty.Update()
        End If
    End Sub
    Protected Sub hidCustCheckChanged_ValueChanged(sender As Object, e As EventArgs) Handles hidCustCheckChanged.ValueChanged
        Session("DS_PurRegister") = Nothing
        gv_PurRegisterMaster.DataSource = Nothing
        gv_PurRegisterMaster.DataBind()
        UpnlgrdMaster.Update()

        gv_PurRegisterDetailed.DataSource = Nothing
        gv_PurRegisterDetailed.DataBind()
        UpnlgrdDetailed.Update()

        sb_Clear()
    End Sub

    Protected Sub btn_Export_Click(sender As Object, e As EventArgs) Handles btn_Export.Click
        Try
            If hiddetail.Value = 1 Then
                gvExport_PurRegister.GridViewID = "gv_PurRegisterDetailed"
                gvExport_PurRegister.FileName = "Purchase Register New"
            Else
                gvExport_PurRegister.GridViewID = "gv_PurRegisterMaster"
                gvExport_PurRegister.FileName = "Purchase Register New"
            End If

            If cboExport.SelectedItem.Value = "1" Then
                gvExport_PurRegister.Landscape = True
                gvExport_PurRegister.PageHeader.Right = String.Format("{0}  {1}", DateTime.Now.ToString("dd-MMM-yyyy"), DateTime.Now.ToString(" h:mm tt"))
                gvExport_PurRegister.PageFooter.Right = "[Page # of Pages #]"
                gvExport_PurRegister.WritePdfToResponse()
            ElseIf cboExport.SelectedItem.Value = "2" Then
                gvExport_PurRegister.Landscape = True
                Dim options As New DevExpress.XtraPrinting.XlsxExportOptionsEx
                options.ExportType = DevExpress.Export.ExportType.WYSIWYG
                options.SuppressMaxColumnsWarning = True
                options.TextExportMode = TextExportMode.Text
                gvExport_PurRegister.WriteXlsxToResponse(options)
            End If

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub btn_Export_Load(sender As Object, e As EventArgs) Handles btn_Export.Load
        'Protected Sub btn_Export_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_Export.Load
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

            strReportName = "Purchase Register New"
            Dim expVno As String
            expVno = ""

            If txtDateFrom.Value <> "" And txtDateTo.Value <> "" Then
                expVno &= "Date From : " + txtDateFrom.Value + " and Date To : " + txtDateTo.Value + ", "
            ElseIf txtDateFrom.Value <> "" Then
                expVno &= "Date From : " + txtDateFrom.Value + ", "
            ElseIf txtDateTo.Value <> "" Then
                expVno &= "Date To : " + txtDateTo.Value + ", "
            End If

            If txtVoucherFrom.Text <> "" And txtVoucherTo.Text <> "" Then
                expVno &= " V.No From: " + txtVoucherFrom.Text + " and V.No To : " + txtVoucherTo.Text + ", "
            ElseIf txtVoucherFrom.Text <> "" Then
                expVno &= " V.No From : " + txtVoucherFrom.Text + ", "
            ElseIf txtVoucherTo.Text <> "" Then
                expVno &= " V.No To : " + txtVoucherTo.Text + ", "
            End If
            If cboStockPoint.SelectedValue <> "-1" Then
                expVno &= " Stock Point : " + cboStockPoint.SelectedItem.Text + ", "
            End If
            If cboAgainst.SelectedValue <> "-1" Then
                expVno &= " Against : " + cboAgainst.SelectedItem.Text + ", "
            End If
            If usrctrlSupplier.UsrCtrlText <> "" Then
                expVno &= " Supplier : " + usrctrlSupplier.UsrCtrlText + ", "
            End If
            If txtSuppRefNo.Text <> "" Then
                expVno &= " Supplier Reference No : " + txtSuppRefNo.Text + ", "
            End If
            If cboType.SelectedValue <> "0" Then
                expVno &= " Type :" + cboType.SelectedItem.Text + ", "
            End If
            If cboVType.SelectedValue <> "0" Then
                expVno &= " V.Type : " + cboVType.SelectedItem.Text + ", "
            End If
            If cboE1voucher.SelectedValue <> "1" Then
                expVno &= " Pur Type : " + cboE1voucher.SelectedItem.Text + ", "
            End If
            If cboOrder.SelectedValue <> "" Then
                expVno &= " Order By : " + cboOrder.SelectedItem.Text + ", "
            End If
            If cboAss.SelectedValue <> "" Then
                expVno &= " Sort By : " + cboAss.SelectedItem.Text + "."
            End If
            Dim ReportHeader As String
            ReportHeader = "{\rtf1\ansi\ansicpg1252\deff0\deflang1033{\fonttbl{\f0\fnil\fcharset0 Times New Roman;}}\viewkind4\uc1\pard\qc\b\fs28 " & strSubscriber & "\fs32\par\b0\fs22 " & Strheading & "\par\fs10\par\b\fs24 " & strReportName & "\par\b0\fs20\par " & expVno & " \par\par}"
            gvExport_PurRegister.ReportHeader = ReportHeader

        Catch ex As Exception

        End Try
    End Sub
    Protected Sub gv_PurRegisterMaster_CustomColumnDisplayText(sender As Object, e As ASPxGridViewColumnDisplayTextEventArgs) Handles gv_PurRegisterMaster.CustomColumnDisplayText

        If e.Column.Caption = "S.No" Then
            e.DisplayText = e.VisibleIndex.ToString + 1
        End If
        Try
            Dim HiIn As CultureInfo = New CultureInfo("Hi-In")
            If e.Column.FieldName = "GrandTotalAmount" Then
                If e.Value Is Nothing OrElse e.Value Is DBNull.Value Then
                    e.DisplayText = ""
                Else
                    Dim Price As Decimal = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16 = e.Value.ToString.IndexOf(".") + 1
                    If e.Value.ToString.Substring(Pre) = "00" Or Pre = 0 Then
                        e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                    Else
                        e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
        Try
            Dim HiIn As CultureInfo = New CultureInfo("Hi-In")
            If e.Column.FieldName = "TotalTaxAmount" Then
                If e.Value Is Nothing OrElse e.Value Is DBNull.Value Then
                    e.DisplayText = ""
                Else
                    Dim Price As Decimal = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16 = e.Value.ToString.IndexOf(".") + 1
                    If e.Value.ToString.Substring(Pre) = "00" Or Pre = 0 Then
                        e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                    Else
                        e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
        Try
            Dim HiIn As CultureInfo = New CultureInfo("Hi-In")
            If e.Column.FieldName = "TotalAmount" Then
                If e.Value Is Nothing OrElse e.Value Is DBNull.Value Then
                    e.DisplayText = ""
                Else
                    Dim Price As Decimal = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16 = e.Value.ToString.IndexOf(".") + 1
                    If e.Value.ToString.Substring(Pre) = "00" Or Pre = 0 Then
                        e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                    Else
                        e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
        Try
            Dim HiIn As CultureInfo = New CultureInfo("Hi-In")
            If e.Column.FieldName = "TotalOtherAmount" Then
                If e.Value Is Nothing OrElse e.Value Is DBNull.Value Then
                    e.DisplayText = ""
                Else
                    Dim Price As Decimal = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16 = e.Value.ToString.IndexOf(".") + 1
                    If e.Value.ToString.Substring(Pre) = "00" Or Pre = 0 Then
                        e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                    Else
                        e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                    End If
                End If
            End If
        Catch ex As Exception

        End Try

    End Sub

    Protected Sub gv_PurRegisterDetailed_CustomColumnDisplayText(sender As Object, e As ASPxGridViewColumnDisplayTextEventArgs) Handles gv_PurRegisterDetailed.CustomColumnDisplayText

        If e.Column.Caption = "S.No" Then
            e.DisplayText = e.VisibleIndex.ToString + 1
        End If
        Try
            Dim HiIn As CultureInfo = New CultureInfo("Hi-In")
            If e.Column.FieldName = "Rate" Then
                If e.Value Is Nothing OrElse e.Value Is DBNull.Value Then
                    e.DisplayText = ""
                Else
                    Dim Price As Decimal = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16 = e.Value.ToString.IndexOf(".") + 1
                    If e.Value.ToString.Substring(Pre) = "00" Or Pre = 0 Then
                        e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                    Else
                        e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
        Try
            Dim HiIn As CultureInfo = New CultureInfo("Hi-In")
            If e.Column.FieldName = "Amount" Then
                If e.Value Is Nothing OrElse e.Value Is DBNull.Value Then
                    e.DisplayText = ""
                Else
                    Dim Price As Decimal = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16 = e.Value.ToString.IndexOf(".") + 1
                    If e.Value.ToString.Substring(Pre) = "00" Or Pre = 0 Then
                        e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                    Else
                        e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
        Try
            Dim HiIn As CultureInfo = New CultureInfo("Hi-In")
            If e.Column.FieldName = "TaxAmount" Then
                If e.Value Is Nothing OrElse e.Value Is DBNull.Value Then
                    e.DisplayText = ""
                Else
                    Dim Price As Decimal = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16 = e.Value.ToString.IndexOf(".") + 1
                    If e.Value.ToString.Substring(Pre) = "00" Or Pre = 0 Then
                        e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                    Else
                        e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
        Try
            Dim HiIn As CultureInfo = New CultureInfo("Hi-In")
            If e.Column.FieldName = "OtherAmount" Then
                If e.Value Is Nothing OrElse e.Value Is DBNull.Value Then
                    e.DisplayText = ""
                Else
                    Dim Price As Decimal = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16 = e.Value.ToString.IndexOf(".") + 1
                    If e.Value.ToString.Substring(Pre) = "00" Or Pre = 0 Then
                        e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                    Else
                        e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
        Try
            Dim HiIn As CultureInfo = New CultureInfo("Hi-In")
            If e.Column.FieldName = "GrandTotalAmount" Then
                If e.Value Is Nothing OrElse e.Value Is DBNull.Value Then
                    e.DisplayText = ""
                Else
                    Dim Price As Decimal = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16 = e.Value.ToString.IndexOf(".") + 1
                    If e.Value.ToString.Substring(Pre) = "00" Or Pre = 0 Then
                        e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                    Else
                        e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
        Try
            Dim HiIn As CultureInfo = New CultureInfo("Hi-In")
            If e.Column.FieldName = "TotalTaxAmount" Then
                If e.Value Is Nothing OrElse e.Value Is DBNull.Value Then
                    e.DisplayText = ""
                Else
                    Dim Price As Decimal = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16 = e.Value.ToString.IndexOf(".") + 1
                    If e.Value.ToString.Substring(Pre) = "00" Or Pre = 0 Then
                        e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                    Else
                        e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
        Try
            Dim HiIn As CultureInfo = New CultureInfo("Hi-In")
            If e.Column.FieldName = "TotalAmount" Then
                If e.Value Is Nothing OrElse e.Value Is DBNull.Value Then
                    e.DisplayText = ""
                Else
                    Dim Price As Decimal = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16 = e.Value.ToString.IndexOf(".") + 1
                    If e.Value.ToString.Substring(Pre) = "00" Or Pre = 0 Then
                        e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                    Else
                        e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
        Try
            Dim HiIn As CultureInfo = New CultureInfo("Hi-In")
            If e.Column.FieldName = "TotalOtherAmount" Then
                If e.Value Is Nothing OrElse e.Value Is DBNull.Value Then
                    e.DisplayText = ""
                Else
                    Dim Price As Decimal = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16 = e.Value.ToString.IndexOf(".") + 1
                    If e.Value.ToString.Substring(Pre) = "00" Or Pre = 0 Then
                        e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                    Else
                        e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    Protected Sub gv_PurRegisterMaster_CustomGroupDisplayText(sender As Object, e As ASPxGridViewColumnDisplayTextEventArgs) Handles gv_PurRegisterMaster.CustomGroupDisplayText
        If e.Column.FieldName = "Date" Then
            e.DisplayText = Convert.ToDateTime(e.Value).ToString("dd-MMM-yyyy")
        End If
        If e.Column.FieldName = "SuppRefDate" Then
            e.DisplayText = Convert.ToDateTime(e.Value).ToString("dd-MMM-yyyy")
        End If
    End Sub
    Protected Sub gv_PurRegisterDetailed_CustomGroupDisplayText(sender As Object, e As ASPxGridViewColumnDisplayTextEventArgs) Handles gv_PurRegisterDetailed.CustomGroupDisplayText
        If e.Column.FieldName = "Date" Then
            e.DisplayText = Convert.ToDateTime(e.Value).ToString("dd-MMM-yyyy")
        End If
        If e.Column.FieldName = "SuppRefDate" Then
            e.DisplayText = Convert.ToDateTime(e.Value).ToString("dd-MMM-yyyy")
        End If
    End Sub

    Protected Sub gv_PurRegisterMaster_HtmlDataCellPrepared(sender As Object, e As ASPxGridViewTableDataCellEventArgs) Handles gv_PurRegisterMaster.HtmlDataCellPrepared

        If e.DataColumn.FieldName = "Reference" Then
            e.Cell.Style("word-wrap") = "break-word"
        End If
        If e.DataColumn.FieldName = "Remarks" Then
            e.Cell.Style("word-wrap") = "break-Word"
        End If

    End Sub



    Protected Sub gv_PurRegisterMaster_SummaryDisplayText(sender As Object, e As ASPxGridViewSummaryDisplayTextEventArgs) Handles gv_PurRegisterMaster.SummaryDisplayText
        Try
            Dim HiIn As CultureInfo = New CultureInfo("Hi-In")
            If e.Item.FieldName = "GrandTotalAmount" Then
                If e.Value Is Nothing OrElse e.Value Is DBNull.Value Then
                    e.Text = "0.00"
                Else
                    Dim Price As Decimal = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16 = e.Value.ToString.IndexOf(".") + 1
                    If e.Value.ToString.Substring(Pre) = "00" Or Pre = 0 Then
                        e.Text = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                    Else
                        e.Text = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
        Try
            Dim HiIn As CultureInfo = New CultureInfo("Hi-In")
            If e.Item.FieldName = "TotalTaxAmount" Then
                If e.Value Is Nothing OrElse e.Value Is DBNull.Value Then
                    e.Text = ""
                Else
                    Dim Price As Decimal = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16 = e.Value.ToString.IndexOf(".") + 1
                    If e.Value.ToString.Substring(Pre) = "00" Or Pre = 0 Then
                        e.Text = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                    Else
                        e.Text = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
        Try
            Dim HiIn As CultureInfo = New CultureInfo("Hi-In")
            If e.Item.FieldName = "TotalAmount" Then
                If e.Value Is Nothing OrElse e.Value Is DBNull.Value Then
                    e.Text = ""
                Else
                    Dim Price As Decimal = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16 = e.Value.ToString.IndexOf(".") + 1
                    If e.Value.ToString.Substring(Pre) = "00" Or Pre = 0 Then
                        e.Text = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                    Else
                        e.Text = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
        Try
            Dim HiIn As CultureInfo = New CultureInfo("Hi-In")
            If e.Item.FieldName = "TotalOtherAmount" Then
                If e.Value Is Nothing OrElse e.Value Is DBNull.Value Then
                    e.Text = ""
                Else
                    Dim Price As Decimal = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16 = e.Value.ToString.IndexOf(".") + 1
                    If e.Value.ToString.Substring(Pre) = "00" Or Pre = 0 Then
                        e.Text = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                    Else
                        e.Text = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub gv_PurRegisterDetailed_HtmlDataCellPrepared(sender As Object, e As ASPxGridViewTableDataCellEventArgs) Handles gv_PurRegisterDetailed.HtmlDataCellPrepared

        If e.DataColumn.FieldName = "Reference" Then
            e.Cell.Style("word-wrap") = "break-word"
        End If
        If e.DataColumn.FieldName = "Remarks" Then
            e.Cell.Style("word-wrap") = "break-Word"
        End If

    End Sub

    Protected Sub gv_PurRegisterDetailed_SummaryDisplayText(sender As Object, e As ASPxGridViewSummaryDisplayTextEventArgs) Handles gv_PurRegisterDetailed.SummaryDisplayText

        Try
            Dim HiIn As CultureInfo = New CultureInfo("Hi-In")
            If e.Item.FieldName = "Amount" Then
                If e.Value Is Nothing OrElse e.Value Is DBNull.Value Then
                    e.Text = ""
                Else
                    Dim Price As Decimal = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16 = e.Value.ToString.IndexOf(".") + 1
                    If e.Value.ToString.Substring(Pre) = "00" Or Pre = 0 Then
                        e.Text = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                    Else
                        e.Text = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                    End If
                End If
            End If
        Catch ex As Exception
        End Try
        Try
            Dim HiIn As CultureInfo = New CultureInfo("Hi-In")
            If e.Item.FieldName = "TaxAmount" Then
                If e.Value Is Nothing OrElse e.Value Is DBNull.Value Then
                    e.Text = ""
                Else
                    Dim Price As Decimal = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16 = e.Value.ToString.IndexOf(".") + 1
                    If e.Value.ToString.Substring(Pre) = "00" Or Pre = 0 Then
                        e.Text = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                    Else
                        e.Text = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
        Try
            Dim HiIn As CultureInfo = New CultureInfo("Hi-In")
            If e.Item.FieldName = "OtherAmount" Then
                If e.Value Is Nothing OrElse e.Value Is DBNull.Value Then
                    e.Text = ""
                Else
                    Dim Price As Decimal = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16 = e.Value.ToString.IndexOf(".") + 1
                    If e.Value.ToString.Substring(Pre) = "00" Or Pre = 0 Then
                        e.Text = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                    Else
                        e.Text = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
        Try
            Dim HiIn As CultureInfo = New CultureInfo("Hi-In")
            If e.Item.FieldName = "GrandTotalAmount" Then
                If e.Value Is Nothing OrElse e.Value Is DBNull.Value Then
                    e.Text = "0.00"
                Else
                    Dim Price As Decimal = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16 = e.Value.ToString.IndexOf(".") + 1
                    If e.Value.ToString.Substring(Pre) = "00" Or Pre = 0 Then
                        e.Text = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                    Else
                        e.Text = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
        Try
            Dim HiIn As CultureInfo = New CultureInfo("Hi-In")
            If e.Item.FieldName = "TotalTaxAmount" Then
                If e.Value Is Nothing OrElse e.Value Is DBNull.Value Then
                    e.Text = ""
                Else
                    Dim Price As Decimal = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16 = e.Value.ToString.IndexOf(".") + 1
                    If e.Value.ToString.Substring(Pre) = "00" Or Pre = 0 Then
                        e.Text = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                    Else
                        e.Text = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
        Try
            Dim HiIn As CultureInfo = New CultureInfo("Hi-In")
            If e.Item.FieldName = "TotalAmount" Then
                If e.Value Is Nothing OrElse e.Value Is DBNull.Value Then
                    e.Text = ""
                Else
                    Dim Price As Decimal = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16 = e.Value.ToString.IndexOf(".") + 1
                    If e.Value.ToString.Substring(Pre) = "00" Or Pre = 0 Then
                        e.Text = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                    Else
                        e.Text = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
        Try
            Dim HiIn As CultureInfo = New CultureInfo("Hi-In")
            If e.Item.FieldName = "TotalOtherAmount" Then
                If e.Value Is Nothing OrElse e.Value Is DBNull.Value Then
                    e.Text = ""
                Else
                    Dim Price As Decimal = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16 = e.Value.ToString.IndexOf(".") + 1
                    If e.Value.ToString.Substring(Pre) = "00" Or Pre = 0 Then
                        e.Text = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                    Else
                        e.Text = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

End Class
