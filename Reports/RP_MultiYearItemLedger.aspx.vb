Imports System.Data.SqlClient
Imports CrystalDecisions.CrystalReports.Engine
Imports System.Data
Imports System.Data.OleDb
Imports DBAccess.DBAccess
Partial Class FA_Reports_RP_MultiYearItemLedger
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim strSQL As String
    Dim ostrdateTime As String
    Dim DSIL As New DSItemLedger
    Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument()
    Dim strItemName As String
    Dim strPGroup As String
    Dim strPartNo As String
    Dim strBranch As String
    Dim strStockPoint As String
    Dim intStockPointID As Integer
    Dim ostrTitle As String
    Dim dsUR As New DataSet
    Dim modRights As New ModuleRights
    Dim Param As String
    Dim bolstkstmt As Boolean

    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If Not IsPostBack Then
            'Fresh open of the page - drop any report left in Session from an earlier visit
            If Session("MILG_Report") IsNot Nothing Then
                CType(Session("MILG_Report"), ReportDocument).Close()
                CType(Session("MILG_Report"), ReportDocument).Dispose()
            End If
            Session("MILG_Report") = Nothing
        ElseIf Session("MILG_Report") IsNot Nothing Then
            'Re-attach the same report kept in Session so the viewer keeps its current page while paging
            ItemLedger.ReportSource = Session("MILG_Report")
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
        Dim bolDrillDown As Boolean = False

        Dim txt_PartNumber As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlPartNumber"), Usr_Ctrl_SearchListVer2)
        Dim txt_ItemCode As TextBox = CType(txt_PartNumber.FindControl("txtsearch"), TextBox)
        Dim hid_PartNumber As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlPartNumber"), HiddenField)
        Dim hid_ItemId As HiddenField = CType(Me.GRID.FindControl("hidItemID"), HiddenField)
        Dim hid_ItemName As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlItemName"), HiddenField)
        Dim txt_Item As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlItemName"), Usr_Ctrl_SearchListVer2)
        Dim txt_ItemName As TextBox = CType(txt_Item.FindControl("txtsearch"), TextBox)
        Dim ds As DataSet
        Dim dsItem As DataSet


        Try


            bolstkstmt = False

            If hid_PartNumber.Value = "" Then
                hid_ItemId.Value = ""
            End If

            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If

            lblerrmsg.Text = ""

            ClientScript.RegisterStartupScript(Me.GetType(), "txtDtFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDtFrom',ifFormat:'dd-M-y',button:'btnDtFrom',singleClick:false});</SCRIPT>")
            ClientScript.RegisterStartupScript(Me.GetType(), "txtDtTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDtTo',ifFormat:'dd-M-y',button:'btnDtTo',singleClick:false});</SCRIPT>")

            ostrTitle = "Item Ledger Report"
            Page.Title = ostrTitle
            lblTitle.Text = ostrTitle

            DSIL = New DSItemLedger
            ostrdateTime = dbac.fn_LocalDt(Session("offset"))
            If Not Page.IsPostBack Then
                sb_ModuleDet()
                sb_Rights()

                hidButtunStatus.Value = 0
                Call db_loaddropdown()
                Call EnableControls()
                cboBranch.SelectedValue = Session("branchid")
                SetDefaultDate()


                bolDrillDown = True
                If Not (Request.QueryString("BranchID")) Is Nothing Then

                    cboBranch.SelectedValue = Request.QueryString("BranchID")
                Else
                    bolDrillDown = False
                End If
                db_LoadStockPoints()

                If Not (Request.QueryString("StockPointID")) Is Nothing Then
                    cboStockPoint.SelectedValue = Request.QueryString("StockPointID")
                Else
                    bolDrillDown = False
                End If

                If Not (Request.QueryString("ItemCode")) Is Nothing Then
                    txt_ItemCode.Text = Request.QueryString("ItemCode")
                    hid_PartNumber.Value = Request.QueryString("ItemCode")
                    strparam = dbac.fn_concat("ItemCode", EnumDbtype.DbTypeVarChar, hid_PartNumber.Value, 0)
                    ds = dbac.fn_sp_DataSet("RP_00161_S_ItemID", strparam)
                    If Not ds Is Nothing Then
                        If ds.Tables(0).Rows.Count > 0 Then
                            hid_ItemId.Value = ds.Tables(0).Rows(0)("ItemID")
                        End If
                    End If
                Else
                    bolDrillDown = False
                End If

                If Not (Request.QueryString("CompPhysicalFlag")) Is Nothing Then
                    txt_ItemCode.Text = Request.QueryString("CPItemCode")
                    hid_PartNumber.Value = Request.QueryString("CPItemCode")
                    strparam = dbac.fn_concat("ItemCode", EnumDbtype.DbTypeVarChar, hid_PartNumber.Value, 0)
                    ds = dbac.fn_sp_DataSet("RP_00161_S_ItemID", strparam)
                    If Not ds Is Nothing Then
                        If ds.Tables(0).Rows.Count > 0 Then
                            hid_ItemId.Value = ds.Tables(0).Rows(0)("ItemID")
                        End If
                    End If

                    txtDtTo.Value = Request.QueryString("CPTDate")
                    strparam = dbac.fn_concat("Date", EnumDbtype.DbTypeDBDate, txtDtTo.Value, 0)
                    ds = dbac.fn_sp_DataSet("USP_50014_S_GetFinyearDate", strparam)
                    If Not ds Is Nothing Then
                        If ds.Tables(0).Rows.Count > 0 Then
                            txtDtFrom.Value = ds.Tables(0).Rows(0)("FinStartDate")
                        End If
                    End If

                    cboBranch.SelectedValue = Request.QueryString("CPBranchID")
                    cboStockPoint.SelectedValue = Request.QueryString("CPStockPointID")

                    FillDataSet()
                    sb_LoadReport()
                End If

                bolstkstmt = True
                If Not (Request.QueryString("StkBranchID")) Is Nothing Then

                    cboBranch.SelectedValue = Request.QueryString("StkBranchID")
                Else
                    bolstkstmt = False
                End If
                db_LoadStockPoints()

                If Not (Request.QueryString("StkStockPointID")) Is Nothing Then
                    cboStockPoint.SelectedValue = Request.QueryString("StkStockPointID")
                Else
                    bolstkstmt = False
                End If

                If Not (Request.QueryString("StkItemCode")) Is Nothing Then
                    txt_ItemCode.Text = Request.QueryString("StkItemCode")
                    hid_PartNumber.Value = Request.QueryString("StkItemCode")
                    strparam = dbac.fn_concat("StkItemCode", EnumDbtype.DbTypeVarChar, hid_PartNumber.Value, 0)
                    ds = dbac.fn_sp_DataSet("RP_00161_S_ItemID", strparam)
                    If Not ds Is Nothing Then
                        If ds.Tables(0).Rows.Count > 0 Then
                            hid_ItemId.Value = ds.Tables(0).Rows(0)("ItemID")
                        End If
                    End If
                Else
                    bolstkstmt = False
                End If

                If Not (Request.QueryString("StkItem")) Is Nothing Then
                    txt_ItemName.Text = Request.QueryString("StkItem")
                    hid_ItemName.Value = Request.QueryString("StkItem")
                    'txt_ItemName.Enabled = False
                    If hid_PartNumber.Value <> "" Then
                        txt_ItemName.Enabled = False
                    End If
                Else
                    bolstkstmt = False
                End If


                If Not hid_PartNumber.Value Is Nothing And (Request.QueryString("StkItem")) Is Nothing Or (Request.QueryString("StkItem")) = "" Then
                    'txt_ItemName.Text = Request.QueryString("Item")
                    'hid_ItemName.Value = Request.QueryString("Item")

                    Param = dbac.fn_concat("StkItemCode", EnumDbtype.DbTypeVarChar, hid_PartNumber.Value, 0)
                    dsItem = dbac.fn_sp_DataSet("RP_10538_S_ItemName", Param)
                    If Not dsItem Is Nothing Then
                        If dsItem.Tables(0).Rows.Count > 0 Then
                            txt_ItemName.Text = dsItem.Tables(0).Rows(0)("Name")
                            hid_ItemName.Value = dsItem.Tables(0).Rows(0)("Name")
                        End If
                    End If
                Else
                    bolstkstmt = False
                End If

                If hid_PartNumber.Value <> "" Then
                    txt_ItemName.Enabled = False
                End If

                If Not (Request.QueryString("Status")) Is Nothing Then
                    cboStatus.SelectedValue = Request.QueryString("Status")
                Else
                    bolstkstmt = False
                End If

                If Not (Request.QueryString("SerialNo")) Is Nothing Then
                    cboSerialNoType.SelectedValue = Request.QueryString("SerialNo")
                Else
                    bolstkstmt = False
                End If

                If Not Request.QueryString("intDate") Is Nothing Then
                    Dim dtFrom As Date
                    dtFrom = "1-Apr-" & Session("FinYear")
                    txtDtFrom.Value = dtFrom.ToString("dd-MMM-yyyy")
                    txtDtTo.Value = Request.QueryString("intDate")

                Else
                    bolstkstmt = False
                End If

                If Not (Request.QueryString("StkBranchID")) Is Nothing Or Not (Request.QueryString("StkStockPointID")) Is Nothing Or Not (Request.QueryString("StkItemCode")) Is Nothing Or Not (Request.QueryString("Status")) Is Nothing Or Not (Request.QueryString("SerialNo")) Is Nothing Or Not Request.QueryString("intDate") Is Nothing Then
                    bolstkstmt = True
                Else
                    bolstkstmt = False
                End If


                If bolDrillDown Or bolstkstmt Then
                    FillDataSet()
                    sb_LoadReport()
                End If
            Else
                If Not (Val(hidButtunStatus.Value) >= 1) Then
                    sb_Assignvalues()
                    hidButtunStatus.Value = 0
                    'FillDataSet()
                    'Report is re-attached in Page_Init - do not rebuild here (rebuilding reset paging to page 1)
                    'sb_LoadReport()
                End If
                hidButtunStatus.Value = 0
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
            Dim strTable As String

            Dim GVProperties As DataList
            Dim txtpropval As TextBox
            'Dim txt_ItemCode As TextBox
            'Dim txt_ItemName As TextBox

            Dim txt_PartNumber As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlPartNumber"), Usr_Ctrl_SearchListVer2)
            Dim txt_ItemCode As TextBox = CType(txt_PartNumber.FindControl("txtsearch"), TextBox)
            Dim txt_Item As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlItemName"), Usr_Ctrl_SearchListVer2)
            Dim txt_ItemName As TextBox = CType(txt_Item.FindControl("txtsearch"), TextBox)
            Dim hid_PartNumber As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlPartNumber"), HiddenField)

            Dim cbo_PropertyGroup As DropDownList
            Dim strPropSQL As String = ""
            Dim gvPIndex As Integer
            Dim ReportFileName As String

            'If cboBranch.SelectedValue Is Nothing Or cboStockPoint.SelectedValue Is Nothing Then Exit Sub
            'If cboBranch.SelectedValue = "-1" Or cboBranch.SelectedValue = "" Or cboStockPoint.SelectedValue = "-1" Or cboStockPoint.SelectedValue = "" Then Exit Sub

            strBranch = cboBranch.SelectedItem.Text

            strStockPoint = ""
            If Not cboStockPoint.SelectedItem Is Nothing Then
                strStockPoint = cboStockPoint.SelectedItem.Text
                intStockPointID = cboStockPoint.SelectedItem.Value
            End If

            txt_ItemCode.Text = hid_PartNumber.Value

            GVProperties = CType(Me.GRID.FindControl("GVProperties"), DataList)
            'txt_ItemCode = CType(Me.GRID.FindControl("txtCode"), TextBox)
            'txt_ItemName = CType(Me.GRID.FindControl("txtName"), TextBox)
            cbo_PropertyGroup = CType(Me.GRID.FindControl("cboPropertyGroup"), DropDownList)


            If txt_ItemCode.Text <> "" Then
                strPartNo = txt_ItemCode.Text
            Else
                strPartNo = "All"
            End If

            If txt_ItemName.Text <> "" Then
                strItemName = txt_ItemName.Text
            Else
                strItemName = "All"
            End If

            If Not cbo_PropertyGroup.SelectedItem Is Nothing Then
                If cbo_PropertyGroup.SelectedItem.Text <> "Select" Then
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
                    strCriterias &= "; " & lbl_name.InnerText & " : " & propertyvaluetxt.Value & "' "
                End If
            Next

            strCriterias = Mid(strCriterias, 3)
            ReportFileName = ""
            If chkOnNewPage.Checked = True Then
                ReportFileName = Server.MapPath(".") & "\ItemLedger_NewPage.rpt"
            Else
                ReportFileName = Server.MapPath(".") & "\ItemLedger_new.rpt"
            End If
            strTable = "ItemLedger"
            DSIL = Session("DSILMulti")
            If Not DSIL Is Nothing Then
                crReportDocument = New ReportDocument
                crReportDocument.Load(ReportFileName)
                crReportDocument.SetDataSource(DSIL.Tables(strTable))
                crReportDocument.SetParameterValue("CompName", Session("companynm"))
                crReportDocument.SetParameterValue("RepCriterias", strCriterias)
                SetParamValue("RepDateTime", ostrdateTime)
                crReportDocument.SetParameterValue("RepTitle", ostrTitle)
                crReportDocument.SetParameterValue("RepItemCode", strPartNo)
                crReportDocument.SetParameterValue("RepItemName", strItemName)
                crReportDocument.SetParameterValue("RepPGroup", strPGroup)
                crReportDocument.SetParameterValue("RepBranch", strBranch)
                crReportDocument.SetParameterValue("RepStockpoint", strStockPoint)
                crReportDocument.SetParameterValue("RepStockpointID", intStockPointID)
                SetParamValue("RepFromDate", txtDtFrom.Value)
                SetParamValue("RepToDate", txtDtTo.Value)
                If optName.Checked = True Then
                    crReportDocument.DataDefinition.FormulaFields("SortField").Text = "{ItemLedger.Item}"
                Else
                    crReportDocument.DataDefinition.FormulaFields("SortField").Text = "{ItemLedger.PartNumber}"
                End If

                ItemLedger.ReportSource = crReportDocument
                ItemLedger.DataBind()
                'Keep this report in Session for paging; close the previous one first
                If Session("MILG_Report") IsNot Nothing AndAlso Not Session("MILG_Report") Is crReportDocument Then
                    CType(Session("MILG_Report"), ReportDocument).Close()
                    CType(Session("MILG_Report"), ReportDocument).Dispose()
                End If
                Session("MILG_Report") = crReportDocument
                'ItemLedger.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
                'ItemLedger.SeparatePages = False
                ItemLedger.HyperlinkTarget = "_blank"
            End If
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
                dbac.sb_SelectInAssign(cboBranch, "name", "BranchID", ds.Tables(0))
                dbac.sb_SelectInList(cboBranch, -1)
            End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Private Sub EnableControls()
        If cboBranch.SelectedItem.Value = -1 Then
            cboStockPoint.Enabled = False
            cboStockPoint.Items.Clear()
            cboStockPoint.Items.Insert(0, New ListItem("All", "-1"))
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
                    'dbac.sb_SelectIn_AddList(cboStockPoint, "All", -1)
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
            Session("MILG_Report") = Nothing
            ItemLedger.ReportSource = Nothing
            ItemLedger.DataBind()
            'sb_LoadReport()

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
    Private Sub FillDataSet_Old()
        Try
            'Dim ReportFileName As String
            Dim hidQuery As New HiddenField
            Dim gvPIndex As Integer
            Dim GVProperties As DataList
            Dim txtpropval As TextBox
            'Dim txt_ItemCode As TextBox
            'Dim txt_ItemName As TextBox
            Dim cbo_PropertyGroup As DropDownList
            Dim strPropSQL As String = ""
            Dim strTable As String = ""
            Dim strTemp As String = ""

            If cboBranch.SelectedValue Is Nothing Or cboStockPoint.SelectedValue Is Nothing Then Exit Sub
            If cboBranch.SelectedValue = "-1" Or cboBranch.SelectedValue = "" Or cboStockPoint.SelectedValue = "-1" Or cboStockPoint.SelectedValue = "" Then Exit Sub

            Dim txt_PartNumber As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlPartNumber"), Usr_Ctrl_SearchListVer2)
            Dim txt_ItemCode As TextBox = CType(txt_PartNumber.FindControl("txtsearch"), TextBox)
            Dim txt_Item As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlItemName"), Usr_Ctrl_SearchListVer2)
            Dim txt_ItemName As TextBox = CType(txt_Item.FindControl("txtsearch"), TextBox)

            Dim hid_PartNumber As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlPartNumber"), HiddenField)
            Dim hid_ItemName As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlItemName"), HiddenField)

            txt_ItemCode.Text = hid_PartNumber.Value
            txt_ItemName.Text = hid_ItemName.Value

            GVProperties = CType(Me.GRID.FindControl("GVProperties"), DataList)
            'txt_ItemCode = CType(Me.GRID.FindControl("txtCode"), TextBox)
            'txt_ItemName = CType(Me.GRID.FindControl("txtName"), TextBox)
            cbo_PropertyGroup = CType(Me.GRID.FindControl("cboPropertyGroup"), DropDownList)



            For gvPIndex = 0 To GVProperties.Items.Count - 1
                txtpropval = GVProperties.Items(gvPIndex).FindControl("propertyvalue")

                Dim lbl_Propertyid As HtmlGenericControl = CType(GVProperties.Items(gvPIndex).FindControl("lblpropertyid"), HtmlGenericControl)

                If (txtpropval.Text.Trim <> "") Then
                    strPropSQL &= " mIP.property" & lbl_Propertyid.InnerText & " = '" & txtpropval.Text & "' "
                End If
            Next

            strparam = ""
            'ReportFileName = ""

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

            If Not cbo_PropertyGroup.SelectedItem Is Nothing Then
                If cbo_PropertyGroup.SelectedItem.Text <> "Select" Then
                    strTemp = cbo_PropertyGroup.SelectedItem.Text
                End If
            End If

            strparam &= dbac.fn_concat("PropertyGroup", CType(EnumDbtype.DbTypeVarChar, String), strTemp, 1)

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
                strparam &= dbac.fn_concat("strWHProp", CType(EnumDbtype.DbTypeVarChar, String), strPropSQL, 0)
            Else
                strparam &= dbac.fn_concat("strWHProp", CType(EnumDbtype.DbTypeVarChar, String), "", 0)
            End If

            'If optName.Checked = True Then
            '    strparam &= dbac.fn_concat("SortBY", CType(EnumDbtype.DbTypeVarChar, String), "ITEMNAME", 0)
            'Else
            '    strparam &= dbac.fn_concat("SortBY", CType(EnumDbtype.DbTypeVarChar, String), "ITEMCODE", 0)
            'End If

            strTable = "ItemLedger"
            strSQL = "RP_00141_S_ItemLedger"

            DSIL.Clear()
            dbac.fn_ReportDataSet(strSQL, strparam, DSIL, strTable)
            Session("DSILMulti") = DSIL
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Private Sub FillDataSet()
        Dim ReportFileName As String
        Dim hidQuery As New HiddenField
        Dim gvPIndex As Integer
        Dim GVProperties As DataList
        Dim txtpropval As TextBox
        Dim cbo_PropertyGroup As DropDownList
        Dim strPropSQL As String = ""
        Dim strTable As String = ""
        Dim strTemp As String = ""
        Dim Cmd As New OleDbCommand
        Dim Conn As New OleDbConnection
        Dim daRep As New OleDbDataAdapter

        Try
            Dim intfromFinYear As Integer

            If bolstkstmt Then
                Dim dtFrom As Date
                dtFrom = "1-Apr-" & Session("FinYear") - 1
                txtDtFrom.Value = dtFrom.ToString("dd-MMM-yyyy")
            End If

            intfromFinYear = CDate(txtDtFrom.Value).Year

            Dim intFromDateMon As Integer = CDate(txtDtFrom.Value).Month
            If intFromDateMon <= 3 Then
                intfromFinYear = intfromFinYear - 1
            End If

            Dim inttoFinYear As Integer = CDate(txtDtTo.Value).Year
            Dim intTODateMon As Integer = CDate(txtDtTo.Value).Month
            If intTODateMon <= 3 Then
                inttoFinYear = inttoFinYear - 1
            End If
            Dim intYearDiff As Integer = inttoFinYear - intfromFinYear

            DSIL = New DSItemLedger
            DSIL.Clear()


            'Conn.ConnectionString = ConfigurationManager.AppSettings("ConnectionInfo")
            'Conn.Open()
            'Cmd.Connection = Conn
            'Cmd.CommandTimeout = "2000000"
            'Cmd.CommandType = CommandType.StoredProcedure
            ''Cmd.CommandText = "RP_00141_S_ItemLedger"
            'Cmd.CommandText = "RP_00141_S_ItemLedgerNew"

            'Cmd.Parameters.Add("@FromDate", OleDbType.DBDate).Value = txtDtFrom.Value
            'Cmd.Parameters.Add("@ToDate", OleDbType.DBDate).Value = txtDtTo.Value

            'If cboBranch.SelectedValue Is Nothing Or cboStockPoint.SelectedValue Is Nothing Then Exit Sub
            'If cboBranch.SelectedValue = "-1" Or cboBranch.SelectedValue = "" Or cboStockPoint.SelectedValue = "-1" Or cboStockPoint.SelectedValue = "" Then Exit Sub

            Dim txt_Propertyusrctrl As Usr_Ctrl_SearchListVer2
            Dim txt_Propertyusrctrltxt As TextBox
            Dim txt_PartNumber As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlPartNumber"), Usr_Ctrl_SearchListVer2)
            Dim txt_ItemCode As TextBox = CType(txt_PartNumber.FindControl("txtsearch"), TextBox)
            Dim hid_ItemId As HiddenField = CType(Me.GRID.FindControl("hidItemID"), HiddenField)
            Dim txt_Item As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlItemName"), Usr_Ctrl_SearchListVer2)

            Dim txt_ItemName As TextBox = CType(txt_Item.FindControl("txtsearch"), TextBox)

            Dim hid_PartNumber As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlPartNumber"), HiddenField)
            Dim hid_ItemName As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlItemName"), HiddenField)


            txt_ItemCode.Text = hid_PartNumber.Value
            txt_ItemName.Text = hid_ItemName.Value

            GVProperties = CType(Me.GRID.FindControl("GVProperties"), DataList)
            'txt_ItemCode = CType(Me.GRID.FindControl("txtCode"), TextBox)
            'txt_ItemName = CType(Me.GRID.FindControl("txtName"), TextBox)
            cbo_PropertyGroup = CType(Me.GRID.FindControl("cboPropertyGroup"), DropDownList)

            For gvPIndex = 0 To GVProperties.Items.Count - 1
                Dim propertyvaluetxt As HiddenField = CType(GVProperties.Items(gvPIndex).FindControl("propertyvaluetxt"), HiddenField)
                txt_Propertyusrctrl = CType(GVProperties.Items(gvPIndex).FindControl("propertyvalue"), Usr_Ctrl_SearchListVer2)
                txt_Propertyusrctrltxt = CType(txt_Propertyusrctrl.FindControl("txtsearch"), TextBox)
                txt_Propertyusrctrltxt.Text = propertyvaluetxt.Value
                txt_Propertyusrctrl.UsrCtrl_AcceptChanges()
            Next

            'For gvPIndex = 0 To GVProperties.Items.Count - 1
            '    txtpropval = GVProperties.Items(gvPIndex).FindControl("propertyvalue")

            '    Dim lbl_Propertyid As HtmlGenericControl = CType(GVProperties.Items(gvPIndex).FindControl("lblpropertyid"), HtmlGenericControl)

            '    If (txtpropval.Text.Trim <> "") Then
            '        If strPropSQL > "" Then
            '            strPropSQL = strPropSQL & " AND "
            '        End If

            '        strPropSQL &= " mIP.property" & lbl_Propertyid.InnerText & " like '" & txtpropval.Text & "%' "
            '    End If
            'Next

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

            Dim strFDate As String = ""
            Dim strTDate As String = ""

            Dim intIndex As Integer
            For intIndex = 0 To intYearDiff
                strparam = ""
                ReportFileName = ""
                strparam &= dbac.fn_concat("FYear", EnumDbtype.DbTypeInteger, intfromFinYear + intIndex, 1)

                If intYearDiff = 0 Then
                    If IsDate(txtDtFrom.Value) Then
                        strparam &= dbac.fn_concat("FromDate", EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", txtDtFrom.Value), 1)
                    Else
                        strparam &= dbac.fn_concat("FromDate", EnumDbtype.DbTypeDBDate, Date.Today.ToString("dd-MMM-yyyy"), 1)
                    End If
                ElseIf intIndex = 0 Then
                    If IsDate(txtDtFrom.Value) Then
                        strparam &= dbac.fn_concat("FromDate", EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", txtDtFrom.Value), 1)
                    Else
                        strparam &= dbac.fn_concat("FromDate", EnumDbtype.DbTypeDBDate, Date.Today.ToString("dd-MMM-yyyy"), 1)
                    End If
                ElseIf intIndex <> 0 And intYearDiff <> 0 Then
                    strFDate = "01-Apr-" & intfromFinYear + intIndex
                    strparam &= dbac.fn_concat("FromDate", EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", strFDate), 1)
                End If


                If intIndex = intYearDiff Then
                    If IsDate(txtDtTo.Value) Then
                        strparam &= dbac.fn_concat("ToDate", EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", txtDtTo.Value), 1)
                    Else
                        strparam &= dbac.fn_concat("ToDate", EnumDbtype.DbTypeDBDate, Date.Today.ToString("dd-MMM-yyyy"), 1)
                    End If
                Else
                    strTDate = "31-Mar-" & intfromFinYear + intIndex + 1
                    strparam &= dbac.fn_concat("ToDate", EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", strTDate), 1)
                End If


                If cboBranch.SelectedItem.Value <> -1 Then
                    strparam &= dbac.fn_concat("BranchID", EnumDbtype.DbTypeInteger, cboBranch.SelectedItem.Value, 1)
                Else
                    strparam &= dbac.fn_concat("BranchID", EnumDbtype.DbTypeInteger, "", 1)
                End If

                If cboStockPoint.Items.Count > 0 Then
                    If cboStockPoint.SelectedItem.Value <> -1 Then
                        strparam &= dbac.fn_concat("StockPointID", EnumDbtype.DbTypeInteger, cboStockPoint.SelectedItem.Value, 1)
                    Else
                        strparam &= dbac.fn_concat("StockPointID", EnumDbtype.DbTypeInteger, "", 1)
                    End If
                Else
                    strparam &= dbac.fn_concat("StockPointID", EnumDbtype.DbTypeVarChar, "", 1)
                End If

                If Not cbo_PropertyGroup.SelectedItem Is Nothing Then
                    If cbo_PropertyGroup.SelectedItem.Text <> "Select" Then
                        strTemp = cbo_PropertyGroup.SelectedItem.Text
                    End If
                End If

                strparam &= dbac.fn_concat("PropertyGroup", EnumDbtype.DbTypeVarChar, strTemp, 1)

                If txt_ItemName.Text.Trim <> "" Then
                    strparam &= dbac.fn_concat("ItemName", EnumDbtype.DbTypeVarChar, txt_ItemName.Text.Trim, 1)
                Else
                    strparam &= dbac.fn_concat("ItemName", EnumDbtype.DbTypeVarChar, "", 1)
                End If

                If txt_ItemCode.Text.Trim <> "" Then
                    strparam &= dbac.fn_concat("ItemCode", EnumDbtype.DbTypeVarChar, txt_ItemCode.Text.Trim, 1)
                Else
                    strparam &= dbac.fn_concat("ItemCode", EnumDbtype.DbTypeVarChar, "", 1)
                End If

                If strPropSQL.Trim <> "" Then
                    strparam &= dbac.fn_concat("strWHProp", EnumDbtype.DbTypeVarChar, strPropSQL, 1)
                Else
                    strparam &= dbac.fn_concat("strWHProp", EnumDbtype.DbTypeVarChar, "", 1)
                End If

                If hid_ItemId.Value = "" Or hid_ItemId.Value = "0" Then
                    strparam &= dbac.fn_concat("ItemID", EnumDbtype.DbTypeInteger, "", 1)

                Else
                    strparam &= dbac.fn_concat("ItemID", EnumDbtype.DbTypeInteger, hid_ItemId.Value, 1)

                End If

                'If optName.Checked = True Then
                '    strparam &= dbac.fn_concat("SortBY", CType(EnumDbtype.DbTypeVarChar, String), "ITEMNAME", 0)
                'Else
                '    strparam &= dbac.fn_concat("SortBY", CType(EnumDbtype.DbTypeVarChar, String), "ITEMCODE", 0)
                'End If
                strparam &= dbac.fn_concat("Status", EnumDbtype.DbTypeInteger, cboStatus.SelectedItem.Value, 0)

                'strparam &= dbac.fn_concat("SerialNo_Type", EnumDbtype.DbTypeInteger, cboSerialNoType.SelectedItem.Value, 0)

                strSQL = "RP_00141_S_ItemLedger_MultiYear"

                dbac.fn_ReportDataSet(strSQL, strparam, DSIL, "ItemLedger", 900)
                'Session("dsBL") = dsBL
                'If intfromFinYear < CInt(Session("FinYear")) Then
                '    If ((intfromFinYear + intIndex) = CInt(Session("FinYear"))) Then
                '        Exit For
                '    End If
                'ElseIf inttoFinYear > CInt(Session("FinYear")) Then
                '    If ((CInt(Session("FinYear"))) + intIndex) = inttoFinYear Then
                '        Exit For
                '    End If
                'End If
                If ((intfromFinYear + intIndex) = inttoFinYear) Then
                    Exit For
                End If

            Next
            'strTable = "ItemLedger"

            'DSIL.Clear()
            'daRep.SelectCommand = Cmd
            'daRep.Fill(DSIL, strTable)

            Session("DSILMulti") = DSIL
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
            cboSerialNoType.SelectedValue = -1
            db_loaddropdown()
            cboBranch.SelectedValue = Session("BranchId")
            db_LoadStockPoints()

            'If cboStockPoint.Items.Count > 0 Then
            '    cboStockPoint.SelectedValue = -1
            'End If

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
            chkOnNewPage.Checked = False
            SetDefaultDate()
            EnableControls()
            Session("MILG_Report") = Nothing
            ItemLedger.ReportSource = Nothing
            ItemLedger.DataBind()
            'Response.Redirect(Request.RawUrl)
            Response.Redirect("../Reports/RP_MultiYearItemLedger.aspx")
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
            'Report is kept in Session("MILG_Report") for paging - do not dispose it here
            'crReportDocument.Close()
            'crReportDocument.Dispose()

            GC.Collect()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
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
        dbac.ModuleId = ModuleRights.ModuleEnumtype.RP_ITEMLEDGER
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)

        Dim ArSQL As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim ArTblNm As ArrayList = New ArrayList()
        Dim strparam As String = ""
        modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
        dsUR = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
    End Sub
End Class
