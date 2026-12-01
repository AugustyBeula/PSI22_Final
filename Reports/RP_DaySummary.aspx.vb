Imports System.Data.SqlClient
Imports CrystalDecisions.CrystalReports.Engine
Imports System.Data
Imports System.Data.OleDb
Imports DBAccess.DBAccess

Partial Class Reports_RP_DaySummary
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim strSQL As String
    Dim ostrdateTime As String
    Dim DSDaySum As New DSDaySummary
    Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument()
    Dim strItemName As String
    Dim strPGroup As String
    Dim strPartNo As String
    Dim strBranch As String
    Dim strStockPoint As String
    Dim modRights As New ModuleRights
    Dim dsUR As New DataSet

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If

            Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDtFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDtFrom',ifFormat:'dd-M-y',button:'btnDtFrom',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDtTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDtTo',ifFormat:'dd-M-y',button:'btnDtTo',singleClick:false});</SCRIPT>")

            Page.Title = "Day Summary Report"
            lblTitle.Text = "Day Summary Report"
            lblerrmsg.Text = ""

            DSDaySum = New DSDaySummary
            ostrdateTime = dbac.fn_LocalDt(Session("offset"))

            If Not Page.IsPostBack Then
                sb_ModuleDet()
                sb_Rights()
            End If

            If Not Page.IsPostBack Then
                Call db_loaddropdown()
                cboBranch.SelectedValue = Session("branchid")
                txtDtFrom.Value = ostrdateTime
                txtDtTo.Value = ostrdateTime
            Else
                If DaySummary.Visible = True Then
                    FillDataSet()
                    sb_LoadReport()
                End If
            End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.DAILYSUMMARYREPORT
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

    Private Sub sb_LoadReport()
        Try
            Dim strTitle As String = ""
            Dim strTable As String

            Dim ReportFileName As String

            If cboBranch.SelectedItem.Text <> "" Then
                strBranch = cboBranch.SelectedItem.Text
            Else
                strBranch = "All"
            End If

            ReportFileName = ""

            ReportFileName = Server.MapPath(".") & "\DaySummary.rpt"

            'Session("companynm") = "MEHALA SALES CORPORATION"
            strTable = "DaySummary"

            crReportDocument.Load(ReportFileName)
            DSDaySum = Session("DSDaySum")
            If Not DSDaySum Is Nothing Then
                Dim strCompAddress As String = ""
                If Not Session("strCompAddress") Is Nothing Then strCompAddress = Session("strCompAddress")

                crReportDocument.SetDataSource(DSDaySum.Tables(strTable))
                crReportDocument.SetParameterValue("CompName", Session("companynm"))
                crReportDocument.SetParameterValue("RepDateTime", ostrdateTime)
                strTitle = "Day Summary Report"
                crReportDocument.SetParameterValue("RepTitle", strTitle)
                crReportDocument.SetParameterValue("RepFromDate", txtDtFrom.Value)
                crReportDocument.SetParameterValue("RepToDate", IIf(txtDtTo.Value = "", txtDtFrom.Value, txtDtTo.Value))
                crReportDocument.SetParameterValue("Branch", strBranch)

                If cboBranch.SelectedValue <> "-1" Then
                    crReportDocument.SetParameterValue("IsMultiBranch", False)
                Else
                    crReportDocument.SetParameterValue("IsMultiBranch", True)
                End If
                crReportDocument.SetParameterValue("rpCompAddress", strCompAddress)

                DaySummary.ReportSource = crReportDocument
                DaySummary.DataBind()
                'DaySummary.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
                'DaySummary.SeparatePages = False
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Private Sub db_loaddropdown()
        Try
            Dim ds As DataSet
            Dim stringparam = ""
            ds = dbac.fn_sp_DataSet("SP_00050_S_Branches", stringparam)
            If Not ds Is Nothing Then
                dbac.sb_SelectInAssign_SI(cboBranch, "name", "BranchID", ds.Tables(0))
                cboBranch.Items(0).Text = "All"
            End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Private Sub FillDataSet()
        Try
            Dim ReportFileName As String
            Dim strTable As String = ""

            strparam = ""
            ReportFileName = ""

            If IsDate(txtDtFrom.Value) Then
                strparam &= dbac.fn_concat("FromDate", EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", txtDtFrom.Value), 1)
            Else
                strparam &= dbac.fn_concat("FromDate", EnumDbtype.DbTypeDBDate, Date.Today.ToString("dd-MMM-yyyy"), 1)
            End If

            If IsDate(txtDtTo.Value) Then
                strparam &= dbac.fn_concat("ToDate", EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", txtDtTo.Value), 1)
            Else
                strparam &= dbac.fn_concat("ToDate", EnumDbtype.DbTypeDBDate, Date.Today.ToString("dd-MMM-yyyy"), 1)
            End If

            If cboBranch.SelectedItem.Value <> -1 Then
                strparam &= dbac.fn_concat("BranchID", CType(EnumDbtype.DbTypeInteger, Integer), cboBranch.SelectedItem.Value, 0)
            Else
                strparam &= dbac.fn_concat("BranchID", CType(EnumDbtype.DbTypeInteger, Integer), "", 0)
            End If

            'Session("companynm") = "MEHALA SALES CORPORATION"

            strTable = "DaySummary"
            strSQL = "RP_00154_S_DaySummary"

            DSDaySum.Clear()
            dbac.fn_ReportDataSet(strSQL, strparam, DSDaySum, strTable)
            Session("DSDaySum") = DSDaySum

            Dim dsCompanyInfo As New DataSet
            strparam = dbac.fn_concat("ID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("companyid"), 1)
            strparam &= dbac.fn_concat("IsBranch", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, IIf(cboBranch.SelectedValue = -1, 0, cboBranch.SelectedValue), 0)
            dsCompanyInfo = dbac.fn_sp_DataSet("RP_FA_00003_S_Companies", strparam)

            Session("strCompAddress") = Nothing

            If Not dsCompanyInfo Is Nothing Then
                If dsCompanyInfo.Tables.Count > 0 Then
                    If dsCompanyInfo.Tables(0).Rows.Count > 0 Then
                        With dsCompanyInfo.Tables(0)
                            If Not IsDBNull(.Rows(0)("Address1")) And Not IsDBNull(.Rows(0)("Address2")) Then
                                Session("strCompAddress") = .Rows(0)("Address1") & ", " & .Rows(0)("Address2")
                            ElseIf Not IsDBNull(.Rows(0)("Address1")) Then
                                Session("strCompAddress") = .Rows(0)("Address1")
                            ElseIf Not IsDBNull(.Rows(0)("Address1")) Then
                                Session("strCompAddress") = .Rows(0)("Address2")
                            End If

                            If Not IsDBNull(.Rows(0)("City")) Then
                                Session("strCompAddress") &= IIf(Not Session("strCompAddress") Is Nothing, ", ", "") & .Rows(0)("City")
                            End If

                            If Not IsDBNull(.Rows(0)("PinCode")) Then
                                Session("strCompAddress") &= IIf(Not Session("strCompAddress") Is Nothing, " - ", "") & .Rows(0)("PinCode")
                            End If
                        End With
                    End If
                End If
            End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Try
            cboBranch.SelectedValue = Session("BranchId")
            txtDtFrom.Value = ostrdateTime
            txtDtTo.Value = ostrdateTime

            DaySummary.ReportSource = Nothing
            DaySummary.DataBind()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            DaySummary.Visible = True
            Call FillDataSet()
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

    Protected Overrides Sub Finalize()
        MyBase.Finalize()
    End Sub

    Protected Sub btnGenerate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGenerate.Click
        Dim Cmd As New OleDbCommand
        Dim Conn As New OleDbConnection

        Try
            DaySummary.Visible = False
            Conn.ConnectionString = ConfigurationManager.AppSettings("ConnectionInfo")
            Conn.Open()
            Cmd.Connection = Conn
            Cmd.CommandTimeout = "1000000"
            Cmd.CommandType = CommandType.StoredProcedure
            Cmd.CommandText = "RP_00153_U_DaySummary"

            Cmd.Parameters.Add("@FromDate", OleDbType.DBDate).Value = txtDtFrom.Value
            Cmd.Parameters.Add("@ToDate", OleDbType.DBDate).Value = txtDtTo.Value

            Cmd.ExecuteNonQuery()

            lblerrmsg.Text = "Records generated successfully."
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
End Class