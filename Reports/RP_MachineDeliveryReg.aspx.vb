Imports System.Data.SqlClient
Imports System.Data
Imports CrystalDecisions.CrystalReports.Engine

Partial Class Reports_RP_MachineDeliveryReg
    Inherits System.Web.UI.Page
    Dim crReportDocument As New ReportDocument()
    Dim dsMDeliReg As New DSMachineDeliveryReg
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim dsUR As New DataSet
    Dim strparam As String
    Dim alstrSQL As String
    Dim alstrSQLMaster As String
    Dim strdatime As String
    Dim strMDDate As String
    Dim strCustomer As String
    Dim strMachine As String
    Dim strVNo As String
    Dim strDate As String
    Dim strDeliType As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        strdatime = dbac.fn_LocalDt(Session("offset"))
        hidCurrDt.Value = strdatime

        Me.ClientScript.RegisterStartupScript(Me.GetType(), "test", "<script language='javascript'>RequestHandlerload();</script>")
        Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
        Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btndtto',singleClick:false});</SCRIPT>")

        strdatime = dbac.fn_LocalDt(Session("offset"))
        Me.btnSearch.Attributes.Add("OnClick", "return fnFromToDateCompare();")
        'Me.btnSearch.Attributes.Add("OnClick", "return fnDueDateCompare();")
        Me.lblErrMsg.Text = ""
        If Not Page.IsPostBack Then
            sb_ModuleDet()
            sb_Rights()

            Me.sb_loaddropdown()
            Me.sb_SetParamValues()
            sb_FillDataSets()
        End If
        Me.sb_SetParamValues()
        sb_LoadReport()
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Me.txtDateFrom.Value = ""
        Me.txtDateTo.Value = ""
        Me.txtVNoFrom.Text = ""
        Me.txtVNoTo.Text = ""
        Me.txtCustomer.Text = ""
        cboDeliType.SelectedValue = "0"
        cboMachine.SelectedValue = "-1"
        cboOrderBy.SelectedValue = "0"
        btnSearch_Click(sender, e)
    End Sub
    Private Sub sb_LoadReport()
        Try
            'dbac.fn_ReportDataSet(alstrSQLMaster, strparam, DsPRRegMaster, "RP_00034_S_PurchaseReceiptRegMaster")

            Dim ReportFileNameMain As String
            Dim ReportFileNameMainMaster As String
            If Me.chkReportType.Checked Then
                ReportFileNameMain = Server.MapPath(".") & "\MachineDeliveryReg.rpt"
                crReportDocument.Load(ReportFileNameMain)
                crReportDocument.SetDataSource(Session("dsMDeliReg"))

                If cboOrderBy.SelectedIndex = 0 Then
                    crReportDocument.DataDefinition.FormulaFields("GrpSort").Text = "{MachineDeliveryReg.OutPassNo}"
                ElseIf cboOrderBy.SelectedIndex = 1 Then
                    crReportDocument.DataDefinition.FormulaFields("GrpSort").Text = "{MachineDeliveryReg.Date}"
                Else
                    crReportDocument.DataDefinition.FormulaFields("GrpSort").Text = "{MachineDeliveryReg.Customer}"
                End If
                crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
                crReportDocument.SetParameterValue("ReportDateTime", strdatime)
                crReportDocument.SetParameterValue("rpCustomer", strCustomer)
                crReportDocument.SetParameterValue("rpMachine", strMachine)
                crReportDocument.SetParameterValue("rpVNo", strVNo)
                crReportDocument.SetParameterValue("rpDate", strDate)
                crReportDocument.SetParameterValue("rpDeliType", strDeliType)
                Me.crvMachineDeliveryReg.DataBind()
                Me.crvMachineDeliveryReg.ReportSource = crReportDocument
                'crvMachineDeliveryReg.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
                'crvMachineDeliveryReg.SeparatePages = False
            Else
                ReportFileNameMainMaster = Server.MapPath(".") & "\MachineDeliveryRegMaster.rpt"

                crReportDocument.Load(ReportFileNameMainMaster)
                crReportDocument.SetDataSource(Session("dsMDeliReg"))
                If cboOrderBy.SelectedIndex = 0 Then
                    crReportDocument.DataDefinition.FormulaFields("GrpSort").Text = "{MachineDeliveryReg.OutPassNo}"
                ElseIf cboOrderBy.SelectedIndex = 1 Then
                    crReportDocument.DataDefinition.FormulaFields("GrpSort").Text = "{MachineDeliveryReg.Date}"
                Else
                    crReportDocument.DataDefinition.FormulaFields("GrpSort").Text = "{MachineDeliveryReg.Customer}"
                End If
                crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
                crReportDocument.SetParameterValue("ReportDateTime", strdatime)
                crReportDocument.SetParameterValue("rpCustomer", strCustomer)
                crReportDocument.SetParameterValue("rpMachine", strMachine)
                crReportDocument.SetParameterValue("rpVNo", strVNo)
                crReportDocument.SetParameterValue("rpDate", strDate)
                crReportDocument.SetParameterValue("rpDeliType", strDeliType)
                Me.crvMachineDeliveryReg.DataBind()
                Me.crvMachineDeliveryReg.ReportSource = crReportDocument
                'crvMachineDeliveryReg.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
                'crvMachineDeliveryReg.SeparatePages = False
            End If
        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try
    End Sub
    'Govind
#Region "Rights"
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.MACHINEDELIVERY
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
    Private Sub sb_FillDataSets()
        alstrSQL = "RP_00098_S_MachineDeliveryReg"
        'Session("companynm") = "MEHALA SALES CORPORATION"
        strparam = ""

        If txtCustomer.Text <> "" Then
            strparam &= dbac.fn_concat("Customer", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.txtCustomer.Text, 1)
        Else
            strparam &= dbac.fn_concat("Customer", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
        End If
        If (cboMachine.SelectedValue = -1) Then
            strparam &= dbac.fn_concat("Machine", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
        Else
            strparam &= dbac.fn_concat("Machine", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.cboMachine.Text, 1)
        End If
        If txtVNoFrom.Text <> "" Then
            strparam &= dbac.fn_concat("VNoFrom", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.txtVNoFrom.Text, 1)
        Else
            strparam &= dbac.fn_concat("VNoFrom", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
        End If
        If txtVNoTo.Text <> "" Then
            strparam &= dbac.fn_concat("VNoTo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.txtVNoTo.Text, 1)
        Else
            strparam &= dbac.fn_concat("VNoTo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
        End If
        If IsDate(strMDDate) Then
            strparam &= dbac.fn_concat("DateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, CDate(strMDDate), 1)
        Else
            strparam &= dbac.fn_concat("DateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
        End If
        If IsDate(txtDateTo.Value) Then
            strparam &= dbac.fn_concat("DateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, CDate(txtDateTo.Value), 1)
        Else
            strparam &= dbac.fn_concat("DateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
        End If


        If cboDeliType.SelectedIndex = 0 Then
            strparam &= dbac.fn_concat("DeliType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
        Else
            strparam &= dbac.fn_concat("DeliType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboDeliType.SelectedValue, 1)
        End If

        strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("branchid"), 0)
        'strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)

        '  strparam = dbac.fn_concat("MachineReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 0)
        dsMDeliReg.Clear()

        dbac.fn_ReportDataSet(alstrSQL, strparam, dsMDeliReg, "MRReg")
        dbac.fn_ReportDataSet("RP_00098_S_MachineDeliveryReg", strparam, dsMDeliReg, "MachineDeliveryReg")

        Session("dsMDeliReg") = Me.dsMDeliReg


    End Sub
    Private Sub sb_SetParamValues()

        If IsDate(Me.txtDateFrom.Value) And IsDate(Me.txtDateTo.Value) Then
            strDate = "MR Date: " & CStr(Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")) & " to " & CStr(Format(CDate(txtDateTo.Value), "dd-MMM-yyyy"))
        ElseIf IsDate(txtDateFrom.Value) Then
            strDate = "MR Date From:" & CStr(Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")) & ", " & WeekdayName(CDate(txtDateFrom.Value).DayOfWeek + 1)
        ElseIf IsDate(txtDateTo.Value) Then
            strDate = "MR Date upto: " & CStr(Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy"))
        Else
            strDate = ""
        End If


        If IsNumeric(Me.txtVNoFrom.Text) And IsNumeric(Me.txtVNoTo.Text) Then
            strVNo = "V No: " & Me.txtVNoFrom.Text & " to " & Me.txtVNoTo.Text
        ElseIf IsNumeric(Me.txtVNoFrom.Text) Then
            strVNo = "V No: From " & Me.txtVNoFrom.Text
        ElseIf IsNumeric(Me.txtVNoTo.Text) Then
            strVNo = "V No: upto " & Me.txtVNoTo.Text
        Else
            strVNo = ""
        End If

        If Me.txtCustomer.Text.Trim.Length > 0 Then
            strCustomer = "Customer: " & Me.txtCustomer.Text.Trim & "*"
        Else
            strCustomer = ""
        End If

        If Me.cboMachine.SelectedIndex <> 0 Then
            strMachine = "Machine: " & cboMachine.Text
        Else
            strMachine = ""
        End If
        If Me.cboDeliType.SelectedValue <> -1 Then
            strDeliType = "Deli. type: " & cboDeliType.SelectedItem.Text
        Else
            strDeliType = ""
        End If
        If IsDate(Me.txtDateFrom.Value) Then
            strMDDate = Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")
        Else
            strDate = ""
            strMDDate = ""
        End If
    End Sub
    Private Sub sb_loaddropdown()
        Try
            Dim dsMachines As DataSet


            Dim stringparam = ""
            dsMachines = dbac.fn_sp_DataSet("RP_00090_S_Machines", stringparam)

            If Not dsMachines Is Nothing Then
                dbac.sb_SelectInAssign(cboMachine, "Name", "MachineID", dsMachines.Tables(0))
                dbac.sb_SelectInList(cboMachine, -1)
            End If

        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            sb_SetParamValues()
            sb_FillDataSets()
            sb_LoadReport()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        Me.crReportDocument.Close()
        Me.crReportDocument.Dispose()
        Me.crvMachineDeliveryReg.Dispose()
    End Sub

End Class
