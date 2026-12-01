Imports System.Data.SqlClient
Imports System.Data
Imports CrystalDecisions.CrystalReports.Engine
Partial Class Reports_RP_PurchaseBillReg
    Inherits System.Web.UI.Page
    Dim crReportDocumentMain As New ReportDocument()
    Dim crReportDocumentMainMaster As New ReportDocument()

    Dim DsPurBillReg As New DsPurchasebillReg
    Dim DsPurBillRegTax As New DsPurchaseBillRegTax
    Dim DsPurBillRegOC As New DsPurchaseBillOC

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

    Dim strPBillCurDate As String
    Dim rpPBillDate As String
    Dim rpPBillNo As String
    Dim rpSupplier As String
    Dim rpSuppRefNo As String
    Dim rpStatus As String
    Dim rpItem As String
    Dim rpOrderBy As String
    Dim rporderdisp As String
    Dim rpPartNumber As String

    Private Sub sb_LoadReport()
        Try
            'dbac.fn_ReportDataSet(alstrSQLMaster, strparam, DsPRRegMaster, "RP_00034_S_PurchaseReceiptRegMaster")
            Dim ReportFileNameMain As String
            Dim ReportFileNameMainMaster As String
            If Me.chkIsDetailed.Checked Then
                ReportFileNameMain = Server.MapPath(".") & "\PurchaseBillReg.rpt"
                crReportDocumentMain.Load(ReportFileNameMain)
                crReportDocumentMain.SetDataSource(Session("DsPurBillReg"))
                crReportDocumentMain.Subreports("PurchaseBillTax").SetDataSource(Session("DsPurBillRegTax"))
                crReportDocumentMain.Subreports("PurchaseBillOC").SetDataSource(Session("DsPurBillRegOC"))
                If cboOrderBy.SelectedIndex = 0 Then
                    crReportDocumentMain.DataDefinition.FormulaFields(0).Text = "{purchasebill.No}"
                ElseIf cboOrderBy.SelectedIndex = 1 Then
                    crReportDocumentMain.DataDefinition.FormulaFields(0).Text = "{purchasebill.Date}"
                Else
                    crReportDocumentMain.DataDefinition.FormulaFields(0).Text = "{purchasebill.SuppName}"
                End If
                crReportDocumentMain.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
                crReportDocumentMain.SetParameterValue("ReportDateTime", strdatime)
                crReportDocumentMain.SetParameterValue("strBillDate", rpPBillDate)
                crReportDocumentMain.SetParameterValue("strBillNo", rpPBillNo)
                crReportDocumentMain.SetParameterValue("strSupplier", rpSupplier)
                crReportDocumentMain.SetParameterValue("strSuppRefNo", rpSuppRefNo)
                crReportDocumentMain.SetParameterValue("StrStatus", rpStatus)
                crReportDocumentMain.SetParameterValue("strItem", rpItem)
                crReportDocumentMain.SetParameterValue("StrOrderDisp", rporderdisp)
                crReportDocumentMain.DataDefinition.FormulaFields(0).Text = rpOrderBy
                crReportDocumentMain.SetParameterValue("StrPartNumber", rpPartNumber)
                'crReportDocumentMain.VerifyDatabase()
                CRVPurchaseBillReg.DataBind()
                CRVPurchaseBillReg.ReportSource = crReportDocumentMain
                'CRVPurchaseBillReg.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
                'CRVPurchaseBillReg.SeparatePages = False
            Else
                ReportFileNameMainMaster = Server.MapPath(".") & "\PurchaseBillRegMaster.rpt"

                crReportDocumentMainMaster.Load(ReportFileNameMainMaster)
                crReportDocumentMainMaster.SetDataSource(Session("DsPurBillReg"))
                If cboOrderBy.SelectedIndex = 0 Then
                    crReportDocumentMainMaster.DataDefinition.FormulaFields(0).Text = "{purchasebill.No}"
                ElseIf cboOrderBy.SelectedIndex = 1 Then
                    crReportDocumentMainMaster.DataDefinition.FormulaFields(0).Text = "{purchasebill.Date}"
                Else
                    crReportDocumentMainMaster.DataDefinition.FormulaFields(0).Text = "{purchasebill.SuppName}"
                End If
                crReportDocumentMainMaster.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
                crReportDocumentMainMaster.SetParameterValue("ReportDateTime", strdatime)
                crReportDocumentMainMaster.SetParameterValue("strBillDate", rpPBillDate)
                crReportDocumentMainMaster.SetParameterValue("strBillNo", rpPBillNo)
                crReportDocumentMainMaster.SetParameterValue("strSupplier", rpSupplier)
                crReportDocumentMainMaster.SetParameterValue("strSuppRefNo", rpSuppRefNo)
                crReportDocumentMainMaster.SetParameterValue("strItem", rpItem)
                crReportDocumentMainMaster.SetParameterValue("StrStatus", rpStatus)
                crReportDocumentMainMaster.SetParameterValue("StrOrderDisp", rporderdisp)
                crReportDocumentMainMaster.DataDefinition.FormulaFields(0).Text = rpOrderBy
                CRVPurchaseBillReg.DataBind()
                CRVPurchaseBillReg.ReportSource = crReportDocumentMainMaster
                'CRVPurchaseBillReg.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
                'CRVPurchaseBillReg.SeparatePages = False
            End If
            usrctrlPartNumber.UsrCtrlText = hidPartNumber.Value
            usrctrlPartNumber.UsrCtrl_AcceptChanges()
            txtItem.Text = hiditem.Value
        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try
    End Sub
    Private Sub sb_FillDataSets()
        alstrSQL = "RP_00057_S_PurchaseBillReg"
        alstrSQLSubTax = "RP_00058_S_PurchaseBillRegTax"
        alstrSQLSubOthers = "RP_00059_S_PurchaseBillRegOC"

        strparam = ""
        strparamSubTax = ""
        strparamSubOthers = ""

        If IsDate(strPBillCurDate) Then
            strparam = dbac.fn_concat("DateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, CDate(strPBillCurDate), 1)
        Else
            strparam = dbac.fn_concat("DateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
        End If
        If IsDate(txtDateTo.value) Then
            strparam &= dbac.fn_concat("DateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, CDate(txtDateTo.value), 1)
        Else
            strparam &= dbac.fn_concat("DateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
        End If
        strparam &= dbac.fn_concat("VNoFrom", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.txtVoucherFrom.Text, 1)
        strparam &= dbac.fn_concat("VNoTo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.txtVoucherTo.Text, 1)
        strparam &= dbac.fn_concat("Item", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, hidPartNumber.Value, 1)
        'strparam &= dbac.fn_concat("Supplier", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.txtSupplier.Text, 1)
        strparam &= dbac.fn_concat("Supplier", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.hidSupplier.Value, 1)
        strparam &= dbac.fn_concat("SuppRefNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.txtSuppRefNo.Text, 1)
        If Me.cboStatus.SelectedValue = -1 Then
            strparam &= dbac.fn_concat("IsActive", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
        Else
            strparam &= dbac.fn_concat("IsActive", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.cboStatus.SelectedValue, 1)
        End If

        strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)

        strparamSubTax = dbac.fn_concat("DcPurchaseBillID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 0)
        strparamSubOthers = dbac.fn_concat("DcPurchaseBillID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 0)

        Dim ds As New System.Data.DataSet
        DsPurBillReg.Clear()
        DsPurBillRegTax.Clear()
        DsPurBillRegOC.Clear()
        dbac.fn_ReportDataSet(alstrSQL, strparam, DsPurBillReg, "PurchaseBillReg")
        dbac.fn_ReportDataSet(alstrSQLSubTax, strparamSubTax, DsPurBillRegTax, "PurchaseBillRegTax")
        dbac.fn_ReportDataSet(alstrSQLSubOthers, strparamSubOthers, DsPurBillRegOC, "PurchaseBillRegOC")
        Session("DsPurBillReg") = DsPurBillReg
        Session("DsPurBillRegTax") = DsPurBillRegTax
        Session("DsPurBillRegOC") = DsPurBillRegOC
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
            strdatime = dbac.fn_LocalDt(Session("offset"))
            'Me.btnSearch.Attributes.Add("OnClick", "return fnFromToDateCompare();")
            Me.btnSearch.Attributes.Add("OnClick", "return fnFromToDateCompare();")
            Me.lblErrMsg.Text = ""
            If Not Page.IsPostBack Then
                sb_ModuleDet()
                sb_Rights()
                hidPartNumber.Value = ""
                hiditem.Value = ""
                hidItemId.Value = ""
                strPBillCurDate = strdatime
                db_loaddropdown()
                Me.sb_SetParamValues()
                strPBillCurDate = strdatime
                rpPBillDate = "Bill Date: " & CStr(Format(CDate(strPBillCurDate), "dd-MMM-yyyy")) & ", " & WeekdayName(CDate(strPBillCurDate).DayOfWeek + 1)
                sb_FillDataSets()
                'sb_LoadReport()
            Else
                Me.sb_SetParamValues()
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
        dbac.ModuleId = ModuleRights.ModuleEnumtype.PURCHASEBILL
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
            DsPurBillReg.Clear()
            DsPurBillRegTax.Clear()
            DsPurBillRegOC.Clear()
            txtDateFrom.value = ""
            txtDateTo.value = ""
            txtVoucherFrom.Text = ""
            txtVoucherTo.Text = ""
            hidSupplier.Value = ""
            txtSuppRefNo.Text = ""
            cboStatus.SelectedValue = "-1"
            cboOrderBy.SelectedValue = "1"
            chkIsDetailed.Checked = False
            hiditem.Value = ""
            hidPartNumber.Value = ""
            hidItemId.Value = ""
            txtItem.Text = ""
            usrctrlPartNumber.UsrCtrlText = ""
            usrctrlPartNumber.UsrCtrl_AcceptChanges()
            btnSearch_Click(sender, e)
            CRVPurchaseBillReg.ReportSource = ""
            CRVPurchaseBillReg.DataBind()
        Catch ex As Exception
            Me.lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Private Sub db_loaddropdown()
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            DsPurBillReg.Clear()
            DsPurBillRegTax.Clear()
            DsPurBillRegOC.Clear()
            Me.sb_SetParamValues()
            sb_FillDataSets()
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

        If IsDate(Me.txtDateFrom.value) And IsDate(Me.txtDateTo.value) Then
            rpPBillDate = "Bill Date: " & CStr(Format(CDate(txtDateFrom.value), "dd-MMM-yyyy")) & " to " & CStr(Format(CDate(txtDateTo.Value), "dd-MMM-yyyy"))
        ElseIf IsDate(txtDateFrom.value) Then
            rpPBillDate = "Bill Date: " & CStr(Format(CDate(txtDateFrom.value), "dd-MMM-yyyy")) & ", " & WeekdayName(CDate(txtDateFrom.value).DayOfWeek + 1)
        ElseIf IsDate(txtDateTo.Value) Then
        Else
            rpPBillDate = ""
        End If
        If IsNumeric(Me.txtVoucherFrom.Text) And IsNumeric(Me.txtVoucherTo.Text) Then
            rpPBillNo = "Bill No: " & Me.txtVoucherFrom.Text & " to " & Me.txtVoucherTo.Text
        ElseIf IsNumeric(Me.txtVoucherFrom.Text) Then
            rpPBillNo = "Bill No: From " & Me.txtVoucherFrom.Text
        ElseIf IsNumeric(Me.txtVoucherTo.Text) Then
            rpPBillNo = "Bill No: upto " & Me.txtVoucherTo.Text
        Else
            rpPBillNo = ""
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
                rpOrderBy = "{purchasebill.No}"
                rporderdisp = "Order By : VNo "
            ElseIf Me.cboOrderBy.SelectedItem.Value = 2 Then
                rpOrderBy = "{purchasebill.Date}"
                rporderdisp = "Order By : VDate"
            Else
                rpOrderBy = "{purchasebill.SuppName}"
                rporderdisp = "Order By : Supplier"
            End If
        Else
            If Me.cboOrderBy.SelectedItem.Value = 1 Then
                rpOrderBy = "{purchasebill.No}"
                rporderdisp = "Order By : VNo "

            ElseIf Me.cboOrderBy.SelectedItem.Value = 2 Then
                rpOrderBy = "{purchasebill.Date}"
                rporderdisp = "Order By : VDate"

            Else
                rpOrderBy = "{purchasebill.SuppName}"
                rporderdisp = "Order By : Supplier"

            End If
        End If

        If IsDate(Me.txtDateFrom.Value) Then
            strPBillCurDate = Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")
        Else
            rpPBillDate = ""
            strPBillCurDate = ""
        End If

    End Sub

    Protected Sub CRVPurchaseBillReg_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles CRVPurchaseBillReg.Unload
        Me.crReportDocumentMain.Close()
        Me.crReportDocumentMain.Dispose()
        Me.crReportDocumentMainMaster.Close()
        Me.crReportDocumentMainMaster.Dispose()

    End Sub
End Class
