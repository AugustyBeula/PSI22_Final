Imports System.Data
Imports System.Data.SqlClient
Imports CrystalDecisions.CrystalReports.Engine
Partial Class Reports_RP_DDLReg
    Inherits System.Web.UI.Page
    Dim crReportDocument As New ReportDocument()
    Dim ds As New System.Data.DataSet
    Dim DSDDL As New DSDDLReg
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
    Dim ArSQL As New ArrayList
    Dim ArParam As New ArrayList
    Dim ArTblNm As New ArrayList
    Dim strPGroup As String
    Dim strPName As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        strdatime = dbac.fn_LocalDt(Session("offset"))
        strfinyear = Session("Finyear")
        Me.RegisterStartupScript("test", "<script language='javascript'>RequestHandlerload();</script>")
        Me.btnSearch.Attributes.Add("OnClick", "return fnvalidate();")
        Me.btnClear.Attributes.Add("OnClick", "return fnclear();")
        Me.lblErrMsg.Text = ""
        strdatime = dbac.fn_LocalDt(Session("offset"))
   
        If Not Page.IsPostBack Then
            sb_ModuleDet()
            sb_Rights()

            hid_valueruturn.Value = 0
            Dim strparam As String = ""
            ArSQL.Add("RP_00145_S_PropertyGroup ")
            ArParam.Add(strparam)
            ArTblNm.Add("PGroup")
            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            If ds.Tables("PGroup").Rows.Count > 0 Then
                dbac.sb_SelectInAssign_SI(cboPGroup, "PropertyGroup", "PropertyGroup", ds.Tables("PGroup"))
                If Me.cboPGroup.SelectedIndex <> 0 And ds.Tables("PGroup").Rows.Count = 1 Then
                    cboPGroupselect(sender, e)

                End If
            End If
        End If
        If Page.IsPostBack Then
            If hid_valueruturn.Value = 1 Then
                Me.sb_SetParamValues()
                sb_FillDataSets()
                sb_LoadReport()
            End If
        End If
    End Sub
    'Govind
#Region "Rights"
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.ITEMPROPERTYDDLS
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
            Me.CRVDDL = Nothing
            GC.Collect()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub


    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            DSDDL.Clear()
            If hid_valueruturn.Value = 1 Then
                Me.sb_SetParamValues()
                sb_FillDataSets()
                sb_LoadReport()
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
       
        strFromDate = ""
        strToDate = ""
      
        Session("DDLReg") = Nothing
        Me.cboPGroup.SelectedIndex = -1
        Me.cboPName.SelectedIndex = 0
        hid_valueruturn.Value = 0
        Me.CRVDDL.ReportSource = Nothing
        Me.CRVDDL.DataBind()

       
    End Sub
    Private Sub sb_FillDataSets()

        Try
            alstrSQL = "RP_00144_S_DDLReg"
            strparam = ""
            strparam = dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, cboPGroup.SelectedItem.Text, 1)
            strparam &= dbac.fn_concat("Name", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, cboPName.SelectedItem.Text, 0)
            DSDDL.Clear()
            dbac.fn_ReportDataSet(alstrSQL, strparam, DSDDL, "DDLReg")
            Session("DDLReg") = DSDDL.Tables("DDLReg")
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Private Sub sb_SetParamValues()

        If cboPGroup.SelectedIndex = 0 Then
            strPGroup = ""
        Else
            strPGroup = "Property Group : " + cboPGroup.SelectedItem.Text
        End If
        If cboPName.SelectedIndex = 0 Then
            strPName = ""
        Else
            strPName = "Property Name : " + cboPName.SelectedItem.Text
        End If
    

    End Sub
    Private Sub sb_LoadReport()
        Try

            ReportFileName = Server.MapPath(".") & "\DDLReg.rpt"
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(Session("DDLReg"))
            crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
            crReportDocument.SetParameterValue("RepDateTime", strdatime)
            crReportDocument.SetParameterValue("strPName", strPName)
            crReportDocument.SetParameterValue("strPGroup", strPGroup)
            Me.CRVDDL.DataBind()
            Me.CRVDDL.ReportSource = crReportDocument
            'CRVDDL.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
            'CRVDDL.SeparatePages = False
        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try
    End Sub
    Protected Sub cboPGroupselect(ByVal sender As Object, ByVal e As System.EventArgs) Handles hid_pg.ValueChanged
        Dim strParam As String = ""
        Dim ds As New DataSet
        Dim a = hid_pg.Value
        strParam = dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, cboPGroup.SelectedItem.Value, 0)

        ds = dbac.fn_sp_DataSetTblNm("RP_00146_S_PropertyName", strParam, "PName")
        'If Not ds Is Nothing Then
        '    If ds.Tables("PName").Rows.Count > 0 Then
        dbac.sb_SelectInAssign_SI(cboPName, "Name", "PropertyID", ds.Tables("PName"))
        'End If
        pnlPropertyName.Update()
        If hid_valueruturn.Value = 1 Then
            Me.sb_SetParamValues()
            sb_FillDataSets()
            sb_LoadReport()
        End If
        'End If

    End Sub

    Protected Sub cboPGroup_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboPGroup.SelectedIndexChanged
        '    Dim strParam As String = ""
        '    Dim ds As New DataSet
        '    strParam = dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, cboPGroup.SelectedItem.Value, 0)

        '    ds = dbac.fn_sp_DataSetTblNm("RP_00146_S_PropertyName", strParam, "PName")
        '    If Not ds Is Nothing Then
        '        If ds.Tables("PName").Rows.Count > 0 Then
        '            dbac.sb_SelectInAssign_SI(cboPName, "Name", "PropertyID", ds.Tables("PName"))
        '        End If
        '        pnlPropertyName.Update()
        '    End If
    End Sub
End Class
