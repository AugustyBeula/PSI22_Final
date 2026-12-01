Imports System
Imports System.Data
Imports DBAccess.DBAccess
Imports System.Collections
Imports System.Collections.Generic
Imports DevExpress.Web
Partial Class Masters_OptionSettings
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim dsUR As New DataSet
    Dim dt_tbl As New DataTable
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            sb_Load()

            If Not Page.IsPostBack Then
                For Each column As GridViewColumn In gvwSettings.Columns
                    Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
                    If col IsNot Nothing Then
                        For inti As Integer = 0 To gvwSettings.VisibleRowCount - 1
                            Dim value As Object = gvwSettings.GetRowValues(inti, col.FieldName)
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

            If Not Page.IsPostBack Then
                sb_ModuleDet()
                sb_Rights()
            End If

        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
   

    Public Sub sb_Load()
        gvwSettings.DataSource = DSrcOptions
        gvwSettings.DataBind()
    End Sub

    Protected Sub btn_Export_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_Export.Click
        Try
            If cboExport.SelectedItem.Value = "1" Then
                gveSettingMaster.WriteCsvToResponse()
            ElseIf cboExport.SelectedItem.Value = "2" Then
                gveSettingMaster.Landscape = True
                gveSettingMaster.WritePdfToResponse()
            ElseIf cboExport.SelectedItem.Value = "3" Then
                gveSettingMaster.WriteXlsToResponse()
            ElseIf cboExport.SelectedItem.Value = "4" Then
                gveSettingMaster.Landscape = True
                gveSettingMaster.WriteRtfToResponse()
            Else
                'Page.ClientScript.RegisterStartupScript(Me.GetType, "none", "<script>fnvalidateExport();</script>", False)
            End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.OptionSettings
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
            If Session("IsSupervisor") = False Then
                If (dsUR.Tables("ModulesUserRights2").Rows.Count = 0 And dsUR.Tables("ModulesUserRights2").Rows.Count = 0) Then
                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                Else
                    'If dsUR.Tables("ModulesUserRights2").Rows(0)("NEW") = 0 Then
                    '    gvwComodity.Columns("New").Visible = False
                    'Else
                    '    gvwComodity.Columns("New").Visible = True
                    'End If
                    If dsUR.Tables("ModulesUserRights2").Rows(0)("UPDATE") = 0 Then
                        gvwSettings.Columns("Edit").Visible = False
                    Else
                        gvwSettings.Columns("Edit").Visible = True

                    End If

                    'If dsUR.Tables("ModulesUserRights2").Rows(0)("DELETE") = 0 Then
                    '    gvwComodity.Columns("Delete").Visible = False
                    'Else
                    '    gvwComodity.Columns("Delete").Visible = True
                    'End If
                    If dsUR.Tables("ModulesUserRights2").Rows(0)("VIEW") = 0 Then
                    Else
                        'If dsUR.Tables("ModulesUserRights2").Rows(0)("NEW") = 0 Then
                        '    gvwComodity.Columns("New").Visible = False
                        'Else
                        '    gvwComodity.Columns("New").Visible = True
                        'End If
                        If dsUR.Tables("ModulesUserRights2").Rows(0)("UPDATE") = 0 Then
                            gvwSettings.Columns("Edit").Visible = False
                        Else
                            gvwSettings.Columns("Edit").Visible = True

                        End If

                        'If dsUR.Tables("ModulesUserRights2").Rows(0)("DELETE") = 0 Then
                        '    gvwComodity.Columns("Delete").Visible = False
                        'Else
                        '    gvwComodity.Columns("Delete").Visible = True
                        'End If
                    End If
                    If dsUR.Tables("ModulesUserRights2").Rows(0)("NEW") = 0 Then
                        If dsUR.Tables("ModulesUserRights2").Rows(0)("UPDATE") = 0 Then
                            If dsUR.Tables("ModulesUserRights2").Rows(0)("DELETE") = 0 Then
                                If dsUR.Tables("ModulesUserRights2").Rows(0)("VIEW") = 0 Then
                                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                                End If
                            End If
                        End If
                    End If

                End If
            End If
        Catch ex As Exception
            'lblerrmsg.Text = ex.Message
        End Try
    End Sub
End Class
