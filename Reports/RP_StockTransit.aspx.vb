Imports System.Data.SqlClient
Imports System.Data
Imports CrystalDecisions.CrystalReports.Engine

Partial Class Reports_RP_StockTransit
    Inherits System.Web.UI.Page
    Dim crReportDocument As New ReportDocument()
    Dim ds As New System.Data.DataSet
    Dim DSStockTransit As New DSStockTransit
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim dsUR As New DataSet
    Dim strparam As String
    Dim alstrSQL As String
    Dim strsql As String
    Dim ReportFileName As String
    Dim strdatime As String
    Dim strfinyear As String
    Dim strFromDate As String
    Dim strToDate As String
    Dim strFromBranch As String
    Dim strToBranch As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        strdatime = dbac.fn_LocalDt(Session("offset"))
        strfinyear = Session("Finyear")

        hidCurrDt.Value = strdatime

        Me.ClientScript.RegisterStartupScript(Me.GetType(), "test", "<script language='javascript'>RequestHandlerload();</script>")
        
        Me.lblErrMsg.Text = ""
        strdatime = dbac.fn_LocalDt(Session("offset"))
        If Not Page.IsPostBack Then
            sb_ModuleDet()
            sb_Rights()

            sb_loaddropdown()
        Else
            Me.sb_SetParamValues()
            sb_FillDataSets()
            sb_LoadReport()
        End If
        If Session("isSupervisor") = True Then
            cboFromBranch.Enabled = True
        Else
            cboFromBranch.Enabled = False
        End If

        

    End Sub
    'Govind
#Region "Rights"
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.STOCKOUTTRANSIT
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
    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        Try
            crReportDocument.Close()
            crReportDocument.Dispose()
            Me.StockTransit = Nothing
            GC.Collect()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub


    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            DSStockTransit.Clear()
            
            Me.sb_SetParamValues()
            sb_FillDataSets()
            sb_LoadReport()

        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
       
        DSStockTransit.Clear()
        cboFromBranch.SelectedValue = Session("BranchID")
        cboToBranch.SelectedIndex = 0
      
        crReportDocument = Nothing
        StockTransit.ReportSource = crReportDocument

    End Sub
    Private Sub sb_FillDataSets()

        Try
            


            alstrSQL = "RP_00175_S_StockTransit"

            strparam = ""
            If cboFromBranch.SelectedIndex = 0 Then
                strparam &= dbac.fn_concat("FromBranch", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            Else
                strparam &= dbac.fn_concat("FromBranch", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboFromBranch.SelectedItem.Value, 1)
            End If
            If cboToBranch.SelectedIndex = 0 Then
                strparam &= dbac.fn_concat("ToBranch", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            Else
                strparam &= dbac.fn_concat("ToBranch", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboToBranch.SelectedItem.Value, 1)
            End If

            strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("Finyear"), 0)
            DSStockTransit.Clear()
            dbac.fn_ReportDataSet(alstrSQL, strparam, DSStockTransit, "StockTransit")
            Session("StockTransit") = DSStockTransit.Tables("StockTransit")


        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try
    End Sub
    Private Sub sb_SetParamValues()


        If cboFromBranch.SelectedIndex = 0 Then
            strFromBranch = "From Branch : All"
        Else
            strFromBranch = "From Branch : " & cboFromBranch.SelectedItem.Text
        End If
        If cboToBranch.SelectedIndex = 0 Then
            strToBranch = "To Branch : All"
        Else
            strToBranch = "To Branch : " & cboToBranch.SelectedItem.Text
        End If







    End Sub
    Private Sub sb_LoadReport()
        Try

            ReportFileName = Server.MapPath(".") & "\StockTransit.rpt"
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(Session("StockTransit"))
            crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
            crReportDocument.SetParameterValue("RepDateTime", strdatime)
            crReportDocument.SetParameterValue("Title", "Stock In - Transit(Outward)")
            crReportDocument.SetParameterValue("FromBranch", strFromBranch)
            crReportDocument.SetParameterValue("ToBranch", strToBranch)
            StockTransit.DataBind()
            Me.StockTransit.ReportSource = crReportDocument
            'StockTransit.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
            'StockTransit.SeparatePages = False
        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try
    End Sub
    Sub sb_loaddropdown()
        Dim stringparam As String
        Dim ds As New DataSet
        ds = dbac.fn_sp_DataSet("RP_00176_S_Branch", "")
        If Not ds Is Nothing Then
            dbac.sb_SelectInAssign(cboFromBranch, "Name", "BranchID", ds.Tables(0))
            dbac.sb_SelectInList(Me.cboFromBranch, -1)
            dbac.sb_SelectInAssign(cboToBranch, "Name", "BranchID", ds.Tables(0))
            dbac.sb_SelectInList(Me.cboToBranch, -1)
            cboFromBranch.SelectedValue = Session("BranchID")
            cboToBranch.Items(0).Text = "All"
            cboFromBranch.Items(0).Text = "All"


        End If
    End Sub
End Class
