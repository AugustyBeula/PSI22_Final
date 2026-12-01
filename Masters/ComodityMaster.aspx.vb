Imports System
Imports System.Data
Imports DBAccess.DBAccess
Imports System.Collections
Imports System.Collections.Generic
Imports DevExpress.Web
Partial Class Masters_ComodityMaster
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim dsUR As New DataSet
    Dim dt_tbl As New DataTable

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            sb_Load()
            If Not Page.IsPostBack Then
                sb_ModuleDet()
                sb_Rights()
                db_loaddropdown()
            End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Private Sub db_loaddropdown()
        Try
            Dim ds As DataSet
            Dim stringparam = ""
            Dim lstBrItem As ListItem

            ds = dbac.fn_sp_DataSet("SSP_TaxArea", stringparam)
            If Not ds Is Nothing Then
                dbac.sb_SelectInAssign_SI(ddlTaxArea, "TaxArea", "TaxAreaID", ds.Tables(0))
                lstBrItem = ddlTaxArea.Items.FindByValue("-1")
                lstBrItem.Text = "All"
            End If

        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Public Sub sb_Load()
        DSrcComodityMaster.SelectParameters("TaxAreaID").DefaultValue = ddlTaxArea.SelectedValue
        gvwComodity.DataSource = DSrcComodityMaster
        gvwComodity.DataBind()
    End Sub

    Protected Sub btn_Export_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_Export.Click
        Try
            If cboExport.SelectedItem.Value = "1" Then
                gveCommodityMaster.WriteCsvToResponse()
            ElseIf cboExport.SelectedItem.Value = "2" Then
                gveCommodityMaster.Landscape = True
                gveCommodityMaster.WritePdfToResponse()
            ElseIf cboExport.SelectedItem.Value = "3" Then
                gveCommodityMaster.WriteXlsToResponse()
            ElseIf cboExport.SelectedItem.Value = "4" Then
                gveCommodityMaster.Landscape = True
                gveCommodityMaster.WriteRtfToResponse()
            Else
                'Page.ClientScript.RegisterStartupScript(Me.GetType, "none", "<script>fnvalidateExport();</script>", False)
            End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.COMMODITYMASTER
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
                If (dsUR.Tables("ModulesUserRights1").Rows.Count = 0 And dsUR.Tables("ModulesUserRights2").Rows.Count = 0) Then
                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                ElseIf dsUR.Tables("ModulesUserRights1").Rows.Count > 0 Then
                    If dsUR.Tables("ModulesUserRights1").Rows(0)("VIEW") = 0 Then
                        Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                    Else
                        If dsUR.Tables("ModulesUserRights1").Rows(0)("NEW") = 0 Then
                            gvwComodity.Columns("New").Visible = False
                        Else
                            gvwComodity.Columns("New").Visible = True
                        End If
                        If dsUR.Tables("ModulesUserRights1").Rows(0)("UPDATE") = 0 Then
                            gvwComodity.Columns("Edit").Visible = False
                        Else
                            gvwComodity.Columns("Edit").Visible = True
                        End If
                        If dsUR.Tables("ModulesUserRights1").Rows(0)("DELETE") = 0 Then
                            gvwComodity.Columns("Delete").Visible = False
                        Else
                            gvwComodity.Columns("Delete").Visible = True
                        End If
                    End If
                ElseIf dsUR.Tables("ModulesUserRights2").Rows.Count > 0 Then
                    If dsUR.Tables("ModulesUserRights2").Rows(0)("VIEW") = 0 Then
                        Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                    Else
                        If dsUR.Tables("ModulesUserRights2").Rows(0)("NEW") = 0 Then
                            gvwComodity.Columns("New").Visible = False
                        Else
                            gvwComodity.Columns("New").Visible = True
                        End If
                        If dsUR.Tables("ModulesUserRights2").Rows(0)("UPDATE") = 0 Then
                            gvwComodity.Columns("Edit").Visible = False
                        Else
                            gvwComodity.Columns("Edit").Visible = True
                        End If
                        If dsUR.Tables("ModulesUserRights2").Rows(0)("DELETE") = 0 Then
                            gvwComodity.Columns("Delete").Visible = False
                        Else
                            gvwComodity.Columns("Delete").Visible = True
                        End If
                    End If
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
                'End If
        Catch ex As Exception
            'lblerrmsg.Text = ex.Message
        End Try
    End Sub
End Class
