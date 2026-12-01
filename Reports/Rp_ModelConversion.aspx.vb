Imports System.Data
Imports System.Data.SqlClient
Imports DevExpress.Web.Export
Imports DevExpress.Web

Partial Class Reports_Rp_ModelConversion
    Inherits System.Web.UI.Page
    Dim strdatime As String
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim dsUR As New DataSet
    Dim dsBranchId As New DataSet
    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Grd_ModelConversionMas.DataBind()
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        strdatime = dbac.fn_LocalDt(Session("offset"))
        hidCurrDt.Value = strdatime
        Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
        Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
        Me.lblErrMsg.Text = ""
        usrctrlSItemName.UsrCtrlText = hidSrcName.Value
        usrctrlSItemName.UsrCtrlValue = hidSrcId.Value
        usrctrlSItemName.UsrCtrl_AcceptChanges()

        usrctrlIncharge.UsrCtrlText = hidInchargeName.Value
        usrctrlIncharge.UsrCtrlValue = hidInchargeId.Value
        usrctrlIncharge.UsrCtrl_AcceptChanges()

        usrctrlDItemName.UsrCtrlText = HidDesName.Value
        usrctrlDItemName.UsrCtrlValue = HidDesId.Value
        usrctrlDItemName.UsrCtrl_AcceptChanges()

        If Not Page.IsPostBack Then
            txtDateFrom.Value = "01-Apr-" & Session("finyear")
            txtDateTo.Value = strdatime
            sb_ModuleDet()
            sb_Rights()
            sb_DropdownBranch()
            ExecutiveBranch()
            sb_Load()

            For Each column As GridViewColumn In Grd_ModelConversionMas.Columns
                Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
                If col IsNot Nothing Then
                    For inti As Integer = 0 To Grd_ModelConversionMas.VisibleRowCount - 1
                        Dim value As Object = Grd_ModelConversionMas.GetRowValues(inti, col.FieldName)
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

        End If

    End Sub
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.ITEMCONVERSION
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
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Sub sb_DropdownBranch()
        Dim stringparam As String
        Dim ds As New DataSet
        ds = dbac.fn_sp_DataSet("RP_00176_S_Branch", "")
        If Not ds Is Nothing Then
            dbac.sb_SelectInAssign(cboBranch, "Name", "BranchID", ds.Tables(0))
            dbac.sb_SelectInList(Me.cboBranch, -1)
            'cboBranch.SelectedValue = Session("BranchID")
            cboBranch.Items(0).Text = "All"
        End If
    End Sub
    Protected Sub sb_Load()
        Try

            SqlDs_ModelConvMas.SelectParameters("FromDate").DefaultValue = txtDateFrom.Value
            SqlDs_ModelConvMas.SelectParameters("ToDate").DefaultValue = txtDateTo.Value
            SqlDs_ModelConvMas.SelectParameters("Incharge").DefaultValue = usrctrlIncharge.UsrCtrlValue
            SqlDs_ModelConvMas.SelectParameters("Branch").DefaultValue = cboBranch.SelectedValue
            SqlDs_ModelConvMas.SelectParameters("SrcId").DefaultValue = usrctrlSItemName.UsrCtrlValue
            SqlDs_ModelConvMas.SelectParameters("DesID").DefaultValue = usrctrlDItemName.UsrCtrlValue
            Grd_ModelConversionMas.DataBind()

        Catch ex As Exception

        End Try

    End Sub
    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            sb_Load()

            For Each column As GridViewColumn In Grd_ModelConversionMas.Columns
                Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
                If col IsNot Nothing Then
                    For inti As Integer = 0 To Grd_ModelConversionMas.VisibleRowCount - 1
                        Dim value As Object = Grd_ModelConversionMas.GetRowValues(inti, col.FieldName)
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

        End Try

    End Sub
    Protected Sub OnBfDSConvDetail(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim ItemId As String
            Dim Grd_ModelMas As DevExpress.Web.ASPxGridView
            Grd_ModelMas = CType(sender, DevExpress.Web.ASPxGridView)
            ItemId = Grd_ModelMas.GetMasterRowKeyValue
            SqlDS_ModelConvDet.SelectParameters("ItemConversionId").DefaultValue = ItemId
            Grd_ModelMas.DataSource = SqlDS_ModelConvDet

        Catch ex As Exception

        End Try
    End Sub
    Protected Sub sb_DetailRecorNo(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewColumnDisplayTextEventArgs)
        Try
            If e.Column.Caption = "S.No" Then
                e.DisplayText = e.VisibleRowIndex.ToString() + 1
            End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub Grd_ModelConversionMas_HtmlRowCreated(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewTableRowEventArgs) Handles Grd_ModelConversionMas.HtmlRowCreated
        Dim gvwPurReceipt As DevExpress.Web.ASPxGridView
        'Dim DS_Report As New DataSet
        gvwPurReceipt = CType(sender, DevExpress.Web.ASPxGridView)
        Try
            Dim aQty As HyperLink = gvwPurReceipt.FindRowCellTemplateControl(e.VisibleIndex, gvwPurReceipt.Columns("VNO"), "HL_Vno")
            '    'If e.GetValue("PRNO") = "NA" Then
            '    '    aQty.Enabled = False
            '    'Else
            If Not e.GetValue("ItemConversionID") Is Nothing Then
                Session("ItemConversionflag") = 1
                aQty.NavigateUrl = "~/admin/AM_Item_Conversion.aspx?id=" & e.GetValue("ItemConversionID")
            End If
            '    'End If
        Catch ex As Exception
            '    lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btn_Export_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            If cboEMode.SelectedValue = 0 Then
                Grd_ModelConversionMas.SettingsDetail.ExportMode = DevExpress.Web.GridViewDetailExportMode.None
            ElseIf cboEMode.SelectedValue = 1 Then
                Grd_ModelConversionMas.SettingsDetail.ExportMode = DevExpress.Web.GridViewDetailExportMode.All
            End If

            If cboExport.SelectedItem.Value = "1" Then
                gvexport_ModelConv.WriteCsvToResponse()
            ElseIf cboExport.SelectedItem.Value = "2" Then
                gvexport_ModelConv.Landscape = True
                gvexport_ModelConv.WritePdfToResponse()
            ElseIf cboExport.SelectedItem.Value = "3" Then
                gvexport_ModelConv.WriteXlsToResponse()
            ElseIf cboExport.SelectedItem.Value = "4" Then
                gvexport_ModelConv.Landscape = True
                gvexport_ModelConv.WriteRtfToResponse()
            End If

        Catch ex As Exception
            'LoadingPanel.ContainerElementID = ""
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Try
            txtDateFrom.Value = "01-Apr-" & Session("finyear")
            txtDateTo.Value = strdatime
            'cboBranch.SelectedValue = Session("BranchID")
            usrctrlIncharge.UsrCtrlText = ""
            usrctrlIncharge.UsrCtrlValue = ""
            usrctrlIncharge.UsrCtrl_AcceptChanges()
            usrctrlSItemName.UsrCtrlText = ""
            usrctrlSItemName.UsrCtrlValue = ""
            usrctrlSItemName.UsrCtrl_AcceptChanges()
            usrctrlDItemName.UsrCtrlText = ""
            usrctrlDItemName.UsrCtrlValue = ""
            usrctrlDItemName.UsrCtrl_AcceptChanges()
            Grd_ModelConversionMas.DetailRows.CollapseAllRows()
            Grd_ModelConversionMas.FilterEnabled = False
            Grd_ModelConversionMas.FilterExpression = ""
            Dim i As Integer
            For i = 0 To Grd_ModelConversionMas.Columns.Count - 1
                Grd_ModelConversionMas.UnGroup(Grd_ModelConversionMas.Columns(i))
            Next
            ExecutiveBranch()
            sb_Load()

            For Each column As GridViewColumn In Grd_ModelConversionMas.Columns
                Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
                If col IsNot Nothing Then
                    For inti As Integer = 0 To Grd_ModelConversionMas.VisibleRowCount - 1
                        Dim value As Object = Grd_ModelConversionMas.GetRowValues(inti, col.FieldName)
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

        End Try

    End Sub
    Protected Sub ExecutiveBranch()
        Try
            Dim BranchId As Int32
            Dim strparam As String = ""
            strparam = dbac.fn_concat("ExeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("empid"), 0)
            dsBranchId = dbac.fn_sp_DataSet("SP_S_ExecBranch", strparam)
            If Not dsBranchId Is Nothing Then
                If dsBranchId.Tables.Count > 0 Then
                    BranchId = dsBranchId.Tables(0).Rows(0)("BranchId")
                    cboBranch.SelectedValue = BranchId
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
End Class
