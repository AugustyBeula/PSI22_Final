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
Partial Class Masters_Stock_Point
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim ds As New System.Data.DataSet
    Dim modRights As New ModuleRights

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        sb_ModuleDet()
        sb_FocusTxt("txtName")
        If Page.IsPostBack Then Exit Sub

        cboBranch.Attributes.Add("onchange", "pbackincharge()")

        If Not Request.QueryString("id") Is Nothing Then
            h_txt_id.Value = Request.QueryString("id").ToString()
        Else
            h_txt_id.Value = "0"
        End If


        Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
        If (Session("stockpointflag") <> Nothing And h_txt_id.Value <> "0") Then
            hidmode.Value = Session("stockpointflag")
            Session("stockpointflag") = Nothing
        Else
            hidmode.Value = "0"
        End If

        Me.ClientScript.RegisterStartupScript(Me.GetType, "close1", "<script language='javascript'>fnload(17);</script>")

        Try


            chkActive.Visible = False

            'LoadDropDown()
            Dim ArrSql As New ArrayList, strParam As String = "", ArrData As New ArrayList, ArrTblNm As New ArrayList




            'User Rights
            modRights.sb_RightsProc(ArrSql, ArrTblNm, ArrData, dbac.ModuleId, Session("empid"))
            'User Rights


            strParam = dbac.fn_concat("ID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "0", 0)
            ArrData.Add(strParam)
            ArrSql.Add("SP_00052_S_Branches")
            ArrTblNm.Add("Branch")

            If Request.QueryString("id") <> "0" Then
                strParam = dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, h_txt_id.Value, 0)
                ArrSql.Add("SP_00053_S_StockPoints")
                ArrData.Add(strParam)
                ArrTblNm.Add("StockPoint")
            End If

            ds = dbac.fn_sp_DataSetTblNm(ArrSql, ArrData, ArrTblNm)

            If Not ds Is Nothing Then
                'User Rights
                sb_Rights()
                'User Rights

                ' If ds.Tables("Branch").Rows.Count > 0 Then    'IDEATEC  - 4-APR-2008
                dbac.sb_SelectInAssign(cboBranch, "Name", "BranchID", ds.Tables("Branch"))       'IDEATEC  - 4-APR-2008
                If cboBranch.Items.Count = 2 Then
                    cboBranch.SelectedIndex = "1"
                    hidpopincharge_ValueChanged(sender, e)
                End If

                'dbac.sb_SelectInList(cboBranch, "-1")
                'End If                                         'IDEATEC  - 4-APR-2008
            End If

            If h_txt_id.Value <> "0" Then

                If h_txt_id.Value = "0" Then
                    Session.Remove("stockpointflag")
                    Session("stockpointflag") = "0"
                End If

                If Session("stockpointflag") <> "0" And h_txt_id.Value <> "0" Then

                    If Not ds Is Nothing Then
                        If (ds.Tables("StockPoint").Rows.Count > 0) Then
                            If Not IsDBNull(ds.Tables("StockPoint").Rows(0)("Name")) Then
                                txtName.Text = ds.Tables("StockPoint").Rows(0)("Name")
                            End If

                            If Not IsDBNull(ds.Tables("StockPoint").Rows(0)("BranchID")) Then
                                cboBranch.SelectedValue = ds.Tables("StockPoint").Rows(0)("BranchID")
                                hidpopincharge_ValueChanged(sender, e)
                                cboBranch.Enabled = False
                            End If

                            If Not IsDBNull(ds.Tables("StockPoint").Rows(0)("InchargeExecutiveID")) Then
                                cboIncharge.SelectedValue = ds.Tables("StockPoint").Rows(0)("InchargeExecutiveID")
                            End If
                            chkActive.Visible = True
                            chkActive.Checked = ds.Tables("StockPoint").Rows(0)("IsActive")

                        End If
                    End If
                End If
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try

    End Sub
    'Private Sub LoadDropDown()
    '    Try
    '        Dim ArrSql As New ArrayList, strParam As String = "", ArrData As New ArrayList, ArrTblNm As New ArrayList




    '        'User Rights
    '        modRights.sb_RightsProc(ArrSql, ArrTblNm, ArrData, dbac.ModuleId, Session("empid"))
    '        'User Rights


    '        strParam = dbac.fn_concat("ID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "0", 0)
    '        ArrData.Add(strParam)
    '        ArrSql.Add("SP_00052_S_Branches")
    '        ArrTblNm.Add("Branch")

    '        If Request.QueryString("id") <> "0" Then
    '            strParam = dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, h_txt_id.Value, 0)
    '            ArrSql.Add("SP_00053_S_StockPoints")
    '            ArrData.Add(strParam)
    '            ArrTblNm.Add("StockPoint")
    '        End If

    '        ds = dbac.fn_sp_DataSetTblNm(ArrSql, ArrData, ArrTblNm)

    '        If Not ds Is Nothing Then
    '            'User Rights
    '            sb_Rights()
    '            'User Rights

    '            ' If ds.Tables("Branch").Rows.Count > 0 Then    'IDEATEC  - 4-APR-2008
    '            dbac.sb_SelectInAssign_SI(cboBranch, "Name", "BranchID", ds.Tables("Branch"))       'IDEATEC  - 4-APR-2008
    '            If cboBranch.Items.Count = 2 Then
    '                hidpopincharge_ValueChanged(sender, e)
    '            End If

    '            'dbac.sb_SelectInList(cboBranch, "-1")
    '            'End If                                         'IDEATEC  - 4-APR-2008
    '        End If
    '    Catch ex As Exception
    '        CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
    '    End Try
    'End Sub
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

            'If (HidRights.Value.Trim = "") Then
            If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.STOCKPOINT
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub

    Protected Sub hidpopincharge_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidpopincharge.ValueChanged
        Dim ArrSql As New ArrayList, strParam As String = "", ArrData As New ArrayList, ArrTblNm As New ArrayList

        Dim dsexec As New DataSet
        Try
            cboIncharge.Items.Clear()
            strParam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboBranch.SelectedItem.Value, 0)
            ArrData.Add(strParam)
            ArrSql.Add("SP_00051_S_Executives")
            ArrTblNm.Add("Executive")

            dsexec = dbac.fn_sp_DataSetTblNm(ArrSql, ArrData, ArrTblNm)

            If Not dsexec Is Nothing Then
                cboIncharge.Items.Clear()

                'If dsexec.Tables("Executive").Rows.Count > 0 Then      'IDEATEC  - 4-APR-2008
                dbac.sb_SelectInAssign(cboIncharge, "Name", "ExecutiveID", dsexec.Tables("Executive"))       'IDEATEC  - 4-APR-2008
                If cboIncharge.Items.Count = 2 Then
                    cboIncharge.SelectedIndex = "1"
                End If
                'dbac.sb_SelectInList(cboIncharge, "-1")
                'End If     
                'IDEATEC  - 4-APR-2008
                Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
                If (Session("stockpointflag") = Nothing) Then
                    chkActive.Visible = False
                    hidmode.Value = "1"
                End If
            End If

            sb_FocusDD("cboBranch")
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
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

    Sub sb_FocusDD(ByVal StrctrlNm As String)
        Try
            Dim txt_Ctrl As DropDownList = CType(Me.cboBranch, DropDownList)
            Dim scr As ScriptManager = CType(Me.ScriptManager1, ScriptManager)
            scr.SetFocus(txt_Ctrl)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
End Class
