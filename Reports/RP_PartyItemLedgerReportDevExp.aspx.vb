Imports System.Data
Imports System.Globalization
Imports DevExpress.Web
Imports DevExpress.XtraPrinting
Imports DevExpress.XtraExport
Imports DevExpress.XtraPrinting.PrintableComponentLink
Imports DBAccess.DBAccess
Imports DevExpress.Data
Imports System.Web.UI.WebControls
Imports System.Web.UI
Imports System.Data.OleDb
Imports DevExpress.Export

Partial Class Reports_RP_PartyItemLedgerReportDevExp
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim ArSQL As ArrayList = New ArrayList()
    Dim ArParam As ArrayList = New ArrayList()
    Dim ArTblNm As ArrayList = New ArrayList()
    Dim dsRights As New DataSet
    Dim ostrdateTime As String
    Dim strPGroup As String
    Dim strItemName As String
    Dim strPartNo As String
    Dim strBranch As String
    Dim strStockPoint As String
    Dim intStockPointID As Integer
    Dim ostrTitle As String
    Dim dsUR As New DataSet
    Dim strparam As String
    Dim DSIL As DataSet
    Dim dv As New DataView
    Dim strSQL As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim bolDrillDown As Boolean = False
        Dim txt_PartNumber As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlPartNumber"), Usr_Ctrl_SearchListVer2)
        Dim txt_ItemCode As TextBox = CType(txt_PartNumber.FindControl("txtsearch"), TextBox)
        Dim hid_PartNumber As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlPartNumber"), HiddenField)
        Dim hid_ItemId As HiddenField = CType(Me.GRID.FindControl("hidItemID"), HiddenField)
        Dim ds As DataSet

        Try

            If hid_PartNumber.Value = "" Then
                hid_ItemId.Value = ""
            End If

            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If

            lblerrmsg.Text = ""

            ClientScript.RegisterStartupScript(Me.GetType(), "txtDtFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDtFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
            ClientScript.RegisterStartupScript(Me.GetType(), "txtDtTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDtTo',ifFormat:'dd-M-y',button:'btndtto',singleClick:false});</SCRIPT>")

            hidSupplier.Value = usrctrlSupplier.UsrCtrlText
            hidSupplierID.Value = usrctrlSupplier.UsrCtrlValue
            usrctrlSupplier.UsrCtrl_AcceptChanges()

            ostrTitle = "Party Item Ledger Report"
            Page.Title = ostrTitle

            DSIL = New DSItemLedger
            ostrdateTime = dbac.fn_LocalDt(Session("offset"))
            If Not Page.IsPostBack Then
                Me.ClientScript.RegisterStartupScript(Me.GetType, "Name", "<script language='javascript'>fnLedgerType();</script>")
                sb_ModuleDet()
                sb_Rights()
                chkFilters.Checked = True
                gv_POPendingDetails.DataSourceID = ""
                Call db_loaddropdown()
                Call EnableControls()
                cboBranch.SelectedValue = Session("branchid")
                SetDefaultDate()

                If Not (Request.QueryString("BranchID")) Is Nothing Then
                    cboBranch.SelectedValue = Request.QueryString("BranchID")
                End If
                db_LoadStockPoints()

                If Not (Request.QueryString("StockPointID")) Is Nothing Then
                    cboStockPoint.SelectedValue = Request.QueryString("StockPointID")
                End If
                Dim strparam As String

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
                End If
            Else
                If Not Session("DS_PartyLadger") Is Nothing Then
                    sb_LoadReport()
                End If
            End If
            If chkFilters.Checked = True Then
                PnlDateFilter.Style.Add("display", "table-cell")
                PanelDateFilter2.Style.Add("display", "table-cell")
                PanelDateFilter3.Style.Add("display", "table-cell")
                PanelDateFilter4.Style.Add("display", "table-cell")
                'panelDateFilter5.Style.Add("display", "table-cell")
                'PanelDatefilter6.Style.Add("display", "table-cell")
                'PanelDatefilter7.Style.Add("display", "table-cell")
                'PanelDatefilter8.Style.Add("display", "table-cell")
                chkFilters.Checked = True
            End If
            EnableControls()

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
                'dbac.sb_SelectInList(cboBranch, -1)
                cboBranch.Items(0).Text = "All"
            End If
            uplBranch.Update()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Private Sub EnableControls()
        'If cboBranch.SelectedItem.Value = -1 Then
        '    cboStockPoint.Enabled = False
        '    cboStockPoint.Items.Clear()
        'Else
        '    If cboStockPoint.Items.Count < 3 Then
        '        If cboStockPoint.Items.Count = 2 Then
        '            cboStockPoint.SelectedIndex = 1
        '        End If
        '        cboStockPoint.Enabled = False
        '    Else
        '        cboStockPoint.Enabled = True
        '    End If
        'End If


        If cboBranch.SelectedItem.Value = -1 Then
            cboStockPoint.Enabled = False
            'cboStockPoint.Items.Clear()
            cboStockPoint.SelectedIndex = 0
        Else
            If cboStockPoint.Items.Count > 2 Then
                cboStockPoint.Enabled = True
            Else
                cboStockPoint.Enabled = False
            End If
        End If

        uplBranch.Update()
        UplStockPoint.Update()
    End Sub
    Private Sub db_LoadStockPoints()
        Try
            Dim stringparam As String
            Dim ds As New DataSet

            cboStockPoint.Items.Clear()
            'If cboBranch.SelectedItem.Value > 0 Then
            stringparam = "Branch$200$" & cboBranch.SelectedValue
            ds = dbac.fn_sp_DataSet("sp_00891_s_StockPoint", stringparam)
            If Not ds Is Nothing Then
                dbac.sb_SelectInAssign_SI(cboStockPoint, "Name", "StockPointID", ds.Tables(0))
                cboStockPoint.Items(0).Text = "All"
            End If
            UplStockPoint.Update()
            'End If
        Catch ex As Exception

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

        dteFrom = "1-Apr-" & Session("FinYear")
        If Year(CDate(ostrdateTime)) <> Session("FinYear") Then
            dteTo = "31-Mar-" & Session("FinYear") + 1
        Else
            dteTo = ostrdateTime
        End If

        txtDtFrom.Text = dteFrom.ToString("dd-MMM-yyyy")
        txtDtTo.Text = dteTo.ToString("dd-MMM-yyyy")

        hidFinStartDate.Value = txtDtFrom.Text
        hidFinEndDate.Value = txtDtTo.Text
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
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.PartyItemLedgerReport_DevExp
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)

        Dim ArSQL As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim ArTblNm As ArrayList = New ArrayList()
        Dim strparam As String = ""
        modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
        dsUR = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
    End Sub

    'Private Sub FillDataSet()
    '    Dim ReportFileName As String
    '    Dim hidQuery As New HiddenField
    '    Dim gvPIndex As Integer
    '    Dim GVProperties As DataList
    '    Dim txtpropval As TextBox
    '    Dim cbo_PropertyGroup As DropDownList
    '    Dim strPropSQL As String = ""
    '    Dim strTable As String = ""
    '    Dim strTemp As String = ""
    '    Dim Cmd As New OleDbCommand
    '    Dim Conn As New OleDbConnection
    '    Dim daRep As New OleDbDataAdapter

    '    Try
    '        Dim intfromFinYear As Integer = CDate(txtDtFrom.Value).Year
    '        Dim inttoFinYear As Integer = CDate(txtDtTo.Value).Year
    '        Dim intYearDiff As Integer = inttoFinYear - intfromFinYear


    '        Dim txt_Propertyusrctrl As Usr_Ctrl_SearchListVer2
    '        Dim txt_Propertyusrctrltxt As TextBox
    '        Dim txt_PartNumber As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlPartNumber"), Usr_Ctrl_SearchListVer2)
    '        Dim txt_ItemCode As TextBox = CType(txt_PartNumber.FindControl("txtsearch"), TextBox)
    '        Dim txt_Item As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlItemName"), Usr_Ctrl_SearchListVer2)
    '        Dim hid_ItemId As HiddenField = CType(Me.GRID.FindControl("hidItemID"), HiddenField)
    '        Dim txt_ItemName As TextBox = CType(txt_Item.FindControl("txtsearch"), TextBox)

    '        Dim hid_PartNumber As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlPartNumber"), HiddenField)
    '        Dim hid_ItemName As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlItemName"), HiddenField)


    '        txt_ItemCode.Text = hid_PartNumber.Value
    '        txt_ItemName.Text = hid_ItemName.Value

    '        GVProperties = CType(Me.GRID.FindControl("GVProperties"), DataList)
    '        'txt_ItemCode = CType(Me.GRID.FindControl("txtCode"), TextBox)
    '        'txt_ItemName = CType(Me.GRID.FindControl("txtName"), TextBox)
    '        cbo_PropertyGroup = CType(Me.GRID.FindControl("cboPropertyGroup"), DropDownList)

    '        For gvPIndex = 0 To GVProperties.Items.Count - 1
    '            Dim propertyvaluetxt As HiddenField = CType(GVProperties.Items(gvPIndex).FindControl("propertyvaluetxt"), HiddenField)
    '            txt_Propertyusrctrl = CType(GVProperties.Items(gvPIndex).FindControl("propertyvalue"), Usr_Ctrl_SearchListVer2)
    '            txt_Propertyusrctrltxt = CType(txt_Propertyusrctrl.FindControl("txtsearch"), TextBox)
    '            txt_Propertyusrctrltxt.Text = propertyvaluetxt.Value
    '            txt_Propertyusrctrl.UsrCtrl_AcceptChanges()
    '        Next

    '        'For gvPIndex = 0 To GVProperties.Items.Count - 1
    '        '    txtpropval = GVProperties.Items(gvPIndex).FindControl("propertyvalue")

    '        '    Dim lbl_Propertyid As HtmlGenericControl = CType(GVProperties.Items(gvPIndex).FindControl("lblpropertyid"), HtmlGenericControl)

    '        '    If (txtpropval.Text.Trim <> "") Then
    '        '        If strPropSQL > "" Then
    '        '            strPropSQL = strPropSQL & " AND "
    '        '        End If

    '        '        strPropSQL &= " mIP.property" & lbl_Propertyid.InnerText & " like '" & txtpropval.Text & "%' "
    '        '    End If
    '        'Next

    '        For gvPIndex = 0 To GVProperties.Items.Count - 1
    '            Dim propertyvaluetxt As HiddenField = CType(GVProperties.Items(gvPIndex).FindControl("propertyvaluetxt"), HiddenField)
    '            Dim lbl_Propertyid As HtmlGenericControl = CType(GVProperties.Items(gvPIndex).FindControl("lblpropertyid"), HtmlGenericControl)
    '            Dim lbl_name As HtmlGenericControl = CType(GVProperties.Items(gvPIndex).FindControl("lblname"), HtmlGenericControl)

    '            If (propertyvaluetxt.Value.Trim <> "") Then

    '                If strPropSQL.Trim <> "" Then
    '                    strPropSQL = strPropSQL & " And "
    '                End If
    '                strPropSQL &= "  mIP.property" & lbl_Propertyid.InnerText & " = '" & propertyvaluetxt.Value & "' "
    '            End If
    '        Next

    '        Dim strFDate As String = ""
    '        Dim strTDate As String = ""

    '        Dim intIndex As Integer
    '        For intIndex = 0 To intYearDiff
    '            strparam = ""
    '            ReportFileName = ""
    '            strparam &= dbac.fn_concat("FYear", EnumDbtype.DbTypeInteger, intfromFinYear + intIndex, 1)

    '            If intYearDiff = 0 Then
    '                If IsDate(txtDtFrom.Value) Then
    '                    strparam &= dbac.fn_concat("FromDate", EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", txtDtFrom.Value), 1)
    '                Else
    '                    strparam &= dbac.fn_concat("FromDate", EnumDbtype.DbTypeDBDate, Date.Today.ToString("dd-MMM-yyyy"), 1)
    '                End If
    '            ElseIf intIndex = 0 Then
    '                If IsDate(txtDtFrom.Value) Then
    '                    strparam &= dbac.fn_concat("FromDate", EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", txtDtFrom.Value), 1)
    '                Else
    '                    strparam &= dbac.fn_concat("FromDate", EnumDbtype.DbTypeDBDate, Date.Today.ToString("dd-MMM-yyyy"), 1)
    '                End If
    '            ElseIf intIndex <> 0 And intYearDiff <> 0 Then
    '                strFDate = "01-Apr-" & intfromFinYear + intIndex
    '                strparam &= dbac.fn_concat("FromDate", EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", strFDate), 1)
    '            End If


    '            If intIndex = intYearDiff Then
    '                If IsDate(txtDtTo.Value) Then
    '                    strparam &= dbac.fn_concat("ToDate", EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", txtDtTo.Value), 1)
    '                Else
    '                    strparam &= dbac.fn_concat("ToDate", EnumDbtype.DbTypeDBDate, Date.Today.ToString("dd-MMM-yyyy"), 1)
    '                End If
    '            Else
    '                strTDate = "31-Mar-" & intfromFinYear + intIndex + 1
    '                strparam &= dbac.fn_concat("ToDate", EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", strTDate), 1)
    '            End If


    '            If cboBranch.SelectedItem.Value <> -1 Then
    '                strparam &= dbac.fn_concat("BranchID", EnumDbtype.DbTypeInteger, cboBranch.SelectedItem.Value, 1)
    '            Else
    '                strparam &= dbac.fn_concat("BranchID", EnumDbtype.DbTypeInteger, "", 1)
    '            End If

    '            If cboStockPoint.Items.Count > 0 Then
    '                If cboStockPoint.SelectedItem.Value <> -1 Then
    '                    strparam &= dbac.fn_concat("StockPointID", EnumDbtype.DbTypeInteger, cboStockPoint.SelectedItem.Value, 1)
    '                Else
    '                    strparam &= dbac.fn_concat("StockPointID", EnumDbtype.DbTypeInteger, "", 1)
    '                End If
    '            Else
    '                strparam &= dbac.fn_concat("StockPointID", EnumDbtype.DbTypeVarChar, "", 1)
    '            End If

    '            If Not cbo_PropertyGroup.SelectedItem Is Nothing Then
    '                If cbo_PropertyGroup.SelectedItem.Text <> "Select" Then
    '                    strTemp = cbo_PropertyGroup.SelectedItem.Text
    '                End If
    '            End If

    '            strparam &= dbac.fn_concat("PropertyGroup", EnumDbtype.DbTypeVarChar, strTemp, 1)

    '            If txt_ItemName.Text.Trim <> "" Then
    '                strparam &= dbac.fn_concat("ItemName", EnumDbtype.DbTypeVarChar, txt_ItemName.Text.Trim, 1)
    '            Else
    '                strparam &= dbac.fn_concat("ItemName", EnumDbtype.DbTypeVarChar, "", 1)
    '            End If

    '            If txt_ItemCode.Text.Trim <> "" Then
    '                strparam &= dbac.fn_concat("ItemCode", EnumDbtype.DbTypeVarChar, txt_ItemCode.Text.Trim, 1)
    '            Else
    '                strparam &= dbac.fn_concat("ItemCode", EnumDbtype.DbTypeVarChar, "", 1)
    '            End If

    '            If strPropSQL.Trim <> "" Then
    '                strparam &= dbac.fn_concat("strWHProp", EnumDbtype.DbTypeVarChar, strPropSQL, 1)
    '            Else
    '                strparam &= dbac.fn_concat("strWHProp", EnumDbtype.DbTypeVarChar, "", 1)
    '            End If

    '            If hid_ItemId.Value = "" Or hid_ItemId.Value = "0" Then
    '                strparam &= dbac.fn_concat("ItemID", EnumDbtype.DbTypeInteger, "", 1)

    '            Else
    '                strparam &= dbac.fn_concat("ItemID", EnumDbtype.DbTypeInteger, hid_ItemId.Value, 1)

    '            End If

    '            'If optName.Checked = True Then
    '            '    strparam &= dbac.fn_concat("SortBY", CType(EnumDbtype.DbTypeVarChar, String), "ITEMNAME", 0)
    '            'Else
    '            '    strparam &= dbac.fn_concat("SortBY", CType(EnumDbtype.DbTypeVarChar, String), "ITEMCODE", 0)
    '            'End If
    '            strparam &= dbac.fn_concat("Status", EnumDbtype.DbTypeInteger, cboStatus.SelectedItem.Value, 1)

    '            strparam &= dbac.fn_concat("LedgerType", EnumDbtype.DbTypeInteger, cboLedgerType.SelectedValue, 1)

    '            strparam &= dbac.fn_concat("LedgerName", EnumDbtype.DbTypeInteger, hidSupplierID.Value, 0)

    '            'strparam &= dbac.fn_concat("SerialNo_Type", EnumDbtype.DbTypeInteger, cboSerialNoType.SelectedItem.Value, 0)

    '            DSIL = dbac.fn_sp_DataSetTblNm("USP_10068_S_PartyItemLedger", strparam, "ItemLedger")

    '            If Not DSIL Is Nothing Then
    '                Session("DSIL") = DSIL
    '            End If
    '            If ((intfromFinYear + intIndex) = CInt(Session("FinYear"))) Then
    '                Exit For
    '            End If
    '        Next

    '    Catch ex As Exception
    '        lblerrmsg.Text = ex.Message
    '    End Try
    'End Sub

    Private Sub sb_LoadReport()
        Try

            If Not Session("DS_PartyLadger") Is Nothing Then
                gv_POPendingDetails.DataSource = Session("DS_PartyLadger")
                gv_POPendingDetails.DataBind()

            End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Private Sub sb_Load()
        Dim hidQuery As New HiddenField
        Dim gvPIndex As Integer
        Dim GVProperties As DataList
        Dim cbo_PropertyGroup As DropDownList
        Dim strPropSQL As String = ""
        Dim strTable As String = ""
        Dim strTemp As String = ""

        Try
            Session("DS_PartyLadger") = Nothing
            Dim intfromFinYear As Integer = CDate(txtDtFrom.Text).Year
            Dim inttoFinYear As Integer = CDate(txtDtTo.Text).Year

            Dim intFromDateMon As Integer = CDate(txtDtFrom.Text).Month
            Dim intTODateMon As Integer = CDate(txtDtTo.Text).Month
            If intFromDateMon <= 3 Then
                intfromFinYear = intfromFinYear - 1
            End If
            If intTODateMon <= 3 Then
                inttoFinYear = inttoFinYear - 1
            End If


            Dim txt_Propertyusrctrl As Usr_Ctrl_SearchListVer2
            Dim txt_Propertyusrctrltxt As TextBox
            Dim txt_PartNumber As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlPartNumber"), Usr_Ctrl_SearchListVer2)
            Dim txt_ItemCode As TextBox = CType(txt_PartNumber.FindControl("txtsearch"), TextBox)
            Dim txt_Item As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlItemName"), Usr_Ctrl_SearchListVer2)
            Dim hid_ItemId As HiddenField = CType(Me.GRID.FindControl("hidItemID"), HiddenField)
            Dim txt_ItemName As TextBox = CType(txt_Item.FindControl("txtsearch"), TextBox)

            Dim hid_PartNumber As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlPartNumber"), HiddenField)
            Dim hid_ItemName As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlItemName"), HiddenField)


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

            Dim strFDate As String = ""
            Dim strTDate As String = ""

            Dim intYearDiff As Integer = inttoFinYear - intfromFinYear
            Dim intIndex As Integer
            For intIndex = 0 To intYearDiff
                strparam = ""
                strparam &= dbac.fn_concat("FYear", EnumDbtype.DbTypeInteger, intfromFinYear + intIndex, 1)

                If intYearDiff = 0 Then
                    If IsDate(txtDtFrom.Text) Then
                        strparam &= dbac.fn_concat("FromDate", EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", txtDtFrom.Text), 1)
                    Else
                        strparam &= dbac.fn_concat("FromDate", EnumDbtype.DbTypeDBDate, Date.Today.ToString("dd-MMM-yyyy"), 1)
                    End If
                ElseIf intIndex = 0 Then
                    If IsDate(txtDtFrom.Text) Then
                        strparam &= dbac.fn_concat("FromDate", EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", txtDtFrom.Text), 1)
                    Else
                        strparam &= dbac.fn_concat("FromDate", EnumDbtype.DbTypeDBDate, Date.Today.ToString("dd-MMM-yyyy"), 1)
                    End If
                ElseIf intIndex <> 0 And intYearDiff <> 0 Then
                    strFDate = "01-Apr-" & intfromFinYear + intIndex
                    strparam &= dbac.fn_concat("FromDate", EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", strFDate), 1)
                End If


                If intIndex = intYearDiff Then
                    If IsDate(txtDtTo.Text) Then
                        strparam &= dbac.fn_concat("ToDate", EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", txtDtTo.Text), 1)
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
                strparam &= dbac.fn_concat("Status", EnumDbtype.DbTypeInteger, cboStatus.SelectedItem.Value, 1)

                strparam &= dbac.fn_concat("SerialNo_Type", EnumDbtype.DbTypeInteger, cboSerialNoType.SelectedItem.Value, 1)

                strparam &= dbac.fn_concat("LedgerType", EnumDbtype.DbTypeInteger, cboLedgerType.SelectedValue, 1)

                strparam &= dbac.fn_concat("LedgerName", EnumDbtype.DbTypeInteger, hidSupplierID.Value, 0)

                'strparam &= dbac.fn_concat("SerialNo_Type", EnumDbtype.DbTypeInteger, cboSerialNoType.SelectedItem.Value, 0)
                strSQL = "USP_10068_S_PartyItemLedger_DevExp"
                dbac.fn_ReportDataSet(strSQL, strparam, DSIL, "ItemLedger", 500)

                If ((intfromFinYear + intIndex) = CInt(Session("FinYear"))) Then
                    Exit For
                End If
            Next

            If Not DSIL Is Nothing Then
                If DSIL.Tables.Count > 0 Then
                    Session("DS_PartyLadger") = DSIL
                End If
            End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            Dim i As Integer
            Call sb_Load()
            sb_LoadReport()

            If cboLedgerType.SelectedValue = 0 Then
                PnlData.Style.Add("display", "none")
                Pnlname.Style.Add("display", "none")
            Else
                PnlData.Style.Add("display", "table-cell")
                Pnlname.Style.Add("display", "table-cell")
            End If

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

            usrctrlSupplier.UsrCtrlText = hidSupplier.Value
            usrctrlSupplier.UsrCtrlValue = hidSupplierID.Value
            usrctrlSupplier.UsrCtrl_AcceptChanges()
            udppnlgrdPopendingctrl.Update()
            uplFilter.Update()
            pnlPendingPoDetails.Style.Add("width", hdnScreenwid.Value + "px")
            gv_POPendingDetails.FilterExpression = String.Empty
            gv_POPendingDetails.ExpandAll()
            gv_POPendingDetails.CollapseAll()
            gv_POPendingDetails.ClearSort()
            gv_POPendingDetails.DetailRows.CollapseAllRows()
            gv_POPendingDetails.FilterEnabled = False
            gv_POPendingDetails.PageIndex = 0
            'cboEMode.SelectedValue = 1
            cboExport.SelectedValue = 1
            For i = 0 To gv_POPendingDetails.Columns.Count - 1
                gv_POPendingDetails.Columns(i).Visible = True
            Next
            For i = 0 To gv_POPendingDetails.Columns.Count - 1
                gv_POPendingDetails.Columns(i).Visible = True
                gv_POPendingDetails.Columns(i).VisibleIndex = i
            Next

            For Each column As GridViewColumn In gv_POPendingDetails.Columns
                Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
                If col IsNot Nothing Then
                    For inti As Integer = 0 To gv_POPendingDetails.VisibleRowCount - 1
                        Dim value As Object = gv_POPendingDetails.GetRowValues(inti, col.FieldName)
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

            'ddlAgainst_SelectedIndexChanged(sender, e)
        Catch ex As Exception


        End Try
    End Sub

    Public Sub sesspost(ByVal sender As Object, ByVal e As EventArgs) Handles Hid_postback.ValueChanged
        Try
            db_LoadStockPoints()
            Call EnableControls()

            If cboLedgerType.SelectedValue = 0 Then
                PnlData.Style.Add("display", "none")
                Pnlname.Style.Add("display", "none")
            Else
                PnlData.Style.Add("display", "table-cell")
                Pnlname.Style.Add("display", "table-cell")
            End If

            uplBranch.Update()
            UplStockPoint.Update()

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

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Try

            Dim i As Integer
            SetDefaultDate()
            Session("DS_PartyLadger") = Nothing
            gv_POPendingDetails.DataSource = Nothing
            gv_POPendingDetails.DataBind()
            cboExport.SelectedValue = 1
            hidcustomerid.Value = ""
            hidSupplier.Value = ""
            usrctrlSupplier.UsrCtrlText = ""
            usrctrlSupplier.UsrCtrl_AcceptChanges()
            gv_POPendingDetails.FilterExpression = String.Empty
            gv_POPendingDetails.ExpandAll()
            gv_POPendingDetails.CollapseAll()
            gv_POPendingDetails.ClearSort()
            gv_POPendingDetails.PageIndex = 0
            gv_POPendingDetails.DetailRows.CollapseAllRows()
            gv_POPendingDetails.FilterEnabled = False
            For i = 0 To gv_POPendingDetails.Columns.Count - 1
                gv_POPendingDetails.Columns(i).Visible = True
            Next
            For i = 0 To gv_POPendingDetails.Columns.Count - 1
                gv_POPendingDetails.Columns(i).Visible = True
                gv_POPendingDetails.Columns(i).VisibleIndex = i
            Next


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
            SetDefaultDate()
            EnableControls()
            usrctrlSupplier.UsrCtrlText = ""
            usrctrlSupplier.UsrCtrlValue = 0
            usrctrlSupplier.UsrCtrl_AcceptChanges()
            hidSupplier.Value = ""
            hidSupplierID.Value = ""
            cboLedgerType.SelectedValue = 0
            cboStatus.SelectedValue = 1

            If cboLedgerType.SelectedValue = 0 Then
                PnlData.Style.Add("display", "none")
                Pnlname.Style.Add("display", "none")
            Else
                PnlData.Style.Add("display", "table-cell")
                Pnlname.Style.Add("display", "table-cell")
            End If

            'If ddlAgainst.SelectedValue = "2" Then
            '    panelQNo.Style.Add("display", "table-cell")
            '    pnlQno.Update()
            'Else
            '    panelQNo.Style.Add("display", "none")
            '    pnlQno.Update()
            'End If
            'UpdatePanelSecond.Update()
            udppnlgrdPopendingctrl.Update()
            uplFilter.Update()
            uplBranch.Update()
            UplStockPoint.Update()
            'udpVouFrom.Update()
            'udpVouTo.Update()

            pnlPendingPoDetails.Style.Add("width", hdnScreenwid.Value + "px")

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub gv_POPendingDetails_CustomColumnDisplayText(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewColumnDisplayTextEventArgs) Handles gv_POPendingDetails.CustomColumnDisplayText
        Dim HiIn As CultureInfo = New CultureInfo("HI-In")

        If e.Value Is DBNull.Value Then
            If e.Column.FieldName = "Rate" Or e.Column.FieldName = "Amount" Then
                e.DisplayText = "0.00"
            End If
        Else
            If e.Column.FieldName = "Rate" Or e.Column.FieldName = "Amount" Then
                Dim price As Decimal = Convert.ToDecimal(e.Value)
                Dim Pre As Int16 = e.Value.ToString.IndexOf(".") + 1
                If e.Value = "0" Then
                    e.DisplayText = "0.00"
                Else
                    If e.Value.ToString.Substring(Pre) = "0000" Or Pre = 0 Then
                        e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)
                    Else
                        If e.Value.ToString.Substring(Pre + 1) = "0" Or e.Value.ToString.Substring(Pre + 1) = "" Then
                            e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                        Else
                            e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", price)
                        End If
                    End If
                End If
            End If
        End If

    End Sub

    Protected Sub btn_export_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_export.Click
        Try
            'If Not Session("DS_PartyLadger") Is Nothing Then
            Dim strSubscriber As String = ""
            Dim Strheading As String = ""
            Dim strReportName As String = ""
            Dim expDate As String = ""
            Dim ds As New System.Data.DataSet

            strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchId"), 0)

            ds = dbac.fn_sp_DataSet("USP_S_10067_S_CompanyaddressExport", strparam)

            If ds.Tables(0).Rows().Count > 0 Then
                If ds.Tables(0).Rows(0)("ComanyName") <> "" Then
                    strSubscriber &= ds.Tables(0).Rows(0)("ComanyName")
                End If
                If ds.Tables(0).Rows(0)("Address1") <> "" And ds.Tables(0).Rows(0)("Address2") <> "" Then
                    Strheading = ds.Tables(0).Rows(0)("Address1") & "," & ds.Tables(0).Rows(0)("Address2")
                ElseIf ds.Tables(0).Rows(0)("Address1") = "" And ds.Tables(0).Rows(0)("Address2") <> "" Then
                    Strheading = ds.Tables(0).Rows(0)("Address2")
                ElseIf ds.Tables(0).Rows(0)("Address1") <> "" And ds.Tables(0).Rows(0)("Address2") = "" Then
                    Strheading = ds.Tables(0).Rows(0)("Address1")
                End If
                If ds.Tables(0).Rows(0)("City") <> "" And ds.Tables(0).Rows(0)("Pincode") <> "" Then
                    Strheading &= "\par " & ds.Tables(0).Rows(0)("City") & "-" & ds.Tables(0).Rows(0)("Pincode")
                ElseIf ds.Tables(0).Rows(0)("City") = "" And ds.Tables(0).Rows(0)("Pincode") <> "" Then
                    Strheading &= "\par " & ds.Tables(0).Rows(0)("Pincode")
                ElseIf ds.Tables(0).Rows(0)("City") <> "" And ds.Tables(0).Rows(0)("Pincode") = "" Then
                    Strheading &= "\par " & ds.Tables(0).Rows(0)("City")
                End If
            End If

            strReportName = "Party Item Ledger - Dev Exp"

            If txtDtFrom.Text <> "" And txtDtTo.Text <> "" Then
                expDate &= " Date From : " + txtDtFrom.Text + " and Date To : " + txtDtTo.Text + ", "
            ElseIf txtDtFrom.Text <> "" Then
                expDate &= " Date From : " + txtDtFrom.Text + ", "
            ElseIf txtDtTo.Text <> "" Then
                expDate &= " Date To : " + txtDtTo.Text + ", "
            End If

            expDate &= "Branch : " & cboBranch.SelectedItem.Text + ", "

            expDate &= "Stock Point : " & cboStockPoint.SelectedItem.Text + ", "

            expDate &= "Status : " + cboStatus.SelectedItem.Text + ", "

            expDate &= "Serial No Type : " + cboSerialNoType.SelectedItem.Text + ", "

            expDate &= "For : " + cboLedgerType.SelectedItem.Text + ", "

            If cboLedgerType.SelectedValue <> "0" Then
                expDate &= "Name : " + hidSupplier.Value + "."
            End If

            Dim ReportHeader As String

            ReportHeader = "{\rtf1\ansi\ansicpg1252\deff0\deflang1033{\fonttbl{\f0\fnil\fcharset0 Times New Roman;}}\viewkind4\uc1\pard\qc\b\fs28 " & strSubscriber & "\fs32\par\b0\fs22 " & Strheading & "\par\fs10\par\b\fs24 " & strReportName & "\par\b0\fs20\par " & expDate & " \par\par}"

            gvexp_PendingPo.ReportHeader = ReportHeader

            If cboExport.SelectedValue = 1 Then
                gvexp_PendingPo.Landscape = True
                gvexp_PendingPo.PageHeader.Right = String.Format("{0} {1}", DateTime.Now.ToString("dd-MMM-yyyy"), DateTime.Now.ToString(" h:mm tt"))
                gvexp_PendingPo.PageFooter.Right = "[Page # of Pages #]"
                gvexp_PendingPo.WritePdfToResponse()
            ElseIf cboExport.SelectedValue = 2 Then

                gvexp_PendingPo.WriteXlsToResponse(New DevExpress.XtraPrinting.XlsExportOptionsEx() With {.ExportType = ExportType.WYSIWYG, .Suppress256ColumnsWarning = True})

            End If
            'End If

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub gv_POPendingDetails_CustomGroupDisplayText(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewColumnDisplayTextEventArgs) Handles gv_POPendingDetails.CustomGroupDisplayText
        If e.Column.FieldName = "Date" Then
            e.DisplayText = Convert.ToDateTime(e.Value).ToString("dd-MMM-yyyy")
        End If
    End Sub

    'Protected Sub gv_POPendingDetails_HtmlRowPrepared(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewTableRowEventArgs) Handles gv_POPendingDetails.HtmlRowPrepared

    '    Dim Status As String = e.GetValue("Transaction")
    '    If Status = "Pur.Inw" Or Status = "DC.Pur" Or Status = "DCP.Rtn" Or Status = "Pur.Rtn" Or Status = "Adh.Out" Or Status = "Adh.In" Then
    '        e.Row.BackColor = System.Drawing.Color.Tomato
    '        e.Row.ForeColor = System.Drawing.Color.Aqua
    '    End If

    'End Sub

    Protected Sub gv_POPendingDetails_HtmlDataCellPrepared(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewTableDataCellEventArgs) Handles gv_POPendingDetails.HtmlDataCellPrepared

        Dim Status As String = e.GetValue("Transaction")
        If Status = "Pur.Inw" Or Status = "DC.Pur" Or Status = "Adh.In" Or Status = "Dlvy.Rtn" Or Status = "Sal.Rtn" Or Status = "In.SP" Or Status = "In.Br" Or Status = "Sp.Rtn" Or Status = "Stk (+)" Or Status = "Prd.Rtn" Or Status = "FGRN" Or Status = "Itm.Con (+)" Then
            e.Cell.ForeColor = System.Drawing.Color.Red
        End If

    End Sub

End Class
