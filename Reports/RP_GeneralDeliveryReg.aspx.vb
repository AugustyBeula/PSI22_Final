Imports System.Data
Imports System.Data.SqlClient
Imports CrystalDecisions.CrystalReports.Engine

Partial Class Reports_RP_GeneralDeliveryReg
    Inherits System.Web.UI.Page
    Dim crReportDocument As New ReportDocument()
    Dim ds As New System.Data.DataSet
    Dim dsGenDelivery As New DSGeneralDeliveryReg
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim dsUR As New DataSet
    Dim strparam As String
    Dim alstrSQL As String
    Dim alstrSQLMaster As String
    Dim strdatime As String
    Dim rpDCNo As String
    Dim rpDate As String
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
        Me.btnSearch.Attributes.Add("OnClick", "return fnFromToDateCompareValidatation();")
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
            'rpCurDate = "General Delivery Date: " & CStr(Format(CDate(strCurdate), "dd-MMM-yyyy")) & ", " & WeekdayName(CDate(strCurdate).DayOfWeek + 1)
            'sb_FillDataSets()
            'sb_LoadReport()
           
        Else


            sb_SetParamValues()
            sb_FillDataSets()
            sb_LoadReport()
        End If
        Me.ClientScript.RegisterStartupScript(Me.GetType, "usrctrlDiable", "<script language='javascript'>fnchkDetail(1);</script>")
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
        If IsNumeric(Me.txtDCNoFrom.Text) And IsNumeric(Me.txtDcNoTo.Text) Then
            rpDCNo = "DC No: " & Me.txtDCNoFrom.Text & " to " & Me.txtDcNoTo.Text
        ElseIf IsNumeric(Me.txtDCNoFrom.Text) Then
            rpDCNo = "DC No: From " & Me.txtDCNoFrom.Text
        ElseIf IsNumeric(Me.txtDcNoTo.Text) Then
            rpDCNo = "DC No: upto " & Me.txtDcNoTo.Text
        Else
            rpDCNo = ""
        End If
        If hidItem.Value.Trim.Length > 0 Then
            rpItem = "Item: " & hidItem.Value.Trim & "*"
        Else
            rpItem = ""
        End If

        If cboDeliveryTo.SelectedValue = 4 Then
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


        If Me.cboDeliveryTo.SelectedIndex = 0 Then
            rpReceivedFrom = ""
        Else
            rpReceivedFrom = "Delivery To: " & Me.cboDeliveryTo.SelectedItem.Text & "*"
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
    'Govind
#Region "Rights"
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.GDELIVERY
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
    Private Sub sb_LoadReport()
        Try
            Dim ReportFileNameMain As String
            Dim ReportFileNameMainMaster As String
            If Me.chkReportType.Checked Then
                ReportFileNameMainMaster = Server.MapPath(".") & "\GeneralDeliveryRegDetail.rpt"
                crReportDocument.Load(ReportFileNameMainMaster)
                crReportDocument.SetDataSource(Session("DSGeneralDeliveryDet"))
                crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
                crReportDocument.SetParameterValue("ReportDateTime", strdatime)
                crReportDocument.SetParameterValue("rpCurDate", rpCurDate)
                crReportDocument.SetParameterValue("rpDCNo", rpDCNo)
                crReportDocument.SetParameterValue("rpReceivedfrom", rpReceivedFrom)
                crReportDocument.SetParameterValue("rpType", rpType)
                crReportDocument.SetParameterValue("rpIncharge", rpIncharge)
                crReportDocument.SetParameterValue("rpItem", rpItem)
                crReportDocument.SetParameterValue("rpName", rpName)
                crvGenOutReg.DataBind()
                crvGenOutReg.ReportSource = crReportDocument
                'crvGenOutReg.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
                'crvGenOutReg.SeparatePages = False
            Else
                ReportFileNameMain = Server.MapPath(".") & "\GeneralDeliveryRegMaster.rpt"
                crReportDocument.Load(ReportFileNameMain)
                crReportDocument.SetDataSource(Session("DSGeneralDelivery"))
                crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
                crReportDocument.SetParameterValue("ReportDateTime", strdatime)
                crReportDocument.SetParameterValue("rpCurDate", rpCurDate)
                crReportDocument.SetParameterValue("rpDCNo", rpDCNo)
                crReportDocument.SetParameterValue("rpReceivedfrom", rpReceivedFrom)
                crReportDocument.SetParameterValue("rpType", rpType)
                crReportDocument.SetParameterValue("rpIncharge", rpIncharge)
                crReportDocument.SetParameterValue("rpItem", rpItem)
                crReportDocument.SetParameterValue("rpName", rpName)
                crvGenOutReg.DataBind()
                crvGenOutReg.ReportSource = crReportDocument
                'crvGenOutReg.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
                'crvGenOutReg.SeparatePages = False
                usrctrlName.UsrCtrlText = hidName.Value
                usrctrlName.UsrCtrl_AcceptChanges()
                usrctrlIncharge.UsrCtrlText = hidIncharge.Value
                usrctrlIncharge.UsrCtrl_AcceptChanges()
                usrctrlItem.UsrCtrlText = hidItem.Value
                usrctrlItem.UsrCtrl_AcceptChanges()
            End If
            usrctrlItem.UsrCtrlText = hidItem.Value
            usrctrlItem.UsrCtrl_AcceptChanges()
            usrctrlName.UsrCtrlText = hidName.Value
            usrctrlName.UsrCtrl_AcceptChanges()
            usrctrlIncharge.UsrCtrlText = hidIncharge.Value
            usrctrlIncharge.UsrCtrl_AcceptChanges()
        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try
    End Sub
    Private Sub sb_FillDataSets()
        
        If Me.chkReportType.Checked Then
            alstrSQL = "RP_00134_S_GenOutsDet"
        Else
            alstrSQL = "RP_00133_S_GenOuts"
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
        strparam &= dbac.fn_concat("DCNoFrom", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.txtDCNoFrom.Text, 1)
        strparam &= dbac.fn_concat("DCNoTo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.txtDcNoTo.Text, 1)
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
        strparam &= dbac.fn_concat("Item", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.hidItem.Value, 1)

        strparam &= dbac.fn_concat("Incharge", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.hidIncharge.Value, 1)
        If (Me.cbotype.SelectedItem.Value = 0) Then
            strparam &= dbac.fn_concat("GeneralOutType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
        Else
            strparam &= dbac.fn_concat("GeneralOutType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.cbotype.SelectedItem.Value, 1)
        End If
        strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
        dsGenDelivery.Clear()

        If Me.chkReportType.Checked Then
            dbac.fn_ReportDataSet(alstrSQL, strparam, dsGenDelivery, "GenOutsDet")
            Session("DSGeneralDeliveryDet") = dsGenDelivery.Tables("GenOutsDet")
        Else
            dbac.fn_ReportDataSet(alstrSQL, strparam, dsGenDelivery, "GenOuts")
            Session("DSGeneralDelivery") = dsGenDelivery.Tables("GenOuts")
        End If
    End Sub
    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        Try
            crReportDocument.Close()
            crReportDocument.Dispose()
            Me.crvGenOutReg = Nothing
            GC.Collect()

        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            dsGenDelivery.Clear()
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
        Me.txtDcNoTo.Text = ""
        'Me.txtItem.Text = ""
        Me.hidItem.Value = ""
        Me.txtName.Text = ""
        Me.txtDateFrom.Value = ""
        Me.txtDateTo.Value = ""
        Me.cboDeliveryTo.SelectedIndex = 0
        Me.cbotype.SelectedIndex = 0
        'Me.txtIncharge.Text = ""
        Me.hidIncharge.Value = ""
        Me.hidName.Value = ""
        usrctrlName.UsrCtrlText = ""
        usrctrlName.UsrCtrlValue = ""
        usrctrlName.UsrCtrl_AcceptChanges()
        usrctrlIncharge.UsrCtrlText = ""
        usrctrlIncharge.UsrCtrlValue = ""
        usrctrlIncharge.UsrCtrl_AcceptChanges()
        chkReportType.Checked = False
        dsGenDelivery.Clear()
        Session("DSGeneralDeliveryDet") = Nothing
        Session("DSGeneralDelivery") = Nothing
        SetDefaultDate()
        If cboDeliveryTo.SelectedValue <> 4 Then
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
