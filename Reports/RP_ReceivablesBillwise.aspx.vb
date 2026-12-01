Imports System.IO
Imports System.Data
Imports CrystalDecisions.CrystalReports.Engine
Partial Class Reports_ITEMA_RP_ReceivablesBillwise
    Inherits System.Web.UI.Page
    Dim crReportDocument As New ReportDocument()
    Dim ds As New System.Data.DataSet
    Dim DSRecd As New DSReceivableBillwise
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
            ArSQL.Add("RP_00147_S_Receivableaoptions")
            ArParam.Add(strparam)
            ArTblNm.Add("aoptions")
            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            If Not ds Is Nothing Then
                If ds.Tables("aoptions").Rows.Count > 0 Then
                    strWEFDATE = ds.Tables("aoptions").Rows(0)("value")
                    hid_WEFDate.Value = strWEFDATE
                End If
            End If
            If (Not (Request.QueryString("OrderBy") Is Nothing) And (Not Request.QueryString("AsOnDate") Is Nothing) And (Not Request.QueryString("CustomerName") Is Nothing) And (Not Request.QueryString("CustomerID"))) Then
                cboOrderBy.SelectedValue = Request.QueryString("OrderBy")
                Dim dtAsOnDate As Date = Request.QueryString("AsOnDate")
                hidCustomer.Value = Request.QueryString("CustomerName")
                'usrctrlCustomer.UsrCtrlText = Request.QueryString("CustomerName")
                hidCustomerID.Value = Request.QueryString("CustomerID")
                usrctrlCustomer.UsrCtrlText = hidCustomer.Value
                usrctrlCustomer.UsrCtrlValue = hidCustomerID.Value
                usrctrlCustomer.UsrCtrl_AcceptChanges()

                sb_FillDataSets()
                sb_SetParamValues()
                sb_LoadReport()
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
            Me.ReceivableBillwise = Nothing
            GC.Collect()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub


    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            DSRecd.Clear()

            If hid_validatereturn.Value = 1 Then
                DSRecd.Clear()
                sb_FillDataSets()
                sb_SetParamValues()
                sb_LoadReport()
            End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click

        DSRecd.Clear()
        Session("Recd") = Nothing

        Me.txtDateFrom.Value = ""
        'txtDateFrom.Value = ostrdateTime
        SetDefaultDate()

        Me.cboOrderBy.SelectedItem.Value = 1
        hidCustomer.Value = ""
        usrctrlCustomer.UsrCtrlText = hidCustomer.Value
        usrctrlCustomer.UsrCtrlValue = hidCustomerID.Value

        usrctrlCustomer.UsrCtrl_AcceptChanges()
        sb_FillDataSets()
        sb_SetParamValues()
        sb_LoadReport()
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
            If usrctrlCustomer.UsrCtrlText = "" Then
                rpCustName = "Customer Name : All"
            Else
                rpCustName = "Customer Name : " & usrctrlCustomer.UsrCtrlText
            End If

            rpCurDate = "As On Date : " & strasondate
            alstrSQL = "RP_00143_S_ReceivableBillwise"
            strparam = ""
            strparam = dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, strasondate, 1)
            strparam &= dbac.fn_concat("WEFDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, hid_WEFDate.Value, 1)
            strparam &= dbac.fn_concat("CustName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.hidCustomer.Value, 1)
            strparam &= dbac.fn_concat("Finyear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strfinyear, 1)
            strparam &= dbac.fn_concat("BranchId", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Session("BranchID"), 0)
            DSRecd.Clear()
            dbac.fn_ReportDataSet(alstrSQL, strparam, DSRecd, "ReceivableBillwise")
            Session("Recd") = DSRecd.Tables("ReceivableBillwise")
            usrctrlCustomer.UsrCtrlText = hidCustomer.Value
            usrctrlCustomer.UsrCtrlValue = hidCustomerID.Value
            usrctrlCustomer.UsrCtrl_AcceptChanges()

        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Private Sub sb_LoadReport()
        Try

            ReportFileNameMainMaster = Server.MapPath(".") & "\ReceivableBillWise.rpt"
            crReportDocument.Load(ReportFileNameMainMaster)
            crReportDocument.SetDataSource(Session("Recd"))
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
            Me.ReceivableBillwise.DataBind()
            Me.ReceivableBillwise.ReportSource = crReportDocument
            'ReceivableBillwise.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
            'ReceivableBillwise.SeparatePages = False
            usrctrlCustomer.UsrCtrlText = hidCustomer.Value
            usrctrlCustomer.UsrCtrlValue = hidCustomerID.Value
            usrctrlCustomer.UsrCtrl_AcceptChanges()

        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try
    End Sub
    Private Sub sb_SetParamValues()

        rpCurDate = "As On Date : " & strasondate
        If Me.cboOrderBy.SelectedItem.Value = 1 Then
            rporderby = "{ReceivableBillwise.CustomerName}"
            rporderdisp = "Order By : Customer "
        ElseIf Me.cboOrderBy.SelectedItem.Value = 2 Then
            rporderby = "{ReceivableBillwise.NetBalance}"
            rporderdisp = "Order By : Balance Asc"
        Else
            rporderby = "{ReceivableBillwise.NetBalance}"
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