Imports System.Data.SqlClient
Imports System.Data
Imports CrystalDecisions.CrystalReports.Engine

Partial Class Reports_RP_StockOutBranchReg
    Inherits System.Web.UI.Page
    Dim crReportDocument As New ReportDocument()
    Dim dsSOBrReg As New DSStockOutBranchReg
    'Dim dsSOBrRegComplaints As New dsSOBrRegComplaints
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim dsUR As New DataSet
    Dim strparam As String
    Dim alstrSQL As String
    Dim alstrSQLMaster As String
    Dim strdatime As String
    Dim strVNo As String
    Dim strDate As String
    Dim strSPFrom As String
    Dim strBrTo As String
    Dim strIncharge As String
    Dim strItem As String
    Dim strSODate As String
    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If Not IsPostBack Then
            'Fresh open of the page - drop any report left in Session from an earlier visit
            If Session("SOBR_Report") IsNot Nothing Then
                CType(Session("SOBR_Report"), ReportDocument).Close()
                CType(Session("SOBR_Report"), ReportDocument).Dispose()
            End If
            Session("SOBR_Report") = Nothing
        ElseIf Session("SOBR_Report") IsNot Nothing Then
            'Re-attach the same report kept in Session so the viewer keeps its current page while paging
            crvStockOutBranch.ReportSource = Session("SOBR_Report")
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
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If

        strdatime = dbac.fn_LocalDt(Session("offset"))
        hidCurrDt.Value = strdatime

        Me.ClientScript.RegisterStartupScript(Me.GetType, "test", "<script language='javascript'>RequestHandlerload();</script>")
        Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btnFromDt',singleClick:false});</SCRIPT>")
        Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btntoDt',singleClick:false});</SCRIPT>")

        strdatime = dbac.fn_LocalDt(Session("offset"))
        Me.btnSearch.Attributes.Add("OnClick", "return fnFromToDateCompare();")
        'Me.btnSearch.Attributes.Add("OnClick", "return fnDueDateCompare();")
        Me.lblErrMsg.Text = ""
        If Not Page.IsPostBack Then
            sb_ModuleDet()
            sb_Rights()
            hidPartNumber.Value = ""
            hiditem.Value = ""
            hidItemId.Value = ""
            hidIncharge.Value = ""
            hidInchargeID.Value = ""
            Me.sb_loaddropdown()
            Me.sb_SetParamValues()
            sb_FillDataSets()
        End If
        Me.sb_SetParamValues()
        'Build the report only on first open; on postback it is re-attached in Page_Init
        '(rebuilding on every postback reset paging to page 1)
        If Not Page.IsPostBack Then
            sb_LoadReport()
        Else
            'sb_LoadReport used to re-fill these on every postback - keep doing that
            usrctrlPartNumber.UsrCtrlText = hidPartNumber.Value
            usrctrlPartNumber.UsrCtrl_AcceptChanges()
            usrctrlIncharge.UsrCtrlText = hidIncharge.Value
            usrctrlIncharge.UsrCtrl_AcceptChanges()
            txtItem.Text = hiditem.Value
        End If
        Me.ClientScript.RegisterStartupScript(Me.GetType, "usrctrlDiable", "<script language='javascript'>fnchkDetail();</script>")

    End Sub
    'Govind
#Region "Rights"
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.STOCKOUTBRANCH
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
#End Region
    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Me.txtDateFrom.Value = ""
        Me.txtDateTo.Value = ""
        Me.txtVNOFrom.Text = ""
        Me.txtVNOTo.Text = ""
        Me.chkDetailed.Checked = False
        Me.hiditem.Value = ""
        Me.hidPartNumber.Value = ""
        Me.hidItemId.Value = ""
        Me.hidIncharge.Value = ""
        Me.hidInchargeID.Value = ""
        Me.txtItem.Text = ""
        usrctrlPartNumber.UsrCtrlText = ""
        usrctrlPartNumber.UsrCtrl_AcceptChanges()
        cboBranchTo.SelectedValue = "-1"
        usrctrlIncharge.UsrCtrlText = ""
        usrctrlIncharge.UsrCtrl_AcceptChanges()
        cboOrderBy.SelectedValue = "0"
        cboSPFrom.SelectedValue = "-1"
        btnSearch_Click(sender, e)
    End Sub
    Private Sub sb_LoadReport()
        Try
            'dbac.fn_ReportDataSet(alstrSQLMaster, strparam, DsPRRegMaster, "RP_00034_S_PurchaseReceiptRegMaster")

            Dim ReportFileNameMain As String
            Dim ReportFileNameMainMaster As String
            crReportDocument = New ReportDocument
            If Me.chkDetailed.Checked Then
                ReportFileNameMain = Server.MapPath(".") & "\StockOutBranchReg.rpt"
                crReportDocument.Load(ReportFileNameMain)
                crReportDocument.SetDataSource(Session("dsSOBrReg"))

                If cboOrderBy.SelectedIndex = 0 Then
                    crReportDocument.DataDefinition.FormulaFields("GrpSort").Text = "{StockOutBranchReg.No}"
                ElseIf cboOrderBy.SelectedIndex = 1 Then
                    crReportDocument.DataDefinition.FormulaFields("GrpSort").Text = "{StockOutBranchReg.Date}"
                ElseIf cboOrderBy.SelectedIndex = 2 Then
                    crReportDocument.DataDefinition.FormulaFields("GrpSort").Text = "{StockOutBranchReg.StockPointFrom}"
                End If

                crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
                SetParamValue("ReportDateTime", strdatime)
                crReportDocument.SetParameterValue("rpVNo", Me.strVNo)
                crReportDocument.SetParameterValue("rpDate", Me.strDate)
                crReportDocument.SetParameterValue("rpSPFrom", Me.strSPFrom)
                crReportDocument.SetParameterValue("rpBrTo", Me.strBrTo)
                crReportDocument.SetParameterValue("rpIncharge", Me.strIncharge)
                crReportDocument.SetParameterValue("rpItem", Me.strItem)
                Me.crvStockOutBranch.DataBind()
                crvStockOutBranch.ReportSource = crReportDocument
                'crvStockOutBranch.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
                'crvStockOutBranch.SeparatePages = False
            Else
                ReportFileNameMainMaster = Server.MapPath(".") & "\StockOutBranchRegMaster.rpt"

                crReportDocument.Load(ReportFileNameMainMaster)
                crReportDocument.SetDataSource(Session("dsSOBrReg"))
                If cboOrderBy.SelectedIndex = 0 Then
                    crReportDocument.DataDefinition.FormulaFields("GrpSort").Text = "{StockOutBranchReg.No}"
                ElseIf cboOrderBy.SelectedIndex = 1 Then
                    crReportDocument.DataDefinition.FormulaFields("GrpSort").Text = "{StockOutBranchReg.Date}"
                ElseIf cboOrderBy.SelectedIndex = 2 Then
                    crReportDocument.DataDefinition.FormulaFields("GrpSort").Text = "{StockOutBranchReg.StockPointFrom}"
                End If
                crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
                SetParamValue("ReportDateTime", strdatime)
                crReportDocument.SetParameterValue("rpVNo", Me.strVNo)
                crReportDocument.SetParameterValue("rpDate", Me.strDate)
                crReportDocument.SetParameterValue("rpSPFrom", Me.strSPFrom)
                crReportDocument.SetParameterValue("rpBrTo", Me.strBrTo)
                crReportDocument.SetParameterValue("rpIncharge", Me.strIncharge)
                crReportDocument.SetParameterValue("rpItem", Me.strItem)
                Me.crvStockOutBranch.DataBind()
                crvStockOutBranch.ReportSource = crReportDocument
                'crvStockOutBranch.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
                'crvStockOutBranch.SeparatePages = False
            End If
            'Keep this report in Session for paging; close the previous one first
            If Session("SOBR_Report") IsNot Nothing AndAlso Not Session("SOBR_Report") Is crReportDocument Then
                CType(Session("SOBR_Report"), ReportDocument).Close()
                CType(Session("SOBR_Report"), ReportDocument).Dispose()
            End If
            Session("SOBR_Report") = crReportDocument
            usrctrlPartNumber.UsrCtrlText = hidPartNumber.Value
            usrctrlPartNumber.UsrCtrl_AcceptChanges()
            usrctrlIncharge.UsrCtrlText = hidIncharge.Value
            usrctrlIncharge.UsrCtrl_AcceptChanges()
            txtItem.Text = hiditem.Value
        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try
    End Sub
    Private Sub sb_FillDataSets()
        alstrSQL = "RP_00103_S_StockOutBranchReg"
        'Session("companynm") = "MEHALA SALES CORPORATION"
        strparam = ""

        strparam &= dbac.fn_concat("VNoFrom", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.txtVNOFrom.Text, 1)
        strparam &= dbac.fn_concat("VNoTo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.txtVNOTo.Text, 1)
        If IsDate(strSODate) Then
            strparam &= dbac.fn_concat("DateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, CDate(strSODate), 1)
        Else
            strparam &= dbac.fn_concat("DateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
        End If
        If IsDate(txtDateTo.Value) Then
            strparam &= dbac.fn_concat("DateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, CDate(txtDateTo.Value), 1)
        Else
            strparam &= dbac.fn_concat("DateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
        End If
        If Me.cboSPFrom.SelectedValue = -1 Then
            strparam &= dbac.fn_concat("SPFrom", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
        Else
            strparam &= dbac.fn_concat("SPFrom", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.cboSPFrom.SelectedValue, 1)
        End If
        If Me.cboBranchTo.SelectedValue = -1 Then
            strparam &= dbac.fn_concat("BranchTo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
        Else
            strparam &= dbac.fn_concat("BranchTo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.cboBranchTo.SelectedValue, 1)
        End If
        'If Me.cboIncharge.SelectedValue = -1 Then
        '    strparam &= dbac.fn_concat("InchargeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
        'Else
        '    strparam &= dbac.fn_concat("InchargeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.cboIncharge.SelectedValue, 1)
        'End If

        strparam &= dbac.fn_concat("InchargeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.hidInchargeID.Value, 1)

        strparam &= dbac.fn_concat("PartNumber", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.hidPartNumber.Value.Trim, 1)
        'strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 0)
        strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)

        dsSOBrReg.Clear()
        dbac.fn_ReportDataSet(alstrSQL, strparam, dsSOBrReg, "StockOutBranchReg")
        Session("dsSOBrReg") = Me.dsSOBrReg
    End Sub
    Private Sub sb_SetParamValues()

        If IsDate(Me.txtDateFrom.Value) And IsDate(Me.txtDateTo.Value) Then
            strDate = "Date: " & CStr(Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")) & " to " & CStr(Format(CDate(txtDateTo.Value), "dd-MMM-yyyy"))
        ElseIf IsDate(txtDateFrom.Value) Then
            strDate = "Date From: " & CStr(Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")) & ", " & WeekdayName(CDate(txtDateFrom.Value).DayOfWeek + 1)
        ElseIf IsDate(txtDateTo.Value) Then
            strDate = "Date upto: " & CStr(Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy"))
        Else
            strDate = ""
        End If

        If IsNumeric(Me.txtVNOFrom.Text) And IsNumeric(Me.txtVNOTo.Text) Then
            strVNo = "V No: " & Me.txtVNOFrom.Text & " to " & Me.txtVNOTo.Text
        ElseIf IsNumeric(Me.txtVNOFrom.Text) Then
            strVNo = "V No: From " & Me.txtVNOFrom.Text
        ElseIf IsNumeric(Me.txtVNOTo.Text) Then
            strVNo = "V No: upto " & Me.txtVNOTo.Text
        Else
            strVNo = ""
        End If

        If Me.cboSPFrom.SelectedValue = -1 Then
            strSPFrom = ""
        Else
            strSPFrom = "SP From: " & Me.cboSPFrom.SelectedItem.Text
        End If
        If Me.cboBranchTo.SelectedValue = -1 Then
            strBrTo = ""
        Else
            strBrTo = "Branch To: " & Me.cboBranchTo.SelectedItem.Text
        End If

        If Me.hidIncharge.Value.Trim.Length > 0 Then
            strIncharge = "Charge: " & Me.hidIncharge.Value.Trim
        Else
            strIncharge = ""
        End If

        If txtItem.Text.Trim.Length > 0 Then
            strItem = "Item: " & txtItem.Text & "*"
        Else
            strItem = ""
        End If
        If IsDate(Me.txtDateFrom.Value) Then
            strSODate = Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")
        Else
            strDate = ""
            strSODate = ""
        End If

    End Sub
    Private Sub sb_loaddropdown()
        Try
            Dim dsStockPoints As DataSet
            Dim dsExecutives As DataSet
            Dim dsBranches As DataSet
            Dim stringparam = ""
            stringparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
            dsStockPoints = dbac.fn_sp_DataSet("RP_00033_S_StockPoint", stringparam)
            stringparam = ""
            dsExecutives = dbac.fn_sp_DataSet("RP_00096_S_Executives", stringparam)
            dsBranches = dbac.fn_sp_DataSet("RP_00104_S_Branches", stringparam)

            If Not dsStockPoints Is Nothing Then
                dbac.sb_SelectInAssign(Me.cboSPFrom, "Name", "StockPointID", dsStockPoints.Tables(0))
                dbac.sb_SelectInList(Me.cboSPFrom, -1)
                dbac.sb_SelectInAssign(Me.cboBranchTo, "Name", "BranchID", dsBranches.Tables(0))
                dbac.sb_SelectInList(Me.cboBranchTo, -1)

            End If
            'If Not dsExecutives Is Nothing Then
            '    dbac.sb_SelectInAssign(Me.cboIncharge, "Name", "ExecutiveID", dsExecutives.Tables(0))
            '    dbac.sb_SelectInList(cboIncharge, -1)

            'End If

        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            sb_SetParamValues()
            sb_FillDataSets()
            sb_LoadReport()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        'Report is kept in Session("SOBR_Report") for paging - do not dispose it here
        'Me.crReportDocument.Close()
        'Me.crReportDocument.Dispose()
        Me.crvStockOutBranch.Dispose()
    End Sub

End Class
