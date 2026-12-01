Imports System
Imports System.Data
Imports DevExpress.Web
Imports DevExpress.XtraPrinting
Imports DevExpress.Utils
Imports DevExpress.Data.Filtering
Imports DBAccess.DBAccess
Imports DevExpress.Web.Export

Imports System.Collections.Generic
Imports System.Linq
'Imports DevExpress.XtraGrid.views.Base

Public Class Reports_RP_ItemList_Properties
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim dsItemlist As New DataSet
    Dim strparam As String
    Dim modRights As New ModuleRights
    Dim ds As New DataSet
    Dim Str As String
    Dim f As Integer = 0
    Dim Item As String
    Dim ob As New ItemService
    Dim cnt As Integer = 0
    Dim ItemIDVal As String = ""
    Public Property ItemID() As String
        Get
            Return Item
        End Get
        Set(ByVal Value As String)
            Item = Value
        End Set
    End Property

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If

            sb_ModuleDet()
            If Not IsPostBack = True Then

                Dim ArSQL As ArrayList = New ArrayList()
                Dim ArParam As ArrayList = New ArrayList()
                Dim ArTblNm As ArrayList = New ArrayList()
                Dim arData As New ArrayList
                Dim strparam As String = ""

                'User Rights
                modRights.sb_RightsProc(ArSQL, ArTblNm, arData, dbac.ModuleId, Session("empid"))
                'Default Value
                modRights.sb_aDefaultvalues(ArSQL, ArTblNm, arData, dbac.ModuleId)

                ArSQL.Add("SP_00227_S_PropertyGroup_Property")
                strparam = ""
                strparam = dbac.fn_concat("DefaultValueID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 11, 0)
                arData.Add(strparam)

                ArTblNm.Add("Property")

                ds = dbac.fn_sp_DataSetTblNm(ArSQL, arData, ArTblNm)

                If Not ds Is Nothing Then
                    sb_Rights()
                    'sb_Assignvalues()
                    FillDataSet()


                    If Not Session("DS_Itemlist") Is Nothing Then
                        gvwItems.DataSource = Session("DS_Itemlist")
                        gvwItems.DataBind()
                        gvwItems.FilterExpression = CriteriaOperator.Parse("isActive = 'Active'").ToString()

                        For Each column As GridViewColumn In gvwItems.Columns
                            Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
                            If col IsNot Nothing Then
                                For inti As Integer = 0 To gvwItems.Columns.Count - 1
                                    Dim value As Object = gvwItems.GetRowValues(inti, col.FieldName)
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
                    End If
                    'dbac.sb_SelectInAssign_SI(ddlPropertyGrp, "PropertyGroup", "PropertyGroup", ds.Tables("Property"))
                End If
            Else
                If Not Session("DS_Itemlist") Is Nothing Then
                    gvwItems.DataSource = Session("DS_Itemlist")
                    gvwItems.DataBind()
                    'gvwItems.FilterExpression = CriteriaOperator.Parse("isActive = 'Active'").ToString()
                End If
            End If
            ' Page.ClientScript.RegisterStartupScript(GetType(Page), System.DateTime.Now.Ticks.ToString(), "scrollTo('" + autoScroll.ClientID + "');", True)

        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Private Sub sb_ModuleDet()
        Try
            dbac.ModuleId = ModuleRights.ModuleEnumtype.ITEM
            Dim strpath = Request.CurrentExecutionFilePath.ToString
            dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Sub sb_Assignvalues()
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
            txt_Propertyusrctrltxt.Text = propertyvaluetxt.Value
            txt_Propertyusrctrl.UsrCtrl_AcceptChanges()
        Next
    End Sub
    Private Sub FillDataSet()
        Try
            Dim ReportFileName As String
            Dim hidQuery As New HiddenField
            Dim gvPIndex As Integer
            Dim GVProperties As New DataList

            Dim txt_Propertyusrctrl As Usr_Ctrl_SearchListVer2
            Dim txt_Propertyusrctrltxt As TextBox
            Dim txt_PartNumber As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlPartNumber"), Usr_Ctrl_SearchListVer2)
            Dim txt_ItemCode As TextBox = CType(txt_PartNumber.FindControl("txtsearch"), TextBox)
            'Dim txt_ItemCodeID As TextBox = CType(txt_PartNumber.FindControl("id"), TextBox)
            Dim txt_Item As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlItemName"), Usr_Ctrl_SearchListVer2)
            Dim txt_ItemName As TextBox = CType(txt_Item.FindControl("txtsearch"), TextBox)

            Dim cbo_PropertyGroup As DropDownList
            Dim strPropSQL As String = ""

            'Nathan
            Dim hid_PartNumber As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlPartNumber"), HiddenField)
            Dim hid_ItemName As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlItemName"), HiddenField)
            Dim hid_ItemId As HiddenField = CType(Me.GRID.FindControl("hidItemID"), HiddenField)

            txt_ItemCode.Text = hid_PartNumber.Value
            txt_ItemName.Text = hid_ItemName.Value

            'Nathan
            GVProperties = CType(Me.GRID.FindControl("GVProperties"), DataList)
            'txt_ItemCode = CType(Me.GRID.FindControl("txtCode"), TextBox)
            'txt_ItemName = CType(Me.GRID.FindControl("txtName"), TextBox)
            cbo_PropertyGroup = CType(Me.GRID.FindControl("cboPropertyGroup"), DropDownList)

            'For gvPIndex = 0 To GVProperties.Items.Count - 1
            '    txtpropval = GVProperties.Items(gvPIndex).FindControl("propertyvalue")

            '    Dim lbl_Propertyid As HtmlGenericControl = CType(GVProperties.Items(gvPIndex).FindControl("lblpropertyid"), HtmlGenericControl)

            '    If (txtpropval.Text.Trim <> "") Then
            '        If strPropSQL.Trim <> "" Then
            '            strPropSQL = strPropSQL & " AND "
            '        End If
            '        strPropSQL &= " mIP.property" & lbl_Propertyid.InnerText & " like '" & txtpropval.Text & "%' "
            '    End If
            'Next

            For gvPIndex = 0 To GVProperties.Items.Count - 1
                Dim propertyvaluetxt As HiddenField = CType(GVProperties.Items(gvPIndex).FindControl("propertyvaluetxt"), HiddenField)
                txt_Propertyusrctrl = CType(GVProperties.Items(gvPIndex).FindControl("propertyvalue"), Usr_Ctrl_SearchListVer2)
                txt_Propertyusrctrltxt = CType(txt_Propertyusrctrl.FindControl("txtsearch"), TextBox)
                txt_Propertyusrctrltxt.Text = propertyvaluetxt.Value
                txt_Propertyusrctrl.UsrCtrl_AcceptChanges()
            Next

            For gvPIndex = 0 To GVProperties.Items.Count - 1
                Dim propertyvaluetxt As HiddenField = CType(GVProperties.Items(gvPIndex).FindControl("propertyvaluetxt"), HiddenField)
                Dim lbl_Propertyid As HtmlGenericControl = CType(GVProperties.Items(gvPIndex).FindControl("lblpropertyid"), HtmlGenericControl)
                Dim lbl_name As HtmlGenericControl = CType(GVProperties.Items(gvPIndex).FindControl("lblname"), HtmlGenericControl)

                If (propertyvaluetxt.Value.Trim <> "") Then

                    If strPropSQL.Trim <> "" Then
                        strPropSQL = strPropSQL & " And "
                    End If
                    strPropSQL &= "  mxIP.property" & lbl_Propertyid.InnerText.Trim & " like '" & propertyvaluetxt.Value & "%' "
                End If
            Next

            strparam = ""
            ReportFileName = ""
            Session("DS_Itemlist") = Nothing

            'strparam &= dbac.fn_concat("FYear", CType(EnumDbtype.DbTypeInteger, Integer), Session("FinYear"), 1)

            If txt_ItemName.Text.Trim <> "" Then
                strparam &= dbac.fn_concat("ItemName", CType(EnumDbtype.DbTypeVarChar, String), txt_ItemName.Text.Trim, 1)
            Else
                strparam &= dbac.fn_concat("ItemName", CType(EnumDbtype.DbTypeVarChar, String), "", 1)
            End If

            If txt_ItemCode.Text.Trim <> "" Then
                strparam &= dbac.fn_concat("ItemCode", CType(EnumDbtype.DbTypeVarChar, String), txt_ItemCode.Text.Trim, 1)
            Else
                strparam &= dbac.fn_concat("ItemCode", CType(EnumDbtype.DbTypeVarChar, String), "", 1)
            End If

            If strPropSQL.Trim <> "" Then
                strparam &= dbac.fn_concat("strWHProp", CType(EnumDbtype.DbTypeVarChar, String), strPropSQL, 1)
            Else
                strparam &= dbac.fn_concat("strWHProp", CType(EnumDbtype.DbTypeVarChar, String), "", 1)
            End If

            Dim strTemp As String = ""

            If Not cbo_PropertyGroup.SelectedItem Is Nothing Then
                If cbo_PropertyGroup.SelectedItem.Text <> "Select" Then
                    strTemp = cbo_PropertyGroup.SelectedItem.Text
                End If
            End If
            strparam &= dbac.fn_concat("PropertyGroup", CType(EnumDbtype.DbTypeVarChar, String), strTemp, 1)

            If hid_ItemId.Value = "" Or hid_ItemId.Value = "0" Then
                strparam &= dbac.fn_concat("ItemID", EnumDbtype.DbTypeInteger, "", 1)
            Else
                strparam &= dbac.fn_concat("ItemID", EnumDbtype.DbTypeInteger, hid_ItemId.Value, 1)
            End If
            If cboStatus.SelectedValue = "-1" Then
                strparam &= dbac.fn_concat("isActive", EnumDbtype.DbTypeInteger, "", 1)
            Else
                strparam &= dbac.fn_concat("isActive", EnumDbtype.DbTypeInteger, cboStatus.SelectedValue, 1)
            End If
            strparam &= dbac.fn_concat("BranchID", EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 0)
            dsItemlist = dbac.fn_sp_DataSetTblNm("RP_10448_S_PropertyList_New", strparam, "ItemReport")
           
            If Not dsItemlist Is Nothing Then
                If dsItemlist.Tables.Count > 0 Then
                    Session("DS_Itemlist") = dsItemlist
                End If
            End If

        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            UngroupColumns()
            Call FillDataSet()
            sb_LoadReport()

            'Nathan
            Dim gvPIndex As Integer
            Dim GVProperties As DataList
            GVProperties = CType(Me.GRID.FindControl("GVProperties"), DataList)

            Dim txt_PartNumber As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlPartNumber"), Usr_Ctrl_SearchListVer2)
            Dim txt_ItemCode As TextBox = CType(txt_PartNumber.FindControl("txtsearch"), TextBox)
            Dim hid_ItemId As HiddenField = CType(Me.GRID.FindControl("hidItemID"), HiddenField)
            Dim txt_Name As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlItemName"), Usr_Ctrl_SearchListVer2)
            Dim txt_ItemName As TextBox = CType(txt_Name.FindControl("txtsearch"), TextBox)
            Dim hid_PartNumber As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlPartNumber"), HiddenField)
            Dim hid_ItemName As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlItemName"), HiddenField)
            txt_ItemCode.Text = hid_PartNumber.Value
            txt_ItemName.Text = hid_ItemName.Value

            If hid_PartNumber.Value <> "" Then
                txt_ItemName.Enabled = False
            End If
            For gvPIndex = 0 To GVProperties.Items.Count - 1
                Dim propertyvaluetxt As HiddenField = CType(GVProperties.Items(gvPIndex).FindControl("propertyvaluetxt"), HiddenField)
                Dim txt_Propertyusrctrl As Usr_Ctrl_SearchListVer2 = CType(GVProperties.Items(gvPIndex).FindControl("propertyvalue"), Usr_Ctrl_SearchListVer2)
                Dim txt_Propertyusrctrltxt As TextBox = CType(txt_Propertyusrctrl.FindControl("txtsearch"), TextBox)
                txt_Propertyusrctrltxt.Text = propertyvaluetxt.Value
            Next
            UpdatePanel2.Update()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Try

            Dim gvPIndex As Integer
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
            If cbo_PropertyGroup.Items.Count = 2 Then
                cbo_PropertyGroup.SelectedIndex = 1
            Else
                cbo_PropertyGroup.SelectedValue = "-1"
            End If
            GRID.cboPropertyGroup_SelectedIndexChanged(sender, e)
            For gvPIndex = 0 To GVProperties.Items.Count - 1
                Dim propertyvaluetxt As HiddenField = CType(GVProperties.Items(gvPIndex).FindControl("propertyvaluetxt"), HiddenField)
                Dim txt_Propertyusrctrl As Usr_Ctrl_SearchListVer2 = CType(GVProperties.Items(gvPIndex).FindControl("propertyvalue"), Usr_Ctrl_SearchListVer2)
                Dim txt_Propertyusrctrltxt As TextBox = CType(txt_Propertyusrctrl.FindControl("txtsearch"), TextBox)
                txt_Propertyusrctrltxt.Text = ""
                propertyvaluetxt.Value = ""
            Next

            If Not Session("DS_Itemlist") Is Nothing Then
                Session("DS_Itemlist") = Nothing
            End If

            txt_ItemCode.Text = ""
            txt_ItemName.Text = ""
            cboStatus.SelectedValue = "-1"
            If gvwItems.Columns.Count > 0 Then
                gvwItems.DataSource = Nothing
                gvwItems.DataBind()
                UngroupColumns()
                gvwItems.ClearSort()
                gvwItems.FilterExpression = ""
                gvwItems.Columns.Clear()
                gvwItems.AutoGenerateColumns = True
            End If
            UpdatePanelSecond.Update()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Private Sub UngroupColumns()
        Try
            Dim counti = gvwItems.Columns.Count
            If counti > 0 Then
                For i = 0 To counti - 1
                    gvwItems.UnGroup(gvwItems.Columns(i))
                Next
                For i = 0 To gvwItems.Columns.Count - 1
                    gvwItems.Columns(i).Visible = True
                    gvwItems.Columns(i).VisibleIndex = i
                Next
            End If
        Catch ex As Exception

        End Try
    End Sub
    Sub sb_Rights()
        Try
            If Not ds Is Nothing Then
                If (ds.Tables("ModulesUserRights").Rows.Count > 0) Then
                    dbac.ModuleName = ds.Tables("ModulesUserRights").Rows(0)("Name")
                    Me.Title = ds.Tables("ModulesUserRights").Rows(0)("PageTitle")
                End If

                If (Session("isSupervisor") = False) Then
                    If (ds.Tables("ModulesUserRights1").Rows.Count = 0 And ds.Tables("ModulesUserRights2").Rows.Count = 0) Then
                        Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                    Else
                        Dim HidRights As String
                        HidRights = dbac.fn_Get2DTString(ds.Tables("ModulesUserRights"), ds.Tables("ModulesUserRights1"), ds.Tables("ModulesUserRights2"), Session("isSupervisor"))
                        Dim strRights As String = HidRights
                        Dim arRights = strRights.Split("_")
                        If arRights(4) = "Y" Then
                        Else
                            Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                        End If
                    End If
                End If

                'If (Session("isSupervisor") = False) Then
                '    If (ds.Tables("ModulesUserRights1").Rows.Count = 0 And ds.Tables("ModulesUserRights2").Rows.Count = 0) Then
                '        Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                '    End If
                '    If (ds.Tables("ModulesUserRights1").Rows.Count = 0 And ds.Tables("ModulesUserRights2").Rows.Count > 0) Then
                '        If (ds.Tables("ModulesUserRights2").Rows(0)("Report") = 0) Then
                '            Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                '        End If
                '    End If

                '    If (ds.Tables("ModulesUserRights2").Rows.Count = 0 And ds.Tables("ModulesUserRights1").Rows.Count > 0) Then
                '        If (ds.Tables("ModulesUserRights1").Rows(0)("Report") = 0) Then
                '            Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                '        End If
                '    End If
                'End If

            End If


        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Private Sub sb_LoadReport()
        Try

            Dim dtColAlign As New DataTable
            Dim i As Integer
            Dim dsgf As New DataSet

            If Not Session("DS_Itemlist") Is Nothing Then
                dsgf = Session("DS_Itemlist")
            End If

            If dsgf.Tables.Count > 0 Then
                If dsgf.Tables("ItemReport").Rows.Count > 0 Then
                    dtColAlign = dsgf.Tables("ItemReport")
                End If
            Else
                dtColAlign = Nothing
            End If

            If gvwItems.Columns.Count > 0 Then
                gvwItems.Columns.Clear()
                gvwItems.AutoGenerateColumns = True
            End If

            If Not dtColAlign Is Nothing Then
                If dtColAlign.Columns.Count > 0 Then
                    For i = 0 To dtColAlign.Columns.Count - 1
                        If dtColAlign.Columns.Contains("ItemID") Then
                            'dtColAlign.Columns.Remove("ItemID")
                        ElseIf dtColAlign.Columns.Contains("ItemIDAtb") Then
                            'dtColAlign.Columns.Remove("ItemIDAtb")
                        End If
                    Next

                    Session("ipddls") = dtColAlign
                    gvwItems.DataSource = Session("ipddls")
                    gvwItems.DataBind()
                Else
                    If gvwItems.Columns.Count > 0 Then
                        gvwItems.Columns.Clear()
                        gvwItems.AutoGenerateColumns = True
                    End If
                End If
            Else
                If gvwItems.Columns.Count > 0 Then
                    gvwItems.Columns.Clear()
                    gvwItems.AutoGenerateColumns = True
                End If
            End If

            '  Page.ClientScript.RegisterStartupScript(GetType(Page), System.DateTime.Now.Ticks.ToString(), "scrollTo('" + autoScroll.ClientID + "');", True)
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub gvwItems_AutoFilterCellEditorInitialize(sender As Object, e As ASPxGridViewEditorEventArgs) Handles gvwItems.AutoFilterCellEditorInitialize
        'For Each col As GridViewDataColumn In e.Column.Grid.Columns
        '    col.Settings.AutoFilterCondition = AutoFilterCondition.Contains
        'Next
    End Sub

    Protected Sub gvwItems_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvwItems.DataBound
        gvwItems.Columns("ItemID").SetColVisible(False)
        'gvwItems.Columns("Description").SetColVisible(False)
        Dim grid As ASPxGridView = CType(sender, ASPxGridView)
        For Each column As GridViewColumn In grid.Columns
            If TypeOf column Is GridViewDataColumn Then
                column.Caption = (CType(column, GridViewDataColumn)).FieldName
                If column.Caption = "ItemCode" Then
                    CType(grid.Columns("ItemCode"), GridViewDataColumn).DataItemTemplate = New MyHyperlinkTemplate()
                End If
            End If
        Next
    End Sub




    ' ''Protected Sub hidFillGrid_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidFillGrid.ValueChanged
    ' ''    Dim dsgf As DataSet
    ' ''    Dim strparam As String = ""
    ' ''    Dim dtColAlign As New DataTable
    ' ''    Dim i As Integer

    ' ''    Try
    ' ''        strparam = dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, IIf(hidPropertyGroup.Value = "-1", "", hidPropertyGroup.Value), 0)
    ' ''        dsgf = dbac.fn_sp_DataSetTblNm("RP_10448_S_PropertyList", strparam, "PropGroupItems")

    ' ''        If dsgf.Tables.Count > 0 Then
    ' ''            If dsgf.Tables("PropGroupItems").Rows.Count > 0 Then
    ' ''                dtColAlign = dsgf.Tables("PropGroupItems")
    ' ''            End If
    ' ''        Else
    ' ''            dtColAlign = Nothing
    ' ''        End If

    ' ''        If gvwItems.Columns.Count > 0 Then
    ' ''            gvwItems.Columns.Clear()
    ' ''            gvwItems.AutoGenerateColumns = True
    ' ''        End If

    ' ''        If Not dtColAlign Is Nothing Then
    ' ''            If dtColAlign.Columns.Count > 0 Then
    ' ''                For i = 0 To dtColAlign.Columns.Count - 1
    ' ''                    If dtColAlign.Columns.Contains("ItemID") Then
    ' ''                        dtColAlign.Columns.Remove("ItemID")
    ' ''                    ElseIf dtColAlign.Columns.Contains("ItemIDAtb") Then
    ' ''                        dtColAlign.Columns.Remove("ItemIDAtb")
    ' ''                    End If
    ' ''                Next

    ' ''                Session("ipddls") = dtColAlign
    ' ''                gvwItems.DataSource = Session("ipddls")
    ' ''                gvwItems.DataBind()
    ' ''            End If
    ' ''        Else
    ' ''            gvwItems.DataSource = Nothing
    ' ''            gvwItems.DataBind()
    ' ''        End If

    ' ''    Catch ex As Exception
    ' ''        lblErrMsg.Text = ex.Message
    ' ''    End Try

    ' ''End Sub

    Protected Sub gvwItems_HtmlRowPrepared(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewTableRowEventArgs) Handles gvwItems.HtmlRowPrepared

        Try
            If e.RowType <> GridViewRowType.Data Then
                Return
            End If
            'If ItemService.ItemId <> "" Then

            '    If ItemService.ItemId = "New Item" Then
            '        gvwItems.SettingsPager.Mode =GridViewPagerMode.ShowAllRecords 
            '        If e.VisibleIndex = gvwItems.VisibleRowCount Then
            '            e.Row.BackColor = System.Drawing.Color.Beige
            '        End If
            '    ElseIf e.GetValue("ItemID") = ItemService.ItemId Then
            '        e.Row.BackColor = System.Drawing.Color.Beige
            '    End If

            'End If
            'Dim filter As String = gvwItems.FilterExpression
            'If filter <> "" And ItemService.ItemId = "New Item" Then
            '    If Not ItemService.ItemCode Is Nothing Then


            '        If e.GetValue("ItemCode") = ItemService.ItemCode Then
            '            cnt = cnt + 1
            '            e.Row.BackColor = System.Drawing.Color.Beige
            '            ' ItemService.ItemId = Nothing
            '        End If
            '    End If

            'End If
            If Not ItemService.ItemId Is Nothing Then

                If ItemService.ItemId = "New Item" Then

                    If e.VisibleIndex = gvwItems.VisibleRowCount - 1 Then
                        cnt = cnt + 1
                        ' e.Row.BackColor = System.Drawing.Color.Beige
                        ItemIDVal = e.GetValue("ItemID")
                        If e.GetValue("ItemCode") = ItemService.ItemCode Then
                            e.Row.BackColor = System.Drawing.Color.Beige

                            ' ItemService.ItemId = Nothing
                        End If
                    End If
                ElseIf e.GetValue("ItemID") = ItemService.ItemId Then
                    e.Row.BackColor = System.Drawing.Color.Bisque
                    ' ItemService.ItemId = Nothing
                End If
            End If
            If f = 1 Then
                'If (e.VisibleIndex = hidRow.Value) Then
                '    e.Row.BackColor = System.Drawing.Color.Beige
                'ElseIf (e.GetValue("ItemID") = Session("Row")) Then
                '    e.Row.BackColor = System.Drawing.Color.Beige
                'End If
            End If
            Dim Status As String = (e.GetValue("isActive")).ToString()
            If Status = "Not-Active" Then
                e.Row.BackColor = System.Drawing.Color.LightGray
                e.Row.ForeColor = System.Drawing.Color.DarkRed
            End If


            If e.RowType = GridViewRowType.Data Then
                e.Row.ToolTip = e.GetValue("Description")

            End If
            'gvwItems.Settings.ShowFilterRowMenu = True
            'gvwItems.Settings.ShowHeaderFilterButton = True
        Catch ex As Exception
        End Try
    End Sub

    'Protected Sub Timer1_Tick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Timer1.Tick
    '    Try
    '        sbLoad(sender, e)
    '    Catch ex As Exception

    '    End Try
    'End Sub



    Protected Sub sbLoad(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidLoad.ValueChanged
        Try
            ' Page.MaintainScrollPositionOnPostBack = True
            Call FillDataSet()
            sb_LoadReport()
            'Dim e1 As DevExpress.Web.ASPxGridViewTableRowEventArgs
            'If Not Session("Row") Is Nothing Then
            '    If e1.GetValue("ItemID") = Session("Row") Then
            '        e1.Row.BackColor = System.Drawing.Color.Beige
            '    End If
            'End If
            f = 1
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub hidLoadRow_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidLoadRow.ValueChanged
        Try
            'Dim strparam As String = ""
            'Dim ds As New DataSet
            'Dim dr As DataRow
            'Dim IItemID As String
            'Dim iRowIndex As Integer
            ''Dim index As Integer = gvwItems.GetDataSourceRowIndex(gvwItems.FocusedRowHandle)
            Dim e1 As DevExpress.Web.ASPxGridViewTableRowEventArgs
            FillDataSet()
            'If Not Session("Row") Is Nothing Then
            '    strparam = dbac.fn_concat("ItemID", EnumDbtype.DbTypeInteger, HttpContext.Current.Session("Row"), 1)
            '    strparam &= dbac.fn_concat("BranchID", EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 0)
            '    ds = dbac.fn_sp_DataSetTblNm("RP_10448_S_PropertyList_Single", strparam, "ItemReport")
            '    IItemID = ds.Tables(0).Rows(0)("ItemID")
            '    '  dr = ds.Tables(0).Select("ItemID = '" + IItemID + "'")


            '    For j = 0 To dsItemlist.Tables(0).Rows.Count - 1
            '        If dsItemlist.Tables(0).Rows(j)("ItemID") = IItemID Then
            '            iRowIndex = j
            '            For i = 0 To dsItemlist.Tables(0).Columns.Count - 1
            '                dsItemlist.Tables(0).Rows(j).Item(i) = ds.Tables(0).Rows(j).Item(i)
            '            Next
            '            'dsItemlist.Tables(0).Rows.RemoveAt(iRowIndex)
            '            'dsItemlist.AcceptChanges()

            '            Exit For
            '        End If
            '    Next

            '    'dr = ds.Tables(0).NewRow()
            '    'dr.ItemArray = TryCast(dsItemlist.Tables(0).Rows(0).ItemArray.Clone(), Object())
            '    'dsItemlist.Tables(0).Rows.InsertAt(dr, iRowIndex)

            gvwItems.DataSource = dsItemlist
            gvwItems.DataBind()
            If Not Session("Row") Is Nothing Then
                If e1.GetValue("ItemID") = Session("Row") Then
                    e1.Row.BackColor = System.Drawing.Color.Beige
                End If
            End If

            'End If
            f = 1
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub btn_Export_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_Export.Click
        Try
            Dim strSubscriber As String = ""
            Dim Strheading As String = ""
            Dim strReportName As String = ""
            Dim StrFilter As String = ""
            Dim dsNew As New System.Data.DataSet
            dsNew = dbac.fn_sp_DataSet("RP_00173_S_PurchaseOrderExportDetail_Devexp", "")

            If dsNew.Tables(0).Rows().Count > 0 Then
                If dsNew.Tables(0).Rows(0)("ComanyName") <> "" Then
                    strSubscriber &= dsNew.Tables(0).Rows(0)("ComanyName")
                End If
                If dsNew.Tables(0).Rows(0)("Address1") <> "" And dsNew.Tables(0).Rows(0)("Address2") <> "" Then
                    Strheading = dsNew.Tables(0).Rows(0)("Address1") & "," & dsNew.Tables(0).Rows(0)("Address2")
                ElseIf dsNew.Tables(0).Rows(0)("Address1") = "" And dsNew.Tables(0).Rows(0)("Address2") <> "" Then
                    Strheading = dsNew.Tables(0).Rows(0)("Address2")
                ElseIf dsNew.Tables(0).Rows(0)("Address1") <> "" And dsNew.Tables(0).Rows(0)("Address2") = "" Then
                    Strheading = dsNew.Tables(0).Rows(0)("Address1")
                End If
                If dsNew.Tables(0).Rows(0)("City") <> "" And dsNew.Tables(0).Rows(0)("Pincode") <> "" Then
                    Strheading &= "\par " & dsNew.Tables(0).Rows(0)("City") & "-" & dsNew.Tables(0).Rows(0)("Pincode")
                ElseIf dsNew.Tables(0).Rows(0)("City") = "" And dsNew.Tables(0).Rows(0)("Pincode") <> "" Then
                    Strheading &= "\par " & dsNew.Tables(0).Rows(0)("Pincode")
                ElseIf dsNew.Tables(0).Rows(0)("City") <> "" And dsNew.Tables(0).Rows(0)("Pincode") = "" Then
                    Strheading &= "\par " & dsNew.Tables(0).Rows(0)("City")
                End If
            End If
            strReportName = "Item Details"


            'Dim ReportHeader As String
            'ReportHeader = "{\rtf1\ansi\ansicpg1252\deff0\deflang1033{\fonttbl{\f0\fnil\fcharset0 Times New Roman;}}\viewkind4\uc1\pard\qc\b\fs28 " & strSubscriber & "\fs32\par\b0\fs22 " & Strheading & "\par\fs10\par\b\fs24 " & strReportName & "\par\b0\fs20\par " & StrFilter & " \par\par}"
            'gvexport_Item.ReportHeader = ReportHeader

            If cboExport.SelectedItem.Value = "1" Then
                gvexport_Item.WriteCsvToResponse()
            ElseIf cboExport.SelectedItem.Value = "2" Then
                gvexport_Item.Landscape = True
                gvexport_Item.MaxColumnWidth = 550
                gvexport_Item.WritePdfToResponse()
            ElseIf cboExport.SelectedItem.Value = "3" Then
                gvexport_Item.WriteXlsToResponse()
            ElseIf cboExport.SelectedItem.Value = "4" Then
                gvexport_Item.Landscape = True
                gvexport_Item.WriteRtfToResponse()
            End If
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub gvwItems_ProcessColumnAutoFilter(sender As Object, e As ASPxGridViewAutoFilterEventArgs) Handles gvwItems.ProcessColumnAutoFilter
        e.Column.Grid.Settings.AutoFilterCondition = AutoFilterCondition.Contains
    End Sub
End Class
Friend Class MyHyperlinkTemplate
    Implements ITemplate
    Public Sub InstantiateIn(ByVal container As System.Web.UI.Control) Implements System.Web.UI.ITemplate.InstantiateIn
        Dim link As New ASPxHyperLink()
        Dim gridContainer As GridViewDataItemTemplateContainer = CType(container, GridViewDataItemTemplateContainer)
        Dim keyvalues = gridContainer.KeyValue.ToString
        'Dim ItemCode = gridContainer.Grid.GetRowValues(gridContainer.VisibleIndex, keyvalues, "Item Code")
        Dim itemcode = gridContainer.Grid.GetRowValues(gridContainer.VisibleIndex, "ItemCode")
        link.NavigateUrl = String.Format("../Masters/Item.aspx?Row={1}&flag=1&SngMltid=1&popup=1&id={0}", keyvalues, itemcode)
        link.Text = String.Format("{0}", itemcode)

        link.Target = "_blank"
        link.ClientSideEvents.Click = String.Format("function (s, e) {{ OnClick(s, e, {0}); }}", gridContainer.VisibleIndex)

        container.Controls.Add(link)
    End Sub
End Class




