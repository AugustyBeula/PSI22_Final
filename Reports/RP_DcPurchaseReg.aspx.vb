Option Explicit On
Imports System.Data
Imports System.Data.SqlClient
Imports CrystalDecisions.CrystalReports.Engine


Partial Class Reports_RP_DcPurchaseReg
    Inherits System.Web.UI.Page
    Dim DsDcPurReg As New DsDcPurchaseReg
    'Dim DsPRRegSubTax As New DSPurchaseReceiptSubTax
    'Dim DsPRRegSubOthers As New DSPurchaseReceiptSubOthers
    'Dim DsPRRegMaster As New DsPurchaseReceiptRegMaster
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim dsUR As New DataSet
    Dim strparam As String

    Dim alstrSQL As String
    Dim alstrSQLMaster As String
    Dim strdatime As String
    Dim rpDueDate As String
    Dim strDCPCurDate As String
    Dim rpDCPDate As String
    Dim rpDCPNo As String
    Dim rpSupplier As String
    Dim rpSuppRefNo As String
    Dim rpStockpint As String
    Dim rpItem As String
    Dim rpStatus As String
    Dim rpOrderDisp As String
    Dim rporderby As String
    Dim rpPartNumber As String
    Dim crReportDocumentDetailed As New ReportDocument()
    Dim crReportDocumentMaster As New ReportDocument()
    Private Sub sb_FillDatasets()
        Try

            alstrSQL = "RP_00056_S_DcPurchaseReg"

            'Session("companynm") = "MEHALA SALES CORPORATION"
            strdatime = dbac.fn_LocalDt(Session("offset"))
            hidCurrDt.Value = strdatime
            If IsDate(strDCPCurDate) Then
                strparam = dbac.fn_concat("PRDateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, CDate(strDCPCurDate), 1)
            Else
                strparam = dbac.fn_concat("PRDateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
            End If
            If IsDate(txtDateTo.value) Then
                strparam &= dbac.fn_concat("PRDateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, CDate(txtDateTo.value), 1)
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
            strparam &= dbac.fn_concat("Item", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, hidPartNumber.Value.Trim, 1)
            strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)

            Dim ds As New System.Data.DataSet
            Me.DsDcPurReg.Clear()
            dbac.fn_ReportDataSet(alstrSQL, strparam, DsDcPurReg, "DcPurchaseReg")
            Session("DsDcPurReg") = DsDcPurReg

            'dbac.fn_ReportDataSet(alstrSQLMaster, strparam, DsPRRegMaster, "RP_00034_S_PurchaseReceiptRegMaster")

        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try

    End Sub
    Private Sub sb_LoadReport()
        Try

            
            Dim ReportFileNameMain As String
            Dim ReportFileNameMainMaster As String

            If Me.chkIsDetailed.Checked Then
                ReportFileNameMain = Server.MapPath(".") & "\DcPurchaseReg.rpt"
                crReportDocumentDetailed.Load(ReportFileNameMain)
                crReportDocumentDetailed.SetDataSource(Session("DsDcPurReg"))
                If cboOrderBy.SelectedIndex = 0 Then
                    crReportDocumentDetailed.DataDefinition.FormulaFields(0).Text = "{dcpurchase.VNo}"
                ElseIf cboOrderBy.SelectedIndex = 1 Then
                    crReportDocumentDetailed.DataDefinition.FormulaFields(0).Text = "{dcpurchase.Date}"
                Else
                    crReportDocumentDetailed.DataDefinition.FormulaFields(0).Text = "{dcpurchase.Supplier}"
                End If
                'crReportDocumentDetailed.VerifyDatabase()
                CRVDcPurchaseReg.DataBind()
                crReportDocumentDetailed.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
                crReportDocumentDetailed.SetParameterValue("ReportDateTime", strdatime)
                crReportDocumentDetailed.SetParameterValue("strDCPDate", rpDCPDate)
                crReportDocumentDetailed.SetParameterValue("strDCPNo", rpDCPNo)
                crReportDocumentDetailed.SetParameterValue("strSupplier", rpSupplier)
                crReportDocumentDetailed.SetParameterValue("strSuppRefNo", rpSuppRefNo)
                crReportDocumentDetailed.SetParameterValue("strStockpoint", rpStockpint)
                crReportDocumentDetailed.SetParameterValue("strItem", rpItem)
                crReportDocumentDetailed.SetParameterValue("StrStatus", rpStatus)
                crReportDocumentDetailed.SetParameterValue("StrOrderDisp", rpOrderDisp)
                crReportDocumentDetailed.SetParameterValue("StrPartNumber", rpPartNumber)
                crReportDocumentDetailed.DataDefinition.FormulaFields(0).Text = rporderby
                Me.CRVDcPurchaseReg.ReportSource = crReportDocumentDetailed
            Else
                ReportFileNameMainMaster = Server.MapPath(".") & "\DcPurchaseRegMaster.rpt"
                crReportDocumentMaster.Load(ReportFileNameMainMaster)
                crReportDocumentMaster.SetDataSource(Session("DsDcPurReg"))
                If cboOrderBy.SelectedIndex = 0 Then
                    crReportDocumentMaster.DataDefinition.FormulaFields(0).Text = "{dcpurchase.VNo}"
                ElseIf cboOrderBy.SelectedIndex = 1 Then
                    crReportDocumentMaster.DataDefinition.FormulaFields(0).Text = "{dcpurchase.Date}"
                Else
                    crReportDocumentMaster.DataDefinition.FormulaFields(0).Text = "{dcpurchase.Supplier}"
                End If
                crReportDocumentMaster.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
                crReportDocumentMaster.SetParameterValue("ReportDateTime", strdatime)
                crReportDocumentMaster.SetParameterValue("strDCPDate", rpDCPDate)
                crReportDocumentMaster.SetParameterValue("strDCPNo", rpDCPNo)
                crReportDocumentMaster.SetParameterValue("strSupplier", rpSupplier)
                crReportDocumentMaster.SetParameterValue("strSuppRefNo", rpSuppRefNo)
                crReportDocumentMaster.SetParameterValue("strStockpoint", rpStockpint)
                crReportDocumentMaster.SetParameterValue("strItem", rpItem)
                crReportDocumentMaster.SetParameterValue("StrStatus", rpStatus)
                crReportDocumentMaster.SetParameterValue("StrOrderDisp", rpOrderDisp)
                crReportDocumentMaster.DataDefinition.FormulaFields(0).Text = rporderby
                CRVDcPurchaseReg.DataBind()
                CRVDcPurchaseReg.ReportSource = crReportDocumentMaster
            End If
            'CRVDcPurchaseReg.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
            'CRVDcPurchaseReg.SeparatePages = False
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

            Me.ClientScript.RegisterStartupScript(Me.GetType, "test", "<script language='javascript'>RequestHandlerload();</script>")
            'Me.RegisterStartupScript("txtDueDate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDueDate',ifFormat:'dd-M-y',button:'btnDueDate',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
            strdatime = dbac.fn_LocalDt(Session("offset"))
            hidCurrDt.Value = strdatime
            Me.btnSearch.Attributes.Add("OnClick", "return fnFromToDateCompare();")
            If Not Page.IsPostBack Then
                sb_ModuleDet()
                sb_Rights()
                hidPartNumber.Value = ""
                hiditem.Value = ""
                hidItemId.Value = ""
                db_loaddropdown()
                Me.sb_SetParamValues()
                strDCPCurDate = strdatime
                rpDCPDate = "Dc Purchase Date: " & CStr(Format(CDate(strDCPCurDate), "dd-MMM-yyyy")) & ", " & WeekdayName(CDate(strDCPCurDate).DayOfWeek + 1)
                Me.sb_FillDatasets()
                'Me.sb_LoadReport()
            Else
                Me.sb_SetParamValues()
                Me.sb_LoadReport()
            End If
            Me.ClientScript.RegisterStartupScript(Me.GetType, "usrctrlDiable", "<script language='javascript'>fnchkDetail();</script>")
        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try
    End Sub
    'Govind
#Region "Rights"
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.DCPURCHASE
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
    Private Sub sb_SetParamValues()

        rpDCPDate = ""
        If IsDate(Me.txtDateFrom.value) And IsDate(Me.txtDateTo.value) Then
            rpDCPDate = "Dc Purchase Date: " & CStr(Format(CDate(txtDateFrom.value), "dd-MMM-yyyy")) & " to " & CStr(Format(CDate(txtDateTo.value), "dd-MMM-yyyy"))
        ElseIf IsDate(txtDateFrom.value) Then
            rpDCPDate = "Dc Purchase Date: " & CStr(Format(CDate(txtDateFrom.value), "dd-MMM-yyyy")) & ", " & WeekdayName(CDate(txtDateFrom.value).DayOfWeek + 1)
        ElseIf IsDate(txtDateTo.Value) Then
        Else
            rpDCPDate = ""
        End If
        
        If IsNumeric(Me.txtVoucherFrom.Text) And IsNumeric(Me.txtVoucherTo.Text) Then
            rpDCPNo = "Dc Purchase No: " & Me.txtVoucherFrom.Text & " to " & Me.txtVoucherTo.Text
        ElseIf IsNumeric(Me.txtVoucherFrom.Text) Then
            rpDCPNo = "Dc Purchase No: From " & Me.txtVoucherFrom.Text
        ElseIf IsNumeric(Me.txtVoucherTo.Text) Then
            rpDCPNo = "Dc Purchase No: upto " & Me.txtVoucherTo.Text
        Else
            rpDCPNo = ""
        End If
        rpStatus = "Status: " & cboStatus.SelectedItem.Text
        'If Me.txtSupplier.Text.Trim.Length > 0 Then
        '    rpSupplier = "Supplier: " & Me.txtSupplier.Text.Trim & "*"
        If Me.hidSupplier.Value.Trim.Length > 0 Then
            rpSupplier = "Supplier: " & Me.hidSupplier.Value & "*"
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
        If chkIsDetailed.Checked = True Then
            If Me.cboOrderBy.SelectedItem.Value = 1 Then
                rporderby = "{dcpurchase.VNo}"
                rpOrderDisp = "Order By : VNo "
            ElseIf Me.cboOrderBy.SelectedItem.Value = 2 Then
                rporderby = "{dcpurchase.Date}"
                rpOrderDisp = "Order By : VDate"
            Else
                rporderby = "{dcpurchase.Supplier}"
                rpOrderDisp = "Order By : Supplier"
            End If
        Else
            If Me.cboOrderBy.SelectedItem.Value = 1 Then
                rporderby = "{dcpurchase.VNo}"
                rpOrderDisp = "Order By : VNo "

            ElseIf Me.cboOrderBy.SelectedItem.Value = 2 Then
                rporderby = "{dcpurchase.Date}"
                rpOrderDisp = "Order By : VDate"

            Else
                rporderby = "{dcpurchase.Supplier}"
                rpOrderDisp = "Order By : Supplier"

            End If
        End If
        If IsDate(txtDateFrom.Value) Then
            strDCPCurDate = Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")
        Else

            strDCPCurDate = ""
        End If

    End Sub
    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Try
            txtDateFrom.Value = ""
            txtDateTo.Value = ""
            txtVoucherFrom.Text = ""
            txtVoucherTo.Text = ""
            'txtSupplier.Text = ""
            hidSupplier.Value = ""
            txtSuppRefNo.Text = ""
            cboStockPoint.SelectedIndex = -1
            chkIsDetailed.Checked = False
            cboStatus.SelectedValue = "-1"
            cboOrderBy.SelectedValue = "1"
            hiditem.Value = ""
            hidPartNumber.Value = ""
            hidItemId.Value = ""
            txtItem.Text = ""
            usrctrlPartNumber.UsrCtrlText = ""
            usrctrlPartNumber.UsrCtrl_AcceptChanges()
            btnSearch_Click(sender, e)
            CRVDcPurchaseReg.ReportSource = ""
            CRVDcPurchaseReg.DataBind()
        Catch ex As Exception
            Me.lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Private Sub db_loaddropdown()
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

            Me.sb_SetParamValues()
            Me.sb_FillDatasets()
            Me.sb_LoadReport()

            usrctrlSupplier.UsrCtrlText = hidSupplier.Value
            'usrctrlSupplier.UsrCtrlValue = hidSupplierID.Value
            usrctrlSupplier.UsrCtrl_AcceptChanges()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        Try
            crReportDocumentDetailed.Close()
            crReportDocumentDetailed.Dispose()
            crReportDocumentMaster.Close()
            crReportDocumentMaster.Dispose()
            GC.Collect()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub chkIsDetailed_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkIsDetailed.CheckedChanged
        Try
            If chkIsDetailed.Checked Then
                usrctrlPartNumber.UsrCtrlEnabled = True
                usrctrlPartNumber.UsrCtrl_AcceptChanges()
            Else
                usrctrlPartNumber.UsrCtrlEnabled = False
                usrctrlPartNumber.UsrCtrl_AcceptChanges()
            End If
        Catch ex As Exception

        End Try
    End Sub
End Class
