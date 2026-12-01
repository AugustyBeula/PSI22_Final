
Partial Class stock_TN_StockInbranches
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim dsUR As New Data.DataSet
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'Session("sessionquery") = "branchid=" & Session("branchid")
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        sb_ModuleDet()
        sb_Rights()

        If (Request.QueryString("pathflag") = "1") Then
            Session("sessionquery") = " mSP.tobranchid=" & Session("branchid") '& " and mSP.year=" & Session("Finyear")
        Else
            Session("sessionquery") = " tmSISP.branchid=" & Session("branchid") & " and tmSISP.year=" & Session("Finyear")
        End If


        'Response.Redirect("../Search/Search2005.aspx?tgnm=sr_StockTranserBranch")
        Response.Redirect("../Search/PendingOutBranch.aspx?tgnm=sr_StockTranserBranch")
    End Sub
    'Govind
#Region "Rights"
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.STOCKINBRANCH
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
            'lblerrmsg.Text = ex.Message
        End Try
    End Sub
#End Region
End Class
