Imports System.Web.Security
Imports System.Data
Imports System.Web.UI.WebControls
Imports System.Web.UI.WebControls.WebParts
Imports System.Web.UI.HtmlControls
Partial Class Service_TN_Spares_Details
    Inherits System.Web.UI.Page
    Public Shared intind As Int16
    Dim dbac As New DBAccess.DBAccess
    Dim dt As DataTable
    Dim ds As DataSet
    Dim modRights As New ModuleRights
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            sb_ModuleDet()

            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If

            If Page.IsPostBack Then Exit Sub

            If Not Request.QueryString("id") Is Nothing Then
                hidpb.Value = Request.QueryString("id")
            Else
                hidpb.Value = "0"
            End If

            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrNme As New ArrayList

            'User Rights
            modRights.sb_RightsProc(astrSql, astrNme, astrData, dbac.ModuleId, Session("empid"))
            'User Rights


            If hidpb.Value <> "0" Then
                astrData.Add(dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidpb.Value, 0))
                astrSql.Add("SP_00969_S_SparesDetails")
                astrNme.Add("Sel")
            End If

            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)

            If Not ds Is Nothing Then
                sb_Rights()
                gvIssues.DataSource = ds.Tables("sel")
                gvIssues.DataBind()
                gvReturns.DataSource = ds.Tables("sel1")
                gvReturns.DataBind()
                gvsummary.DataSource = ds.Tables("sel2")
                gvsummary.DataBind()
                'shanthi 17-jan-2009 Jobstatus=Completed Lock Buttons
                Dim dt As New DataTable
                If ds.Tables("sel3").Rows.Count > 0 Then
                    If CInt(ds.Tables("sel3").Rows(0)(0)) = 1 Then
                        btnAddIssue.Enabled = False
                        btnRefresh.Enabled = False
                        btnReturn.Enabled = False
                    Else
                        btnAddIssue.Enabled = True
                        btnRefresh.Enabled = True
                        btnReturn.Enabled = True
                    End If
                End If
                'shanthi 17-jan-2009 Jobstatus=Completed Lock Buttons
            End If


            btnAddIssue.Attributes.Add("onclick", "fnopenissue()")
            btnReturn.Attributes.Add("onclick", "fnopenreturn()")
            btnRefresh.Attributes.Add("onclick", "fnrefresh()")

            Session("SpareIssueflag") = 1
            Session("SpareRtnflag") = 1

        Catch ex As Exception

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

            If (dbac.fn_Get2DTString(ds.Tables("ModulesUserRights"), ds.Tables("ModulesUserRights1"), ds.Tables("ModulesUserRights2"), Session("isSupervisor")) = "") Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
        Catch ex As Exception

        End Try
    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.SPARESDETAILS
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub

    Protected Sub hidrefresh_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrNme As New ArrayList

        If hidpb.Value <> "0" Then
            astrData.Add(dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidpb.Value, 0))
            astrSql.Add("SP_00969_S_SparesDetails")
            astrNme.Add("Sel")
        End If

        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)

        If Not ds Is Nothing Then
            gvIssues.DataSource = ds.Tables("sel")
            gvIssues.DataBind()
            gvReturns.DataSource = ds.Tables("sel1")
            gvReturns.DataBind()
            gvsummary.DataSource = ds.Tables("sel2")
            gvsummary.DataBind()
            pnlIssues.Update()
            pnlReturns.Update()
            pnlSummary.Update()
        End If

    End Sub

    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        'Session("SpareIssueflag") = 0
        'Session("SpareRtnflag") = 0
    End Sub
End Class
