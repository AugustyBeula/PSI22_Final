Imports System.Data.SqlClient
Imports System.Data

Partial Class Reports_RP_Items
    Inherits System.Web.UI.Page
    Dim DsItem As New DSItems
    Dim DsItemProp As New DSItemProperties
    Dim DsItemAtt As New DSItemAttributes
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim dsUR As New DataSet
    Dim strparam As String
    Dim strSQL As String
    Dim strSQLItem As String
    Dim strSQLProp As String
    Dim strSQLAtt As String
    Dim strdatime As String
    Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument()
    Private Sub sb_LoadReport()
        Try
            strSQLItem = "RP_00018_S_Items"
            strSQLProp = "RP_00019_S_ItemProperties"
            strSQLAtt = "RP_00020_S_ItemAttibutes"

            '  strparam = dbac.fn_concat("CompanyId", CType(DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Integer), Session("companyid"), 1)
            'Session("companynm") = "GKTEX"
            strparam = dbac.fn_concat("compname", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Session("companynm"), 1)
            strparam &= dbac.fn_concat("repdatetime", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strdatime, 1)
            strparam &= dbac.fn_concat("ItemCode", CType(DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, String), txtItemCode.Text.Trim, 1)
            strparam &= dbac.fn_concat("ItemName", CType(DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, String), txtItemName.Text.Trim, 1)

            If (cboPropertyGroup.SelectedItem.Value = "-1") Then
                strparam &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 0)
            Else
                strparam &= dbac.fn_concat("PropertyGroup", CType(DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, String), CType(cboPropertyGroup.SelectedItem.Text, String), 0)
            End If

            Dim ReportFileName As String

            DsItem.Clear()
            DsItemProp.Clear()
            DsItemAtt.Clear()

            dbac.fn_ReportDataSet(strSQLItem, strparam, DsItem, "RP_00018_S_Items")
            dbac.fn_ReportDataSet(strSQLProp, "@ItemId$200$1", DsItemProp, "RP_00019_S_ItemProperties")
            dbac.fn_ReportDataSet(strSQLAtt, "@ItemId$200$1", DsItemAtt, "RP_00020_S_ItemAttibutes")


            ReportFileName = Server.MapPath(".") & "\Items.rpt"
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(DsItem)
            crReportDocument.Subreports("ItemProperties.rpt").SetDataSource(DsItemProp)
            crReportDocument.Subreports("ItemAttributes.rpt").SetDataSource(DsItemAtt)
            CustomerReportViewer.ReportSource = crReportDocument
            crReportDocument.VerifyDatabase()
            CustomerReportViewer.DataBind()
            CustomerReportViewer.RefreshReport()
            'CustomerReportViewer.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
            'CustomerReportViewer.SeparatePages = False
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            strdatime = dbac.fn_LocalDt(Session("offset"))
            If Not Page.IsPostBack Then
                sb_ModuleDet()
                sb_Rights()

                db_loaddropdown()
                dbac.sb_SelectInList(cboPropertyGroup, -1)
                btnClear_Click(sender, e)
            End If
            sb_LoadReport()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    'Govind
#Region "Rights"
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.ITEM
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
                If (dsUR.Tables("ModulesUserRights1").Rows.Count = 0 And dsUR.Tables("ModulesUserRights2").Rows.Count > 0) Then
                    If (dsUR.Tables("ModulesUserRights2").Rows(0)("Report") = 0) Then
                        Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                    End If
                End If

                If (dsUR.Tables("ModulesUserRights2").Rows.Count = 0 And dsUR.Tables("ModulesUserRights1").Rows.Count > 0) Then
                    If (dsUR.Tables("ModulesUserRights1").Rows(0)("Report") = 0) Then
                        Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                    End If
                End If
            End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
#End Region

    Private Sub db_loaddropdown()
        Try
            Dim ds As DataSet
            Dim stringparam = ""
            ds = dbac.fn_sp_DataSet("sp_00521_S_PropertyGroup", stringparam)
            If Not ds Is Nothing Then
                dbac.sb_SelectInAssign(cboPropertyGroup, "PropertyGroup", "PropertyGroup", ds.Tables(0))
                dbac.sb_SelectInList(cboPropertyGroup, -1)
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Try
            DsItem.Clear()
            DsItemProp.Clear()
            DsItemAtt.Clear()
            txtItemCode.Text = ""
            dbac.sb_SelectInList(cboPropertyGroup, -1)
            sb_LoadReport()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            DsItem.Clear()
            DsItemProp.Clear()
            DsItemAtt.Clear()
            sb_LoadReport()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub cboPropertyGroup_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboPropertyGroup.SelectedIndexChanged
        Try
            DsItem.Clear()
            DsItemProp.Clear()
            DsItemAtt.Clear()
            sb_LoadReport()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        Try
            crReportDocument.Close()
            crReportDocument.Dispose()

            GC.Collect()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
End Class