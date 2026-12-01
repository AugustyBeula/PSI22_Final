Option Explicit On
Imports System.Data.SqlClient
Imports System.Data
Partial Class Reports_RP_PurchaseReturnReg
    Inherits System.Web.UI.Page
    Dim DsPurRetReg As New DSPRetRegDetailed
    Dim DsPurRetRegTax As New DSPRetRegTax
    Dim DsPurRetRegOC As New DSPRetRegOC
    Dim DsPurRetRegMaster As New DSPRetRegMaster
    Dim strParam As String
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim dsUR As New DataSet
    Dim strSQL As String
    Dim alstrSQLMaster As String
    Dim strdatime As String

    Dim strPRCurDate As String
    Dim rpPRDate As String
    Dim rpPRNo As String
    Dim rpSupplier As String
    Dim rpStockpint As String
    Dim rpItem As String
    Dim rpStatus As String
    Dim rpPartNumber As String
    Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument()
    Private Sub sb_FillDatasets()
        strSQL = "RP_00050_S_PRetRegDetailed"
        alstrSQLMaster = "RP_00053_S_PRetRegMaster"
        'Session("companynm") = "MEHALA SALES CORPORATION"
        strParam = ""
        If IsDate(txtDateFrom.Value) Then
            strParam = dbac.fn_concat("PrDateFrom ", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, CDate(txtDateFrom.Value), 1)
        Else
            strParam = dbac.fn_concat("PrDateFrom ", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
        End If
        If IsDate(txtDateTo.Value) Then
            strParam &= dbac.fn_concat("PrDateTo ", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, CDate(txtDateTo.Value), 1)
        Else
            strParam &= dbac.fn_concat("PrDateTo ", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
        End If
        strParam &= dbac.fn_concat("VNoFrom", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.txtVoucherFrom.Text, 1)
        strParam &= dbac.fn_concat("VNoTo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.txtVoucherTo.Text, 1)

        strParam &= dbac.fn_concat("Item", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, hidPartNumber.Value.Trim, 1)

        'strParam &= dbac.fn_concat("Supplier", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.txtSupplier.Text, 1)
        strParam &= dbac.fn_concat("Supplier", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.hidSupplier.Value, 1)
        If (cboStatus.SelectedItem.Value = -1) Then
            strParam &= dbac.fn_concat("IsActive", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
        Else
            strParam &= dbac.fn_concat("IsActive", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, cboStatus.SelectedItem.Value, 1)
        End If

        If (cboStockPoint.SelectedItem.Value = -1) Then
            strParam &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, "", 1)
        Else
            strParam &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, cboStockPoint.SelectedValue, 1)
        End If

        strParam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)

        DsPurRetReg.Clear()
        DsPurRetRegTax.Clear()
        DsPurRetRegOC.Clear()
        DsPurRetRegMaster.Clear()
        If Me.chkIsDetailed.Checked Then
            dbac.fn_ReportDataSet(strSQL, strParam, DsPurRetReg, "RP_00050_S_PRetRegDetailed")
            strParam = dbac.fn_concat("PurchaseReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 0)
            dbac.fn_ReportDataSet("RP_00051_S_PRetRegTax", strParam, DsPurRetRegTax, "RP_00051_S_PRetRegTax")
            strParam = dbac.fn_concat("PurchaseReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 0)
            dbac.fn_ReportDataSet("RP_00052_S_PRetRegOC", strParam, DsPurRetRegOC, "RP_00052_S_PRetRegOC")

            Session("DsPurRetReg") = DsPurRetReg
            Session("DsPurRetRegTax") = DsPurRetRegTax
            Session("DsPurRetRegOC") = DsPurRetRegOC
        Else

            dbac.fn_ReportDataSet("RP_00053_S_PRetRegMaster", strParam, DsPurRetRegMaster, "RP_00053_S_PRetRegMaster")
            Session("DsPurRetRegMaster") = DsPurRetRegMaster
        End If
        '   UpdatePanelReport.Update()
    End Sub

    Private Sub sb_SetParamValues()
        rpPRDate = ""
        If IsDate(Me.txtDateFrom.Value) And IsDate(Me.txtDateTo.Value) Then
            rpPRDate = "PR Date: " & CStr(Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")) & " to " & CStr(Format(CDate(txtDateTo.Value), "dd-MMM-yyyy"))
        ElseIf IsDate(txtDateFrom.Value) Then
            rpPRDate = "PR Date: " & CStr(Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")) & ", " & WeekdayName(CDate(txtDateFrom.Value).DayOfWeek + 1)
        ElseIf IsDate(txtDateTo.Value) Then
        Else
            rpPRDate = ""
        End If
        If IsNumeric(Me.txtVoucherFrom.Text) And IsNumeric(Me.txtVoucherTo.Text) Then
            rpPRNo = "PR No: " & Me.txtVoucherFrom.Text & " to " & Me.txtVoucherTo.Text
        ElseIf IsNumeric(Me.txtVoucherFrom.Text) Then
            rpPRNo = "PR No: From " & Me.txtVoucherFrom.Text
        ElseIf IsNumeric(Me.txtVoucherTo.Text) Then
            rpPRNo = "PR No: upto " & Me.txtVoucherTo.Text
        Else
            rpPRNo = ""
        End If
        'If Me.txtSupplier.Text.Trim.Length > 0 Then
        '    rpSupplier = "Supplier: " & Me.txtSupplier.Text.Trim & "*"
        If Me.hidSupplier.Value.Trim.Length > 0 Then
            rpSupplier = "Supplier: " & Me.hidSupplier.Value.Trim & "*"
        Else
            rpSupplier = ""
        End If
        If Me.cboStockPoint.SelectedIndex = 0 Then
            rpStockpint = ""
        Else
            rpStockpint = "Stock Point: " & Me.cboStockPoint.SelectedItem.Text
        End If
        If hiditem.Value.Trim.Length > 0 Then
            rpItem = "Item: " & hiditem.Value.Trim & "*"
        Else
            rpItem = ""
        End If
        If hidPartNumber.Value.Trim.Length > 0 Then
            rpPartNumber = "Part Number: " & hidPartNumber.Value.Trim & "*"
        Else
            rpPartNumber = ""
        End If
        rpStatus = "Status: " & cboStatus.SelectedItem.Text
        If IsDate(Me.txtDateFrom.Value) Then
            strPRCurDate = Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")
        Else
            rpPRDate = ""
            strPRCurDate = ""
        End If
    End Sub

    Private Sub sb_LoadReport()
        Try
            Dim ReportFileName As String
            Dim ReportFileNameMaster As String

            If chkIsDetailed.Checked Then

                ReportFileName = Server.MapPath(".") & "\PurchaseReturnReg.rpt"
                crReportDocument.Load(ReportFileName)
                crReportDocument.SetDataSource(Session("DsPurRetReg"))
                crReportDocument.Subreports("PurchaseReturnTax").SetDataSource(Session("DsPurRetRegTax"))
                crReportDocument.Subreports("PurchaseReturnOC").SetDataSource(Session("DsPurRetRegOC"))
                CRVPurchaseReturnReg.ReportSource = crReportDocument
                'crReportDocument.VerifyDatabase()
                CRVPurchaseReturnReg.DataBind()
                crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
                crReportDocument.SetParameterValue("ReportDateTime", dbac.fn_LocalDt(Session("OffSet")))
                crReportDocument.SetParameterValue("strPRDate", rpPRDate)
                crReportDocument.SetParameterValue("strPRNo", rpPRNo)
                crReportDocument.SetParameterValue("strSupplier", rpSupplier)
                crReportDocument.SetParameterValue("StrPartNumber", rpPartNumber)
                crReportDocument.SetParameterValue("strStockpoint", rpStockpint)
                crReportDocument.SetParameterValue("strItem", rpItem)
                crReportDocument.SetParameterValue("StrStatus", rpStatus)
                'CRVPurchaseReturnReg.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
                'CRVPurchaseReturnReg.SeparatePages = False
            Else


                ReportFileNameMaster = Server.MapPath(".") & "\PurchaseReturnRegMaster.rpt"
                crReportDocument.Load(ReportFileNameMaster)
                crReportDocument.SetDataSource(Session("DsPurRetRegMaster"))
                CRVPurchaseReturnReg.ReportSource = crReportDocument
                'crReportDocument.VerifyDatabase()
                CRVPurchaseReturnReg.DataBind()
                crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("Companynm")))
                crReportDocument.SetParameterValue("ReportDateTime", dbac.fn_LocalDt(Session("OffSet")))
                crReportDocument.SetParameterValue("strPRDate", rpPRDate)
                crReportDocument.SetParameterValue("strPRNo", rpPRNo)
                crReportDocument.SetParameterValue("strSupplier", rpSupplier)
                crReportDocument.SetParameterValue("strStockpoint", rpStockpint)
                crReportDocument.SetParameterValue("strItem", rpItem)
                crReportDocument.SetParameterValue("StrStatus", rpStatus)
                'CRVPurchaseReturnReg.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
                'CRVPurchaseReturnReg.SeparatePages = False
            End If
            usrctrlPartNumber.UsrCtrlText = hidPartNumber.Value
            usrctrlPartNumber.UsrCtrl_AcceptChanges()
            txtItem.Text = hiditem.Value
        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            strdatime = dbac.fn_LocalDt(Session("offset"))
            Me.ClientScript.RegisterStartupScript(Me.GetType(), "test", "<script language='javascript'>RequestHandlerload();</script>")
            Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnDateTo',singleClick:false});</SCRIPT>")
            hidCurrDt.Value = strdatime
            Me.btnSearch.Attributes.Add("OnClick", "return fnFromToDateCompare();")


            If Not Page.IsPostBack Then
                sb_ModuleDet()
                sb_Rights()
                hidPartNumber.Value = ""
                hiditem.Value = ""
                hidItemId.Value = ""
                db_loaddropdown()
                sb_SetParamValues()
                sb_FillDatasets()

            Else
                sb_SetParamValues()
                sb_LoadReport()
            End If

            'sb_LoadReport()
            Me.RegisterStartupScript("usrctrlDiable", "<script language='javascript'>fnchkDetail();</script>")

        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try
    End Sub
    'Govind
#Region "Rights"
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.PURCHASERETURN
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
    Private Sub db_loaddropdown()
        Try
            Dim ds As DataSet
            Dim stringparam = ""
            stringparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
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
            sb_FillDatasets()
            sb_LoadReport()

            usrctrlSupplier.UsrCtrlText = hidSupplier.Value
            usrctrlSupplier.UsrCtrl_AcceptChanges()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Try
            DsPurRetReg.Clear()
            txtDateFrom.Value = ""
            txtDateTo.Value = ""
            txtVoucherFrom.Text = ""
            txtVoucherTo.Text = ""
            'Me.txtSupplier.Text = ""
            Me.hidSupplier.Value = ""
            txtItem.Text = ""

            cboStatus.SelectedValue = "-1"
            cboStockPoint.SelectedValue = "-1"
            chkIsDetailed.Checked = False
            hiditem.Value = ""
            hidPartNumber.Value = ""
            hidItemId.Value = ""
            txtItem.Text = ""
            usrctrlPartNumber.UsrCtrlText = ""
            usrctrlPartNumber.UsrCtrl_AcceptChanges()
            sb_LoadReport()
            btnSearch_Click(sender, e)
            CRVPurchaseReturnReg.ReportSource = ""
            CRVPurchaseReturnReg.DataBind()
        Catch ex As Exception
            Me.lblErrMsg.Text = ex.Message
        End Try

    End Sub

    'Protected Sub chkIsDetailed_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkIsDetailed.CheckedChanged
    '    Try
    '        If chkIsDetailed.Checked Then
    '            txtItem.Enabled = True
    '        Else
    '            txtItem.Enabled = False
    '            txtItem.Text = ""
    '        End If
    '    Catch ex As Exception

    '    End Try
    'End Sub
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
