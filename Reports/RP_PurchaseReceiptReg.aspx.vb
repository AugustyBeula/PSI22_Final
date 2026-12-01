Imports System.Data.SqlClient
Imports System.Data
Imports CrystalDecisions.CrystalReports.Engine
Partial Class Reports_RP_PurchaseReceiptReg
    Inherits System.Web.UI.Page
    Dim DsPRReg As New DSPurchaseReceiptReg
    Dim DsPURRegSubTax As New DSPurchaseReceiptSubTax
    Dim DsPRRegSubOthers As New DSPurchaseReceiptSubOthers
    Dim DsPRRegMaster As New DsPurchaseReceiptRegMaster
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim dsUR As New DataSet
    Dim strparam As String
    Dim strparamSubTax As String
    Dim strparamSubOthers As String
    Dim alstrSQL As String
    Dim alstrSQLMaster As String
    Dim alstrSQLSubTax As String
    Dim alstrSQLSubOthers As String
    Dim strdatime As String
    Dim strPRCurDate As String
    Dim rpPRDate As String
    Dim rpPRNo As String
    Dim rpSupplier As String
    Dim rpSuppRefNo As String
    Dim rpStockpint As String
    Dim rpItem As String
    Dim rpStatus As String
    Dim rpOrderBy As String
    Dim rporderDisp As String
    Dim rpPartNumber As String
    Dim crReportDocumentMain As New ReportDocument()
    Dim crReportDocumentMainMaster As New ReportDocument()
    Private Sub sb_FillDatasets()
        alstrSQL = "RP_00030_S_PurchaseReceiptMain"
        alstrSQLSubTax = "RP_00031_S_PurchaseReceiptTax"
        alstrSQLSubOthers = "RP_00032_S_PurchaseReceiptOthers"
        alstrSQLMaster = "RP_00034_S_PurchaseReceiptRegMaster"
        'Session("companynm") = "MEHALA SALES CORPORATION"
        strparam = ""
        strparamSubTax = ""
        strparamSubOthers = ""

        If IsDate(txtDateFrom.Value) Then
            strparam = dbac.fn_concat("PRDateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, CDate(txtDateFrom.Value), 1)
        Else
            strparam = dbac.fn_concat("PRDateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
        End If
        If IsDate(txtDateTo.value) Then
            strparam &= dbac.fn_concat("PRDateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, CDate(txtDateTo.Value), 1)
        Else
            strparam &= dbac.fn_concat("PRDateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
        End If
        strparam &= dbac.fn_concat("VNoFrom", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.txtVoucherFrom.Text, 1)
        strparam &= dbac.fn_concat("VNoTo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.txtVoucherTo.Text, 1)
        'strparam &= dbac.fn_concat("Supplier", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.txtSupplier.Text, 1)
        strparam &= dbac.fn_concat("Supplier", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.hidSupplier.Value, 1)
        If Me.cboStatus.SelectedValue = -1 Then
            strparam &= dbac.fn_concat("IsActive", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
        Else
            strparam &= dbac.fn_concat("IsActive", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.cboStatus.SelectedValue, 1)
        End If
        strparam &= dbac.fn_concat("SuppRefNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.txtSuppRefNo.Text, 1)
        If (cboStockPoint.SelectedItem.Value = -1) Then
            strparam &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, "", 1)
        Else
            strparam &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, cboStockPoint.SelectedValue, 1)
        End If
        strparam &= dbac.fn_concat("Item", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.hidPartNumber.Value.Trim, 1)
        strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)

        strparamSubTax = dbac.fn_concat("POID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 0)

        strparamSubOthers = dbac.fn_concat("PRID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 0)

        Dim ds As New System.Data.DataSet
        DsPRReg.Clear()
        DsPURRegSubTax.Clear()
        DsPRRegSubOthers.Clear()
        DsPRRegMaster.Clear()
        If Me.chkIsDetailed.Checked Then
            dbac.fn_ReportDataSet(alstrSQL, strparam, DsPRReg, "RP_00030_S_PurchaseReceiptMain")
            dbac.fn_ReportDataSet(alstrSQLSubTax, strparamSubTax, DsPURRegSubTax, "RP_00031_S_PurchaseReceiptTax")
            dbac.fn_ReportDataSet(alstrSQLSubOthers, strparamSubOthers, DsPRRegSubOthers, "RP_00032_S_PurchaseReceiptOthers")

            Session("DsPRReg") = DsPRReg
            Session("DsPURRegSubTax") = DsPURRegSubTax
            Session("DsPRRegSubOthers") = DsPRRegSubOthers
        Else
            dbac.fn_ReportDataSet(alstrSQLMaster, strparam, DsPRRegMaster, "RP_00034_S_PurchaseReceiptRegMaster")
            Session("DsPRRegMaster") = DsPRRegMaster

        End If
        '   UpdatePanelReport.Update()
    End Sub

    Private Sub sb_LoadReport()
        Try

            Dim ReportFileNameMain As String
            Dim ReportFileNameMainMaster As String

            If Me.chkIsDetailed.Checked Then
                ReportFileNameMain = Server.MapPath(".") & "\PurchaseReceiptReg.rpt"
                crReportDocumentMain.Load(ReportFileNameMain)
                crReportDocumentMain.SetDataSource(Session("DsPRReg"))
                crReportDocumentMain.Subreports("PurchaseReceiptRegSubTax.rpt").SetDataSource(Session("DsPURRegSubTax"))
                crReportDocumentMain.Subreports("PurchaseReceiptRegSubOthers.rpt").SetDataSource(Session("DsPRRegSubOthers"))

                CRVPurchaseReceiptReg.DataBind()
                If cboOrderBy.SelectedIndex = 0 Then
                    crReportDocumentMain.DataDefinition.FormulaFields(0).Text = "{RP_00030_S_PurchaseReceiptMain.VNo}"
                ElseIf cboOrderBy.SelectedIndex = 1 Then
                    crReportDocumentMain.DataDefinition.FormulaFields(0).Text = "{RP_00030_S_PurchaseReceiptMain.Date}"
                Else
                    crReportDocumentMain.DataDefinition.FormulaFields(0).Text = "{RP_00030_S_PurchaseReceiptMain.Supplier}"
                End If
                'crReportDocumentMain.VerifyDatabase()                
                crReportDocumentMain.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
                crReportDocumentMain.SetParameterValue("ReportDateTime", strdatime)
                crReportDocumentMain.SetParameterValue("strPRDate", rpPRDate)
                crReportDocumentMain.SetParameterValue("strPRNo", rpPRNo)
                crReportDocumentMain.SetParameterValue("strSupplier", rpSupplier)
                crReportDocumentMain.SetParameterValue("strSuppRefNo", rpSuppRefNo)
                crReportDocumentMain.SetParameterValue("strStockpoint", rpStockpint)
                crReportDocumentMain.SetParameterValue("strItem", rpItem)
                crReportDocumentMain.SetParameterValue("strStatus", rpStatus)
                crReportDocumentMain.SetParameterValue("StrOrderDisp", rporderDisp)
                crReportDocumentMain.SetParameterValue("StrPartNumber", rpPartNumber)
                crReportDocumentMain.DataDefinition.FormulaFields(0).Text = rpOrderBy

                CRVPurchaseReceiptReg.ReportSource = crReportDocumentMain
                'CRVPurchaseReceiptReg.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
                'CRVPurchaseReceiptReg.SeparatePages = False
            Else
                ReportFileNameMainMaster = Server.MapPath(".") & "\PurchaseReceiptRegMaster.rpt"
                crReportDocumentMainMaster.Load(ReportFileNameMainMaster)
                crReportDocumentMainMaster.SetDataSource(Session("DsPRRegMaster"))
                If cboOrderBy.SelectedIndex = 0 Then
                    crReportDocumentMainMaster.DataDefinition.FormulaFields(0).Text = "{RP_00034_S_PurchaseReceiptRegMaster.VNo}"
                ElseIf cboOrderBy.SelectedIndex = 1 Then
                    crReportDocumentMainMaster.DataDefinition.FormulaFields(0).Text = "{RP_00034_S_PurchaseReceiptRegMaster.Date}"
                Else
                    crReportDocumentMainMaster.DataDefinition.FormulaFields(0).Text = "{RP_00034_S_PurchaseReceiptRegMaster.Supplier}"
                End If
                crReportDocumentMainMaster.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
                crReportDocumentMainMaster.SetParameterValue("ReportDateTime", strdatime)
                crReportDocumentMainMaster.SetParameterValue("strPRDate", rpPRDate)
                crReportDocumentMainMaster.SetParameterValue("strPRNo", rpPRNo)
                crReportDocumentMainMaster.SetParameterValue("strSupplier", rpSupplier)
                crReportDocumentMainMaster.SetParameterValue("strSuppRefNo", rpSuppRefNo)
                crReportDocumentMainMaster.SetParameterValue("strStockpoint", rpStockpint)
                crReportDocumentMainMaster.SetParameterValue("strItem", rpItem)
                crReportDocumentMainMaster.SetParameterValue("StrStatus", rpStatus)
                crReportDocumentMainMaster.SetParameterValue("StrOrderDisp", rporderDisp)
                crReportDocumentMainMaster.DataDefinition.FormulaFields(0).Text = rpOrderBy
                CRVPurchaseReceiptReg.DataBind()
                CRVPurchaseReceiptReg.ReportSource = crReportDocumentMainMaster
                'CRVPurchaseReceiptReg.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
                'CRVPurchaseReceiptReg.SeparatePages = False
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
            hidCurrDt.Value = strdatime

            Me.ClientScript.RegisterStartupScript(Me.GetType, "test", "<script language='javascript'>RequestHandlerload();</script>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
            Me.btnSearch.Attributes.Add("OnClick", "return fnFromToDateCompare();")

            If Not Page.IsPostBack Then
                sb_ModuleDet()
                sb_Rights()
                hidPartNumber.Value = ""
                hiditem.Value = ""
                hidItemId.Value = ""
                db_loaddropdown()
                sb_SetParamValues()
                strPRCurDate = strdatime
                rpPRDate = "PR Date: " & CStr(Format(CDate(strPRCurDate), "dd-MMM-yyyy")) & ", " & WeekdayName(CDate(strPRCurDate).DayOfWeek + 1)
                sb_FillDatasets()
                'sb_LoadReport()
            Else
                sb_SetParamValues()
                sb_LoadReport()
            End If
            Me.ClientScript.RegisterStartupScript(Me.GetType, "usrctrlDiable", "<script language='javascript'>fnchkDetail();</script>")

        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try
    End Sub
    'Govind
#Region "Rights"
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.PURCHASERECEIPT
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
        Try
            DsPRReg.Clear()
            DsPRRegMaster.Clear()
            DsPURRegSubTax.Clear()
            DsPRRegSubOthers.Clear()
            txtDateFrom.Value = ""
            txtDateTo.Value = ""
            txtVoucherFrom.Text = ""
            txtVoucherTo.Text = ""
            'txtSupplier.Text = ""
            hidSupplier.Value = ""
            txtSuppRefNo.Text = ""
            cboStockPoint.SelectedIndex = -1
            cboStatus.SelectedValue = "-1"
            cboOrderBy.SelectedValue = "1"
            chkIsDetailed.Checked = False
            hiditem.Value = ""
            hidPartNumber.Value = ""
            hidItemId.Value = ""
            txtItem.Text = ""
            usrctrlPartNumber.UsrCtrlText = ""
            usrctrlPartNumber.UsrCtrl_AcceptChanges()
            sb_LoadReport()
            btnSearch_Click(sender, e)
            CRVPurchaseReceiptReg.ReportSource = ""
            CRVPurchaseReceiptReg.DataBind()
        Catch ex As Exception
            Me.lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Private Sub db_loaddropdown()
        Try
            Dim ds As New DataSet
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
            DsPRReg.Clear()
            DsPRRegMaster.Clear()
            DsPURRegSubTax.Clear()
            DsPRRegSubOthers.Clear()
            Me.sb_SetParamValues()
            sb_FillDatasets()
            sb_LoadReport()

            usrctrlSupplier.UsrCtrlText = hidSupplier.Value
            usrctrlSupplier.UsrCtrl_AcceptChanges()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    'Protected Sub chkReportType_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkReportType.CheckedChanged
    '    Try
    '        If chkReportType.Checked Then
    '            txtItem.Enabled = True
    '        Else
    '            txtItem.Text = ""
    '            txtItem.Enabled = False
    '        End If
    '    Catch ex As Exception

    '    End Try
    'End Sub
    Private Sub sb_SetParamValues()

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
            If Me.txtSuppRefNo.Text.Trim.Length > 0 Then
                rpSuppRefNo = "Supplier Ref.: " & Me.txtSuppRefNo.Text.Trim & "*"
            Else
                rpSuppRefNo = ""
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
            If chkIsDetailed.Checked = True Then
                If Me.cboOrderBy.SelectedItem.Value = 1 Then
                    rpOrderBy = "{RP_00030_S_PurchaseReceiptMain.VNo}"
                    rporderDisp = "Order By : VNo "
                ElseIf Me.cboOrderBy.SelectedItem.Value = 2 Then
                    rpOrderBy = "{RP_00030_S_PurchaseReceiptMain.Date}"
                    rporderDisp = "Order By : VDate"
                Else
                    rpOrderBy = "{RP_00030_S_PurchaseReceiptMain.Supplier}"
                    rporderDisp = "Order By : Supplier"
                End If
            Else
                If Me.cboOrderBy.SelectedItem.Value = 1 Then
                    rpOrderBy = "{RP_00034_S_PurchaseReceiptRegMaster.VNo}"
                    rporderDisp = "Order By : VNo "

                ElseIf Me.cboOrderBy.SelectedItem.Value = 2 Then
                    rpOrderBy = "{RP_00034_S_PurchaseReceiptRegMaster.Date}"
                    rporderDisp = "Order By : VDate"

                Else
                    rpOrderBy = "{RP_00034_S_PurchaseReceiptRegMaster.Supplier}"
                    rporderDisp = "Order By : Supplier"

                End If
            End If
            If IsDate(txtDateFrom.Value) Then
                strPRCurDate = Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")
            Else
                rpPRDate = ""
                strPRCurDate = ""
            End If

    End Sub
    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        Try
            crReportDocumentMain.Close()
            crReportDocumentMainMaster.Close()
            crReportDocumentMain.Dispose()
            crReportDocumentMainMaster.Dispose()

            GC.Collect()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
End Class
