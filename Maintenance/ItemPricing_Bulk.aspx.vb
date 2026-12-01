Imports System
Imports System.Data
Imports DevExpress.Web
Imports DevExpress.XtraPrinting
Imports DevExpress.Utils
Imports DevExpress.Data.Filtering
Imports DBAccess.DBAccess
Imports DevExpress.Web.Export
Partial Class Maintenance_ItemPricing_Bulk
    Inherits System.Web.UI.Page

    Dim dbac As New DBAccess.DBAccess
    Dim dsItemlist As DataSet
    Dim strparam As String
    Dim modRights As New ModuleRights
    Dim ds As DataSet
    Dim lngSearchList As New SearchList

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            Me.ClientScript.RegisterStartupScript(Me.GetType, "Physicaldate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtreqdt',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")

            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If

            hidCurrDate.Value = dbac.fn_LocalDt(Session("offset"))

            sb_ModuleDet()

            If Not IsPostBack = True Then

                Dim ArSQL As ArrayList = New ArrayList()
                Dim ArParam As ArrayList = New ArrayList()
                Dim ArTblNm As ArrayList = New ArrayList()
                Dim arData As New ArrayList
                Dim strparam As String = ""

                'User Rights
                modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
                'Default Value
                modRights.sb_aDefaultvalues(ArSQL, ArTblNm, ArParam, dbac.ModuleId)

                ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
                If Not ds Is Nothing Then
                    sb_Rights()
                    sb_Assignvalues()
                End If
            Else
                sb_LoadReport()
            End If

        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Private Sub sb_ModuleDet()
        Try
            dbac.ModuleId = ModuleRights.ModuleEnumtype.ItemPricing_Bulk
            Dim strpath = Request.CurrentExecutionFilePath.ToString
            dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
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

            Dim strRights As String = dbac.fn_Get2DTString(ds.Tables("ModulesUserRights"), ds.Tables("ModulesUserRights1"), ds.Tables("ModulesUserRights2"), Session("isSupervisor"))

            Dim arRights = strRights.Split("_")
            If arRights(0) = "Y" Then
                btnAdd.Style.Add("display", "table-cell")
            Else
                btnAdd.Style.Add("display", "none")
            End If
            uplButtons.Update()

        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    'Sub sb_Rights()

    '    Try
    '        If (ds.Tables("ModulesUserRights").Rows.Count > 0) Then
    '            dbac.ModuleName = ds.Tables("ModulesUserRights").Rows(0)("Name")
    '            Me.Title = ds.Tables("ModulesUserRights").Rows(0)("PageTitle")
    '        End If
    '        If (Session("isSupervisor") = False) Then
    '            If (ds.Tables("ModulesUserRights1").Rows.Count = 0 And ds.Tables("ModulesUserRights2").Rows.Count = 0) Then
    '                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
    '            End If
    '        End If

    '        Dim HidRights As HiddenField = CType(AMDVC.FindControl("hid_Rights"), HiddenField)
    '        HidRights.Value = dbac.fn_Get2DTString(ds.Tables("ModulesUserRights"), ds.Tables("ModulesUserRights1"), ds.Tables("ModulesUserRights2"), Session("isSupervisor"))
    '        Dim strRights As String = HidRights.Value
    '        Dim arRights = strRights.Split("_")

    '        Dim strDateRights As String = arRights(ConfigurationManager.AppSettings("dtRightsIndex"))

    '        If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
    '            Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
    '        End If

    '    Catch ex As Exception
    '        CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
    '    End Try
    'End Sub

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
            Dim GVProperties As DataList

            Dim txt_Propertyusrctrl As Usr_Ctrl_SearchListVer2
            Dim txt_Propertyusrctrltxt As TextBox
            Dim txt_PartNumber As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlPartNumber"), Usr_Ctrl_SearchListVer2)
            Dim txt_ItemCode As TextBox = CType(txt_PartNumber.FindControl("txtsearch"), TextBox)

            Dim txt_Item As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlItemName"), Usr_Ctrl_SearchListVer2)
            Dim txt_ItemName As TextBox = CType(txt_Item.FindControl("txtsearch"), TextBox)

            Dim cbo_PropertyGroup As DropDownList
            Dim strPropSQL As String = ""

            Dim hid_PartNumber As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlPartNumber"), HiddenField)
            Dim hid_ItemName As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlItemName"), HiddenField)
            Dim hid_ItemId As HiddenField = CType(Me.GRID.FindControl("hidItemID"), HiddenField)

            txt_ItemCode.Text = hid_PartNumber.Value
            txt_ItemName.Text = hid_ItemName.Value

            GVProperties = CType(Me.GRID.FindControl("GVProperties"), DataList)
            cbo_PropertyGroup = CType(Me.GRID.FindControl("cboPropertyGroup"), DropDownList)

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
                    strPropSQL &= "  mIP.property" & lbl_Propertyid.InnerText & " like '" & propertyvaluetxt.Value & "%' "
                End If
            Next

            strparam = ""
            ReportFileName = ""
            Session("Bulk_Itemlist") = Nothing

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
                strparam &= dbac.fn_concat("ItemID", EnumDbtype.DbTypeInteger, "", 0)
            Else
                strparam &= dbac.fn_concat("ItemID", EnumDbtype.DbTypeInteger, hid_ItemId.Value, 0)
            End If

            'If txtreqdt.Text <> "" Then
            '    strparam &= dbac.fn_concat("CurrentDate", EnumDbtype.DbTypeDBDate, txtreqdt.Text, 0)
            'Else
            '    strparam &= dbac.fn_concat("CurrentDate", EnumDbtype.DbTypeDBDate, dbac.fn_LocalDtTime(Session("offset")), 0)
            'End If
            'strparam &= dbac.fn_concat("BranchID", EnumDbtype.DbTypeInteger, Session("branchid"), 0)

            dsItemlist = dbac.fn_sp_DataSetTblNm("USP_20151_S_ItemPricing", strparam, "ItemReport")
            If Not dsItemlist Is Nothing Then
                If dsItemlist.Tables.Count > 0 Then
                    Session("Bulk_Itemlist") = dsItemlist.Tables("ItemReport")
                End If
            End If

        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            Call FillDataSet()
            sb_LoadReport()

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
            gvwItems.Selection.UnselectAll()
            UpdatePanel2.Update()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Try

            Dim gvPIndex As Integer
            Dim dtClear As New DataTable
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
            cbo_PropertyGroup.SelectedValue = "-1"

            For gvPIndex = 0 To GVProperties.Items.Count - 1
                Dim propertyvaluetxt As HiddenField = CType(GVProperties.Items(gvPIndex).FindControl("propertyvaluetxt"), HiddenField)
                Dim txt_Propertyusrctrl As Usr_Ctrl_SearchListVer2 = CType(GVProperties.Items(gvPIndex).FindControl("propertyvalue"), Usr_Ctrl_SearchListVer2)
                Dim txt_Propertyusrctrltxt As TextBox = CType(txt_Propertyusrctrl.FindControl("txtsearch"), TextBox)
                txt_Propertyusrctrltxt.Text = ""
                propertyvaluetxt.Value = ""
            Next

            If cbo_PropertyGroup.Items.Count = 2 Then
                cbo_PropertyGroup.SelectedIndex = 1
            Else
                cbo_PropertyGroup.SelectedItem.Value = "-1"
            End If
            GRID.cboPropertyGroup_SelectedIndexChanged(sender, e)


            If Not Session("Bulk_Itemlist") Is Nothing Then
                Session("Bulk_Itemlist") = Nothing
            End If

            txt_ItemCode.Text = ""
            txt_ItemName.Text = ""

            If gvwItems.Columns.Count > 0 Then

                gvwItems.DataSource = dtClear
                gvwItems.DataBind()
                UpdatePanel2.Update()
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

            If Not Session("Bulk_Itemlist") Is Nothing Then
                dtColAlign = Session("Bulk_Itemlist")
            Else
                dtColAlign = Nothing
            End If

            gvwItems.DataSource = dtColAlign
            gvwItems.DataBind()
            UpdatePanel2.Update()

        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    

    Sub sb_SessClear(ByVal sender As Object, ByVal e As EventArgs) Handles hid_SessClear.ValueChanged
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
            cbo_PropertyGroup.SelectedValue = "-1"

            For gvPIndex = 0 To GVProperties.Items.Count - 1
                Dim propertyvaluetxt As HiddenField = CType(GVProperties.Items(gvPIndex).FindControl("propertyvaluetxt"), HiddenField)
                Dim txt_Propertyusrctrl As Usr_Ctrl_SearchListVer2 = CType(GVProperties.Items(gvPIndex).FindControl("propertyvalue"), Usr_Ctrl_SearchListVer2)
                Dim txt_Propertyusrctrltxt As TextBox = CType(txt_Propertyusrctrl.FindControl("txtsearch"), TextBox)
                txt_Propertyusrctrltxt.Text = ""
                propertyvaluetxt.Value = ""
            Next


            If cbo_PropertyGroup.Items.Count = 2 Then
                cbo_PropertyGroup.SelectedIndex = 1
            Else
                cbo_PropertyGroup.SelectedItem.Value = "-1"
            End If
            GRID.cboPropertyGroup_SelectedIndexChanged(sender, e)


            If Not Session("Bulk_Itemlist") Is Nothing Then
                Session("Bulk_Itemlist") = Nothing
            End If

            If Not Session("GD_Itemlist") Is Nothing Then
                Session("GD_Itemlist") = Nothing
            End If

            txt_ItemCode.Text = ""
            txt_ItemName.Text = ""
            lblMsg.InnerText = ""
            lblErrMsg.Text = ""
            uplErrormsg.Update()

            If gvwItems.Columns.Count > 0 Then
                gvwItems.DataSource = Nothing
                gvwItems.DataBind()
                UpdatePanel2.Update()
            End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub gvwItems_CustomJSProperties(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewClientJSPropertiesEventArgs) Handles gvwItems.CustomJSProperties
        e.Properties("cpcount") = (CType(sender, ASPxGridView)).VisibleRowCount 'gvwComboItem.PageIndex + 1
    End Sub

    Protected Sub btnselect_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnselect.Click
        gvwItems.Selection.SelectAll()
        lblMsg.InnerText = ""
        lblErrMsg.Text = ""
        uplErrormsg.Update()
    End Sub

    Protected Sub btnUnselectAll_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUnselectAll.Click
        gvwItems.Selection.UnselectAll()
        lblMsg.InnerText = ""
        lblErrMsg.Text = ""
        uplErrormsg.Update()
    End Sub

    Protected Sub btnInvert_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnInvert.Click
        Try
            For i As Integer = 0 To gvwItems.VisibleRowCount - 1
                If gvwItems.Selection.IsRowSelected(i) = True Then
                    gvwItems.Selection.SetSelection(i, False)
                Else
                    gvwItems.Selection.SetSelection(i, True)
                End If
            Next
            lblMsg.InnerText = ""
            lblErrMsg.Text = ""
            uplErrormsg.Update()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try

    End Sub

    Protected Sub btnAdd_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        Dim intI As Long
        Dim dtGrid As New DataTable
        Dim strretItem As String = ""
        Dim STRDATA As String
        Dim ardata As New ArrayList
        Dim arsql As New ArrayList
        Dim i As Int16
        Dim strret As String = ""

        Try
            With dtGrid
                .Columns.Add("ItemID")
                .Columns.Add("PartNumber")
                .Columns.Add("ItemName")
                .Columns.Add("PurchaseRate")
                .Columns.Add("PurchaseDate")
                .Columns.Add("SaleRate")
                .Columns.Add("SaleDate")
                .AcceptChanges()
            End With

            For intR As Integer = 0 To gvwItems.VisibleRowCount - 1
                If gvwItems.Selection.IsRowSelected(intR) = True Then

                    Dim drFill As DataRow = dtGrid.NewRow

                    drFill = gvwItems.GetDataRow(intR)
                    dtGrid.ImportRow(drFill)
                    dtGrid.AcceptChanges()
                End If
            Next


            If Not dtGrid Is Nothing Then
                If dtGrid.Rows.Count > 0 Then
                    Dim dtPurDate As String = ""
                    Dim dtSalDate As String = ""

                    dtPurDate = dtGrid.Compute("MAX(PurchaseDate)", "").ToString()
                    dtSalDate = dtGrid.Compute("MAX(SaleDate)", "").ToString
                    Dim str As String = ""

                    If (dtPurDate <> "" And dtSalDate <> "") Then
                        If (CDate(dtSalDate) < CDate(dtPurDate)) Then
                            hid_MaxDate.Value = Format(CDate(dtPurDate), "dd-MMM-yyyy")
                        Else
                            hid_MaxDate.Value = Format(CDate(dtSalDate), "dd-MMM-yyyy")
                        End If
                    ElseIf (dtPurDate = "" And dtSalDate <> "") Then
                        hid_MaxDate.Value = Format(CDate(dtSalDate), "dd-MMM-yyyy")

                    ElseIf (dtPurDate <> "" And dtSalDate = "") Then
                        hid_MaxDate.Value = Format(CDate(dtPurDate), "dd-MMM-yyyy")
                    ElseIf (dtPurDate = "" And dtSalDate = "") Then
                        hid_MaxDate.Value = dbac.fn_LocalDt(Session("offset"))
                    End If
                End If
            Else
                hid_MaxDate.Value = ""
            End If


            If (Trim(hid_MaxDate.Value) <> "" And Trim(txtreqdt.Text) <> "") Then
                If (CDate(txtreqdt.Text) <= CDate(hid_MaxDate.Value)) Then
                    lblMsg.InnerHtml = "Given Date should be Greater than Item Pricing Last Date " & hid_MaxDate.Value & "."
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.ItemPricing_Bulk, "", "", 1, lblMsg.InnerHtml)
                    uplErrormsg.Update()
                    Exit Sub
                End If
            End If


            If Not dtGrid Is Nothing Then

                If dtGrid.Rows.Count > 0 Then
                    Dim Dv As New DataView
                    Dim dNewSalPer As Double
                    Dv = dtGrid.DefaultView
                    STRDATA = ""

                    For i = 0 To Dv.Count - 1
                        If IsDBNull(Dv(i)("SaleRate")) Then
                            strretItem &= Dv(i)("PartNumber") & "^"
                        End If
                    Next

                    If (strretItem.Trim <> "") Then

                        Dim arrprop() As String

                        arrprop = strretItem.Split("^")

                        If (arrprop.Length > 1) Then

                            Dim notUpdItem As String
                            notUpdItem = "For Following Items Sale Rate should be greater than Zero " & "<br />"

                            For i = 0 To arrprop.Length - 1
                                notUpdItem &= arrprop(i) & "<br />"
                            Next
                            lblMsg.InnerHtml = notUpdItem
                            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.ItemPricing_Bulk, "", "", 1, notUpdItem.Replace("<br />", " "))
                            uplErrormsg.Update()
                            Exit Sub
                        End If
                    End If

                    For i = 0 To Dv.Count - 1
                        Dim dPurRate As Double = 0, dSalRate As Double = 0, dNewSalRate As Double = 0
                        dNewSalPer = CDbl(Trim(txtRate.Text) / 100)

                        If IsDBNull(Dv(i)("PurchaseRate")) Then
                            dPurRate = 0
                        Else
                            dPurRate = CDbl(Dv(i)("PurchaseRate"))
                        End If

                        If IsDBNull(Dv(i)("SaleRate")) Then
                            dSalRate = 0
                        Else
                            dSalRate = CDbl(Dv(i)("SaleRate"))
                        End If

                        If (dSalRate * dNewSalPer) <> 0 Then
                            dNewSalRate = dSalRate + (dSalRate * dNewSalPer)
                        End If

                        If dNewSalRate > CDbl(dPurRate) Then
                            STRDATA = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                            STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(i)("itemid"), 1)
                            STRDATA &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDate, txtreqdt.Text, 1)
                            STRDATA &= dbac.fn_concat("SaleRate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dNewSalRate, 1)
                            STRDATA &= dbac.fn_concat("Created_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)
                            ardata.Add(STRDATA)
                            arsql.Add("SP_00151_I_tmItemRates_Sale")
                        Else
                            strretItem &= Dv(i)("PartNumber") & "^"
                        End If

                    Next


                    If (strretItem.Trim <> "") Then

                        Dim arrprop() As String

                        arrprop = strretItem.Split("^")

                        If (arrprop.Length > 1) Then

                            Dim notUpdItem As String
                            notUpdItem = "For Following Items Sale Rate is LESS than Purchase Rate [After Rate%] " & "<br />"

                            For i = 0 To arrprop.Length - 1
                                notUpdItem &= arrprop(i) & "<br />"
                            Next
                            lblMsg.InnerHtml = notUpdItem
                            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.ItemPricing_Bulk, "", "", 1, notUpdItem.Replace("<br />", " "))
                            uplErrormsg.Update()
                            Exit Sub
                        End If

                        lblMsg.InnerText = strretItem
                        uplErrormsg.Update()
                        Exit Sub
                    End If

                    If (arsql.Count >= 1) Then
                        strret = dbac.fn_sp_Execute(arsql, ardata)
                        If (strret = "1") Then
                            'sb_SessClear()
                            lblMsg.InnerHtml = "Item Pricing Inserted successfully."
                        ElseIf (strret = "-1") Then
                            lblMsg.InnerHtml = "Error during Insertion."
                        Else
                            lblMsg.InnerHtml = strret
                        End If
                        uplErrormsg.Update()
                    End If

                    btnAdd.Style.Add("display", "none")
                    uplButtons.Update()
                Else
                    lblMsg.InnerHtml = "Item Details not Found / Tick the Checkbox"
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.ItemPricing_Bulk, "", "", 1, lblMsg.InnerHtml)
                    uplErrormsg.Update()
                End If

            Else
                lblMsg.InnerHtml = "Item Details not Found"
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.ItemPricing_Bulk, "", "", 1, lblMsg.InnerHtml)
                uplErrormsg.Update()
            End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try

    End Sub

    Protected Sub btnReset_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnReset.Click
        Try

            Dim gvPIndex As Integer
            Dim dtClear As New DataTable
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
            cbo_PropertyGroup.SelectedValue = "-1"

            For gvPIndex = 0 To GVProperties.Items.Count - 1
                Dim propertyvaluetxt As HiddenField = CType(GVProperties.Items(gvPIndex).FindControl("propertyvaluetxt"), HiddenField)
                Dim txt_Propertyusrctrl As Usr_Ctrl_SearchListVer2 = CType(GVProperties.Items(gvPIndex).FindControl("propertyvalue"), Usr_Ctrl_SearchListVer2)
                Dim txt_Propertyusrctrltxt As TextBox = CType(txt_Propertyusrctrl.FindControl("txtsearch"), TextBox)
                txt_Propertyusrctrltxt.Text = ""
                propertyvaluetxt.Value = ""
            Next


            If cbo_PropertyGroup.Items.Count = 2 Then
                cbo_PropertyGroup.SelectedIndex = 1
            Else
                cbo_PropertyGroup.SelectedItem.Value = "-1"
            End If
            GRID.cboPropertyGroup_SelectedIndexChanged(sender, e)


            If Not Session("Bulk_Itemlist") Is Nothing Then
                Session("Bulk_Itemlist") = Nothing
            End If

            txt_ItemCode.Text = ""
            txt_ItemName.Text = ""
            uplErrormsg.Update()

            If gvwItems.Columns.Count > 0 Then

                gvwItems.DataSource = dtClear
                gvwItems.DataBind()
                UpdatePanel2.Update()
            End If

            sb_ModuleDet()

            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()
            Dim arData As New ArrayList
            Dim strparam As String = ""

            'User Rights
            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
            'Default Value
            modRights.sb_aDefaultvalues(ArSQL, ArTblNm, ArParam, dbac.ModuleId)

            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            sb_Rights()

        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
End Class
