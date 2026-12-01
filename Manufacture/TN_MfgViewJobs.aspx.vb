Imports System.Data
Partial Class Manufacture_TN_MfgViewJobs
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim ds As New DataSet
    Dim modRights As New ModuleRights
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If

        Dim ArSQL As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim ArTblNm As ArrayList = New ArrayList()
        Dim strparam As String = ""

        sb_ModuleDet()
        modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
        ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
        sb_Rights()

        Session("sessionquery") = " tmJ.BranchID = " & Session("BranchID") & " AND tmJ.Year = " & Session("Finyear")
        Response.Redirect("../Search/Search2005INSTR.aspx?tgnm=sr_JobCard")
    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.VIEWJOBCARD
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        DBAC.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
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
        End Try
    End Sub
End Class
