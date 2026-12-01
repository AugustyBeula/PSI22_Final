Imports System.Data.SqlClient
Imports System.Data
Partial Class Reports_RP_PurchaseOrderReg
    Inherits System.Web.UI.Page
    Dim DsPOReg As New DSPurchaseOrderReg
    Dim DsPORegMaster As New DSPurchaseOrderRegMaster
    Dim DsPORegTax As New DSPurchaseOrderRegTax
    Dim DsPORegOC As New DSPurchaseOrderRegOC
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim dsUR As New DataSet
    Dim strparam As String
    Dim alstrSQL As String
    Dim alstrSQLMaster As String
    Dim strdatime As String
    Dim alstrSQLSubTax As String
    Dim alstrSQLSubOther As String
    Dim strparamSubTax As String
    Dim strparamSubOther As String

    Dim strPoCurDate As String
    Dim rpPoDate As String
    Dim rpDueDate As String
    Dim rpSupplier As String
    Dim rpItem As String
    Dim rpStatus As String
    Dim rpPartNumber As String
    Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument()
    Private Sub sb_FillDatasets()
        alstrSQL = "RP_00025_S_PurchaseOrderReg"
        alstrSQLSubTax = "SP_00026_S_PurchaseOrderRegTax"
        alstrSQLSubOther = "SP_00027_S_PurchaseOrderOther"
        alstrSQLMaster = "RP_00035_S_PurchaseOrderRegMaster"
        'Session("companynm") = "MEHALA SALES CORPORATION"
        strparam = ""
        strparamSubTax = ""
        strparamSubOther = ""

        If IsDate(strPoCurDate) Then
            strparam = dbac.fn_concat("PoDateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, CDate(strPoCurDate), 1)
        Else
            strparam = dbac.fn_concat("PoDateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
        End If
        If IsDate(txtDateTo.Value) Then
            strparam &= dbac.fn_concat("PoDateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, CDate(txtDateTo.Value), 1)
        Else
            strparam &= dbac.fn_concat("PoDateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
        End If
        If IsDate(txtDueDate.value) Then
            strparam &= dbac.fn_concat("DueDateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, CDate(txtDueDate.value), 1)
        Else
            strparam &= dbac.fn_concat("DueDateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
        End If
        If IsDate(txtDueDateTo.value) Then
            strparam &= dbac.fn_concat("DueDateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, CDate(txtDueDateTo.value), 1)
        Else
            strparam &= dbac.fn_concat("DueDateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
        End If
        strparam &= dbac.fn_concat("Item", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, hidPartNumber.Value.Trim, 1)
        'strparam &= dbac.fn_concat("Supplier", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtSupplier.Text, 1)
        strparam &= dbac.fn_concat("Supplier", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, hidSupplier.Value, 1)

        If (cboStatus.SelectedItem.Value = -1) Then
            strparam &= dbac.fn_concat("IsActive", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
        Else
            strparam &= dbac.fn_concat("IsActive", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, cboStatus.SelectedItem.Value, 1)
        End If
        strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)

        strparamSubTax = dbac.fn_concat("PurchaseOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
        strparamSubTax &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)

        strparamSubOther = dbac.fn_concat("PurchaseOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
        strparamSubOther &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)

        DsPOReg.Clear()
        DsPORegMaster.Clear()
        DsPORegTax.Clear()
        DsPORegOc.Clear()
        If Me.chkIsDetailed.Checked Then
            dbac.fn_ReportDataSet(alstrSQL, strparam, DsPOReg, "RP_00025_S_PurchaseOrderReg")
            dbac.fn_ReportDataSet(alstrSQLSubTax, strparamSubTax, DsPORegTax, "PurchaseOrderRegTax")
            dbac.fn_ReportDataSet(alstrSQLSubOther, strparamSubOther, DsPORegOc, "PurchaseOrderRegOC")
            Session("DsPOReg") = DsPOReg
            Session("DsPORegTax") = DsPORegTax
            Session("DsPORegOc") = DsPORegOc
        Else
            dbac.fn_ReportDataSet(alstrSQLMaster, strparam, DsPORegMaster, "RP_00035_S_PurchaseOrderRegMaster")
            Session("DsPORegMaster") = DsPORegMaster
        End If
        '   UpdatePanelReport.Update()
    End Sub
    Private Sub sb_LoadReport()
        Try
            Dim ReportFileName As String
            Dim ReportFileNameMaster As String

            If chkIsDetailed.Checked Then

                ReportFileName = Server.MapPath(".") & "\PurchaseOrderReg.rpt"
                crReportDocument.Load(ReportFileName)
                crReportDocument.SetDataSource(Session("DsPOReg"))
                crReportDocument.Subreports("PurchaseOrderRegTax").SetDataSource(Session("DsPORegTax"))
                crReportDocument.Subreports("PurchaseOrderRegOther").SetDataSource(Session("DsPORegOc"))

                CRVPurchaseOrderReg.ReportSource = crReportDocument
                'crReportDocument.VerifyDatabase()
                'CRVPurchaseOrderReg.DataBind()
                crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
                crReportDocument.SetParameterValue("ReportDateTime", strdatime)
                crReportDocument.SetParameterValue("strPoDate", rpPoDate)
                crReportDocument.SetParameterValue("strDueDate", rpDueDate)
                crReportDocument.SetParameterValue("strSupplier", rpSupplier)
                crReportDocument.SetParameterValue("strItem", rpItem)
                crReportDocument.SetParameterValue("strStatus", rpStatus)
                crReportDocument.SetParameterValue("StrPartNumber", rpPartNumber)


            Else
                Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument()
                ReportFileNameMaster = Server.MapPath(".") & "\PurchaseOrderRegMaster.rpt"
                crReportDocument.Load(ReportFileNameMaster)
                crReportDocument.SetDataSource(Session("DsPORegMaster"))
                CRVPurchaseOrderReg.ReportSource = crReportDocument
                'crReportDocument.VerifyDatabase()
                'CRVPurchaseOrderReg.DataBind()
                crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
                crReportDocument.SetParameterValue("ReportDateTime", strdatime)
                crReportDocument.SetParameterValue("strPoDate", rpPoDate)
                crReportDocument.SetParameterValue("strDueDate", rpDueDate)
                crReportDocument.SetParameterValue("strSupplier", rpSupplier)
                crReportDocument.SetParameterValue("strItem", rpItem)
                crReportDocument.SetParameterValue("strStatus", rpStatus)
            End If
            'CRVPurchaseOrderReg.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
            'CRVPurchaseOrderReg.SeparatePages = False

            usrctrlPartNumber.UsrCtrlText = hidPartNumber.Value
            usrctrlPartNumber.UsrCtrl_AcceptChanges()
            txtItem.Text = hiditem.Value
        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try
    End Sub

    'Protected Sub Page_Init(sender As Object, e As EventArgs) Handles Me.Init
    '    If Not Page.IsPostBack Then
    '        hidPartNumber.Value = ""
    '        hiditem.Value = ""
    '        hidItemId.Value = ""

    '        sb_SetParamValues()
    '        sb_SetParamValues()
    '        sb_FillDatasets()
    '        'sb_LoadReport()
    '    Else
    '        sb_SetParamValues()
    '        sb_FillDatasets()
    '        sb_LoadReport()
    '    End If
    'End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            strdatime = dbac.fn_LocalDt(Session("offset"))
            hidCurrDt.Value = strdatime
            Me.ClientScript.RegisterStartupScript(Me.GetType, "test", "<script language='javascript'>RequestHandlerload();</script>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDate',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDueDate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDueDate',ifFormat:'dd-M-y',button:'btnDueDate',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnDateTo',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDueDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDueDateTo',ifFormat:'dd-M-y',button:'btnDueDateTo',singleClick:false});</SCRIPT>")
            Me.btnSearch.Attributes.Add("OnClick", "return fnPORegDateCompare();")

            If Not Page.IsPostBack Then
                sb_ModuleDet()
                sb_Rights()

                hidPartNumber.Value = ""
                hiditem.Value = ""
                hidItemId.Value = ""

                sb_SetParamValues()
                strPoCurDate = strdatime
                rpPoDate = "Po Date: " & CStr(Format(CDate(strPoCurDate), "dd-MMM-yyyy")) & ", " & WeekdayName(CDate(strPoCurDate).DayOfWeek + 1)
                sb_SetParamValues()
                sb_FillDatasets()
                'sb_LoadReport()
            Else
                sb_SetParamValues()
                sb_FillDatasets()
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
        dbac.ModuleId = ModuleRights.ModuleEnumtype.PURCHASEORDER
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
    Private Sub db_loaddropdown()

    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            DsPORegOC.Clear()
            DsPORegTax.Clear()
            DsPOReg.Clear()
            strPoCurDate = Me.txtDate.Value

            Me.sb_SetParamValues()
            Me.sb_FillDatasets()
            sb_LoadReport()

            usrctrlSupplier.UsrCtrlText = hidSupplier.Value
            'usrctrlSupplier.UsrCtrlValue = hidSupplierID.Value
            usrctrlSupplier.UsrCtrl_AcceptChanges()

        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Private Sub sb_SetParamValues()
        rpPoDate = ""
        If IsDate(Me.txtDate.Value) And IsDate(Me.txtDateTo.Value) Then
            rpPoDate = "Po Date: " & CStr(Format(CDate(txtDate.Value), "dd-MMM-yyyy")) & " to " & CStr(Format(CDate(txtDateTo.Value), "dd-MMM-yyyy"))
        ElseIf IsDate(txtDate.Value) Then
            rpPoDate = "Po Date: " & CStr(Format(CDate(txtDate.Value), "dd-MMM-yyyy"))
        ElseIf IsDate(txtDateTo.Value) Then
        Else
            rpPoDate = ""
        End If

        If IsDate(Me.txtDueDate.Value) And IsDate(Me.txtDueDateTo.Value) Then
            rpDueDate = "Due Date: " & CStr(Format(CDate(txtDueDate.Value), "dd-MMM-yyyy"))
        Else
            rpDueDate = ""
        End If
        If Me.hidSupplier.Value.Trim.Length > 0 Then
            rpSupplier = "Supplier: " & Me.hidSupplier.Value.Trim + "*"
        Else
            rpSupplier = ""
        End If
        If hiditem.Value.Trim.Length > 0 Then
            rpItem = "Item: " & hiditem.Value & "*"
        Else
            rpItem = ""
        End If
        If hidPartNumber.Value.Trim.Length > 0 Then
            rpPartNumber = "Part Number: " & hidPartNumber.Value & "*"
        Else
            rpPartNumber = ""
        End If
        rpStatus = "Status: " & cboStatus.SelectedItem.Text
        If IsDate(txtDate.Value) Then
            strPoCurDate = Format(CDate(txtDate.Value), "dd-MMM-yyyy")
        Else
            strPoCurDate = ""
        End If

    End Sub
    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Try
            DsPOReg.Clear()
            DsPORegTax.Clear()
            DsPORegOC.Clear()
            txtDate.Value = ""
            txtDateTo.Value = ""
            txtDueDate.Value = ""
            txtDueDateTo.Value = ""
            cboStatus.SelectedValue = "-1"
            Me.hidSupplier.Value = ""
            usrctrlSupplier.UsrCtrlText = ""
            usrctrlSupplier.UsrCtrlValue = ""
            usrctrlSupplier.UsrCtrl_AcceptChanges()
            hiditem.Value = ""
            hidPartNumber.Value = ""
            hidItemId.Value = ""
            txtItem.Text = ""
            usrctrlPartNumber.UsrCtrlText = ""
            usrctrlPartNumber.UsrCtrl_AcceptChanges()
            chkIsDetailed.Checked = False
            'Me.sb_SetParamValues()
            'Me.sb_FillDatasets()
            'sb_LoadReport()
            CRVPurchaseOrderReg.ReportSource = ""
            CRVPurchaseOrderReg.DataBind()
        Catch ex As Exception
            Me.lblErrMsg.Text = ex.Message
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

    Protected Sub CRVPurchaseOrderReg_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles CRVPurchaseOrderReg.Init

    End Sub

    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        crReportDocument.Close()
        crReportDocument.Dispose()
        Me.CRVPurchaseOrderReg.Dispose()
    End Sub

End Class
