Imports System.Data
Imports System.Data.SqlClient
Imports CrystalDecisions.CrystalReports.Engine
Partial Class Reports_RP_AdhocStockOutReg
    Inherits System.Web.UI.Page
    Dim crReportDocument As New ReportDocument()
    Dim ds As New System.Data.DataSet
    Dim dsAdhocStockOutReg As New DSAdhocStockOutReg
    Dim dsAdhocStockOutRegDet As New DSAdhocStockOutReg
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim dsUR As New DataSet
    Dim strparam As String
    Dim alstrSQL As String
    Dim alstrSQLMaster As String
    Dim strdatime As String
    Dim rpDCNo As String
    Dim rpDCDate As String
    Dim rpDeliveryTo As String
    Dim rpType As String
    Dim rpIncharge As String
    Dim rpStockPoint As String
    Dim rpName As String
    Dim rpItem As String
    Dim rpPartNo As String
    Dim rpAdno As String
    Dim strCurdate As String
    Dim rpCurDate As String
    Dim strfinyear As String

    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If Not IsPostBack Then
            'Fresh open of the page - drop any report left in Session from an earlier visit
            If Session("ADSO_Report") IsNot Nothing Then
                CType(Session("ADSO_Report"), ReportDocument).Close()
                CType(Session("ADSO_Report"), ReportDocument).Dispose()
            End If
            Session("ADSO_Report") = Nothing
        ElseIf Session("ADSO_Report") IsNot Nothing Then
            'Re-attach the same report kept in Session so the viewer keeps its current page while paging
            crvAdhocStockOutReg.ReportSource = Session("ADSO_Report")
        End If
    End Sub

    'Date / DateTime parameters must get a real Date value, otherwise Crystal re-prompts ("Enter Values") on paging
    Private Sub SetParamValue(ByVal strName As String, ByVal oValue As Object)
        Dim kind As CrystalDecisions.Shared.ParameterValueKind = crReportDocument.DataDefinition.ParameterFields(strName).ParameterValueKind
        If (kind = CrystalDecisions.Shared.ParameterValueKind.DateParameter Or kind = CrystalDecisions.Shared.ParameterValueKind.DateTimeParameter) AndAlso IsDate(oValue) Then
            crReportDocument.SetParameterValue(strName, CDate(oValue))
        Else
            crReportDocument.SetParameterValue(strName, oValue)
        End If
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If

        strdatime = dbac.fn_LocalDt(Session("offset"))
        strfinyear = Session("Finyear")
        hidCurrDt.Value = strdatime

        Me.ClientScript.RegisterStartupScript(Me.GetType, "test", "<script language='javascript'>RequestHandlerload();</script>")
        Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
        Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
        Me.btnSearch.Attributes.Add("OnClick", "return fnFromToDateCompareValidatation();")
        Me.lblErrMsg.Text = ""
        If Not Page.IsPostBack Then
            sb_ModuleDet()
            sb_Rights()
            hidPartNumber.Value = ""
            hiditem.Value = ""
            hidItemId.Value = ""
            'If cboDeliveryTo.SelectedValue <> 4 Then
            '    txtName.Enabled = False
            '    txtName.Style.Add("display", "None")
            '    usrctrlName.UsrCtrlVisibility = True
            '    usrctrlName.UsrCtrl_AcceptChanges()
            'Else
            '    usrctrlName.UsrCtrlVisibility = False
            '    usrctrlName.UsrCtrl_AcceptChanges()
            '    txtName.Enabled = True
            'End If
            db_loaddropdown()
            'sb_SetParamValues()
            strCurdate = strdatime
            rpCurDate = "Ad-hoc StockOut Date: " & CStr(Format(CDate(strCurdate), "dd-MMM-yyyy")) & ", " & WeekdayName(CDate(strCurdate).DayOfWeek + 1)
            'sb_FillDataSets()
            'sb_LoadReport()
            crvAdhocStockOutReg.ReportSource = Nothing
        Else
            sb_SetParamValues()
            'sb_FillDataSets()
            'Report is re-attached in Page_Init - do not rebuild here (rebuilding reset paging to page 1)
            'sb_LoadReport()
            'sb_LoadReport used to re-fill these on every postback - keep doing that
            usrctrlName.UsrCtrlText = hidName.Value
            usrctrlName.UsrCtrl_AcceptChanges()
            usrctrlIncharge.UsrCtrlText = hidIncharge.Value
            usrctrlIncharge.UsrCtrl_AcceptChanges()
            usrctrlPartNumber.UsrCtrlText = hidPartNumber.Value
            usrctrlPartNumber.UsrCtrl_AcceptChanges()
            txtItem.Text = hiditem.Value
        End If
        If cbotype.SelectedValue = 1 Then
            pnladhocstkInNo.Style.Add("display", "table-cell")
            upnladhocstkInNo.Update()
        Else
            pnladhocstkInNo.Style.Add("display", "none")
            upnladhocstkInNo.Update()
        End If
        Me.RegisterStartupScript("usrctrlDiable", "<script language='javascript'>fnAdHocchkDetail(0);</script>")



    End Sub
    'Govind
#Region "Rights"
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.ADHOCSTOCKOUT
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
            'Report is kept in Session("ADSO_Report") for paging - do not dispose it here
            'crReportDocument.Close()
            'crReportDocument.Dispose()
            Me.crvAdhocStockOutReg = Nothing
            GC.Collect()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try

    End Sub
    Private Sub db_loaddropdown()
        Try
            Dim ds As DataSet
            Dim stringparam = ""
            stringparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
            'ds = dbac.fn_sp_DataSet("RP_00126_S_StockPoint", stringparam)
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
            dsAdhocStockOutReg.Clear()
            dsAdhocStockOutRegDet.Clear()
            Me.sb_SetParamValues()
            sb_FillDataSets()
            sb_LoadReport()
            If cboDeliveryTo.SelectedValue <> 4 Then
                usrctrlName.UsrCtrlVisibility = True
                usrctrlName.UsrCtrl_AcceptChanges()
                txtName.Style.Add("display", "none")
            Else
                usrctrlName.UsrCtrlVisibility = False
                usrctrlName.UsrCtrl_AcceptChanges()
                txtName.Style.Add("display", "table-cell")
            End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Me.txtDCNoFrom.Text = ""
        Me.txtDCNoTo.Text = ""
        Me.txtItem.Text = ""
        Me.txtName.Text = ""
        Me.txtDateFrom.Value = ""
        Me.txtDateTo.Value = ""
        Me.hidIncharge.Value = ""
        Me.hidName.Value = ""
        Me.chkReportType.Checked = False
        Me.hiditem.Value = ""
        Me.hidPartNumber.Value = ""
        Me.hidItemId.Value = ""
        Me.txtItem.Text = ""
        usrctrlPartNumber.UsrCtrlText = ""
        usrctrlPartNumber.UsrCtrl_AcceptChanges()
        usrctrlName.UsrCtrlText = ""
        usrctrlName.UsrCtrlValue = ""
        usrctrlName.UsrCtrl_AcceptChanges()
        usrctrlIncharge.UsrCtrlText = ""
        usrctrlIncharge.UsrCtrlValue = ""
        usrctrlIncharge.UsrCtrl_AcceptChanges()
        Me.cboStockPoint.SelectedIndex = 0
        Me.cboDeliveryTo.SelectedIndex = 0
        Me.cbotype.SelectedIndex = 0
        dsAdhocStockOutReg.Clear()
        dsAdhocStockOutRegDet.Clear()
        Session("DSAdhocStockOutDet") = Nothing
        Session("DSAdhocStockOuts") = Nothing
        If cboDeliveryTo.SelectedValue <> 4 Then
            usrctrlName.UsrCtrlVisibility = True
            usrctrlName.UsrCtrl_AcceptChanges()
            txtName.Style.Add("display", "none")
        Else
            usrctrlName.UsrCtrlVisibility = False
            usrctrlName.UsrCtrl_AcceptChanges()
            txtName.Style.Add("display", "table-cell")
        End If
        'Me.sb_SetParamValues()
        'Me.sb_FillDataSets()
        'sb_LoadReport()
        If cbotype.SelectedValue = 1 Then
            pnladhocstkInNo.Style.Add("display", "table-cell")
            upnladhocstkInNo.Update()
        Else
            txtadhocstkInno.Text = ""
            pnladhocstkInNo.Style.Add("display", "none")
            upnladhocstkInNo.Update()
        End If
        Session("ADSO_Report") = Nothing
        crvAdhocStockOutReg.ReportSource = Nothing

    End Sub
    Private Sub sb_FillDataSets()
        If Me.chkReportType.Checked Then
            alstrSQL = "RP_00127_S_AdhocStockOutDet"
        Else
            alstrSQL = "RP_00125_S_AdhocStockOuts"
        End If

       
        strparam = ""
        strparam = dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strfinyear, 1)
        If IsDate(strCurdate) Then
            strparam &= dbac.fn_concat("DateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, CDate(strCurdate), 1)
        Else
            strparam &= dbac.fn_concat("DateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
        End If
        If IsDate(txtDateTo.Value) Then
            strparam &= dbac.fn_concat("DateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, CDate(txtDateTo.Value), 1)
        Else
            strparam &= dbac.fn_concat("DateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
        End If
        strparam &= dbac.fn_concat("DCFrom", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.txtDCNoFrom.Text, 1)
        strparam &= dbac.fn_concat("DCNoTo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.txtDCNoTo.Text, 1)
        If (Me.cboDeliveryTo.SelectedItem.Value = 0) Then
            strparam &= dbac.fn_concat("ReceivedFrom", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
        Else
            strparam &= dbac.fn_concat("ReceivedFrom", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.cboDeliveryTo.SelectedItem.Value, 1)
        End If
        If (cboDeliveryTo.SelectedValue = 4) Then
            strparam &= dbac.fn_concat("ReceiverName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.txtName.Text, 1)
        Else
            strparam &= dbac.fn_concat("ReceiverName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.hidName.Value, 1)
        End If

        strparam &= dbac.fn_concat("PartNumber", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.hidPartNumber.Value, 1)
        If (Me.cboStockPoint.SelectedItem.Value = -1) Then
            strparam &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
        Else
            strparam &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.cboStockPoint.SelectedItem.Value, 1)
        End If
        strparam &= dbac.fn_concat("Incharge", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.hidIncharge.Value, 1)
        If (Me.cbotype.SelectedItem.Value = 0) Then
            strparam &= dbac.fn_concat("AdhocStockInType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
        Else
            strparam &= dbac.fn_concat("AdhocStockInType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.cbotype.SelectedItem.Value, 1)
        End If
        strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
        If (Me.cbotype.SelectedItem.Value = 1) Then
            strparam &= dbac.fn_concat("AdhocstkinNo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.txtadhocstkInno.Text, 0)
        Else
            strparam &= dbac.fn_concat("AdhocstkinNo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 0)
        End If
        dsAdhocStockOutReg.Clear()
        dsAdhocStockOutRegDet.Clear()
        If Me.chkReportType.Checked Then
            dbac.fn_ReportDataSet(alstrSQL, strparam, dsAdhocStockOutRegDet, "AdhocStockOutDet")
            Session("DSAdhocStockOutDet") = dsAdhocStockOutRegDet
        Else
            dbac.fn_ReportDataSet(alstrSQL, strparam, dsAdhocStockOutReg, "AdhocStockOuts")
            Session("DSAdhocStockOuts") = dsAdhocStockOutReg
        End If
    End Sub
    Private Sub sb_SetParamValues()

        If IsDate(Me.txtDateFrom.Value) And IsDate(Me.txtDateTo.Value) Then
            rpCurDate = "Date : " & CStr(Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")) & " to " & CStr(Format(CDate(txtDateTo.Value), "dd-MMM-yyyy"))
        ElseIf IsDate(txtDateFrom.Value) Then
            rpCurDate = "Date From :" & CStr(Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")) & ", " & WeekdayName(CDate(txtDateFrom.Value).DayOfWeek + 1)
        ElseIf IsDate(txtDateTo.Value) Then
            rpCurDate = "Date upto : " & CStr(Format(CDate(txtDateTo.Value), "dd-MMM-yyyy"))
        Else
            rpCurDate = ""
        End If
        If IsNumeric(Me.txtDCNoFrom.Text) And IsNumeric(Me.txtDCNoTo.Text) Then
            rpDCNo = "DC No: " & Me.txtDCNoFrom.Text & " to " & Me.txtDCNoTo.Text
        ElseIf IsNumeric(Me.txtDCNoFrom.Text) Then
            rpDCNo = "DC No : From " & Me.txtDCNoFrom.Text
        ElseIf IsNumeric(Me.txtDCNoTo.Text) Then
            rpDCNo = "DC No : upto " & Me.txtDCNoTo.Text
        Else
            rpDCNo = ""
        End If
        If txtItem.Text.Trim.Length > 0 Then
            rpItem = "Item : " & txtItem.Text.Trim & "*"
        Else
            rpItem = ""
        End If

        If Me.txtName.Text.Trim.Length > 0 Then
            rpName = "Name : " & Me.txtName.Text.Trim & "*"
        ElseIf Me.hidName.Value.Trim.Length > 0 Then
            rpName = "Name :" & Me.hidName.Value.Trim & "*"
        Else
            rpName = ""
        End If
        If Me.cboDeliveryTo.SelectedIndex = -1 Then
            rpDeliveryTo = ""
        Else

            rpDeliveryTo = "Delivery To : " & Me.cboDeliveryTo.SelectedItem.Text & "*"


        End If
        If Me.cbotype.SelectedIndex = 0 Then
            rpType = ""
        Else
            rpType = "Type : " & Me.cbotype.SelectedItem.Text & "*"


        End If
        If Me.hidIncharge.Value.Trim.Length > 0 Then
            rpIncharge = "Incharge : " & Me.hidIncharge.Value.Trim & "*"
        Else
            rpIncharge = ""
        End If
        If Me.cboStockPoint.SelectedIndex = 0 Then
            rpStockPoint = ""
        Else
            rpStockPoint = "StockPoint : " & Me.cboStockPoint.SelectedItem.Text & "*"


        End If
        If IsDate(Me.txtDateFrom.Value) Then
            strCurdate = Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")
        Else
            rpCurDate = ""
            strCurdate = ""
        End If

        If hidPartNumber.Value.Trim.Length > 0 Then
            rpPartNo = "Part Number : " & hidPartNumber.Value.Trim & "*"
        Else
            rpPartNo = ""
        End If
        If txtadhocstkInno.Text.Trim.Length > 0 Then
            rpAdno = "Adhoc Stock In No : " & txtadhocstkInno.Text.Trim & "*"
        Else
            rpAdno = ""
        End If


    End Sub
    Private Sub sb_LoadReport()
        Try
            Dim ReportFileNameMain As String
            Dim ReportFileNameMainMaster As String

            crReportDocument = New ReportDocument
            If Me.chkReportType.Checked Then
                ReportFileNameMainMaster = Server.MapPath(".") & "\AdhocStockOutReg.rpt"
                crReportDocument.Load(ReportFileNameMainMaster)
                crReportDocument.SetDataSource(Session("DSAdhocStockOutDet"))
                crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
                SetParamValue("ReportDateTime", strdatime)
                crReportDocument.SetParameterValue("rpCurDate", rpCurDate)
                crReportDocument.SetParameterValue("rpDCNo", rpDCNo)
                crReportDocument.SetParameterValue("rpDeliveryTo", rpDeliveryTo)
                crReportDocument.SetParameterValue("rpType", rpType)
                crReportDocument.SetParameterValue("rpIncharge", rpIncharge)
                crReportDocument.SetParameterValue("rpItem", rpItem)
                crReportDocument.SetParameterValue("rpStockPoint", rpStockPoint)
                crReportDocument.SetParameterValue("rpName", rpName)
                crReportDocument.SetParameterValue("rpPartNo", rpPartNo)
                crReportDocument.SetParameterValue("rpAdno", rpAdno)
                crvAdhocStockOutReg.DataBind()
                crvAdhocStockOutReg.ReportSource = crReportDocument
                'crvAdhocStockOutReg.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
                'crvAdhocStockOutReg.SeparatePages = False
            Else
                ReportFileNameMain = Server.MapPath(".") & "\AdhocStockOutRegMaster.rpt"
                crReportDocument.Load(ReportFileNameMain)
                crReportDocument.SetDataSource(Session("DSAdhocStockOuts"))
                crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
                SetParamValue("ReportDateTime", strdatime)
                crReportDocument.SetParameterValue("rpCurDate", rpCurDate)
                crReportDocument.SetParameterValue("rpDCNo", rpDCNo)
                crReportDocument.SetParameterValue("rpDeliveryTo", rpDeliveryTo)
                crReportDocument.SetParameterValue("rpType", rpType)
                crReportDocument.SetParameterValue("rpIncharge", rpIncharge)
                crReportDocument.SetParameterValue("rpItem", rpItem)
                crReportDocument.SetParameterValue("rpStockPoint", rpStockPoint)
                crReportDocument.SetParameterValue("rpName", rpName)
                crReportDocument.SetParameterValue("rpPartNo", rpPartNo)
                crReportDocument.SetParameterValue("rpAdno", rpAdno)
                crvAdhocStockOutReg.DataBind()
                crvAdhocStockOutReg.ReportSource = crReportDocument
                'crvAdhocStockOutReg.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
                'crvAdhocStockOutReg.SeparatePages = False
            End If
            'Keep this report in Session for paging; close the previous one first
            If Session("ADSO_Report") IsNot Nothing AndAlso Not Session("ADSO_Report") Is crReportDocument Then
                CType(Session("ADSO_Report"), ReportDocument).Close()
                CType(Session("ADSO_Report"), ReportDocument).Dispose()
            End If
            Session("ADSO_Report") = crReportDocument
            usrctrlName.UsrCtrlText = hidName.Value
            usrctrlName.UsrCtrl_AcceptChanges()
            usrctrlIncharge.UsrCtrlText = hidIncharge.Value
            usrctrlIncharge.UsrCtrl_AcceptChanges()
            usrctrlPartNumber.UsrCtrlText = hidPartNumber.Value
            usrctrlPartNumber.UsrCtrl_AcceptChanges()
            txtItem.Text = hiditem.Value

        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try
    End Sub
End Class
