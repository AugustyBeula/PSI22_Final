Imports System.Data.SqlClient
Imports CrystalDecisions.CrystalReports.Engine
Imports System.Data
Imports System.Data.OleDb
Imports DBAccess.DBAccess
Imports System.Collections.Generic
Imports System.Web.Services

Partial Class Reports_RP_OPeningStock
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim strSQL As String
    Dim ostrdateTime As String
    Dim DSOP As New DSOpeningStock
    Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument()
    Dim strItemName As String
    Dim strPGroup As String
    Dim strPartNo As String
    Dim strBranch As String
    Dim strStockPoint As String
    Dim ostrTitle As String
    Dim modRights As New ModuleRights
    Dim dsUR As New DataSet
    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If Not IsPostBack Then
            'Fresh open of the page - drop any report left in Session from an earlier visit
            If Session("OPS_Report") IsNot Nothing Then
                CType(Session("OPS_Report"), ReportDocument).Close()
                CType(Session("OPS_Report"), ReportDocument).Dispose()
            End If
            Session("OPS_Report") = Nothing
        ElseIf Session("OPS_Report") IsNot Nothing Then
            'Re-attach the same report kept in Session so the viewer keeps its current page while paging
            Stock.ReportSource = Session("OPS_Report")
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

            If Not Page.IsPostBack Then
                sb_ModuleDet()
                sb_Rights()
            End If

            Dim hid_PartNumber As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlPartNumber"), HiddenField)
            Dim hid_ItemId As HiddenField = CType(Me.GRID.FindControl("hidItemID"), HiddenField)
            Dim hid_ItemName As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlItemName"), HiddenField)

            If hid_PartNumber.Value = "" Then
                hid_ItemId.Value = ""
            End If

            lblerrmsg.Text = ""

            If Not Page.IsPostBack Then
                Session("RepType") = Request.QueryString("RepType")
            End If
            If Session("RepType") = "STOCKSTATEMENT" Then
                divDate.Visible = True
                Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDtAsOn", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDtAsOn',ifFormat:'dd-M-y',button:'btnDtAsOn',singleClick:false});</SCRIPT>")
            Else
                divDate.Visible = False
                cboSerialNoType.Visible = False
                lbl_SerialNo.Visible = False
            End If

            If Session("RepType") = "OPSTOCK" Then
                Page.Title = "Opening Stock Report"
                lblTitle.Text = "Opening Stock Report"
            Else
                Page.Title = "Stock Statement Report"
                lblTitle.Text = "Stock Statement Report"
            End If

            cboBranch.Attributes.Add("onchange", "return fnbranch();")
            ostrdateTime = dbac.fn_LocalDt(Session("offset"))
            hid_Curdate.Value = ostrdateTime

            If Not Page.IsPostBack Then
                Call db_loaddropdown()
                Call EnableControls()
                cboBranch.SelectedValue = Session("branchid")
                db_LoadStockPoints()
                optConsolidated.Checked = True
                SetDefaultDate()
                DSOP = New DSOpeningStock
                Session("dsOpStock") = DSOP
                If Session("RepType") = "OPSTOCK" Then
                    chkTransit.Visible = False
                End If
            Else
                sb_Assignvalues()
                'Report is re-attached in Page_Init - do not rebuild here (rebuilding reset paging to page 1)
                'sb_LoadReport()
            End If

            EnableControls()

            If optPartNumber.Checked = False And optName.Checked = False Then
                optPartNumber.Checked = True
            End If

            If Not Page.IsPostBack Then
                If Request.QueryString("Type") = "PriceList" Then
                    optConsolidated.Checked = False

                    optDetailed.Checked = True
                    If Request.QueryString("PartNumber") <> "" Then
                        hid_PartNumber.Value = Request.QueryString("PartNumber")
                    End If
                    If Request.QueryString("ItemID") <> "" Then
                        hid_ItemId.Value = Request.QueryString("ItemID")
                    End If
                    If Request.QueryString("ItemName") <> "" Then
                        hid_ItemName.Value = Request.QueryString("ItemName")
                    End If
                    If Request.QueryString("rptBranch") = "All" Then
                        cboBranch.SelectedIndex = 0
                        cboStockPoint.SelectedIndex = 0
                    End If


                    Call FillDataSet()
                    sb_LoadReport()
                End If
            End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Private Sub sb_ModuleDet()
        If Request.QueryString("RepType") = "STOCKSTATEMENT" Then
            dbac.ModuleId = ModuleRights.ModuleEnumtype.STOCKSTATEMENT
        Else
            dbac.ModuleId = ModuleRights.ModuleEnumtype.OPENINGSTOCKREPORT
        End If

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
                End If
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Private Sub sb_LoadReport()
        Try
            Dim strTable As String
            phBarcode.Visible = False
            If Stock.Visible = False Then
                Stock.Visible = True
            End If
            Dim strCriterias As String = ""
            Dim GVProperties As DataList

            Dim txt_PartNumber As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlPartNumber"), Usr_Ctrl_SearchListVer2)
            Dim txt_ItemCode As TextBox = CType(txt_PartNumber.FindControl("txtsearch"), TextBox)
            Dim txt_Item As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlItemName"), Usr_Ctrl_SearchListVer2)
            Dim txt_ItemName As TextBox = CType(txt_Item.FindControl("txtsearch"), TextBox)

            Dim cbo_PropertyGroup As DropDownList
            Dim strPropSQL As String = ""
            Dim gvPIndex As Integer
            Dim ReportFileName As String

            Dim intStockPointID As Integer = 0
            Dim intBranchID As Integer = 0

            Dim intStatus As Integer = 0
            Dim intSerialNo As Integer = 0
            Dim intDate As String = ""
            Dim bolConsolidatedRep As Boolean = False

            Dim bolStkstmtRep As Boolean = False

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

            If Session("RepType") = "STOCKSTATEMENT" Then
                strCriterias &= " AS On " & txtDtAsOn.Value
            End If

            GVProperties = CType(Me.GRID.FindControl("GVProperties"), DataList)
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
            For gvPIndex = 0 To GVProperties.Items.Count - 1
                Dim propertyvaluetxt As HiddenField = CType(GVProperties.Items(gvPIndex).FindControl("propertyvaluetxt"), HiddenField)
                Dim lbl_Propertyid As HtmlGenericControl = CType(GVProperties.Items(gvPIndex).FindControl("lblpropertyid"), HtmlGenericControl)
                Dim lbl_name As HtmlGenericControl = CType(GVProperties.Items(gvPIndex).FindControl("lblname"), HtmlGenericControl)

                If (propertyvaluetxt.Value.Trim <> "") Then
                    strCriterias &= "; " & lbl_name.InnerText.Trim & " : " & propertyvaluetxt.Value & "' "
                End If
            Next

            strCriterias = Mid(strCriterias, 3)

            ReportFileName = ""

            If cboBranch.SelectedItem.Value = "-1" Then
                If optConsolidated.Checked = True Then

                   
                    If Session("RepType") = "STOCKSTATEMENT" Then

                        intStockPointID = cboStockPoint.SelectedValue
                        intBranchID = cboBranch.SelectedValue
                        intStatus = cboIsActive.SelectedValue
                        intSerialNo = cboSerialNoType.SelectedValue
                        intDate = txtDtAsOn.Value
                        If chkTransit.Checked Then
                            ReportFileName = Server.MapPath(".") & "\StockStatementBRConsolidatedTransit.rpt"
                        Else
                            ReportFileName = Server.MapPath(".") & "\StockStatementBRConsolidated.rpt"
                        End If
                    Else
                        ReportFileName = Server.MapPath(".") & "\OpStockBRConsolidated.rpt"
                    End If

                    bolConsolidatedRep = True
                Else
                    intStockPointID = cboStockPoint.SelectedValue
                    intBranchID = cboBranch.SelectedValue
                    intStatus = cboIsActive.SelectedValue
                    intSerialNo = cboSerialNoType.SelectedValue
                    intDate = txtDtAsOn.Value
                    ReportFileName = Server.MapPath(".") & "\OpStockBRDetailed.rpt"
                    bolStkstmtRep = True
                End If
            Else

                If cboStockPoint.SelectedValue = "-1" Or cboStockPoint.SelectedValue = "" Then
                    'intStockPointID = cboStockPoint.SelectedValue
                    'intBranchID = cboBranch.SelectedValue
                    'intStatus = cboIsActive.SelectedValue
                    'intSerialNo = cboSerialNoType.SelectedValue
                    'intDate = txtDtAsOn.Value
                    If optConsolidated.Checked = True Then

                       
                        If Session("RepType") = "STOCKSTATEMENT" Then
                            intStockPointID = cboStockPoint.SelectedValue
                            intBranchID = cboBranch.SelectedValue
                            intStatus = cboIsActive.SelectedValue
                            intSerialNo = cboSerialNoType.SelectedValue
                            intDate = txtDtAsOn.Value
                            If chkTransit.Checked Then
                                ReportFileName = Server.MapPath(".") & "\StockStatementBRConsolidatedTransit.rpt"
                            Else
                                ReportFileName = Server.MapPath(".") & "\StockStatementBRConsolidated.rpt"
                            End If
                        Else
                            ReportFileName = Server.MapPath(".") & "\OpStockBRConsolidated.rpt"
                        End If
                        bolConsolidatedRep = True
                    Else

                        intStockPointID = cboStockPoint.SelectedValue
                        intBranchID = cboBranch.SelectedValue
                        intStatus = cboIsActive.SelectedValue
                        intSerialNo = cboSerialNoType.SelectedValue
                        intDate = txtDtAsOn.Value
                        ReportFileName = Server.MapPath(".") & "\OpStockSPDetailed.rpt"
                        bolStkstmtRep = True
                    End If
                Else
                    intStockPointID = cboStockPoint.SelectedValue
                    intBranchID = cboBranch.SelectedValue
                    intStatus = cboIsActive.SelectedValue
                    intSerialNo = cboSerialNoType.SelectedValue
                    intDate = txtDtAsOn.Value
                    If Session("RepType") = "STOCKSTATEMENT" Then
                        If chkTransit.Checked Then
                            ReportFileName = Server.MapPath(".") & "\StockStatementBRConsolidatedTransit.rpt"
                        Else
                            ReportFileName = Server.MapPath(".") & "\StockStatementBRConsolidated.rpt"
                        End If
                    Else
                        ReportFileName = Server.MapPath(".") & "\OpStockBRConsolidated.rpt"
                    End If
                    bolConsolidatedRep = True
                End If

              
            End If

          

            crReportDocument = New ReportDocument
            crReportDocument.Load(ReportFileName)

            If Session("RepType") = "STOCKSTATEMENT" And bolConsolidatedRep = True Then
                strTable = "StockStatement"
            Else
                strTable = "OpeningStock"
            End If

            DSOP = Session("dsOpStock")

            crReportDocument.SetDataSource(DSOP.Tables(strTable))
            crReportDocument.SetParameterValue("CompName", Session("companynm"))
            crReportDocument.SetParameterValue("RepCriterias", strCriterias)
            SetParamValue("RepDateTime", ostrdateTime)

            If Session("RepType") = "OPSTOCK" Then
                ostrTitle = "Opening Stock Report"
            Else
                ostrTitle = "Stock Statement Report"
            End If

            crReportDocument.SetParameterValue("RepTitle", ostrTitle)
            crReportDocument.SetParameterValue("RepItemCode", strPartNo)
            crReportDocument.SetParameterValue("RepItemName", strItemName)
            crReportDocument.SetParameterValue("RepPGroup", strPGroup)
            SetParamValue("RepDate", txtDtAsOn.Value)
            crReportDocument.SetParameterValue("RepBranch", strBranch)
            crReportDocument.SetParameterValue("RepStockpoint", strStockPoint)
            crReportDocument.SetParameterValue("RepQty", cboQty.SelectedItem.Text)
            crReportDocument.SetParameterValue("RepType", IIf(Session("RepType") = "OPSTOCK", 1, 2))
            crReportDocument.SetParameterValue("RepIsActive", cboIsActive.SelectedItem.Text)

            If bolConsolidatedRep Then
                crReportDocument.SetParameterValue("RepBranchID", intBranchID)
                crReportDocument.SetParameterValue("RepStockpointID", intStockPointID)
                crReportDocument.SetParameterValue("RepStatus", intStatus)
                crReportDocument.SetParameterValue("RepSerialNo", intSerialNo)
                crReportDocument.SetParameterValue("RepDt", intDate)
            End If

            If bolStkstmtRep Then
                crReportDocument.SetParameterValue("RepBranchID", intBranchID)
                crReportDocument.SetParameterValue("RepStockpointID", intStockPointID)
                crReportDocument.SetParameterValue("RepStatus", intStatus)
                crReportDocument.SetParameterValue("RepSerialNo", intSerialNo)
                crReportDocument.SetParameterValue("RepDt", intDate)
            End If


            If optName.Checked = True Then
                crReportDocument.DataDefinition.FormulaFields("SortField").Text = "{OpeningStock.Item}"
            Else
                crReportDocument.DataDefinition.FormulaFields("SortField").Text = "{OpeningStock.ItemCode}"
            End If

            'Stock.ReportSource = crReportDocument
            'Stock.DataBind()
            'Stock.HyperlinkTarget = "_new"

            'Stock.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
            'Stock.SeparatePages = False
            Dim bolShown As Boolean = False
            If Not DSOP.Tables(strTable) Is Nothing Then
                If DSOP.Tables(strTable).Rows.Count > 0 Then
                    Stock.ReportSource = crReportDocument
                    Stock.DataBind()
                    Stock.HyperlinkTarget = "_new"
                    phBarcode.Visible = (Session("RepType") = "STOCKSTATEMENT")
                    bolShown = True
                    'Keep this report in Session for paging; close the previous one first
                    If Session("OPS_Report") IsNot Nothing AndAlso Not Session("OPS_Report") Is crReportDocument Then
                        CType(Session("OPS_Report"), ReportDocument).Close()
                        CType(Session("OPS_Report"), ReportDocument).Dispose()
                    End If
                    Session("OPS_Report") = crReportDocument
                End If
            End If
            If Not bolShown Then
                'No rows - drop the old report re-attached in Page_Init (same as before: nothing shown)
                Session("OPS_Report") = Nothing
                Stock.ReportSource = Nothing
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Private Sub db_loaddropdown()
        Try
            Dim ds As New DataSet
            Dim stringparam = ""
            ds = dbac.fn_sp_DataSet("SP_00050_S_Branches", stringparam)
            If Not ds Is Nothing Then
                dbac.sb_SelectInAssign_SI(cboBranch, "name", "BranchID", ds.Tables(0))
                cboBranch.Items(0).Text = "All"
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Private Sub EnableControls()
        optConsolidated.Enabled = True
        optDetailed.Enabled = True
        If optConsolidated.Checked = False And optDetailed.Checked = False Then
            optConsolidated.Checked = True
        End If

        If cboBranch.SelectedItem.Value = -1 Then
            cboStockPoint.Enabled = False
            cboStockPoint.Items.Clear()
            cboStockPoint.Items.Insert(0, New ListItem("All", "-1"))


        Else
            If cboStockPoint.Items.Count > 2 Then
                cboStockPoint.Enabled = True
            Else
                cboStockPoint.Enabled = False
                optConsolidated.Enabled = False
                optDetailed.Enabled = False
            End If

            If Not cboStockPoint.SelectedItem Is Nothing Then
                If cboStockPoint.SelectedItem.Value <> -1 Then
                    optConsolidated.Enabled = False
                    optDetailed.Enabled = False
                End If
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
                    cboStockPoint.Items(0).Text = "All"
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Public Sub sesspost(ByVal sender As Object, ByVal e As EventArgs) Handles Hid_postback.ValueChanged
        Try
            Call EnableControls()
            db_LoadStockPoints()
            Call EnableControls()
            sb_HiddeReport()
            Session("OPS_Report") = Nothing
            Stock.ReportSource = Nothing
            Stock.DataBind()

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
    Private Sub sb_HiddeReport()
        Stock.Visible = False
        phBarcode.Visible = False
    End Sub
    Private Sub FillDataSet()
        Try
            Dim ReportFileName As String
            Dim hidQuery As New HiddenField
            Dim gvPIndex As Integer
            Dim GVProperties As DataList
            Dim strTable As String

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
                    strPropSQL &= "  mIP.property" & lbl_Propertyid.InnerText.Trim & " = '" & propertyvaluetxt.Value & "' "
                End If
            Next

            strparam = ""
            ReportFileName = ""

            strparam &= dbac.fn_concat("FYear", CType(EnumDbtype.DbTypeInteger, Integer), Session("FinYear"), 1)

            If Session("RepType") = "OPSTOCK" Then
                strSQL = "RP_00079_S_OpeningStock"
            Else
                strSQL = "RP_00105_S_StockStatement"
                If IsDate(txtDtAsOn.Value) Then
                    strparam &= dbac.fn_concat("AsOnDate", EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", txtDtAsOn.Value), 1)
                Else
                    strparam &= dbac.fn_concat("AsOnDate", EnumDbtype.DbTypeDBDate, Date.Today.ToString("dd-MMM-yyyy"), 1)
                End If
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
            strparam &= dbac.fn_concat("RepType", CType(EnumDbtype.DbTypeVarChar, Integer), IIf(optConsolidated.Checked, 1, 2), 1)

            If cboQty.SelectedValue = "-1" Then
                strparam &= dbac.fn_concat("WHQty", CType(EnumDbtype.DbTypeVarChar, String), "", 1)
            Else
                strparam &= dbac.fn_concat("WHQty", CType(EnumDbtype.DbTypeVarChar, String), cboQty.SelectedItem.Text, 1)
            End If

            If Session("RepType") = "STOCKSTATEMENT" Then
                If chkTransit.Checked Then
                    strparam &= dbac.fn_concat("ReqTransit", CType(EnumDbtype.DbTypeInteger, Integer), "1", 1)
                Else
                    strparam &= dbac.fn_concat("ReqTransit", CType(EnumDbtype.DbTypeInteger, Integer), "0", 1)
                End If
            End If

            If hid_ItemId.Value = "" Or hid_ItemId.Value = "0" Then
                strparam &= dbac.fn_concat("ItemID", EnumDbtype.DbTypeInteger, "", 1)
            Else
                strparam &= dbac.fn_concat("ItemID", EnumDbtype.DbTypeInteger, hid_ItemId.Value, 1)
            End If
            If Session("RepType") = "STOCKSTATEMENT" Then
                strparam &= dbac.fn_concat("SerialNo_Type", EnumDbtype.DbTypeInteger, cboSerialNoType.SelectedValue, 1)
            End If
            If cboIsActive.SelectedItem.Value = -1 Then
                strparam &= dbac.fn_concat("IsActive", EnumDbtype.DbTypeInteger, "", 0)
            Else
                strparam &= dbac.fn_concat("IsActive", EnumDbtype.DbTypeInteger, cboIsActive.SelectedValue, 0)
            End If

            DSOP.Clear()

            If Session("RepType") = "STOCKSTATEMENT" And optConsolidated.Checked = True Then
                strTable = "StockStatement"
            Else
                strTable = "OpeningStock"
            End If

            dbac.fn_ReportDataSet(strSQL, strparam, DSOP, strTable)
            Session("dsOpStock") = DSOP
            sb_SaveBarcodeContext(strTable)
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
    Public Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Try
            cboBranch.SelectedValue = Session("BranchId")
            db_LoadStockPoints()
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
            'cboSerialNoType.SelectedItem.Value = 4
            cboSerialNoType.SelectedValue = 4
            GRID.cboPropertyGroup_SelectedIndexChanged(sender, e)

            txt_ItemCode.Text = ""
            txt_ItemName.Text = ""
           
            optPartNumber.Checked = True
            optName.Checked = False
            optConsolidated.Checked = True
            optDetailed.Checked = False
            cboQty.SelectedValue = "-1"
            chkTransit.Checked = False
            cboIsActive.SelectedValue = "-1"
            SetDefaultDate()
            EnableControls()
            Session("OPS_Report") = Nothing
            Stock.ReportSource = Nothing
            Stock.DataBind()
            phBarcode.Visible = False
            Session("SSBarcodeCtx") = Nothing

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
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
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        Try
            'Report is kept in Session("OPS_Report") for paging - do not dispose it here
            'crReportDocument.Close()
            'crReportDocument.Dispose()

            GC.Collect()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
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

    Private Sub SetDefaultDate()
        Dim dteTo As Date
        Dim dteFrom As Date
        Dim dtTodayDate As Date

        dteFrom = "1-Apr-" & Session("FinYear")
        dteTo = "31-Mar-" & Session("FinYear") + 1

        dtTodayDate = ostrdateTime

        If Session("RepType") = "STOCKSTATEMENT" Then
            'If Year(CDate(ostrdateTime)) <> Session("FinYear") Then
            If dtTodayDate >= dteFrom And dtTodayDate <= dteTo Then
                dteTo = dtTodayDate
            Else
                dteTo = "31-Mar-" & Session("FinYear") + 1
            End If
        Else
            'txtDtAsOn.Value = "1-Apr-" & Session("FinYear")
            dteTo = "1-Apr-" & Session("FinYear")
        End If
        If Not Request.QueryString("Date") Is Nothing Then
            txtDtAsOn.Value = Request.QueryString("Date")
        Else
            txtDtAsOn.Value = dteTo.ToString("dd-MMM-yyyy")
        End If
    End Sub

#Region "Barcode Print"
    ' Filters of the last Search, so the Barcode Print popup works on exactly what the report shows
    ' (even if the user changes the dropdowns afterwards without searching again).
    Private Sub sb_SaveBarcodeContext(ByVal strTable As String)
        If Session("RepType") <> "STOCKSTATEMENT" Then
            Session("SSBarcodeCtx") = Nothing
            Exit Sub
        End If
        Dim ctx As New Dictionary(Of String, Object)
        ctx("Table") = strTable
        ctx("BranchID") = IIf(cboBranch.SelectedValue = "-1", "", cboBranch.SelectedValue)
        ctx("Branch") = IIf(cboBranch.SelectedValue = "-1", "All", cboBranch.SelectedItem.Text)
        If cboStockPoint.SelectedItem Is Nothing OrElse cboStockPoint.SelectedValue = "-1" OrElse cboStockPoint.SelectedValue = "" Then
            ctx("StockPointID") = ""
            ctx("StockPoint") = "All"
        Else
            ctx("StockPointID") = cboStockPoint.SelectedValue
            ctx("StockPoint") = cboStockPoint.SelectedItem.Text
        End If
        ctx("AsOnDate") = IIf(IsDate(txtDtAsOn.Value), txtDtAsOn.Value, Date.Today.ToString("dd-MMM-yyyy"))
        ctx("Transit") = chkTransit.Checked
        Session("SSBarcodeCtx") = ctx
    End Sub

    Private Shared Function fn_BarcodeError(ByVal strMsg As String) As Dictionary(Of String, Object)
        Dim res As New Dictionary(Of String, Object)
        res("ok") = False
        res("msg") = strMsg
        Return res
    End Function

    Private Shared Function fn_Num(ByVal row As DataRow, ByVal strCol As String) As Decimal
        If Not row.Table.Columns.Contains(strCol) OrElse IsDBNull(row(strCol)) Then Return 0
        Return CDec(row(strCol))
    End Function

    ' Items of the current Stock Statement (one row per item) for the Barcode Print popup.
    <WebMethod(EnableSession:=True)>
    Public Shared Function GetBarcodeItems() As Object
        Try
            Dim sess = HttpContext.Current.Session
            If sess("empid") Is Nothing Then Return fn_BarcodeError("Session expired. Please login again.")
            Dim ctx As Dictionary(Of String, Object) = TryCast(sess("SSBarcodeCtx"), Dictionary(Of String, Object))
            Dim ds As DataSet = TryCast(sess("dsOpStock"), DataSet)
            If ctx Is Nothing OrElse ds Is Nothing OrElse Not ds.Tables.Contains(ctx("Table")) Then
                Return fn_BarcodeError("Please Search the report first.")
            End If

            Dim dt As DataTable = ds.Tables(ctx("Table"))
            Dim bolTransit As Boolean = CBool(ctx("Transit"))
            Dim items As New List(Of Dictionary(Of String, Object))
            Dim byId As New Dictionary(Of Integer, Dictionary(Of String, Object))
            Dim lstNoType As New List(Of String)

            For Each row As DataRow In dt.Rows
                If IsDBNull(row("ItemID")) Then Continue For
                Dim intItemID As Integer = CInt(row("ItemID"))
                Dim decQty As Decimal
                If dt.Columns.Contains("StockQty") Then
                    decQty = fn_Num(row, "StockQty")
                    If bolTransit Then decQty += fn_Num(row, "TransItBRQty") + fn_Num(row, "TransItSPQty")
                Else
                    decQty = fn_Num(row, "Quantity")
                End If

                Dim it As Dictionary(Of String, Object) = Nothing
                If byId.TryGetValue(intItemID, it) Then
                    it("qty") = CDec(it("qty")) + decQty
                    Continue For
                End If
                it = New Dictionary(Of String, Object)
                it("id") = intItemID
                it("part") = row("ItemCode").ToString().Trim()
                it("name") = row("Item").ToString().Trim()
                it("uom") = row("UOM").ToString()
                it("qty") = decQty
                If dt.Columns.Contains("SerialNo_Type") AndAlso Not IsDBNull(row("SerialNo_Type")) Then
                    it("st") = CInt(row("SerialNo_Type"))
                Else
                    it("st") = 0
                    lstNoType.Add(intItemID.ToString())
                End If
                byId(intItemID) = it
                items.Add(it)
            Next

            ' Detailed result set has no SerialNo_Type - look it up
            If lstNoType.Count > 0 Then
                Dim dbac As New DBAccess.DBAccess
                Dim dsType As DataSet = dbac.fn_sp_DataSet("USP_S_50131_Items_SerialNoType",
                    dbac.fn_concat("ItemIDs", EnumDbtype.DbTypeVarChar, String.Join(",", lstNoType.ToArray()), 0))
                If Not dsType Is Nothing Then
                    For Each row As DataRow In dsType.Tables(0).Rows
                        Dim it As Dictionary(Of String, Object) = Nothing
                        If byId.TryGetValue(CInt(row("ItemID")), it) Then it("st") = CInt(row("SerialNo_Type"))
                    Next
                End If
            End If

            Dim res As New Dictionary(Of String, Object)
            res("ok") = True
            res("branch") = ctx("Branch")
            res("stockPoint") = ctx("StockPoint")
            res("asOn") = ctx("AsOnDate")
            res("transit") = bolTransit
            res("items") = items
            Return res
        Catch ex As Exception
            Return fn_BarcodeError(ex.Message)
        End Try
    End Function

    ' Serial numbers in stock (and in transit when the report includes transit) for one item.
    <WebMethod(EnableSession:=True)>
    Public Shared Function GetBarcodeSerials(ByVal itemId As Integer) As Object
        Try
            Dim sess = HttpContext.Current.Session
            If sess("empid") Is Nothing Then Return fn_BarcodeError("Session expired. Please login again.")
            Dim ctx As Dictionary(Of String, Object) = TryCast(sess("SSBarcodeCtx"), Dictionary(Of String, Object))
            If ctx Is Nothing Then Return fn_BarcodeError("Please Search the report first.")

            Dim dbac As New DBAccess.DBAccess
            Dim strparam As String = ""
            strparam &= dbac.fn_concat("ItemID", EnumDbtype.DbTypeInteger, itemId, 1)
            strparam &= dbac.fn_concat("BranchID", EnumDbtype.DbTypeInteger, ctx("BranchID"), 1)
            strparam &= dbac.fn_concat("StockPointID", EnumDbtype.DbTypeInteger, ctx("StockPointID"), 1)
            strparam &= dbac.fn_concat("AsOnDate", EnumDbtype.DbTypeDBDate, CDate(ctx("AsOnDate")).ToString("dd-MMM-yyyy"), 1)
            strparam &= dbac.fn_concat("ReqTransit", EnumDbtype.DbTypeInteger, IIf(CBool(ctx("Transit")), "1", "0"), 0)
            Dim ds As DataSet = dbac.fn_sp_DataSet("USP_S_50130_StockStatement_BarcodeSerials", strparam)
            If ds Is Nothing Then Return fn_BarcodeError("Could not load serial numbers.")

            Dim serials As New List(Of Dictionary(Of String, Object))
            For Each row As DataRow In ds.Tables(0).Rows
                Dim s As New Dictionary(Of String, Object)
                s("sn") = row("SerialNo").ToString().Trim()
                s("qty") = fn_Num(row, "Qty")
                s("sp") = row("StockPoint").ToString()
                s("ref") = row("RefModule").ToString() & IIf(IsDBNull(row("RefDate")), "", " - " & CDate(row("RefDate")).ToString("dd-MMM-yyyy"))
                s("transit") = (CInt(row("IsTransit")) = 1)
                serials.Add(s)
            Next

            Dim res As New Dictionary(Of String, Object)
            res("ok") = True
            res("serials") = serials
            Return res
        Catch ex As Exception
            Return fn_BarcodeError(ex.Message)
        End Try
    End Function
    ' Same concept as General/GN_BarcodePrint.aspx (Purchase Receipt): the server writes the EPL
    ' commands to ../Temp/BarCode.txt, then the page's print() fetches that file and sends it to the
    ' Zebra printer through Browser Print. Each row: part, serial ("" for non-serial), name, count.
    <WebMethod(EnableSession:=True)>
    Public Shared Function WriteBarcodeFile(ByVal rows As List(Of Dictionary(Of String, Object))) As Object
        Dim objStreamWriter As IO.StreamWriter = Nothing
        Try
            Dim sess = HttpContext.Current.Session
            If sess("empid") Is Nothing Then Return fn_BarcodeError("Session expired. Please login again.")
            If rows Is Nothing OrElse rows.Count = 0 Then Return fn_BarcodeError("Stickers count should be Greater than 0")

            objStreamWriter = IO.File.CreateText(HttpContext.Current.Server.MapPath("~/Temp/BarCode.txt"))
            Dim count As Integer = 0
            For Each row As Dictionary(Of String, Object) In rows
                Dim strPartNo As String = Convert.ToString(row("part"))
                Dim strSerialNo As String = Convert.ToString(row("serial"))
                Dim strBarcodeNo As String = LTrim(strPartNo) & "^" & LTrim(IIf(strSerialNo = "", "**", strSerialNo)) & "^" & LTrim(Convert.ToString(row("name")))
                For intj As Integer = 0 To CInt(row("count")) - 1
                    If count Mod 2 <> 0 Then
                        objStreamWriter.WriteLine("A312,188,2,1,2,2,N,""" & strPartNo & """")
                        objStreamWriter.WriteLine("A312,152,2,3,1,1,N,""" & strSerialNo & """")
                        objStreamWriter.WriteLine("b117,5,Q,m2,s3,eL,""" & strBarcodeNo & """")
                        objStreamWriter.WriteLine("P1")
                    Else
                        objStreamWriter.WriteLine("I8,A,001")
                        objStreamWriter.WriteLine("Q240,024")
                        objStreamWriter.WriteLine("q831")
                        objStreamWriter.WriteLine("rN")
                        objStreamWriter.WriteLine("S2")
                        objStreamWriter.WriteLine("D12")
                        objStreamWriter.WriteLine("ZT")
                        objStreamWriter.WriteLine("JF")
                        objStreamWriter.WriteLine("O")
                        objStreamWriter.WriteLine("R96,0")
                        objStreamWriter.WriteLine("f100")
                        objStreamWriter.WriteLine("N")
                        objStreamWriter.WriteLine("A632,188,2,1,2,2,N,""" & strPartNo & """")
                        objStreamWriter.WriteLine("A632,152,2,3,1,1,N,""" & strSerialNo & """")
                        objStreamWriter.WriteLine("b437,5,Q,m2,s3,eL,""" & strBarcodeNo & """")
                    End If
                    count = count + 1
                Next
            Next
            If count Mod 2 <> 0 Then
                objStreamWriter.WriteLine("P1")
            End If
            objStreamWriter.Close()
            objStreamWriter = Nothing

            Dim res As New Dictionary(Of String, Object)
            res("ok") = True
            res("count") = count
            Return res
        Catch ex As Exception
            Return fn_BarcodeError(ex.Message)
        Finally
            If objStreamWriter IsNot Nothing Then objStreamWriter.Close()
        End Try
    End Function
#End Region
End Class