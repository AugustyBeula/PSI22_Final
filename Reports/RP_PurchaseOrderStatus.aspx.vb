Imports System.Data.SqlClient
Imports System.Data
Imports CrystalDecisions.CrystalReports.Engine
Partial Class Reports_RP_PurchaseOrderStatus
    Inherits System.Web.UI.Page
    Dim crReportDocument As New ReportDocument()
    Dim ds As New System.Data.DataSet
    Dim DSPOStatus As New DSPurchaseOrderStatus
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim dsUR As New DataSet
    Dim strparam As String
    Dim alstrSQL As String
    Dim strsql As String
    Dim ReportFileName As String
    Dim strdatime As String
    Dim strfinyear As String
    Dim strFromDate As String
    Dim strToDate As String
    Dim strCurdate As String
    Dim strStatus As String
    Dim strDuedate As String
    Dim strCustName As String
    Dim strcurrdate As String
    Dim strOrder As String
    Dim strDatefrom As String
    Dim strdateto As String
    Dim strOfferNo As String
    Dim strOffNo As String
    Dim rporder As String
    Dim rporderfirst As String
    Dim strPONo As String
    Dim strPOTo As String
    Dim strDueFrom As String
    Dim strDueto As String
    Dim sono As String
    Dim strpartNumber As String
    Dim stritem As String
    Dim strdate As String
    Dim strsortby As String
    Dim rporderdisp As String
    Dim StrPoStatus As String


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        strdatime = dbac.fn_LocalDt(Session("offset"))
        strfinyear = Session("Finyear")
        strcurrdate = CDate(strdatime)
        hidCurrDt.Value = strdatime

        Me.ClientScript.RegisterStartupScript(Me.GetType, "test", "<script language='javascript'>RequestHandlerload();</script>")
        Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
        Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btndtto',singleClick:false});</SCRIPT>")
        Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDueFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDueFrom',ifFormat:'dd-M-y',button:'btnDueFrom',singleClick:false});</SCRIPT>")
        Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDueTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDueTo',ifFormat:'dd-M-y',button:'btnDueTo',singleClick:false});</SCRIPT>")

        Me.lblErrMsg.Text = ""
        strdatime = dbac.fn_LocalDt(Session("offset"))
        hidCurrDt.Value = strdatime
        If Not Page.IsPostBack Then
            'Me.txtDateFrom.Value = "1-Apr-" & Session("Finyear")
            'Me.txtDateTo.Value = strdatime
        End If
        usrctrlSupplier.UsrCtrlText = hidSupplier.Value
        usrctrlSupplier.UsrCtrl_AcceptChanges()
        usrctrlPartNumber.UsrCtrlText = hidPartNumber.Value
        usrctrlPartNumber.UsrCtrl_AcceptChanges()
        usrctrlItem.UsrCtrlText = hidItem.Value
        usrctrlItem.UsrCtrl_AcceptChanges()
        If hidPartNumber.Value <> "" Then
            Me.usrctrlItem.UsrCtrlEnabled = False
            Me.usrctrlItem.UsrCtrl_AcceptChanges()
        Else
            usrctrlItem.UsrCtrlEnabled = True
            Me.usrctrlItem.UsrCtrl_AcceptChanges()
        End If

        If Not Page.IsPostBack Then
            sb_ModuleDet()
            sb_Rights()

            Me.cboBalQty.SelectedIndex = 1
            sb_SetParamValues()
        Else
            Me.sb_SetParamValues()
            sb_FillDataSets()
            sb_LoadReport()
        End If
        

    End Sub
    'Govind
#Region "Rights"
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.PURCHASEORDERSTATUS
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
    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        Try
            crReportDocument.Close()
            crReportDocument.Dispose()
            Me.PurchaseOrderStatus = Nothing
            GC.Collect()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub


    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            DSPOStatus.Clear()
            If hidPartNumber.Value <> "" Then
                Me.usrctrlItem.UsrCtrlEnabled = False
                Me.usrctrlItem.UsrCtrl_AcceptChanges()
            Else
                usrctrlItem.UsrCtrlEnabled = True
                Me.usrctrlItem.UsrCtrl_AcceptChanges()
            End If
            Me.sb_SetParamValues()
            sb_FillDataSets()
            sb_LoadReport()

        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Me.txtDateFrom.Value = ""
        Me.txtDateTo.Value = ""
        strFromDate = ""
        strToDate = ""
        Me.usrctrlSupplier.UsrCtrlText = ""
        usrctrlItem.UsrCtrlEnabled = True
        Me.usrctrlItem.UsrCtrl_AcceptChanges()
        Me.txtPONoFrom.Text = ""
        Me.txtPOTo.Text = ""
        Me.txtDueFrom.Value = ""
        Me.txtDueTo.Value = ""
        Me.cboBalQty.SelectedIndex = 1
        Me.cboSortBy.SelectedIndex = 0
        cboOrderBy.SelectedIndex = 0
        cboPoStatus.SelectedIndex = 0
        DSPOStatus.Clear()
        Session("PurchaseOrderStatus") = Nothing
        hidSupplier.Value = ""
        hidItem.Value = ""
        hidPartNumber.Value = ""
        hidItemId.Value = ""
        usrctrlSupplier.UsrCtrlText = hidSupplier.Value
        usrctrlSupplier.UsrCtrl_AcceptChanges()
        usrctrlPartNumber.UsrCtrlText = hidPartNumber.Value
        usrctrlPartNumber.UsrCtrl_AcceptChanges()
        usrctrlItem.UsrCtrlText = hidItem.Value
        usrctrlItem.UsrCtrl_AcceptChanges()
        crReportDocument = Nothing
        PurchaseOrderStatus.ReportSource = crReportDocument

        'Me.sb_SetParamValues()
        'sb_FillDataSets()
        'sb_LoadReport()
    End Sub
    Private Sub sb_FillDataSets()

        Try
            Dim alstroffno As Array
            Dim strOfferNo As String
            Dim strfinyear As String
            strOffNo = ""
            strOfferNo = ""
            strfinyear = ""

           
            alstrSQL = "RP_00173_S_PurchaseOrderStatus"

            strparam = ""
            strparam &= dbac.fn_concat("PONoFrom", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.txtPONoFrom.Text, 1)
            strparam &= dbac.fn_concat("PONoTo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.txtPOTo.Text, 1)
            strparam &= dbac.fn_concat("FromDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Me.txtDateFrom.Value, 1)
            strparam &= dbac.fn_concat("ToDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Me.txtDateTo.Value, 1)
            strparam &= dbac.fn_concat("Supplier", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.hidSupplier.Value, 1)
            strparam &= dbac.fn_concat("PartNumber", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.hidItemId.Value, 1)
            strparam &= dbac.fn_concat("Item", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.hidItem.Value, 1)
            strparam &= dbac.fn_concat("BalQty", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.cboBalQty.SelectedItem.Value, 1)
            strparam &= dbac.fn_concat("DueFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Me.txtDueFrom.Value, 1)
            strparam &= dbac.fn_concat("DueTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Me.txtDueTo.Value, 1)
            strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
            strparam &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("Finyear"), 1)
            strparam &= dbac.fn_concat("PoStatus", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, IIf(cboPoStatus.SelectedItem.Value = -1, DBNull.Value.ToString(), cboPoStatus.SelectedItem.Value), 0)
            DSPOStatus.Clear()
            dbac.fn_ReportDataSet(alstrSQL, strparam, DSPOStatus, "PurchaseOrderStatus")
            Session("PurchaseOrderStatus") = DSPOStatus.Tables("PurchaseOrderStatus")


        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try
    End Sub
    Private Sub sb_SetParamValues()


        If Me.usrctrlSupplier.UsrCtrlText = "" Then
            strCustName = ""
        Else
            strCustName = "Supplier : " & usrctrlSupplier.UsrCtrlText
        End If

        If Me.cboBalQty.SelectedItem.Value = 0 Then
            strOrder = "BalQty : All"
        Else
            strOrder = "BalQty : " & Me.cboBalQty.SelectedItem.Text
        End If
        strDatefrom = Me.txtDateFrom.Value
        strdateto = Me.txtDateTo.Value
        If cboOrderBy.SelectedItem.Value = 1 Then
            rporder = "{PurchaseOrderStatus.No}"
            rporderfirst = "{PurchaseOrderStatus.Year}"
            rporderdisp = "OrderBy : No"
        Else
            rporder = "{PurchaseOrderStatus.Supplier}"
            rporderfirst = "{PurchaseOrderStatus.Supplier}"
            rporderdisp = "OrderBy : Supplier"
        End If

        If Me.cboPoStatus.SelectedItem.Value = -1 Then
            StrPoStatus = "POStatus : All"
        Else
            StrPoStatus = "POStatus : " & Me.cboPoStatus.SelectedItem.Text
        End If

        If Me.hidPartNumber.Value <> "" Then
            strpartNumber = "Part Number : " & hidPartNumber.Value
        Else
            strpartNumber = ""
        End If
        If Me.hidItem.Value <> "" Then
            stritem = "Item : " & hidItem.Value
        Else
            stritem = ""
        End If
        If IsDate(Me.txtDateFrom.Value) And IsDate(Me.txtDateTo.Value) Then
            strdate = "From Date : " & CStr(Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")) & " to " & CStr(Format(CDate(txtDateTo.Value), "dd-MMM-yyyy"))
        ElseIf IsDate(txtDateFrom.Value) Then
            strdate = " From Date: " & CStr(Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")) & ", " & WeekdayName(CDate(txtDateFrom.Value).DayOfWeek + 1)
        ElseIf IsDate(txtDateTo.Value) Then
            strdate = " To Date: " & CStr(Format(CDate(txtDateTo.Value), "dd-MMM-yyyy")) & ", " & WeekdayName(CDate(txtDateTo.Value).DayOfWeek + 1)
        Else
            strdate = ""
        End If
        If IsDate(Me.txtDueFrom.Value) And IsDate(Me.txtDueTo.Value) Then
            strDuedate = "Due Date From  : " & CStr(Format(CDate(txtDueFrom.Value), "dd-MMM-yyyy")) & " to " & CStr(Format(CDate(txtDueTo.Value), "dd-MMM-yyyy"))
        ElseIf IsDate(txtDueFrom.Value) Then
            strDuedate = " From Date: " & CStr(Format(CDate(txtDueFrom.Value), "dd-MMM-yyyy")) & ", " & WeekdayName(CDate(txtDueFrom.Value).DayOfWeek + 1)
        ElseIf IsDate(txtDueTo.Value) Then
            strDuedate = " To Date: " & CStr(Format(CDate(txtDueTo.Value), "dd-MMM-yyyy")) & ", " & WeekdayName(CDate(txtDueTo.Value).DayOfWeek + 1)
        Else
            strDuedate = ""
        End If


        If txtPONoFrom.Text <> "" Then
            strPONo = "PO No From : " & txtPONoFrom.Text
        Else
            strPONo = ""

        End If
        If Me.txtPOTo.Text <> "" Then
            strPOTo = "PO No To : " & txtPOTo.Text
        Else
            strPOTo = ""
        End If
        If Me.cboSortBy.SelectedIndex = 0 Then
            strsortby = "Sort By : Asc"
        Else
            strsortby = "Sort By : Desc"
        End If

    End Sub
    Private Sub sb_LoadReport()
        Try

            ReportFileName = Server.MapPath(".") & "\PurchaseOrderStatus.rpt"
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(Session("PurchaseOrderStatus"))
            crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
            crReportDocument.SetParameterValue("RepDateTime", strdatime)
            crReportDocument.SetParameterValue("SuppName", strCustName)
            crReportDocument.SetParameterValue("Order", strOrder)
            crReportDocument.SetParameterValue("Date", strdate)
            crReportDocument.SetParameterValue("PartNumber", strpartNumber)
            crReportDocument.SetParameterValue("Item", stritem)
            crReportDocument.SetParameterValue("DueDate", strDuedate)
            crReportDocument.SetParameterValue("SONo", "")
            crReportDocument.SetParameterValue("PONoFrom", strPONo)
            crReportDocument.SetParameterValue("PONoTo", strPOTo)
            crReportDocument.SetParameterValue("Sort", strsortby)
            crReportDocument.SetParameterValue("OrderDisp", rporderdisp)
            crReportDocument.DataDefinition.FormulaFields("GrpSort").Text = rporder
            crReportDocument.DataDefinition.FormulaFields("GrpSort1").Text = rporderfirst
            crReportDocument.SetParameterValue("StrStausDisp", StrPoStatus)
            If Me.cboSortBy.SelectedItem.Value = 1 Then
                crReportDocument.DataDefinition.SortFields(0).SortDirection = CrystalDecisions.Shared.SortDirection.AscendingOrder
                crReportDocument.DataDefinition.SortFields(1).SortDirection = CrystalDecisions.Shared.SortDirection.AscendingOrder
                crReportDocument.DataDefinition.SortFields(2).SortDirection = CrystalDecisions.Shared.SortDirection.AscendingOrder
            Else
                crReportDocument.DataDefinition.SortFields(0).SortDirection = CrystalDecisions.Shared.SortDirection.DescendingOrder
                crReportDocument.DataDefinition.SortFields(1).SortDirection = CrystalDecisions.Shared.SortDirection.DescendingOrder
                crReportDocument.DataDefinition.SortFields(2).SortDirection = CrystalDecisions.Shared.SortDirection.DescendingOrder
            End If
            Me.PurchaseOrderStatus.DataBind()
            Me.PurchaseOrderStatus.ReportSource = crReportDocument
            'PurchaseOrderStatus.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
            'PurchaseOrderStatus.SeparatePages = False
            usrctrlSupplier.UsrCtrlText = hidSupplier.Value
            usrctrlSupplier.UsrCtrl_AcceptChanges()
        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try
    End Sub
End Class
