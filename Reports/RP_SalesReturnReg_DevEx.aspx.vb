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

Partial Class Reports_RP_SalesReturn_DevEx
    Inherits System.Web.UI.Page

    Dim modRights As New ModuleRights
    Dim dbac As New DBAccess.DBAccess
    Dim dsUR As New DataSet

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        hidCurDate.Value = Now.Date.ToString("dd-MMM-yyyy")
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
        Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
        Me.btnSearch.Attributes.Add("OnClick", "return fnvnovalidate();")
        Dim hid_PartNumber As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlPartNumber"), HiddenField)
        Dim hid_ItemId As HiddenField = CType(Me.GRID.FindControl("hidItemID"), HiddenField)
        If hid_PartNumber.Value = "" Then
            hid_ItemId.Value = ""
        End If
        usrctrlCustomer.UsrCtrlText = hidCustomer.Value
        usrctrlCustomer.UsrCtrlValue = hidcustomerid.Value

        If Not Page.IsPostBack Then
            db_loaddropdown()
            sb_ModuleDet()
            sb_Rights()
            If Not Session("FinYear") Is Nothing Then
                hidFinStartDate.Value = Format(DateSerial(Session("FinYear"), 4, 1), "dd-MMM-yyyy")
                hidFinEndDate.Value = Format(DateSerial(Session("FinYear") + 1, 3, 31), "dd-MMM-yyyy")
                hidCurDate.Value = dbac.fn_LocalDt(Session("timeoffset"))
                txtDateFrom.Value = hidFinStartDate.Value
                SetDefaultDate()
            End If
            chkFilters.Checked = True
            Chkdetailed.Checked = False
            hiddetail.Value = 0
            If hiddetail.Value = 0 Then
                ItemGridPanel.Style.Add("display", "none")
            End If
            gv_SalesReturnRegisterDetail.DataSourceID = ""
            gv_SalesReturnRegisterMaster.DataSourceID = ""
        ElseIf Not Session("DS_SRR") Is Nothing Then
            If hiddetail.Value = 1 Then
                ItemGridPanel.Style.Add("display", "table-cell")
            End If
            sb_Assignvalues_ItemProperty()
            sb_Load()
        End If
        HidFinYear.Value = HttpContext.Current.Session("FinYear")
        Me.ClientScript.RegisterStartupScript(Me.GetType(), "test", "<script language='javascript'>fnchkchange();</script>")

    End Sub

    Private Sub db_loaddropdown()

        Try
            Dim ds As DataSet
            Dim stringparam = ""
            stringparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
            ds = dbac.fn_sp_DataSet("RP_00033_S_StockPoint", stringparam)
            If Not ds Is Nothing Then
                dbac.sb_SelectInAssign(cboStockPoint, "Name", "StockPointID", ds.Tables(0))
                dbac.sb_SelectInList(cboStockPoint, -1)
            End If
        Catch ex As Exception
        End Try

    End Sub

#Region "Rights"
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.SALESRETURN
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
                    'Else
                    '    hidrights.Value = dbac.fn_Get2DTString(dsUR.Tables("ModulesUserRights"), dsUR.Tables("ModulesUserRights1"), dsUR.Tables("ModulesUserRights2"), Session("isSupervisor"))
                    '    Dim strRights As String = hidrights.Value
                    '    Dim arRights = strRights.Split("_")
                    '    If arRights(4) = "N" Then
                    '        Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                    '    End If
                End If
            End If

           
        Catch ex As Exception
        End Try
    End Sub
#End Region

    Private Sub SetDefaultDate()
        Dim dtTodayDate As Date
        dtTodayDate = dbac.fn_LocalDt(Session("offset"))

        If dtTodayDate >= hidFinStartDate.Value And dtTodayDate <= hidFinEndDate.Value Then
            txtDateTo.Value = Format(dtTodayDate, "dd-MMM-yyyy")
            hidDefaultEndDate.Value = Format(dtTodayDate, "dd-MMM-yyyy")
        Else
            txtDateTo.Value = hidFinEndDate.Value
            hidDefaultEndDate.Value = hidFinEndDate.Value
        End If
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
        Dim strTemp_Item As String = ""
        Dim strSQL As String = ""
        Dim dsSD As New DataSet
        Dim DS As New DataSet
        Dim StrParam As String
        Try
            Session("DS_SRR") = Nothing

            Dim strFDate As String = ""
            Dim strTDate As String = ""

            StrParam = ""
            If hiddetail.Value = 1 Then
                StrParam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
            Else
                StrParam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
            End If
            StrParam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)

            StrParam &= dbac.fn_concat("DateFrom", EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", txtDateFrom.Value), 1)
            StrParam &= dbac.fn_concat("DateTo", EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", txtDateTo.Value), 1)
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


            'If (cboAgainst.SelectedItem.Value = -1) Then
            '    StrParam &= dbac.fn_concat("Against", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            'Else
            '    StrParam &= dbac.fn_concat("Against", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboAgainst.SelectedValue, 1)
            'End If


            StrParam &= dbac.fn_concat("Customer", EnumDbtype.DbTypeInteger, hidcustomerid.Value, 1)

            If (cboStockPoint.SelectedItem.Value = -1) Then
                StrParam &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            Else
                StrParam &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboStockPoint.SelectedValue, 1)
            End If




            If hiddetail.Value = 1 Then
                If (cboType.SelectedItem.Value = -1) Then
                    StrParam &= dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                Else
                    StrParam &= dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboType.SelectedValue, 1)
                End If

            Else

                If (cboType.SelectedItem.Value = -1) Then
                    StrParam &= dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 0)
                Else
                    StrParam &= dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboType.SelectedValue, 0)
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
                strSQL = "USP_50093_S_SalesReturn_Detail_DevEx"
            Else
                strSQL = "USP_50092_S_SalesReturn_Master_DevEx"
            End If
            dbac.fn_ReportDataSet(strSQL, StrParam, DS, "SRR", 500)
            If Not DS Is Nothing Then
                If DS.Tables.Count > 0 Then
                    Session("DS_SRR") = DS
                End If
            End If
            If Not Session("DS_SRR") Is Nothing Then
                sb_LoadReport()
            End If
        Catch ex As Exception
        End Try

    End Sub

    Private Sub sb_LoadReport()
        Try
            If hiddetail.Value = 1 Then
                If Not Session("DS_SRR") Is Nothing Then
                    gv_SalesReturnRegisterDetail.DataSource = Session("DS_SRR")
                    gv_SalesReturnRegisterDetail.DataBind()
                End If
            Else
                If Not Session("DS_SRR") Is Nothing Then
                    gv_SalesReturnRegisterMaster.DataSource = Session("DS_SRR")
                    gv_SalesReturnRegisterMaster.DataBind()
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
                gv_SalesReturnRegisterMaster.ClearSort()
                gv_SalesReturnRegisterMaster.FilterExpression = ""
                gv_SalesReturnRegisterMaster.FilterExpression = String.Empty
                gv_SalesReturnRegisterMaster.DetailRows.CollapseAllRows()
                gv_SalesReturnRegisterMaster.PageIndex = 0

                For i = 0 To gv_SalesReturnRegisterMaster.Columns.Count - 1
                    gv_SalesReturnRegisterMaster.Columns(i).Visible = True
                    gv_SalesReturnRegisterMaster.FilterExpression = ""
                    gv_SalesReturnRegisterMaster.Columns(i).VisibleIndex = i
                Next
            Else
                sb_Load()
                gv_SalesReturnRegisterDetail.ClearSort()
                gv_SalesReturnRegisterDetail.FilterExpression = ""
                gv_SalesReturnRegisterDetail.FilterExpression = String.Empty
                gv_SalesReturnRegisterDetail.DetailRows.CollapseAllRows()
                gv_SalesReturnRegisterDetail.PageIndex = 0
                For i = 0 To gv_SalesReturnRegisterDetail.Columns.Count - 1
                    gv_SalesReturnRegisterDetail.Columns(i).Visible = True
                    gv_SalesReturnRegisterDetail.FilterExpression = ""
                    gv_SalesReturnRegisterDetail.Columns(i).VisibleIndex = i
                Next
            End If
            If hiddetail.Value = 1 Then
                UpnlgrdDetail.Update()
            Else
                UpnlgrdMaster.Update()
            End If
            uplFilter.Update()
        Catch ex As Exception
        End Try
        If hiddetail.Value = 1 Then
            Dim sortOrder As String = cboOrderBy.SelectedItem.Value.ToString()
            If sortOrder = "1" And cboOrder.SelectedValue = "1" Then
                gv_SalesReturnRegisterDetail.SortBy(gv_SalesReturnRegisterDetail.Columns("No"), DevExpress.Data.ColumnSortOrder.Ascending)
                gv_SalesReturnRegisterDetail.DataBind()
            ElseIf sortOrder = "2" And cboOrder.SelectedValue = "1" Then
                gv_SalesReturnRegisterDetail.SortBy(gv_SalesReturnRegisterDetail.Columns("Date"), DevExpress.Data.ColumnSortOrder.Ascending)
                gv_SalesReturnRegisterDetail.DataBind()
            ElseIf sortOrder = "3" And cboOrder.SelectedValue = "1" Then
                gv_SalesReturnRegisterDetail.SortBy(gv_SalesReturnRegisterDetail.Columns("Customer"), DevExpress.Data.ColumnSortOrder.Ascending)
                gv_SalesReturnRegisterDetail.DataBind()
            ElseIf sortOrder = "1" And cboOrder.SelectedValue = "-1" Then
                gv_SalesReturnRegisterDetail.SortBy(gv_SalesReturnRegisterDetail.Columns("No"), DevExpress.Data.ColumnSortOrder.Descending)
                gv_SalesReturnRegisterDetail.DataBind()
            ElseIf sortOrder = "2" And cboOrder.SelectedValue = "-1" Then
                gv_SalesReturnRegisterDetail.SortBy(gv_SalesReturnRegisterDetail.Columns("Date"), DevExpress.Data.ColumnSortOrder.Descending)
                gv_SalesReturnRegisterDetail.DataBind()
            ElseIf sortOrder = "3" And cboOrder.SelectedValue = "-1" Then
                gv_SalesReturnRegisterDetail.SortBy(gv_SalesReturnRegisterDetail.Columns("Customer"), DevExpress.Data.ColumnSortOrder.Descending)
                gv_SalesReturnRegisterDetail.DataBind()
            Else
                gv_SalesReturnRegisterDetail.ClearSort()
            End If
        Else
            Dim sortOrder As String = cboOrderBy.SelectedItem.Value.ToString()
            If sortOrder = "1" And cboOrder.SelectedValue = "1" Then
                gv_SalesReturnRegisterMaster.SortBy(gv_SalesReturnRegisterMaster.Columns("No"), DevExpress.Data.ColumnSortOrder.Ascending)
                gv_SalesReturnRegisterMaster.DataBind()
            ElseIf sortOrder = "2" And cboOrder.SelectedValue = "1" Then
                gv_SalesReturnRegisterMaster.SortBy(gv_SalesReturnRegisterMaster.Columns("Date"), DevExpress.Data.ColumnSortOrder.Ascending)
                gv_SalesReturnRegisterMaster.DataBind()
            ElseIf sortOrder = "3" And cboOrder.SelectedValue = "1" Then
                gv_SalesReturnRegisterMaster.SortBy(gv_SalesReturnRegisterMaster.Columns("Customer"), DevExpress.Data.ColumnSortOrder.Ascending)
                gv_SalesReturnRegisterMaster.DataBind()
            ElseIf sortOrder = "1" And cboOrder.SelectedValue = "-1" Then
                gv_SalesReturnRegisterMaster.SortBy(gv_SalesReturnRegisterMaster.Columns("No"), DevExpress.Data.ColumnSortOrder.Descending)
                gv_SalesReturnRegisterMaster.DataBind()
            ElseIf sortOrder = "2" And cboOrder.SelectedValue = "-1" Then
                gv_SalesReturnRegisterMaster.SortBy(gv_SalesReturnRegisterMaster.Columns("Date"), DevExpress.Data.ColumnSortOrder.Descending)
                gv_SalesReturnRegisterMaster.DataBind()
            ElseIf sortOrder = "3" And cboOrder.SelectedValue = "-1" Then
                gv_SalesReturnRegisterMaster.SortBy(gv_SalesReturnRegisterMaster.Columns("Customer"), DevExpress.Data.ColumnSortOrder.Descending)
                gv_SalesReturnRegisterMaster.DataBind()
            Else
                gv_SalesReturnRegisterMaster.ClearSort()
            End If
        End If

        For Each column As GridViewColumn In gv_SalesReturnRegisterMaster.Columns
            Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
            If col IsNot Nothing Then
                For inti As Integer = 0 To gv_SalesReturnRegisterMaster.VisibleRowCount - 1
                    Dim value As Object = gv_SalesReturnRegisterMaster.GetRowValues(inti, col.FieldName)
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


        For Each column As GridViewColumn In gv_SalesReturnRegisterDetail.Columns
            Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
            If col IsNot Nothing Then
                For inti As Integer = 0 To gv_SalesReturnRegisterDetail.VisibleRowCount - 1
                    Dim value As Object = gv_SalesReturnRegisterDetail.GetRowValues(inti, col.FieldName)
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
            db_loaddropdown()
            usrctrlCustomer.UsrCtrlText = ""
            usrctrlCustomer.UsrCtrlValue = ""
            hidCustomer.Value = ""
            txtVoucherFrom.Text = ""
            txtVoucherTo.Text = ""
            hidcustomerid.Value = ""
            usrctrlCustomer.UsrCtrl_AcceptChanges()
            chkFilters.Checked = True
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
            uplFilter.Update()
            txtVoucherTo.Text = ""
            txtVoucherTo.Text = ""
            txtDateFrom.Value = hidFinStartDate.Value
            txtDateTo.Value = hidDefaultEndDate.Value
            Chkdetailed.Checked = False
            Chkdetailed.Enabled = False
            hiddetail.Value = 0
            Session("DS_SRR") = Nothing
            'If hiddetail.Value = 1 Then
            gv_SalesReturnRegisterDetail.DataSourceID = ""
            gv_SalesReturnRegisterDetail.DataSource = Nothing
            gv_SalesReturnRegisterDetail.DataBind()
            gv_SalesReturnRegisterDetail.FilterEnabled = False
            gv_SalesReturnRegisterDetail.DetailRows.CollapseAllRows()
            gv_SalesReturnRegisterDetail.FilterExpression = String.Empty
            gv_SalesReturnRegisterDetail.ClearSort()
            gv_SalesReturnRegisterDetail.PageIndex = 0
            For i = 0 To gv_SalesReturnRegisterDetail.Columns.Count - 1
                gv_SalesReturnRegisterDetail.Columns(i).Visible = True
                gv_SalesReturnRegisterDetail.Columns(i).VisibleIndex = i
            Next          
            gv_SalesReturnRegisterMaster.DataSourceID = ""
            gv_SalesReturnRegisterMaster.DataSource = Nothing
            gv_SalesReturnRegisterMaster.DataBind()
            gv_SalesReturnRegisterMaster.FilterEnabled = False
            gv_SalesReturnRegisterMaster.DetailRows.CollapseAllRows()
            gv_SalesReturnRegisterMaster.FilterExpression = String.Empty
            gv_SalesReturnRegisterMaster.ClearSort()
            gv_SalesReturnRegisterMaster.PageIndex = 0
            For i = 0 To gv_SalesReturnRegisterMaster.Columns.Count - 1
                gv_SalesReturnRegisterMaster.Columns(i).Visible = True
                gv_SalesReturnRegisterMaster.Columns(i).VisibleIndex = i
            Next            
            gv_SalesReturnRegisterMaster.DataSourceID = ""
            gv_SalesReturnRegisterMaster.DataSource = Nothing
            gv_SalesReturnRegisterMaster.DataBind()
            UpnlgrdDetail.Update()
            gv_SalesReturnRegisterMaster.DataSourceID = ""
            gv_SalesReturnRegisterMaster.DataSource = Nothing
            gv_SalesReturnRegisterMaster.DataBind()
            UpnlgrdMaster.Update()
            sb_Clear()
        Catch ex As Exception
        End Try

    End Sub

    Private Sub sb_Clear()
        If hiddetail.Value = 1 Then
            ItemGridPanel.Style.Add("display", "table-cell")
            PnlMaster.Style.Add("display", "none")
            pnlDetailed.Style.Add("display", "table-cell")
            UpnlgrdDetail.Update()
            upnlproperty.Update()
        Else
            ItemGridPanel.Style.Add("display", "none")
            PnlMaster.Style.Add("display", "table-cell")
            pnlDetailed.Style.Add("display", "none")
            UpnlgrdMaster.Update()
            Dim GVProperties As DataList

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

        Session("DS_SRR") = Nothing
        gv_SalesReturnRegisterMaster.DataSource = Nothing
        gv_SalesReturnRegisterMaster.DataBind()
        UpnlgrdMaster.Update()
        gv_SalesReturnRegisterMaster.DataSource = Nothing
        gv_SalesReturnRegisterMaster.DataBind()
        UpnlgrdDetail.Update()
        sb_Clear()

    End Sub

    Protected Sub btn_Export_Click(sender As Object, e As EventArgs) Handles btn_Export.Click

        Try
            If hiddetail.Value = 1 Then
                gvExport_SaleReturnDev.GridViewID = "gv_SalesReturnRegisterDetail"
                gvExport_SaleReturnDev.FileName = "Sales Return Register New"
            Else
                gvExport_SaleReturnDev.GridViewID = "gv_SalesReturnRegisterMaster"
                gvExport_SaleReturnDev.FileName = "Sales Return Register New"
            End If
            If cboExport.SelectedItem.Value = "1" Then
                gvExport_SaleReturnDev.Landscape = True
                gvExport_SaleReturnDev.PageHeader.Right = String.Format("{0}  {1}", DateTime.Now.ToString("dd-MMM-yyyy"), DateTime.Now.ToString(" h:mm tt"))
                gvExport_SaleReturnDev.PageFooter.Right = "[Page # of Pages #]"
                gvExport_SaleReturnDev.WritePdfToResponse()
            ElseIf cboExport.SelectedItem.Value = "2" Then
                gvExport_SaleReturnDev.Landscape = True
                Dim options As New DevExpress.XtraPrinting.XlsxExportOptionsEx
                options.ExportType = DevExpress.Export.ExportType.WYSIWYG
                options.SuppressMaxColumnsWarning = True
                options.TextExportMode = TextExportMode.Text
                options.AllowSortingAndFiltering = DevExpress.Utils.DefaultBoolean.True
                gvExport_SaleReturnDev.WriteXlsxToResponse(options)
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
            Dim rpStockPoint As String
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

            strReportName = "Sales Return Register New"
            Dim expVno As String
            expVno = ""
            If txtDateFrom.Value <> "" And txtDateTo.Value <> "" Then
                expVno &= " V.Date From : " + txtDateFrom.Value + " and V.Date To : " + txtDateTo.Value + ", "
            ElseIf txtDateFrom.Value <> "" Then
                expVno &= " V.Date From : " + txtDateFrom.Value + ", "
            ElseIf txtDateTo.Value <> "" Then
                expVno &= " V.Date To : " + txtDateTo.Value + ", "
            End If
            If txtVoucherFrom.Text <> "" And txtVoucherTo.Text <> "" Then
                expVno &= " V.No From: " + txtVoucherFrom.Text + " and V.No To " + txtVoucherTo.Text + ", "
            ElseIf txtVoucherFrom.Text <> "" Then
                expVno &= " V.No From : " + txtVoucherFrom.Text + ", "
            ElseIf txtVoucherTo.Text <> "" Then
                expVno &= " V.No To : " + txtVoucherTo.Text + ", "
            End If
            If usrctrlCustomer.UsrCtrlText <> "" Then
                expVno &= " Customer : " + usrctrlCustomer.UsrCtrlText + ", "
            End If
            If cboStockPoint.SelectedValue <> "-1" Then
                expVno &= " Stock Point : " + cboStockPoint.SelectedItem.Text + ", "
            End If
            If cboType.SelectedValue <> "-1" Then
                expVno &= " Type : " + cboType.SelectedItem.Text + ", "
            End If

            If cboOrderBy.SelectedValue <> "" Then
                expVno &= " OrderBy : " + cboOrderBy.SelectedItem.Text + ", "
            End If

            If cboOrder.SelectedValue <> "" Then
                expVno &= " SortBy : " + cboOrder.SelectedItem.Text + ", "
            End If


            Dim ReportHeader As String
            ReportHeader = "{\rtf1\ansi\ansicpg1252\deff0\deflang1033{\fonttbl{\f0\fnil\fcharset0 Times New Roman;}}\viewkind4\uc1\pard\qc\b\fs28 " & strSubscriber & "\fs32\par\b0\fs22 " & Strheading & "\par\fs10\par\b\fs24 " & strReportName & "\par\b0\fs20\par " & expVno & " \par\par}"
            gvExport_SaleReturnDev.ReportHeader = ReportHeader
        Catch ex As Exception
        End Try
    End Sub


    Protected Sub gv_SalesReturnRegisterMaster_CustomColumnDisplayText(sender As Object, e As ASPxGridViewColumnDisplayTextEventArgs) Handles gv_SalesReturnRegisterMaster.CustomColumnDisplayText

        Try
            If e.Column.Caption = "S.No" Then
                e.DisplayText = e.VisibleRowIndex.ToString + 1
            End If
        Catch ex As Exception
        End Try



        Dim HiIn As CultureInfo = New CultureInfo("hi-In")
        Try
            If e.Value Is DBNull.Value Then
                If e.Column.FieldName = "TotalAmount" Then
                End If
            Else
                If e.Column.FieldName = "TotalAmount" Then
                    Dim Price As Decimal
                    Price = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16
                    Pre = Price.ToString.IndexOf(".") + 1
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
        Catch ex As Exception
        End Try
        Try
            If e.Value Is DBNull.Value Then

                If e.Column.FieldName = "TotalQuantity" Then
                End If
            Else
                If e.Column.FieldName = "TotalQuantity" Then
                    Dim Price As Decimal
                    Price = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16
                    Pre = Price.ToString.IndexOf(".") + 1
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
        Catch ex As Exception
        End Try


        Try
            If e.Value Is DBNull.Value Then

                If e.Column.FieldName = "TotalTaxAmount" Then
                End If
            Else
                If e.Column.FieldName = "TotalTaxAmount" Then
                    Dim Price As Decimal
                    Price = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16
                    Pre = Price.ToString.IndexOf(".") + 1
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
        Catch ex As Exception
        End Try




        Try
            If e.Value Is DBNull.Value Then

                If e.Column.FieldName = "TotalQuantity" Then
                End If
            Else
                If e.Column.FieldName = "TotalQuantity" Then
                    Dim Price As Decimal
                    Price = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16
                    Pre = Price.ToString.IndexOf(".") + 1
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
        Catch ex As Exception
        End Try



        Try
            If e.Value Is DBNull.Value Then

                If e.Column.FieldName = "GrandTotalAmount" Then
                End If
            Else
                If e.Column.FieldName = "GrandTotalAmount" Then
                    Dim Price As Decimal
                    Price = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16
                    Pre = Price.ToString.IndexOf(".") + 1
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
        Catch ex As Exception
        End Try



    End Sub

    Protected Sub gv_SalesReturnRegisterDetail_CustomColumnDisplayText(sender As Object, e As ASPxGridViewColumnDisplayTextEventArgs) Handles gv_SalesReturnRegisterDetail.CustomColumnDisplayText
        Try
            If e.Column.Caption = "S.No" Then
                e.DisplayText = e.VisibleRowIndex.ToString + 1
            End If
        Catch ex As Exception
        End Try



        Dim HiIn As CultureInfo = New CultureInfo("hi-In")

        Try
            If e.Value Is DBNull.Value Then

                If e.Column.FieldName = "GrandTotalAmount" Then
                End If
            Else
                If e.Column.FieldName = "GrandTotalAmount" Then
                    Dim Price As Decimal
                    Price = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16
                    Pre = Price.ToString.IndexOf(".") + 1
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
        Catch ex As Exception
        End Try


        Try

            If e.Value Is DBNull.Value Then
                If e.Column.FieldName = "Amount_Item" Then
                End If
            Else
                If e.Column.FieldName = "Amount_Item" Then
                    Dim Price As Decimal
                    Price = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16
                    Pre = Price.ToString.IndexOf(".") + 1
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
        Catch ex As Exception
        End Try


        Try

            If e.Value Is DBNull.Value Then
                If e.Column.FieldName = "Amount_Other" Then
                End If
            Else
                If e.Column.FieldName = "Amount_Other" Then
                    Dim Price As Decimal
                    Price = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16
                    Pre = Price.ToString.IndexOf(".") + 1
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
        Catch ex As Exception
        End Try


        Try

            If e.Value Is DBNull.Value Then
                If e.Column.FieldName = "Amount_Tax" Then
                End If
            Else
                If e.Column.FieldName = "Amount_Tax" Then
                    Dim Price As Decimal
                    Price = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16
                    Pre = Price.ToString.IndexOf(".") + 1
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
        Catch ex As Exception
        End Try



        Try

            If e.Value Is DBNull.Value Then
                If e.Column.FieldName = "Amount_Item" Then
                End If
            Else
                If e.Column.FieldName = "Amount_Item" Then
                    Dim Price As Decimal
                    Price = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16
                    Pre = Price.ToString.IndexOf(".") + 1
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
        Catch ex As Exception
        End Try



        Try
            If e.Value Is DBNull.Value Then
                If e.Column.FieldName = "TotalAmount" Then
                End If
            Else
                If e.Column.FieldName = "TotalAmount" Then
                    Dim Price As Decimal
                    Price = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16
                    Pre = Price.ToString.IndexOf(".") + 1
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
        Catch ex As Exception
        End Try
        Try
            If e.Value Is DBNull.Value Then

                If e.Column.FieldName = "TotalQuantity" Then
                End If
            Else
                If e.Column.FieldName = "TotalQuantity" Then
                    Dim Price As Decimal
                    Price = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16
                    Pre = Price.ToString.IndexOf(".") + 1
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
        Catch ex As Exception
        End Try


        Try
            If e.Value Is DBNull.Value Then

                If e.Column.FieldName = "TotalTaxAmount" Then
                End If
            Else
                If e.Column.FieldName = "TotalTaxAmount" Then
                    Dim Price As Decimal
                    Price = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16
                    Pre = Price.ToString.IndexOf(".") + 1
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
        Catch ex As Exception
        End Try




        Try
            If e.Value Is DBNull.Value Then

                If e.Column.FieldName = "TotalQuantity" Then
                End If
            Else
                If e.Column.FieldName = "TotalQuantity" Then
                    Dim Price As Decimal
                    Price = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16
                    Pre = Price.ToString.IndexOf(".") + 1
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
        Catch ex As Exception
        End Try
    End Sub

    Protected Sub gv_SalesReturnRegisterDetail_CustomGroupDisplayText(sender As Object, e As ASPxGridViewColumnDisplayTextEventArgs) Handles gv_SalesReturnRegisterDetail.CustomGroupDisplayText
        If e.Column.FieldName = "Date" Then
            e.DisplayText = Convert.ToDateTime(e.Value).ToString("dd-MMM-yyyy")
        End If
    End Sub

    Protected Sub gv_SalesReturnRegisterDetail_HtmlDataCellPrepared(sender As Object, e As ASPxGridViewTableDataCellEventArgs) Handles gv_SalesReturnRegisterDetail.HtmlDataCellPrepared
        If e.DataColumn.FieldName = "Reference" Then
            e.Cell.Style("Word-Wrap") = "break-word"
        End If

        If e.DataColumn.FieldName = "Remarks" Then
            e.Cell.Style("Word-Wrap") = "break-word"
        End If

        If e.DataColumn.FieldName = "CustAddress" Then
            e.Cell.Style("Word-Wrap") = "break-word"
        End If

        If e.DataColumn.FieldName = "Customer" Then
            e.Cell.Style("Word-Wrap") = "break-word"
        End If

    End Sub

    Protected Sub gv_SalesReturnRegisterMaster_CustomGroupDisplayText(sender As Object, e As ASPxGridViewColumnDisplayTextEventArgs) Handles gv_SalesReturnRegisterMaster.CustomGroupDisplayText
        If e.Column.FieldName = "Date" Then
            e.DisplayText = Convert.ToDateTime(e.Value).ToString("dd-MMM-yyyy")
        End If
    End Sub

    Protected Sub gv_SalesReturnRegisterMaster_HtmlDataCellPrepared(sender As Object, e As ASPxGridViewTableDataCellEventArgs) Handles gv_SalesReturnRegisterMaster.HtmlDataCellPrepared
        If e.DataColumn.FieldName = "Reference" Then
            e.Cell.Style("Word-Wrap") = "break-word"
        End If

        If e.DataColumn.FieldName = "Remarks" Then
            e.Cell.Style("Word-Wrap") = "break-word"
        End If

        If e.DataColumn.FieldName = "CustAddress" Then
            e.Cell.Style("Word-Wrap") = "break-word"
        End If

        If e.DataColumn.FieldName = "Customer" Then
            e.Cell.Style("Word-Wrap") = "break-word"
        End If

    End Sub
End Class
