Imports System.Data
Imports System.Data.SqlClient
Imports CrystalDecisions.CrystalReports.Engine

Partial Class Reports_RP_ConsolidatedBill
    Inherits System.Web.UI.Page
    Dim crReportDocument As New ReportDocument()
    Dim ds As New System.Data.DataSet
    Dim DSCons As New DSConsolidatedBill
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim alstrSQL As String
    Dim strsql As String
    Dim ReportFileName As String
    Dim strdatime As String
    Dim strfinyear As String
    Dim strFromDate As String
    Dim strToDate As String
    Dim strCurdate As String
    Dim strDateFromTo As String
    Dim strSQLBR As String
    Dim strbrparam As String
    Dim strCompAddress As String = ""
    Dim strPhone As String = ""
    Dim strFax As String = ""
    Dim strEmail As String = ""
    Dim strTIN As String = ""
    Dim strCST As String = ""
    Dim strPhone1 As String = ""
    Dim modRights As New ModuleRights
    Dim dsUR As New DataSet

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        strdatime = dbac.fn_LocalDt(Session("offset"))
        strfinyear = Session("Finyear")

        hidCurrDt.Value = strdatime

        Me.ClientScript.RegisterStartupScript(Me.GetType, "test", "<script language='javascript'>RequestHandlerload();</script>")
        Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
        Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
        Me.btnSearch.Attributes.Add("OnClick", "return fnFromToDateCompare();")
        Me.lblErrMsg.Text = ""
        strdatime = dbac.fn_LocalDt(Session("offset"))

        If Not Page.IsPostBack Then
            sb_ModuleDet()
            sb_Rights()
        End If

        If Not Page.IsPostBack Then
            txtDateFrom.Value = "1-Apr-" & Session("FinYear")

            txtDateTo.Value = strdatime
        End If
        If Not Page.IsPostBack Then
            sb_SetParamValues()

        Else
            Me.sb_SetParamValues()
            sb_FillDataSets()
            sb_LoadReport()
        End If
    End Sub

    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.CONSOLIDATEDBILLSTMT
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

    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        Try
            crReportDocument.Close()
            crReportDocument.Dispose()
            Me.CRVConsolidatedBill = Nothing
            GC.Collect()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub


    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            DSCons.Clear()
           
            Me.sb_SetParamValues()
            sb_FillDataSets()
            sb_LoadReport()

        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Me.txtDateFrom.Value = ""
        Me.txtDateTo.Value = ""
        strFromDate = ""
        strToDate = ""
        txtDateFrom.Value = "1-Apr-" & Session("FinYear")
        txtDateTo.Value = strdatime
        DSCons.Clear()
        Session("ConsolidatedBill") = Nothing
        
        Me.sb_SetParamValues()
        sb_FillDataSets()
        sb_LoadReport()
    End Sub
    Private Sub sb_FillDataSets()

        Try
            alstrSQL = "RP_00139_S_ConsolidatedBill"
            strparam = ""
            strSQLBR = "RP_00166_S_BranchAddress"
            strbrparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
            strparam &= dbac.fn_concat("DateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, CDate(txtDateFrom.Value), 1)
            strparam &= dbac.fn_concat("DateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, CDate(txtDateTo.Value), 1)
            strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
            DSCons.Clear()
            dbac.fn_ReportDataSet(alstrSQL, strparam, DSCons, "ConsolidatedBill")
            dbac.fn_ReportDataSet(strSQLBR, strbrparam, DSCons, "BranchAddress")
            Session("ConsolidatedBill") = DSCons.Tables("ConsolidatedBill")
            Session("BranchAddress") = DSCons.Tables("BranchAddress")


        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Private Sub sb_SetParamValues()


        strFromDate = Format(CDate(txtDateFrom.Value), "dd.MM.yyyy")
        strToDate = Format(CDate(txtDateTo.Value), "dd.MM.yyyy")
        If strFromDate = strToDate Then
            strDateFromTo = "Consolidated Bill Statement on " & strToDate
        Else

            strDateFromTo = "Consolidated Bill Statement from  " & strFromDate & " to " & strToDate

        End If
        
    End Sub
    Private Sub sb_LoadReport()
        Try

            If Not DSCons Is Nothing Then
                If DSCons.Tables("BranchAddress").Rows.Count > 0 Then
                    If Not IsDBNull(DSCons.Tables("BranchAddress").Rows(0)("Address1")) Then strCompAddress = DSCons.Tables("BranchAddress").Rows(0)("Address1")
                    If Not IsDBNull(DSCons.Tables("BranchAddress").Rows(0)("Address2")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                        strCompAddress = strCompAddress & DSCons.Tables("BranchAddress").Rows(0)("Address2")
                    End If
                    If Not IsDBNull(DSCons.Tables("BranchAddress").Rows(0)("City")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                        strCompAddress = strCompAddress & DSCons.Tables("BranchAddress").Rows(0)("City")
                    End If
                    If Not IsDBNull(DSCons.Tables("BranchAddress").Rows(0)("Pincode")) Then
                        If strCompAddress > "" Then strCompAddress = strCompAddress & " - "
                        strCompAddress = strCompAddress & DSCons.Tables("BranchAddress").Rows(0)("Pincode")
                    End If

                    If Not IsDBNull(DSCons.Tables("BranchAddress").Rows(0)("Phone1")) Then
                        strPhone = DSCons.Tables("BranchAddress").Rows(0)("Phone1")
                    End If
                    If Not IsDBNull(DSCons.Tables("BranchAddress").Rows(0)("Phone2")) Then
                        strPhone1 = DSCons.Tables("BranchAddress").Rows(0)("Phone2")
                    End If


                    If Not IsDBNull(DSCons.Tables("BranchAddress").Rows(0)("Fax")) Then strFax = DSCons.Tables("BranchAddress").Rows(0)("Fax")
                    'If Not IsDBNull(DSCons.Tables("BranchAddress").Rows(0)("Email")) Then strEmail = DSCons.Tables("BranchAddress").Rows(0)("Email")
                    If Not IsDBNull(DSCons.Tables("BranchAddress").Rows(0)("TIN")) Then strTIN = DSCons.Tables("BranchAddress").Rows(0)("TIN")
                    If Not IsDBNull(DSCons.Tables("BranchAddress").Rows(0)("CST")) Then strCST = DSCons.Tables("BranchAddress").Rows(0)("CST")
                End If
            End If
            ReportFileName = Server.MapPath(".") & "\ConsolidatedBill.rpt"
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(Session("ConsolidatedBill"))
            crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
            crReportDocument.SetParameterValue("ReportDateTime", strdatime)
            crReportDocument.SetParameterValue("DateFrom", strDateFromTo)
            crReportDocument.SetParameterValue("rpCompAddress", strCompAddress)
            crReportDocument.SetParameterValue("rpCompPhone", strPhone)
            crReportDocument.SetParameterValue("rpCompPhone1", strPhone1)
            crReportDocument.SetParameterValue("rpCompFax", strFax)
            crReportDocument.SetParameterValue("rpCompTIN", strTIN)
            crReportDocument.SetParameterValue("rpCompCST", strCST)

            'CRVConsolidatedBill.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
            'CRVConsolidatedBill.SeparatePages = False

            Me.CRVConsolidatedBill.DataBind()
            Me.CRVConsolidatedBill.ReportSource = crReportDocument

        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try
    End Sub
    
End Class
