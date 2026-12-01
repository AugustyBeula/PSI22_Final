Imports System.Data.SqlClient
Imports System.Data
Imports CrystalDecisions.CrystalReports.Engine

Partial Class Reports_RP_SalesOrderReg
    Inherits System.Web.UI.Page
    Dim crReportDocument As New ReportDocument()

    Dim dsSalOrdReg As New DSSalesOrderReg
    Dim dsSalOrdRegTax As New DSSalesOrderRegTax
    Dim dsSalOrdRegOC As New DSSalesOrderRegOC

    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim dsUR As New DataSet

    Dim strparam As String
    Dim strparamSubOthers As String
    Dim alstrSQL As String
    Dim alstrSQLMaster As String
    Dim alstrSQLSubOthers As String
    Dim strdatime As String

    Dim strSalOrdCurDate As String
    Dim rpSalOrdDate As String
    Dim rpSalOrdDueDate As String
    Dim rpDueDate As String
    Dim rpSalOrdNo As String
    Dim rpCustomer As String

    Dim rpItem As String
    Dim rpStatus As String

    Dim rpPartno As String
    Dim rpOrderBy As String
    Dim alstrSQLSubTax As String
    Dim strparamSubTax As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If

            'strdatime = dbac.fn_LocalDt(Session("offset"))

            Me.ClientScript.RegisterStartupScript(Me.GetType, "test", "<script language='javascript'>RequestHandlerload();</script>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDueDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDueDateFrom',ifFormat:'dd-M-y',button:'btnDueDate',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDueDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDueDateTo',ifFormat:'dd-M-y',button:'btnDueDateTo',singleClick:false});</SCRIPT>")

            'Me.btnSearch.Attributes.Add("OnClick", "return fnPORegDateCompare();")
            strdatime = dbac.fn_LocalDt(Session("offset"))
            hidCurrDt.Value = strdatime
            'Me.btnSearch.Attributes.Add("OnClick", "return fnFromToDateCompare();fnDueDateCompare();")
            'Me.btnSearch.Attributes.Add("OnClick", "return fnDueDateCompare();")
            Me.lblErrMsg.Text = ""
            If Not Page.IsPostBack Then
                sb_ModuleDet()
                sb_Rights()
                hidPartNumber.Value = ""
                hiditem.Value = ""
                hidItemId.Value = ""
                hidCustomer.Value = ""
                Me.sb_SetParamValues()
                sb_FillDataSets()
            End If
            Me.sb_SetParamValues()
            sb_LoadReport()
            Me.ClientScript.RegisterStartupScript(Me.GetType, "usrctrlDiable", "<script language='javascript'>fnchkDetail();</script>")
        Catch ex As Exception

        End Try

    End Sub
    'Govind
#Region "Rights"
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.SALESORDER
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
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
#End Region

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Me.txtDateFrom.Value = ""
        Me.txtDateTo.Value = ""
        Me.txtDueDateFrom.Value = ""
        Me.txtDueDateTo.Value = ""
        Me.txtVoucherFrom.Text = ""
        Me.txtVoucherTo.Text = ""
        Me.hidCustomer.Value = ""
        Me.chkReportType.Checked = False
        Me.hiditem.Value = ""
        Me.hidPartNumber.Value = ""
        Me.hidItemId.Value = ""
        Me.txtItem.Text = ""
        usrctrlPartNumber.UsrCtrlText = ""
        usrctrlPartNumber.UsrCtrl_AcceptChanges()
        usrctrlCustomer.UsrCtrlText = ""
        usrctrlCustomer.UsrCtrl_AcceptChanges()
        Me.cboOrderBy.SelectedIndex = 0
        cboStatus.SelectedValue = "-1"
        sb_SetParamValues()
        sb_FillDataSets()
        sb_LoadReport()
    End Sub
    Private Sub sb_LoadReport()
        Try


            'dbac.fn_ReportDataSet(alstrSQLMaster, strparam, DsPRRegMaster, "RP_00034_S_PurchaseReceiptRegMaster")


            Dim ReportFileNameMain As String
            Dim ReportFileNameMainMaster As String

            If Me.chkReportType.Checked Then
                ReportFileNameMain = Server.MapPath(".") & "\SalesOrderReg.rpt"
                crReportDocument.Load(ReportFileNameMain)
                crReportDocument.SetDataSource(Session("dsSalOrdReg"))
                crReportDocument.Subreports("SalesOrderRegTax").SetDataSource(Session("dsSalOrdRegTax"))
                crReportDocument.Subreports("SalesOrderRegOC").SetDataSource(Session("dsSalOrdRegOC"))
                If cboOrderBy.SelectedIndex = 0 Then
                    crReportDocument.DataDefinition.FormulaFields("GrpSort").Text = "{SalesOrderReg.No}"
                ElseIf cboOrderBy.SelectedIndex = 1 Then
                    crReportDocument.DataDefinition.FormulaFields("GrpSort").Text = "{SalesOrderReg.Date}"
                Else
                    crReportDocument.DataDefinition.FormulaFields("GrpSort").Text = "{SalesOrderReg.CustName}"
                End If
                crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
                crReportDocument.SetParameterValue("ReportDateTime", strdatime)
                crReportDocument.SetParameterValue("strSalOrdDate", rpSalOrdDate)
                crReportDocument.SetParameterValue("strDueDate", rpDueDate)
                crReportDocument.SetParameterValue("strVNo", rpSalOrdNo)
                crReportDocument.SetParameterValue("strCustomer", rpCustomer)
                crReportDocument.SetParameterValue("strItem", rpItem)
                crReportDocument.SetParameterValue("strStatus", rpStatus)
                crReportDocument.SetParameterValue("StrPartNo", rpPartno)
                crReportDocument.SetParameterValue("OrderBy", rpOrderBy)
                'crReportDocument.VerifyDatabase()
                crvSalesOrderReg.DataBind()
                crvSalesOrderReg.ReportSource = crReportDocument
                'crvSalesOrderReg.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
                'crvSalesOrderReg.SeparatePages = False
            Else
                ReportFileNameMainMaster = Server.MapPath(".") & "\SalesOrderRegMaster.rpt"

                crReportDocument.Load(ReportFileNameMainMaster)
                crReportDocument.SetDataSource(Session("dsSalOrdReg"))
                If cboOrderBy.SelectedIndex = 0 Then
                    crReportDocument.DataDefinition.FormulaFields("GrpSort").Text = "{SalesOrderReg.No}"
                ElseIf cboOrderBy.SelectedIndex = 1 Then
                    crReportDocument.DataDefinition.FormulaFields("GrpSort").Text = "{SalesOrderReg.Date}"
                Else
                    crReportDocument.DataDefinition.FormulaFields("GrpSort").Text = "{SalesOrderReg.CustName}"
                End If
                crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
                crReportDocument.SetParameterValue("ReportDateTime", strdatime)
                crReportDocument.SetParameterValue("strSalOrdDate", rpSalOrdDate)
                crReportDocument.SetParameterValue("strDueDate", rpDueDate)
                crReportDocument.SetParameterValue("strVNo", rpSalOrdNo)
                crReportDocument.SetParameterValue("strCustomer", rpCustomer)
                crReportDocument.SetParameterValue("strItem", rpItem)
                crReportDocument.SetParameterValue("strStatus", rpStatus)
                crReportDocument.SetParameterValue("StrPartNo", rpPartno)
                crReportDocument.SetParameterValue("OrderBy", rpOrderBy)
                crvSalesOrderReg.DataBind()
                crvSalesOrderReg.ReportSource = crReportDocument
                'crvSalesOrderReg.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
                'crvSalesOrderReg.SeparatePages = False
            End If
            usrctrlPartNumber.UsrCtrlText = hidPartNumber.Value
            usrctrlPartNumber.UsrCtrl_AcceptChanges()
            usrctrlCustomer.UsrCtrlText = hidCustomer.Value
            usrctrlCustomer.UsrCtrl_AcceptChanges()
            txtItem.Text = hiditem.Value
        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try
    End Sub
    Private Sub sb_FillDataSets()
        alstrSQL = "RP_00080_S_SalOrdReg"

        alstrSQLSubTax = "USP_50127_S_SalesOrderRegTax"
        alstrSQLSubOthers = "USP_50128_S_SalesOrderRegOther"

        'Session("companynm") = "MEHALA SALES CORPORATION"
        strparam = ""
        strparamSubOthers = ""


        If IsDate(strSalOrdCurDate) Then
            strparam = dbac.fn_concat("DateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, CDate(strSalOrdCurDate), 1)
        Else
            strparam = dbac.fn_concat("DateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
        End If
        If IsDate(txtDateTo.Value) Then
            strparam &= dbac.fn_concat("DateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, CDate(txtDateTo.Value), 1)
        Else
            strparam &= dbac.fn_concat("DateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
        End If
        If IsDate(txtDueDateFrom.Value) Then
            strparam &= dbac.fn_concat("DueDateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, CDate(Me.txtDueDateFrom.Value), 1)
        Else
            strparam &= dbac.fn_concat("DueDateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
        End If
        If IsDate(txtDueDateTo.Value) Then
            strparam &= dbac.fn_concat("DueDateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, CDate(Me.txtDueDateTo.Value), 1)
        Else
            strparam &= dbac.fn_concat("DueDateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
        End If
        strparam &= dbac.fn_concat("VNoFrom", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.txtVoucherFrom.Text, 1)
        strparam &= dbac.fn_concat("VNoTo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.txtVoucherTo.Text, 1)
        strparam &= dbac.fn_concat("PartNumber", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.hidPartNumber.Value, 1)
        strparam &= dbac.fn_concat("Customer", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.hidCustomer.Value, 1)
        If (cboStatus.SelectedItem.Value = -1) Then
            strparam &= dbac.fn_concat("IsActive", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
        Else
            strparam &= dbac.fn_concat("IsActive", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboStatus.SelectedItem.Value, 1)
        End If
        strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 0)


        'strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)




        Dim ds As New System.Data.DataSet
        dsSalOrdReg.Clear()

        dbac.fn_ReportDataSet(alstrSQL, strparam, dsSalOrdReg, "SalOrdReg")

        strparamSubTax = dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
        strparamSubTax &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
        strparamSubTax &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("finyear"), 0)

        strparamSubOthers = dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
        strparamSubOthers &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
        strparamSubOthers &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("finyear"), 0)

        If chkReportType.Checked = True Then
            dbac.fn_ReportDataSet(alstrSQLSubTax, strparamSubTax, dsSalOrdRegTax, "SalesOrderRegTax")
            dbac.fn_ReportDataSet(alstrSQLSubOthers, strparamSubOthers, dsSalOrdRegOC, "SalesOrderRegOC")
        End If

        Session("dsSalOrdReg") = dsSalOrdReg
        If chkReportType.Checked = True Then
            Session("dsSalOrdRegTax") = dsSalOrdRegTax.Tables("SalesOrderRegTax")
            Session("dsSalOrdRegOC") = dsSalOrdRegOC.Tables("SalesOrderRegOC")
        End If
    End Sub
    Private Sub sb_SetParamValues()

        If IsDate(Me.txtDateFrom.Value) And IsDate(Me.txtDateTo.Value) Then
            rpSalOrdDate = "Order Date: " & CStr(Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")) & " to " & CStr(Format(CDate(txtDateTo.Value), "dd-MMM-yyyy"))
        ElseIf IsDate(txtDateFrom.Value) Then
            rpSalOrdDate = "Order Date From:" & CStr(Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")) & ", " & WeekdayName(CDate(txtDateFrom.Value).DayOfWeek + 1)
        ElseIf IsDate(txtDateTo.Value) Then
            rpSalOrdDate = "Order Date upto: " & CStr(Format(CDate(txtDateTo.Value), "dd-MMM-yyyy"))
        Else
            rpSalOrdDate = ""
        End If
        If IsDate(Me.txtDueDateFrom.Value) And IsDate(Me.txtDueDateTo.Value) Then
            rpDueDate = "Due Date: " & CStr(Format(CDate(txtDueDateFrom.Value), "dd-MMM-yyyy")) & " to " & CStr(Format(CDate(txtDueDateTo.Value), "dd-MMM-yyyy"))
        ElseIf IsDate(txtDueDateFrom.Value) Then
            rpDueDate = "Due Date From:" & CStr(Format(CDate(txtDueDateFrom.Value), "dd-MMM-yyyy")) & ", " & WeekdayName(CDate(txtDueDateFrom.Value).DayOfWeek + 1)
        ElseIf IsDate(txtDueDateTo.Value) Then
            rpDueDate = "Due Date upto: " & CStr(Format(CDate(txtDueDateTo.Value), "dd-MMM-yyyy"))
        Else
            rpDueDate = ""
        End If

        If IsNumeric(Me.txtVoucherFrom.Text) And IsNumeric(Me.txtVoucherTo.Text) Then
            rpSalOrdNo = "V No: " & Me.txtVoucherFrom.Text & " to " & Me.txtVoucherTo.Text
        ElseIf IsNumeric(Me.txtVoucherFrom.Text) Then
            rpSalOrdNo = "V No: From " & Me.txtVoucherFrom.Text
        ElseIf IsNumeric(Me.txtVoucherTo.Text) Then
            rpSalOrdNo = "V No: upto " & Me.txtVoucherTo.Text
        Else
            rpSalOrdNo = ""
        End If
        If hiditem.Value.Trim.Length > 0 Then
            rpItem = "Item: " & hiditem.Value.Trim & "*"
        Else
            rpItem = ""
        End If

        If Me.hidCustomer.Value.Trim.Length > 0 Then
            rpCustomer = "Customer: " & Me.hidCustomer.Value.Trim & "*"
        Else
            rpCustomer = ""
        End If
        If hidPartNumber.Value.Trim.Length > 0 Then
            rpPartno = "Part Number: " & Me.hidPartNumber.Value.Trim
        Else
            rpPartno = ""
        End If
        rpOrderBy = "Order By: " & Me.cboOrderBy.SelectedItem.Text
        rpStatus = "Status: " & cboStatus.SelectedItem.Text
        If IsDate(Me.txtDateFrom.Value) Then
            strSalOrdCurDate = Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")
        Else
            'rpSalOrdDate = ""
            strSalOrdCurDate = ""
        End If

    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            dsSalOrdReg.Clear()
            Me.sb_SetParamValues()
            sb_FillDataSets()
            sb_LoadReport()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        Me.crReportDocument.Close()
        Me.crReportDocument = Nothing
        Me.crvSalesOrderReg = Nothing

    End Sub
End Class
