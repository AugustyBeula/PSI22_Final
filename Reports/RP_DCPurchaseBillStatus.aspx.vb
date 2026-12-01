Imports System.Data.SqlClient
Imports System.Data
Imports CrystalDecisions.CrystalReports.Engine

Partial Class Reports_RP_DCPurchaseBillStatus
    Inherits System.Web.UI.Page
    Dim crReportDocument As New ReportDocument()
    Dim ds As New System.Data.DataSet
    Dim DSDCStatus As New DSDCPurchaseBillStatus
    Dim dbac As New DBAccess.DBAccess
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
    Dim modRights As New ModuleRights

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
        
        Me.lblErrMsg.Text = ""
        strdatime = dbac.fn_LocalDt(Session("offset"))
     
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
      
        sb_ModuleDet()
        If Not Page.IsPostBack Then
            
            sb_Rights()

            Me.cboBalQty.SelectedIndex = 1
            sb_SetParamValues()
        Else
            Me.sb_SetParamValues()
            sb_FillDataSets()
            sb_LoadReport()
        End If


    End Sub

    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        Try
            crReportDocument.Close()
            crReportDocument.Dispose()
            Me.DCPurchaseBillStatus = Nothing
            GC.Collect()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub


    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            DSDCStatus.Clear()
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
        Me.txtNoFrom.Text = ""
        Me.txtTo.Text = ""
        Me.cboBalQty.SelectedIndex = 1
        cboOrderBy.SelectedIndex = 0
        DSDCStatus.Clear()
        Session("DCPurchaseBillStatus") = Nothing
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

        DCPurchaseBillStatus.ReportSource = Nothing

        
    End Sub
    Private Sub sb_FillDataSets()

        Try
            Dim alstroffno As Array
            Dim strOfferNo As String
            Dim strfinyear As String
            strOffNo = ""
            strOfferNo = ""
            strfinyear = ""


            alstrSQL = "RP_00178_S_DCPurchaseBillStatus"

            strparam = ""
            strparam &= dbac.fn_concat("NoFrom", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.txtNoFrom.Text, 1)
            strparam &= dbac.fn_concat("NoTo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.txtTo.Text, 1)
            strparam &= dbac.fn_concat("DateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Me.txtDateFrom.Value, 1)
            strparam &= dbac.fn_concat("DateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Me.txtDateTo.Value, 1)
            strparam &= dbac.fn_concat("Supplier", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.hidSupplier.Value, 1)
            strparam &= dbac.fn_concat("PartNumber", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.hidItemId.Value, 1)
            strparam &= dbac.fn_concat("Item", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.hidItem.Value, 1)
            strparam &= dbac.fn_concat("BalQty", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.cboBalQty.SelectedItem.Value, 1)
            strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
            strparam &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("Finyear"), 0)
            DSDCStatus.Clear()
            dbac.fn_ReportDataSet(alstrSQL, strparam, DSDCStatus, "DCPurchaseBillStatus")
            Session("DCPurchaseBillStatus") = DSDCStatus.Tables("DCPurchaseBillStatus")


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
            rporder = "{DCPurchaseBillStatus.No}"
            rporderfirst = "{DCPurchaseBillStatus.Year}"
            rporderdisp = "OrderBy : No"
        ElseIf cboOrderBy.SelectedItem.Value = 2 Then
            rporder = "{DCPurchaseBillStatus.Date}"
            rporderfirst = "{DCPurchaseBillStatus.Year}"
            rporderdisp = "OrderBy : Date"

        Else
            rporder = "{DCPurchaseBillStatus.Supplier}"
            rporderfirst = "{DCPurchaseBillStatus.Supplier}"
            rporderdisp = "OrderBy : Supplier"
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

        If txtNoFrom.Text <> "" Then
            strPONo = "DCP No From : " & txtNoFrom.Text
        Else
            strPONo = ""

        End If
        If Me.txtTo.Text <> "" Then
            strPOTo = "DCP No To : " & txtTo.Text
        Else
            strPOTo = ""
        End If
    End Sub
    Private Sub sb_LoadReport()
        Try

            ReportFileName = Server.MapPath(".") & "\DCPurchaseBillStatus.rpt"
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(Session("DCPurchaseBillStatus"))
            crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
            crReportDocument.SetParameterValue("RepDateTime", strdatime)
            crReportDocument.SetParameterValue("SuppName", strCustName)
            crReportDocument.SetParameterValue("Order", strOrder)
            crReportDocument.SetParameterValue("Date", strdate)
            crReportDocument.SetParameterValue("PartNumber", strpartNumber)
            crReportDocument.SetParameterValue("Item", stritem)
            crReportDocument.SetParameterValue("PONoFrom", strPONo)
            crReportDocument.SetParameterValue("PONoTo", strPOTo)
            crReportDocument.SetParameterValue("OrderDisp", rporderdisp)
            crReportDocument.DataDefinition.FormulaFields("GrpSort").Text = rporder
            crReportDocument.DataDefinition.FormulaFields("GrpSort1").Text = rporderfirst
            Me.DCPurchaseBillStatus.DataBind()
            Me.DCPurchaseBillStatus.ReportSource = crReportDocument
            'DCPurchaseBillStatus.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
            'DCPurchaseBillStatus.SeparatePages = False
            usrctrlSupplier.UsrCtrlText = hidSupplier.Value
            usrctrlSupplier.UsrCtrl_AcceptChanges()
        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try
    End Sub
    Sub sb_Rights()

        Try
            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()
            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

            If (ds.Tables("ModulesUserRights").Rows.Count > 0) Then
                dbac.ModuleName = ds.Tables("ModulesUserRights").Rows(0)("Name")
                'Me.Title = ds.Tables("ModulesUserRights").Rows(0)("PageTitle")
            End If
            If (Session("isSupervisor") = False) Then
                If (ds.Tables("ModulesUserRights1").Rows.Count = 0 And ds.Tables("ModulesUserRights2").Rows.Count = 0) Then
                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                Else
                    Dim HidRights As String

                    HidRights = dbac.fn_Get2DTString(ds.Tables("ModulesUserRights"), ds.Tables("ModulesUserRights1"), ds.Tables("ModulesUserRights2"), Session("isSupervisor"))
                    Dim strRights As String = HidRights
                    Dim arRights = strRights.Split("_")
                    If arRights(4) = "Y" Then
                    Else
                        Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                    End If
                End If
            End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.DCPURCHASEBILLSTATUS
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub
End Class
