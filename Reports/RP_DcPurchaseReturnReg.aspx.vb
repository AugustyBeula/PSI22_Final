Imports System.Data.SqlClient
Imports System.Data
Imports CrystalDecisions.CrystalReports.Engine

Partial Class Reports_RP_DcPurchaseReturnReg
    Inherits System.Web.UI.Page
    Dim crReportDocumentMain As New ReportDocument()
    Dim crReportDocumentMainMaster As New ReportDocument()

    Dim DcPurRetReg As New DsDcPurRetReg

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
    Dim rpDCPRetDate As String
    Dim rpDCPRetBillNo As String
    Dim rpSupplier As String

    Dim rpStockpint As String
    Dim rpItem As String
    Dim rpStatus As String
    Dim rpOrderDisp As String
    Dim rpOrderBy As String
    Dim rpPartNumber As String

    Private Sub sb_LoadReport()
        Try

            'dbac.fn_ReportDataSet(alstrSQLMaster, strparam, DsPRRegMaster, "RP_00034_S_PurchaseReceiptRegMaster")
            Dim ReportFileNameMain As String
            Dim ReportFileNameMainMaster As String

            If Me.chkIsDetailed.Checked Then
                ReportFileNameMain = Server.MapPath(".") & "\DcPurRetReg.rpt"
                crReportDocumentMain.Load(ReportFileNameMain)
                crReportDocumentMain.SetDataSource(Session("DcPurRetReg"))
                If cboOrderBy.SelectedIndex = 0 Then
                    crReportDocumentMain.DataDefinition.FormulaFields(0).Text = "{dcpurchasereturn.VNo}"
                ElseIf cboOrderBy.SelectedIndex = 1 Then
                    crReportDocumentMain.DataDefinition.FormulaFields(0).Text = "{dcpurchasereturn.Date}"
                Else
                    crReportDocumentMain.DataDefinition.FormulaFields(0).Text = "{dcpurchasereturn.Supplier}"
                End If
                crReportDocumentMain.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
                crReportDocumentMain.SetParameterValue("ReportDateTime", strdatime)
                crReportDocumentMain.SetParameterValue("strDCPRetDate", rpDCPRetDate)
                crReportDocumentMain.SetParameterValue("strDcPRetNo", rpDCPRetBillNo)
                crReportDocumentMain.SetParameterValue("strSupplier", rpSupplier)
                crReportDocumentMain.SetParameterValue("strStockpoint", rpStockpint)
                crReportDocumentMain.SetParameterValue("strItem", rpItem)
                crReportDocumentMain.SetParameterValue("StrStatus", rpStatus)
                crReportDocumentMain.SetParameterValue("StrOrderDisp", rpOrderDisp)
                crReportDocumentMain.SetParameterValue("StrPartNumber", rpPartNumber)
                crReportDocumentMain.DataDefinition.FormulaFields(0).Text = rpOrderBy
                'crReportDocumentMain.VerifyDatabase()
                CRVDcPurRetReg.DataBind()
                CRVDcPurRetReg.ReportSource = crReportDocumentMain
                'CRVDcPurRetReg.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
                'CRVDcPurRetReg.SeparatePages = False
            Else
                ReportFileNameMainMaster = Server.MapPath(".") & "\DcPurRetRegMaster.rpt"

                crReportDocumentMainMaster.Load(ReportFileNameMainMaster)
                crReportDocumentMainMaster.SetDataSource(Session("DcPurRetReg"))
                If cboOrderBy.SelectedIndex = 0 Then
                    crReportDocumentMainMaster.DataDefinition.FormulaFields(0).Text = "{dcpurchasereturn.VNo}"
                ElseIf cboOrderBy.SelectedIndex = 1 Then
                    crReportDocumentMainMaster.DataDefinition.FormulaFields(0).Text = "{dcpurchasereturn.Date}"
                Else
                    crReportDocumentMainMaster.DataDefinition.FormulaFields(0).Text = "{dcpurchasereturn.Supplier}"
                End If
                crReportDocumentMainMaster.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
                crReportDocumentMainMaster.SetParameterValue("ReportDateTime", strdatime)
                crReportDocumentMainMaster.SetParameterValue("strDCPRetDate", rpDCPRetDate)
                crReportDocumentMainMaster.SetParameterValue("strDcPRetNo", rpDCPRetBillNo)
                crReportDocumentMainMaster.SetParameterValue("strSupplier", rpSupplier)
                crReportDocumentMainMaster.SetParameterValue("strStockpoint", rpStockpint)
                crReportDocumentMainMaster.SetParameterValue("strItem", rpItem)
                crReportDocumentMainMaster.SetParameterValue("StrStatus", rpStatus)
                crReportDocumentMainMaster.SetParameterValue("StrOrderDisp", rpOrderDisp)
                crReportDocumentMainMaster.DataDefinition.FormulaFields(0).Text = rpOrderBy
                CRVDcPurRetReg.DataBind()
                CRVDcPurRetReg.ReportSource = crReportDocumentMainMaster
                'CRVPurchaseBillReg.RefreshReport()
                'CRVDcPurRetReg.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
                'CRVDcPurRetReg.SeparatePages = False
            End If
            usrctrlPartNumber.UsrCtrlText = hidPartNumber.Value
            usrctrlPartNumber.UsrCtrl_AcceptChanges()
            txtItem.Text = hiditem.Value
        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try
    End Sub
    Private Sub sb_FillDataSets()
        alstrSQL = "RP_00061_S_DcPurRetReg"
        'Session("companynm") = "MEHALA SALES CORPORATION"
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
        'strparam &= dbac.fn_concat("Supplier", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.txtSupplier.Text, 1)
        strparam &= dbac.fn_concat("Supplier", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.hidSupplier.Value, 1)

        If Me.cboStatus.SelectedValue = -1 Then
            strparam &= dbac.fn_concat("IsActive", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
        Else
            strparam &= dbac.fn_concat("IsActive", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.cboStatus.SelectedValue, 1)
        End If

        If (cboStockPoint.SelectedItem.Value = -1) Then
            strparam &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, "", 1)
        Else
            strparam &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, cboStockPoint.SelectedValue, 1)
        End If
        strparam &= dbac.fn_concat("Item", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.hidPartNumber.Value, 1)
        strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
        Dim ds As New System.Data.DataSet
        DcPurRetReg.Clear()
        dbac.fn_ReportDataSet(alstrSQL, strparam, DcPurRetReg, "DcPurRetReg")
        Session("DcPurRetReg") = DcPurRetReg
    End Sub
    Private Sub sb_SetParamValues()

        If IsDate(Me.txtDateFrom.value) And IsDate(Me.txtDateTo.value) Then
            rpDCPRetDate = "Ret. Date From: " & CStr(Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")) & " to " & CStr(Format(CDate(txtDateTo.Value), "dd-MMM-yyyy"))
        ElseIf IsDate(txtDateFrom.Value) Then
            rpDCPRetDate = "Ret. Date From: " & CStr(Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")) & ", " & WeekdayName(CDate(txtDateFrom.Value).DayOfWeek + 1)
        ElseIf IsDate(txtDateTo.Value) Then
            rpDCPRetDate = "Ret. Date upto: " & CStr(Format(CDate(txtDateTo.Value), "dd-MMM-yyyy"))
        Else
            rpDCPRetDate = ""
        End If
        If IsNumeric(Me.txtVoucherFrom.Text) And IsNumeric(Me.txtVoucherTo.Text) Then
            rpDCPRetBillNo = "V. No From: " & Me.txtVoucherFrom.Text & " to " & Me.txtVoucherTo.Text
        ElseIf IsNumeric(Me.txtVoucherFrom.Text) Then
            rpDCPRetBillNo = "V. No From: " & Me.txtVoucherFrom.Text
        ElseIf IsNumeric(Me.txtVoucherTo.Text) Then
            rpDCPRetBillNo = "V. No upto: " & Me.txtVoucherTo.Text
        Else
            rpDCPRetBillNo = ""
        End If
        'If Me.txtSupplier.Text.Trim.Length > 0 Then
        '    rpSupplier = "Supplier: " & Me.txtSupplier.Text.Trim & "*"
        If Me.hidSupplier.Value.Trim.Length > 0 Then
            rpSupplier = "Supplier: " & Me.hidSupplier.Value.Trim & "*"
        Else
            rpSupplier = ""
        End If
        If Me.cboStatus.SelectedValue = -1 Then
            strparam &= dbac.fn_concat("IsActive", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
        Else
            strparam &= dbac.fn_concat("IsActive", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.cboStatus.SelectedValue, 1)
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
                rpOrderBy = "{dcpurchasereturn.VNo}"
                rpOrderDisp = "Order By : VNo "
            ElseIf Me.cboOrderBy.SelectedItem.Value = 2 Then
                rpOrderBy = "{dcpurchasereturn.Date}"
                rpOrderDisp = "Order By : VDate"
            Else
                rpOrderBy = "{dcpurchasereturn.Supplier}"
                rpOrderDisp = "Order By : Supplier"
            End If
        Else
            If Me.cboOrderBy.SelectedItem.Value = 1 Then
                rpOrderBy = "{dcpurchasereturn.VNo}"
                rpOrderDisp = "Order By : VNo "

            ElseIf Me.cboOrderBy.SelectedItem.Value = 2 Then
                rpOrderBy = "{dcpurchasereturn.Date}"
                rpOrderDisp = "Order By : VDate"

            Else
                rpOrderBy = "{dcpurchasereturn.Supplier}"
                rpOrderDisp = "Order By : Supplier"

            End If
        End If
        If IsDate(Me.txtDateFrom.Value) Then
            strPBillCurDate = Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")
        Else
            rpDCPRetDate = ""
            strPBillCurDate = ""
        End If

    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            Me.ClientScript.RegisterStartupScript(Me.GetType, "test", "<script language='javascript'>RequestHandlerload();</script>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
            strdatime = dbac.fn_LocalDt(Session("offset"))
            hidCurrDt.Value = strdatime
            Me.lblErrMsg.Text = ""
            If Not Page.IsPostBack Then
                sb_ModuleDet()
                sb_Rights()

                db_loaddropdown()

                Me.sb_SetParamValues()
                strPBillCurDate = strdatime
                rpDCPRetDate = "Ret. Date: " & CStr(Format(CDate(strdatime), "dd-MMM-yyyy"))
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
        dbac.ModuleId = ModuleRights.ModuleEnumtype.DCPURCHASERETURN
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

    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        'Clean up
        crReportDocumentMain.Close()
        crReportDocumentMain.Dispose()
        CRVDcPurRetReg.Dispose()
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            DcPurRetReg.Clear()
            Me.sb_SetParamValues()
            sb_FillDataSets()
            sb_LoadReport()

            usrctrlSupplier.UsrCtrlText = hidSupplier.Value
            usrctrlSupplier.UsrCtrl_AcceptChanges()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        txtDateFrom.Value = ""
        txtDateTo.Value = ""
        txtItem.Text = ""
        'txtSupplier.Text = ""
        hidSupplier.Value = ""
        txtVoucherFrom.Text = ""
        txtVoucherTo.Text = ""
        cboOrderBy.SelectedValue = "1"
        cboStatus.SelectedValue = "-1"
        cboStockPoint.SelectedValue = "-1"
        chkIsDetailed.Checked = False
        hiditem.Value = ""
        hidPartNumber.Value = ""
        hidItemId.Value = ""
        txtItem.Text = ""
        usrctrlPartNumber.UsrCtrlText = ""
        usrctrlPartNumber.UsrCtrl_AcceptChanges()
        btnSearch_Click(sender, e)
        CRVDcPurRetReg.ReportSource = ""
        CRVDcPurRetReg.DataBind()
    End Sub
End Class
