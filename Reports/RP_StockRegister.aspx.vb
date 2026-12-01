Imports System.Data.SqlClient
Imports CrystalDecisions.CrystalReports.Engine
Imports System.Data
Imports System.Data.OleDb
Imports DBAccess.DBAccess

Partial Class Reports_RP_StockRegister
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim strSQL As String
    Dim ostrdateTime As String
    Dim DSOP As New DSStockRegister
    Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument()
    Dim strItemName As String
    Dim strPGroup As String
    Dim strPartNo As String
    Dim strBranch As String
    Dim strStockPoint As String
    Dim dsUR As New DataSet
    Dim modRights As New ModuleRights


    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If Not IsPostBack Then
            'Fresh open of the page - drop any report left in Session from an earlier visit
            If Session("SRG_Report") IsNot Nothing Then
                CType(Session("SRG_Report"), ReportDocument).Close()
                CType(Session("SRG_Report"), ReportDocument).Dispose()
            End If
            Session("SRG_Report") = Nothing
        ElseIf Session("SRG_Report") IsNot Nothing Then
            'Re-attach the same report kept in Session so the viewer keeps its current page while paging
            StockRegister.ReportSource = Session("SRG_Report")
        End If
    End Sub

    'Date / DateTime parameters must get a real Date value, otherwise Crystal re-prompts ("Enter Values") on paging
    Private Sub SetParamValue(ByVal strName As String, ByVal oValue As Object)
        Dim kind As CrystalDecisions.Shared.ParameterValueKind = crReportDocument.DataDefinition.ParameterFields(strName).ParameterValueKind
        If (kind = CrystalDecisions.Shared.ParameterValueKind.DateParameter Or kind = CrystalDecisions.Shared.ParameterValueKind.DateTimeParameter) AndAlso IsDate(oValue) Then
            crReportDocument.SetParameterValue(strName, CDate(oValue))
        Else
            crReportDocument.SetParameterValue(strName, oValue)
        End If
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If

            Dim hid_PartNumber As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlPartNumber"), HiddenField)
            Dim hid_ItemId As HiddenField = CType(Me.GRID.FindControl("hidItemID"), HiddenField)

            If hid_PartNumber.Value = "" Then
                hid_ItemId.Value = ""
            End If

            'Me.RegisterStartupScript("test", "<script language='javascript'>RequestHandlerload();</script>")
            Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDtFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDtFrom',ifFormat:'dd-M-y',button:'btnDtFrom',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDtTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDtTo',ifFormat:'dd-M-y',button:'btnDtTo',singleClick:false});</SCRIPT>")

            Page.Title = "Stock Register Report"
            lblTitle.Text = "Stock Register Report"
            lblerrmsg.Text = ""

            'cboBranch.Attributes.Add("onchange", "return fnbranch();")
            'Me.btnSearch.Attributes.Add("OnClick", "return fnStockStatementDtValidate();")

            DSOP = New DSStockRegister
            ostrdateTime = dbac.fn_LocalDt(Session("offset"))
            If Not Page.IsPostBack Then
                sb_ModuleDet()
                sb_Rights()

                Call db_loaddropdown()
                Call EnableControls()
                cboBranch.SelectedValue = Session("branchid")
                db_LoadStockPoints()
                optConsolidated.Checked = True
                SetDefaultDate()
            Else
                'Report is re-attached in Page_Init - do not re-query / rebuild here (rebuilding reset paging to page 1)
                'FillDataSet()
                'sb_LoadReport()
                sb_Assignvalues()
            End If

            EnableControls()

            If optPartNumber.Checked = False And optName.Checked = False Then
                optPartNumber.Checked = True
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Private Sub sb_LoadReport()
        Try
            Dim strCriterias As String = ""
            Dim strTitle As String = ""
            Dim strTable As String

            Dim GVProperties As DataList
            Dim txtpropval As TextBox
            Dim intBranchID As Integer = 0
            Dim intStockPointID As Integer = 0

            'Dim txt_ItemCode As TextBox
            'Dim txt_ItemName As TextBox

            Dim txt_PartNumber As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlPartNumber"), Usr_Ctrl_SearchListVer2)
            Dim txt_ItemCode As TextBox = CType(txt_PartNumber.FindControl("txtsearch"), TextBox)
            Dim txt_Item As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlItemName"), Usr_Ctrl_SearchListVer2)
            Dim txt_ItemName As TextBox = CType(txt_Item.FindControl("txtsearch"), TextBox)

            Dim cbo_PropertyGroup As DropDownList
            Dim strPropSQL As String = ""
            Dim gvPIndex As Integer
            Dim ReportFileName As String

            If cboBranch.SelectedItem.Text <> "" Then
                strCriterias &= "; Branch: " & cboBranch.SelectedItem.Text
                strBranch = cboBranch.SelectedItem.Text
                If cboBranch.SelectedItem.Value = "-1" Then
                    If optConsolidated.Checked = True Then
                        strCriterias &= " - Consolidated "
                    Else
                        strCriterias &= " - Detailed "
                    End If
                End If
            Else
                strBranch = "All"
            End If
            strStockPoint = ""
            If Not cboStockPoint.SelectedItem Is Nothing Then
                If cboStockPoint.Text <> "" Then
                    strCriterias &= "; StockPoint: " & cboStockPoint.SelectedItem.Text
                    strStockPoint = cboStockPoint.SelectedItem.Text
                Else
                    strStockPoint = "All"
                End If
                If optConsolidated.Checked = True Then
                    strCriterias &= " - Consolidated "
                Else
                    strCriterias &= " - Detailed "
                End If
            Else
                strStockPoint = "All"
            End If

            strCriterias &= "; Between " & txtDtFrom.Value
            strCriterias &= " And " & txtDtTo.Value

            GVProperties = CType(Me.GRID.FindControl("GVProperties"), DataList)
            'txt_ItemCode = CType(Me.GRID.FindControl("txtCode"), TextBox)
            'txt_ItemName = CType(Me.GRID.FindControl("txtName"), TextBox)
            cbo_PropertyGroup = CType(Me.GRID.FindControl("cboPropertyGroup"), DropDownList)

            If txt_ItemCode.Text <> "" Then
                strCriterias = strCriterias & "; Part Number: " & txt_ItemCode.Text
                strPartNo = txt_ItemCode.Text
            Else
                strPartNo = "All"
            End If

            If txt_ItemName.Text <> "" Then
                strCriterias = strCriterias & "; Item Name: " & txt_ItemName.Text
                strItemName = txt_ItemName.Text
            Else
                strItemName = "All"
            End If

            If Not cbo_PropertyGroup.SelectedItem Is Nothing Then
                If cbo_PropertyGroup.SelectedItem.Text <> "Select" Then
                    strCriterias = strCriterias & "; Property Group: " & cbo_PropertyGroup.SelectedItem.Text
                    strPGroup = cbo_PropertyGroup.SelectedItem.Text
                Else
                    strPGroup = "All"
                End If
            Else
                strPGroup = "All"
            End If
            strCriterias = ""

            'For gvPIndex = 0 To GVProperties.Items.Count - 1
            '    txtpropval = GVProperties.Items(gvPIndex).FindControl("propertyvalue")

            '    Dim lbl_Propertyid As HtmlGenericControl = CType(GVProperties.Items(gvPIndex).FindControl("lblpropertyid"), HtmlGenericControl)
            '    Dim lbl_name As HtmlGenericControl = CType(GVProperties.Items(gvPIndex).FindControl("lblname"), HtmlGenericControl)

            '    If (txtpropval.Text.Trim <> "") Then
            '        strCriterias &= "; " & lbl_name.InnerText & " : " & txtpropval.Text & "%' "
            '    End If
            'Next

            For gvPIndex = 0 To GVProperties.Items.Count - 1
                Dim propertyvaluetxt As HiddenField = CType(GVProperties.Items(gvPIndex).FindControl("propertyvaluetxt"), HiddenField)
                Dim lbl_Propertyid As HtmlGenericControl = CType(GVProperties.Items(gvPIndex).FindControl("lblpropertyid"), HtmlGenericControl)
                Dim lbl_name As HtmlGenericControl = CType(GVProperties.Items(gvPIndex).FindControl("lblname"), HtmlGenericControl)

                If (propertyvaluetxt.Value.Trim <> "") Then
                    strCriterias &= "; " & lbl_name.InnerText & " : " & propertyvaluetxt.Value & "' "
                End If
            Next

            strCriterias = Mid(strCriterias, 3)

            ReportFileName = ""

            'If cboBranch.SelectedItem.Value = "-1" Then
            '    strTable = "StockRegBRConsolidated"
            '    If optConsolidated.Checked = True Then
            '        ReportFileName = Server.MapPath(".") & "\StockRegBRConsolidated.rpt"
            '    Else
            '        ReportFileName = Server.MapPath(".") & "\StockRegBRDetailed.rpt"
            '    End If
            'Else
            '    strTable = "StockRegister"
            '    ReportFileName = Server.MapPath(".") & "\StockReg.rpt"
            'End If

            If optConsolidated.Checked = True Then
                ReportFileName = Server.MapPath(".") & "\StockRegBRConsolidated.rpt"
            Else
                ReportFileName = Server.MapPath(".") & "\StockReg.rpt"
            End If

            ''strdatime = Now.Date
            'Session("companynm") = "MEHALA SALES CORPORATION"

            If optDetailed.Checked = True Then
                strTable = "StockRegister"
            Else
                strTable = "StockRegConsolidated"
            End If

            crReportDocument = New ReportDocument
            crReportDocument.Load(ReportFileName)
            DSOP = Session("dsOpStock")
            crReportDocument.SetDataSource(DSOP.Tables(strTable))
            crReportDocument.SetParameterValue("CompName", Session("companynm"))
            crReportDocument.SetParameterValue("RepCriterias", strCriterias)
            SetParamValue("RepDateTime", ostrdateTime)
            strTitle = "Stock Register Report"
            crReportDocument.SetParameterValue("RepTitle", strTitle)
            crReportDocument.SetParameterValue("RepItemCode", strPartNo)
            crReportDocument.SetParameterValue("RepItemName", strItemName)
            crReportDocument.SetParameterValue("RepPGroup", strPGroup)
            crReportDocument.SetParameterValue("RepBranch", strBranch)
            crReportDocument.SetParameterValue("RepStockpoint", strStockPoint)
            SetParamValue("RepFromDate", txtDtFrom.Value)
            SetParamValue("RepToDate", txtDtTo.Value)
            crReportDocument.SetParameterValue("RepQty", cboQty.SelectedItem.Text)
            crReportDocument.SetParameterValue("RepIsActive", cboIsActive.SelectedItem.Text)

            If Not cboBranch.SelectedValue Is Nothing Then
                If cboBranch.SelectedValue <> "-1" Then
                    intBranchID = cboBranch.SelectedValue
                End If
            End If

            If Not cboStockPoint.SelectedValue Is Nothing Then
                If cboStockPoint.SelectedValue <> "-1" And IsNumeric(cboStockPoint.SelectedValue) Then
                    intStockPointID = cboStockPoint.SelectedValue
                End If
            End If

            crReportDocument.SetParameterValue("RepBranchID", intBranchID)
            crReportDocument.SetParameterValue("RepStockpointID", intStockPointID)

            If optName.Checked = True Then
                crReportDocument.DataDefinition.FormulaFields("SortField").Text = "{StockRegister.Item}"
            Else
                crReportDocument.DataDefinition.FormulaFields("SortField").Text = "{StockRegister.ItemCode}"
            End If

            StockRegister.ReportSource = crReportDocument
            StockRegister.DataBind()
            'Keep this report in Session for paging; close the previous one first
            If Session("SRG_Report") IsNot Nothing AndAlso Not Session("SRG_Report") Is crReportDocument Then
                CType(Session("SRG_Report"), ReportDocument).Close()
                CType(Session("SRG_Report"), ReportDocument).Dispose()
            End If
            Session("SRG_Report") = crReportDocument
            'StockRegister.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
            'StockRegister.SeparatePages = False
            StockRegister.HyperlinkTarget = "_new"
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Private Sub db_loaddropdown()
        Try
            Dim ds As DataSet
            Dim stringparam = ""
            ds = dbac.fn_sp_DataSet("SP_00050_S_Branches", stringparam)
            If Not ds Is Nothing Then
                dbac.sb_SelectInAssign_SI(cboBranch, "name", "BranchID", ds.Tables(0))
                'dbac.sb_SelectInList(cboBranch, -1)
                cboBranch.Items(0).Text = "All"
            End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Private Sub EnableControls()
        If optConsolidated.Checked = False And optDetailed.Checked = False Then
            optConsolidated.Checked = True
        End If

        If cboBranch.SelectedItem.Value = -1 Then
            cboStockPoint.Enabled = False
            cboStockPoint.Items.Clear()
        Else
            If cboStockPoint.Items.Count > 2 Then
                cboStockPoint.Enabled = True
            Else
                cboStockPoint.Enabled = False
            End If
        End If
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
                    dbac.sb_SelectInAssign_SI(cboStockPoint, "Name", "StockPointID", ds.Tables(0))
                    'dbac.sb_SelectInList(cboStockPoint, -1)
                    cboStockPoint.Items(0).Text = "All"
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Public Sub sesspost(ByVal sender As Object, ByVal e As EventArgs) Handles Hid_postback.ValueChanged
        Try
            db_LoadStockPoints()
            Call EnableControls()
            sb_LoadReport()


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
    Private Sub FillDataSet()
        Try
            Dim ReportFileName As String
            Dim hidQuery As New HiddenField
            Dim gvPIndex As Integer
            Dim GVProperties As DataList
            Dim txtpropval As TextBox
            'Dim txt_ItemCode As TextBox
            'Dim txt_ItemName As TextBox
            Dim cbo_PropertyGroup As DropDownList
            Dim strPropSQL As String = ""
            Dim strTable As String = ""

            GVProperties = CType(Me.GRID.FindControl("GVProperties"), DataList)
            'txt_ItemCode = CType(Me.GRID.FindControl("txtCode"), TextBox)
            'txt_ItemName = CType(Me.GRID.FindControl("txtName"), TextBox)

            Dim hid_ItemId As HiddenField = CType(Me.GRID.FindControl("hidItemID"), HiddenField)
            Dim txt_Propertyusrctrl As Usr_Ctrl_SearchListVer2
            Dim txt_Propertyusrctrltxt As TextBox
            Dim txt_PartNumber As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlPartNumber"), Usr_Ctrl_SearchListVer2)
            Dim txt_ItemCode As TextBox = CType(txt_PartNumber.FindControl("txtsearch"), TextBox)
            'Dim txt_ItemCodeID As TextBox = CType(txt_PartNumber.FindControl("id"), TextBox)
            Dim txt_Item As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlItemName"), Usr_Ctrl_SearchListVer2)
            Dim txt_ItemName As TextBox = CType(txt_Item.FindControl("txtsearch"), TextBox)

            cbo_PropertyGroup = CType(Me.GRID.FindControl("cboPropertyGroup"), DropDownList)

            Dim hid_PartNumber As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlPartNumber"), HiddenField)
            Dim hid_ItemName As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlItemName"), HiddenField)

            txt_ItemCode.Text = hid_PartNumber.Value
            txt_ItemName.Text = hid_ItemName.Value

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

            strparam = ""
            ReportFileName = ""

            strparam &= dbac.fn_concat("FYear", CType(EnumDbtype.DbTypeInteger, Integer), Session("FinYear"), 1)

            If IsDate(txtDtFrom.Value) Then
                strparam &= dbac.fn_concat("FromDate", EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", txtDtFrom.Value), 1)
            Else
                strparam &= dbac.fn_concat("FromDate", EnumDbtype.DbTypeDBDate, Date.Today.ToString("dd-MMM-yyyy"), 1)
            End If

            If IsDate(txtDtTo.Value) Then
                strparam &= dbac.fn_concat("ToDate", EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", txtDtTo.Value), 1)
            Else
                strparam &= dbac.fn_concat("ToDate", EnumDbtype.DbTypeDBDate, Date.Today.ToString("dd-MMM-yyyy"), 1)
            End If

            If cboBranch.SelectedItem.Value <> -1 Then
                strparam &= dbac.fn_concat("BranchID", CType(EnumDbtype.DbTypeInteger, Integer), cboBranch.SelectedItem.Value, 1)
            Else
                strparam &= dbac.fn_concat("BranchID", CType(EnumDbtype.DbTypeInteger, Integer), "", 1)
            End If

            If cboStockPoint.Items.Count > 0 Then
                If cboStockPoint.SelectedItem.Value <> -1 Then
                    strparam &= dbac.fn_concat("StockPointID", CType(EnumDbtype.DbTypeInteger, Integer), cboStockPoint.SelectedItem.Value, 1)
                Else
                    strparam &= dbac.fn_concat("StockPointID", CType(EnumDbtype.DbTypeInteger, Integer), "", 1)
                End If
            Else
                strparam &= dbac.fn_concat("StockPointID", CType(EnumDbtype.DbTypeVarChar, Integer), "", 1)
            End If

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

            If optName.Checked = True Then
                strparam &= dbac.fn_concat("SortBY", CType(EnumDbtype.DbTypeVarChar, String), "ITEMNAME", 1)
            Else
                strparam &= dbac.fn_concat("SortBY", CType(EnumDbtype.DbTypeVarChar, String), "ITEMCODE", 1)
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

            If cboQty.SelectedValue = "-1" Then
                strparam &= dbac.fn_concat("WHQty", CType(EnumDbtype.DbTypeVarChar, String), "", 1)
            Else
                strparam &= dbac.fn_concat("WHQty", CType(EnumDbtype.DbTypeVarChar, String), cboQty.SelectedItem.Text, 1)
            End If

            If hid_ItemId.Value = "" Or hid_ItemId.Value = "0" Then
                strparam &= dbac.fn_concat("ItemID", EnumDbtype.DbTypeInteger, "", 1)
            Else
                strparam &= dbac.fn_concat("ItemID", EnumDbtype.DbTypeInteger, hid_ItemId.Value, 1)
            End If

            If cboIsActive.SelectedItem.Value = -1 Then
                strparam &= dbac.fn_concat("IsActive", EnumDbtype.DbTypeInteger, "", 0)
            Else
                strparam &= dbac.fn_concat("IsActive", EnumDbtype.DbTypeInteger, cboIsActive.SelectedItem.Value, 0)
            End If

            'Session("companynm") = "MEHALA SALES CORPORATION"

            If optConsolidated.Checked = True Then
                strSQL = "RP_00107_S_StockRegister"
                strTable = "StockRegConsolidated"
            Else
                strSQL = "RP_00089_S_StockRegister"
                strTable = "StockRegister"
            End If

            DSOP.Clear()
            dbac.fn_ReportDataSet(strSQL, strparam, DSOP, strTable)
            Session("dsOpStock") = DSOP
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Sub fnSelectData()
        Try
            Call FillDataSet()
            sb_LoadReport()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Try
            cboBranch.SelectedValue = Session("BranchId")
            db_LoadStockPoints()

            Dim GVProperties As DataList
            'Dim txt_ItemCode As TextBox
            'Dim txt_ItemName As TextBox
            Dim gvPIndex As Integer
            Dim txt_PartNumber As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlPartNumber"), Usr_Ctrl_SearchListVer2)
            Dim txt_ItemCode As TextBox = CType(txt_PartNumber.FindControl("txtsearch"), TextBox)
            Dim txt_Item As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlItemName"), Usr_Ctrl_SearchListVer2)
            Dim txt_ItemName As TextBox = CType(txt_Item.FindControl("txtsearch"), TextBox)
            Dim hid_ItemId As HiddenField = CType(Me.GRID.FindControl("hidItemID"), HiddenField)

            Dim cbo_PropertyGroup As DropDownList

            Dim hid_PartNumber As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlPartNumber"), HiddenField)
            Dim hid_ItemName As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlItemName"), HiddenField)
            hid_PartNumber.Value = ""
            hid_ItemName.Value = ""
            hid_ItemId.Value = ""

            GVProperties = CType(Me.GRID.FindControl("GVProperties"), DataList)
            GVProperties.DataSource = Nothing
            GVProperties.DataBind()

            'txt_ItemCode = CType(Me.GRID.FindControl("txtCode"), TextBox)
            'txt_ItemName = CType(Me.GRID.FindControl("txtName"), TextBox)

            cbo_PropertyGroup = CType(Me.GRID.FindControl("cboPropertyGroup"), DropDownList)
            cbo_PropertyGroup.SelectedValue = "-1"
            cboQty.SelectedValue = "-1"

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

            optPartNumber.Checked = True
            optConsolidated.Checked = True
            optDetailed.Checked = False
            UP_OptBR.Update()

            'txtDtFrom.Value = ostrdateTime
            'txtDtTo.Value = ostrdateTime
            cboIsActive.SelectedValue = "-1"
            SetDefaultDate()

            'Call FillDataSet()
            'sb_LoadReport()

            Session("SRG_Report") = Nothing
            StockRegister.ReportSource = Nothing
            StockRegister.DataBind()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            Dim gvPIndex As Integer
            Dim GVProperties As DataList

            Call FillDataSet()
            sb_LoadReport()

            Dim txt_PartNumber As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlPartNumber"), Usr_Ctrl_SearchListVer2)
            Dim txt_ItemCode As TextBox = CType(txt_PartNumber.FindControl("txtsearch"), TextBox)
            Dim txt_Name As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlItemName"), Usr_Ctrl_SearchListVer2)
            Dim txt_ItemName As TextBox = CType(txt_Name.FindControl("txtsearch"), TextBox)
            Dim hid_PartNumber As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlPartNumber"), HiddenField)
            Dim hid_ItemName As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlItemName"), HiddenField)
            txt_ItemCode.Text = hid_PartNumber.Value
            txt_ItemName.Text = hid_ItemName.Value

            GVProperties = CType(Me.GRID.FindControl("GVProperties"), DataList)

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
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        Try
            'Report is kept in Session("SRG_Report") for paging - do not dispose it here
            'crReportDocument.Close()
            'crReportDocument.Dispose()

            GC.Collect()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Overrides Sub Finalize()
        MyBase.Finalize()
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

    Private Sub SetDefaultDate()
        Dim dteTo As Date
        Dim dteFrom As Date

        dteFrom = "1-Apr-" & Session("FinYear")
        If Year(CDate(ostrdateTime)) <> Session("FinYear") Then
            dteTo = "31-Mar-" & Session("FinYear") + 1
        Else
            dteTo = ostrdateTime
        End If

        txtDtFrom.Value = dteFrom.ToString("dd-MMM-yyyy")
        txtDtTo.Value = dteTo.ToString("dd-MMM-yyyy")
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
                End If
            End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.RP_STOCKREGISTER
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)

        Dim ArSQL As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim ArTblNm As ArrayList = New ArrayList()
        Dim strparam As String = ""
        modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
        dsUR = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
    End Sub

    Protected Sub sb_setUsrctrlValue(ByVal sender As Object, ByVal e As EventArgs) Handles hid_usrctrlProperty.ValueChanged
        Call FillDataSet()
        sb_LoadReport()

        Dim gvPIndex As Integer
        Dim GVProperties As DataList
        GVProperties = CType(Me.GRID.FindControl("GVProperties"), DataList)
        Dim txt_PartNumber As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlPartNumber"), Usr_Ctrl_SearchListVer2)
        Dim txt_ItemCode As TextBox = CType(txt_PartNumber.FindControl("txtsearch"), TextBox)
        Dim txt_ItemCodeID As HiddenField = CType(txt_PartNumber.FindControl("id"), HiddenField)
        Dim txt_Name As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlItemName"), Usr_Ctrl_SearchListVer2)
        Dim txt_ItemName As TextBox = CType(txt_Name.FindControl("txtsearch"), TextBox)
        Dim txt_ItemNameID As HiddenField = CType(txt_Name.FindControl("id"), HiddenField)
        Dim hid_PartNumber As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlPartNumber"), HiddenField)
        Dim hid_ItemName As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlItemName"), HiddenField)
        Dim hid_ItemID As HiddenField = CType(Me.GRID.FindControl("hidItemID"), HiddenField)

        txt_ItemCode.Text = hid_PartNumber.Value
        txt_ItemName.Text = hid_ItemName.Value
        txt_ItemCodeID.Value = hid_ItemID.Value
        txt_ItemNameID.Value = hid_ItemID.Value

        If hid_PartNumber.Value <> "" Then
            txt_ItemName.Enabled = False
        End If

        For gvPIndex = 0 To GVProperties.Items.Count - 1
            Dim propertyvaluetxt As HiddenField = CType(GVProperties.Items(gvPIndex).FindControl("propertyvaluetxt"), HiddenField)
            Dim txt_Propertyusrctrl As Usr_Ctrl_SearchListVer2 = CType(GVProperties.Items(gvPIndex).FindControl("propertyvalue"), Usr_Ctrl_SearchListVer2)
            Dim txt_Propertyusrctrltxt As TextBox = CType(txt_Propertyusrctrl.FindControl("txtsearch"), TextBox)
            txt_Propertyusrctrltxt.Text = propertyvaluetxt.Value
        Next
    End Sub
End Class