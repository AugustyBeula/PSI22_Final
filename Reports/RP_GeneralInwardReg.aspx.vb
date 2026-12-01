Imports System.Data
Imports System.Data.SqlClient
Imports CrystalDecisions.CrystalReports.Engine
Partial Class Reports_RP_GeneralInwardReg
    Inherits System.Web.UI.Page
    Dim crReportDocument As New ReportDocument()
    Dim ds As New System.Data.DataSet
    Dim dsGenInward As New DSGeneralInwardReg
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim dsUR As New DataSet
    Dim strparam As String
    Dim alstrSQL As String
    Dim alstrSQLMaster As String
    Dim strdatime As String
    Dim rpInwNo As String
    Dim rpInwDate As String
    Dim rpReceivedFrom As String
    Dim rpType As String
    Dim rpIncharge As String
    Dim rpName As String
    Dim rpItem As String
    Dim strCurdate As String
    Dim rpCurDate As String
    Dim strfinyear As String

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
        Me.btnSearch.Attributes.Add("OnClick", "return fnFromToDateCompare();")
        Me.lblErrMsg.Text = ""
        If Not Page.IsPostBack Then
            sb_ModuleDet()
            sb_Rights()
            hidIncharge.Value = ""
            hidName.Value = ""
            hidItem.Value = ""
            SetDefaultDate()
            sb_SetParamValues()
            'strCurdate = strdatime
            'rpCurDate = "General Inward Date: " & CStr(Format(CDate(strCurdate), "dd-MMM-yyyy")) & ", " & WeekdayName(CDate(strCurdate).DayOfWeek + 1)
            'sb_FillDataSets()
            'sb_LoadReport()
            'If cboReceivedFrom.SelectedValue <> 4 Then
            '    txtName.Enabled = False
            '    txtName.Style.Add("display", "None")
            '    usrctrlName.UsrCtrlVisibility = True
            '    usrctrlName.UsrCtrl_AcceptChanges()
            'Else
            '    usrctrlName.UsrCtrlVisibility = False
            '    usrctrlName.UsrCtrl_AcceptChanges()
            '    txtName.Enabled = True
            'End If


        Else
            sb_SetParamValues()
            sb_FillDataSets()
            sb_LoadReport()
        End If
        'Me.RegisterStartupScript("usrctrlDiable", "<script language='javascript'>fnchkDetail(0);</script>")
        Me.ClientScript.RegisterStartupScript(Me.GetType, "usrctrlDiable", "<script language='javascript'>fnchkDetail(0);</script>")
    End Sub
    Private Sub SetDefaultDate()
        Dim CurFindt As Date
        Dim CurFinDtTo As Date
        CurFindt = "1-Apr-" & Session("FinYear")
        'If Year(CDate(ostrdateTime)) <> Session("FinYear") Then
        CurFinDtTo = "31-Mar-" & Session("FinYear") + 1
        'Else
        'odteTo = ostrdateTime
        'End If
        hidDtFrom.Value = CurFindt.ToString("dd-MMM-yyyy")
        hidDtTo.Value = Date.Now.ToString("dd-MMM-yyyy")
        txtDateFrom.Value = hidDtFrom.Value
        txtDateTo.Value = hidDtTo.Value
    End Sub
    'Govind
#Region "Rights"
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.GINWARD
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

        If IsDate(Me.txtDateFrom.Value) And IsDate(Me.txtDateTo.Value) Then
            rpCurDate = "Date: " & CStr(Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")) & " to " & CStr(Format(CDate(txtDateTo.Value), "dd-MMM-yyyy"))
        ElseIf IsDate(txtDateFrom.Value) Then
            rpCurDate = "Date From:" & CStr(Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")) & ", " & WeekdayName(CDate(txtDateFrom.Value).DayOfWeek + 1)
        ElseIf IsDate(txtDateTo.Value) Then
            rpCurDate = "Date upto: " & CStr(Format(CDate(txtDateTo.Value), "dd-MMM-yyyy"))
        Else
            rpCurDate = ""
        End If
        If IsNumeric(Me.txtInwNoFrom.Text) And IsNumeric(Me.txtInwNoTo.Text) Then
            rpInwNo = "Inw No: " & Me.txtInwNoFrom.Text & " to " & Me.txtInwNoTo.Text
        ElseIf IsNumeric(Me.txtInwNoFrom.Text) Then
            rpInwNo = "Inw No: From " & Me.txtInwNoFrom.Text
        ElseIf IsNumeric(Me.txtInwNoTo.Text) Then
            rpInwNo = "Inw No: upto " & Me.txtInwNoTo.Text
        Else
            rpInwNo = ""
        End If
        If hidItem.Value.Trim.Length > 0 Then
            rpItem = "Item: " & hidItem.Value.Trim & "*"
        Else
            rpItem = ""
        End If

        If cboReceivedFrom.SelectedValue = 4 Then
            If Me.txtName.Text.Trim.Length > 0 Then
                rpName = "Name: " & Me.txtName.Text.Trim & "*"
            Else
                rpName = ""
            End If
        Else
            If Me.hidName.Value.Trim.Length > 0 Then
                rpName = "Name: " & Me.hidName.Value.Trim & "*"
            Else
                rpName = ""
            End If
        End If

        If Me.cboReceivedFrom.SelectedIndex = 0 Then
            rpReceivedFrom = ""
        Else
            rpReceivedFrom = "Received From: " & Me.cboReceivedFrom.SelectedItem.Text & "*"
        End If
        If Me.cbotype.SelectedIndex = 0 Then
            rpType = ""
        Else
            rpType = "Type: " & Me.cbotype.SelectedItem.Text & "*"
        End If
        If Me.hidIncharge.Value.Trim.Length > 0 Then
            rpIncharge = "Incharge: " & Me.hidIncharge.Value.Trim & "*"
        Else
            rpIncharge = ""
        End If
        If IsDate(Me.txtDateFrom.Value) Then
            strCurdate = Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")
        Else
            rpCurDate = ""
            strCurdate = ""
        End If
    End Sub
    Private Sub sb_LoadReport()
        Try
            Dim ReportFileNameMain As String
            Dim ReportFileNameMainMaster As String
            If Me.chkReportType.Checked Then
                ReportFileNameMainMaster = Server.MapPath(".") & "\GeneralinwardRegDetail.rpt"
                crReportDocument.Load(ReportFileNameMainMaster)
                crReportDocument.SetDataSource(Session("DSGeneralInwardDet"))
                crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
                crReportDocument.SetParameterValue("ReportDateTime", strdatime)
                crReportDocument.SetParameterValue("rpCurDate", rpCurDate)
                crReportDocument.SetParameterValue("rpInwNo", rpInwNo)
                crReportDocument.SetParameterValue("rpReceivedfrom", rpReceivedFrom)
                crReportDocument.SetParameterValue("rpType", rpType)
                crReportDocument.SetParameterValue("rpIncharge", rpIncharge)
                crReportDocument.SetParameterValue("rpItem", rpItem)
                crReportDocument.SetParameterValue("rpName", rpName)
                crvGenInsReg.DataBind()
                crvGenInsReg.ReportSource = crReportDocument
                'crvGenInsReg.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
                'crvGenInsReg.SeparatePages = False
            Else
                ReportFileNameMain = Server.MapPath(".") & "\GeneralInwardRegMaster.rpt"
                crReportDocument.Load(ReportFileNameMain)
                crReportDocument.SetDataSource(Session("DSGeneralInward"))
                crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
                crReportDocument.SetParameterValue("ReportDateTime", strdatime)
                crReportDocument.SetParameterValue("rpCurDate", rpCurDate)
                crReportDocument.SetParameterValue("rpInwNo", rpInwNo)
                crReportDocument.SetParameterValue("rpReceivedfrom", rpReceivedFrom)
                crReportDocument.SetParameterValue("rpType", rpType)
                crReportDocument.SetParameterValue("rpIncharge", rpIncharge)
                crReportDocument.SetParameterValue("rpItem", rpItem)
                crReportDocument.SetParameterValue("rpName", rpName)
                crvGenInsReg.DataBind()
                crvGenInsReg.ReportSource = crReportDocument
                'crvGenInsReg.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
                'crvGenInsReg.SeparatePages = False
            End If
            usrctrlName.UsrCtrlText = hidName.Value
            usrctrlName.UsrCtrl_AcceptChanges()
            usrctrlIncharge.UsrCtrlText = hidIncharge.Value
            usrctrlIncharge.UsrCtrl_AcceptChanges()
            usrctrlItem.UsrCtrlText = hidItem.Value
            usrctrlItem.UsrCtrl_AcceptChanges()
        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try
    End Sub
    Private Sub sb_FillDataSets()
       
        If Me.chkReportType.Checked Then
            alstrSQL = "RP_00132_S_GenInsDet"
        Else
            alstrSQL = "RP_00131_S_GenIns"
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
        strparam &= dbac.fn_concat("InwNoFrom", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.txtInwNoFrom.Text, 1)
        strparam &= dbac.fn_concat("InwNoTo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.txtInwNoTo.Text, 1)
        If (Me.cboReceivedFrom.SelectedItem.Value = 0) Then
            strparam &= dbac.fn_concat("ReceivedFrom", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
        Else
            strparam &= dbac.fn_concat("ReceivedFrom", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.cboReceivedFrom.SelectedItem.Value, 1)
        End If
        If (cboReceivedFrom.SelectedValue = 4) Then
            strparam &= dbac.fn_concat("ReceiverName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.txtName.Text, 1)
        Else
            strparam &= dbac.fn_concat("ReceiverName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.hidName.Value, 1)
        End If
        strparam &= dbac.fn_concat("Item", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.hidItem.Value, 1)
       
        strparam &= dbac.fn_concat("Incharge", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.hidIncharge.Value, 1)
        If (Me.cbotype.SelectedItem.Value = 0) Then
            strparam &= dbac.fn_concat("GeneralInType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
        Else
            strparam &= dbac.fn_concat("GeneralInType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.cbotype.SelectedItem.Value, 1)
        End If
        strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
        dsGenInward.Clear()

        If Me.chkReportType.Checked Then
            dbac.fn_ReportDataSet(alstrSQL, strparam, dsGenInward, "GenInsDet")
            Session("DSGeneralInwardDet") = dsGenInward.Tables("GenInsDet")
        Else
            dbac.fn_ReportDataSet(alstrSQL, strparam, dsGenInward, "GenIns")
            Session("DSGeneralInward") = dsGenInward.Tables("GenIns")
        End If

    End Sub
    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        Try
            crReportDocument.Close()
            crReportDocument.Dispose()
            Me.crvGenInsReg = Nothing
            GC.Collect()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            dsGenInward.Clear()
            Me.sb_SetParamValues()
            sb_FillDataSets()
            sb_LoadReport()
            If cboReceivedFrom.SelectedValue <> 4 Then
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
        Me.txtInwNoFrom.Text = ""
        Me.txtInwNoTo.Text = ""
        Me.hidItem.Value = ""
        Me.txtName.Text = ""
        Me.txtDateFrom.Value = ""
        Me.txtDateTo.Value = ""
        Me.cboReceivedFrom.SelectedIndex = 0
        Me.cbotype.SelectedIndex = 0
        Me.hidIncharge.Value = ""
        Me.hidName.Value = ""
        usrctrlName.UsrCtrlText = ""
        usrctrlName.UsrCtrlValue = ""
        usrctrlName.UsrCtrl_AcceptChanges()
        usrctrlIncharge.UsrCtrlText = ""
        usrctrlIncharge.UsrCtrlValue = ""
        usrctrlIncharge.UsrCtrl_AcceptChanges()
        chkReportType.Checked = False
        dsGenInward.Clear()
        Session("DSGeneralInwardDet") = Nothing
        Session("DSGeneralInward") = Nothing
        SetDefaultDate()
        If cboReceivedFrom.SelectedValue <> 4 Then
            usrctrlName.UsrCtrlVisibility = True
            usrctrlName.UsrCtrl_AcceptChanges()
            txtName.Style.Add("display", "none")
        Else
            usrctrlName.UsrCtrlVisibility = False
            usrctrlName.UsrCtrl_AcceptChanges()
            txtName.Style.Add("display", "table-cell")
        End If
        Me.sb_SetParamValues()
        sb_FillDataSets()
        sb_LoadReport()
    End Sub
End Class
