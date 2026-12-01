Imports System
Imports System.Data
Imports DevExpress.Web.ASPxGridView
Imports DevExpress.Web.ASPxGridView.Export
Imports DevExpress.XtraGrid.Views.Grid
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
Partial Class Reports_RP_PurchaseBillRegister_DevEx
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim dsUR As New DataSet
    Dim rpOrderBy As String
    Dim rporderdisp As String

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
        usrctrlSupplier.UsrCtrlText = hidSupplier.Value
        usrctrlSupplier.UsrCtrlValue = hidSupplierID.Value



        If Not Page.IsPostBack Then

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
            gv_PurchaseBillRegister.DataSourceID = ""
            gv_PurchaseBillRegisterMaster.DataSourceID = ""
        ElseIf Not Session("DS_PBill") Is Nothing Then
            If hiddetail.Value = 1 Then
                ItemGridPanel.Style.Add("display", "table-cell")
            End If
            sb_Assignvalues_ItemProperty()
            sb_Load()

        End If


        HidFinYear.Value = HttpContext.Current.Session("FinYear")
        Me.ClientScript.RegisterStartupScript(Me.GetType(), "test", "<script language='javascript'>fnchkchange();</script>")

        '[ sb_Load()


    End Sub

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
            Session("DS_PBill") = Nothing

            Dim strFDate As String = ""
            Dim strTDate As String = ""

            StrParam = ""
            If hiddetail.Value = 1 Then
                StrParam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
            Else
                StrParam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
            End If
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

           
            StrParam &= dbac.fn_concat("Supplier", EnumDbtype.DbTypeInteger, hidSupplierID.Value, 1)


            If hiddetail.Value = 1 Then
                If txtsuprefno.Text <> "" Then
                    StrParam &= dbac.fn_concat("SuppRefNo", EnumDbtype.DbTypeVarChar, txtsuprefno.Text, 1)
                Else
                    StrParam &= dbac.fn_concat("SuppRefNo", EnumDbtype.DbTypeVarChar, "", 1)
                End If
            Else

                If txtsuprefno.Text <> "" Then
                    StrParam &= dbac.fn_concat("SuppRefNo", EnumDbtype.DbTypeVarChar, txtsuprefno.Text, 0)
                Else
                    StrParam &= dbac.fn_concat("SuppRefNo", EnumDbtype.DbTypeVarChar, "", 0)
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

            'StrParam &= dbac.fn_concat("rpOrderBy", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboOrderBy.SelectedValue, 1)
            'cbo_PropertyGroup_PartNumber = CType(Me.GRID.FindControl("cboPropertyGroup"), DropDownList)

            If hiddetail.Value = 1 Then
                strSQL = "RP_00057_S_PurchaseBillReg_DevExp"
            Else
                strSQL = "RP_00057_S_PurchaseBillRegMaster_DevExp"
            End If

            dbac.fn_ReportDataSet(strSQL, StrParam, DS, "PBR", 500)

            If Not DS Is Nothing Then
                If DS.Tables.Count > 0 Then
                    Session("DS_PBill") = DS
                End If
            End If

            If Not Session("DS_PBill") Is Nothing Then
                sb_LoadReport()
            End If

        Catch ex As Exception
        End Try
    End Sub

    Private Sub sb_LoadReport()
        Try
            If hiddetail.Value = 1 Then
                If Not Session("DS_PBill") Is Nothing Then
                    gv_PurchaseBillRegister.DataSource = Session("DS_PBill")
                    gv_PurchaseBillRegister.DataBind()
                End If
            Else
                If Not Session("DS_PBill") Is Nothing Then
                    gv_PurchaseBillRegisterMaster.DataSource = Session("DS_PBill")
                    gv_PurchaseBillRegisterMaster.DataBind()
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
                gv_PurchaseBillRegisterMaster.ClearSort()

                gv_PurchaseBillRegisterMaster.FilterExpression = ""

                gv_PurchaseBillRegisterMaster.FilterExpression = String.Empty
                gv_PurchaseBillRegisterMaster.DetailRows.CollapseAllRows()
                gv_PurchaseBillRegisterMaster.PageIndex = 0

                For i = 0 To gv_PurchaseBillRegisterMaster.Columns.Count - 1
                    gv_PurchaseBillRegisterMaster.Columns(i).Visible = True
                    gv_PurchaseBillRegisterMaster.FilterExpression = ""
                    gv_PurchaseBillRegisterMaster.Columns(i).VisibleIndex = i
                Next
            Else
                sb_Load()
                'sb_LoadReport()
                gv_PurchaseBillRegister.ClearSort()

                gv_PurchaseBillRegister.FilterExpression = ""

                gv_PurchaseBillRegister.FilterExpression = String.Empty
                gv_PurchaseBillRegister.DetailRows.CollapseAllRows()
                gv_PurchaseBillRegister.PageIndex = 0

                For i = 0 To gv_PurchaseBillRegister.Columns.Count - 1
                    gv_PurchaseBillRegister.Columns(i).Visible = True
                    gv_PurchaseBillRegister.FilterExpression = ""
                    gv_PurchaseBillRegister.Columns(i).VisibleIndex = i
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
                gv_PurchaseBillRegister.SortBy(gv_PurchaseBillRegister.Columns("No"), DevExpress.Data.ColumnSortOrder.Ascending)
                gv_PurchaseBillRegister.DataBind()
            ElseIf sortOrder = "2" And cboOrder.SelectedValue = "1" Then
                gv_PurchaseBillRegister.SortBy(gv_PurchaseBillRegister.Columns("Date"), DevExpress.Data.ColumnSortOrder.Ascending)
                gv_PurchaseBillRegister.DataBind()
            ElseIf sortOrder = "3" And cboOrder.SelectedValue = "1" Then
                gv_PurchaseBillRegister.SortBy(gv_PurchaseBillRegister.Columns("Supplier"), DevExpress.Data.ColumnSortOrder.Ascending)
                gv_PurchaseBillRegister.DataBind()
            ElseIf sortOrder = "1" And cboOrder.SelectedValue = "-1" Then
                gv_PurchaseBillRegister.SortBy(gv_PurchaseBillRegister.Columns("No"), DevExpress.Data.ColumnSortOrder.Descending)
                gv_PurchaseBillRegister.DataBind()
            ElseIf sortOrder = "2" And cboOrder.SelectedValue = "-1" Then
                gv_PurchaseBillRegister.SortBy(gv_PurchaseBillRegister.Columns("Date"), DevExpress.Data.ColumnSortOrder.Descending)
                gv_PurchaseBillRegister.DataBind()
            ElseIf sortOrder = "3" And cboOrder.SelectedValue = "-1" Then
                gv_PurchaseBillRegister.SortBy(gv_PurchaseBillRegister.Columns("Supplier"), DevExpress.Data.ColumnSortOrder.Descending)
                gv_PurchaseBillRegister.DataBind()
            Else

                gv_PurchaseBillRegister.ClearSort()
            End If
        Else
            Dim sortOrder As String = cboOrderBy.SelectedItem.Value.ToString()


            If sortOrder = "1" And cboOrder.SelectedValue = "1" Then
                gv_PurchaseBillRegisterMaster.SortBy(gv_PurchaseBillRegisterMaster.Columns("No"), DevExpress.Data.ColumnSortOrder.Ascending)
                gv_PurchaseBillRegisterMaster.DataBind()
            ElseIf sortOrder = "2" And cboOrder.SelectedValue = "1" Then
                gv_PurchaseBillRegisterMaster.SortBy(gv_PurchaseBillRegisterMaster.Columns("Date"), DevExpress.Data.ColumnSortOrder.Ascending)
                gv_PurchaseBillRegisterMaster.DataBind()
            ElseIf sortOrder = "3" And cboOrder.SelectedValue = "1" Then
                gv_PurchaseBillRegisterMaster.SortBy(gv_PurchaseBillRegisterMaster.Columns("Supplier"), DevExpress.Data.ColumnSortOrder.Ascending)
                gv_PurchaseBillRegisterMaster.DataBind()
            ElseIf sortOrder = "1" And cboOrder.SelectedValue = "-1" Then
                gv_PurchaseBillRegisterMaster.SortBy(gv_PurchaseBillRegisterMaster.Columns("No"), DevExpress.Data.ColumnSortOrder.Descending)
                gv_PurchaseBillRegisterMaster.DataBind()
            ElseIf sortOrder = "2" And cboOrder.SelectedValue = "-1" Then
                gv_PurchaseBillRegisterMaster.SortBy(gv_PurchaseBillRegisterMaster.Columns("Date"), DevExpress.Data.ColumnSortOrder.Descending)
                gv_PurchaseBillRegisterMaster.DataBind()
            ElseIf sortOrder = "3" And cboOrder.SelectedValue = "-1" Then
                gv_PurchaseBillRegisterMaster.SortBy(gv_PurchaseBillRegisterMaster.Columns("Supplier"), DevExpress.Data.ColumnSortOrder.Descending)
                gv_PurchaseBillRegisterMaster.DataBind()
            Else

                gv_PurchaseBillRegisterMaster.ClearSort()
            End If
        End If

        For Each column As GridViewColumn In gv_PurchaseBillRegister.Columns
            Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
            If col IsNot Nothing Then
                For inti As Integer = 0 To gv_PurchaseBillRegister.VisibleRowCount - 1
                    Dim value As Object = gv_PurchaseBillRegister.GetRowValues(inti, col.FieldName)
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



        For Each column As GridViewColumn In gv_PurchaseBillRegisterMaster.Columns
            Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
            If col IsNot Nothing Then
                For inti As Integer = 0 To gv_PurchaseBillRegisterMaster.VisibleRowCount - 1
                    Dim value As Object = gv_PurchaseBillRegisterMaster.GetRowValues(inti, col.FieldName)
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
            usrctrlSupplier.UsrCtrlText = ""
            usrctrlSupplier.UsrCtrlValue = ""
            hidSupplier.Value = ""

            hidSupplierID.Value = ""
            txtVoucherFrom.Text = ""
            txtVoucherTo.Text = ""
            hidSupplierID.Value = ""
            txtsuprefno.Text = ""
            cboOrderBy.SelectedValue = "-1"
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
            ' PnlDateFilter.Style.Add("display", "table-cell")
            uplFilter.Update()
            txtVoucherTo.Text = ""
            txtVoucherTo.Text = ""
            txtDateFrom.Value = hidFinStartDate.Value
            txtDateTo.Value = hidDefaultEndDate.Value
            'cboExport.SelectedItem.Value = 1

            Chkdetailed.Checked = False
            Chkdetailed.Enabled = False
            hiddetail.Value = 0

            Session("DS_PBill") = Nothing

            'If hiddetail.Value = 1 Then
            gv_PurchaseBillRegister.DataSourceID = ""
            gv_PurchaseBillRegister.DataSource = Nothing
            gv_PurchaseBillRegister.DataBind()
            gv_PurchaseBillRegister.FilterEnabled = False
            gv_PurchaseBillRegister.DetailRows.CollapseAllRows()
            gv_PurchaseBillRegister.FilterExpression = String.Empty
            gv_PurchaseBillRegister.ClearSort()

            gv_PurchaseBillRegister.PageIndex = 0

            For i = 0 To gv_PurchaseBillRegister.Columns.Count - 1
                gv_PurchaseBillRegister.Columns(i).Visible = True
                gv_PurchaseBillRegister.Columns(i).VisibleIndex = i
            Next
            'UpnlgrdDetail.Update()

            'Else

            gv_PurchaseBillRegisterMaster.DataSourceID = ""
            gv_PurchaseBillRegisterMaster.DataSource = Nothing
            gv_PurchaseBillRegisterMaster.DataBind()

            gv_PurchaseBillRegisterMaster.FilterEnabled = False
            gv_PurchaseBillRegisterMaster.DetailRows.CollapseAllRows()
            gv_PurchaseBillRegisterMaster.FilterExpression = String.Empty
            gv_PurchaseBillRegisterMaster.ClearSort()

            gv_PurchaseBillRegisterMaster.PageIndex = 0

            For i = 0 To gv_PurchaseBillRegisterMaster.Columns.Count - 1
                gv_PurchaseBillRegisterMaster.Columns(i).Visible = True
                gv_PurchaseBillRegisterMaster.Columns(i).VisibleIndex = i
            Next
            'UpnlgrdMaster.Update()
            'End If

            gv_PurchaseBillRegister.DataSourceID = ""
            gv_PurchaseBillRegister.DataSource = Nothing
            gv_PurchaseBillRegister.DataBind()
            UpnlgrdDetail.Update()
            gv_PurchaseBillRegisterMaster.DataSourceID = ""
            gv_PurchaseBillRegisterMaster.DataSource = Nothing
            gv_PurchaseBillRegisterMaster.DataBind()
            UpnlgrdMaster.Update()
            sb_Clear()

        Catch ex As Exception

        End Try
    End Sub

    Private Sub db_loaddropdown()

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
        Session("DS_PBill") = Nothing
        gv_PurchaseBillRegisterMaster.DataSource = Nothing
        gv_PurchaseBillRegisterMaster.DataBind()
        UpnlgrdMaster.Update()

        gv_PurchaseBillRegister.DataSource = Nothing
        gv_PurchaseBillRegister.DataBind()
        UpnlgrdDetail.Update()

        sb_Clear()
    End Sub

    Protected Sub btn_Export_Click(sender As Object, e As EventArgs) Handles btn_Export.Click
        Try
            If hiddetail.Value = 1 Then
                gvExport_PurchaseBill.GridViewID = "gv_PurchaseBillRegister"
                gvExport_PurchaseBill.FileName = "Purchase Bill Register New"
            Else
                gvExport_PurchaseBill.GridViewID = "gv_PurchaseBillRegisterMaster"
                gvExport_PurchaseBill.FileName = "Purchase Bill Register New"
            End If

            If cboExport.SelectedItem.Value = "1" Then
                gvExport_PurchaseBill.Landscape = True
                gvExport_PurchaseBill.PageHeader.Right = String.Format("{0}  {1}", DateTime.Now.ToString("dd-MMM-yyyy"), DateTime.Now.ToString(" h:mm tt"))
                gvExport_PurchaseBill.PageFooter.Right = "[Page # of Pages #]"
                gvExport_PurchaseBill.WritePdfToResponse()
            ElseIf cboExport.SelectedItem.Value = "2" Then
                gvExport_PurchaseBill.Landscape = True
                Dim options As New DevExpress.XtraPrinting.XlsxExportOptionsEx
                options.ExportType = DevExpress.Export.ExportType.WYSIWYG
                options.SuppressMaxColumnsWarning = True
                options.TextExportMode = TextExportMode.Text
                options.AllowSortingAndFiltering = DevExpress.Utils.DefaultBoolean.True
                gvExport_PurchaseBill.WriteXlsxToResponse(options)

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

            strReportName = "Purchase Bill Register New"
            Dim expVno As String
            expVno = ""

            If txtDateFrom.Value <> "" And txtDateTo.Value <> "" Then
                expVno &= " Date From : " + txtDateFrom.Value + " and Date To : " + txtDateTo.Value + ", "
            ElseIf txtDateFrom.Value <> "" Then
                expVno &= " Date From : " + txtDateFrom.Value + ", "
            ElseIf txtDateTo.Value <> "" Then
                expVno &= " Date To : " + txtDateTo.Value + ", "
            End If

            If txtVoucherFrom.Text <> "" And txtVoucherTo.Text <> "" Then
                expVno &= " V.No From: " + txtVoucherFrom.Text + " and V.No To " + txtVoucherTo.Text + ", "
            ElseIf txtVoucherFrom.Text <> "" Then
                expVno &= " V.No From : " + txtVoucherFrom.Text + ", "
            ElseIf txtVoucherTo.Text <> "" Then
                expVno &= " V.No To : " + txtVoucherTo.Text + ", "
            End If

            If usrctrlSupplier.UsrCtrlText <> "" Then
                expVno &= " Supplier : " + usrctrlSupplier.UsrCtrlText + ", "
            End If

            If txtsuprefno.Text <> "" Then
                expVno &= " Supplier ref No : " + txtsuprefno.Text + ", "
            End If
            
            If cboOrderBy.SelectedValue <> "" Then
                expVno &= " OrderBy : " + cboOrderBy.SelectedItem.Text + ", "
            End If

            If cboOrder.SelectedValue <> "" Then
                expVno &= " SortBy : " + cboOrder.SelectedItem.Text + ", "
            End If

          
            Dim ReportHeader As String
            ReportHeader = "{\rtf1\ansi\ansicpg1252\deff0\deflang1033{\fonttbl{\f0\fnil\fcharset0 Times New Roman;}}\viewkind4\uc1\pard\qc\b\fs28 " & strSubscriber & "\fs32\par\b0\fs22 " & Strheading & "\par\fs10\par\b\fs24 " & strReportName & "\par\b0\fs20\par " & expVno & " \par\par}"
            gvExport_PurchaseBill.ReportHeader = ReportHeader

        Catch ex As Exception

        End Try
    End Sub

   
    Protected Sub gv_PurchaseBillRegisterMaster_CustomColumnDisplayText(sender As Object, e As ASPxGridViewColumnDisplayTextEventArgs) Handles gv_PurchaseBillRegisterMaster.CustomColumnDisplayText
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

                If e.Column.FieldName = "TotalOtherAmount" Then
                End If
            Else
                If e.Column.FieldName = "TotalOtherAmount" Then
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

    Protected Sub gv_PurchaceBillRegister_CustomColumnDisplayText(sender As Object, e As ASPxGridViewColumnDisplayTextEventArgs) Handles gv_PurchaseBillRegister.CustomColumnDisplayText
        Try
            If e.Column.Caption = "S.No" Then
                e.DisplayText = e.VisibleRowIndex.ToString + 1
            End If
        Catch ex As Exception

        End Try

        Dim HiIn As CultureInfo = New CultureInfo("hi-In")

        Try

            If e.Value Is DBNull.Value Then

                If e.Column.FieldName = "TotalOtherAmount" Then
                End If
            Else
                If e.Column.FieldName = "TotalOtherAmount" Then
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

                If e.Column.FieldName = "OtherAmount" Then
                End If
            Else
                If e.Column.FieldName = "OtherAmount" Then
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

                If e.Column.FieldName = "TaxAmount" Then
                End If
            Else
                If e.Column.FieldName = "TaxAmount" Then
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

                If e.Column.FieldName = "ItemAmount" Then
                End If
            Else
                If e.Column.FieldName = "ItemAmount" Then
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

                If e.Column.FieldName = "DiscountAmount" Then
                End If
            Else
                If e.Column.FieldName = "DiscountAmount" Then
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

                If e.Column.FieldName = "TotalOtherAmount" Then
                End If
            Else
                If e.Column.FieldName = "TotalOtherAmount" Then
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

#Region "Rights"
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.PURCHASEBILL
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
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
#End Region

    Protected Sub gv_PurchaseBillRegister_CustomGroupDisplayText(sender As Object, e As ASPxGridViewColumnDisplayTextEventArgs) Handles gv_PurchaseBillRegister.CustomGroupDisplayText
        If e.Column.FieldName = "Date" Then
            e.DisplayText = Convert.ToDateTime(e.Value).ToString("dd-MMM-yyyy")
        End If

        If e.Column.FieldName = "SuppRefDate" Then
            e.DisplayText = Convert.ToDateTime(e.Value).ToString("dd-MMM-yyyy")
        End If
    End Sub

    

  
    Protected Sub gv_PurchaseBillRegister_HtmlDataCellPrepared(sender As Object, e As ASPxGridViewTableDataCellEventArgs) Handles gv_PurchaseBillRegister.HtmlDataCellPrepared
        If e.DataColumn.FieldName = "Reference" Then
            e.Cell.Style("Word-Wrap") = "break-word"
        End If

        If e.DataColumn.FieldName = "Remarks" Then
            e.Cell.Style("Word-Wrap") = "break-word"
        End If
    End Sub

    Protected Sub gv_PurchaseBillRegisterMaster_CustomGroupDisplayText(sender As Object, e As ASPxGridViewColumnDisplayTextEventArgs) Handles gv_PurchaseBillRegisterMaster.CustomGroupDisplayText
        If e.Column.FieldName = "Date" Then
            e.DisplayText = Convert.ToDateTime(e.Value).ToString("dd-MMM-yyyy")
        End If

        If e.Column.FieldName = "SuppRefDate" Then
            e.DisplayText = Convert.ToDateTime(e.Value).ToString("dd-MMM-yyyy")
        End If
    End Sub

    Protected Sub gv_PurchaseBillRegisterMaster_HtmlDataCellPrepared(sender As Object, e As ASPxGridViewTableDataCellEventArgs) Handles gv_PurchaseBillRegisterMaster.HtmlDataCellPrepared
        If e.DataColumn.FieldName = "Reference" Then
            e.Cell.Style("Word-Wrap") = "break-word"
        End If

        If e.DataColumn.FieldName = "Remarks" Then
            e.Cell.Style("Word-Wrap") = "break-word"
        End If
    End Sub

    Protected Sub gv_PurchaseBillRegister_SummaryDisplayText(sender As Object, e As ASPxGridViewSummaryDisplayTextEventArgs) Handles gv_PurchaseBillRegister.SummaryDisplayText
        Dim HiIn As CultureInfo = New CultureInfo("HI-In")
        Try
            If e.Value Is DBNull.Value Then
                If e.Item.FieldName = "OtherAmount" Then
                End If
            Else
                If e.Item.FieldName = "OtherAmount" Then
                    Dim Price As Decimal
                    Price = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16
                    Pre = Price.ToString.IndexOf(".") + 1
                    If e.Value = "0" Then
                        e.Text = "0.00"
                    ElseIf e.Value.ToString.Substring(Pre) = "0000" Or Pre = 0 Then
                        e.Text = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                    Else
                        If e.Value.ToString.Substring(Pre + 1) = "0" Or e.Value.ToString.Substring(Pre + 1) = "" Then
                            e.Text = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                        Else
                            e.Text = String.Format(HiIn, "{0:#,#.##;;""}", Price)
                        End If
                    End If
                End If
            End If
        Catch ex As Exception
        End Try




        Try
            If e.Value Is DBNull.Value Then
                If e.Item.FieldName = "GrandTotalAmount" Then
                End If
            Else
                If e.Item.FieldName = "GrandTotalAmount" Then
                    Dim Price As Decimal
                    Price = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16
                    Pre = Price.ToString.IndexOf(".") + 1
                    If e.Value = "0" Then
                        e.Text = "0.00"
                    ElseIf e.Value.ToString.Substring(Pre) = "0000" Or Pre = 0 Then
                        e.Text = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                    Else
                        If e.Value.ToString.Substring(Pre + 1) = "0" Or e.Value.ToString.Substring(Pre + 1) = "" Then
                            e.Text = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                        Else
                            e.Text = String.Format(HiIn, "{0:#,#.##;;""}", Price)
                        End If
                    End If
                End If
            End If
        Catch ex As Exception
        End Try



        Try
            If e.Value Is DBNull.Value Then
                If e.Item.FieldName = "TotalOtherAmount" Then
                End If
            Else
                If e.Item.FieldName = "TotalOtherAmount" Then
                    Dim Price As Decimal
                    Price = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16
                    Pre = Price.ToString.IndexOf(".") + 1
                    If e.Value = "0" Then
                        e.Text = "0.00"
                    ElseIf e.Value.ToString.Substring(Pre) = "0000" Or Pre = 0 Then
                        e.Text = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                    Else
                        If e.Value.ToString.Substring(Pre + 1) = "0" Or e.Value.ToString.Substring(Pre + 1) = "" Then
                            e.Text = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                        Else
                            e.Text = String.Format(HiIn, "{0:#,#.##;;""}", Price)
                        End If
                    End If
                End If
            End If
        Catch ex As Exception
        End Try


        Try
            If e.Value Is DBNull.Value Then
                If e.Item.FieldName = "TotalTaxAmount" Then
                End If
            Else
                If e.Item.FieldName = "TotalTaxAmount" Then
                    Dim Price As Decimal
                    Price = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16
                    Pre = Price.ToString.IndexOf(".") + 1
                    If e.Value = "0" Then
                        e.Text = "0.00"
                    ElseIf e.Value.ToString.Substring(Pre) = "0000" Or Pre = 0 Then
                        e.Text = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                    Else
                        If e.Value.ToString.Substring(Pre + 1) = "0" Or e.Value.ToString.Substring(Pre + 1) = "" Then
                            e.Text = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                        Else
                            e.Text = String.Format(HiIn, "{0:#,#.##;;""}", Price)
                        End If
                    End If
                End If
            End If
        Catch ex As Exception
        End Try


        Try
            If e.Value Is DBNull.Value Then
                If e.Item.FieldName = "TotalAmount" Then
                End If
            Else
                If e.Item.FieldName = "TotalAmount" Then
                    Dim Price As Decimal
                    Price = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16
                    Pre = Price.ToString.IndexOf(".") + 1
                    If e.Value = "0" Then
                        e.Text = "0.00"
                    ElseIf e.Value.ToString.Substring(Pre) = "0000" Or Pre = 0 Then
                        e.Text = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                    Else
                        If e.Value.ToString.Substring(Pre + 1) = "0" Or e.Value.ToString.Substring(Pre + 1) = "" Then
                            e.Text = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                        Else
                            e.Text = String.Format(HiIn, "{0:#,#.##;;""}", Price)
                        End If
                    End If
                End If
            End If
        Catch ex As Exception
        End Try


        Try
            If e.Value Is DBNull.Value Then
                If e.Item.FieldName = "ItemAmount" Then
                End If
            Else
                If e.Item.FieldName = "ItemAmount" Then
                    Dim Price As Decimal
                    Price = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16
                    Pre = Price.ToString.IndexOf(".") + 1
                    If e.Value = "0" Then
                        e.Text = "0.00"
                    ElseIf e.Value.ToString.Substring(Pre) = "0000" Or Pre = 0 Then
                        e.Text = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                    Else
                        If e.Value.ToString.Substring(Pre + 1) = "0" Or e.Value.ToString.Substring(Pre + 1) = "" Then
                            e.Text = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                        Else
                            e.Text = String.Format(HiIn, "{0:#,#.##;;""}", Price)
                        End If
                    End If
                End If
            End If
        Catch ex As Exception
        End Try




        Try
            If e.Value Is DBNull.Value Then
                If e.Item.FieldName = "DiscountAmount" Then
                End If
            Else
                If e.Item.FieldName = "DiscountAmount" Then
                    Dim Price As Decimal
                    Price = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16
                    Pre = Price.ToString.IndexOf(".") + 1
                    If e.Value = "0" Then
                        e.Text = "0.00"
                    ElseIf e.Value.ToString.Substring(Pre) = "0000" Or Pre = 0 Then
                        e.Text = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                    Else
                        If e.Value.ToString.Substring(Pre + 1) = "0" Or e.Value.ToString.Substring(Pre + 1) = "" Then
                            e.Text = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                        Else
                            e.Text = String.Format(HiIn, "{0:#,#.##;;""}", Price)
                        End If
                    End If
                End If
            End If
        Catch ex As Exception
        End Try


        Try
            If e.Value Is DBNull.Value Then
                If e.Item.FieldName = "TaxAmount" Then
                End If
            Else
                If e.Item.FieldName = "TaxAmount" Then
                    Dim Price As Decimal
                    Price = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16
                    Pre = Price.ToString.IndexOf(".") + 1
                    If e.Value = "0" Then
                        e.Text = "0.00"
                    ElseIf e.Value.ToString.Substring(Pre) = "0000" Or Pre = 0 Then
                        e.Text = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                    Else
                        If e.Value.ToString.Substring(Pre + 1) = "0" Or e.Value.ToString.Substring(Pre + 1) = "" Then
                            e.Text = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                        Else
                            e.Text = String.Format(HiIn, "{0:#,#.##;;""}", Price)
                        End If
                    End If
                End If
            End If
        Catch ex As Exception
        End Try
    End Sub

    Protected Sub gv_PurchaseBillRegisterMaster_SummaryDisplayText(sender As Object, e As ASPxGridViewSummaryDisplayTextEventArgs) Handles gv_PurchaseBillRegisterMaster.SummaryDisplayText
        Dim HiIn As CultureInfo = New CultureInfo("HI-In")
        Try
            If e.Value Is DBNull.Value Then
                If e.Item.FieldName = "OtherAmount" Then
                End If
            Else
                If e.Item.FieldName = "OtherAmount" Then
                    Dim Price As Decimal
                    Price = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16
                    Pre = Price.ToString.IndexOf(".") + 1
                    If e.Value = "0" Then
                        e.Text = "0.00"
                    ElseIf e.Value.ToString.Substring(Pre) = "0000" Or Pre = 0 Then
                        e.Text = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                    Else
                        If e.Value.ToString.Substring(Pre + 1) = "0" Or e.Value.ToString.Substring(Pre + 1) = "" Then
                            e.Text = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                        Else
                            e.Text = String.Format(HiIn, "{0:#,#.##;;""}", Price)
                        End If
                    End If
                End If
            End If
        Catch ex As Exception
        End Try




        Try
            If e.Value Is DBNull.Value Then
                If e.Item.FieldName = "GrandTotalAmount" Then
                End If
            Else
                If e.Item.FieldName = "GrandTotalAmount" Then
                    Dim Price As Decimal
                    Price = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16
                    Pre = Price.ToString.IndexOf(".") + 1
                    If e.Value = "0" Then
                        e.Text = "0.00"
                    ElseIf e.Value.ToString.Substring(Pre) = "0000" Or Pre = 0 Then
                        e.Text = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                    Else
                        If e.Value.ToString.Substring(Pre + 1) = "0" Or e.Value.ToString.Substring(Pre + 1) = "" Then
                            e.Text = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                        Else
                            e.Text = String.Format(HiIn, "{0:#,#.##;;""}", Price)
                        End If
                    End If
                End If
            End If
        Catch ex As Exception
        End Try



        Try
            If e.Value Is DBNull.Value Then
                If e.Item.FieldName = "TotalOtherAmount" Then
                End If
            Else
                If e.Item.FieldName = "TotalOtherAmount" Then
                    Dim Price As Decimal
                    Price = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16
                    Pre = Price.ToString.IndexOf(".") + 1
                    If e.Value = "0" Then
                        e.Text = "0.00"
                    ElseIf e.Value.ToString.Substring(Pre) = "0000" Or Pre = 0 Then
                        e.Text = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                    Else
                        If e.Value.ToString.Substring(Pre + 1) = "0" Or e.Value.ToString.Substring(Pre + 1) = "" Then
                            e.Text = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                        Else
                            e.Text = String.Format(HiIn, "{0:#,#.##;;""}", Price)
                        End If
                    End If
                End If
            End If
        Catch ex As Exception
        End Try


        Try
            If e.Value Is DBNull.Value Then
                If e.Item.FieldName = "TotalTaxAmount" Then
                End If
            Else
                If e.Item.FieldName = "TotalTaxAmount" Then
                    Dim Price As Decimal
                    Price = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16
                    Pre = Price.ToString.IndexOf(".") + 1
                    If e.Value = "0" Then
                        e.Text = "0.00"
                    ElseIf e.Value.ToString.Substring(Pre) = "0000" Or Pre = 0 Then
                        e.Text = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                    Else
                        If e.Value.ToString.Substring(Pre + 1) = "0" Or e.Value.ToString.Substring(Pre + 1) = "" Then
                            e.Text = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                        Else
                            e.Text = String.Format(HiIn, "{0:#,#.##;;""}", Price)
                        End If
                    End If
                End If
            End If
        Catch ex As Exception
        End Try


        Try
            If e.Value Is DBNull.Value Then
                If e.Item.FieldName = "TotalAmount" Then
                End If
            Else
                If e.Item.FieldName = "TotalAmount" Then
                    Dim Price As Decimal
                    Price = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16
                    Pre = Price.ToString.IndexOf(".") + 1
                    If e.Value = "0" Then
                        e.Text = "0.00"
                    ElseIf e.Value.ToString.Substring(Pre) = "0000" Or Pre = 0 Then
                        e.Text = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                    Else
                        If e.Value.ToString.Substring(Pre + 1) = "0" Or e.Value.ToString.Substring(Pre + 1) = "" Then
                            e.Text = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                        Else
                            e.Text = String.Format(HiIn, "{0:#,#.##;;""}", Price)
                        End If
                    End If
                End If
            End If
        Catch ex As Exception
        End Try


        Try
            If e.Value Is DBNull.Value Then
                If e.Item.FieldName = "ItemAmount" Then
                End If
            Else
                If e.Item.FieldName = "ItemAmount" Then
                    Dim Price As Decimal
                    Price = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16
                    Pre = Price.ToString.IndexOf(".") + 1
                    If e.Value = "0" Then
                        e.Text = "0.00"
                    ElseIf e.Value.ToString.Substring(Pre) = "0000" Or Pre = 0 Then
                        e.Text = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                    Else
                        If e.Value.ToString.Substring(Pre + 1) = "0" Or e.Value.ToString.Substring(Pre + 1) = "" Then
                            e.Text = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                        Else
                            e.Text = String.Format(HiIn, "{0:#,#.##;;""}", Price)
                        End If
                    End If
                End If
            End If
        Catch ex As Exception
        End Try




        Try
            If e.Value Is DBNull.Value Then
                If e.Item.FieldName = "DiscountAmount" Then
                End If
            Else
                If e.Item.FieldName = "DiscountAmount" Then
                    Dim Price As Decimal
                    Price = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16
                    Pre = Price.ToString.IndexOf(".") + 1
                    If e.Value = "0" Then
                        e.Text = "0.00"
                    ElseIf e.Value.ToString.Substring(Pre) = "0000" Or Pre = 0 Then
                        e.Text = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                    Else
                        If e.Value.ToString.Substring(Pre + 1) = "0" Or e.Value.ToString.Substring(Pre + 1) = "" Then
                            e.Text = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                        Else
                            e.Text = String.Format(HiIn, "{0:#,#.##;;""}", Price)
                        End If
                    End If
                End If
            End If
        Catch ex As Exception
        End Try


        Try
            If e.Value Is DBNull.Value Then
                If e.Item.FieldName = "TaxAmount" Then
                End If
            Else
                If e.Item.FieldName = "TaxAmount" Then
                    Dim Price As Decimal
                    Price = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16
                    Pre = Price.ToString.IndexOf(".") + 1
                    If e.Value = "0" Then
                        e.Text = "0.00"
                    ElseIf e.Value.ToString.Substring(Pre) = "0000" Or Pre = 0 Then
                        e.Text = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                    Else
                        If e.Value.ToString.Substring(Pre + 1) = "0" Or e.Value.ToString.Substring(Pre + 1) = "" Then
                            e.Text = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                        Else
                            e.Text = String.Format(HiIn, "{0:#,#.##;;""}", Price)
                        End If
                    End If
                End If
            End If
        Catch ex As Exception
        End Try
    End Sub
End Class
