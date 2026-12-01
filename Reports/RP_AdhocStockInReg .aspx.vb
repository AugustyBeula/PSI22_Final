Imports System.Data.SqlClient
Imports System.Data
Imports CrystalDecisions.CrystalReports.Engine


Partial Class Reports_AdhocStockInReg_
    Inherits System.Web.UI.Page
    Dim crReportDocument As New ReportDocument()
    Dim ds As New System.Data.DataSet
    Dim dsAdhocStockInReg As New DSAdhocStockInMaster
    Dim dsAdhocStockInRegDet As New DSAdhocStockInReg
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim dsUR As New DataSet
    Dim strparam As String
    Dim alstrSQL As String
    Dim alstrSQLMaster As String
    Dim strdatime As String
    Dim rpASIInwNo As String
    Dim rpASInDate As String
    Dim rpReceivedfrom As String
    Dim rpType As String
    Dim rpIncharge As String
    Dim rpStockPoint As String
    Dim rpName As String
    Dim rpItem As String
    Dim rpPartNo As String
    Dim strASICurdate As String
    Dim rpCurDate As String
    Dim strfinyear As String
    Dim stradhocstkoutno As String

    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If Not IsPostBack Then
            'Fresh open of the page - drop any report left in Session from an earlier visit
            If Session("ADSI_Report") IsNot Nothing Then
                CType(Session("ADSI_Report"), ReportDocument).Close()
                CType(Session("ADSI_Report"), ReportDocument).Dispose()
            End If
            Session("ADSI_Report") = Nothing
        ElseIf Session("ADSI_Report") IsNot Nothing Then
            'Re-attach the same report kept in Session so the viewer keeps its current page while paging
            crvAdhocStockInReg.ReportSource = Session("ADSI_Report")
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
        Me.btnSearch.Attributes.Add("OnClick", "return fnFromToDateCompare();")
        Me.lblErrMsg.Text = ""
        If Not Page.IsPostBack Then
            sb_ModuleDet()
            sb_Rights()

            hidPartNumber.Value = ""
            hiditem.Value = ""
            hidItemId.Value = ""
            db_loaddropdown()
            'sb_SetParamValues()
            strASICurdate = strdatime
            rpCurDate = "Ad-hoc StockIn Date: " & CStr(Format(CDate(strASICurdate), "dd-MMM-yyyy")) & ", " & WeekdayName(CDate(strASICurdate).DayOfWeek + 1)
            'sb_FillDataSets()
            'sb_LoadReport()

            crvAdhocStockInReg.ReportSource = Nothing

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
            pnladhocstkoutNo.Style.Add("display", "table-cell")
            upnladhocstkoutNo.Update()
        Else
            pnladhocstkoutNo.Style.Add("display", "none")
            upnladhocstkoutNo.Update()
        End If
        Me.ClientScript.RegisterStartupScript(Me.GetType, "usrctrlDiable", "<script language='javascript'>fnAdHocchkDetail(1);</script>")

    End Sub
    'Govind
#Region "Rights"
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.ADHOCSTOCKIN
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

    Private Sub sb_LoadReport()
        Try
            Dim ReportFileNameMain As String
            Dim ReportFileNameMainMaster As String
            crReportDocument = New ReportDocument

            If Me.chkReportType.Checked Then
                ReportFileNameMainMaster = Server.MapPath(".") & "\AdhocStockInReg.rpt"
                crReportDocument.Load(ReportFileNameMainMaster)
                crReportDocument.SetDataSource(Session("dsAdhocStockInRegDet"))
                crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
                SetParamValue("ReportDateTime", strdatime)
                crReportDocument.SetParameterValue("rpASICurDate", rpCurDate)
                crReportDocument.SetParameterValue("rpASIInwNo", rpASIInwNo)
                crReportDocument.SetParameterValue("rpReceivedfrom", rpReceivedfrom)
                crReportDocument.SetParameterValue("rpType", rpType)
                crReportDocument.SetParameterValue("rpIncharge", rpIncharge)
                crReportDocument.SetParameterValue("rpItem", rpItem)
                crReportDocument.SetParameterValue("rpStockPoint", rpStockPoint)
                crReportDocument.SetParameterValue("rpName", rpName)
                crReportDocument.SetParameterValue("rpPartNo", rpPartNo)
                crReportDocument.SetParameterValue("stkoutNo", stradhocstkoutno)
                crvAdhocStockInReg.DataBind()
                crvAdhocStockInReg.ReportSource = crReportDocument
                'crvAdhocStockInReg.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
                'crvAdhocStockInReg.SeparatePages = False
            Else
                ReportFileNameMain = Server.MapPath(".") & "\AdhocStockInRegMaster.rpt"
                crReportDocument.Load(ReportFileNameMain)
                crReportDocument.SetDataSource(Session("dsAdhocStockInReg"))
                crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
                SetParamValue("ReportDateTime", strdatime)
                crReportDocument.SetParameterValue("rpASICurDate", rpCurDate)
                crReportDocument.SetParameterValue("rpASIInwNo", rpASIInwNo)
                crReportDocument.SetParameterValue("rpReceivedfrom", rpReceivedfrom)
                crReportDocument.SetParameterValue("rpType", rpType)
                crReportDocument.SetParameterValue("rpIncharge", rpIncharge)
                crReportDocument.SetParameterValue("rpItem", rpItem)
                crReportDocument.SetParameterValue("rpStockPoint", rpStockPoint)
                crReportDocument.SetParameterValue("rpName", rpName)
                crReportDocument.SetParameterValue("rpPartNo", rpPartNo)
                crReportDocument.SetParameterValue("stkoutNo", stradhocstkoutno)
                crvAdhocStockInReg.DataBind()
                crvAdhocStockInReg.ReportSource = crReportDocument
                'crvAdhocStockInReg.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
                'crvAdhocStockInReg.SeparatePages = False
            End If
            'Keep this report in Session for paging; close the previous one first
            If Session("ADSI_Report") IsNot Nothing AndAlso Not Session("ADSI_Report") Is crReportDocument Then
                CType(Session("ADSI_Report"), ReportDocument).Close()
                CType(Session("ADSI_Report"), ReportDocument).Dispose()
            End If
            Session("ADSI_Report") = crReportDocument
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
            rpASIInwNo = "Inward No: " & Me.txtInwNoFrom.Text & " to " & Me.txtInwNoTo.Text
        ElseIf IsNumeric(Me.txtInwNoFrom.Text) Then
            rpASIInwNo = "Inward No: From " & Me.txtInwNoFrom.Text
        ElseIf IsNumeric(Me.txtInwNoTo.Text) Then
            rpASIInwNo = "Inward No: upto " & Me.txtInwNoTo.Text
        Else
            rpASIInwNo = ""
        End If
        If txtItem.Text.Trim.Length > 0 Then
            rpItem = "Item: " & txtItem.Text.Trim & "*"
        Else
            rpItem = ""
        End If

        If Me.txtName.Text.Trim.Length > 0 Then
            rpName = "Name: " & Me.txtName.Text.Trim & "*"
        ElseIf Me.hidName.Value.Trim.Length > 0 Then
            rpName = "Name:" & Me.hidName.Value.Trim & "*"
        Else
            rpName = ""
        End If
        If cboReceivedFrom.SelectedIndex = -1 Then
            rpReceivedfrom = ""
        Else

            rpReceivedfrom = "ReceivedFrom: " & cboReceivedFrom.SelectedItem.Text & "*"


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
        If Me.cboStockPoint.SelectedIndex = 0 Then
            rpStockPoint = ""
        Else
            rpStockPoint = "StockPoint: " & Me.cboStockPoint.SelectedItem.Text & "*"


        End If
        If IsDate(Me.txtDateFrom.Value) Then
            strASICurdate = Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")
        Else
            'rpCurDate = ""
            strASICurdate = ""
        End If

        If hidPartNumber.Value.Trim.Length > 0 Then
            rpPartNo = "Part Number: " & hidPartNumber.Value.Trim & "*"
        Else
            rpPartNo = ""
        End If

        If txtadhocstkoutno.Text.Trim.Length > 0 Then
            stradhocstkoutno = "Ad-hoc Stock out No: " & txtadhocstkoutno.Text.Trim
        Else
            stradhocstkoutno = ""
        End If
    End Sub

    Protected Sub Page_PreInit(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.PreInit

    End Sub
    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        Try
            'Report is kept in Session("ADSI_Report") for paging - do not dispose it here
            'crReportDocument.Close()
            'crReportDocument.Dispose()
            Me.crvAdhocStockInReg = Nothing
            GC.Collect()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try

    End Sub
    Private Sub sb_FillDataSets()
        If Me.chkReportType.Checked Then
            alstrSQL = "RP_00124_S_AdhocStockInDet"
        Else
            alstrSQL = "RP_00122_S_AdhocStockIns"
        End If



        strparam = ""
        strparam = dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strfinyear, 1)
        If IsDate(strASICurdate) Then
            strparam &= dbac.fn_concat("DateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, CDate(strASICurdate), 1)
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


        If cbotype.SelectedValue = 1 Then
            strparam &= dbac.fn_concat("AdhocstkoutNo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, txtadhocstkoutno.Text, 0)
        Else
            strparam &= dbac.fn_concat("AdhocstkoutNo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 0)
        End If



        dsAdhocStockInReg.Clear()
        dsAdhocStockInRegDet.Clear()
        If Me.chkReportType.Checked Then
            dbac.fn_ReportDataSet(alstrSQL, strparam, dsAdhocStockInRegDet, "AdhocStockInReg")
            Session("dsAdhocStockInRegDet") = dsAdhocStockInRegDet
        Else
            dbac.fn_ReportDataSet(alstrSQL, strparam, dsAdhocStockInReg, "AdhocStockInMaster")
            Session("dsAdhocStockInReg") = dsAdhocStockInReg
        End If


    End Sub
    Private Sub db_loaddropdown()
        Try
            Dim ds As DataSet
            Dim stringparam = ""
            stringparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
            'ds = dbac.fn_sp_DataSet("RP_00123_S_StockPoint", stringparam)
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
            dsAdhocStockInReg.Clear()
            dsAdhocStockInRegDet.Clear()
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
        Me.txtInwNoTo.Text = ""
        Me.txtInwNoFrom.Text = ""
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
        Me.cboReceivedFrom.SelectedIndex = 0
        Me.cbotype.SelectedIndex = 0
        If cbotype.SelectedValue = 1 Then
            pnladhocstkoutNo.Style.Add("display", "table-cell")
            upnladhocstkoutNo.Update()
        Else
            txtadhocstkoutno.Text = ""
            pnladhocstkoutNo.Style.Add("display", "none")
            upnladhocstkoutNo.Update()
        End If
        dsAdhocStockInReg.Clear()
        dsAdhocStockInRegDet.Clear()
        Session("dsAdhocStockInRegDet") = Nothing
        Session("dsAdhocStockInReg") = Nothing
        If cboReceivedFrom.SelectedValue <> 4 Then
            usrctrlName.UsrCtrlVisibility = True
            usrctrlName.UsrCtrl_AcceptChanges()
            txtName.Style.Add("display", "none")
        Else
            usrctrlName.UsrCtrlVisibility = False
            usrctrlName.UsrCtrl_AcceptChanges()
            txtName.Style.Add("display", "table-cell")
        End If
        Session("ADSI_Report") = Nothing
        crvAdhocStockInReg.ReportSource = Nothing
        'Me.sb_SetParamValues()
        'sb_FillDataSets()
        'sb_LoadReport()
    End Sub
End Class
