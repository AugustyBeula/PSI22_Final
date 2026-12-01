Imports System
Imports DevExpress.Web
Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports DBAccess.DBAccess

Partial Class Reports_RP_WorkOrderStatusReport
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim ds As New DataSet
    Dim dsWO As New DataSet
    Dim modRights As New ModuleRights

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Session("empid") Is Nothing Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            sb_ModuleDet()

            Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDtFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDtFrom',ifFormat:'dd-M-y',button:'btnDtFrom',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDtTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDtTo',ifFormat:'dd-M-y',button:'btnDtTo',singleClick:false});</SCRIPT>")
            
            If Page.IsPostBack Then
                sb_DiplayReport()
                Exit Sub
            End If

            hidCurrDt.Value = dbac.fn_LocalDt(Session("timeoffset"))

            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()
            Dim strparam As String = ""
            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))

            If Not IsPostBack Then
                If Not Session("FinYear") Is Nothing Then
                    hidFinStartDate.Value = Format(DateSerial(Session("FinYear"), 4, 1), "dd-MMM-yyyy")
                    hidFinEndDate.Value = Format(DateSerial(Session("FinYear") + 1, 3, 31), "dd-MMM-yyyy")
                    txtDtFrom.Text = Format(DateSerial(Session("FinYear"), 4, 1), "dd-MMM-yyyy")
                End If
                SetDefaultDate()

                ArSQL.Add("USP_00052_S_Branches")
                ArTblNm.Add("Branches")
                ArParam.Add(strparam)

                strparam = dbac.fn_concat("ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("empid"), 0)
                ArSQL.Add("USP_00053_S_ExeBranch")
                ArTblNm.Add("ExeBranches")
                ArParam.Add(strparam)
            End If

            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            Session("DS_WO") = ds
            If Not ds Is Nothing Then
                sb_Rights()
                If Not IsPostBack Then
                    If ds.Tables("Branches").Rows.Count > 0 Then
                        dbac.sb_SelectInAssign_SI(cboBranch, "Name", "BranchID", ds.Tables("Branches"))
                        cboBranch.Items(0).Text = "ALL"
                    End If
                    sb_Assignvalues()
                    gvwWorkOrderReg.ClientVisible = False
                    btnSCW.ClientVisible = False
                End If
                If (Session("isSupervisor") = False) Then
                    If ds.Tables("ExeBranches").Rows.Count > 0 Then
                        If Not IsDBNull(ds.Tables("ExeBranches").Rows(0)("Name")) Then
                            dbac.sb_SelectIn_AddList(cboBranch, ds.Tables("ExeBranches").Rows(0)("Name"), ds.Tables("ExeBranches").Rows(0)("BranchID"))
                            cboBranch.Enabled = False
                        End If
                    End If
                End If
            End If
            sb_DiplayReport()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.WORKORDERSTATUS
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString()
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub
    Private Sub sb_Rights()
        Try
            If ds.Tables("ModulesUserRights").Rows.Count > 0 Then
                dbac.ModuleName = ds.Tables("ModulesUserRights").Rows(0)("Name")
                Me.Title = ds.Tables("ModulesUserRights").Rows(0)("PageTitle")
            End If
            If Session("isSupervisor") = False Then
                If ds.Tables("ModulesUserRights1").Rows.Count = 0 And ds.Tables("ModulesUserRights2").Rows.Count = 0 Then
                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                End If
            End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub SetDefaultDate()
        Dim dtTodayDate As Date
        dtTodayDate = dbac.fn_LocalDt(Session("offset"))

        If dtTodayDate >= hidFinStartDate.Value And dtTodayDate <= hidFinEndDate.Value Then
            txtDtTo.Text = Format(dtTodayDate, "dd-MMM-yyyy")
            hidDefaultEndDate.Value = Format(dtTodayDate, "dd-MMM-yyyy")
        Else
            txtDtTo.Text = hidFinEndDate.Value
            hidDefaultEndDate.Value = hidFinEndDate.Value
        End If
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

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            gvwWorkOrderReg.ClientVisible = True
            btnSCW.ClientVisible = True

            sb_FillDataSet()
            sb_DiplayReport()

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

            For Each column As GridViewColumn In gvwWorkOrderReg.Columns
                Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
                If col IsNot Nothing Then
                    For inti As Integer = 0 To gvwWorkOrderReg.VisibleRowCount - 1
                        Dim value As Object = gvwWorkOrderReg.GetRowValues(inti, col.FieldName)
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
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Private Sub sb_FillDataSet()
        Try
            Dim strSQL As String
            Dim arSQL As New ArrayList
            Dim arData As New ArrayList
            Dim arTblName As New ArrayList
            strSQL = "RP_00186_S_WorkOrderRegisterDetail"

            Dim strparam As String = ""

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
            Session("DS_WORegister") = Nothing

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

            strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
            strparam &= dbac.fn_concat("WoDateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtDtFrom.Text, 1)
            strparam &= dbac.fn_concat("WoDateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtDtTo.Text, 1)
            strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(cboBranch.SelectedItem.Value = -1, DBNull.Value.ToString(), cboBranch.SelectedItem.Value), 1)
            'strparam &= dbac.fn_concat("WoStatus", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, IIf(cboWoStatus.SelectedItem.Value = -1, DBNull.Value.ToString(), cboWoStatus.SelectedItem.Value), 0)
            strparam &= dbac.fn_concat("WoStatus", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboWoStatus.SelectedItem.Value, 0)
            arSQL.Add(strSQL)
            arData.Add(strparam)
            arTblName.Add("WORegister")
            dsWO = dbac.fn_sp_DataSetTblNm("RP_00186_S_WorkOrderRegisterDetail", strparam, "WORegister")
            'dsWO = dbac.fn_sp_DataSetTblNm(arSQL, arData, arTblName)
            If Not dsWO Is Nothing Then
                Session("DS_WORegister") = dsWO
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Private Sub sb_DiplayReport()
        Try
            If Not Session("DS_WORegister") Is Nothing Then
                dsWO = CType(Session("DS_WORegister"), DataSet)
                If Not dsWO Is Nothing Then
                    If dsWO.Tables.Count > 0 Then
                        gvwWorkOrderReg.DataSource = dsWO.Tables("WORegister")
                        gvwWorkOrderReg.DataBind()
                    End If
                End If
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub gvwWorkOrderReg_CustomColumnDisplayText(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewColumnDisplayTextEventArgs) Handles gvwWorkOrderReg.CustomColumnDisplayText
        Try
            If e.Column.Caption = "S.NO" Then
                e.DisplayText = e.VisibleRowIndex.ToString() + 1
            End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub CtrlClear(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidClear.ValueChanged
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

            txt_ItemCode.Text = ""
            txt_ItemName.Text = ""

            If gvwWorkOrderReg.GroupCount <> 0 Then
                gvwWorkOrderReg.GetGroupedColumns(0).UnGroup()
            End If

            For i = 0 To gvwWorkOrderReg.Columns.Count - 1
                gvwWorkOrderReg.Columns(i).Visible = True
                gvwWorkOrderReg.Columns(i).VisibleIndex = i
            Next

            If Not Session("DS_WORegister") Is Nothing Then
                Dim dsClear As New DataSet
                Dim dtClear As New DataTable
                dsClear = CType(Session("DS_WORegister"), DataSet)
                dsClear.Tables(0).Rows.Clear()
                dsClear.Tables(0).AcceptChanges()
                gvwWorkOrderReg.DataSource = dsClear.Tables(0)
                gvwWorkOrderReg.DataBind()
            End If

            If (Session("isSupervisor") = False) Then
                If Not Session("DS_WO") Is Nothing Then
                    ds = CType(Session("DS_WO"), DataSet)
                    If Not ds Is Nothing Then
                        If ds.Tables.Count > 0 Then
                            If ds.Tables("ExeBranches").Rows.Count > 0 Then
                                If Not IsDBNull(ds.Tables("ExeBranches").Rows(0)("Name")) Then
                                    dbac.sb_SelectIn_AddList(cboBranch, ds.Tables("ExeBranches").Rows(0)("Name"), ds.Tables("ExeBranches").Rows(0)("BranchID"))
                                    cboBranch.Enabled = False
                                End If
                            End If
                        End If
                    End If
                End If
            Else
                cboBranch.SelectedIndex = 0
            End If
            uplBranch.Update()

            lblerrmsg.Text = ""
            gvwWorkOrderReg.ClientVisible = False
            btnSCW.ClientVisible = False

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

   
End Class
