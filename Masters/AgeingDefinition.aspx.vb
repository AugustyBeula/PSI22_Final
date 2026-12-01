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
Imports DevExpress.Web
Imports DevExpress.Utils
Imports DevExpress.Data.Filtering
Imports DBAccess.DBAccess
Imports DevExpress.Web.Export
Partial Class Masters_AgeingDefinition
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim dtGrid As New DataTable
    Dim ds As DataSet
    Dim bSetFocus As Boolean

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        'hid_Setfocus.Value = "0"
        Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)

        If Not IsPostBack Then

            If Not Request.QueryString("id") Is Nothing Then
                hid_TypeID.Value = Request.QueryString("id")
                ''ScriptManager1.SetFocus(txtName)
            Else
                hid_TypeID.Value = 0
            End If

            If (Session("AgeingDefinitionflag") <> Nothing And hid_TypeID.Value <> 0) Then
                hidmode.Value = Session("AgeingDefinitionflag")
            Else
                hidmode.Value = "0"
            End If
            Me.RegisterStartupScript("Load", "<script language='javascript'>fnload(1);</script>")

            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            Dim strParam As String = ""

            If (Session("AgeingDefinitionflag") <> Nothing And hid_TypeID.Value <> 0) Then
                strParam = dbac.fn_concat("FA_AgeBucketID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hid_TypeID.Value, 0)
                astrData.Add(strParam)
                astrSql.Add("USP_00004_S_AgeBucketsDetailS")
                astrtblnm.Add("AgeBuckets")

                ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)

                If (hid_TypeID.Value <> "" And ds.Tables.Count > 0) Then

                    If ds.Tables("AgeBuckets").Rows.Count > 0 Then
                        If Not IsDBNull(ds.Tables("AgeBuckets").Rows(0)("Name")) Then
                            txtName.Text = ds.Tables("AgeBuckets").Rows(0)("Name")
                        End If
                        If Not IsDBNull(ds.Tables("AgeBuckets").Rows(0)("StartPeriod")) Then
                            txtdefaultstart.Text = CType(ds.Tables("AgeBuckets").Rows(0)("StartPeriod"), Double)
                        End If

                        Dim intI As Integer

                        sb_FillAgedefinitionGrid()
                        dtGrid = CType(Session("DT_Ageing"), DataTable)

                        If Not dtGrid Is Nothing Then
                            dtGrid.Rows.Clear()
                        Else
                            Dim dtGrid As DataTable = CType(Session("DT_Ageing"), DataTable)
                            dtGrid.Rows.Clear()
                        End If

                        For intI = 0 To ds.Tables("AgeBuckets").Rows.Count - 1
                            Dim drFill As DataRow = dtGrid.NewRow
                            drFill("RowID") = Val(intI) + 1
                            'drFill("StartPeriod") = ds.Tables("AgeBuckets").Rows(intI)("Start").ToString
                            'drFill("EndPeriod") = ds.Tables("AgeBuckets").Rows(intI)("End")
                            If intI > 0 Then
                                drFill("StartPeriod") = IIf(ds.Tables("AgeBuckets").Rows(intI)("Start").ToString <> "", " > " & CType(ds.Tables("AgeBuckets").Rows(intI)("Start").ToString, Double) - 1, "")
                            Else
                                drFill("StartPeriod") = IIf(ds.Tables("AgeBuckets").Rows(intI)("Start").ToString <> "", " > " & CType(ds.Tables("AgeBuckets").Rows(intI)("Start").ToString, Double), "")
                            End If

                            If IsDBNull(ds.Tables("AgeBuckets").Rows(intI)("End")).ToString = True Then
                                drFill("EndPeriod") = ""
                            Else
                                drFill("EndPeriod") = CType(ds.Tables("AgeBuckets").Rows(intI)("End").ToString, Double)
                            End If
                            drFill("Description") = ds.Tables("AgeBuckets").Rows(intI)("Description")
                            dtGrid.Rows.Add(drFill)
                            dtGrid.AcceptChanges()
                        Next

                        Session("DT_Ageing") = dtGrid
                        gvwAgentCommission.DataSource = dtGrid
                        gvwAgentCommission.DataBind()
                    End If
                End If
            Else
                sb_formReset(sender, e)
            End If
        End If

        sb_ModuleDet()
        Dim ArSQL As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim ArTblNm As ArrayList = New ArrayList()

        If Not Page.IsPostBack Then
            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            sb_FillAgedefinitionGrid()
        End If

        If Not ds Is Nothing Then
            sb_Rights()
        End If

        Dim btnPrint As HtmlInputButton
        btnPrint = CType(AMDVC.FindControl("btnPrint"), HtmlInputButton)
        btnPrint.Style("display") = "none"

        'Dim btnPrint As HtmlInputButton, btnReport As HtmlInputButton
        'btnPrint = CType(AMDVC.FindControl("btnPrint"), HtmlInputButton)
        'btnReport = CType(AMDVC.FindControl("btnReport"), HtmlInputButton)
        'btnPrint.Style("display") = "none"
        'btnReport.Style("display") = "none"
    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.AgeingDefinitionFA
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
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

            If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
            Dim btnReport As HtmlInputButton
            btnReport = CType(AMDVC.FindControl("btnReport"), HtmlInputButton)
            btnReport.Style("display") = "none"
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Protected Sub sb_formReset(ByVal sender As Object, ByVal e As EventArgs) Handles hid_SessClear.ValueChanged
        Try
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            If Not Session("DT_Ageing") Is Nothing Then
                Session("DT_Ageing") = Nothing
                sb_FillAgedefinitionGrid()
                'Dim dtGrid As DataTable = CType(Session("DT_Ageing"), DataTable)
                'dtGrid.Rows.Clear()
                'dtGrid = Nothing
                'Dim dr As DataRow
                'dr = dtGrid.NewRow
                'dr("RowID") = 1
                'dtGrid.Rows.Add(dr)
                'dtGrid.AcceptChanges()
                'Session("DT_Ageing") = dtGrid
                'gvwAgentCommission.DataSource = dtGrid
                'gvwAgentCommission.DataBind()
                'uplGrid.Update()
                'uplAMDVC.Update()
            Else
                sb_FillAgedefinitionGrid()
            End If

            Session("AgeingDefinitionflag") = Nothing
            hidmode.Value = "0"
            sb_FocusTxt("txtName")

        Catch ex As Exception
            Throw ex
        End Try

    End Sub

    Sub sb_FocusTxt(ByVal StrctrlNm As String)
        Try
            Dim txt_Ctrl As TextBox = CType(Me.txtName, TextBox)
            Dim scr As ScriptManager = CType(Me.ScriptManager1, ScriptManager)
            scr.SetFocus(txt_Ctrl)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Private Sub sb_FillAgedefinitionGrid()
        Try
            Dim dtGrid As New DataTable
            If Session("DT_Ageing") Is Nothing Then
                dtGrid.Columns.Add("RowID", GetType(Integer))
                dtGrid.Columns.Add("StartPeriod")
                dtGrid.Columns.Add("EndPeriod")
                dtGrid.Columns.Add("Description")

                Dim dr As DataRow
                dr = dtGrid.NewRow
                dr("RowID") = 1
                dtGrid.Rows.Add(dr)
                dtGrid.AcceptChanges()
                Session("DT_Ageing") = dtGrid
                gvwAgentCommission.DataSource = dtGrid
                gvwAgentCommission.DataBind()
                uplGrid.Update()

            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub gvwAgentCommission_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvwAgentCommission.RowDataBound
        Try

            Dim txtEnd As New TextBox
            Dim txtDesc As TextBox
            Dim txtCommission As New TextBox

            Dim dt As DataTable
            If Session("DT_Ageing") Is Nothing Then
                Exit Sub
            End If
            dt = CType(Session("DT_Ageing"), DataTable)

            Dim dr() As DataRow
            UpdatePanel1.Update()

            If e.Row.RowType = DataControlRowType.DataRow Then
                dr = dt.Select("RowID = " & e.Row.Cells(0).Text)
                If dr.Length > 0 Then
                    txtEnd = CType(e.Row.FindControl("txtEndPeriod"), TextBox)
                    txtEnd.Text = fnIIsDBNull(dr(0)("EndPeriod"))
                    txtDesc = CType(e.Row.FindControl("txtDesc"), TextBox)
                    txtDesc.Text = fnIIsDBNull(dr(0)("Description"))
                End If

                ''If dr.Length > 0 Then
                ''    txtEnd = CType(e.Row.FindControl("txtEndPeriod"), TextBox)
                ''    If Trim(e.Row.Cells(1).Text) = "&nbsp;" Then
                ''        txtStart = Trim(e.Row.Cells(1).Text)
                ''    Else
                ''        txtStart = " > " & CType(Trim(e.Row.Cells(1).Text), Double)
                ''    End If
                ''    txtStart = IIf(e.Row.Cells(1).Text = "&nbsp;", "&nbsp;", " > " & CType(Trim(e.Row.Cells(1).Text), Double))
                ''    e.Row.Cells(1).Text = txtStart
                ''    txtEnd.Text = IIf(CType(fnIIsDBNull(dr(0)("EndPeriod")), Double) = 0, "", CType(fnIIsDBNull(dr(0)("EndPeriod")), Double))
                ''    txtDesc = CType(e.Row.FindControl("txtDesc"), TextBox)
                ''    txtDesc.Text = fnIIsDBNull(dr(0)("Description"))
                ''End If

                'sb_FocusTxt("txtCommission")


                ''Dim txt_Ctrl As TextBox = CType(gvwAgentCommission.FindControl(StrctrlNm), TextBox)
                ''If (txtName.Text <> "" And txtdefaultstart.Text <> "" And bSetFocus = True) Then
                ''    Dim scr As ScriptManager = CType(Me.ScriptManager1, ScriptManager)
                ''    If txtEnd.Text <> "" Then
                ''        If Not txtCommission Is Nothing Then
                ''            scr.SetFocus(txtCommission) 
                ''        End If
                ''    Else
                ''        If Not txtEnd Is Nothing Then
                ''            scr.SetFocus(txtEnd)
                ''        End If
                ''    End If
                ''End If


                If (txtName.Text <> "" And txtdefaultstart.Text <> "" And hid_Setfocus.Value = "1") Then
                    Dim scr As ScriptManager = CType(Me.ScriptManager1, ScriptManager)
                    If txtEnd.Text <> "" Then
                    Else
                        If Not txtEnd Is Nothing Then
                            scr.SetFocus(txtEnd)
                        End If
                    End If
                End If

            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Private Function fnIIsDBNull(ByVal objField As Object, Optional ByVal objReturn As Object = "") As Object
        Try
            If IsDBNull(objField) Then
                Return objReturn
            Else
                Return objField
            End If
        Catch ex As Exception
            Return objReturn
        End Try
    End Function

    Protected Sub hid_TypeVal_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hid_TypeVal.ValueChanged
        Try
            Dim dt As DataTable
            bSetFocus = True

            If Session("DT_Ageing") Is Nothing Then
                Exit Sub
            End If
            dt = CType(Session("DT_Ageing"), DataTable)

            Dim dr() As DataRow

            Dim start As String = ""
            Dim sCmmsnSlab As String = ""
            Dim sDesc As String = ""
            Dim sDefaultStartPeriod As String = ""

            sDefaultStartPeriod = txtdefaultstart.Text

            Dim txtEnd As New TextBox
            Dim txtCommission As New TextBox

            For intIndex As Integer = 0 To gvwAgentCommission.Rows.Count - 1
                dr = dt.Select("RowID =" & gvwAgentCommission.Rows(intIndex).Cells(0).Text)
                sDefaultStartPeriod = txtdefaultstart.Text
                If dr.Length > 0 Then

                    'Dim txtEnd As TextBox = CType(gvwAgentCommission.Rows(intIndex).Cells(2).FindControl("txtEndPeriod"), TextBox)
                    'Dim txtCommission As TextBox = CType(gvwAgentCommission.Rows(intIndex).Cells(3).FindControl("txtCommission"), TextBox)

                    txtEnd = CType(gvwAgentCommission.Rows(intIndex).Cells(2).FindControl("txtEndPeriod"), TextBox)
                    Dim txtDesc As TextBox = CType(gvwAgentCommission.Rows(intIndex).Cells(3).FindControl("txtDesc"), TextBox)

                    dr(0)("EndPeriod") = txtEnd.Text
                    If intIndex > 0 Then
                        txtDesc = CType(gvwAgentCommission.Rows(intIndex - 1).Cells(1).FindControl("txtEndPeriod"), TextBox)
                        sDesc = txtDesc.Text
                    Else
                        sDesc = sDefaultStartPeriod
                    End If


                    start = IIf(txtEnd.Text = "", "", " > " & txtEnd.Text)

                    dr(0)("Description") = IIf(txtEnd.Text = "", " > " & sDesc, sDesc & " - " & txtEnd.Text)
                    If sDesc <> "0" Then
                        dr(0)("Description") = IIf(txtEnd.Text = "", " > " & sDesc, Convert.ToInt32(sDesc) + 1 & " - " & txtEnd.Text)

                    End If
                    If sDesc <> "" Then
                        If intIndex > 0 Then
                            dr(0)("StartPeriod") = " > " & sDesc
                        Else
                            dr(0)("StartPeriod") = " > " & sDesc
                        End If

                    Else
                        dr(0)("StartPeriod") = sDefaultStartPeriod
                    End If

                End If
            Next

            Dim dv As DataView = dt.DefaultView
            dv.Sort = "RowID DESC"

            If dv.Count > 0 And start <> "" Then
                Dim intRowID As Integer = 1
                intRowID = Val(dv(0)("RowID")) + 1
                dv.Sort = "RowID ASC"
                Dim drNewRow As DataRow
                drNewRow = dt.NewRow
                drNewRow("RowID") = intRowID
                drNewRow("StartPeriod") = start
                dt.Rows.Add(drNewRow)

            Else
                dv.Sort = "RowID ASC"
            End If

            dt.AcceptChanges()
            Session("DT_Ageing") = dt

            gvwAgentCommission.DataSource = dt
            gvwAgentCommission.DataBind()
            uplGrid.Update()
            hid_Setfocus.Value = "0"
            bSetFocus = False
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub gvwAgentCommission_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvwAgentCommission.RowDeleting
        Dim RowID As Integer = e.RowIndex
        Dim dt As New DataTable
        Dim dr As DataRow
        Try
            If Not Session("DT_Ageing") Is Nothing Then
                dt = CType(Session("DT_Ageing"), DataTable)
            Else
                Exit Sub
            End If

            If Not dt Is Nothing Then

                Dim RowToDelete As DataRow = dt.Rows(RowID)
                dt.Rows().Remove(RowToDelete)

                Dim dv As DataView = dt.DefaultView
                dv.Sort = "RowID ASC"
                dt.AcceptChanges()

                If dt.Rows.Count < 1 Then
                    dr = dt.NewRow
                    dr("RowID") = 1
                    dt.Rows.Add(dr)
                    dt.AcceptChanges()
                End If

                Session("DT_Ageing") = dt
                gvwAgentCommission.DataSource = dt
                gvwAgentCommission.DataBind()
                uplGrid.Update()
                hid_TypeVal_ValueChanged(sender, e)

            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub txtdefaultstart_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtdefaultstart.TextChanged
        hid_TypeVal_ValueChanged(sender, e)
    End Sub

    Protected Sub hidPostbackSave_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidPostbackSave.ValueChanged
        Dim dt As New DataTable

        dt.Columns.Add("StartPeriod")
        dt.Columns.Add("EndPeriod")
        dt.Columns.Add("Description")
        dt.AcceptChanges()

        If gvwAgentCommission.Rows.Count > 0 Then
            For intI As Integer = 0 To gvwAgentCommission.Rows.Count - 1
                Dim drFill As DataRow = dt.NewRow
                Dim txtEnd As TextBox = CType(gvwAgentCommission.Rows(intI).Cells(2).FindControl("txtEndPeriod"), TextBox)
                Dim txtDesc As TextBox = CType(gvwAgentCommission.Rows(intI).Cells(3).FindControl("txtDesc"), TextBox)
                Dim sEnd As String = txtEnd.Text
                Dim sDesc As String = txtDesc.Text

                'drFill("StartPeriod") = gvwAgentCommission.Rows(intI).Cells(1).Text.Trim.Substring(5)
                drFill("StartPeriod") = IIf(gvwAgentCommission.Rows(intI).Cells(1).Text.Trim.Substring(5) = "", "", gvwAgentCommission.Rows(intI).Cells(1).Text.Trim.Substring(5))
                drFill("EndPeriod") = sEnd
                drFill("Description") = sDesc

                dt.Rows.Add(drFill)
                dt.AcceptChanges()
            Next
            Session("DT_Ageing") = dt
        End If

    End Sub

End Class
