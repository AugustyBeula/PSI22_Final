Imports System.Data
Partial Class Maintenance_TN_ProductionDetails
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim Qtytot As Decimal = 0
    Dim AmtTot As Decimal = 0
    Dim dt As DataTable
    Dim ds As New DataSet
    Dim astrData As New ArrayList
    Dim astrSql As New ArrayList
    Dim astrNme As New ArrayList
    Dim modRights As New ModuleRights

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            sb_ModuleDet()

            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If

            If Page.IsPostBack Then Exit Sub

            If Not Request.QueryString("id") Is Nothing Then
                hidJobID.Value = Request.QueryString("id")
            Else
                hidJobID.Value = "0"
            End If

            If Not Request.QueryString("JobTypeID") Then
                hidJobTypeID.Value = Request.QueryString("JobTypeID")
            End If

            'Dim astrData As New ArrayList
            'Dim astrSql As New ArrayList
            'Dim astrNme As New ArrayList
            Dim strparam As String
            Dim dsJobStage As New DataSet

           

            ProdIssuRetuGridFill()
          

            If Request.QueryString("id") <> "" Then
                strparam = ""
                strparam = dbac.fn_concat("JobId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("id"), 0)
                dsJobStage = dbac.fn_sp_DataSet("USP_20351_S_RawMatrJobStages", strparam)
                dbac.sb_SelectInAssign_SI(cboJobItem, "Name", "ItemId", dsJobStage.Tables(0))
                cboJobItem.SelectedValue = -1
            End If
            'hidJobItemId.Value = cboJobItem.SelectedValue
            'hidJobItem.Value = cboJobItem.SelectedValue
           

            Session("ProductionIssueflag") = 1
            Session("ProductionRtnflag") = 1

        Catch ex As Exception

        End Try
    End Sub
    Sub ProdIssuRetuGridFill()
        Try
            Dim strparam As String = ""

            'User Rights
            modRights.sb_RightsProc(astrSql, astrNme, astrData, dbac.ModuleId, Session("empid"))
            'User Rights

            If hidJobID.Value <> "0" Then
                strparam = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("id"), 1)
                strparam &= dbac.fn_concat("ItemId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboJobItem.SelectedValue, 0)
                astrData.Add(strparam)
                astrSql.Add("SP_20350_S_MfgRawMtrlProductionDetails")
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
                pnlIssues.Update()
                pnlReturns.Update()
                pnlSummary.Update()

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

            End If


            btnAddIssue.Attributes.Add("onClientClick", "return fnopenissue()")
            btnReturn.Attributes.Add("onClientClick", "return fnopenreturn()")
            btnRefresh.Attributes.Add("onClientClick", "return fnrefresh()")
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
        dbac.ModuleId = ModuleRights.ModuleEnumtype.MFGPRODUCTIONDETAILS
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub

    Protected Sub hidrefresh_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidrefresh.ValueChanged
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrNme As New ArrayList
        Dim strparam As String = ""
        If hidJobID.Value <> "0" Then
            strparam = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Request.QueryString("id"), 1)
            strparam &= dbac.fn_concat("ItemId", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, cboJobItem.SelectedValue, 0)
            astrData.Add(strparam)
            astrSql.Add("SP_20350_S_MfgRawMtrlProductionDetails")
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

    Protected Sub gvsummary_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvsummary.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim lblSumQty As Label = DirectCast(e.Row.FindControl("lblSumQty"), Label)
            Dim Qty As Decimal = Decimal.Parse(lblSumQty.Text)
            Qtytot = Qtytot + Qty
            Dim lblSumAmt As Label = DirectCast(e.Row.FindControl("lblSumAmt"), Label)
            Dim Amt As Decimal = Decimal.Parse(lblSumAmt.Text)
            AmtTot = AmtTot + Amt

        End If
        If e.Row.RowType = DataControlRowType.Footer Then
            Dim lblTotQty As Label = DirectCast(e.Row.FindControl("lblTotQty"), Label)
            lblTotQty.Text = Qtytot.ToString()
            Dim lblTotAmt As Label = DirectCast(e.Row.FindControl("lblTotAmt"), Label)
            lblTotAmt.Text = AmtTot.ToString()
        End If
    End Sub

    Protected Sub hidJobItem_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidJobItem.ValueChanged
        Try
            'Dim strparam As String = ""
            'strparam = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("id"), 1)
            'strparam &= dbac.fn_concat("ItemId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboJobItem.SelectedValue, 0)
            'ds = dbac.fn_sp_DataSetTblNm("SP_20350_S_MfgRawMtrlProductionDetails", strparam, "ProdctionDetails")
            'hidJobItemId.Value = cboJobItem.SelectedValue

            ProdIssuRetuGridFill()
            pnlJobItem.Update()
            UpdatePanelSecond.Update()
        Catch ex As Exception

        End Try
    End Sub
End Class
