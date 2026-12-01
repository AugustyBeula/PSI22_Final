Imports System
Imports DevExpress.Web
Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports DBAccess.DBAccess

Partial Class Reports_RP_StockRequestGiven
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim ds As New DataSet
    Dim dsSR As New DataSet
    Dim modRights As New ModuleRights
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Session("empid") Is Nothing Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            sb_ModuleDet()

            Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDtFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDtFrom',ifFormat:'dd-M-y',button:'btnDtFrom',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDtTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDtTo',ifFormat:'dd-M-y',button:'btnDtTo',singleClick:false});</SCRIPT>")
            If Page.IsPostBack Then
                sb_datadisp()
                Exit Sub
            End If
            hidCurrDt.Value = dbac.fn_LocalDt(Session("timeoffset"))

            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()
            Dim strparam As String = ""

            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))

            If Not IsPostBack Then
                'cboRqStatus.SelectedValue = 0
                If Not Session("FinYear") Is Nothing Then
                    hidFinStartDate.Value = Format(DateSerial(Session("FinYear"), 4, 1), "dd-MMM-yyyy")
                    hidFinEndDate.Value = Format(DateSerial(Session("FinYear") + 1, 3, 31), "dd-MMM-yyyy")
                    txtDtFrom.Text = Format(DateSerial(Session("FinYear"), 4, 1), "dd-MMM-yyyy")
                End If
                SetDefaultDate()

                ArSQL.Add("SP_02104_S_Branches")
                ArTblNm.Add("Branches")
                ArParam.Add(strparam)

                strparam = dbac.fn_concat("ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("empid"), 0)
                ArSQL.Add("SP_10923_S_ExeBranch")
                ArTblNm.Add("ExeBranches")
                ArParam.Add(strparam)
            End If

            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            Session("DS") = ds
            If Not ds Is Nothing Then
                sb_Rights()
                If Not IsPostBack Then
                    If ds.Tables("Branches").Rows.Count > 0 Then
                        dbac.sb_SelectInAssign_SI(cboBranch, "Name", "BranchID", ds.Tables("Branches"))
                        cboBranch.Items(0).Text = "ALL"
                        'dbac.sb_SelectInList(cboBranch, -1)
                        'cboBranch.Items(1).Text = "ALL"
                        'cboBranch.Items(1).Value = -1
                    End If
                    gvwStockRequest.ClientVisible = False
                End If
                If (Session("isSupervisor") = False) Then
                    If ds.Tables("ExeBranches").Rows.Count > 0 Then
                        If Not IsDBNull(ds.Tables("ExeBranches").Rows(0)("Name")) Then
                            dbac.sb_SelectIn_AddList(cboBranch, ds.Tables("ExeBranches").Rows(0)("Name"), ds.Tables("ExeBranches").Rows(0)("BranchID"))
                            cboBranch.Enabled = False
                        End If
                    End If
                End If
            End If
            'If Not IsPostBack Then
            '    sb_databind()
            'End If
            'sb_datadisp()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Private Sub sb_databind()
        Try
            Dim strSQL As String
            Dim arSQL As New ArrayList
            Dim arData As New ArrayList
            Dim arTblName As New ArrayList
            strSQL = "SP_10924_S_StockRequestStatus"

            Dim strparam As String = ""
            strparam = dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
            strparam &= dbac.fn_concat("RqFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtDtFrom.Text, 1)
            strparam &= dbac.fn_concat("RqTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtDtTo.Text, 1)
            strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(cboBranch.SelectedItem.Value = -1, DBNull.Value.ToString(), cboBranch.SelectedItem.Value), 1)
            strparam &= dbac.fn_concat("RqStatus", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, IIf(cboRqStatus.SelectedItem.Value = -1, DBNull.Value.ToString(), cboRqStatus.SelectedItem.Value), 1)
            strparam &= dbac.fn_concat("BalQty", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, IIf(cboBalQty.SelectedItem.Value = -1, "", cboBalQty.SelectedItem.Text), 0)

            arSQL.Add(strSQL)
            arData.Add(strparam)
            arTblName.Add("RqStatus")
            dsSR = dbac.fn_sp_DataSetTblNm(arSQL, arData, arTblName)

            If Not dsSR Is Nothing Then
                Session("RqStatus") = dsSR
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Private Sub sb_datadisp()
        Try
            If Not Session("RqStatus") Is Nothing Then
                dsSR = CType(Session("RqStatus"), DataSet)
                If Not dsSR Is Nothing Then
                    If dsSR.Tables.Count > 0 Then
                        gvwStockRequest.DataSource = dsSR.Tables("RqStatus")
                        gvwStockRequest.DataBind()
                    End If
                End If
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub sbStockOut(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim strparam As String = ""
        Dim dsStockOut As DataSet
        Try
            Dim gvwStockOut As ASPxGridView
            gvwStockOut = CType(sender, ASPxGridView)

            strparam = dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
            strparam &= dbac.fn_concat("StockRequestDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, gvwStockOut.GetMasterRowKeyValue, 0)
            dsStockOut = dbac.fn_sp_DataSetTblNm("SP_10925_S_StockOutStatusDetail", strparam, "StockOut")
            If Not dsStockOut Is Nothing Then
                If dsStockOut.Tables.Count > 0 Then
                    gvwStockOut.DataSource = dsStockOut.Tables("StockOut")
                    'gvwStockOut.DataBind()
                End If
            End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.StockRequestGiven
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
    Public Sub SetDefaultDate()
        Dim dtTodayDate As Date
        dtTodayDate = dbac.fn_LocalDt(Session("offset"))

        If dtTodayDate >= hidFinStartDate.Value And dtTodayDate <= hidFinEndDate.Value Then
            txtDtTo.Text = Format(dtTodayDate, "dd-MMM-yyyy")
            hidDefaultEndDate.Value = Format(dtTodayDate, "dd-MMM-yyyy")
        Else
            txtDtTo.Text = hidFinEndDate.Value
            hidDefaultEndDate.Value = hidFinEndDate.Value
        End If
    End Sub

    Protected Sub gvwStockRequest_CustomColumnDisplayText(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewColumnDisplayTextEventArgs) Handles gvwStockRequest.CustomColumnDisplayText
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
            gvwStockRequest.ClientVisible = True
            sb_databind()
            sb_datadisp()

            For Each column As GridViewColumn In gvwStockRequest.Columns
                Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
                If col IsNot Nothing Then
                    For inti As Integer = 0 To gvwStockRequest.VisibleRowCount - 1
                        Dim value As Object = gvwStockRequest.GetRowValues(inti, col.FieldName)
                        If value IsNot Nothing Then
                            If Not TypeOf value Is DBNull Then
                                If TypeOf value Is String Then
                                    col.Settings.AutoFilterCondition = AutoFilterCondition.Contains
                                    Exit For
                                Else
                                    Exit For
                                End If
                            End If
                        Else
                            Exit For
                        End If
                    Next
                End If
            Next

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub CtrlClear(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidClear.ValueChanged
        Try
            If gvwStockRequest.GroupCount <> 0 Then
                gvwStockRequest.GetGroupedColumns(0).UnGroup()
            End If

            If Not Session("RqStatus") Is Nothing Then
                Session("RqStatus") = Nothing
                If dsSR.Tables("RqStatus").Rows.Count > 0 Then
                    dsSR.Tables("RqStatus").Rows.Clear()
                End If
                gvwStockRequest.DataSource = dsSR.Tables("RqStatus")
                gvwStockRequest.DataBind()
            End If
            If (Session("isSupervisor") = False) Then
                If Not Session("DS") Is Nothing Then
                    ds = CType(Session("DS"), DataSet)
                    If Not ds Is Nothing Then
                        If ds.Tables.Count > 0 Then
                            If ds.Tables("ExeBranches").Rows.Count > 0 Then
                                If Not IsDBNull(ds.Tables("ExeBranches").Rows(0)("Name")) Then
                                    dbac.sb_SelectIn_AddList(cboBranch, ds.Tables("ExeBranches").Rows(0)("Name"), ds.Tables("ExeBranches").Rows(0)("BranchID"))
                                    cboBranch.Enabled = False
                                End If
                            End If
                        End If
                    End If
                End If
            Else
                cboBranch.SelectedIndex = 0
            End If
            uplBranch.Update()
            gvwStockRequest.ClientVisible = False

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
End Class
