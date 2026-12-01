Imports System.Data
Imports CrystalDecisions.CrystalReports.Engine
Partial Class Reports_FA_RP_FA_Registers
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim strparam As String
    Dim crReportDocument As New ReportDocument()
    Dim ReportFileName As String
    Dim dsRegisters As New DS_FA_Registers
    Dim strfinyear As String
    Dim strCompAddress As String = ""
    Dim strPhone1 As String = ""
    Dim strFax As String = ""
    Dim strEmail As String = ""
    Dim strTIN As String = ""
    Dim strSQL As String
    Dim ostrdateTime As String
    Dim odteFrom As Date
    Dim odteTo As Date
    Dim dsBL As New DSBooksAndLedgers
    Dim strCST As String = ""
    Dim strPhone2 As String = ""
    Dim ds As New DataSet
    Dim Month As String
    Dim strParamVoucherType As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            If Not Session("FinYear") Is Nothing Then
                hidFinStartDate.Value = Format(DateSerial(Session("FinYear"), 4, 1), "dd-MMM-yyyy")
                hidFinEndDate.Value = Format(DateSerial(Session("FinYear") + 1, 3, 31), "dd-MMM-yyyy")
            End If

            Me.ClientScript.RegisterStartupScript(Me.GetType(), "test", "<script language='javascript'>RequestHandlerload();</script>")
            Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
            Me.btnSearch.Attributes.Add("OnClick", "return fnValidate();")

            If Not Page.IsPostBack Then
                txtDateFrom.Value = hidFinStartDate.Value
                txtDateTo.Value = hidFinEndDate.Value

                sb_ModuleDet()

                Dim ArSQL As ArrayList = New ArrayList()
                Dim ArParam As ArrayList = New ArrayList()
                Dim ArTblNm As ArrayList = New ArrayList()
                Dim strparam As String = ""
                modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
                ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
                sb_Rights()

                sb_FillCombo()

                cboBranch.SelectedValue = Session("BranchID")
                If (Session("isSupervisor") = False) Then cboBranch.Enabled = False
            Else
                sb_LoadReport()
            End If

            'Session("purreceipttflag") = 1
            'Session("PurchaseBillflag") = 1
            'Session("PurchaseReturnflag") = 1
            'Session("Paymentflag") = 1
            'Session("invoiceflag") = 1
            'Session("SalesReturnflag") = 1
            'Session("Receiptflag") = 1
            'Session("StockInBflag") = 1
            'Session("SOBranchflag") = 1
            'Session("Voucherflag") = 1
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Sub sb_Rights()
        Try
            If (ds.Tables("ModulesUserRights").Rows.Count > 0) Then
                dbac.ModuleName = ds.Tables("ModulesUserRights").Rows(0)("Name")
                Me.Title = ds.Tables("ModulesUserRights").Rows(0)("PageTitle")
            End If
            If (Session("isSupervisor") = False) Then
                If (ds.Tables("ModulesUserRights1").Rows.Count = 0 And ds.Tables("ModulesUserRights2").Rows.Count = 0) Then
                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                End If
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.FA_REGISTERS
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub

    Private Sub sb_FillCombo()
        Dim dsCombos As DataSet
        Dim alSQL As New ArrayList
        Dim alParam As New ArrayList
        Dim alTblNm As New ArrayList
        Try
            alSQL.Add("RP_FA_00002_S_VoucherTypes")
            alParam.Add("")
            alTblNm.Add("VoucherTypes")

            alSQL.Add("SP_FA_01041_S_Branch")
            alParam.Add("")
            alTblNm.Add("Branches")
            dsCombos = dbac.fn_sp_DataSetTblNm(alSQL, alParam, alTblNm)
            If Not dsCombos Is Nothing Then
                dbac.sb_SelectInAssign(cboVoucherTypes, "Name", "FA_VoucherTypeID", dsCombos.Tables("VoucherTypes"))
                dbac.sb_SelectInAssign(cboBranch, "Name", "FA_BranchID", dsCombos.Tables("Branches"))
                Dim lstItem As ListItem = cboVoucherTypes.Items.FindByValue("-1")

                If Not lstItem Is Nothing Then
                    cboVoucherTypes.Items.Remove(lstItem)
                    cboBranch.Items.Remove(lstItem)

                    lstItem.Text = "All"

                    cboVoucherTypes.Items.Insert(0, lstItem)
                    cboBranch.Items.Insert(0, lstItem)
                End If
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Private Sub sb_LoadReport()
        Try
            Dim StrMonth As String = ""
            Dim strParamVoucherType As String = ""

            If Session("DS_Registers") Is Nothing Then Exit Sub

            dsRegisters = Session("DS_Registers")

            If Not dsRegisters Is Nothing Then
                If cboReportType.SelectedValue = -1 Then
                    ReportFileName = Server.MapPath(".") & "\rptFA_Registers-new.rpt"
                Else
                    ReportFileName = Server.MapPath(".") & "\rptFA_RegistersWithCashTrans-new.rpt"
                End If

                strCompAddress = IIf(Session("strCompAddress") Is Nothing, "", Session("strCompAddress"))
                strPhone1 = IIf(Session("strPhone1") Is Nothing, "", Session("strPhone1"))
                strPhone2 = IIf(Session("strPhone2") Is Nothing, "", Session("strPhone2"))
                strFax = IIf(Session("strFax") Is Nothing, "", Session("strFax"))
                strTIN = IIf(Session("strTIN") Is Nothing, "", Session("strTIN"))
                strCST = IIf(Session("strCST") Is Nothing, "", Session("strCST"))

                Dim strFromDate, strToDate As String
                strFromDate = txtDateFrom.Value
                strToDate = txtDateTo.Value
                If strFromDate = "" Then strFromDate = hidFinStartDate.Value
                If strToDate = "" Then strToDate = hidFinEndDate.Value

                crReportDocument.Load(ReportFileName)
                crReportDocument.SetDataSource(dsRegisters.Tables("dtRegisters"))

                If cboReportType.SelectedValue <> -1 Then
                    crReportDocument.Subreports("rptCashClosingBalance").SetDataSource(dsRegisters.Tables("dtCashClosingBalance"))
                End If

                If ddlmonth.SelectedValue = "-1" Then
                    StrMonth = "All"
                Else
                    StrMonth = ddlmonth.SelectedItem.Text
                End If

                strParamVoucherType = "All"
                If cboVoucherTypes.Items.Count > 0 Then
                    strParamVoucherType = cboVoucherTypes.SelectedItem.Text
                End If

                crReportDocument.SetParameterValue("compname", IIf(Session("companynm") = Nothing, "", Session("companynm")))
                crReportDocument.SetParameterValue("rpCompAddress", strCompAddress)
                crReportDocument.SetParameterValue("rpCompPhone", strPhone1)
                crReportDocument.SetParameterValue("rpCompPhone1", strPhone2)
                crReportDocument.SetParameterValue("rpCompFax", strFax)
                crReportDocument.SetParameterValue("rpCompTIN", strTIN)
                crReportDocument.SetParameterValue("rpCompCST", strCST)
                crReportDocument.SetParameterValue("rpDate", Format(CDate(strFromDate), "dd/MM/yyyy") & IIf(CDate(strFromDate) <> CDate(strToDate), " to " & Format(CDate(strToDate), "dd/MM/yyyy"), ""))
                crReportDocument.SetParameterValue("rpCashBalancing", IIf(cboCashBalancing.SelectedValue = -1, "All", cboCashBalancing.SelectedItem.Text))
                crReportDocument.SetParameterValue("rpVoucherType", IIf(cboVoucherTypes.SelectedValue = -1, "General", cboVoucherTypes.SelectedItem.Text))
                crReportDocument.SetParameterValue("rpBranch", cboBranch.SelectedItem.Text)
                crReportDocument.SetParameterValue("rpFinYear", Session("FinYear"))
                crReportDocument.SetParameterValue("Month", StrMonth)
                crReportDocument.SetParameterValue("strParamVoucherType", strParamVoucherType)
                crvRegisters.ReportSource = crReportDocument

                crvRegisters.DataBind()
                'crvRegisters.SeparatePages = False
                'crvRegisters.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            Dim dsCompanyInfo As New DataSet
            strparam = dbac.fn_concat("FA_VoucherTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(cboVoucherTypes.SelectedValue = -1, "", cboVoucherTypes.SelectedValue), 1)
            strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
            strparam &= dbac.fn_concat("DateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDate, IIf(txtDateFrom.Value = "", hidFinStartDate.Value, txtDateFrom.Value), 1)
            strparam &= dbac.fn_concat("DateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDate, IIf(txtDateTo.Value = "", hidFinEndDate.Value, txtDateTo.Value), 1)
            strparam &= dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Session("companyid"), 1)
            strparam &= dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(cboBranch.SelectedValue = -1, "", cboBranch.SelectedValue), 1)
            strparam &= dbac.fn_concat("BalancingType", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, IIf(cboCashBalancing.SelectedValue = -1, "", cboCashBalancing.SelectedValue), 1)
            strparam &= dbac.fn_concat("SeparetedCashTrans", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, IIf(cboReportType.SelectedValue = -1, "", cboReportType.SelectedValue), 0)

            If Not dsRegisters Is Nothing Then
                If dsRegisters.Tables.Count > 0 Then
                    dsRegisters.Tables("dtRegisters").Rows.Clear()
                    dsRegisters.Tables("dtCashClosingBalance").Rows.Clear()
                End If
            End If
            dbac.fn_ReportDataSet("RP_FA_00001_Registers", strparam, dsRegisters, "dtRegisters")

            If cboReportType.SelectedValue <> -1 Then
                strparam = dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Session("companyid"), 1)
                strparam &= dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(cboBranch.SelectedValue = -1, "", cboBranch.SelectedValue), 1)
                strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
                strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDate, IIf(txtDateTo.Value = "", hidFinEndDate.Value, txtDateTo.Value), 1)
                strparam &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                strparam &= dbac.fn_concat("VoucherTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                strparam &= dbac.fn_concat("FA_LedgerTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                strparam &= dbac.fn_concat("Basic_FA_LedgerTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1)
                strparam &= dbac.fn_concat("LAIE", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, "", 1)
                strparam &= dbac.fn_concat("IsOpening", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 0)

                dbac.fn_ReportDataSet("RP_FA_00004_RegistersCashBalance", strparam, dsRegisters, "dtCashClosingBalance")
            End If

            strparam = dbac.fn_concat("ID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("companyid"), 1)
            strparam &= dbac.fn_concat("IsBranch", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, IIf(cboBranch.SelectedValue = -1, 0, cboBranch.SelectedValue), 0)
            dsCompanyInfo = dbac.fn_sp_DataSet("RP_FA_00003_S_Companies", strparam)

            Session("strCompAddress") = Nothing
            Session("strPhone1") = Nothing
            Session("strFax") = Nothing
            Session("strTIN") = Nothing
            Session("strCST") = Nothing
            Session("strPhone2") = Nothing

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

                            'If Not IsDBNull(.Rows(0)("Phone1")) Then Session("strPhone1") = .Rows(0)("Phone1")
                            'If Not IsDBNull(.Rows(0)("Phone2")) Then Session("strPhone2") = .Rows(0)("Phone2")
                            'If Not IsDBNull(.Rows(0)("Fax")) Then Session("strFax") = .Rows(0)("Fax")
                            'If Not IsDBNull(.Rows(0)("TIN")) Then Session("strTIN") = .Rows(0)("TIN")
                            'If Not IsDBNull(.Rows(0)("CST")) Then Session("strCST") = .Rows(0)("CST")

                        End With
                    End If
                End If
            End If

            Session("DS_Registers") = dsRegisters
            sb_LoadReport()

            'From Register report page date view in voucher form 19-Sep-2017
            Session("Voucherflag") = 1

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
    Private Sub SetDefaultDate()
        odteFrom = "01-Apr-" & Session("FinYear")
        'If Year(CDate(ostrdateTime)) <> Session("FinYear") Then
        odteTo = "31-Mar-" & Session("FinYear") + 1
        'Else
        'odteTo = ostrdateTime
        'End If
        txtDateFrom.Value = odteFrom.ToString("dd-MMM-yyyy")
        txtDateTo.Value = odteTo.ToString("dd-MMM-yyyy")
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        txtDateFrom.Value = hidFinStartDate.Value
        txtDateTo.Value = hidFinEndDate.Value
        cboVoucherTypes.SelectedValue = -1
        cboReportType.SelectedValue = -1
        cboCashBalancing.SelectedValue = -1
        cboBranch.SelectedValue = "1"
        ddlmonth.SelectedValue = "-1"
        Session("DS_Registers") = Nothing
        crReportDocument = Nothing
        crvRegisters.ReportSource = Nothing
        lblerrmsg.Text = ""
    End Sub

    Protected Sub ddlmonth_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlmonth.SelectedIndexChanged
        Try
            Dim strparam = ""
            Dim dsDate As New DataSet
            If UCase(ddlmonth.SelectedItem.Text) = UCase("Select") Then
                SetDefaultDate()
            Else
                Dim strdate As String = "01-" + ddlmonth.SelectedItem.Text + "-" + Session("FinYear").ToString
                strparam &= dbac.fn_concat("Ason", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strdate, 0)
                strSQL = "SP_20367_S_StartEndMonth"
                dsDate = dbac.fn_sp_DataSet(strSQL, strparam)
                txtDateFrom.Value = dsDate.Tables(0).Rows(0)("StartDate")
                txtDateTo.Value = dsDate.Tables(0).Rows(0)("EndDate")
            End If
            crvRegisters.ReportSource = Nothing
            crvRegisters.DataBind()

        Catch ex As Exception

        End Try
    End Sub
End Class
