Imports System.Data
Imports DevExpress.Web

Partial Class Reports_RP_MasterFormulation_Register
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim ArSQL As ArrayList = New ArrayList()
    Dim ArParam As ArrayList = New ArrayList()
    Dim ArTblNm As ArrayList = New ArrayList()
    Dim dsRights As New DataSet
    Dim ClearValue = 0

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
            If Not Page.IsPostBack Then
                sb_ModuleDet()
                modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
                dsRights = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
                sb_Rights()
                If Not Session("FinYear") Is Nothing Then
                    hidFinStartDate.Value = Format(DateSerial(Session("FinYear"), 4, 1), "dd-MMM-yyyy")
                    hidFinEndDate.Value = Format(DateSerial(Session("FinYear") + 1, 3, 31), "dd-MMM-yyyy")
                    hidCurrDt.Value = dbac.fn_LocalDt(Session("timeoffset"))
                    txtDateFrom.Value = hidFinStartDate.Value
                    SetDefaultDate()
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    Sub sb_ModuleDet()
        Try
            dbac.ModuleId = ModuleRights.ModuleEnumtype.MasterFormulationReport
            Dim strpath As String = Request.CurrentExecutionFilePath.ToString
            dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Sub sb_Rights()
        Try
            If (dsRights.Tables("ModulesUserRights").Rows.Count > 0) Then
                dbac.ModuleName = dsRights.Tables("ModulesUserRights").Rows(0)("Name")
                Me.Title = dsRights.Tables("ModulesUserRights").Rows(0)("PageTitle")
            End If
            If (Session("isSupervisor") = False) Then
                If (dsRights.Tables("ModulesUserRights1").Rows.Count = 0 And dsRights.Tables("ModulesUserRights2").Rows.Count = 0) Then
                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                End If
            End If
            'Dim strRights As String = dbac.fn_Get2DTString(dsRights.Tables("ModulesUserRights"), dsRights.Tables("ModulesUserRights1"), dsRights.Tables("ModulesUserRights2"), Session("isSupervisor"))
            'Dim arRights = strRights.Split("_")
            'If arRights(4) = "N" Then
            '    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            'End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Public Sub SetDefaultDate()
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
    Protected Sub btn_export_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_export.Click
        Try
            If cboEMode.SelectedValue = 0 Then
                gv_MasterFormulation.SettingsDetail.ExportMode = DevExpress.Web.GridViewDetailExportMode.None
            ElseIf cboEMode.SelectedValue = 1 Then
                gv_MasterFormulation.SettingsDetail.ExportMode = DevExpress.Web.GridViewDetailExportMode.All
            End If

            If cboExport.SelectedItem.Value = "1" Then
                gvExp_MasterFormulation.WriteCsvToResponse()
            ElseIf cboExport.SelectedItem.Value = "2" Then
                gvExp_MasterFormulation.Landscape = True
                gvExp_MasterFormulation.WritePdfToResponse()
            ElseIf cboExport.SelectedItem.Value = "3" Then
                gvExp_MasterFormulation.WriteXlsToResponse()
            ElseIf cboExport.SelectedItem.Value = "4" Then
                gvExp_MasterFormulation.BottomMargin = 30
                gvExp_MasterFormulation.Landscape = True
                gvExp_MasterFormulation.WriteRtfToResponse()
            End If
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Try
            ClearValue = 1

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

            txt_ItemCode.Text = ""
            txt_ItemName.Text = ""

            sb_load()

            sb_clear()

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            gv_MasterFormulation.DetailRows.CollapseAllRows()
            gv_MasterFormulation.FilterEnabled = False
            gv_MasterFormulation.FilterExpression = ""
            gv_MasterFormulation.PageIndex = 0
            sb_load()
            gv_MasterFormulation.DataBind()

            For Each column As GridViewColumn In gv_MasterFormulation.Columns
                Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
                If col IsNot Nothing Then
                    For inti As Integer = 0 To gv_MasterFormulation.VisibleRowCount - 1
                        Dim value As Object = gv_MasterFormulation.GetRowValues(inti, col.FieldName)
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

        Catch ex As Exception

        End Try
    End Sub
    Protected Sub sb_load()
        Try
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
                    strPropSQL &= "  mIP.property" & lbl_Propertyid.InnerText & " = '" & propertyvaluetxt.Value & "' "
                End If
            Next

            Dim strTemp As String = ""

            If Not cbo_PropertyGroup.SelectedItem Is Nothing Then
                If cbo_PropertyGroup.SelectedItem.Text <> "Select" Then
                    strTemp = cbo_PropertyGroup.SelectedItem.Text
                End If
            End If

            SqlDS_MasterFormulation.SelectParameters("DateFrom").DefaultValue = IIf(txtDateFrom.Value = "", "", txtDateFrom.Value)
            If ClearValue = 1 Then
                SqlDS_MasterFormulation.SelectParameters("DateTo").DefaultValue = "01-01-1990"
            Else
                SqlDS_MasterFormulation.SelectParameters("DateTo").DefaultValue = IIf(txtDateTo.Value = "", "", txtDateTo.Value)
            End If

            SqlDS_MasterFormulation.SelectParameters("ItemName").DefaultValue = txt_ItemName.Text
            SqlDS_MasterFormulation.SelectParameters("ItemCode").DefaultValue = txt_ItemCode.Text
            SqlDS_MasterFormulation.SelectParameters("PropertyGroup").DefaultValue = strTemp
            SqlDS_MasterFormulation.SelectParameters("strWHProp").DefaultValue = strPropSQL
        Catch ex As Exception

        End Try
    End Sub
    Protected Sub sb_clear()
        Try
            txtDateFrom.Value = hidFinStartDate.Value
            txtDateTo.Value = hidDefaultEndDate.Value
            gv_MasterFormulation.DetailRows.CollapseAllRows()
            gv_MasterFormulation.FilterEnabled = False
            gv_MasterFormulation.FilterExpression = ""
            cboEMode.SelectedValue = 0
            cboExport.SelectedValue = -1
        Catch ex As Exception

        End Try
    End Sub
    Protected Sub Sb_MasterFormuItem(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim DesignID As Integer
        Try
            Dim gvwMasterFormulation As DevExpress.Web.ASPxGridView
            gvwMasterFormulation = CType(sender, DevExpress.Web.ASPxGridView)
            DesignID = gvwMasterFormulation.GetMasterRowKeyValue
            SqlDS_MasterFormuItem.SelectParameters("DesignID").DefaultValue = DesignID
        Catch ex As Exception

        End Try
    End Sub
    Protected Sub Sb_MasterFormuStage(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim DesignID As Integer
        Try
            Dim gvwItemMaster As DevExpress.Web.ASPxGridView
            gvwItemMaster = CType(sender, DevExpress.Web.ASPxGridView)
            DesignID = gvwItemMaster.GetMasterRowKeyValue
            SqlDS_MasterFormuStage.SelectParameters("DesignID").DefaultValue = DesignID
        Catch ex As Exception

        End Try
    End Sub
    Protected Sub Sb_MasterFormuRawMaterial(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim DesignID As Integer
        Try
            Dim gvwRawMaster As DevExpress.Web.ASPxGridView
            gvwRawMaster = CType(sender, DevExpress.Web.ASPxGridView)
            DesignID = gvwRawMaster.GetMasterRowKeyValue
            SqlDS_MasterFormuRawMatrl.SelectParameters("DesignID").DefaultValue = DesignID
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub gv_MasterFormulation_CustomColumnDisplayText(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewColumnDisplayTextEventArgs) Handles gv_MasterFormulation.CustomColumnDisplayText
        Try
            If e.Column.Caption = "S.No" Then
                e.DisplayText = e.VisibleRowIndex.ToString + 1
            End If
        Catch ex As Exception

        End Try
    End Sub
End Class
