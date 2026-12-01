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

Partial Class Reports_RP_ComputervsPhysicalReport
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim strSQL As String
    Dim ostrdateTime As String
    Dim DSIL As New DSItemLedger
    Dim strItemName As String
    Dim strPGroup As String
    Dim strPartNo As String
    Dim strBranch As String
    Dim strStockPoint As String
    Dim intStockPointID As Integer
    Dim dsUR As New DataSet
    Dim modRights As New ModuleRights

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        hidCurrDt.Value = Now.Date.ToString("dd-MMM-yyyy")
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        'Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
        'Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
        Me.btnSearch.Attributes.Add("OnClick", "return fnvnovalidate();")
        Dim hid_PartNumber As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlPartNumber"), HiddenField)
        Dim hid_ItemId As HiddenField = CType(Me.GRID.FindControl("hidItemID"), HiddenField)
        If hid_PartNumber.Value = "" Then
            hid_ItemId.Value = ""
        End If

        If Not Page.IsPostBack Then
            HidFinYear.Value = Session("FinYear")
            hidFinStartDate.Value = "01-Apr" & Session("FinYear")
            Call db_loaddropdown()
            Call EnableControls()
            cboBranch.SelectedValue = Session("BranchID")
            hidBranchID.Value = Session("BranchID")
            db_LoadStockPoints()
            sb_ModuleDet()
            sb_Rights()
            chkFilters.Checked = True
            gv_CompPhysical.DataSourceID = ""
            sb_Load()
        ElseIf Not Session("DS_CP") Is Nothing Then
            sb_Assignvalues_ItemProperty()
            sb_Load()
        End If
        EnableControls()
        Me.sb_SetParamValues()
        If Not Page.IsPostBack Then
            loadDate()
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
            Session("DS_CP") = Nothing

            Dim strFDate As String = ""
            Dim strTDate As String = ""

            StrParam = ""

            If (ddlDate.SelectedValue = "-1") Then
                StrParam = dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDate, "", 1)
            Else
                StrParam = dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDate, ddlDate.SelectedValue, 1)
            End If

            StrParam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HidFinYear.Value, 1)

            StrParam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboBranch.SelectedValue, 1)

            If (cboStockPoint.SelectedItem.Value = -1) Then
                StrParam &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            Else
                StrParam &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboStockPoint.SelectedValue, 1)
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

            StrParam &= dbac.fn_concat("PropertyGroup", CType(EnumDbtype.DbTypeVarChar, String), strTemp_Item, 1)

            If strPropSQL.Trim <> "" Then
                StrParam &= dbac.fn_concat("PropertyValue", CType(DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, String), strPropSQL, 1)
            Else
                StrParam &= dbac.fn_concat("PropertyValue", CType(DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, String), "", 1)
            End If

            StrParam &= dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txt_ItemCode.Text.Trim, 1)
            StrParam &= dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txt_ItemName.Text.Trim, 1)
            StrParam &= dbac.fn_concat("ItemId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_ItemId.Value, 0)

            strSQL = "USP_50012_S_CompvsPhysicalStockReport"

            dbac.fn_ReportDataSet(strSQL, StrParam, DS, "DCR", 500)

            If Not DS Is Nothing Then
                If DS.Tables.Count > 0 Then
                    Session("DS_CP") = DS
                End If
            End If

            If Not Session("DS_CP") Is Nothing Then
                sb_LoadReport()
            End If

        Catch ex As Exception
        End Try
    End Sub

    Private Sub sb_LoadReport()
        Try
            If Page.IsPostBack Then
                If Not Session("DS_CP") Is Nothing Then
                    gv_CompPhysical.DataSource = Session("DS_CP")
                    gv_CompPhysical.DataBind()
                End If
            End If
            'SB_ColumnsAligns()

        Catch ex As Exception

        End Try
    End Sub

    'Private Sub SB_ColumnsAligns()
    '    Try
    '        If Not Session("DS_CP") Is Nothing Then
    '            Dim TempDs As New DataSet()
    '            TempDs = Session("DS_CP")
    '            Dim alw As Integer = 0
    '            For Each column As DataColumn In TempDs.Tables(0).Columns
    '                If Not column.ColumnName = "SNo" AndAlso Not column.ColumnName = "ItemPhysicalStockID" AndAlso Not column.ColumnName = "ItemID" _
    '                    AndAlso Not column.ColumnName = "ItemCode" AndAlso Not column.ColumnName = "ItemName" _
    '                    AndAlso Not column.ColumnName = "ComputerStock" AndAlso Not column.ColumnName = "PhysicalStock" _
    '                    AndAlso Not column.ColumnName = "MinusStock" Then

    '                    alw = 0

    '                    For Each grdcol As DevExpress.Web.GridViewDataColumn In gv_CompPhysical.Columns
    '                        If grdcol.FieldName = column.ColumnName Then
    '                            alw = 1
    '                            Exit For
    '                        Else
    '                            alw = 0
    '                        End If
    '                    Next
    '                    If alw <> 1 Then
    '                        Dim colNew As GridViewDataTextColumn = New GridViewDataTextColumn()
    '                        colNew.Caption = column.ColumnName
    '                        colNew.FieldName = column.ColumnName
    '                        colNew.VisibleIndex = column.Ordinal - 1
    '                        colNew.Width = 120
    '                        colNew.HeaderStyle.HorizontalAlign = HorizontalAlign.Center
    '                        gv_CompPhysical.Columns.Add(colNew)
    '                        UpnlgrdCompPhysical.Update()
    '                    End If
    '                End If
    '            Next

    '        End If
    '    Catch ex As Exception

    '    End Try
    'End Sub

    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Try
            If (chkFilters.Checked) Then
                chkFilters.Checked = False
                PnlDateFilter.Style.Add("display", "none")
            End If

            If chkFilters.Checked = False Then
                PnlDateFilter.Style.Add("display", "none")
            End If
            sb_Load()
            gv_CompPhysical.ClearSort()

            gv_CompPhysical.FilterExpression = ""

            gv_CompPhysical.FilterExpression = String.Empty
            gv_CompPhysical.DetailRows.CollapseAllRows()
            gv_CompPhysical.PageIndex = 0

            For i = 0 To gv_CompPhysical.Columns.Count - 1
                gv_CompPhysical.Columns(i).Visible = True
                gv_CompPhysical.FilterExpression = ""
                gv_CompPhysical.Columns(i).VisibleIndex = i
            Next
            UpnlgrdCompPhysical.Update()
            uplFilter.Update()
        Catch ex As Exception
        End Try

        For Each column As GridViewColumn In gv_CompPhysical.Columns
            Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
            If col IsNot Nothing Then
                For inti As Integer = 0 To gv_CompPhysical.VisibleRowCount - 1
                    Dim value As Object = gv_CompPhysical.GetRowValues(inti, col.FieldName)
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
            cboBranch.SelectedValue = Session("BranchId")
            db_LoadStockPoints()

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
            cbo_PropertyGroup.SelectedValue = "-1"

            For gvPIndex = 0 To GVProperties.Items.Count - 1
                Dim propertyvaluetxt As HiddenField = CType(GVProperties.Items(gvPIndex).FindControl("propertyvaluetxt"), HiddenField)
                Dim txt_Propertyusrctrl As Usr_Ctrl_SearchListVer2 = CType(GVProperties.Items(gvPIndex).FindControl("propertyvalue"), Usr_Ctrl_SearchListVer2)
                Dim txt_Propertyusrctrltxt As TextBox = CType(txt_Propertyusrctrl.FindControl("txtsearch"), TextBox)
                txt_Propertyusrctrl.UsrCtrlText = ""
                txt_Propertyusrctrl.UsrCtrl_AcceptChanges()
                propertyvaluetxt.Value = ""
            Next

            'cbo_PropertyGroup.SelectedValue = -1
            If cbo_PropertyGroup.Items.Count = 2 Then
                cbo_PropertyGroup.SelectedIndex = 1
            Else
                cbo_PropertyGroup.SelectedItem.Value = "-1"
            End If
            'GRID.cboPropertyGroup_SelectedIndexChanged(sender, e)
            txt_ItemCode.Text = ""
            txt_ItemName.Text = ""

            upnlproperty.Update()
            uplFilter.Update()
            hidBranchID.Value = Session("BranchID")
            EnableControls()
            upnlBranch.Update()
            uplnstockpoint.Update()
            Session("DS_CP") = Nothing
            gv_CompPhysical.DataSourceID = ""
            gv_CompPhysical.DataSource = Nothing
            gv_CompPhysical.DataBind()
            gv_CompPhysical.FilterEnabled = False
            gv_CompPhysical.DetailRows.CollapseAllRows()
            gv_CompPhysical.FilterExpression = String.Empty
            gv_CompPhysical.ClearSort()

            gv_CompPhysical.PageIndex = 0

            For i = 0 To gv_CompPhysical.Columns.Count - 1
                gv_CompPhysical.Columns(i).Visible = True
                gv_CompPhysical.Columns(i).VisibleIndex = i
            Next
            loadDate()
            gv_CompPhysical.DataSourceID = ""
            gv_CompPhysical.DataSource = Nothing
            gv_CompPhysical.DataBind()
            UpnlgrdCompPhysical.Update()

        Catch ex As Exception

        End Try
    End Sub

    Private Sub db_loaddropdown()

        Try
            Dim ds As DataSet
            Dim stringparam = ""

            ds = dbac.fn_sp_DataSet("SP_00050_S_Branches", stringparam)
            If Not ds Is Nothing Then
                dbac.sb_SelectInAssign_SI(cboBranch, "name", "BranchID", ds.Tables(0))
                If cboBranch.Items.Count > 0 Then
                    cboBranch.Items.Remove(New ListItem("Select", -1))
                End If
            End If

        Catch ex As Exception

        End Try
    End Sub
    Private Sub db_LoadStockPoints()
        Try
            Dim stringparam As String
            Dim ds As New DataSet

            cboStockPoint.Items.Clear()
            If cboBranch.SelectedItem.Value > 0 Then
                stringparam = "Branch$200$" & cboBranch.SelectedValue
                ds = dbac.fn_sp_DataSet("sp_00891_s_StockPoint", stringparam)
                If Not ds Is Nothing Then
                    dbac.sb_SelectInAssign(cboStockPoint, "Name", "StockPointID", ds.Tables(0))
                    'dbac.sb_SelectInList(cboStockPoint, -1)
                    dbac.sb_SelectIn_AddList(cboStockPoint, "Select", -1)
                    cboStockPoint.Items(0).Text = "Select"
                End If
            End If
            uplnstockpoint.Update()
            hidStockPointID.Value = cboStockPoint.SelectedItem.Value
        Catch ex As Exception

        End Try
    End Sub

    Private Sub loadDate()
        Try
            Dim stringparam As String
            Dim ds As New DataSet

            stringparam = ""
            stringparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidBranchID.Value, 1)
            If (cboStockPoint.SelectedItem.Value = -1) Then
                stringparam &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 0)
            Else
                stringparam &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidStockPointID.Value, 0)
            End If
            ds = dbac.fn_sp_DataSet("USP_50011_S_PhysicalStockDate", stringparam)
            If Not ds Is Nothing Then
                dbac.sb_SelectInAssign_SI(ddlDate, "Date", "Date", ds.Tables(0))
            End If
            UpnlDate.Update()
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub btn_Export_Click(sender As Object, e As EventArgs) Handles btn_Export.Click
        Try
            gvExport_DCPurReturnDev.GridViewID = "gv_CompPhysical"
            gvExport_DCPurReturnDev.FileName = "Computer vs Physical Stock Report"

            If cboExport.SelectedItem.Value = "1" Then
                gvExport_DCPurReturnDev.Landscape = True
                gvExport_DCPurReturnDev.PageHeader.Right = String.Format("{0}  {1}", DateTime.Now.ToString("dd-MMM-yyyy"), DateTime.Now.ToString(" h:mm tt"))
                gvExport_DCPurReturnDev.PageFooter.Right = "[Page # of Pages #]"
                gvExport_DCPurReturnDev.WritePdfToResponse()
            ElseIf cboExport.SelectedItem.Value = "2" Then
                gvExport_DCPurReturnDev.Landscape = True
                Dim options As New DevExpress.XtraPrinting.XlsxExportOptionsEx
                options.ExportType = DevExpress.Export.ExportType.WYSIWYG
                options.SuppressMaxColumnsWarning = True
                options.TextExportMode = TextExportMode.Text
                options.AllowSortingAndFiltering = DevExpress.Utils.DefaultBoolean.True
                gvExport_DCPurReturnDev.WriteXlsxToResponse(options)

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

            strReportName = "Computer vs Physical Stock Report"
            Dim expVno As String
            expVno = ""

            If ddlDate.SelectedValue <> "-1" Then
                expVno &= " Physical Stock Date : " + ddlDate.SelectedItem.Text + ", "
            End If

            If cboBranch.SelectedValue <> "-1" Then
                expVno &= " Branch : " + cboBranch.SelectedItem.Text + ", "
            End If

            If cboStockPoint.SelectedValue <> "-1" Then
                expVno &= " Stock Point : " + cboStockPoint.SelectedItem.Text + "."
            End If

            Dim ReportHeader As String
            ReportHeader = "{\rtf1\ansi\ansicpg1252\deff0\deflang1033{\fonttbl{\f0\fnil\fcharset0 Times New Roman;}}\viewkind4\uc1\pard\qc\b\fs28 " & strSubscriber & "\fs32\par\b0\fs22 " & Strheading & "\par\fs10\par\b\fs24 " & strReportName & "\par\b0\fs20\par " & expVno & " \par\par}"
            gvExport_DCPurReturnDev.ReportHeader = ReportHeader

        Catch ex As Exception
        End Try


    End Sub
#Region "Rights"
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.ComputervsPhysicalReport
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

    Private Sub sb_SetParamValues()
        Dim rpStockPoint As String
        If cboStockPoint.SelectedValue = -1 Then
            rpStockPoint = "Stock point: ALL"
        Else
            rpStockPoint = "Stock point: " + Me.cboStockPoint.SelectedItem.Text
        End If
    End Sub

    Private Sub EnableControls()
        If cboBranch.SelectedItem.Value = -1 Then
            cboStockPoint.Enabled = False
            cboStockPoint.Items.Clear()
        Else
            If cboStockPoint.Items.Count < 3 Then
                If cboStockPoint.Items.Count = 2 Then
                    cboStockPoint.SelectedIndex = 1
                End If
                cboStockPoint.Enabled = False
            Else
                cboStockPoint.Enabled = True
            End If
        End If
        uplnstockpoint.Update()
        hidStockPointID.Value = cboStockPoint.SelectedValue
    End Sub

    Public Sub sesspost(ByVal sender As Object, ByVal e As EventArgs) Handles Hid_postback.ValueChanged
        Try
            db_LoadStockPoints()
            Call EnableControls()
            loadDate()

            Dim gvPIndex As Integer
            Dim GVProperties As DataList
            GVProperties = CType(Me.GRID.FindControl("GVProperties"), DataList)


            For gvPIndex = 0 To GVProperties.Items.Count - 1
                Dim propertyvaluetxt As HiddenField = CType(GVProperties.Items(gvPIndex).FindControl("propertyvaluetxt"), HiddenField)
                Dim txt_Propertyusrctrl As Usr_Ctrl_SearchListVer2 = CType(GVProperties.Items(gvPIndex).FindControl("propertyvalue"), Usr_Ctrl_SearchListVer2)
                Dim txt_Propertyusrctrltxt As TextBox = CType(txt_Propertyusrctrl.FindControl("txtsearch"), TextBox)
                txt_Propertyusrctrltxt.Text = propertyvaluetxt.Value
            Next
        Catch ex As Exception

        End Try
    End Sub
    Public Sub HidDatepostback1(ByVal sender As Object, ByVal e As EventArgs) Handles HidDatepostback.ValueChanged
        Try

            Dim stringparam As String
            Dim ds As New DataSet

            stringparam = "Date$200$" & ddlDate.SelectedValue
            ds = dbac.fn_sp_DataSet("USP_50013_S_GetFinyear", stringparam)
            If Not ds Is Nothing Then
                HidFinYear.Value = ds.Tables(0).Rows(0)("FinYear")
                hidFinStartDate.Value = ds.Tables(0).Rows(0)("FinStartDate")
            End If
            upnlyear.Update()
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub OnLinkInit(ByVal sender As Object, ByVal e As EventArgs)
        Try
            Dim anc As HtmlAnchor = TryCast(sender, HtmlAnchor)
            Dim container As GridViewDataItemTemplateContainer = TryCast(anc.NamingContainer, GridViewDataItemTemplateContainer)
            anc.InnerText = container.Grid.GetRowValues(container.VisibleIndex, "ItemCode").ToString()
            anc.Attributes("href") = "../Reports/RP_MultiYearItemLedger.aspx?CompPhysicalFlag=1" & "&CPItemCode=" & anc.InnerText & "&CPTDate=" & ddlDate.SelectedValue & "&CPBranchID=" & cboBranch.SelectedValue & "&CPStockPointID=" & cboStockPoint.SelectedValue
            anc.Attributes("rel") = "opener"
        Catch ex As Exception
        End Try
    End Sub

    Protected Sub gv_CompPhysical_CustomColumnDisplayText(sender As Object, e As ASPxGridViewColumnDisplayTextEventArgs) Handles gv_CompPhysical.CustomColumnDisplayText
        Try

            If e.Column.Caption = "S.No" Then
                e.DisplayText = e.VisibleRowIndex.ToString + 1
            End If

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub gv_CompPhysical_SummaryDisplayText(sender As Object, e As ASPxGridViewSummaryDisplayTextEventArgs) Handles gv_CompPhysical.SummaryDisplayText
        Try



        Catch ex As Exception

        End Try
    End Sub

    Protected Sub hidStockPointChange_ValueChanged(sender As Object, e As EventArgs) Handles hidStockPointChange.ValueChanged
        loadDate()
    End Sub
End Class
