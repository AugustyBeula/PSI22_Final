Imports System
Imports System.Data
Imports System.Configuration
Imports System.Collections
Imports System.Web
Imports System.Web.Security
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.Web.UI.WebControls.WebParts
Imports System.Web.UI.HtmlControls
Imports System.Xml


Partial Class Maintenance_TN_Executives_Target
    Inherits System.Web.UI.Page
    Dim modRights As New ModuleRights
    Dim dtExecutiveTargetItem As New DataTable
    Dim dbac As New DBAccess.DBAccess
    Dim ds As New DataSet
    Dim strparam As String = ""

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            Session("sessionquery") = "year=" & Session("Finyear")
            sb_ModuleDet()

            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)

            If (Session("ExeTargetFlag") <> Nothing And Request.QueryString("id") <> 0) Then
                hidmode.Value = Session("ExeTargetFlag")
                hid_ExecutiveID.Value = Request.QueryString("id")
                hid_FinYear.Value = Session("Finyear")
            Else
                hidmode.Value = "0"
                hid_ExecutiveID.Value = 0
                hid_FinYear.Value = Session("Finyear")
            End If

            If Not Page.IsPostBack Then
                Dim ArSQL As ArrayList = New ArrayList()
                Dim ArParam As ArrayList = New ArrayList()
                Dim ArTblNm As ArrayList = New ArrayList()
                Me.ClientScript.RegisterStartupScript(Me.GetType, "Load", "<script language='javascript'>fnload(1);</script>")
                If hid_ExecutiveID.Value = 0 Then
                    hid_TargetID.Value = 0
                Else
                    strparam = dbac.fn_concat("ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_ExecutiveID.Value, 1)
                    strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("Finyear"), 0)

                    ArSQL.Add("USP_20105_S_ExeTargets1")
                    ArParam.Add(strparam)
                    ArTblNm.Add("ExeTargets1")

                    ArSQL.Add("USP_20106_S_ExeTargets2")
                    ArParam.Add(strparam)
                    ArTblNm.Add("ExeTargets2")
                End If

                modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
                modRights.sb_aDefaultvalues(ArSQL, ArTblNm, ArParam, dbac.ModuleId)

                ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
                If Not ds Is Nothing Then
                    sb_Rights()
                    sb_LoadGrid()
                    sb_LoadDropDown()
                    If Not Session("ExeTargetFlag") Is Nothing And Request.QueryString("id") <> 0 Then
                        If ds.Tables("ExeTargets1").Rows.Count > 0 Then
                            usrctrlExecutive.UsrCtrlEnabled = False
                            usrctrlExecutive.UsrCtrl_AcceptChanges()
                            UplExeName.Update()

                            If Not IsDBNull(ds.Tables("ExeTargets1").Rows(0)("ExecutiveName")) Then
                                usrctrlExecutive.UsrCtrlText = ds.Tables("ExeTargets1").Rows(0)("ExecutiveName")
                                usrctrlExecutive.UsrCtrl_AcceptChanges()
                                UplExeName.Update()
                            End If
                            If Not IsDBNull(ds.Tables("ExeTargets1").Rows(0)("ExecutiveID")) Then
                                usrctrlExecutive.UsrCtrlValue = ds.Tables("ExeTargets1").Rows(0)("ExecutiveID")
                                usrctrlExecutive.UsrCtrl_AcceptChanges()
                                UplExeName.Update()
                            End If
                            If Not IsDBNull(ds.Tables("ExeTargets1").Rows(0)("TargetID")) Then
                                hid_TargetID.Value = ds.Tables("ExeTargets1").Rows(0)("TargetID")
                            End If
                        End If
                        If ds.Tables("ExeTargets2").Rows.Count > 0 Then
                            gvwExecutivesTarget.DataSource = ds.Tables("ExeTargets2")
                            gvwExecutivesTarget.DataBind()
                            Dim inti = 0
                            For inti = 0 To gvwExecutivesTarget.Rows.Count - 1
                                Dim txtTarget As TextBox = CType(gvwExecutivesTarget.Rows(inti).FindControl("txtTarget"), TextBox)
                                If Not IsDBNull(ds.Tables("ExeTargets2").Rows(inti)("Target")) Then
                                    txtTarget.Text = ds.Tables("ExeTargets2").Rows(inti)("Target")
                                Else
                                    txtTarget.Text = ""
                                End If
                            Next
                            UplgvwExeTarget.Update()
                        End If
                    End If
                End If
            End If
            Dim btnPrint As HtmlInputButton = CType(AMDVC.FindControl("btnPrint"), HtmlInputButton)
            btnPrint.Style.Add("display", "none")
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.EXECUTIVE_TARGET
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub

    Private Sub sb_LoadGrid()
        Try
            Dim dsMonthList As New Data.DataSet
            Dim intcount = 0
            dsMonthList = dbac.fn_sp_DataSet("USP_20101_S_MonthList", strparam)
            If Not dsMonthList Is Nothing Then
                gvwExecutivesTarget.DataSource = dsMonthList.Tables(0)
                gvwExecutivesTarget.DataBind()

                For intcount = 0 To gvwExecutivesTarget.Rows.Count - 1
                    Dim txtTarget As TextBox = CType(gvwExecutivesTarget.Rows(intcount).FindControl("txtTarget"), TextBox)
                    If Not IsDBNull(dsMonthList.Tables(0).Rows(intcount)("Target")) Then
                        txtTarget.Text = dsMonthList.Tables(0).Rows(intcount)("Target")
                    Else
                        txtTarget.Text = ""
                    End If

                Next
                UplgvwExeTarget.Update()
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Private Sub sb_LoadDropDown()
        Try
            Dim dsDropDown As New DataSet
            strparam = dbac.fn_concat("CompanyId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("companyid"), 0)
            dsDropDown = dbac.fn_sp_DataSet("USP_20102_S_FinYears", strparam)
            If Not ds Is Nothing Then
                dbac.sb_SelectInAssign_SI(cboFinYear, "FYear", "Year", dsDropDown.Tables(0))
                cboFinYear.SelectedValue = Session("Finyear")
                cboFinYear.Enabled = False
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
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

            Dim HidRights As HiddenField = CType(AMDVC.FindControl("hid_Rights"), HiddenField)
            HidRights.Value = dbac.fn_Get2DTString(ds.Tables("ModulesUserRights"), ds.Tables("ModulesUserRights1"), ds.Tables("ModulesUserRights2"), Session("isSupervisor"))
            Dim strRights As String = HidRights.Value
            Dim arRights = strRights.Split("_")
            Dim strDateRights As String = arRights(ConfigurationManager.AppSettings("dtRightsIndex"))


            If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Sub sb_ExectiveDetails(ByVal sender As Object, ByVal e As EventArgs) Handles hid_ExeDetails.ValueChanged
        Try
            Dim strData As String = ""
            Dim dsExeDetails As New DataSet
            Dim dtClear As New DataTable
            Dim intcount = 0
            strData = dbac.fn_concat("ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidId.Value, 1)
            strData += dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("Finyear"), 0)
            dsExeDetails = dbac.fn_sp_DataSet("USP_20106_S_ExeTargets2", strData)
            If Not dsExeDetails Is Nothing Then
                If dsExeDetails.Tables(0).Rows.Count > 0 Then
                    dtClear.Rows.Clear()
                    gvwExecutivesTarget.DataSource = dtClear
                    gvwExecutivesTarget.DataBind()
                    gvwExecutivesTarget.DataSource = dsExeDetails.Tables(0)
                    gvwExecutivesTarget.DataBind()
                    UplgvwExeTarget.Update()
                    For intcount = 0 To gvwExecutivesTarget.Rows.Count - 1
                        Dim txtTarget As TextBox = CType(gvwExecutivesTarget.Rows(intcount).FindControl("txtTarget"), TextBox)
                        If Not IsDBNull(dsExeDetails.Tables(0).Rows(intcount)("Target")) Then
                            txtTarget.Text = dsExeDetails.Tables(0).Rows(intcount)("Target")
                        Else
                            txtTarget.Text = ""
                        End If

                    Next
                Else
                    sb_LoadGrid()
                End If
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Sub sb_clear(ByVal sender As Object, ByVal e As EventArgs) Handles hid_Clear.ValueChanged
        Try
            usrctrlExecutive.UsrCtrlEnabled = True
            usrctrlExecutive.UsrCtrl_AcceptChanges()
            UplExeName.Update()

            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            hidmode.Value = "0"
            Session("ExeTargetFlag") = Nothing
            sb_LoadGrid()
            UpdatePanelCtrl.Update()
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

End Class
