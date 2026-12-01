Imports System.Data.SqlClient
Imports System.Data
Imports CrystalDecisions.CrystalReports.Engine

Partial Class Reports_RP_SparesIssuesReg
    Inherits System.Web.UI.Page
    Dim crReportDocument As New ReportDocument()
    Dim dsSparesIssues As New DSSparesIssuesReg
    'Dim dsSparesIssuesComplaints As New dsSparesIssuesComplaints
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim dsUR As New DataSet
    Dim strparam As String
    Dim alstrSQL As String
    Dim alstrSQLMaster As String
    Dim strdatime As String
    Dim strIssDate As String


    Dim strVNo As String
    Dim strDate As String

    Dim strStockPoint As String
    Dim strJobNo As String
    Dim strIssuedBy As String
    Dim strRecdBy As String
    Dim strItem As String


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If

        strdatime = dbac.fn_LocalDt(Session("offset"))
        hidCurrDt.Value = strdatime

        Me.ClientScript.RegisterStartupScript(Me.GetType(), "test", "<script language='javascript'>RequestHandlerload();</script>")
        Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
        Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btndtto',singleClick:false});</SCRIPT>")

        strdatime = dbac.fn_LocalDt(Session("offset"))
        Me.btnSearch.Attributes.Add("OnClick", "return fnFromToDateCompare();")
        'Me.btnSearch.Attributes.Add("OnClick", "return fnDueDateCompare();")
        Me.lblErrMsg.Text = ""
        If Not Page.IsPostBack Then
            sb_ModuleDet()
            sb_Rights()
            SetDefaultDate()
            Me.sb_loaddropdown()
            hidItem.Value = ""
            Me.sb_SetParamValues()
            sb_FillDataSets()
            tdlblItm.Style.Add("display", "none")
            tdItem.Style.Add("display", "none")
            'usrctrlItem.UsrCtrlVisibility = False
        End If
        Me.sb_SetParamValues()
        sb_LoadReport()
        If chkDetail.Checked = True Then
            tdlblItm.Style.Add("display", "table-cell")
            tdItem.Style.Add("display", "table-cell")
        Else
            tdlblItm.Style.Add("display", "none")
            tdItem.Style.Add("display", "none")
        End If
    End Sub
    Private Sub SetDefaultDate()
        Dim CurFindt As Date
        Dim CurFinDtTo As Date
        CurFindt = "1-Apr-" & Session("FinYear")
        'If Year(CDate(ostrdateTime)) <> Session("FinYear") Then
        CurFinDtTo = "31-Mar-" & Session("FinYear") + 1
        'Else
        'odteTo = ostrdateTime
        'End If
        hidDtFrom.Value = CurFindt.ToString("dd-MMM-yyyy")
        hidDtTo.Value = Date.Now.ToString("dd-MMM-yyyy")
        txtDateFrom.Value = hidDtFrom.Value
        txtDateTo.Value = hidDtTo.Value

    End Sub
    'Govind
#Region "Rights"
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.SPAREISSUES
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
        Me.txtVNoFrom.Text = ""
        Me.txtVNoTo.Text = ""
        Me.hidItem.Value = ""
        Me.txtJobNOFrom.Text = ""
        Me.txtJobNOTo.Text = ""
        usrctrlItem.UsrCtrlText = ""
        usrctrlItem.UsrCtrl_AcceptChanges()
        cboIssuedBy.SelectedValue = "-1"
        cboOrderBy.SelectedValue = 0
        cboRecdBy.SelectedValue = "-1"
        cboStockPoint.SelectedValue = "-1"
        SetDefaultDate()
        btnSearch_Click(sender, e)
    End Sub
    Private Sub sb_LoadReport()
        Try
            'dbac.fn_ReportDataSet(alstrSQLMaster, strparam, DsPRRegMaster, "RP_00034_S_PurchaseReceiptRegMaster")

            Dim ReportFileNameMain As String
            Dim ReportFileNameMainMaster As String
            If Me.chkDetail.Checked Then
                ReportFileNameMain = Server.MapPath(".") & "\SparesIssuesReg.rpt"
                crReportDocument.Load(ReportFileNameMain)
                crReportDocument.SetDataSource(Session("dsSparesIssues"))

                If cboOrderBy.SelectedIndex = 0 Then
                    crReportDocument.DataDefinition.FormulaFields("GrpSort").Text = "{SparesIssueReg.No}"
                ElseIf cboOrderBy.SelectedIndex = 1 Then
                    crReportDocument.DataDefinition.FormulaFields("GrpSort").Text = "{SparesIssueReg.Date}"
                End If
                crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
                crReportDocument.SetParameterValue("ReportDateTime", strdatime)
                crReportDocument.SetParameterValue("rpVNo", Me.strVNo)
                crReportDocument.SetParameterValue("rpDate", Me.strDate)
                crReportDocument.SetParameterValue("rpStockPoint", Me.strStockPoint)
                crReportDocument.SetParameterValue("rpJobNo", Me.strJobNo)
                crReportDocument.SetParameterValue("rpIssuedBy", Me.strIssuedBy)
                crReportDocument.SetParameterValue("rpReceivedBy", Me.strRecdBy)
                crReportDocument.SetParameterValue("rpItem", Me.strItem)
                crvSparesIssuesReg.DataBind()
                crvSparesIssuesReg.ReportSource = crReportDocument
                'crvSparesIssuesReg.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
                'crvSparesIssuesReg.SeparatePages = False
            Else
                ReportFileNameMainMaster = Server.MapPath(".") & "\SparesIssuesRegMaster.rpt"

                crReportDocument.Load(ReportFileNameMainMaster)
                crReportDocument.SetDataSource(Session("dsSparesIssues"))
                If cboOrderBy.SelectedIndex = 0 Then
                    crReportDocument.DataDefinition.FormulaFields("GrpSort").Text = "{SparesIssueReg.No}"
                ElseIf cboOrderBy.SelectedIndex = 1 Then
                    crReportDocument.DataDefinition.FormulaFields("GrpSort").Text = "{SparesIssueReg.Date}"
                End If
                crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
                crReportDocument.SetParameterValue("ReportDateTime", strdatime)
                crReportDocument.SetParameterValue("rpVNo", Me.strVNo)
                crReportDocument.SetParameterValue("rpDate", Me.strDate)
                crReportDocument.SetParameterValue("rpStockPoint", Me.strStockPoint)
                crReportDocument.SetParameterValue("rpJobNo", Me.strJobNo)
                crReportDocument.SetParameterValue("rpIssuedBy", Me.strIssuedBy)
                crReportDocument.SetParameterValue("rpReceivedBy", Me.strRecdBy)
                crReportDocument.SetParameterValue("rpItem", Me.strItem)
                Me.crvSparesIssuesReg.DataBind()
                crvSparesIssuesReg.ReportSource = crReportDocument
                'crvSparesIssuesReg.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
                'crvSparesIssuesReg.SeparatePages = False
            End If
            usrctrlItem.UsrCtrlText = hidItem.Value
            usrctrlItem.UsrCtrl_AcceptChanges()
        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try
    End Sub
    Private Sub sb_FillDataSets()
        alstrSQL = "RP_00095_S_SparesIssueReg"
        'Session("companynm") = "MEHALA SALES CORPORATION"
        strparam = ""

        strparam &= dbac.fn_concat("VNoFrom", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.txtVNOFrom.Text, 1)
        strparam &= dbac.fn_concat("VNoTo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.txtVNOTo.Text, 1)
        If IsDate(strIssDate) Then
            strparam &= dbac.fn_concat("DateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, CDate(strIssDate), 1)
        Else
            strparam &= dbac.fn_concat("DateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
        End If
        If IsDate(txtDateTo.Value) Then
            strparam &= dbac.fn_concat("DateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, CDate(txtDateTo.Value), 1)
        Else
            strparam &= dbac.fn_concat("DateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
        End If
        If cboStockPoint.SelectedValue = -1 Then
            strparam &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
        Else
            strparam &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboStockPoint.SelectedValue, 1)
        End If
        strparam &= dbac.fn_concat("JobNoFrom", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.txtJobNOFrom.Text.Trim(), 1)
        strparam &= dbac.fn_concat("JobNoTo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.txtJobNOTo.Text.Trim(), 1)
        If Me.cboIssuedBy.SelectedValue = -1 Then
            strparam &= dbac.fn_concat("IssuedBy", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
        Else
            strparam &= dbac.fn_concat("IssuedBy", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.cboIssuedBy.SelectedValue, 1)
        End If
        If Me.cboRecdBy.SelectedValue = -1 Then
            strparam &= dbac.fn_concat("ReceivedBy", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
        Else
            strparam &= dbac.fn_concat("ReceivedBy", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.cboRecdBy.SelectedValue, 1)
        End If

        strparam &= dbac.fn_concat("Item", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.hidItem.Value, 1)

        strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 0)
        'strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)

        dsSparesIssues.Clear()
        dbac.fn_ReportDataSet(alstrSQL, strparam, dsSparesIssues, "SparesIssueReg")
        Session("dsSparesIssues") = Me.dsSparesIssues
    End Sub
    Private Sub sb_SetParamValues()

        If IsDate(Me.txtDateFrom.Value) And IsDate(Me.txtDateTo.Value) Then
            strDate = "Iss. Date: " & CStr(Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")) & " to " & CStr(Format(CDate(txtDateTo.Value), "dd-MMM-yyyy"))
        ElseIf IsDate(txtDateFrom.Value) Then
            strDate = "Iss. Date From:" & CStr(Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")) & ", " & WeekdayName(CDate(txtDateFrom.Value).DayOfWeek + 1)
        ElseIf IsDate(txtDateTo.Value) Then
            strDate = "Iss. Date upto: " & CStr(Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy"))
        Else
            strDate = ""
        End If


        If IsNumeric(Me.txtVNoFrom.Text) And IsNumeric(Me.txtVNoTo.Text) Then
            strVNo = "V No: " & Me.txtVNoFrom.Text & " to " & Me.txtVNoTo.Text
        ElseIf IsNumeric(Me.txtVNoFrom.Text) Then
            strVNo = "V No: From " & Me.txtVNoFrom.Text
        ElseIf IsNumeric(Me.txtVNoTo.Text) Then
            strVNo = "V No: upto " & Me.txtVNoTo.Text
        Else
            strVNo = ""
        End If
        If cboStockPoint.SelectedValue = -1 Then
            strStockPoint = ""
        Else
            strStockPoint = "Stock Point: " & cboStockPoint.SelectedItem.Text & "*"            
        End If
        If IsNumeric(Me.txtVNOFrom.Text) And IsNumeric(Me.txtJobNOTo.Text) Then
            strJobNo = "Job No: " & Me.txtVNOFrom.Text & " to " & Me.txtJobNOTo.Text
        ElseIf IsNumeric(Me.txtVNOFrom.Text) Then
            strJobNo = "Job No: From " & Me.txtJobNOFrom.Text
        ElseIf IsNumeric(Me.txtVNOTo.Text) Then
            strJobNo = "Job No: upto " & Me.txtJobNOTo.Text
        Else
            strJobNo = ""
        End If

        If cboIssuedBy.SelectedValue = -1 Then
            strIssuedBy = ""
        Else
            strIssuedBy = "Iss. By: " & cboIssuedBy.SelectedItem.Text
        End If
        If Me.cboRecdBy.SelectedValue = -1 Then
            strRecdBy = ""
        Else
            strRecdBy = "Rec By: " & cboIssuedBy.SelectedItem.Text
        End If
        If Len(hidItem.Value.Trim()) > 0 Then
            strItem = "Item: " & hidItem.Value & "*"
        Else
            strItem = ""
        End If

        If IsDate(Me.txtDateFrom.Value) Then
            strIssDate = Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")
        Else
            strDate = ""
            strIssDate = ""
        End If
    End Sub
    Private Sub sb_loaddropdown()
        Try
            Dim dsStockPoints As DataSet
            Dim dsExecutives As DataSet

            Dim stringparam = ""
            stringparam = dbac.fn_concat("@BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
            dsStockPoints = dbac.fn_sp_DataSet("RP_00033_S_StockPoint", stringparam)
            stringparam = ""
            dsExecutives = dbac.fn_sp_DataSet("RP_00096_S_Executives", stringparam)
            If Not dsStockPoints Is Nothing Then
                dbac.sb_SelectInAssign(Me.cboStockPoint, "Name", "StockPointID", dsStockPoints.Tables(0))
                dbac.sb_SelectInList(Me.cboStockPoint, -1)
            End If
            If Not dsExecutives Is Nothing Then
                dbac.sb_SelectInAssign(Me.cboIssuedBy, "Name", "ExecutiveID", dsExecutives.Tables(0))
                dbac.sb_SelectInList(cboIssuedBy, -1)
                dbac.sb_SelectInAssign(Me.cboRecdBy, "Name", "ExecutiveID", dsExecutives.Tables(0))
                dbac.sb_SelectInList(Me.cboRecdBy, -1)

            End If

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
        Me.crReportDocument.Close()
        Me.crReportDocument.Dispose()
        Me.crvSparesIssuesReg.Dispose()
    End Sub

End Class
