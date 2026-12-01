Imports System.Data
Partial Class Service_TN_JobCardDetails
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim ds As New DataSet
    Dim modRights As New ModuleRights

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        sb_ModuleDet()

        Dim ArSQL As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim ArTblNm As ArrayList = New ArrayList()
        Dim strparam As String = ""

        modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))

        ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
        If Not ds Is Nothing Then
            sb_Rights()
        End If
        'Session("sessionquery") = " tmj.branchid=" & Session("branchid")
        'Response.Redirect("../Search/Search2005.aspx?tgnm=sr_Stocktransferin")
        If Request.QueryString("PFlag") = 1 Then
            Session("sessionquery") = " tmj.Jobbranchid=" & Session("branchid")
            Response.Redirect("../Search/Search2005.aspx?tgnm=sr_JobDIN")
        Else
            Session("sessionquery") = " tmj.Jobbranchid=" & Session("branchid") & " and year=" & Session("Finyear")
            Response.Redirect("../Search/Search2005.aspx?tgnm=sr_JobD")
        End If

    End Sub

    Sub sb_Rights()
        Try
            If (ds.Tables("ModulesUserRights").Rows.Count > 0) Then
                DBAC.ModuleName = ds.Tables("ModulesUserRights").Rows(0)("Name")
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
            'If (strDateRights.ToLower = "y") Then
            '    divdt.Style.Add("Display", "table-cell")
            'Else
            '    divdt.Style.Add("Display", "none")
            'End If
            'If (arRights(5).ToLower = "y") Then
            '    hidqtyoverridable.Value = "1"
            'Else
            '    hidqtyoverridable.Value = "0"
            'End If
            If (HidRights.Value.Trim = "") Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        If Request.QueryString("PFlag") = 1 Then
            dbac.ModuleId = ModuleRights.ModuleEnumtype.JOBCOMPLETION
        Else
            dbac.ModuleId = ModuleRights.ModuleEnumtype.JobCard
        End If

        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub
End Class
