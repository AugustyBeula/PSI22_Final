Imports System.Data.SqlClient
Imports System.Data
Imports CrystalDecisions.CrystalReports.Engine
Partial Class Reports_RP_ProformaInvoiceReg_OLD
    Inherits System.Web.UI.Page
    Dim crReportDocument As New ReportDocument()

    Dim dsProInvReg As New DSProformaInvReg
    Dim dsProInvRegOC As New DSProformaInvRegOC


    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim dsUR As New DataSet
    Dim strparam As String
    Dim strparamSubOthers As String
    Dim alstrSQL As String
    Dim alstrSQLMaster As String
    Dim alstrSQLSubOthers As String
    Dim strdatime As String

    Dim strProInvCurDate As String
    Dim rpPBillDate As String
    Dim rpPBillNo As String
    Dim rpCustomer As String
    Dim rpSuppRefNo As String
    Dim rpStockpint As String
    Dim rpItem As String
    Dim rpStatus As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        strdatime = dbac.fn_LocalDt(Session("offset"))
        hidCurrDt.Value = strdatime

        Me.ClientScript.RegisterStartupScript(Me.GetType(), "test", "<script language='javascript'>RequestHandlerload();</script>")
        Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
        Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")

        Me.btnSearch.Attributes.Add("OnClick", "return fnFromToDateCompare();")
        Me.lblErrMsg.Text = ""
        If Not Page.IsPostBack Then
            sb_ModuleDet()
            sb_Rights()

            Me.sb_SetParamValues()
            sb_FillDataSets()
        End If
        Me.sb_SetParamValues()
        sb_LoadReport()

    End Sub
    'Govind
#Region "Rights"
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.PROFORMAINVOICE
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
        Me.txtCustomer.Text = ""
        Me.txtItem.Text = ""
        Me.cboOrderBy.SelectedIndex = 0

    End Sub
    Private Sub sb_LoadReport()
        Try


            'dbac.fn_ReportDataSet(alstrSQLMaster, strparam, DsPRRegMaster, "RP_00034_S_PurchaseReceiptRegMaster")


            Dim ReportFileNameMain As String
            Dim ReportFileNameMainMaster As String

            If Me.chkReportType.Checked Then
                ReportFileNameMain = Server.MapPath(".") & "\ProformaInvReg_Old.rpt"
                crReportDocument.Load(ReportFileNameMain)
                crReportDocument.SetDataSource(Session("dsProInvReg"))
                crReportDocument.Subreports("ProformaInvRegOC").SetDataSource(Session("dsProInvRegOC"))
                If cboOrderBy.SelectedIndex = 0 Then
                    crReportDocument.DataDefinition.FormulaFields(0).Text = "{proformainvreg.No}"
                ElseIf cboOrderBy.SelectedIndex = 1 Then
                    crReportDocument.DataDefinition.FormulaFields(0).Text = "{proformainvreg.Date}"
                Else
                    crReportDocument.DataDefinition.FormulaFields(0).Text = "{proformainvreg.Customer}"
                End If
                crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
                crReportDocument.SetParameterValue("ReportDateTime", strdatime)
                crReportDocument.SetParameterValue("strBillDate", rpPBillDate)
                crReportDocument.SetParameterValue("strBillNo", rpPBillNo)
                crReportDocument.SetParameterValue("strCustomer", rpCustomer)
                crReportDocument.SetParameterValue("strItem", rpItem)
                crReportDocument.SetParameterValue("strStatus", rpStatus)
                'crReportDocument.VerifyDatabase()
                crvProformaInvoiceReg.DataBind()
                crvProformaInvoiceReg.ReportSource = crReportDocument
            Else
                ReportFileNameMainMaster = Server.MapPath(".") & "\ProformaInvRegMaster.rpt"

                crReportDocument.Load(ReportFileNameMainMaster)
                crReportDocument.SetDataSource(Session("dsProInvReg"))
                If cboOrderBy.SelectedIndex = 0 Then
                    crReportDocument.DataDefinition.FormulaFields(0).Text = "{proformainvreg.No}"
                ElseIf cboOrderBy.SelectedIndex = 1 Then
                    crReportDocument.DataDefinition.FormulaFields(0).Text = "{proformainvreg.Date}"
                Else
                    crReportDocument.DataDefinition.FormulaFields(0).Text = "{proformainvreg.Customer}"
                End If
                crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
                crReportDocument.SetParameterValue("ReportDateTime", strdatime)
                crReportDocument.SetParameterValue("strBillDate", rpPBillDate)
                crReportDocument.SetParameterValue("strBillNo", rpPBillNo)
                crReportDocument.SetParameterValue("strCustomer", rpCustomer)
                crReportDocument.SetParameterValue("strItem", rpItem)
                crReportDocument.SetParameterValue("strStatus", rpStatus)

                crvProformaInvoiceReg.DataBind()
                crvProformaInvoiceReg.ReportSource = crReportDocument
            End If
        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try
    End Sub
    Private Sub sb_FillDataSets()
        'alstrSQL = "RP_00077_S_ProformaInvReg"
        alstrSQL = "RP_00077_S_ProformaInvReg_Old"

        'alstrSQLSubOthers = "RP_00078_S_ProformaInvRegOC"
        alstrSQLSubOthers = "RP_00078_S_ProformaInvRegOC_Old"

        'Session("companynm") = "MEHALA SALES CORPORATION"
        strparam = ""
        strparamSubOthers = ""


        If IsDate(strProInvCurDate) Then
            strparam = dbac.fn_concat("DateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, CDate(strProInvCurDate), 1)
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
        strparam &= dbac.fn_concat("Item", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.txtItem.Text, 1)
        strparam &= dbac.fn_concat("Customer", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.txtCustomer.Text, 1)
        If (cboStatus.SelectedItem.Value = -1) Then
            strparam &= dbac.fn_concat("IsActive", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
        Else
            strparam &= dbac.fn_concat("IsActive", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboStatus.SelectedItem.Value, 1)
        End If
        strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 0)


        'strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)


        strparamSubOthers = dbac.fn_concat("ProformaInvoiceID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 0)

        Dim ds As New System.Data.DataSet
        dsProInvReg.Clear()
        dsProInvRegOC.Clear()

        dbac.fn_ReportDataSet(alstrSQL, strparam, dsProInvReg, "ProformaInvReg")
        dbac.fn_ReportDataSet(alstrSQLSubOthers, strparamSubOthers, dsProInvRegOC, "ProformaInvRegOC")
        Session("dsProInvReg") = dsProInvReg
        Session("dsProInvRegOC") = dsProInvRegOC

    End Sub
    Private Sub sb_SetParamValues()

        If IsDate(Me.txtDateFrom.value) And IsDate(Me.txtDateTo.value) Then
            rpPBillDate = "Inv Date: " & CStr(Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")) & " to " & CStr(Format(CDate(txtDateTo.Value), "dd-MMM-yyyy"))
        ElseIf IsDate(txtDateFrom.value) Then
            rpPBillDate = "Inv Date From:" & CStr(Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")) & ", " & WeekdayName(CDate(txtDateFrom.Value).DayOfWeek + 1)
        ElseIf IsDate(txtDateTo.Value) Then
            rpPBillDate = "Inv Date upto: " & CStr(Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy"))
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
        If txtItem.Text.Trim.Length > 0 Then
            rpItem = "Item: " & txtItem.Text.Trim & "*"
        Else
            rpItem = ""
        End If

        If Me.txtCustomer.Text.Trim.Length > 0 Then
            rpCustomer = "Customer: " & Me.txtCustomer.Text.Trim & "*"
        Else
            rpCustomer = ""
        End If
        rpStatus = "Status: " & cboStatus.SelectedItem.Text
        If IsDate(Me.txtDateFrom.Value) Then
            strProInvCurDate = Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")
        Else
            rpPBillDate = ""
            strProInvCurDate = ""
        End If

    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            dsProInvReg.Clear()
            dsProInvRegOC.Clear()
            Me.sb_SetParamValues()
            sb_FillDataSets()
            sb_LoadReport()

            Me.cboOrderBy.SelectedIndex = 0
            cboStatus.SelectedValue = "-1"
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        Me.crReportDocument.Close()
        Me.crReportDocument = Nothing
        Me.crvProformaInvoiceReg = Nothing
    End Sub

    Protected Sub crvProformaInvoiceReg_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles crvProformaInvoiceReg.Load

    End Sub
End Class
