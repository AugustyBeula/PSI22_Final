Imports System.Data
Imports CrystalDecisions.CrystalReports.Engine

Partial Class FA_Reports_RP_FA_LedgerBalances
    Inherits System.Web.UI.Page

    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim crReportDocument As New ReportDocument()
    Dim ReportFileName As String
    Dim dsLedgerBalance As New DS_FA_LedgerBalances
    Dim strFinYear As String
    Dim strCompAddress As String = ""
    Dim strPhone1 As String = ""
    Dim strFax As String = ""
    Dim strEmail As String = ""
    Dim strTIN As String = ""
    Dim strCST As String = ""
    Dim strPhone2 As String = ""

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
            Me.btnSearch.Attributes.Add("OnClick", "return fnValidate();")

            If Not Page.IsPostBack Then
                sb_FillCombo()

                txtDateFrom.Value = Request.QueryString("Date")
                If Request.QueryString("BranchID") <> "" Then cboBranch.SelectedValue = Request.QueryString("BranchID")
                If (Session("isSupervisor") = False) Or Not Request.QueryString("IsBranchWise") Is Nothing Then cboBranch.Enabled = False

                If Not Request.QueryString("IsDetailedReport") Is Nothing Then chkDetailedReport.Checked = CType(Request.QueryString("IsDetailedReport"), Boolean)

                btnSearch_Click(sender, e)
            Else
                If Request.QueryString("IsBranchWise") Is Nothing Then
                    sb_LoadReport()
                ElseIf Request.QueryString("IsBranchWise") = 1 Then
                    cboBranch.SelectedValue = -1
                    cboBranch.Enabled = False
                    sb_LoadReport_Br()
                End If
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Private Sub sb_FillCombo()
        Dim dsCombos As DataSet
        Dim alSQL As New ArrayList
        Dim alParam As New ArrayList
        Dim alTblNm As New ArrayList
        Try
            alSQL.Add("SP_FA_01041_S_Branch")
            alParam.Add("")
            alTblNm.Add("Branches")
            dsCombos = dbac.fn_sp_DataSetTblNm(alSQL, alParam, alTblNm)
            If Not dsCombos Is Nothing Then
                dbac.sb_SelectInAssign(cboBranch, "Name", "FA_BranchID", dsCombos.Tables("Branches"))
                Dim lstBrItem As ListItem = cboBranch.Items.FindByValue("-1")

                If Not lstBrItem Is Nothing Then
                    cboBranch.Items.Remove(lstBrItem)

                    lstBrItem.Text = "All"
                    cboBranch.Items.Insert(0, lstBrItem)
                End If
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Private Sub sb_LoadReport()
        Try

            dsLedgerBalance = Session("DS_LedgerBalance")

            If Not dsLedgerBalance Is Nothing Then
                If dsLedgerBalance.Tables.Count > 0 Then
                    If Request.QueryString("IsStockLedger") Is Nothing Then
                        If chkDetailedReport.Checked Then
                            ReportFileName = Server.MapPath(".") & "\rptFA_LedgerBalances_Detailed.rpt"
                        Else
                            ReportFileName = Server.MapPath(".") & "\rptFA_LedgerBalances.rpt"
                        End If
                    Else
                        ReportFileName = Server.MapPath(".") & "\rptFA_StockLedgerBalances.rpt"
                    End If

                    strCompAddress = IIf(Session("strCompAddress") Is Nothing, "", Session("strCompAddress"))
                    strPhone1 = IIf(Session("strPhone1") Is Nothing, "", Session("strPhone1"))
                    strPhone2 = IIf(Session("strPhone2") Is Nothing, "", Session("strPhone2"))
                    strFax = IIf(Session("strFax") Is Nothing, "", Session("strFax"))
                    strTIN = IIf(Session("strTIN") Is Nothing, "", Session("strTIN"))
                    strCST = IIf(Session("strCST") Is Nothing, "", Session("strCST"))

                    crReportDocument.Load(ReportFileName)

                    If Request.QueryString("IsStockLedger") Is Nothing And chkDetailedReport.Checked Then
                        crReportDocument.SetDataSource(dsLedgerBalance.Tables("dtLBDetailed"))
                        crReportDocument.SetParameterValue("rpLedgerGroupLevel", IIf(Not Request.QueryString("LedgerGroupLevel") Is Nothing, Request.QueryString("LedgerGroupLevel"), 0))
                    Else
                        crReportDocument.SetDataSource(dsLedgerBalance.Tables("dtledgerBalances"))
                    End If

                    crReportDocument.SetParameterValue("compname", IIf(Session("companynm") = Nothing, "", Session("companynm")))
                    crReportDocument.SetParameterValue("rpCompAddress", strCompAddress)
                    crReportDocument.SetParameterValue("rpCompPhone", strPhone1)
                    crReportDocument.SetParameterValue("rpCompPhone1", strPhone2)
                    crReportDocument.SetParameterValue("rpCompFax", strFax)
                    crReportDocument.SetParameterValue("rpCompTIN", strTIN)
                    crReportDocument.SetParameterValue("rpCompCST", strCST)
                    crReportDocument.SetParameterValue("rpDate", Format(CDate(txtDateFrom.Value), "dd/MM/yyyy"))
                    crReportDocument.SetParameterValue("rpBranchID", IIf(cboBranch.SelectedValue = -1, "", cboBranch.SelectedValue))
                    crReportDocument.SetParameterValue("rpDateddMMMyyyy", txtDateFrom.Value)
                    crReportDocument.SetParameterValue("rpIsOpening", Request.QueryString("IsOpening"))
                    crReportDocument.SetParameterValue("rpBranchName", cboBranch.SelectedItem.Text)

                    If Request.QueryString("IsStockLedger") Is Nothing Then
                        crReportDocument.SetParameterValue("rpLedgerName", Request.QueryString("LedgerName"))
                        crReportDocument.SetParameterValue("rpHideZeroValues", Request.QueryString("HideZeroValues"))
                        crReportDocument.SetParameterValue("rpIsDetailedReport", chkDetailedReport.Checked)
                        crReportDocument.SetParameterValue("rpLedgerGroupID", Request.QueryString("LedgerGroupID"))
                        crReportDocument.SetParameterValue("rpIsTrialBalance", Request.QueryString("IsTrialBalance"))
                    Else
                        crReportDocument.SetParameterValue("rpStockCaption", Request.QueryString("StockCaption"))
                    End If
                    crvLedgerBalances.ReportSource = crReportDocument

                    crvLedgerBalances.DataBind()
                    'crvLedgerBalances.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
                    'crvLedgerBalances.SeparatePages = False
                End If
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub

    Private Sub sb_LoadReport_Br()
        Try

            dsLedgerBalance = Session("DS_LedgerBalance_Br")

            If Not dsLedgerBalance Is Nothing Then
                If dsLedgerBalance.Tables.Count > 0 Then
                    If Request.QueryString("IsStockLedger") Is Nothing Then
                        If chkDetailedReport.Checked Then
                            ReportFileName = Server.MapPath(".") & "\rptFA_LedgerBalances_Detailed_Br.rpt"
                        Else
                            ReportFileName = Server.MapPath(".") & "\rptFA_LedgerBalances_BranchWise.rpt"
                        End If
                    Else
                        ReportFileName = Server.MapPath(".") & "\rptFA_StockLedgerBalances_Branchwise.rpt"
                    End If

                strCompAddress = IIf(Session("strCompAddress") Is Nothing, "", Session("strCompAddress"))
                strPhone1 = IIf(Session("strPhone1") Is Nothing, "", Session("strPhone1"))
                strPhone2 = IIf(Session("strPhone2") Is Nothing, "", Session("strPhone2"))
                strFax = IIf(Session("strFax") Is Nothing, "", Session("strFax"))
                strTIN = IIf(Session("strTIN") Is Nothing, "", Session("strTIN"))
                strCST = IIf(Session("strCST") Is Nothing, "", Session("strCST"))

                crReportDocument.Load(ReportFileName)

                    If Request.QueryString("IsStockLedger") Is Nothing And chkDetailedReport.Checked Then
                        crReportDocument.SetDataSource(dsLedgerBalance.Tables("dtLBDetailed_Br"))
                        crReportDocument.SetParameterValue("rpLedgerGroupLevel", IIf(Not Request.QueryString("LedgerGroupLevel") Is Nothing, Request.QueryString("LedgerGroupLevel"), 0))
                    Else
                        crReportDocument.SetDataSource(dsLedgerBalance.Tables("dtLedgerBalances_Br"))
                    End If

                    crReportDocument.SetParameterValue("compname", IIf(Session("companynm") = Nothing, "", Session("companynm")))
                    crReportDocument.SetParameterValue("rpCompAddress", strCompAddress)
                    'crReportDocument.SetParameterValue("rpCompPhone", strPhone1)
                    'crReportDocument.SetParameterValue("rpCompPhone1", strPhone2)
                    'crReportDocument.SetParameterValue("rpCompFax", strFax)
                    'crReportDocument.SetParameterValue("rpCompTIN", strTIN)
                    'crReportDocument.SetParameterValue("rpCompCST", strCST)
                    crReportDocument.SetParameterValue("rpDate", Format(CDate(txtDateFrom.Value), "dd/MM/yyyy"))
                    'crReportDocument.SetParameterValue("rpBranchID", IIf(cboBranch.SelectedValue = -1, "", cboBranch.SelectedValue))
                    crReportDocument.SetParameterValue("rpDateddMMMyyyy", txtDateFrom.Value)
                    crReportDocument.SetParameterValue("rpIsOpening", Request.QueryString("IsOpening"))
                    'crReportDocument.SetParameterValue("rpBranchName", cboBranch.SelectedItem.Text)

                    If Request.QueryString("IsStockLedger") Is Nothing Then
                        crReportDocument.SetParameterValue("rpLedgerName", Request.QueryString("LedgerName"))
                        crReportDocument.SetParameterValue("rpHideZeroValues", Request.QueryString("HideZeroValues"))
                        crReportDocument.SetParameterValue("rpIsDetailedReport", chkDetailedReport.Checked)
                        crReportDocument.SetParameterValue("rpLedgerGroupID", Request.QueryString("LedgerGroupID"))
                        crReportDocument.SetParameterValue("rpIsTrialBalance", Request.QueryString("IsTrialBalance"))
                    Else
                        crReportDocument.SetParameterValue("rpStockCaption", Request.QueryString("StockCaption"))
                    End If
                    crvLedgerBalances.ReportSource = crReportDocument

                    crvLedgerBalances.DataBind()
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

            GC.Collect()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Dim dsCompanyInfo As New DataSet
        Try
            If Request.QueryString("IsBranchWise") Is Nothing Then
                If Request.QueryString("IsStockLedger") Is Nothing Then
                    strparam = dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Session("companyid"), 1)
                    strparam &= dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(cboBranch.SelectedValue = -1, "", cboBranch.SelectedValue), 1)
                    strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
                    strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDate, IIf(Request.QueryString("IsOpening") <> "0", hidFinStartDate.Value, txtDateFrom.Value), 1)
                    strparam &= dbac.fn_concat("FA_LedgerGroupID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("LedgerGroupID"), 1)
                    strparam &= dbac.fn_concat("HideZeroValues", DBAccess.DBAccess.EnumDbtype.DbTypeBoolean, CType(Request.QueryString("HideZeroValues"), Boolean), 1)
                    strparam &= dbac.fn_concat("IsOpening", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(Request.QueryString("IsOpening") <> "0", 1, 0), 1)
                    strparam &= dbac.fn_concat("IsTrialBalance", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Request.QueryString("IsTrialBalance"), IIf(chkDetailedReport.Checked, 1, 0))

                    If chkDetailedReport.Checked = False Then
                        dsLedgerBalance.Tables("dtLedgerBalances").Rows.Clear()
                        dbac.fn_ReportDataSet("RP_FA_00021_LedgerBalances", strparam, dsLedgerBalance, "dtLedgerBalances")
                    Else
                        strparam &= dbac.fn_concat("IsDetailed", DBAccess.DBAccess.EnumDbtype.DbTypeBoolean, chkDetailedReport.Checked, 0)
                        dsLedgerBalance.Tables("dtLBDetailed").Rows.Clear()
                        dbac.fn_ReportDataSet("RP_FA_00022_TrialBalance", strparam, dsLedgerBalance, "dtLBDetailed")
                    End If
                Else
                    strparam = dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Session("companyid"), 1)
                    strparam &= dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(cboBranch.SelectedValue = -1, "", cboBranch.SelectedValue), 1)
                    strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
                    strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDate, txtDateFrom.Value, 1)
                    strparam &= dbac.fn_concat("Basic_FA_LedgerTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Request.QueryString("BasicFALedgerTypeID"), 1)
                    strparam &= dbac.fn_concat("IsOpening", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(Request.QueryString("IsOpening") <> "0", 1, 0), 1)
                    strparam &= dbac.fn_concat("IsDetailed", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(Request.QueryString("IsDetailed") <> "0", 1, 0), 0)

                    dsLedgerBalance.Tables("dtLedgerBalances").Rows.Clear()
                    dbac.fn_ReportDataSet("RP_FA_00026_OpeningnClosingStockValues", strparam, dsLedgerBalance, "dtLedgerBalances")
                End If
            ElseIf Request.QueryString("IsBranchWise") = "1" Then  'Branch wise
                If Request.QueryString("IsStockLedger") Is Nothing Then
                    strparam = dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Session("companyid"), 1)
                    strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
                    strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDate, IIf(Request.QueryString("IsOpening") <> "0", hidFinStartDate.Value, txtDateFrom.Value), 1)
                    strparam &= dbac.fn_concat("FA_LedgerGroupID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("LedgerGroupID"), 1)
                    strparam &= dbac.fn_concat("HideZeroValues", DBAccess.DBAccess.EnumDbtype.DbTypeBoolean, CType(Request.QueryString("HideZeroValues"), Boolean), 1)
                    strparam &= dbac.fn_concat("IsOpening", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(Request.QueryString("IsOpening") <> "0", 1, 0), 1)
                    strparam &= dbac.fn_concat("IsTrialBalance", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Request.QueryString("IsTrialBalance"), IIf(chkDetailedReport.Checked, 1, 0))


                    If chkDetailedReport.Checked = False Then
                        dsLedgerBalance.Tables("dtLedgerBalances_Br").Rows.Clear()
                        dbac.fn_ReportDataSet("RP_FA_00029_LedgerBalances_BranchWise", strparam, dsLedgerBalance, "dtLedgerBalances_Br", 60)
                    Else
                        strparam &= dbac.fn_concat("IsDetailed", DBAccess.DBAccess.EnumDbtype.DbTypeBoolean, chkDetailedReport.Checked, 0)
                        dsLedgerBalance.Tables("dtLBDetailed_Br").Rows.Clear()
                        dbac.fn_ReportDataSet("RP_FA_00020_TrialBalanceBranchwise", strparam, dsLedgerBalance, "dtLBDetailed_Br", 60)
                    End If
                Else
                    strparam = dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Session("companyid"), 1)
                    strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
                    strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDate, txtDateFrom.Value, 1)
                    strparam &= dbac.fn_concat("Basic_FA_LedgerTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Request.QueryString("BasicFALedgerTypeID"), 1)
                    strparam &= dbac.fn_concat("IsOpening", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(Request.QueryString("IsOpening") <> "0", 1, 0), 0)

                    dsLedgerBalance.Tables("dtLedgerBalances_Br").Rows.Clear()
                    dbac.fn_ReportDataSet("RP_FA_00031_OpeningnClosingStockValues_BR", strparam, dsLedgerBalance, "dtLedgerBalances_Br")
                End If
            End If

                If Request.QueryString("IsBranchWise") Is Nothing Then
                strparam = dbac.fn_concat("ID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("companyid"), 1)
                strparam &= dbac.fn_concat("IsBranch", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, IIf(cboBranch.SelectedValue = -1, 0, cboBranch.SelectedValue), 0)
                ElseIf Request.QueryString("IsBranchWise") = 1 Then
                    strparam = dbac.fn_concat("ID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("companyid"), 1)
                    strparam &= dbac.fn_concat("IsBranch", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 0, 0)
                End If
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

                If Request.QueryString("IsBranchWise") Is Nothing Then
                    Session("DS_LedgerBalance") = dsLedgerBalance
                    sb_LoadReport()
                ElseIf Request.QueryString("IsBranchWise") = 1 Then
                    Session("DS_LedgerBalance_Br") = dsLedgerBalance
                    sb_LoadReport_Br()
                End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub


    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click

    End Sub
End Class
