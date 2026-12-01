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
Imports DevExpress.XtraGrid.Views.Grid

Partial Class Reports_RP_SalesOrderReg_DevEx
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim dsUr As New DataSet
    Dim modRights As New ModuleRights
    Dim Con As Integer

    

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        hidCurDate.Value = Now.Date.ToString("dd-MMM-yyyy")
        Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
        Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
        Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDueDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDueDateFrom',ifFormat:'dd-M-y',button:'btnDueDate',singleClick:false});</SCRIPT>")
        Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDueDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDueDateTo',ifFormat:'dd-M-y',button:'btnDueDateTo',singleClick:false});</SCRIPT>")
        Me.btnSearch.Attributes.Add("OnClick", "return fnvnovalidate();")      
        Dim hid_PartNumber As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlPartNumber"), HiddenField)
        Dim hid_ItemId As HiddenField = CType(Me.GRID.FindControl("hidItemID"), HiddenField)
        If hid_PartNumber.Value = "" Then
            hid_ItemId.Value = ""
        End If
        usrctrlCustomer.UsrCtrlText = hidCustomer.Value
        usrctrlCustomer.UsrCtrlValue = hidCustomerID.Value

        If Not Page.IsPostBack Then
            sb_ModuleDet()
            sb_Rights()
            'db_loaddropdown()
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
            Grd_SalesOrderMast.DataSourceID = ""
            Grd_SalesOrderDet.DataSourceID = ""
        ElseIf Not Session("DS_SOItemlist") Is Nothing Then
            If hiddetail.Value = 1 Then
                ItemGridPanel.Style.Add("display", "table-cell")
            End If
            sb_Assignvalues_ItemProperty()
            sb_Load()
        End If
        HidFinYear.Value = HttpContext.Current.Session("FinYear")
        Me.ClientScript.RegisterStartupScript(Me.GetType(), "test", "<script language='javascript'>fnchkchange();</script>")

       
    End Sub


    Protected Sub BtnSearch_Click(sender As Object, e As EventArgs) Handles BtnSearch.Click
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
                Grd_SalesOrderMast.ClearSort()

                Grd_SalesOrderMast.FilterExpression = ""

                Grd_SalesOrderMast.FilterExpression = String.Empty
                Grd_SalesOrderMast.DetailRows.CollapseAllRows()
                Grd_SalesOrderMast.PageIndex = 0

                For i = 0 To Grd_SalesOrderMast.Columns.Count - 1
                    Grd_SalesOrderMast.Columns(i).Visible = True
                    Grd_SalesOrderMast.FilterExpression = ""
                    Grd_SalesOrderMast.Columns(i).VisibleIndex = i
                Next
            Else
                sb_Load()
                'sb_LoadReport()
                Grd_SalesOrderDet.ClearSort()

                Grd_SalesOrderDet.FilterExpression = ""

                Grd_SalesOrderDet.FilterExpression = String.Empty
                Grd_SalesOrderDet.DetailRows.CollapseAllRows()
                Grd_SalesOrderDet.PageIndex = 0

                For i = 0 To Grd_SalesOrderDet.Columns.Count - 1
                    Grd_SalesOrderDet.Columns(i).Visible = True
                    Grd_SalesOrderDet.FilterExpression = ""
                    Grd_SalesOrderDet.Columns(i).VisibleIndex = i
                Next
            End If

            If hiddetail.Value = 1 Then
                upnlGridDet.Update()
            Else
                upnlGridMast.Update()
            End If
            uplFilter.Update()

            If hiddetail.Value = 1 Then
                If cboOrderBy.SelectedValue = -1 And cboSortBy.SelectedValue = 1 Then
                    Grd_SalesOrderDet.SortBy(Grd_SalesOrderDet.Columns("VNo"), DevExpress.Data.ColumnSortOrder.Ascending)
                ElseIf cboOrderBy.SelectedValue = -1 And cboSortBy.SelectedValue = -1 Then
                    Grd_SalesOrderDet.SortBy(Grd_SalesOrderDet.Columns("VNo"), DevExpress.Data.ColumnSortOrder.Descending)
                ElseIf cboOrderBy.SelectedValue = 1 And cboSortBy.SelectedValue = 1 Then
                    Grd_SalesOrderDet.SortBy(Grd_SalesOrderDet.Columns("Date"), DevExpress.Data.ColumnSortOrder.Ascending)
                ElseIf cboOrderBy.SelectedValue = 1 And cboSortBy.SelectedValue = -1 Then
                    Grd_SalesOrderDet.SortBy(Grd_SalesOrderDet.Columns("Date"), DevExpress.Data.ColumnSortOrder.Descending)
                ElseIf cboOrderBy.SelectedValue = 2 And cboSortBy.SelectedValue = 1 Then
                    Grd_SalesOrderDet.SortBy(Grd_SalesOrderDet.Columns("Customer"), DevExpress.Data.ColumnSortOrder.Ascending)
                ElseIf cboOrderBy.SelectedValue = 2 And cboSortBy.SelectedValue = -1 Then
                    Grd_SalesOrderDet.SortBy(Grd_SalesOrderDet.Columns("Customer"), DevExpress.Data.ColumnSortOrder.Descending)
                End If
            Else
                If cboOrderBy.SelectedValue = -1 And cboSortBy.SelectedValue = 1 Then
                    Grd_SalesOrderMast.SortBy(Grd_SalesOrderMast.Columns("No"), DevExpress.Data.ColumnSortOrder.Ascending)
                ElseIf cboOrderBy.SelectedValue = -1 And cboSortBy.SelectedValue = -1 Then
                    Grd_SalesOrderMast.SortBy(Grd_SalesOrderMast.Columns("No"), DevExpress.Data.ColumnSortOrder.Descending)
                ElseIf cboOrderBy.SelectedValue = 1 And cboSortBy.SelectedValue = 1 Then
                    Grd_SalesOrderMast.SortBy(Grd_SalesOrderMast.Columns("Date"), DevExpress.Data.ColumnSortOrder.Ascending)
                ElseIf cboOrderBy.SelectedValue = 1 And cboSortBy.SelectedValue = -1 Then
                    Grd_SalesOrderMast.SortBy(Grd_SalesOrderMast.Columns("Date"), DevExpress.Data.ColumnSortOrder.Descending)
                ElseIf cboOrderBy.SelectedValue = 2 And cboSortBy.SelectedValue = 1 Then
                    Grd_SalesOrderMast.SortBy(Grd_SalesOrderMast.Columns("Customer"), DevExpress.Data.ColumnSortOrder.Ascending)
                ElseIf cboOrderBy.SelectedValue = 2 And cboSortBy.SelectedValue = -1 Then
                    Grd_SalesOrderMast.SortBy(Grd_SalesOrderMast.Columns("Customer"), DevExpress.Data.ColumnSortOrder.Descending)
                End If
            End If

            For Each column As GridViewColumn In Grd_SalesOrderMast.Columns
                Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
                If col IsNot Nothing Then
                    For inti As Integer = 0 To Grd_SalesOrderMast.VisibleRowCount - 1
                        Dim value As Object = Grd_SalesOrderMast.GetRowValues(inti, col.FieldName)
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

            For Each column As GridViewColumn In Grd_SalesOrderDet.Columns
                Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
                If col IsNot Nothing Then
                    For inti As Integer = 0 To Grd_SalesOrderDet.VisibleRowCount - 1
                        Dim value As Object = Grd_SalesOrderDet.GetRowValues(inti, col.FieldName)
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

    Public Sub SetDefaultDate()
        Dim dtTodayDate As Date
        dtTodayDate = dbac.fn_LocalDt(Session("date"))

        If dtTodayDate >= hidFinStartDate.Value And dtTodayDate <= hidFinEndDate.Value Then
            txtDateTo.Value = Format(dtTodayDate, "dd-MMM-yyyy")
            hidDefaultEndDate.Value = Format(dtTodayDate, "dd-MMM-yyyy")
        Else
            txtDateTo.Value = hidFinEndDate.Value
            hidDefaultEndDate.Value = hidFinEndDate.Value
        End If

    End Sub
#Region "Rights"
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.SALESORDER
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
                    'Else
                    '    hidrights.Value = dbac.fn_Get2DTString(dsUr.Tables("ModulesUserRights"), dsUr.Tables("ModulesUserRights1"), dsUr.Tables("ModulesUserRights2"), Session("isSupervisor"))
                    '    Dim strRights As String = hidrights.Value
                    '    Dim arRights = strRights.Split("_")
                    '    If arRights(4) = "N" Then
                    '        Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                    '    End If
                End If
            End If


           

        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
#End Region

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
            Session("DS_SOItemlist") = Nothing

            Dim strFDate As String = ""
            Dim strTDate As String = ""

            StrParam = ""
            StrParam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)

            StrParam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
            If txtVoucherFrom.Text <> "" Then
                StrParam &= dbac.fn_concat("VNoFrom", EnumDbtype.DbTypeVarChar, txtVoucherFrom.Text, 1)
            Else
                StrParam &= dbac.fn_concat("VNoFrom", EnumDbtype.DbTypeVarChar, "", 1)
            End If
            If txtVoucherTo.Text <> "" Then
                StrParam &= dbac.fn_concat("VNoTo", EnumDbtype.DbTypeVarChar, txtVoucherTo.Text, 1)
            Else
                StrParam &= dbac.fn_concat("VNoTo", EnumDbtype.DbTypeVarChar, "", 1)
            End If
            StrParam &= dbac.fn_concat("DateFrom", EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", txtDateFrom.Value), 1)

            StrParam &= dbac.fn_concat("DateTo", EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", txtDateTo.Value), 1)

            If IsDate(txtDueDateFrom.Value) Then
                StrParam &= dbac.fn_concat("DueDateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, CDate(Me.txtDueDateFrom.Value), 1)
            Else
                StrParam &= dbac.fn_concat("DueDateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
            End If
            If IsDate(txtDueDateTo.Value) Then
                StrParam &= dbac.fn_concat("DueDateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, CDate(Me.txtDueDateTo.Value), 1)
            Else
                StrParam &= dbac.fn_concat("DueDateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
            End If

            StrParam &= dbac.fn_concat("Customer", EnumDbtype.DbTypeInteger, hidCustomerID.Value, 1)

            If (cboAgainst.SelectedItem.Value = "-1") Then
                StrParam &= dbac.fn_concat("Against", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            Else
                StrParam &= dbac.fn_concat("Against", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboAgainst.SelectedItem.Value, 1)
            End If

            If hiddetail.Value = 1 Then
                StrParam &= dbac.fn_concat("Status", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboStatus.SelectedItem.Value, 1)
            Else
                StrParam &= dbac.fn_concat("Status", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboStatus.SelectedItem.Value, 0)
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
                strSQL = "USP_50085_S_SaleOrderRegister_Detail_DevEx"
            Else
                strSQL = "USP_50082_S_SaleOrderRegister_Master_DevEx"
            End If

            dbac.fn_ReportDataSet(strSQL, StrParam, DS, "SOR", 500)

            If Not DS Is Nothing Then
                If DS.Tables.Count > 0 Then
                    Session("DS_SOItemlist") = DS
                End If
            End If

            If Not Session("DS_SOItemlist") Is Nothing Then
                sb_LoadReport()
            End If

        Catch ex As Exception
        End Try
    End Sub
    Private Sub sb_LoadReport()
        Try
            If hiddetail.Value = 1 Then
                If Not Session("DS_SOItemlist") Is Nothing Then
                    Grd_SalesOrderDet.DataSource = Session("DS_SOItemlist")
                    Grd_SalesOrderDet.DataBind()
                End If
            Else
                If Not Session("DS_SOItemlist") Is Nothing Then
                    Grd_SalesOrderMast.DataSource = Session("DS_SOItemlist")
                    Grd_SalesOrderMast.DataBind()
                End If
            End If
        Catch ex As Exception
        End Try
    End Sub

    Sub sb_Assignvalues_ItemProperty()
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

    Protected Sub Sb_ReportClear()
        If Grd_SalesOrderMast.Columns.Count > 0 Then
            Grd_SalesOrderMast.DetailRows.CollapseAllRows()
            Grd_SalesOrderMast.FilterEnabled = False
            Grd_SalesOrderMast.FilterExpression = ""
            Dim i As Integer
            For i = 0 To Grd_SalesOrderMast.Columns.Count - 1
                Grd_SalesOrderMast.UnGroup(Grd_SalesOrderMast.Columns(i))
            Next
            For i = 0 To Grd_SalesOrderMast.Columns.Count - 1
                Grd_SalesOrderMast.Columns(i).Visible = True
                Grd_SalesOrderMast.Columns(i).VisibleIndex = i
            Next


        End If
    End Sub


    Protected Sub BtnClear_Click(sender As Object, e As EventArgs) Handles BtnClear.Click
        Try

            usrctrlCustomer.UsrCtrlText = ""
            usrctrlCustomer.UsrCtrlValue = ""
            hidCustomer.Value = ""
            hidCustomerID.Value = ""
            usrctrlCustomer.UsrCtrl_AcceptChanges()
            'usrctrlSupllierrefno.UsrCtrlText = ""
            'usrctrlSupllierrefno.UsrCtrlValue = ""
            'hidSuppRefNo.Value = ""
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
            txtVoucherFrom.Text = ""
            txtVoucherTo.Text = ""
            'txtSuppRefNo.Text = ""
            cboAgainst.SelectedIndex = -1
            cboStatus.SelectedIndex = 0
            cboOrderBy.SelectedIndex = -1
            cboSortBy.SelectedIndex = -1
            txtDateFrom.Value = hidFinStartDate.Value
            txtDateTo.Value = hidDefaultEndDate.Value
            txtDueDateFrom.Value = ""
            txtDueDateTo.Value = ""
            cboExport.SelectedItem.Value = 1

            Chkdetailed.Checked = False
            Chkdetailed.Enabled = False
            hiddetail.Value = 0

            Session("DS_SOItemlist") = Nothing

            'If hiddetail.Value = 1 Then
            Grd_SalesOrderDet.DataSourceID = ""
            Grd_SalesOrderDet.DataSource = Nothing
            Grd_SalesOrderDet.DataBind()
            Grd_SalesOrderDet.FilterEnabled = False
            Grd_SalesOrderDet.DetailRows.CollapseAllRows()
            Grd_SalesOrderDet.FilterExpression = String.Empty
            Grd_SalesOrderDet.ClearSort()

            Grd_SalesOrderDet.PageIndex = 0

            For i = 0 To Grd_SalesOrderDet.Columns.Count - 1
                Grd_SalesOrderDet.Columns(i).Visible = True
                Grd_SalesOrderDet.Columns(i).VisibleIndex = i
            Next
            'UpnlgrdDetail.Update()

            'Else

            Grd_SalesOrderMast.DataSourceID = ""
            Grd_SalesOrderMast.DataSource = Nothing
            Grd_SalesOrderMast.DataBind()

            Grd_SalesOrderMast.FilterEnabled = False
            Grd_SalesOrderMast.DetailRows.CollapseAllRows()
            Grd_SalesOrderMast.FilterExpression = String.Empty
            Grd_SalesOrderMast.ClearSort()

            Grd_SalesOrderMast.PageIndex = 0

            For i = 0 To Grd_SalesOrderMast.Columns.Count - 1
                Grd_SalesOrderMast.Columns(i).Visible = True
                Grd_SalesOrderMast.Columns(i).VisibleIndex = i
            Next
            'UpnlgrdMaster.Update()
            'End If

            Grd_SalesOrderDet.DataSourceID = ""
            Grd_SalesOrderDet.DataSource = Nothing
            Grd_SalesOrderDet.DataBind()
            upnlGridDet.Update()
            Grd_SalesOrderMast.DataSourceID = ""
            Grd_SalesOrderMast.DataSource = Nothing
            Grd_SalesOrderMast.DataBind()
            upnlGridMast.Update()

            sb_Clear()

        Catch ex As Exception

        End Try
    End Sub

    Public Sub sb_Clear()
        If hiddetail.Value = 1 Then
            ItemGridPanel.Style.Add("display", "table-cell")
            PnlMaster.Style.Add("display", "none")
            pnlDetailed.Style.Add("display", "table-cell")
            upnlGridDet.Update()
            upnlproperty.Update()
        Else
            ItemGridPanel.Style.Add("display", "none")
            PnlMaster.Style.Add("display", "table-cell")
            pnlDetailed.Style.Add("display", "none")
            upnlGridMast.Update()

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

    Protected Sub btn_Export_Click(sender As Object, e As EventArgs) Handles btn_Export.Click
        Try
            If hiddetail.Value = 1 Then
                gvExport_SalesOrder.GridViewID = "Grd_SalesOrderDet"
                gvExport_SalesOrder.FileName = "Sales Order Register New"


            Else
                gvExport_SalesOrder.GridViewID = "Grd_SalesOrderMast"
                gvExport_SalesOrder.FileName = "Sales Order Register New"

            End If

            
            If cboExport.SelectedItem.Value = "1" Then
                gvExport_SalesOrder.Landscape = True
                gvExport_SalesOrder.PageHeader.Right = String.Format("{0}  {1}", DateTime.Now.ToString("dd-MMM-yyyy"), DateTime.Now.ToString(" h:mm tt"))
                gvExport_SalesOrder.PageFooter.Right = "[Page # of Pages #]"
                gvExport_SalesOrder.WritePdfToResponse()
            ElseIf cboExport.SelectedItem.Value = "2" Then
                gvExport_SalesOrder.Landscape = True
                'Dim opts As XlsExportOptions = New XlsExportOptions()
                'opts.Suppress256ColumnsWarning = True
                'gvExport_SalesOrder.WriteXlsToResponse(opts)

                Dim options As New DevExpress.XtraPrinting.XlsxExportOptionsEx
                options.ExportType = DevExpress.Export.ExportType.WYSIWYG
                options.SuppressMaxColumnsWarning = True
                options.TextExportMode = TextExportMode.Text
                gvExport_SalesOrder.WriteXlsxToResponse(options)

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

            strReportName = "Sales Order Register New"
            Dim expVno As String
            expVno = ""

            If txtVoucherFrom.Text <> "" And txtVoucherTo.Text <> "" Then
                expVno &= " V.No From: " + txtVoucherFrom.Text + " and V.No To " + txtVoucherTo.Text + ", "
            ElseIf txtVoucherFrom.Text <> "" Then
                expVno &= " V.No From : " + txtVoucherFrom.Text + ", "
            ElseIf txtVoucherTo.Text <> "" Then
                expVno &= " V.No To : " + txtVoucherTo.Text + ", "
            End If

            If txtDateFrom.Value <> "" And txtDateTo.Value <> "" Then
                expVno &= " Date From : " + txtDateFrom.Value + " and Date To : " + txtDateTo.Value + ", "
            ElseIf txtDateFrom.Value <> "" Then
                expVno &= " Date From : " + txtDateFrom.Value + ", "
            ElseIf txtDateTo.Value <> "" Then
                expVno &= " Date To : " + txtDateTo.Value + ", "
            End If

            If txtDueDateFrom.Value <> "" And txtDueDateTo.Value <> "" Then
                expVno &= " Due Date From : " + txtDueDateFrom.Value + " and Due Date To : " + txtDueDateTo.Value + ", "
            ElseIf txtDueDateFrom.Value <> "" Then
                expVno &= " Due Date From : " + txtDueDateFrom.Value + ", "
            ElseIf txtDueDateTo.Value <> "" Then
                expVno &= " Due Date To : " + txtDueDateTo.Value + ", "
            End If

            If usrctrlCustomer.UsrCtrlText <> "" Then
                expVno &= " Customer : " + usrctrlCustomer.UsrCtrlText + ", "
            Else
                expVno &= " Customer : " + usrctrlCustomer.UsrCtrlText + ", "
            End If

            If cboStatus.SelectedValue <> "0" Then
                expVno &= " Status : " + cboStatus.SelectedItem.Text + ", "
            End If
            If cboAgainst.SelectedValue <> "-1" Then
                expVno &= " Against : " + cboAgainst.SelectedItem.Text + ", "
            End If

            expVno &= " Order By : " + cboOrderBy.SelectedItem.Text + ", "

            expVno &= " Sort By : " + cboSortBy.SelectedItem.Text + ", "



            Dim ReportHeader As String
            ReportHeader = "{\rtf1\ansi\ansicpg1252\deff0\deflang1033{\fonttbl{\f0\fnil\fcharset0 Times New Roman;}}\viewkind4\uc1\pard\qc\b\fs28 " & strSubscriber & "\fs32\par\b0\fs22 " & Strheading & "\par\fs10\par\b\fs24 " & strReportName & "\par\b0\fs20\par " & expVno & " \par\par}"
            gvExport_SalesOrder.ReportHeader = ReportHeader

        Catch ex As Exception

        End Try
    End Sub


    Protected Sub Grd_SalesOrderMast_CustomColumnDisplayText(sender As Object, e As ASPxGridViewColumnDisplayTextEventArgs) Handles Grd_SalesOrderMast.CustomColumnDisplayText
        If e.Column.Caption = "S.No" Then
            e.DisplayText = e.VisibleRowIndex.ToString + 1
        End If

        Dim HiIn As CultureInfo = New CultureInfo("HI-In")

        If e.Value Is DBNull.Value Then
            If e.Column.FieldName = "TotalAmount" Then
                e.DisplayText = "0.00"
            End If
        Else
            If e.Column.FieldName = "TotalAmount" Then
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
            If e.Column.FieldName = "TotalTaxAmount" Then
                e.DisplayText = "0.00"
            End If
        Else
            If e.Column.FieldName = "TotalTaxAmount" Then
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
            If e.Column.FieldName = "TotalOtherAmount" Then
                e.DisplayText = "0.00"
            End If
        Else
            If e.Column.FieldName = "TotalOtherAmount" Then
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
            If e.Column.FieldName = "GrandTotalAmount" Then
                e.DisplayText = "0.00"
            End If
        Else
            If e.Column.FieldName = "GrandTotalAmount" Then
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

    End Sub

    Protected Sub Grd_SalesOrderDet_CustomColumnDisplayText(sender As Object, e As ASPxGridViewColumnDisplayTextEventArgs) Handles Grd_SalesOrderDet.CustomColumnDisplayText
        If e.Column.Caption = "S.No" Then
            e.DisplayText = e.VisibleRowIndex.ToString + 1
        End If

        Dim HiIn As CultureInfo = New CultureInfo("HI-In")

        If e.Value Is DBNull.Value Then
            If e.Column.FieldName = "Rate" Or e.Column.FieldName = "Amount" Or e.Column.FieldName = "TaxAmount" Or e.Column.FieldName = "OtherAmount" Then
                e.DisplayText = "0.00"
            End If
        Else
            If e.Column.FieldName = "Rate" Or e.Column.FieldName = "Amount" Or e.Column.FieldName = "TaxAmount" Or e.Column.FieldName = "OtherAmount" Then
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
            If e.Column.FieldName = "TotalAmount" Or e.Column.FieldName = "TotalTaxAmount" Or e.Column.FieldName = "TotalOtherAmount" Or e.Column.FieldName = "GrandTotalAmount" Then
                e.DisplayText = ""
            End If
        Else
            If e.Column.FieldName = "TotalAmount" Or e.Column.FieldName = "TotalTaxAmount" Or e.Column.FieldName = "TotalOtherAmount" Or e.Column.FieldName = "GrandTotalAmount" Then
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
    End Sub

    Protected Sub hidCustCheckChanged_ValueChanged(sender As Object, e As EventArgs) Handles hidCustCheckChanged.ValueChanged
        Session("DS_SOItemlist") = Nothing
        Grd_SalesOrderMast.DataSource = Nothing
        Grd_SalesOrderMast.DataBind()
        upnlGridMast.Update()

        Grd_SalesOrderDet.DataSource = Nothing
        Grd_SalesOrderDet.DataBind()
        upnlGridDet.Update()

        sb_Clear()
    End Sub


    Protected Sub Grd_SalesOrderMast_CustomGroupDisplayText(sender As Object, e As ASPxGridViewColumnDisplayTextEventArgs) Handles Grd_SalesOrderMast.CustomGroupDisplayText
        If e.Column.FieldName = "Date" Then
            e.DisplayText = Convert.ToDateTime(e.Value).ToString("dd-MMM-yyyy")
        End If
        If e.Column.FieldName = "DueDate" Then
            e.DisplayText = Convert.ToDateTime(e.Value).ToString("dd-MMM-yyyy")
        End If
        If e.Column.FieldName = "FollowupDate" Then
            e.DisplayText = Convert.ToDateTime(e.Value).ToString("dd-MMM-yyyy")
        End If
        If e.Column.FieldName = "ApprovedDate" Then
            'If e.Value <> "" Then
            e.DisplayText = Convert.ToDateTime(e.Value).ToString("dd-MMM-yyyy")
            'End If
        End If
    End Sub


    Protected Sub Grd_SalesOrderDet_CustomGroupDisplayText(sender As Object, e As ASPxGridViewColumnDisplayTextEventArgs) Handles Grd_SalesOrderDet.CustomGroupDisplayText
        If e.Column.FieldName = "Date" Then
            e.DisplayText = Convert.ToDateTime(e.Value).ToString("dd-MMM-yyyy")
        End If
        If e.Column.FieldName = "DueDate" Then
            e.DisplayText = Convert.ToDateTime(e.Value).ToString("dd-MMM-yyyy")
        End If
        If e.Column.FieldName = "FollowupDate" Then
            e.DisplayText = Convert.ToDateTime(e.Value).ToString("dd-MMM-yyyy")
        End If
        If e.Column.FieldName = "ApprovedDate" Then
            e.DisplayText = Convert.ToDateTime(e.Value).ToString("dd-MMM-yyyy")
        End If
    End Sub

    
    Protected Sub Grd_SalesOrderMast_HtmlDataCellPrepared(sender As Object, e As ASPxGridViewTableDataCellEventArgs) Handles Grd_SalesOrderMast.HtmlDataCellPrepared
        If e.DataColumn.FieldName = "Remarks" Then
            e.Cell.Style("word-wrap") = "break-word"
        End If

        If e.DataColumn.FieldName = "Reference" Then
            e.Cell.Style("word-wrap") = "break-word"
        End If

        If e.DataColumn.FieldName = "Address" Then
            e.Cell.Style("word-wrap") = "break-word"
        End If
    End Sub


    Protected Sub Grd_SalesOrderDet_HtmlDataCellPrepared(sender As Object, e As ASPxGridViewTableDataCellEventArgs) Handles Grd_SalesOrderDet.HtmlDataCellPrepared
        If e.DataColumn.FieldName = "Remarks" Then
            e.Cell.Style("word-wrap") = "break-word"
        End If

        If e.DataColumn.FieldName = "Reference" Then
            e.Cell.Style("word-wrap") = "break-word"
        End If

        If e.DataColumn.FieldName = "Address" Then
            e.Cell.Style("word-wrap") = "break-word"
        End If
    End Sub

    Protected Sub Grd_SalesOrderMast_SummaryDisplayText(sender As Object, e As ASPxGridViewSummaryDisplayTextEventArgs) Handles Grd_SalesOrderMast.SummaryDisplayText
        If e.Item.FieldName = "TotalAmount" Or e.Item.FieldName = "TotalTaxAmount" Or e.Item.FieldName = "TotalOtherAmount" Or e.Item.FieldName = "GrandTotalAmount" Then
            Dim price As Decimal = Convert.ToDecimal(e.Value)
            Dim HiIn As CultureInfo = New CultureInfo("hi-IN")

            Dim Pre As Int16 = price.ToString().IndexOf(".") + 1
            If price = 0 Then
                e.Text = "0.00"
            Else
                If price.ToString().Substring(Pre) = "0000" Or Pre = 0 Then
                    e.Text = String.Format(HiIn, "{0:#,#.00;;""}", price)
                Else
                    If price.ToString().Substring(Pre + 1) = "0" Or price.ToString().Substring(Pre + 1) = "" Then
                        e.Text = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                    Else
                        e.Text = String.Format(HiIn, "{0:#,#.##;;""}", price)
                    End If
                End If
            End If
        End If
    End Sub

    Protected Sub Grd_SalesOrderDet_SummaryDisplayText(sender As Object, e As ASPxGridViewSummaryDisplayTextEventArgs) Handles Grd_SalesOrderDet.SummaryDisplayText
        If e.Item.FieldName = "Amount" Or e.Item.FieldName = "TotalAmount" Or e.Item.FieldName = "TotalTaxAmount" Or e.Item.FieldName = "TotalOtherAmount" Or e.Item.FieldName = "GrandTotalAmount" Then

            Dim price As Decimal = Convert.ToDecimal(e.Value)
            Dim HiIn As CultureInfo = New CultureInfo("hi-IN")

            Dim Pre As Int16 = price.ToString().IndexOf(".") + 1
            If price = 0 Then
                e.Text = "0.00"
            Else
                If price.ToString().Substring(Pre) = "0000" Or Pre = 0 Then
                    e.Text = String.Format(HiIn, "{0:#,#.00;;""}", price)
                Else
                    If price.ToString().Substring(Pre + 1) = "0" Or price.ToString().Substring(Pre + 1) = "" Then
                        e.Text = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                    Else
                        e.Text = String.Format(HiIn, "{0:#,#.##;;""}", price)
                    End If
                End If
            End If
        End If
    End Sub
End Class
