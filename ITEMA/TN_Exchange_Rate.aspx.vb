Imports System.Data
Partial Class Maintenance_TN_Exchange_Rate
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim ds As New DataSet
    Dim modRights As New ModuleRights
    Dim ArSQL As ArrayList = New ArrayList()
    Dim ArParam As ArrayList = New ArrayList()
    Dim ArTblNm As ArrayList = New ArrayList()
    Dim strparam As String = ""
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If

            sb_ModuleDet()

            If (Not Request.QueryString("id") Is Nothing) Then
                hid_id.Value = Request.QueryString("id").ToString()
            Else
                hid_id.Value = ""
            End If

            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            If (Session("ExchangeRateflag") <> Nothing And hid_id.Value <> "") Then
                hidmode.Value = Session("ExchangeRateflag")
            Else
                hidmode.Value = "0"
            End If

            Me.RegisterStartupScript("Load", "<script language='javascript'>fnload(1);</script>")

            Session("CustSuppIndex") = Nothing
            Session("PurchaseIndex") = Nothing
            Session("SalesIndex") = Nothing
            Session("GeneralIndex") = Nothing
            Session("Stockindex") = Nothing
            Session("Masterindex") = "1"

            Me.RegisterStartupScript("Date", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'" & ConfigurationManager.AppSettings("TransactionId") & "_" & ConfigurationManager.AppSettings("ContentId") & "_txtDate',ifFormat:'dd-M-y',button:'btnDate',singleClick:false});</SCRIPT>")

            txtDate.Text = dbac.fn_LocalDt(Session("timeoffset"))
            hid_Date.Value = dbac.fn_LocalDt(Session("timeoffset"))
            hid_Year.Value = Session("Finyear")



            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))

            If (hid_id.Value <> "" And Session("ExchangeRateflag") <> Nothing) Then
                txtDate.Text = hid_id.Value
                strparam = dbac.fn_concat("Date ", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, hid_id.Value, 0)
                ArSQL.Add("SP_01285_S_ExchangeRate")
                'ArSQL.Add("SP_01286_S_ExchangeRatesLoadtemp")
                ArTblNm.Add("ExRate")
                ArParam.Add(strparam)
                btnLoadAll.Visible = False
            End If

            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

            If Not Page.IsPostBack Then
                hid_GridFormat.Value = dbac.fnFormatGridVer1("GD_ExchangeRate", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
                sb_Rights()
            End If

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_Rights()
        Try
            If (ds.Tables("ModulesUserRights").Rows.Count > 0) Then
                dbac.ModuleName = ds.Tables("ModulesUserRights").Rows(0)("Name")
                Me.Title = ds.Tables("ModulesUserRights").Rows(0)("PageTitle")
            End If
            If Session("isSupervisor") = False Then
                If (ds.Tables("ModulesUserRights1").Rows.Count = 0 And ds.Tables("ModulesUserRights2").Rows.Count = 0) Then
                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                End If
            End If
            Dim HidRights As HiddenField = CType(AMDVC.FindControl("hid_Rights"), HiddenField)
            HidRights.Value = dbac.fn_Get2DTString(ds.Tables("ModulesUserRights"), ds.Tables("ModulesUserRights1"), ds.Tables("ModulesUserRights2"), Session("isSupervisor"))
            Dim strRights As String = HidRights.Value
            Dim arRights = strRights.Split("_")
            Dim strDateRights As String = arRights(ConfigurationManager.AppSettings("dtRightsIndex"))
            If (strDateRights.ToLower = "y") Then
                divdt.Style.Add("Display", "table-cell")
            Else
                divdt.Style.Add("Display", "none")
            End If

            If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.EXCHANGERATE
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub
    Sub sb_SessionClear(ByVal sender As Object, ByVal e As EventArgs) Handles hid_SessionClear.ValueChanged
        Session("ExchangeRateflag") = Nothing
        Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
        hidmode.Value = Session("ExchangeRateflag")
        Session("SessExRateID") = Nothing
        If Not (Session("SessExRate") Is Nothing) Then
            Dim dt As New DataTable
            dt = CType(Session("SessExRate"), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("SessExRate") = dt
        End If
        btnLoadAll.Visible = True
        Me.THIRDLEVEL.gridFill()
        lblGridError.Text = ""
        pnlErrorLbl.Update()
        Me.THIRDLEVEL.sb_ctrlEnable()
        pnlGrid.Update()
    End Sub

    Protected Sub btnLoadAll_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnLoadAll.Click
        Try
            Dim dt As New DataTable
            strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtDate.Text, 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_01286_S_ExchangeRatesLoad", strparam, "LoadAll")
            dt = ds.Tables("LoadAll")
            If dt.Rows.Count > 0 Then
                Session("SessExRate") = dt
                Me.THIRDLEVEL.gridFill()
                lblGridError.Text = ""
                pnlErrorLbl.Update()
                Me.THIRDLEVEL.ExchangeRateDisable()
            Else
                lblGridError.Text = "Exchange Rate Doesn't Existing for this Date"
                pnlErrorLbl.Update()
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
End Class
