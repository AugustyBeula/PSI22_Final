Imports System.IO
Imports System.Data
Imports CrystalDecisions.CrystalReports.Engine
Partial Class Reports_RP_PaymentBillwise
    Inherits System.Web.UI.Page
    Dim crReportDocument As New ReportDocument()
    Dim ds As New System.Data.DataSet
    Dim dspay As New DSPaymentBillwise
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim alstrSQL As String
    Dim alstrSQLMaster As String
    Dim alstrSQLOther As String
    Dim ostrdateTime As String
    Dim rpDANo As String
    Dim rpDate As String
    Dim rpfinyeardisp As String
    Dim strCurdate As String
    Dim rpCurDate As String
    Dim strasondate As String
    Dim rpfinyear As String
    Dim rpCustName As String
    Dim strfinyear As String
    Dim strparamothers As String
    Dim rptrans As String
    Dim rporderdisp As String
    Dim ds1 As New DataSet
    Dim rporderby As String
    Dim ReportFileNameMain As String
    Dim ReportFileNameMainMaster As String
    Dim ArSQL As New ArrayList
    Dim ArParam As New ArrayList
    Dim ArTblNm As New ArrayList
    Dim strWEFDATE As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        ostrdateTime = dbac.fn_LocalDt(Session("offset"))
        strfinyear = Session("Finyear")

        rpfinyeardisp = ""
        hidCurrDt.Value = ostrdateTime


        Me.ClientScript.RegisterStartupScript(Me.GetType(), "test", "<script language='javascript'>RequestHandlerload();</script>")
        Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
        Me.lblErrMsg.Text = ""

        If Not Page.IsPostBack Then
            hid_validatereturn.Value = 0
            'txtDateFrom.Value = ostrdateTime
            SetDefaultDate()
            strparam = ""
            ArSQL.Add("RP_00150_S_Payableaoptions")
            ArParam.Add(strparam)
            ArTblNm.Add("aoptions")
            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            If Not ds Is Nothing Then
                If ds.Tables("aoptions").Rows.Count > 0 Then
                    strWEFDATE = ds.Tables("aoptions").Rows(0)("value")
                    hid_WEFDate.Value = strWEFDATE
                End If

                'Dhanam
                If (Not (Request.QueryString("OrderBy") Is Nothing) And (Not Request.QueryString("AsOnDate") Is Nothing) And (Not Request.QueryString("SupplierName") Is Nothing) And (Not Request.QueryString("SupplierID"))) Then
                    cboOrderBy.SelectedValue = Request.QueryString("OrderBy")
                    Dim dtAsOnDate As Date = Request.QueryString("AsOnDate")
                    hidSupplier.Value = Request.QueryString("SupplierName")
                    hidSupplierID.Value = Request.QueryString("SupplierID")
                    usrctrlSupplier.UsrCtrlText = hidSupplier.Value
                    usrctrlSupplier.UsrCtrlValue = hidSupplierID.Value
                    usrctrlSupplier.UsrCtrl_AcceptChanges()

                    sb_FillDataSets()
                    sb_SetParamValues()
                    sb_LoadReport()
                End If
                'Dhanam
            End If
      
        End If
        
        If hid_validatereturn.Value = 1 Then
            sb_FillDataSets()
            sb_SetParamValues()
            sb_LoadReport()
        End If
    End Sub

    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        Try
            crReportDocument.Close()
            crReportDocument.Dispose()
            Me.crvPayment = Nothing
            GC.Collect()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub


    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            dspay.Clear()

            If hid_validatereturn.Value = 1 Then
                dspay.Clear()
                sb_FillDataSets()
                sb_SetParamValues()
                sb_LoadReport()
            End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click

        dspay.Clear()
        Session("Recd") = Nothing
        Me.hidSupplier.Value = ""
        'Me.txtDateFrom.Value = ""
        SetDefaultDate()
        Me.cboOrderBy.SelectedItem.Value = 1
        usrctrlSupplier.UsrCtrlText = Me.hidSupplier.Value
        usrctrlSupplier.UsrCtrlValue = hidSupplierID.Value
        usrctrlSupplier.UsrCtrl_AcceptChanges()
        'hid_validatereturn.Value = "0"
        sb_FillDataSets()
        sb_SetParamValues()
        Me.crvPayment.ReportSource = Nothing
        Me.crvPayment.DataBind()

    End Sub
    Private Sub sb_FillDataSets()

        Try
            strasondate = ""
            If IsDate(txtDateFrom.Value) Then
                strasondate = txtDateFrom.Value
            Else
                strasondate = ostrdateTime
            End If
            rpCustName = ""
            If Me.usrctrlSupplier.UsrCtrlText = "" Then
                rpCustName = "Supplier Name : All"
            Else
                rpCustName = "Supplier Name : " & Me.usrctrlSupplier.UsrCtrlText
            End If

            rpCurDate = "As On Date : " & strasondate
            alstrSQL = "RP_00149_PayableBillwise"
            strparam = ""
            strparam = dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, strasondate, 1)
            strparam &= dbac.fn_concat("WEFDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, hid_WEFDate.Value, 1)
            strparam &= dbac.fn_concat("BranchId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
            strparam &= dbac.fn_concat("SuppName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.hidSupplier.Value, 1)
            strparam &= dbac.fn_concat("Finyear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strfinyear, 0)


            dspay.Clear()
            dbac.fn_ReportDataSet(alstrSQL, strparam, dspay, "PayableBillwise")
            Session("PayableBillwise") = dspay.Tables("PayableBillwise")

            usrctrlSupplier.UsrCtrlText = hidSupplier.Value 'Dhanam
            usrctrlSupplier.UsrCtrlValue = hidSupplierID.Value
            usrctrlSupplier.UsrCtrl_AcceptChanges()

        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Private Sub sb_LoadReport()
        Try

            ReportFileNameMainMaster = Server.MapPath(".") & "\PaymentBillwise.rpt"
            crReportDocument.Load(ReportFileNameMainMaster)
            crReportDocument.SetDataSource(Session("PayableBillwise"))
            crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
            crReportDocument.SetParameterValue("ReportDateTime", ostrdateTime)
            crReportDocument.SetParameterValue("rpCurDate", rpCurDate)
            crReportDocument.SetParameterValue("CustName", rpCustName)
            crReportDocument.SetParameterValue("rporderdisp", rporderdisp)
            crReportDocument.SetParameterValue("SessYear", Session("Finyear"))
            crReportDocument.DataDefinition.FormulaFields("GrpSort").Text = rporderby
            If Me.cboOrderBy.SelectedItem.Value = 3 Then
                crReportDocument.DataDefinition.SortFields(0).SortDirection = CrystalDecisions.Shared.SortDirection.DescendingOrder
            Else
                crReportDocument.DataDefinition.SortFields(0).SortDirection = CrystalDecisions.Shared.SortDirection.AscendingOrder
            End If
            Me.crvPayment.DataBind()
            Me.crvPayment.ReportSource = crReportDocument
            usrctrlSupplier.UsrCtrlText = Me.hidSupplier.Value
            usrctrlSupplier.UsrCtrlValue = Me.hidSupplierID.Value
            usrctrlSupplier.UsrCtrl_AcceptChanges()

        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try
    End Sub
    Private Sub sb_SetParamValues()

        rpCurDate = "As On Date : " & strasondate
        If Me.cboOrderBy.SelectedItem.Value = 1 Then
            rporderby = "{PayableBillwise.SupplierName}"
            rporderdisp = "Order By : Supplier "
        ElseIf Me.cboOrderBy.SelectedItem.Value = 2 Then
            rporderby = "{PayableBillwise.NetBalance}"
            rporderdisp = "Order By : Balance Asc"
        Else
            rporderby = "{PayableBillwise.NetBalance}"
            rporderdisp = "Order By : Balance Desc"
        End If

    End Sub

    Private Sub SetDefaultDate()
        Dim dteTo As Date
        Dim dteFrom As Date
        Dim dtTodayDate As Date

        dteFrom = "1-Apr-" & Session("FinYear")
        dteTo = "31-Mar-" & Session("FinYear") + 1
        dtTodayDate = ostrdateTime

        If dtTodayDate >= dteFrom And dtTodayDate <= dteTo Then
            dteTo = dtTodayDate
        Else
            dteTo = "31-Mar-" & Session("FinYear") + 1
        End If

        txtDateFrom.Value = dteTo.ToString("dd-MMM-yyyy")
    End Sub
End Class
