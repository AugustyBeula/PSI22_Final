Imports System.Data.SqlClient
Imports System.Data
Imports CrystalDecisions.CrystalReports.Engine


Partial Class Reports_RP_SalesReturnReg
    Inherits System.Web.UI.Page
    Dim crReportDocument As New ReportDocument()
    Dim dsSalRetReg As New DSSalesReturnReg
    Dim dsSalRetRegTax As New DSSalesReturnRegTax
    Dim dsSalRetRegOC As New DSSalesReturnRegOC
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim dsUR As New DataSet
    Dim strparam As String
    Dim alstrSQL As String
    Dim alstrSQLMaster As String
    Dim strdatime As String
    Dim strSalRetDate As String
    Dim rpSalRetDate As String
    Dim rpSalRetNo As String
    Dim rpCustomer As String
    Dim rpItem As String
    Dim rpStockPoint As String
    Dim rpOrderBy As String
    Dim rpPartNo As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If

        strdatime = dbac.fn_LocalDt(Session("offset"))
        hidCurrDt.Value = strdatime
        If Page.IsPostBack Then
            If Not Session("dsSalRetReg") Is Nothing Then
                sb_SetParamValues()
                sb_LoadReport()
            End If
        End If
        Me.ClientScript.RegisterStartupScript(Me.GetType, "test", "<script language='javascript'>RequestHandlerload();</script>")
        Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
        Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
        strdatime = dbac.fn_LocalDt(Session("offset"))
        Me.btnSearch.Attributes.Add("OnClick", "return fninvReturnDateno();")
        'Me.btnSearch.Attributes.Add("OnClick", "return fnDueDateCompare();")
        Me.lblErrMsg.Text = ""
        If Not Page.IsPostBack Then
            sb_ModuleDet()
            sb_Rights()
            hidPartNumber.Value = ""
            hiditem.Value = ""
            hidItemId.Value = ""
            hidCustomer.Value = ""
            Me.sb_loaddropdown()
            Me.sb_SetParamValues()
            sb_FillDataSets()
        End If
        Me.sb_SetParamValues()
        sb_LoadReport()
        Me.ClientScript.RegisterStartupScript(Me.GetType, "usrctrlDiable", "<script language='javascript'>fnchkDetail();</script>")


    End Sub
    'Govind
#Region "Rights"
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.SALESRETURN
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
        cboStockPoint.SelectedValue = "-1"
        btnSearch_Click(sender, e)
    End Sub
    Private Sub sb_LoadReport()
        Try
            'dbac.fn_ReportDataSet(alstrSQLMaster, strparam, DsPRRegMaster, "RP_00034_S_PurchaseReceiptRegMaster")
            Dim ReportFileNameMain As String
            Dim ReportFileNameMainMaster As String

            If Me.chkReportType.Checked Then
                ReportFileNameMain = Server.MapPath(".") & "\SalesReturnReg.rpt"
                crReportDocument.Load(ReportFileNameMain)
                crReportDocument.SetDataSource(Session("dsSalRetReg"))
                crReportDocument.Subreports("SalesReturnRegTax").SetDataSource((Session("dsSalRetRegTax")))
                crReportDocument.Subreports("SalesReturnRegOC").SetDataSource((Session("dsSalRetRegOC")))
                If cboOrderBy.SelectedIndex = 0 Then
                    crReportDocument.DataDefinition.FormulaFields("GrpSort").Text = "{SalesReturnReg.No}"
                ElseIf cboOrderBy.SelectedIndex = 1 Then
                    crReportDocument.DataDefinition.FormulaFields("GrpSort").Text = "{SalesReturnReg.Date}"
                Else
                    crReportDocument.DataDefinition.FormulaFields("GrpSort").Text = "{SalesReturnReg.CustName}"
                End If
                crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
                crReportDocument.SetParameterValue("ReportDateTime", strdatime)
                crReportDocument.SetParameterValue("strSalRetDate", rpSalRetDate)
                crReportDocument.SetParameterValue("strVNo", rpSalRetNo)
                crReportDocument.SetParameterValue("strCustomer", rpCustomer)
                crReportDocument.SetParameterValue("strItem", rpItem)
                crReportDocument.SetParameterValue("strStockPoint", Me.rpStockPoint)
                crReportDocument.SetParameterValue("OrderBy", rpOrderBy)
                crReportDocument.SetParameterValue("PartNo", rpPartNo)


                'crReportDocument.VerifyDatabase()
                crvSalesDeliveryReg.DataBind()
                crvSalesDeliveryReg.ReportSource = crReportDocument
                'crvSalesDeliveryReg.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
                'crvSalesDeliveryReg.SeparatePages = False
            Else
                ReportFileNameMainMaster = Server.MapPath(".") & "\SalesReturnRegMaster.rpt"

                crReportDocument.Load(ReportFileNameMainMaster)
                crReportDocument.SetDataSource(Session("dsSalRetReg"))
                If cboOrderBy.SelectedIndex = 0 Then
                    crReportDocument.DataDefinition.FormulaFields("GrpSort").Text = "{SalesReturnReg.No}"
                ElseIf cboOrderBy.SelectedIndex = 1 Then
                    crReportDocument.DataDefinition.FormulaFields("GrpSort").Text = "{SalesReturnReg.Date}"
                Else
                    crReportDocument.DataDefinition.FormulaFields("GrpSort").Text = "{SalesReturnReg.CustName}"
                End If
                crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
                crReportDocument.SetParameterValue("ReportDateTime", strdatime)
                crReportDocument.SetParameterValue("strSalRetDate", rpSalRetDate)
                crReportDocument.SetParameterValue("strVNo", rpSalRetNo)
                crReportDocument.SetParameterValue("strCustomer", rpCustomer)
                crReportDocument.SetParameterValue("strItem", rpItem)
                crReportDocument.SetParameterValue("strStockPoint", Me.rpStockPoint)
                crReportDocument.SetParameterValue("OrderBy", rpOrderBy)
                crReportDocument.SetParameterValue("PartNo", rpPartNo)
                crvSalesDeliveryReg.DataBind()
                crvSalesDeliveryReg.ReportSource = crReportDocument
                'crvSalesDeliveryReg.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
                'crvSalesDeliveryReg.SeparatePages = False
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
        alstrSQL = "RP_00083_S_SalesReturnReg"
        'Session("companynm") = "MEHALA SALES CORPORATION"
        strparam = ""
        If IsDate(strSalRetDate) Then
            strparam = dbac.fn_concat("DateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, CDate(strSalRetDate), 1)
        Else
            strparam = dbac.fn_concat("DateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
        End If
        If IsDate(txtDateTo.Value) Then
            strparam &= dbac.fn_concat("DateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, CDate(txtDateTo.Value), 1)
        Else
            strparam &= dbac.fn_concat("DateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
        End If
        strparam &= dbac.fn_concat("VNoFrom", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.txtVoucherFrom.Text, 1)
        strparam &= dbac.fn_concat("VNoTo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.txtVoucherTo.Text, 1)
        strparam &= dbac.fn_concat("PartNumber", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.hidPartNumber.Value, 1)
        strparam &= dbac.fn_concat("Customer", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.hidCustomer.Value, 1)
        If (Me.cboStockPoint.SelectedIndex = -1 Or Me.cboStockPoint.SelectedIndex = 0) Then
            strparam &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
        Else
            strparam &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.cboStockPoint.SelectedValue, 1)
        End If
        'strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 0)
        strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)

        dsSalRetReg.Clear()
        dsSalRetRegTax.Clear()
        dsSalRetRegOC.Clear()

        dbac.fn_ReportDataSet(alstrSQL, strparam, dsSalRetReg, "SalesReturnReg")
        strparam = dbac.fn_concat("SaleReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 0)
        dbac.fn_ReportDataSet("RP_00084_S_SalesReturnRegTax", strparam, dsSalRetRegTax, "SalesReturnRegTax")
        dbac.fn_ReportDataSet("RP_00085_S_SalesReturnRegOC", strparam, dsSalRetRegOC, "SalesReturnRegOC")

        Session("dsSalRetReg") = dsSalRetReg
        Session("dsSalRetRegTax") = dsSalRetRegTax
        Session("dsSalRetRegOC") = dsSalRetRegOC

    End Sub
    Private Sub sb_SetParamValues()

        If IsDate(Me.txtDateFrom.Value) And IsDate(Me.txtDateTo.Value) Then
            rpSalRetDate = "Ret. Date: " & CStr(Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")) & " to " & CStr(Format(CDate(txtDateTo.Value), "dd-MMM-yyyy"))
        ElseIf IsDate(txtDateFrom.Value) Then
            rpSalRetDate = "Ret. Date From:" & CStr(Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")) & ", " & WeekdayName(CDate(txtDateFrom.Value).DayOfWeek + 1)
        ElseIf IsDate(txtDateTo.Value) Then
            rpSalRetDate = "Ret. Date upto: " & CStr(Format(CDate(txtDateTo.Value), "dd-MMM-yyyy"))
        Else
            rpSalRetDate = ""
        End If

        If IsNumeric(Me.txtVoucherFrom.Text) And IsNumeric(Me.txtVoucherTo.Text) Then
            rpSalRetNo = "V No: " & Me.txtVoucherFrom.Text & " to " & Me.txtVoucherTo.Text
        ElseIf IsNumeric(Me.txtVoucherFrom.Text) Then
            rpSalRetNo = "V No: From " & Me.txtVoucherFrom.Text
        ElseIf IsNumeric(Me.txtVoucherTo.Text) Then
            rpSalRetNo = "V No: upto " & Me.txtVoucherTo.Text
        Else
            rpSalRetNo = ""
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

        If IsDate(Me.txtDateFrom.Value) Then
            strSalRetDate = Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")
        Else
            'rpSalRetDate = ""
            strSalRetDate = ""
        End If
        If cboStockPoint.SelectedValue = -1 Then
            rpStockPoint = "Stock point: ALL"
        Else
            rpStockPoint = "Stock point: " + Me.cboStockPoint.SelectedItem.Text
        End If
        rpOrderBy = "Order By: " & cboOrderBy.SelectedItem.Text
        If hidPartNumber.Value.Trim.Length > 0 Then
            rpPartNo = "Part Number: " & hidPartNumber.Value.Trim
        Else
            rpPartNo = ""
        End If
    End Sub
    Private Sub sb_loaddropdown()
        Try
            Dim ds As DataSet

            Dim stringparam = ""
            stringparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
            ds = dbac.fn_sp_DataSet("RP_00033_S_StockPoint", stringparam)
            If Not ds Is Nothing Then
                dbac.sb_SelectInAssign(cboStockPoint, "Name", "StockPointID", ds.Tables(0))
                dbac.sb_SelectInList(cboStockPoint, -1)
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
        Try
            crReportDocument.Close()
            crReportDocument.Dispose()

            GC.Collect()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

End Class
