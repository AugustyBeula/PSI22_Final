Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports DBAccess.DBAccess
Imports DevExpress.Web

Partial Class Reports_RP_CollectionPerformanceReport
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim ds As New DataSet
    Dim dsCP As New DataSet
    Dim modRights As New ModuleRights
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Session("empid") Is Nothing Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            sb_ModuleDet()

            Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtInvDtFrom", "<Script type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtInvDtFrom',ifFormat:'dd-M-y',button:'btnInvDtFrom',singleClick:false});</Script>")
            Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtInvDtTo", "<Script type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtInvDtTo',ifFormat:'dd-M-y',button:'btnInvDtTo',singleClick:false});</Script>")

            Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtCollDtFrom", "<Script type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtCollDtFrom',ifFormat:'dd-M-y',button:'btnCollDtFrom',singleClick:false});</Script>")
            Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtCollDtTo", "<Script type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtCollDtTo',ifFormat:'dd-M-y',button:'btnCollDtTo',singleClick:false});</Script>")

            If Page.IsPostBack Then
                sb_datadisp()
                Exit Sub
            End If

            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()
            Dim strparam As String = ""

            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
            If Not IsPostBack Then
                ArSQL.Add("SP_02104_S_Branches")
                ArTblNm.Add("Branches")
                ArParam.Add(strparam)

                'ArSQL.Add("SP_10927_S_Executives")
                'ArTblNm.Add("Executives")
                'ArParam.Add(strparam)
            End If
            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            If Not ds Is Nothing Then
                sb_Rights()
                If Not IsPostBack Then
                    If ds.Tables("Branches").Rows.Count > 0 Then
                        dbac.sb_SelectInAssign_SI(cboBranch, "Name", "BranchID", ds.Tables("Branches"))
                        cboBranch.Items(0).Text = "ALL"
                    End If
                    gvwCollPerformance.ClientVisible = False
                End If
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.CollectionPerformance
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub
    Sub sb_Rights()
        Try
            If ds.Tables("ModulesUserRights").Rows.Count > 0 Then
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
    Private Sub sb_databind()
        Try
            uclExecutive.UsrCtrlText = hidExecutive.Value
            uclExecutive.UsrCtrlValue = hidExecutiveID.Value
            uclExecutive.UsrCtrl_AcceptChanges()

            Dim strSQL As String
            Dim arSQL As New ArrayList
            Dim arData As New ArrayList
            Dim arTblName As New ArrayList
            strSQL = "SP_10927_S_CollectionPerformance"

            Dim strparam As String = ""
            strparam = dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
            strparam &= dbac.fn_concat("InvFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, IIf(txtInvDtFrom.Text = "", DBNull.Value.ToString(), txtInvDtFrom.Text), 1)
            strparam &= dbac.fn_concat("InvTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, IIf(txtInvDtTo.Text = "", DBNull.Value.ToString(), txtInvDtTo.Text), 1)
            strparam &= dbac.fn_concat("CollFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, IIf(txtCollDtFrom.Text = "", DBNull.Value.ToString(), txtCollDtFrom.Text), 1)
            strparam &= dbac.fn_concat("CollTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, IIf(txtCollDtTo.Text = "", DBNull.Value.ToString(), txtCollDtTo.Text), 1)

            strparam &= dbac.fn_concat("SalesExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(hidExecutiveID.Value = "", DBNull.Value.ToString(), hidExecutiveID.Value), 1)
            strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(cboBranch.SelectedItem.Value = -1, DBNull.Value.ToString(), cboBranch.SelectedItem.Value), 1)
            strparam &= dbac.fn_concat("CollDays", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, IIf(cboCollDays.SelectedItem.Value = -1, "", cboCollDays.SelectedItem.Text), 1)
            strparam &= dbac.fn_concat("CollDays1", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, IIf(txtCollDays.Text = "", DBNull.Value.ToString(), txtCollDays.Text), 0)
            'Dim str As String = cboCollDays.SelectedItem.Text

            arSQL.Add(strSQL)
            arData.Add(strparam)
            arTblName.Add("CollectionPerformance")
            dsCP = dbac.fn_sp_DataSetTblNm(arSQL, arData, arTblName)

            If Not dsCP Is Nothing Then
                Session("DS_CollectionPerformance") = dsCP
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Private Sub sb_datadisp()
        Try
            If Not Session("DS_CollectionPerformance") Is Nothing Then
                dsCP = CType(Session("DS_CollectionPerformance"), DataSet)
                If Not dsCP Is Nothing Then
                    If dsCP.Tables.Count > 0 Then
                        gvwCollPerformance.DataSource = dsCP.Tables("CollectionPerformance")
                        gvwCollPerformance.DataBind()
                    End If
                End If
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub gvwCollPerformance_CustomColumnDisplayText(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewColumnDisplayTextEventArgs) Handles gvwCollPerformance.CustomColumnDisplayText
        Try
            If e.Column.Caption = "S.NO" Then
                e.DisplayText = e.VisibleRowIndex.ToString() + 1
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            gvwCollPerformance.ClientVisible = True
            sb_databind()
            sb_datadisp()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
        
    End Sub

    Protected Sub CtrlClear(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidClear.ValueChanged
        Try
            If gvwCollPerformance.GroupCount <> 0 Then
                gvwCollPerformance.GetGroupedColumns(0).UnGroup()
            End If

            If Not Session("DS_CollectionPerformance") Is Nothing Then
                Session("DS_CollectionPerformance") = Nothing
                If dsCP.Tables("CollectionPerformance").Rows.Count > 0 Then
                    dsCP.Tables("CollectionPerformance").Rows.Clear()
                End If
                gvwCollPerformance.DataSource = dsCP.Tables("CollectionPerformance")
                gvwCollPerformance.DataBind()
            End If
            gvwCollPerformance.ClientVisible = False
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
End Class
