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
Imports DevExpress.Web.Internal
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.Data

Partial Class Reports_RP_DCPurchaseReg_DevEx
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim dsUr As New DataSet
    Dim modRights As New ModuleRights
    Dim Con As Integer

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        hidCurDate.Value = Now.Date.ToString("dd-MMM-yyyy")
        Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
        Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
        Me.BtnSearch.Attributes.Add("OnClick", "return fnvnovalidate();")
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
                SetDefaultDate()
            End If
            chkFilters.Checked = True
            Chkdetailed.Checked = False
            hiddetail.Value = 0

            If hiddetail.Value = 0 Then
                ItemGridPanel.Style.Add("display", "none")
            End If
            Grd_DCPurchase.DataSourceID = ""
            Grd_DCPurchaseDet.DataSourceID = ""
        ElseIf Not Session("DS_NewItemlist") Is Nothing Then
            If hiddetail.Value = 1 Then
                ItemGridPanel.Style.Add("display", "table-cell")
            End If
            sb_Assignvalues_ItemProperty()
            sb_Load()
        End If
        HidFinYear.Value = HttpContext.Current.Session("FinYear")
        Me.ClientScript.RegisterStartupScript(Me.GetType(), "test", "<script language='javascript'>fnchkchange();</script>")

    End Sub

    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles BtnSearch.Click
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
                Grd_DCPurchase.ClearSort()

                Grd_DCPurchase.FilterExpression = ""

                Grd_DCPurchase.FilterExpression = String.Empty
                Grd_DCPurchase.DetailRows.CollapseAllRows()
                Grd_DCPurchase.PageIndex = 0

                For i = 0 To Grd_DCPurchase.Columns.Count - 1
                    Grd_DCPurchase.Columns(i).Visible = True
                    Grd_DCPurchase.FilterExpression = ""
                    Grd_DCPurchase.Columns(i).VisibleIndex = i
                Next
            Else
                sb_Load()
                'sb_LoadReport()
                Grd_DCPurchaseDet.ClearSort()

                Grd_DCPurchaseDet.FilterExpression = ""

                Grd_DCPurchaseDet.FilterExpression = String.Empty
                Grd_DCPurchaseDet.DetailRows.CollapseAllRows()
                Grd_DCPurchaseDet.PageIndex = 0

                For i = 0 To Grd_DCPurchaseDet.Columns.Count - 1
                    Grd_DCPurchaseDet.Columns(i).Visible = True
                    Grd_DCPurchaseDet.FilterExpression = ""
                    Grd_DCPurchaseDet.Columns(i).VisibleIndex = i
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
                    Grd_DCPurchaseDet.SortBy(Grd_DCPurchaseDet.Columns("VNo"), DevExpress.Data.ColumnSortOrder.Ascending)
                ElseIf cboOrderBy.SelectedValue = -1 And cboSortBy.SelectedValue = -1 Then
                    Grd_DCPurchaseDet.SortBy(Grd_DCPurchaseDet.Columns("VNo"), DevExpress.Data.ColumnSortOrder.Descending)
                ElseIf cboOrderBy.SelectedValue = 1 And cboSortBy.SelectedValue = 1 Then
                    Grd_DCPurchaseDet.SortBy(Grd_DCPurchaseDet.Columns("Date"), DevExpress.Data.ColumnSortOrder.Ascending)
                ElseIf cboOrderBy.SelectedValue = 1 And cboSortBy.SelectedValue = -1 Then
                    Grd_DCPurchaseDet.SortBy(Grd_DCPurchaseDet.Columns("Date"), DevExpress.Data.ColumnSortOrder.Descending)
                ElseIf cboOrderBy.SelectedValue = 2 And cboSortBy.SelectedValue = 1 Then
                    Grd_DCPurchaseDet.SortBy(Grd_DCPurchaseDet.Columns("Supplier"), DevExpress.Data.ColumnSortOrder.Ascending)
                ElseIf cboOrderBy.SelectedValue = 2 And cboSortBy.SelectedValue = -1 Then
                    Grd_DCPurchaseDet.SortBy(Grd_DCPurchaseDet.Columns("Supplier"), DevExpress.Data.ColumnSortOrder.Descending)
                End If
            Else
                If cboOrderBy.SelectedValue = -1 And cboSortBy.SelectedValue = 1 Then
                    Grd_DCPurchase.SortBy(Grd_DCPurchase.Columns("VNo"), DevExpress.Data.ColumnSortOrder.Ascending)
                ElseIf cboOrderBy.SelectedValue = -1 And cboSortBy.SelectedValue = -1 Then
                    Grd_DCPurchase.SortBy(Grd_DCPurchase.Columns("VNo"), DevExpress.Data.ColumnSortOrder.Descending)
                ElseIf cboOrderBy.SelectedValue = 1 And cboSortBy.SelectedValue = 1 Then
                    Grd_DCPurchase.SortBy(Grd_DCPurchase.Columns("Date"), DevExpress.Data.ColumnSortOrder.Ascending)
                ElseIf cboOrderBy.SelectedValue = 1 And cboSortBy.SelectedValue = -1 Then
                    Grd_DCPurchase.SortBy(Grd_DCPurchase.Columns("Date"), DevExpress.Data.ColumnSortOrder.Descending)
                ElseIf cboOrderBy.SelectedValue = 2 And cboSortBy.SelectedValue = 1 Then
                    Grd_DCPurchase.SortBy(Grd_DCPurchase.Columns("Supplier"), DevExpress.Data.ColumnSortOrder.Ascending)
                ElseIf cboOrderBy.SelectedValue = 2 And cboSortBy.SelectedValue = -1 Then
                    Grd_DCPurchase.SortBy(Grd_DCPurchase.Columns("Supplier"), DevExpress.Data.ColumnSortOrder.Descending)
                End If
            End If

            For Each column As GridViewColumn In Grd_DCPurchase.Columns
                Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
                If col IsNot Nothing Then
                    For inti As Integer = 0 To Grd_DCPurchase.VisibleRowCount - 1
                        Dim value As Object = Grd_DCPurchase.GetRowValues(inti, col.FieldName)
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

            For Each column As GridViewColumn In Grd_DCPurchaseDet.Columns
                Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
                If col IsNot Nothing Then
                    For inti As Integer = 0 To Grd_DCPurchaseDet.VisibleRowCount - 1
                        Dim value As Object = Grd_DCPurchaseDet.GetRowValues(inti, col.FieldName)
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
        dbac.ModuleId = ModuleRights.ModuleEnumtype.DCPURCHASE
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
            Session("DS_NewItemlist") = Nothing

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
            StrParam &= dbac.fn_concat("PuRDateFrom", EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", txtDateFrom.Value), 1)

            StrParam &= dbac.fn_concat("PuRDateTo", EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", txtDateTo.Value), 1)

            StrParam &= dbac.fn_concat("Supplier", EnumDbtype.DbTypeInteger, hidSupplierID.Value, 1)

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



            If hiddetail.Value = 1 Then
                If (cbostockpoint.SelectedItem.Value = "-1") Then
                    StrParam &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                Else
                    StrParam &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbostockpoint.SelectedItem.Value, 1)
                End If
            Else
                If (cbostockpoint.SelectedItem.Value = "-1") Then
                    StrParam &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 0)
                Else
                    StrParam &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbostockpoint.SelectedItem.Value, 0)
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
                strSQL = "RP_00056_S_DcPurchaseReg_DevEx"
            Else
                strSQL = "RP_00056_S_DcPurchaseRegMaster_DevEx"
            End If

            dbac.fn_ReportDataSet(strSQL, StrParam, DS, "DCP", 500)

            If Not DS Is Nothing Then
                If DS.Tables.Count > 0 Then
                    Session("DS_NewItemlist") = DS
                End If
            End If

            If Not Session("DS_NewItemlist") Is Nothing Then
                sb_LoadReport()
            End If


        Catch ex As Exception
        End Try


    End Sub
    Private Sub sb_LoadReport()
        Try
            If hiddetail.Value = 1 Then
                If Not Session("DS_NewItemlist") Is Nothing Then
                    Grd_DCPurchaseDet.DataSource = Session("DS_NewItemlist")
                    Grd_DCPurchaseDet.DataBind()
                End If
            Else
                If Not Session("DS_NewItemlist") Is Nothing Then
                    Grd_DCPurchase.DataSource = Session("DS_NewItemlist")
                    Grd_DCPurchase.DataBind()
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
        If Grd_DCPurchase.Columns.Count > 0 Then
            Grd_DCPurchase.DetailRows.CollapseAllRows()
            Grd_DCPurchase.FilterEnabled = False
            Grd_DCPurchase.FilterExpression = ""
            Dim i As Integer
            For i = 0 To Grd_DCPurchase.Columns.Count - 1
                Grd_DCPurchase.UnGroup(Grd_DCPurchase.Columns(i))
            Next
            For i = 0 To Grd_DCPurchase.Columns.Count - 1
                Grd_DCPurchase.Columns(i).Visible = True
                Grd_DCPurchase.Columns(i).VisibleIndex = i
            Next



        End If
    End Sub

    Protected Sub BtnClear_Click(sender As Object, e As EventArgs) Handles BtnClear.Click
        Try

            usrctrlSupplier.UsrCtrlText = ""
            usrctrlSupplier.UsrCtrlValue = ""
            hidSupplier.Value = ""
            hidSupplierID.Value = ""
            usrctrlSupplier.UsrCtrl_AcceptChanges()
            'usrctrlSupllierrefno.UsrCtrlText = ""
            'usrctrlSupllierrefno.UsrCtrlValue = ""
            hidSuppRefNo.Value = ""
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
            cbostockpoint.SelectedIndex = -1
            cboAgainst.SelectedIndex = -1
            cboOrderBy.SelectedIndex = -1
            cboSortBy.SelectedIndex = -1
            txtDateFrom.Value = hidFinStartDate.Value
            txtDateTo.Value = hidDefaultEndDate.Value
            cboExport.SelectedItem.Value = 1

            Chkdetailed.Checked = False
            Chkdetailed.Enabled = False
            hiddetail.Value = 0

            Session("DS_NewItemlist") = Nothing

            'If hiddetail.Value = 1 Then
            Grd_DCPurchaseDet.DataSourceID = ""
            Grd_DCPurchaseDet.DataSource = Nothing
            Grd_DCPurchaseDet.DataBind()
            Grd_DCPurchaseDet.FilterEnabled = False
            Grd_DCPurchaseDet.DetailRows.CollapseAllRows()
            Grd_DCPurchaseDet.FilterExpression = String.Empty
            Grd_DCPurchaseDet.ClearSort()

            Grd_DCPurchaseDet.PageIndex = 0

            For i = 0 To Grd_DCPurchaseDet.Columns.Count - 1
                Grd_DCPurchaseDet.Columns(i).Visible = True
                Grd_DCPurchaseDet.Columns(i).VisibleIndex = i
            Next
            'UpnlgrdDetail.Update()

            'Else

            Grd_DCPurchase.DataSourceID = ""
            Grd_DCPurchase.DataSource = Nothing
            Grd_DCPurchase.DataBind()

            Grd_DCPurchase.FilterEnabled = False
            Grd_DCPurchase.DetailRows.CollapseAllRows()
            Grd_DCPurchase.FilterExpression = String.Empty
            Grd_DCPurchase.ClearSort()

            Grd_DCPurchase.PageIndex = 0

            For i = 0 To Grd_DCPurchase.Columns.Count - 1
                Grd_DCPurchase.Columns(i).Visible = True
                Grd_DCPurchase.Columns(i).VisibleIndex = i
            Next
            'UpnlgrdMaster.Update()
            'End If

            Grd_DCPurchaseDet.DataSourceID = ""
            Grd_DCPurchaseDet.DataSource = Nothing
            Grd_DCPurchaseDet.DataBind()
            upnlGridDet.Update()
            Grd_DCPurchase.DataSourceID = ""
            Grd_DCPurchase.DataSource = Nothing
            Grd_DCPurchase.DataBind()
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
                gvExport_DCPurchase.GridViewID = "Grd_DCPurchaseDet"
                gvExport_DCPurchase.FileName = "DC Purchase Register New"


            Else
                gvExport_DCPurchase.GridViewID = "Grd_DCPurchase"
                gvExport_DCPurchase.FileName = "DC Purchase Register New"

            End If

            If cboExport.SelectedItem.Value = "1" Then
                gvExport_DCPurchase.Landscape = True
                gvExport_DCPurchase.PageHeader.Right = String.Format("{0}  {1}", DateTime.Now.ToString("dd-MMM-yyyy"), DateTime.Now.ToString(" h:mm tt"))
                gvExport_DCPurchase.PageFooter.Right = "[Page # of Pages #]"
                gvExport_DCPurchase.WritePdfToResponse()
            ElseIf cboExport.SelectedItem.Value = "2" Then
                gvExport_DCPurchase.Landscape = True
                'Dim opts As XlsExportOptions = New XlsExportOptions()
                'opts.Suppress256ColumnsWarning = True
                'gvExport_DCPurchase.WriteXlsToResponse(opts)

                Dim options As New DevExpress.XtraPrinting.XlsxExportOptionsEx
                options.ExportType = DevExpress.Export.ExportType.WYSIWYG
                options.SuppressMaxColumnsWarning = True
                options.TextExportMode = TextExportMode.Text
                gvExport_DCPurchase.WriteXlsxToResponse(options)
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

            strReportName = "DC Purchase Register New"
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
            If cbostockpoint.SelectedValue <> "-1" Then
                expVno &= " Stock Point : " + cbostockpoint.SelectedItem.Text + ", "
            End If
            If cboAgainst.SelectedValue <> "-1" Then
                expVno &= " Against : " + cboAgainst.SelectedItem.Text + ", "
            End If

            If usrctrlSupplier.UsrCtrlText <> "" Then
                expVno &= " Supplier : " + usrctrlSupplier.UsrCtrlText + ", "
            Else
                expVno &= " Supplier : " + usrctrlSupplier.UsrCtrlText + ", "
            End If

            If txtSuppRefNo.Text <> "" Then
                expVno &= " Supplier Reference No : " + txtSuppRefNo.Text + "."
            End If

            expVno &= " Order By : " + cboOrderBy.SelectedItem.Text + ", "

            expVno &= " Sort By : " + cboSortBy.SelectedItem.Text + ", "


            Dim ReportHeader As String
            ReportHeader = "{\rtf1\ansi\ansicpg1252\deff0\deflang1033{\fonttbl{\f0\fnil\fcharset0 Times New Roman;}}\viewkind4\uc1\pard\qc\b\fs28 " & strSubscriber & "\fs32\par\b0\fs22 " & Strheading & "\par\fs10\par\b\fs24 " & strReportName & "\par\b0\fs20\par " & expVno & " \par\par}"
            gvExport_DCPurchase.ReportHeader = ReportHeader

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub Grd_DCPurchase_CustomColumnDisplayText(sender As Object, e As ASPxGridViewColumnDisplayTextEventArgs) Handles Grd_DCPurchase.CustomColumnDisplayText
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


    End Sub

    Protected Sub Grd_DCPurchaseDet_CustomColumnDisplayText(sender As Object, e As ASPxGridViewColumnDisplayTextEventArgs) Handles Grd_DCPurchaseDet.CustomColumnDisplayText
        If e.Column.Caption = "S.No" Then
            e.DisplayText = e.VisibleRowIndex.ToString + 1
        End If

        Dim HiIn As CultureInfo = New CultureInfo("HI-In")

        If e.Value Is DBNull.Value Then
            If e.Column.FieldName = "Rate" Or e.Column.FieldName = "Amount" Then
                e.DisplayText = "0.00"
            End If
        Else
            If e.Column.FieldName = "Rate" Or e.Column.FieldName = "Amount" Then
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
    End Sub

    Protected Sub hidCustCheckChanged_ValueChanged(sender As Object, e As EventArgs) Handles hidCustCheckChanged.ValueChanged
        Session("DS_NewItemlist") = Nothing
        Grd_DCPurchase.DataSource = Nothing
        Grd_DCPurchase.DataBind()
        upnlGridMast.Update()

        Grd_DCPurchaseDet.DataSource = Nothing
        Grd_DCPurchaseDet.DataBind()
        upnlGridDet.Update()

        sb_Clear()

    End Sub


    Protected Sub Grd_DCPurchase_CustomGroupDisplayText(sender As Object, e As ASPxGridViewColumnDisplayTextEventArgs) Handles Grd_DCPurchase.CustomGroupDisplayText
        If e.Column.FieldName = "Date" Then
            e.DisplayText = Convert.ToDateTime(e.Value).ToString("dd-MMM-yyyy")
        End If
        If e.Column.FieldName = "SuppRefDate" Then
            e.DisplayText = Convert.ToDateTime(e.Value).ToString("dd-MMM-yyyy")
        End If
    End Sub



    Protected Sub Grd_DCPurchaseDet_CustomGroupDisplayText(sender As Object, e As ASPxGridViewColumnDisplayTextEventArgs) Handles Grd_DCPurchaseDet.CustomGroupDisplayText
        If e.Column.FieldName = "Date" Then
            e.DisplayText = Convert.ToDateTime(e.Value).ToString("dd-MMM-yyyy")
        End If
        If e.Column.FieldName = "SuppRefDate" Then
            e.DisplayText = Convert.ToDateTime(e.Value).ToString("dd-MMM-yyyy")
        End If
    End Sub
    Private Sub db_loaddropdown()
        Try
            Dim ds As DataSet
            Dim stringparam = ""
            stringparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
            ds = dbac.fn_sp_DataSet("RP_00033_S_StockPoint", stringparam)
            If Not ds Is Nothing Then
                dbac.sb_SelectInAssign(cbostockpoint, "Name", "StockPointID", ds.Tables(0))
                cbostockpoint.Items(0).Text = "All"
                'dbac.sb_SelectInList(cbostockpoint, -1)
            End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

   

    Protected Sub Grd_DCPurchase_HtmlDataCellPrepared(sender As Object, e As ASPxGridViewTableDataCellEventArgs) Handles Grd_DCPurchase.HtmlDataCellPrepared

        If e.DataColumn.FieldName = "Remarks" Then
            e.Cell.Style("word-wrap") = "break-word"
        End If

        If e.DataColumn.FieldName = "Reference" Then
            e.Cell.Style("word-wrap") = "break-word"
        End If

    End Sub


    Protected Sub Grd_DCPurchaseDet_HtmlDataCellPrepared(sender As Object, e As ASPxGridViewTableDataCellEventArgs) Handles Grd_DCPurchaseDet.HtmlDataCellPrepared
        If e.DataColumn.FieldName = "Remarks" Then
            e.Cell.Style("word-wrap") = "break-word"
        End If

        If e.DataColumn.FieldName = "Reference" Then
            e.Cell.Style("word-wrap") = "break-word"
        End If
    End Sub

    Protected Sub Grd_DCPurchase_SummaryDisplayText(sender As Object, e As ASPxGridViewSummaryDisplayTextEventArgs) Handles Grd_DCPurchase.SummaryDisplayText
        If e.Item.FieldName = "TotalAmount" Then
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


    Protected Sub Grd_DCPurchaseDet_SummaryDisplayText(sender As Object, e As ASPxGridViewSummaryDisplayTextEventArgs) Handles Grd_DCPurchaseDet.SummaryDisplayText
        If e.Item.FieldName = "Amount" Then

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
        If e.Item.FieldName = "TotalAmount" Then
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


