Imports System
Imports System.Data
Imports DevExpress.Web
Imports DevExpress.XtraPrinting
Imports DevExpress.Utils

Imports DevExpress.Data.Filtering
Imports DBAccess.DBAccess
Imports DevExpress.Web.Export
Partial Class Reports_RP_SerialNoTracking
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim dsUR As New DataSet
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        ''USP_S_10040_S_SerialNoTracking
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If

            If Not Page.IsPostBack Then
                sb_ModuleDet()
                sb_Rights()
            End If

        Catch ex As Exception

        End Try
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
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.SerialNoTracking
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)

        Dim ArSQL As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim ArTblNm As ArrayList = New ArrayList()
        Dim strparam As String = ""
        modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
        dsUR = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
    End Sub
    Protected Sub filldataset()
        Dim strParm As String = ""
        Try
            SerialNoSqlDataSource.SelectParameters("SerialNo").DefaultValue = Trim(txtSerialNo.Text)
            If cboItem.SelectedIndex <> -1 Then
                If cboItem.SelectedItem.Value > 0 Then
                    SerialNoSqlDataSource.SelectParameters("ItemID").DefaultValue = cboItem.SelectedItem.Value
                End If
            Else
                SerialNoSqlDataSource.SelectParameters("ItemID").DefaultValue = "0"
            End If
            'SerialNoSqlDataSource.SelectParameters("ItemID").DefaultValue = ""
            ''SerialNoSqlDataSource.SelectParameters("ItemID").DefaultValue = cboItem.SelectedItem.Value
            updGrid.Update()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        gvwSerialNo.SettingsText.Title = "SerialNo Tracking Report For Item '" & cboItem.SelectedItem.Text & "' With SerialNo '" & txtSerialNo.Text & "' As On " & dbac.fn_LocalDtTime(Session("offset"))
        gvwSerialNo.Styles.TitlePanel.BackColor = System.Drawing.Color.DarkSlateGray
        filldataset()
        gvwSerialNo.DataBind()
        For Each column As GridViewColumn In gvwSerialNo.Columns
            Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
            If col IsNot Nothing Then
                For inti As Integer = 0 To gvwSerialNo.VisibleRowCount - 1
                    Dim value As Object = gvwSerialNo.GetRowValues(inti, col.FieldName)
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

    End Sub
    ' ''Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    ' ''    filldataset()
    ' ''End Sub
    Protected Sub btn_Export_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_Export.Click
        Try
            ''gvwMonthlyGPM.SettingsDetail.ExportMode = GridViewDetailExportMode.None
            ' ''gweSerialNo.ReportHeader = "SerialNo Tracking Report For Item '" & cboItem.SelectedItem.Text & "' With SerialNo '" & txtSerialNo.Text & "' As On " & dbac.fn_LocalDtTime(Session("offset"))
            Dim strPDFFileName As String = "SerialNoTracking_" & Trim(txtSerialNo.Text) & "_" & Year(dbac.fn_LocalDtTime(Session("offset"))) & Month(dbac.fn_LocalDtTime(Session("offset"))).ToString.PadLeft(2, "0") & Day(dbac.fn_LocalDtTime(Session("offset"))) & "_" & Hour(dbac.fn_LocalDtTime(Session("offset"))) & Minute(dbac.fn_LocalDtTime(Session("offset"))).ToString.PadLeft(2, "0")
            gweSerialNo.FileName = strPDFFileName

            'gweSerialNo.Styles.Header.BackColor = System.Drawing.Color.Red

            If cboExport.SelectedItem.Value = "1" Then
                gweSerialNo.WriteCsvToResponse()
                LoadingPanel.ContainerElementID = ""
            ElseIf cboExport.SelectedItem.Value = "2" Then
                gweSerialNo.Landscape = True
                gweSerialNo.WritePdfToResponse()
            ElseIf cboExport.SelectedItem.Value = "3" Then
                gweSerialNo.WriteXlsToResponse()
            ElseIf cboExport.SelectedItem.Value = "4" Then
                gweSerialNo.Landscape = True
                gweSerialNo.WriteRtfToResponse()
            End If
        Catch ex As Exception
            'LoadingPanel.ContainerElementID = ""
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub hidExportclick_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidExportclick.ValueChanged
        'If cboExport.SelectedItem.Value = "1" Then
        '    'uplMain.Update()
        '    gweSerialNo.WriteCsvToResponse()
        '    LoadingPanel.ContainerElementID = ""
        'ElseIf cboExport.SelectedItem.Value = "2" Then
        '    'gweSerialNo.Landscape = True
        '    gweSerialNo.WritePdfToResponse()
        'ElseIf cboExport.SelectedItem.Value = "3" Then
        '    gweSerialNo.WriteXlsToResponse()
        'ElseIf cboExport.SelectedItem.Value = "4" Then
        '    gweSerialNo.Landscape = True
        '    gweSerialNo.WriteRtfToResponse()
        'End If
    End Sub
    Protected Sub hidSerialLostfocus_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidSerialLostfocus.ValueChanged
        Try
            gvwSerialNo.SettingsText.Title = ""
            sb_FillCombo()
            ScriptManager1.SetFocus(cboItem)
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Private Sub sb_FillCombo()
        Dim dsCombos As DataSet
        Try
            cboItem.Items.Clear()
            lblPartNo.Text = ""
            upnllblpartno.Update()
            SerialNoSqlDataSource.SelectParameters("SerialNo").DefaultValue = ""
            SerialNoSqlDataSource.SelectParameters("ItemID").DefaultValue = "0"
            Dim strparam As String = ""
            If Trim(txtSerialNo.Text) <> "" Then
                strparam = dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Trim(txtSerialNo.Text), 0)
                dsCombos = dbac.fn_sp_DataSetTblNm("USP_S_10041_S_SerialNoItemList", strparam, "Item")

                If Not dsCombos Is Nothing Then
                    'If dsCombos.Tables("Item").Rows.Count > 1 Then
                    dbac.sb_SelectInAssign(cboItem, "Name", "ItemID", dsCombos.Tables("Item"))
                    'End If
                End If
            End If
            updcbo.Update()
            updGrid.Update()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        gvwSerialNo.SettingsText.Title = ""
        txtSerialNo.Text = ""
        cboItem.Items.Clear()
        updcbo.Update()
        cboExport.SelectedIndex = -1
        lblPartNo.Text = ""
        gvwSerialNo.FilterExpression = ""
        upnllblpartno.Update()
        filldataset()
    End Sub
    Protected Sub hidItemChanged_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidItemChanged.ValueChanged
        SerialNoSqlDataSource.SelectParameters("SerialNo").DefaultValue = ""
        SerialNoSqlDataSource.SelectParameters("ItemID").DefaultValue = "0"
        gvwSerialNo.SettingsText.Title = ""
        updGrid.Update()
        Dim dsItem As DataSet
        Dim strparam As String = ""
        If cboItem.SelectedItem.Value <> "-1" Then
            strparam = dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboItem.SelectedItem.Value, 0)
            dsItem = dbac.fn_sp_DataSetTblNm("USP_10042_S_PartNo", strparam, "Item")
            If Not dsItem Is Nothing Then
                If dsItem.Tables("Item").Rows.Count > 0 Then
                    lblPartNo.Text = dsItem.Tables("Item").Rows(0)("PartNo")
                Else
                    lblPartNo.Text = ""
                End If
            Else
                lblPartNo.Text = ""
            End If
        Else
            lblPartNo.Text = ""
        End If
        upnllblpartno.Update()
    End Sub
    Protected Sub gvwSerialNo_CustomJSProperties(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewClientJSPropertiesEventArgs) Handles gvwSerialNo.CustomJSProperties
        e.Properties("cpRowCount") = (CType(sender, ASPxGridView)).VisibleRowCount
    End Sub
    Protected Sub gweSerialNo_RenderBrick(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewExportRenderingEventArgs) Handles gweSerialNo.RenderBrick
        'If e.RowType = GridViewRowType.Header Then
        '    e.BrickStyle.ForeColor = System.Drawing.Color.Red
        'End If
    End Sub
End Class
