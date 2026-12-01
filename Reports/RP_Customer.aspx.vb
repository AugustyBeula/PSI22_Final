Imports System.Data.SqlClient
Imports System.Data
Partial Class Reports_RP_Customer
    Inherits System.Web.UI.Page
    Dim Dscust As New DSCustomer
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim dsUR As New DataSet
    Dim strparam As String
    Dim strSQL As String
    Dim strdatime As String
    Dim CustName As String
    Dim Active As String
    Dim BrName As String

    Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument()
    Private Sub sb_LoadReport()
        Try
            strSQL = "RP_00006_s_Customer"
            '  strparam = dbac.fn_concat("CompanyId", CType(DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Integer), Session("companyid"), 1)
            ' Session("companynm") = "GKTEX"
            strparam = dbac.fn_concat("compname", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, IIf(Session("companynm") = Nothing, "", Session("companynm")), 1)
            strparam &= dbac.fn_concat("repdatetime", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strdatime, 1)
            strparam &= dbac.fn_concat("CustomerName", CType(DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, String), txtCustomer.Text.Trim, 1)

            If (cboBranch.SelectedIndex = 0) Then
                strparam &= dbac.fn_concat("Branch", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            Else
                strparam &= dbac.fn_concat("Branch", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboBranch.SelectedItem.Value, 1)
            End If

            If (cboCategory.SelectedIndex = 0) Then
                strparam &= dbac.fn_concat("Category", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            Else
                strparam &= dbac.fn_concat("Category", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, cboCategory.SelectedItem.Value, 1)
            End If

            If (cboStatus.SelectedIndex = 0) Then
                strparam &= dbac.fn_concat("IsActive", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 0)
            Else
                strparam &= dbac.fn_concat("IsActive", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboStatus.SelectedItem.Value, 0)
            End If

            ' Dim ds As New System.Data.DataSet
            Dscust.Clear()
            Dim ReportFileName As String
            dbac.fn_ReportDataSet(strSQL, strparam, Dscust, "mCustomers")

            ReportFileName = Server.MapPath(".") & "\Customer.rpt"
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(Dscust)
            crReportDocument.SetParameterValue("CustName", CustName)
            crReportDocument.SetParameterValue("Status", Active)
            crReportDocument.SetParameterValue("BrName", BrName)
            CustomerReportViewer.DataBind()
            CustomerReportViewer.ReportSource = crReportDocument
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

                Me.db_loaddropdown()
                dbac.sb_SelectInList(cboBranch, -1)
                dbac.sb_SelectInList(cboCategory, -1)
                dbac.sb_SelectInList(cboStatus, -1)
                sb_setparameter()
            End If
            sb_setparameter()
            sb_LoadReport()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    'Govind
#Region "Rights"
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.CUSTOMER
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
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
#End Region
    Private Sub db_loaddropdown()
        Try
            Dim ds As DataSet
            Dim stringparam As String = ""
            ds = dbac.fn_sp_DataSet("SP_00014_s_Customer", stringparam)
            If Not ds Is Nothing Then
                dbac.sb_SelectInAssign(cboBranch, "name", "BranchID", ds.Tables(0))
                dbac.sb_SelectInList(cboBranch, -1)

                dbac.sb_SelectInAssign(cboCategory, "Category", "Category", ds.Tables(1))
                dbac.sb_SelectInList(cboCategory, -1)
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Try
            Dscust.Clear()
            txtCustomer.Text = ""
            dbac.sb_SelectInList(cboStatus, -1)
            dbac.sb_SelectInList(cboBranch, 0)
            dbac.sb_SelectInList(cboCategory, 0)
            sb_setparameter()
            sb_LoadReport()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            Dscust.Clear()
            sb_setparameter()
            sb_LoadReport()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub cboBranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboBranch.SelectedIndexChanged
        Try
            Dscust.Clear()
            sb_setparameter()
            sb_LoadReport()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub cboStatus_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboStatus.SelectedIndexChanged
        Try
            Dscust.Clear()
            sb_setparameter()
            sb_LoadReport()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub cboCategory_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboCategory.SelectedIndexChanged
        Try
            Dscust.Clear()
            sb_setparameter()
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
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub sb_setparameter()
        If Me.cboBranch.SelectedItem.Value = -1 Then
            BrName = "All"
        Else
            BrName = cboBranch.SelectedItem.Text
        End If

        If Me.cboStatus.SelectedItem.Value = -1 Then

            Active = "All"
        Else
            Active = cboStatus.SelectedItem.Text
        End If
        If Me.txtCustomer.Text = "" Then
            CustName = "All"
        Else
            CustName = Me.txtCustomer.Text
        End If



    End Sub
End Class
