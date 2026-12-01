Imports System.Data
Imports CrystalDecisions.CrystalReports.Engine
Imports System.Globalization

Partial Class Reports_RP_SalesPerformance
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim crReportDocument As New ReportDocument()
    Dim ReportFileName As String
    Dim modRights As New ModuleRights
    Dim dsUR As New DataSet

    Private Sub sbFillCombo()
        Dim dsCombos As DataSet
        Dim alSQL As New ArrayList
        Dim alParam As New ArrayList
        Dim alTblNm As New ArrayList
        Try
            alSQL.Add("SP_02104_S_Branches")
            alParam.Add("")
            alTblNm.Add("Branches")

            alSQL.Add("SP_00191_S_Properties")
            alParam.Add("")
            alTblNm.Add("Properties")

            dsCombos = dbac.fn_sp_DataSetTblNm(alSQL, alParam, alTblNm)
            If Not dsCombos Is Nothing Then
                dbac.sb_SelectInAssign(cboBranch, "Name", "BranchID", dsCombos.Tables("Branches"))
                Dim lstBrItem As ListItem = cboBranch.Items.FindByValue("-1")

                If Not lstBrItem Is Nothing Then
                    cboBranch.Items.Remove(lstBrItem)
                    If cboBranch.Items.Count < 1 Then
                        cboOn.Items.Remove(cboOn.Items.FindByValue("-1"))
                    End If

                    lstBrItem.Text = "All"
                    cboBranch.Items.Insert(0, lstBrItem)
                End If
            End If

            For intLoop As Integer = 0 To dsCombos.Tables("Properties").Rows.Count - 1
                cboOn.Items.Add(New ListItem(dsCombos.Tables("Properties").Rows(intLoop)("Name"), dsCombos.Tables("Properties").Rows(intLoop)("PropertyID")))
            Next
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim txtExecutive As TextBox
        Dim txtCustomer As TextBox
        Dim strdatime As String

        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If

        If Not Page.IsPostBack Then
            sb_ModuleDet()
            sb_Rights()

            sbFillCombo()
            ScriptManager1.SetFocus(cboOn)

            If Session("isSupervisor") = False Then
                hidIsSuperVisor.Value = "0"
                cboBranch.SelectedValue = Session("BranchID")
            Else
                hidIsSuperVisor.Value = "1"
            End If
        End If

        lblerrmsg.Text = ""
        txtExecutive = CType(usrctrlExec.FindControl("txtsearch"), TextBox)
        txtCustomer = CType(usrctrlCustomer.FindControl("txtsearch"), TextBox)

        txtExecutive.Enabled = True
        txtCustomer.Enabled = True
        txtCustomer.CssClass = "colour_white"
        txtExecutive.CssClass = "colour_white"

        usrctrlExec.UsrCtrlText = hidExecName.Value
        usrctrlExec.UsrCtrlValue = hidExecutiveID.Value
        usrctrlCustomer.UsrCtrlValue = hidCustID.Value
        usrctrlCustomer.UsrCtrlText = hidCustName.Value

        Dim cboPropertyGroup As DropDownList = CType(Me.GRID.FindControl("cboPropertyGroup"), DropDownList)
        Dim GVProperties As DataList

        cboPropertyGroup.Enabled = True
        GVProperties = CType(Me.GRID.FindControl("GVProperties"), DataList)

        strdatime = dbac.fn_LocalDt(Session("offset"))
        hidCurrDt.Value = strdatime

        If Val(cboPropertyGroup.SelectedValue) > 0 Or cboPropertyGroup.SelectedValue = "-8" Then
            GVProperties.DataSource = Nothing
            GVProperties.DataBind()
        End If

        If Session("isSupervisor") = True Then
            cboBranch.Enabled = True
        Else
            cboBranch.Enabled = False
        End If

        If cboOn.SelectedValue = "-1" Then 'Branch
            If Session("isSupervisor") = True Then
                cboBranch.SelectedValue = "-1"
                cboBranch.Enabled = False
            End If
        ElseIf cboOn.SelectedValue = "-2" Then 'Customer
            txtCustomer.Text = ""
            txtCustomer.CssClass = "colour_grey"
            txtCustomer.Enabled = False
            usrctrlCustomer.UsrCtrlValue = ""
            hidCustID.Value = ""
            usrctrlCustomer.UsrCtrlText = ""
            hidCustName.Value = ""
        ElseIf cboOn.SelectedValue = "-3" Then 'Executive
            txtExecutive.Text = ""
            txtExecutive.CssClass = "colour_grey"
            txtExecutive.Enabled = False

            usrctrlExec.UsrCtrlText = ""
            hidExecName.Value = ""
            usrctrlExec.UsrCtrlValue = ""
            hidExecutiveID.Value = ""
        ElseIf cboOn.SelectedValue = "-8" Or cboOn.SelectedValue > 0 Then
            cboPropertyGroup.SelectedValue = "-1"
            cboPropertyGroup.Enabled = False
            GVProperties.DataSource = Nothing
            GVProperties.DataBind()
        End If

        If cboOn.SelectedValue > 0 Or cboOn.SelectedValue = "-1" Or cboOn.SelectedValue = "-3" Or cboOn.SelectedValue = "-8" Then
            cboVS.Enabled = True
            'cboType.Enabled = True
        Else
            cboVS.Enabled = False
            cboVS.SelectedValue = "-1"
            ''cboType.Enabled = False
            ''txtQualifier.Enabled = False
            ''txtQualifier.Text = ""
            ''txtQualifier.BackColor = System.Drawing.Color.FromArgb(192, 192, 192)
            ''cboVS.SelectedValue = "-1"
        End If

        ''If cboVS.SelectedItem.Value = "-1" Then
        ''    cboType.SelectedValue = "-1"
        ''    cboType.Enabled = False
        ''    txtQualifier.Enabled = False
        ''    txtQualifier.Text = ""
        ''    txtQualifier.BackColor = System.Drawing.Color.FromArgb(192, 192, 192)
        ''Else
        ''    cboType.Enabled = True
        ''    txtQualifier.Enabled = True
        ''    txtQualifier.BackColor = System.Drawing.Color.White
        ''End If

        sb_Assignvalues()

        Me.ClientScript.RegisterStartupScript(Me.GetType, "test", "<script language='javascript'>RequestHandlerload();</script>")
        Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
        Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")

        usrctrlExec.UsrCtrl_AcceptChanges()
        usrctrlCustomer.UsrCtrl_AcceptChanges()

        If IsPostBack Then
            sbLoadReportConsolidated()
        End If

        ' sbLoadReportConsolidated()
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Dim gvPIndex As Integer
        Dim GVProperties As DataList

        sbFillDataset_Consolidated()

        GVProperties = CType(Me.GRID.FindControl("GVProperties"), DataList)
        For gvPIndex = 0 To GVProperties.Items.Count - 1
            Dim propertyvaluetxt As HiddenField = CType(GVProperties.Items(gvPIndex).FindControl("propertyvaluetxt"), HiddenField)
            Dim txt_Propertyusrctrl As Usr_Ctrl_SearchListVer2 = CType(GVProperties.Items(gvPIndex).FindControl("propertyvalue"), Usr_Ctrl_SearchListVer2)
            Dim txt_Propertyusrctrltxt As TextBox = CType(txt_Propertyusrctrl.FindControl("txtsearch"), TextBox)
            txt_Propertyusrctrltxt.Text = propertyvaluetxt.Value
        Next

        'If cboOn.SelectedValue = "-1" Then
        '    usrctrlCustomer.UsrCtrlEnabled = False
        '    usrctrlCustomer.UsrCtrl_AcceptChanges()
        'End If

        'If cboOn.SelectedValue = "-2" Then
        '    usrctrlExec.UsrCtrlEnabled = False
        '    usrctrlExec.UsrCtrl_AcceptChanges()
        'End If
    End Sub

    Private Sub sbFillDataset_Consolidated()
        Dim dsSalesPerformance As New DS_SalesPerformance
        Dim strParam As String = ""
        Try

            strParam = dbac.fn_concat("ReportType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboOn.SelectedValue, 1)
            If IsDate(txtDateFrom.Value) Then
                strParam &= dbac.fn_concat("DateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtDateFrom.Value, 1)
            Else
                strParam &= dbac.fn_concat("DateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
            End If

            If IsDate(txtDateTo.Value) Then
                strParam &= dbac.fn_concat("DateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtDateTo.Value, 1)
            Else
                strParam &= dbac.fn_concat("DateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
            End If

            strParam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(cboBranch.SelectedValue = -1, "", cboBranch.SelectedItem.Text), 1)
            strParam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidCustID.Value, 1) '
            strParam &= dbac.fn_concat("ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidExecutiveID.Value, 1) ' 
            strParam &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)

            If cboOn.SelectedValue > 0 Then
                strParam &= dbac.fn_concat("PropertyID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, cboOn.SelectedValue, 1)
            Else
                strParam &= dbac.fn_concat("PropertyID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, "", 1)
            End If

            Dim GVProperties As DataList
            Dim gvPIndex As Integer
            GVProperties = CType(Me.GRID.FindControl("GVProperties"), DataList)
            Dim strPropSQL As String = ""

            For gvPIndex = 0 To GVProperties.Items.Count - 1

                Dim propertyvaluetxt As HiddenField = CType(GVProperties.Items(gvPIndex).FindControl("propertyvaluetxt"), HiddenField)
                Dim lbl_Propertyid As HtmlGenericControl = CType(GVProperties.Items(gvPIndex).FindControl("lblpropertyid"), HtmlGenericControl)
                Dim lbl_name As HtmlGenericControl = CType(GVProperties.Items(gvPIndex).FindControl("lblname"), HtmlGenericControl)
                Dim lbltype As HtmlGenericControl = CType(GVProperties.Items(gvPIndex).FindControl("lbltype"), HtmlGenericControl)

                If (propertyvaluetxt.Value.Trim <> "") Then

                    If strPropSQL.Trim <> "" Then
                        strPropSQL = strPropSQL & " And "
                    End If

                    If lbltype.InnerText = "1" Then
                        strPropSQL &= "  mxIP1.property" & lbl_Propertyid.InnerText & " like '" & propertyvaluetxt.Value & "%'"
                    Else
                        strPropSQL &= "  mxIP1.property" & lbl_Propertyid.InnerText & " = '" & propertyvaluetxt.Value & "'"
                    End If
                End If
            Next

            strParam &= dbac.fn_concat("PropertyValue", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strPropSQL, 1)
            strParam &= dbac.fn_concat("Versus", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, cboVS.SelectedValue, 1)
            strParam &= dbac.fn_concat("Data", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, cboType.SelectedValue, 1)
            strParam &= dbac.fn_concat("Qualifier", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Val(txtQualifier.Text), 0)

            dbac.fn_ReportDataSet("RP_00190_S_SalesPerformance", strParam, dsSalesPerformance, "dtSalesPerformConsolidated")
            Session("DS_SalesPerformConsolidated") = dsSalesPerformance

            sbLoadReportConsolidated()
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

    Private Sub sbLoadReportConsolidated()
        Dim dsSalesPerformance As New DS_SalesPerformance
        Dim strOrderBy As String
        Dim strCriterias As String = ""
        Dim gvPIndex As Integer
        Dim GVProperties As DataList
        Dim strdatime As String
        Try


            strdatime = dbac.fn_LocalDtTime(Session("offset"))
            dsSalesPerformance = Session("DS_SalesPerformConsolidated")

            If Not dsSalesPerformance Is Nothing Then
                Dim cboPropertyGroup As DropDownList = CType(Me.GRID.FindControl("cboPropertyGroup"), DropDownList)
                GVProperties = CType(Me.GRID.FindControl("GVProperties"), DataList)

                For gvPIndex = 0 To GVProperties.Items.Count - 1
                    Dim propertyvaluetxt As HiddenField = CType(GVProperties.Items(gvPIndex).FindControl("propertyvaluetxt"), HiddenField)
                    Dim lbl_Propertyid As HtmlGenericControl = CType(GVProperties.Items(gvPIndex).FindControl("lblpropertyid"), HtmlGenericControl)
                    Dim lbl_name As HtmlGenericControl = CType(GVProperties.Items(gvPIndex).FindControl("lblname"), HtmlGenericControl)
                    Dim lbltype As HtmlGenericControl = CType(GVProperties.Items(gvPIndex).FindControl("lbltype"), HtmlGenericControl)

                    If (propertyvaluetxt.Value.Trim <> "") Then
                        If lbltype.InnerText = "1" Then
                            strCriterias &= "; " & lbl_name.InnerText & " : '" & propertyvaluetxt.Value & "%' "
                        Else
                            strCriterias &= "; " & lbl_name.InnerText & " : '" & propertyvaluetxt.Value & "' "
                        End If

                    End If
                Next

                strCriterias = Mid(strCriterias, 3)
                
                If cboVS.SelectedValue = -1 Then
                    ReportFileName = Server.MapPath(".") & "\rptSalesPerformanceConsolidated.rpt"
                Else
                    ReportFileName = Server.MapPath(".") & "\rptSalesPerformanceDetailed.rpt"
                End If

                crReportDocument.Load(ReportFileName)
                crReportDocument.SetDataSource(dsSalesPerformance.Tables("dtSalesPerformConsolidated"))
                crReportDocument.SetParameterValue("rpColName", cboOn.SelectedItem.Text)
                crReportDocument.SetParameterValue("dateFrom", txtDateFrom.Value)
                crReportDocument.SetParameterValue("dateTo", txtDateTo.Value)
                crReportDocument.SetParameterValue("dateTime", strdatime)
                crReportDocument.SetParameterValue("ReportOn", cboOn.SelectedItem.Text)
                crReportDocument.SetParameterValue("Branch", cboBranch.SelectedItem.Text)
                crReportDocument.SetParameterValue("Customer", hidCustName.Value)
                crReportDocument.SetParameterValue("Executive", hidExecName.Value)
                crReportDocument.SetParameterValue("RepPGroup", IIf(cboPropertyGroup.SelectedItem.Value = "-1", "", cboPropertyGroup.SelectedItem.Text))
                crReportDocument.SetParameterValue("RepCriterias", strCriterias)
                crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") Is Nothing, "", Session("companynm")))
                crReportDocument.SetParameterValue("RepTitle", "Sales Performance Report")

                crReportDocument.SetParameterValue("Type", Val(cboType.SelectedValue))
                crReportDocument.SetParameterValue("Data", cboType.SelectedItem.Text)
                crReportDocument.SetParameterValue("Qualifier", Val(txtQualifier.Text))
                If cboType.SelectedValue = "1" Then
                    'crReportDocument.SetParameterValue("Data", cboType.SelectedItem.Text)
                    crReportDocument.SetParameterValue("cbotype", cboType.SelectedItem.Text)
                    'Dim Amountval As String
                    'Amountval = "{dtSalesPerformConsolidated.Qty}"
                    'crReportDocument.DataDefinition.FormulaFields("SummaryField").Text = Amountval
                    '' Dim QTYAMOUNT As Integer
                    'For int1 As Integer = 0 To +1
                    'int1 = dsSalesPerformance.Tables("dtSalesPerformConsolidated").Rows(0).Item("Qty")
                    'QTYAMOUNT = int1 + QTYAMOUNT
                    'QTYAMOUNT = int1
                    'crReportDocument.SetParameterValue("QTYAMOUNT", cboType.SelectedValue)
                    'Next

                    'crReportDocument.DataDefinition.FormulaFields("SummaryField").Text = "{dtSalesPerformConsolidated.Qty}"
                ElseIf cboType.SelectedValue = "2" Then
                    Dim HiIn As CultureInfo = New CultureInfo("HI-In")
                    crReportDocument.SetParameterValue("cbotype", (String.Format(HiIn, "{0:#,#.##;;""}", cboType.SelectedItem.Text)))

                    'crReportDocument.DataDefinition.FormulaFields("SummaryField").Text = "{dtSalesPerformConsolidated.amount}"
                    'Dim QTYAMOUNT As Double
                    ' Dim HiIn1 As CultureInfo = New CultureInfo("HI-In")
                    'For int1 As Integer = 0 To +1
                    'int1 = dsSalesPerformance.Tables("dtSalesPerformConsolidated").Rows(0).Item("Amount")
                    'Dim Pre As Integer = dsSalesPerformance.Tables("dtSalesPerformConsolidated").Rows(0).Item("Amount").ToString.IndexOf(".") + 1
                    'If dsSalesPerformance.Tables("dtSalesPerformConsolidated").Rows(0).Item("Amount").ToString.Substring(Pre) = "00" Then
                    '    'QTYAMOUNT = int1 + QTYAMOUNT
                    '    QTYAMOUNT = String.Format(HiIn, "{0:#,#.00;;""}", int1)
                    'Else
                    '    QTYAMOUNT = String.Format(HiIn, "{0:#,#.##;;""}", int1)
                    'End If
                    'QTYAMOUNT = String.Format(HiIn, "{0:#,#.##;;""}", QTYAMOUNT)
                    'crReportDocument.SetParameterValue("QTYAMOUNT", cboType.SelectedValue)
                    'Next


                    'Dim HiIn As CultureInfo = New CultureInfo("HI-In")
                    'Dim Amountval As String
                    'Dim pre As Integer = dsSalesPerformance.Tables("dtSalesPerformConsolidated").Rows(0).Item("Amount").ToString.IndexOf(".") + 1

                    'If dsSalesPerformance.Tables("dtSalesPerformConsolidated").Rows(0).Item("Amount").ToString.Substring(pre) = "00" Then
                    '    Amountval = String.Format(HiIn, "{0:#,#.00;;""}", dsSalesPerformance.Tables("dtSalesPerformConsolidated").Rows(0).Item("Amount"))
                    '    crReportDocument.DataDefinition.FormulaFields("SummaryField").Text = Amountval
                    'Else
                    '    Amountval = String.Format(HiIn, "{0:#,#.##;;""}", dsSalesPerformance.Tables("dtSalesPerformConsolidated").Rows(0).Item("Amount"))
                    '    crReportDocument.DataDefinition.FormulaFields("SummaryField").Text = Amountval
                    'End If


                    '  If crReportDocument.DataDefinition.FormulaFields("SummaryField").Text Is DBNull.Value Then
                    '        crReportDocument.DataDefinition.FormulaFields("SummaryField").Text = ""
                    '    Else
                    '        Dim pre As Integer = crReportDocument.DataDefinition.FormulaFields("SummaryField").Text.ToString.IndexOf(".") + 1
                    '        If crReportDocument.DataDefinition.FormulaFields("SummaryField").Text.ToString.Substring(pre) = "00" Then
                    '            crReportDocument.DataDefinition.FormulaFields("SummaryField").Text = String.Format(HiIn, "{0:#,#.00;;""}", "{dtSalesPerformConsolidated.Amount}")
                    '        Else

                    '            crReportDocument.DataDefinition.FormulaFields("SummaryField").Text = String.Format(HiIn, "{0:#,#.##;;""}", "{dtSalesPerformConsolidated.Amount}")
                    '            'Dim SummaryField As String
                    '            'SummaryField = String.Format(HiIn, "{0:#,#.##;;""}", 567833.55)
                    '        End If
                End If

               
                If cboVS.SelectedValue <> "-1" Then

                    crReportDocument.SetParameterValue("Versus", Val(cboVS.SelectedValue))
                    crReportDocument.SetParameterValue("Versus_Text", cboVS.SelectedItem.Text)
                    ''crReportDocument.SetParameterValue("Type", Val(cboType.SelectedValue))
                    ''crReportDocument.SetParameterValue("Data", cboType.SelectedItem.Text)
                    ''crReportDocument.SetParameterValue("Qualifier", Val(txtQualifier.Text))
                    ''If cboType.SelectedValue = "1" Then
                    ''    crReportDocument.DataDefinition.FormulaFields("SummaryField").Text = "{dtSalesPerformConsolidated.Qty}"
                    ''ElseIf cboType.SelectedValue = "2" Then
                    ''    crReportDocument.DataDefinition.FormulaFields("SummaryField").Text = "{dtSalesPerformConsolidated.Amount}"
                    ''End If
                Else

                    If cboOrderBy.SelectedValue = "-1" Then
                        crReportDocument.DataDefinition.SortFields(1).SortDirection = CrystalDecisions.Shared.SortDirection.AscendingOrder
                    ElseIf cboDirection.SelectedItem.Value = "1" Then
                        crReportDocument.DataDefinition.SortFields(1).SortDirection = CrystalDecisions.Shared.SortDirection.AscendingOrder
                    Else
                        crReportDocument.DataDefinition.SortFields(1).SortDirection = CrystalDecisions.Shared.SortDirection.DescendingOrder
                    End If
                End If

                If cboOrderBy.SelectedValue = "-1" Then
                    If cboOn.SelectedValue = "-5" Then
                        strOrderBy = "{@MonthNo}"
                    Else
                        strOrderBy = "{dtSalesPerformConsolidated.ColName}"
                    End If
                ElseIf cboOrderBy.SelectedValue = "1" Then
                    strOrderBy = "{dtSalesPerformConsolidated.Qty}"
                Else
                    strOrderBy = "{dtSalesPerformConsolidated.Amount}"
                End If
                crReportDocument.DataDefinition.FormulaFields("OrderBy").Text = strOrderBy

                crvSalesPerformance.ReportSource = crReportDocument
                crvSalesPerformance.DataBind()
                crvSalesPerformance.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
                crvSalesPerformance.SeparatePages = False
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub Hid_postbackOn_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles Hid_postbackOn.ValueChanged
        'Nothing
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Dim gvPIndex As Integer

        Dim GVProperties As DataList
        Dim cbo_PropertyGroup As DropDownList
        Dim txtExecutive As TextBox
        Dim txtCustomer As TextBox

        txtDateFrom.Value = ""
        txtDateTo.Value = ""

        If cboOn.Items.FindByValue("-1") Is Nothing Then
            cboOn.SelectedValue = "-2"
        Else
            cboOn.SelectedValue = "-1"
        End If

        cboOn.SelectedValue = "-1"
        txtExecutive = CType(usrctrlExec.FindControl("txtsearch"), TextBox)
        txtCustomer = CType(usrctrlCustomer.FindControl("txtsearch"), TextBox)
        txtExecutive.Text = ""
        txtCustomer.Text = ""
        txtCustomer.Enabled = True
        txtExecutive.Enabled = True
        cboOrderBy.SelectedValue = "-1"
        cboDirection.SelectedValue = "2"

        usrctrlExec.UsrCtrlText = ""
        hidExecName.Value = ""
        usrctrlExec.UsrCtrlValue = ""
        hidExecutiveID.Value = ""
        usrctrlCustomer.UsrCtrlValue = ""
        hidCustID.Value = ""
        usrctrlCustomer.UsrCtrlText = ""
        hidCustName.Value = ""

        crvSalesPerformance.ReportSource = Nothing
        crvSalesPerformance.DataBind()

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

        If cboOn.SelectedValue = "-2" Then
            usrctrlCustomer.UsrCtrlEnabled = False
        End If
        If cboOn.SelectedValue = "-3" Then
            usrctrlExec.UsrCtrlEnabled = False
        End If

        cboVS.Enabled = True
        cboVS.SelectedValue = "-1"
        cboType.SelectedValue = "-1"
        txtQualifier.Text = ""
        txtQualifier.Enabled = False
        txtQualifier.Text = ""
        ''txtQualifier.BackColor = System.Drawing.Color.White
        ''cboType.Enabled = False

        If Session("isSupervisor") = True Then
            cboBranch.SelectedValue = "-1"
            cboBranch.Enabled = False
        End If

        usrctrlExec.UsrCtrl_AcceptChanges()
        usrctrlCustomer.UsrCtrl_AcceptChanges()

        ScriptManager1.SetFocus(cboOn)
    End Sub

    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        Try
            crReportDocument.Close()
            crReportDocument.Dispose()

            GC.Collect()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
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
        dbac.ModuleId = ModuleRights.ModuleEnumtype.SALESPERFORMANCE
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