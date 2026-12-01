Imports System.Data
Imports CrystalDecisions.CrystalReports.Engine
Partial Class FA_Reports_RP_FA_BalanceSheet
    Inherits System.Web.UI.Page

    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim strparam As String
    Dim crReportDocument As New ReportDocument()
    Dim ReportFileName As String
    Dim dsBalanceSheet As New DataSet
    Dim strfinyear As String
    Dim strCompAddress As String = ""
    Dim strPhone1 As String = ""
    Dim strFax As String = ""
    Dim strEmail As String = ""
    Dim strTIN As String = ""
    Dim strCST As String = ""
    Dim strPhone2 As String = ""
    Dim ds As New DataSet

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
            'Me.RegisterStartupScript("txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
            Me.btnSearch.Attributes.Add("OnClick", "return fnValidate();")

            If Not Page.IsPostBack Then
                'txtDateFrom.Value = hidFinEndDate.Value
                SetDefaultDate()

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
                chkHideZeroValues.Checked = True
            Else
                If chkBranchWise.Checked Then
                    sb_LoadReport_Br()
                Else
                    sb_LoadReport()
                End If
            End If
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
        dbac.ModuleId = ModuleRights.ModuleEnumtype.FA_BALANCESHEET
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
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
        Dim dblProfitnLoss As Double = 0
        Dim cFA As New clsFASys
        Try
            If Session("DS_BalanceSheet") Is Nothing Then Exit Sub

            dsBalanceSheet = Session("DS_BalanceSheet")

            If Not dsBalanceSheet Is Nothing Then
                If dsBalanceSheet.Tables.Count > 0 Then
                    Dim dsBS As New DS_FA_BalanceSheet
                    Dim drRow As DataRow
                    Dim lngLoop As Long
                    Dim drBS_L() As DataRow = dsBalanceSheet.Tables(0).Select("LAIE = 76")
                    Dim drBS_A() As DataRow = dsBalanceSheet.Tables(0).Select("LAIE = 65")

                    'Add Liabilities and Assets
                    If drBS_L.Length >= drBS_A.Length Then
                        For lngLoop = 0 To drBS_L.Length - 1
                            drRow = dsBS.Tables("dtBalanceSheet").NewRow
                            drRow("FA_LedgerID_L") = drBS_L(lngLoop)("FA_LedgerID")
                            drRow("Liabilities") = drBS_L(lngLoop)("LedgerName")
                            drRow("Amount_L") = IIf(IsDBNull(drBS_L(lngLoop)("Amount")), drBS_L(lngLoop)("Amount"), drBS_L(lngLoop)("Amount") * -1)

                            If lngLoop <= drBS_A.Length - 1 Then
                                drRow("FA_LedgerID_A") = drBS_A(lngLoop)("FA_LedgerID")
                                drRow("Assets") = drBS_A(lngLoop)("LedgerName")
                                drRow("Amount_A") = drBS_A(lngLoop)("Amount")
                            End If

                            dsBS.Tables(0).Rows.Add(drRow)
                            dsBS.Tables(0).AcceptChanges()
                        Next
                    Else
                        For lngLoop = 0 To drBS_A.Length - 1
                            drRow = dsBS.Tables("dtBalanceSheet").NewRow
                            drRow("FA_LedgerID_A") = drBS_A(lngLoop)("FA_LedgerID")
                            drRow("Assets") = drBS_A(lngLoop)("LedgerName")
                            drRow("Amount_A") = drBS_A(lngLoop)("Amount")

                            If lngLoop <= drBS_L.Length - 1 Then
                                drRow("FA_LedgerID_L") = drBS_L(lngLoop)("FA_LedgerID")
                                drRow("Liabilities") = drBS_L(lngLoop)("LedgerName")
                                drRow("Amount_L") = IIf(IsDBNull(drBS_L(lngLoop)("Amount")), drBS_L(lngLoop)("Amount"), drBS_L(lngLoop)("Amount") * -1)
                            End If

                            dsBS.Tables(0).Rows.Add(drRow)
                            dsBS.Tables(0).AcceptChanges()
                        Next
                    End If

                    'Add Profit and Loss row
                    dblProfitnLoss = cFA.fnGetProfitnLoss(Session("companyid"), cboBranch.SelectedValue, Session("FinYear"), hidFinStartDate.Value, txtDateFrom.Value)
                    If dblProfitnLoss > 0 Then
                        drRow = dsBS.Tables("dtBalanceSheet").NewRow
                        drRow("Assets") = "Loss for the Period"
                        drRow("Amount_A") = Math.Abs(dblProfitnLoss)
                        dsBS.Tables(0).Rows.Add(drRow)
                        dsBS.Tables(0).AcceptChanges()
                    ElseIf dblProfitnLoss < 0 Then
                        drRow = dsBS.Tables("dtBalanceSheet").NewRow
                        drRow("Liabilities") = "Profit for the Period"
                        drRow("Amount_L") = Math.Abs(dblProfitnLoss)
                        dsBS.Tables(0).Rows.Add(drRow)
                        dsBS.Tables(0).AcceptChanges()
                    End If

                    'Add Diff. in Openings row
                    If dsBalanceSheet.Tables.Count > 1 Then
                        If dsBalanceSheet.Tables(1).Rows.Count > 0 Then
                            If Not IsDBNull(dsBalanceSheet.Tables(1).Rows(0)("DiffAmount")) Then
                                If FormatNumber(dsBalanceSheet.Tables(1).Rows(0)("DiffAmount"), 2) < 0 Then
                                    drRow = dsBS.Tables("dtBalanceSheet").NewRow
                                    drRow("Assets") = "Diff. in Openings"
                                    drRow("Amount_A") = Math.Abs(dsBalanceSheet.Tables(1).Rows(0)("DiffAmount"))
                                    dsBS.Tables(0).Rows.Add(drRow)
                                    dsBS.Tables(0).AcceptChanges()
                                ElseIf FormatNumber(dsBalanceSheet.Tables(1).Rows(0)("DiffAmount"), 2) > 0 Then
                                    drRow = dsBS.Tables("dtBalanceSheet").NewRow
                                    drRow("Liabilities") = "Diff. in Openings"
                                    drRow("Amount_L") = Math.Abs(dsBalanceSheet.Tables(1).Rows(0)("DiffAmount"))
                                    dsBS.Tables(0).Rows.Add(drRow)
                                    dsBS.Tables(0).AcceptChanges()
                                End If
                            End If
                        End If
                    End If


                    ReportFileName = Server.MapPath(".") & "\rptFA_BalanceSheet.rpt"
                    strCompAddress = IIf(Session("strCompAddress") Is Nothing, "", Session("strCompAddress"))
                    strPhone1 = IIf(Session("strPhone1") Is Nothing, "", Session("strPhone1"))
                    strPhone2 = IIf(Session("strPhone2") Is Nothing, "", Session("strPhone2"))
                    strFax = IIf(Session("strFax") Is Nothing, "", Session("strFax"))
                    strTIN = IIf(Session("strTIN") Is Nothing, "", Session("strTIN"))
                    strCST = IIf(Session("strCST") Is Nothing, "", Session("strCST"))

                    Dim strDate As String = txtDateFrom.Value
                    If strDate = "" Then strDate = hidFinEndDate.Value


                    crReportDocument.Load(ReportFileName)
                    crReportDocument.SetDataSource(dsBS.Tables("dtBalanceSheet"))
                    crReportDocument.SetParameterValue("compname", IIf(Session("companynm") = Nothing, "", Session("companynm")))
                    crReportDocument.SetParameterValue("rpCompAddress", strCompAddress)
                    crReportDocument.SetParameterValue("rpCompPhone", strPhone1)
                    crReportDocument.SetParameterValue("rpCompPhone1", strPhone2)
                    crReportDocument.SetParameterValue("rpCompFax", strFax)
                    crReportDocument.SetParameterValue("rpCompTIN", strTIN)
                    crReportDocument.SetParameterValue("rpCompCST", strCST)
                    crReportDocument.SetParameterValue("rpDate", Format(CDate(strDate), "dd/MM/yyyy"))
                    crReportDocument.SetParameterValue("rpDateddMMMyyyy", strDate)
                    crReportDocument.SetParameterValue("rpBranchID", IIf(cboBranch.SelectedValue = -1, "", cboBranch.SelectedValue))
                    crReportDocument.SetParameterValue("rpHideZeroValues", chkHideZeroValues.Checked)
                    crReportDocument.SetParameterValue("rpIsOpening", 0)
                    crReportDocument.SetParameterValue("rpBranchName", cboBranch.SelectedItem.Text)

                    crvBalanceSheet.ReportSource = crReportDocument

                    crvBalanceSheet.DataBind()
                    'crvBalanceSheet.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX                    'crvBalanceSheet.SeparatePages = False
                End If
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub

    Private Sub sb_LoadReport_Br()
        Dim dsBS As New DS_FA_BalanceSheet
        Try
            If Session("DS_BalanceSheet_Br") Is Nothing Then Exit Sub

            dsBS = Session("DS_BalanceSheet_Br")

            If Not dsBS Is Nothing Then

                ReportFileName = Server.MapPath(".") & "\rptFA_BalanceSheet_BranchWise.rpt"
                strCompAddress = IIf(Session("strCompAddress") Is Nothing, "", Session("strCompAddress"))
                strPhone1 = IIf(Session("strPhone1") Is Nothing, "", Session("strPhone1"))
                strPhone2 = IIf(Session("strPhone2") Is Nothing, "", Session("strPhone2"))
                strFax = IIf(Session("strFax") Is Nothing, "", Session("strFax"))
                strTIN = IIf(Session("strTIN") Is Nothing, "", Session("strTIN"))
                strCST = IIf(Session("strCST") Is Nothing, "", Session("strCST"))

                Dim strDate As String = txtDateFrom.Value
                If strDate = "" Then strDate = hidFinEndDate.Value


                crReportDocument.Load(ReportFileName)
                crReportDocument.SetDataSource(dsBS.Tables("dtBalanceSheetBr"))
                crReportDocument.SetParameterValue("compname", IIf(Session("companynm") = Nothing, "", Session("companynm")))
                crReportDocument.SetParameterValue("rpCompAddress", strCompAddress)
                'crReportDocument.SetParameterValue("rpCompPhone", strPhone1)
                'crReportDocument.SetParameterValue("rpCompPhone1", strPhone2)
                'crReportDocument.SetParameterValue("rpCompFax", strFax)
                'crReportDocument.SetParameterValue("rpCompTIN", strTIN)
                'crReportDocument.SetParameterValue("rpCompCST", strCST)
                crReportDocument.SetParameterValue("rpDate", Format(CDate(strDate), "dd/MM/yyyy"))
                crReportDocument.SetParameterValue("rpDateddMMMyyyy", strDate)
                'crReportDocument.SetParameterValue("rpBranchID", IIf(cboBranch.SelectedValue = -1, "", cboBranch.SelectedValue))
                crReportDocument.SetParameterValue("rpHideZeroValues", chkHideZeroValues.Checked)
                crReportDocument.SetParameterValue("rpIsOpening", 0)
                'crReportDocument.SetParameterValue("rpBranchName", cboBranch.SelectedItem.Text)

                crvBalanceSheet.ReportSource = crReportDocument

                crvBalanceSheet.DataBind()
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Dim alSQL As New ArrayList
        Dim alParam As New ArrayList
        Dim dsCompanyInfo As New DataSet
        Try
            If chkBranchWise.Checked Then
                Dim dsBS As New DS_FA_BalanceSheet
                'Balance Sheet
                strparam = dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Session("companyid"), 1)
                strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
                strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDate, IIf(txtDateFrom.Value = "", hidFinEndDate.Value, txtDateFrom.Value), 1)
                strparam &= dbac.fn_concat("HideZeroValues", DBAccess.DBAccess.EnumDbtype.DbTypeBoolean, chkHideZeroValues.Checked, 1)
                strparam &= dbac.fn_concat("IsOpening", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 0)

                dbac.fn_ReportDataSet("RP_FA_00019_BalanceSheetBranchWise", strparam, dsBS, "dtBalanceSheetBr", 60)
                Session("DS_BalanceSheet_Br") = dsBS

                cboBranch.Enabled = False
            Else
                'Balance Sheet
                strparam = dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Session("companyid"), 1)
                strparam &= dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(cboBranch.SelectedValue = -1, "", cboBranch.SelectedValue), 1)
                strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
                strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDate, IIf(txtDateFrom.Value = "", hidFinEndDate.Value, txtDateFrom.Value), 1)
                strparam &= dbac.fn_concat("HideZeroValues", DBAccess.DBAccess.EnumDbtype.DbTypeBoolean, chkHideZeroValues.Checked, 1)
                strparam &= dbac.fn_concat("IsOpening", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 0)

                alSQL.Add("RP_FA_00008_BalanceSheet")
                alParam.Add(strparam)


                'Company Info
                strparam = dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Session("companyid"), 1)
                strparam &= dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(cboBranch.SelectedValue = -1, "", cboBranch.SelectedValue), 1)
                strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
                strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDate, hidFinStartDate.Value, 0)

                alSQL.Add("RP_FA_00010_DiffInOpening")
                alParam.Add(strparam)

                dsBalanceSheet.Tables.Clear()
                dsBalanceSheet = dbac.fn_sp_DataSet(alSQL, alParam)

                Session("DS_BalanceSheet") = dsBalanceSheet

                cboBranch.Enabled = True
            End If

            strparam = dbac.fn_concat("ID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("companyid"), 1)
            strparam &= dbac.fn_concat("IsBranch", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, IIf(chkBranchWise.Checked, 0, IIf(cboBranch.SelectedValue = -1, 0, cboBranch.SelectedValue)), 0)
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

            If chkBranchWise.Checked Then
                sb_LoadReport_Br()
            Else
                sb_LoadReport()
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

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        'txtDateFrom.Value = hidFinEndDate.Value
        SetDefaultDate()

        If chkBranchWise.Checked = False Then cboBranch.SelectedValue = Session("BranchID")
        chkHideZeroValues.Checked = True
        chkBranchWise.Checked = False

        cboBranch.SelectedValue = Session("BranchID")
        cboBranch.Enabled = True

        Session("DS_BalanceSheet") = Nothing
        crReportDocument = Nothing
        crvBalanceSheet.ReportSource = Nothing
        lblerrmsg.Text = ""
    End Sub


    Private Sub SetDefaultDate()
        Dim dtTodayDate As Date
        dtTodayDate = dbac.fn_LocalDt(Session("offset"))


        If dtTodayDate >= hidFinStartDate.Value And dtTodayDate <= hidFinEndDate.Value Then
            txtDateFrom.Value = Format(dtTodayDate, "dd-MMM-yyyy")
        Else
            txtDateFrom.Value = hidFinEndDate.Value
        End If
    End Sub
End Class
