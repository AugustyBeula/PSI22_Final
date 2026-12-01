Imports System.Data
Imports DevExpress.Web
Imports DevExpress.Data.Filtering
Imports DevExpress.XtraPrinting
Imports DevExpress.Utils
Imports DevExpress.Web.Export
Partial Class Reports_RP_MechanicPerformanceReport
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim ds As New DataSet
    Dim dsMP As New DataSet
    Dim dsMPD As New DataSet
    Dim modRights As New ModuleRights
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If

            sb_moduleDet()

            Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDtFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDtFrom',ifFormat:'dd-M-y',button:'btnDtFrom',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDtTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDtTo',ifFormat:'dd-M-y',button:'btnDtTo',singleClick:false});</SCRIPT>")

            Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtInvDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtInvDateFrom',ifFormat:'dd-M-y',button:'btnInvDtFrom',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtInvDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtInvDateTo',ifFormat:'dd-M-y',button:'btnInvDtTo',singleClick:false});</SCRIPT>")

            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()
            Dim strparam As String = ""

            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

            sb_Rights()

            If Not IsPostBack Then
                'If Not Session("FinYear") Is Nothing Then
                '    hidFinStartDate.Value = Format(DateSerial(Session("FinYear"), 4, 1), "dd-MMM-yyyy")
                '    hidFinEndDate.Value = Format(DateSerial(Session("FinYear") + 1, 3, 31), "dd-MMM-yyyy")
                '    txtDtFrom.Value = Format(DateSerial(Session("FinYear"), 4, 1), "dd-MMM-yyyy")
                'End If
                hidCurrDt.Value = dbac.fn_LocalDt(Session("offset"))
                'setDefaultDate()
                sb_filldataset()
                sb_loadBranch()
                gvwMechanicPerformanceReportMaster.Visible = False
            Else
                sb_loadreport()
            End If

            usrctrlMechanic.UsrCtrlText = hidMechanicName.Value
            usrctrlMechanic.UsrCtrlValue = hidMechanic.Value
            usrctrlMechanic.UsrCtrl_AcceptChanges()

        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Private Sub sb_filldataset()
        Try

            Dim strparam As String = ""
            'strparam = dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
            'If (Session("BranchID") <> "") Then
            'If (ddBranch.SelectedValue <> "-1") Then
            strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddBranch.SelectedValue, 1)
            'Else
            '    strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID1"), 1)
            'End If
            strparam &= dbac.fn_concat("Mehchanic", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidMechanic.Value, 1)
            strparam &= dbac.fn_concat("FromDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, txtDtFrom.Value, 1)
            strparam &= dbac.fn_concat("ToDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, txtDtTo.Value, 1)
            strparam &= dbac.fn_concat("INVFromDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, txtInvDateFrom.value, 1)
            strparam &= dbac.fn_concat("INVToDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, txtInvDateTo.Value, 0)
            dsMP = dbac.fn_sp_DataSetTblNm("RP_10451_S_MechanicPerformanceMasterReport", strparam, "MechanicPerformance")

            If Not dsMP Is Nothing Then
                Session("DS_MP") = dsMP
            End If

            If Not IsPostBack Then
                Session("BranchID1") = Session("BranchID")
            End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Private Sub sb_loadreport()
        Try
            If Not Session("DS_MP") Is Nothing Then
                dsMP = CType(Session("DS_MP"), DataSet)
            End If
            If Not ds Is Nothing Then
                gvwMechanicPerformanceReportMaster.DataSource = dsMP.Tables("MechanicPerformance")
                gvwMechanicPerformanceReportMaster.DataBind()
            Else
                gvwMechanicPerformanceReportMaster.DataSource = Nothing
                gvwMechanicPerformanceReportMaster.DataBind()
            End If

        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub gvwMechanicPerformanceReport_BeforePerformDataSelect(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim gvwMP As ASPxGridView
            gvwMP = CType(sender, ASPxGridView)
            If Not gvwMP.DataSource Is Nothing Then Exit Sub
            sb_fillDetaildataset(gvwMP.GetMasterRowKeyValue)
            If dsMPD.Tables("MechanicPerformancedetail").Rows.Count > 0 Then
                gvwMP.DataSource = dsMPD.Tables("MechanicPerformancedetail")
            End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnExport_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnExport.Click
        Try
            Dim ps As New PrintingSystemBase
            Dim link As New GridViewLink(gweMachanicPerformanceReport)
            ps = link.CreatePS()
            ps.PageSettings.Landscape = True
            Dim stream As New System.IO.MemoryStream()
            ps.ExportToPdf(stream)
            WriteToResponse("export", True, "pdf", stream)
            stream.Close()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try

    End Sub
    Protected Sub WriteToResponse(ByVal fileName As String, ByVal saveAsFile As Boolean, ByVal fileFormat As String, ByVal stream As System.IO.MemoryStream)
        Try
            If Page Is Nothing OrElse Page.Response Is Nothing Then
                Return
            End If
            Dim disposition As String
            If saveAsFile Then
                disposition = "attachment"
            Else
                disposition = "inline"
            End If
            Page.Response.Clear()
            Page.Response.Buffer = False
            Page.Response.AppendHeader("Content-Type", String.Format("application/{0}", fileFormat))
            Page.Response.AppendHeader("Content-Transfer-Encoding", "binary")
            Page.Response.AppendHeader("Content-Disposition", String.Format("{0}; filename={1}.{2}", disposition, fileName, fileFormat))
            Page.Response.BinaryWrite(stream.GetBuffer())
            Page.Response.End()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
      
    End Sub
    Private Sub sb_moduleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.RP_MECHANICPERFORMANCE
        Dim strPath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strPath.Substring(strPath.LastIndexOf("/") + 1)
    End Sub
    Sub sb_Rights()
        Try
            If (ds.Tables("ModulesUserRights").Rows.Count > 0) Then
                dbac.ModuleName = ds.Tables("ModulesUserRights").Rows(0)("Name")
                Me.Title = ds.Tables("ModulesUserRights").Rows(0)("PageTitle")
            End If
            If (Session("isSupervisor") = False) Then
                If (ds.Tables("ModulesUserRights1").Rows.Count = 0 And ds.Tables("ModulesUserRights2").Rows.Count = 0) Then
                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                End If
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Private Sub sb_loadBranch()
        Try
            Dim dsBR As New DataSet
            Dim strparam As String = ""
            dsBR = dbac.fn_sp_DataSetTblNm("USP_S_10006_BranchList", strparam, "Branch")
            If Not dsBR Is Nothing Then
                dbac.sb_SelectInAssign(ddBranch, "BranchName", "BranchID", dsBR.Tables("Branch"))
                If Not Session("BranchId") Is Nothing Then
                    Dim strval As String = Session("BranchId")
                    dbac.sb_SelectInList(ddBranch, strval)
                End If
                'dbac.sb_SelectInList(ddBranch, "-1")
            End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            usrctrlMechanic.UsrCtrlText = hidMechanicName.Value
            usrctrlMechanic.UsrCtrlValue = hidMechanic.Value
            usrctrlMechanic.UsrCtrl_AcceptChanges()
            gvwMechanicPerformanceReportMaster.Visible = True
            'setParamValue()
            sb_filldataset()
            sb_loadreport()
            'sb_fillDetaildataset()
            'UPDPanel.Update()

            For Each column As GridViewColumn In gvwMechanicPerformanceReportMaster.Columns
                Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
                If col IsNot Nothing Then
                    For inti As Integer = 0 To gvwMechanicPerformanceReportMaster.VisibleRowCount - 1
                        Dim value As Object = gvwMechanicPerformanceReportMaster.GetRowValues(inti, col.FieldName)
                        If value IsNot Nothing Then
                            If Not TypeOf value Is DBNull Then
                                If TypeOf value Is String Then
                                    col.Settings.AutoFilterCondition = AutoFilterCondition.Contains
                                    Exit For
                                Else
                                    Exit For
                                End If
                            End If
                        Else
                            Exit For
                        End If
                    Next
                End If
            Next

        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Try
            If Not Session("BranchID1") Is Nothing Then
                Dim strval1 As String
                strval1 = Session("BranchID1")
                dbac.sb_SelectInList(ddBranch, strval1)
            End If
            usrctrlMechanic.UsrCtrlText = ""
            usrctrlMechanic.UsrCtrlValue = ""
            hidMechanicName.Value = ""
            hidMechanic.Value = ""
            usrctrlMechanic.UsrCtrl_AcceptChanges()
            txtDtFrom.Value = ""
            txtDtTo.Value = ""
            txtInvDateFrom.value = ""
            txtInvDateTo.Value = ""
            dsMP.Clear()
            dsMPD.Clear()
            Session("DS_MP") = Nothing
            Session("DS_MPD") = Nothing
            gvwMechanicPerformanceReportMaster.Visible = False
            'setParamValue()
            'sb_filldataset()
            'sb_loadreport()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub ddBranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddBranch.SelectedIndexChanged
        Try
            Session("ddBranch") = ddBranch.SelectedItem.Value
            Session("BranchID") = Session("ddBranch")
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    'Private Sub setDefaultDate()
    '    Try
    '        Dim dtTodayDate As Date
    '        dtTodayDate = dbac.fn_LocalDt(Session("offset"))

    '        If dtTodayDate >= hidFinStartDate.Value And dtTodayDate <= hidFinEndDate.Value Then
    '            txtDtTo.Value = Format(dtTodayDate, "dd-MMM-yyyy")
    '            hidDefaultEndDate.Value = Format(dtTodayDate, "dd-MMM-yyyy")
    '        Else
    '            txtDtFrom.Value = hidFinEndDate.Value
    '            hidDefaultEndDate.Value = hidFinEndDate.Value
    '        End If
    '    Catch ex As Exception
    '        lblErrMsg.Text = ex.Message
    '    End Try
    'End Sub

    'Protected Sub gvwMechanicPerformanceReportMaster_CustomColumnDisplayText(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewColumnDisplayTextEventArgs) Handles gvwMechanicPerformanceReportMaster.CustomColumnDisplayText
    '    Try
    '        If e.Column.Caption = "S.No" Then
    '            e.DisplayText = e.VisibleRowIndex.ToString() + 1
    '        End If
    '    Catch ex As Exception
    '        lblErrMsg.Text = ex.Message
    '    End Try
    'End Sub
    Private Sub sb_fillDetaildataset(ByVal strMehanicID As Integer)
        Try
            Dim strparam As String = ""

            strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddBranch.SelectedValue, 1)
            strparam &= dbac.fn_concat("Mehchanic", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strMehanicID, 1)
            strparam &= dbac.fn_concat("FromDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, txtDtFrom.Value, 1)
            strparam &= dbac.fn_concat("ToDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, txtDtTo.Value, 1)
            strparam &= dbac.fn_concat("INVFromDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, txtInvDateFrom.Value, 1)
            strparam &= dbac.fn_concat("INVToDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, txtInvDateTo.Value, 0)
            dsMPD = dbac.fn_sp_DataSetTblNm("RP_10449_S_MechanicPerformanceReport", strparam, "MechanicPerformancedetail")

            If Not dsMP Is Nothing Then
                Session("DS_MPD") = dsMPD
            End If

        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

End Class
