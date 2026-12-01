Imports System.Data.SqlClient
Imports System.Data
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Partial Class Reports_RP_PriceList
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim DS_Pricelist As New DS_PriceList
    Dim modRights As New ModuleRights
    Dim dsUR As DataSet
    Dim ds As New DataSet
    Dim strdatime As String
    Dim strfinyear As String
    Dim strparam As String = ""
    Dim arSQL As New ArrayList
    Dim arStrParam As New ArrayList
    Dim arTableName As New ArrayList
    Dim rpPRDate As String
    Dim strBranch As String
    Dim alstrSQL As String
    Dim ReportFileName As String
    Dim crReportDocument As ReportDocument
    Shared strBranchID As Integer
    Dim rpPRProPGroup As String
    Dim rpPRProPGroup1 As String
    Dim prItemName As String
    Dim prItemCode As String
    Dim prBranch As String
    Dim strCriterias As String = ""

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        strdatime = dbac.fn_LocalDt(Session("offset"))
        strfinyear = Session("Finyear")
        hidCurrDt.Value = strdatime
        Me.ClientScript.RegisterStartupScript(Me.GetType(), "test", "<script language='javascript'>RequestHandlerload();</script>")
        Me.ClientScript.RegisterStartupScript(Me.GetType(), "PODate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btnDate',singleClick:false});</SCRIPT>")
        Me.lblErrMsg.Text = ""
        sb_ModuleDet()
        sb_Rights()
        If (Session("isSupervisor") = False) Then
            CRVPriceList.HasPrintButton = False
            CRVPriceList.HasExportButton = False
        End If

        If Not Page.IsPostBack Then
            txtDateFrom.Value = hidCurrDt.Value
            db_LoadDropDown()
        Else
            sb_SetParamValues()
            sb_FillDataSets()
            sb_LoadReport()
        End If
    End Sub
    Public Sub sb_ModuleDet()
        Try
            dbac.ModuleId = ModuleRights.ModuleEnumtype.RP_PriceList
            Dim strPath As String = Request.CurrentExecutionFilePath.ToString
            dbac.ModuleURL = strPath.Substring(strPath.LastIndexOf("/"))
            Dim ArSql As New ArrayList()
            Dim ArParam As New ArrayList()
            Dim ArTblNm As New ArrayList()
            modRights.sb_RightsProc(ArSql, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
            dsUR = dbac.fn_sp_DataSetTblNm(ArSql, ArParam, ArTblNm)
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try

    End Sub
    Public Sub sb_Rights()
        Try
            If (dsUR.Tables("ModulesUserRights").Rows.Count > 0) Then
                dbac.ModuleName = dsUR.Tables("ModulesUserRights").Rows(0)("Name")
                Me.Title = dsUR.Tables("ModulesUserRights").Rows(0)("PageTitle")
            End If
            If (Session("isSupervisor") = False) Then
                If (dsUR.Tables("ModulesUserRights1").Rows.Count = 0 And dsUR.Tables("ModulesUserRights2").Rows.Count = 0) Then
                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                End If
                If (dsUR.Tables("ModulesUserRights1").Rows.Count = 0 And dsUR.Tables("ModulesUserRights2").Rows.Count > 0) Then
                    If (dsUR.Tables("ModulesUserRights2").Rows(0)("Report") = 0) Then
                        Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                    End If
                End If

                If (dsUR.Tables("ModulesUserRights2").Rows.Count = 0 And dsUR.Tables("ModulesUserRights1").Rows.Count > 0) Then
                    If (dsUR.Tables("ModulesUserRights1").Rows(0)("Report") = 0) Then
                        Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                    End If
                End If
            End If

        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Public Sub db_LoadDropDown()
        strparam = dbac.fn_concat("ID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "0", 0)
        arSQL.Add("SP_00052_S_Branches")
        arStrParam.Add(strparam)
        arTableName.Add("Branches")

        ds = dbac.fn_sp_DataSetTblNm(arSQL, arStrParam, arTableName)
        If Not ds Is Nothing Then
            dbac.sb_SelectInAssign_SI(cboBranch, "Name", "BranchID", ds.Tables("Branches"))
            cboBranch.Items(0).Text = "All"
        End If

    End Sub
    Public Sub sb_SetParamValues()
     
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

        strCriterias = ""
        For gvPIndex = 0 To GVProperties.Items.Count - 1
            Dim propertyvaluetxt As HiddenField = CType(GVProperties.Items(gvPIndex).FindControl("propertyvaluetxt"), HiddenField)
            Dim lbl_Propertyid As HtmlGenericControl = CType(GVProperties.Items(gvPIndex).FindControl("lblpropertyid"), HtmlGenericControl)
            Dim lbl_name As HtmlGenericControl = CType(GVProperties.Items(gvPIndex).FindControl("lblname"), HtmlGenericControl)

            If (propertyvaluetxt.Value.Trim <> "") Then
                strCriterias &= lbl_name.InnerText & " : " & propertyvaluetxt.Value & "' " & "   "
            End If
        Next

        If IsDate(Me.txtDateFrom.Value) Then
            rpPRDate = CStr(Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy"))
        Else
            rpPRDate = ""
        End If
        Dim cbo_PropertyGroup As DropDownList
        cbo_PropertyGroup = CType(Me.GRID.FindControl("cboPropertyGroup"), DropDownList)

        If Not cbo_PropertyGroup.SelectedItem Is Nothing Then
            rpPRProPGroup = ""
            rpPRProPGroup1 = ""
            If cbo_PropertyGroup.SelectedItem.Text <> "Select" Then
                rpPRProPGroup = cbo_PropertyGroup.SelectedValue
                rpPRProPGroup1 = cbo_PropertyGroup.SelectedItem.Text
            Else
                rpPRProPGroup &= "All"
                rpPRProPGroup1 &= "All"
            End If
        Else
            rpPRProPGroup &= "All"
            rpPRProPGroup1 &= "All"
        End If
        If txt_ItemName.Text <> "" Then
            prItemName = txt_ItemName.Text
        Else
            prItemName = "All"
        End If
        If txt_ItemCode.Text <> "" Then
            prItemCode = txt_ItemCode.Text
        Else
            prItemCode = "All"
        End If
        If cboBranch.SelectedIndex = 0 Then
            prBranch = "All"
        Else
            prBranch = cboBranch.SelectedItem.Text
        End If

    End Sub
    Private Sub sb_FillDataSets()
        Try
            alstrSQL = "RP_10406_S_PriceList"
            strparam = ""
            Dim txt_Propertyusrctrl As Usr_Ctrl_SearchListVer2
            Dim txt_Propertyusrctrltxt As TextBox
            Dim txt_PartNumber As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlPartNumber"), Usr_Ctrl_SearchListVer2)
            Dim txt_ItemCode As TextBox = CType(txt_PartNumber.FindControl("txtsearch"), TextBox)
            Dim txt_Item As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlItemName"), Usr_Ctrl_SearchListVer2)
            Dim txt_ItemName As TextBox = CType(txt_Item.FindControl("txtsearch"), TextBox)
            Dim strPropSQL As String = ""
            Dim cbo_PropertyGroup As New DropDownList
            Dim gvPIndex As Integer
            Dim GVProperties As DataList

            GVProperties = CType(Me.GRID.FindControl("GVProperties"), DataList)
            cbo_PropertyGroup = CType(Me.GRID.FindControl("cboPropertyGroup"), DropDownList)

            If cboBranch.SelectedIndex = 0 Then
                strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
            Else
                strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboBranch.SelectedItem.Value, 1)
            End If
            'strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, , 1)
            strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtDateFrom.Value, 1)

            If txt_ItemName.Text <> "" Then
                strparam &= dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txt_ItemName.Text, 1)
            Else
                strparam &= dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            End If

            If txt_ItemCode.Text <> "" Then
                strparam &= dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txt_ItemCode.Text, 1)
            Else
                strparam &= dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            End If

            If Not cbo_PropertyGroup.SelectedItem Is Nothing Then
                If cbo_PropertyGroup.SelectedItem.Text <> "Select" Then
                    strparam &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, cbo_PropertyGroup.SelectedItem.Text, 1)
                Else
                    strparam &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                End If
            Else
                strparam &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            End If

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

            If strPropSQL.Trim <> "" Then
                strparam &= dbac.fn_concat("strWHProp", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strPropSQL, 0)
            Else
                strparam &= dbac.fn_concat("strWHProp", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 0)
            End If
            DS_Pricelist.Clear()
            dbac.fn_ReportDataSet(alstrSQL, strparam, DS_Pricelist, "DT_Pricelist")
            Session("Pricelist") = DS_Pricelist.Tables("DT_Pricelist")
        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            Me.sb_SetParamValues()
            sb_FillDataSets()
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
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Private Sub sb_LoadReport()
        Try

            crReportDocument = New ReportDocument
            ReportFileName = Server.MapPath(".") & "\rptPriceList.rpt"
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(Session("Pricelist"))
            crReportDocument.SetParameterValue("rpPRDate", rpPRDate)
            crReportDocument.SetParameterValue("rpPRProPGroup", rpPRProPGroup)
            crReportDocument.SetParameterValue("rpPRProPGroup1", rpPRProPGroup1)
            crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
            crReportDocument.SetParameterValue("rpItemName", prItemName)
            crReportDocument.SetParameterValue("rpItemCode", prItemCode)
            crReportDocument.SetParameterValue("rpBranch", prBranch)
            crReportDocument.SetParameterValue("rpCriteria", strCriterias)
            CRVPriceList.Visible = True
            Me.CRVPriceList.DataBind()
            Me.CRVPriceList.ReportSource = crReportDocument
            'CRVPriceList.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
            'CRVPriceList.SeparatePages = False
        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try
    End Sub

    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        Try
            crReportDocument.Close()
            crReportDocument.Dispose()
            Me.CRVPriceList = Nothing
            GC.Collect()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Me.txtDateFrom.Value = hidCurrDt.Value
        DS_Pricelist.Clear()
        cboBranch.SelectedValue = -1
        Session("Pricelist").clear()
        Dim gvPIndex As Integer
        Dim GVProperties As DataList
        Dim txt_PartNumber As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlPartNumber"), Usr_Ctrl_SearchListVer2)
        Dim txt_ItemCode As TextBox = CType(txt_PartNumber.FindControl("txtsearch"), TextBox)
        Dim txt_Item As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlItemName"), Usr_Ctrl_SearchListVer2)
        Dim txt_ItemName As TextBox = CType(txt_Item.FindControl("txtsearch"), TextBox)
        Dim cbo_PropertyGroup As DropDownList
        txt_ItemCode.Text = ""
        txt_ItemName.Text = ""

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
        CRVPriceList.Visible = False
    End Sub

End Class
