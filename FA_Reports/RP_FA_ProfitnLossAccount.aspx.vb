Imports System.Data
Imports CrystalDecisions.CrystalReports.Engine
Partial Class FA_Reports_RP_FA_ProfitnLossAccount
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim strparam As String
    Dim crReportDocument As New ReportDocument()
    Dim ReportFileName As String
    Dim dsProfitnLoss As New DataSet
    Dim strfinyear As String
    Dim strCompAddress As String = ""
    Dim strPhone1 As String = ""
    Dim strFax As String = ""
    Dim strEmail As String = ""
    Dim strTIN As String = ""
    Dim strCST As String = ""
    Dim strPhone2 As String = ""
    Dim ds As New DataSet
    Dim strSQL As String
    Dim ostrdateTime As String
    Dim odteFrom As Date
    Dim odteTo As Date
    Dim dsBL As New DSBooksAndLedgers
    Dim Month As String


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If

            If Not Session("FinYear") Is Nothing Then
                hidFinStartDate.Value = Format(DateSerial(Session("FinYear"), 4, 1), "dd-MMM-yyyy")
                hidFinEndDate.Value = Format(DateSerial(Session("FinYear") + 1, 3, 31), "dd-MMM-yyyy")
            End If

            If ChkBranchwise.Checked Then
                cboBranch.Enabled = False
                cboBranch.SelectedValue = -1
                chkTradingPnL.Checked = False
                divChkTrading.Disabled = True
            Else
                cboBranch.Enabled = True
                divChkTrading.Disabled = False
            End If

            If chkTradingPnL.Checked Then
                'cboBranch.Enabled = True
                ChkBranchwise.Checked = False
                divChkBranch.Disabled = True

            Else
                divChkBranch.Disabled = False
            End If

            Me.ClientScript.RegisterStartupScript(Me.GetType(), "test", "<script language='javascript'>RequestHandlerload();</script>")
            Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
            Me.btnSearch.Attributes.Add("OnClick", "return fnValidate();")

            If Not Page.IsPostBack Then
                txtDateFrom.Value = hidFinStartDate.Value
                txtDateTo.Value = hidFinEndDate.Value

                sb_ModuleDet()
                ddlmonth.SelectedIndex = 0
                SetDefaultDate()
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
                If chkBranchwise.Checked Then
                    sb_LoadReportBrwise()
                ElseIf chkTradingPnL.Checked Then
                    sb_LoadReport_Trading()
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
        dbac.ModuleId = ModuleRights.ModuleEnumtype.FA_PROFITNLOSS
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

    Private Sub sb_LoadReportBrwise()
        Try
            Dim StrMonth As String = ""
            Dim dsPL As New DS_FA_ProfitnLossAccount

            If Session("dsPL") Is Nothing Then Exit Sub
            dsPL = Session("dsPL")

            If ddlmonth.SelectedValue = "-1" Then
                StrMonth = "All"
            Else
                StrMonth = ddlmonth.SelectedItem.Text
            End If

            Dim strFromDate, strToDate As String
            strFromDate = txtDateFrom.Value
            strToDate = txtDateTo.Value
            If strFromDate = "" Then strFromDate = hidFinStartDate.Value
            If strToDate = "" Then strToDate = hidFinEndDate.Value
            


            ReportFileName = Server.MapPath(".") & "\rptFA_ProfitnLossAcc_BranchWise.rpt"
            strCompAddress = IIf(Session("strCompAddress") Is Nothing, "", Session("strCompAddress"))
            strPhone1 = IIf(Session("strPhone1") Is Nothing, "", Session("strPhone1"))
            strPhone2 = IIf(Session("strPhone2") Is Nothing, "", Session("strPhone2"))
            strFax = IIf(Session("strFax") Is Nothing, "", Session("strFax"))
            strTIN = IIf(Session("strTIN") Is Nothing, "", Session("strTIN"))
            strCST = IIf(Session("strCST") Is Nothing, "", Session("strCST"))

            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(dsPL.Tables("dtPnLBr"))
            crReportDocument.SetParameterValue("compname", IIf(Session("companynm") = Nothing, "", Session("companynm")))
            crReportDocument.SetParameterValue("rpCompAddress", strCompAddress)
            crReportDocument.SetParameterValue("rpCompPhone", strPhone1)
            crReportDocument.SetParameterValue("rpCompPhone1", strPhone2)
            crReportDocument.SetParameterValue("rpCompFax", strFax)
            crReportDocument.SetParameterValue("rpCompTIN", strTIN)
            crReportDocument.SetParameterValue("rpCompCST", strCST)
            crReportDocument.SetParameterValue("rpFromDateddMMMyyyy", txtDateFrom.Value)
            crReportDocument.SetParameterValue("rpToDateddMMMyyyy", txtDateTo.Value)
            crReportDocument.SetParameterValue("rpBranchID", IIf(cboBranch.SelectedValue = -1, "", cboBranch.SelectedValue))
            crReportDocument.SetParameterValue("rpHideZeroValues", chkHideZeroValues.Checked)
            crReportDocument.SetParameterValue("rpIsOpening", 0)
            crReportDocument.SetParameterValue("rpBranchName", cboBranch.SelectedItem.Text)
            crReportDocument.SetParameterValue("Month", StrMonth)
            crReportDocument.SetParameterValue("rpBranch", cboBranch.SelectedItem.Text)
            crReportDocument.SetParameterValue("rpDate", Format(CDate(strFromDate), "dd/MM/yyyy") & IIf(CDate(strFromDate) <> CDate(strToDate), " to " & Format(CDate(strToDate), "dd/MM/yyyy"), ""))


            If CDate(txtDateFrom.Value) = CDate(txtDateTo.Value) Then
                crReportDocument.SetParameterValue("rpRepTitle", "Profit and Loss Account On " & Format(CDate(txtDateFrom.Value), "dd/MM/yyyy"))
            Else
                crReportDocument.SetParameterValue("rpRepTitle", "Profit and Loss Account For The Period " & Format(CDate(txtDateFrom.Value), "dd/MM/yyyy") & " - " & Format(CDate(txtDateTo.Value), "dd/MM/yyyy"))
            End If

            crvProfitnLoss.ReportSource = crReportDocument
            crvProfitnLoss.DataBind()
            'crvProfitnLoss.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
            'crvProfitnLoss.SeparatePages = False
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Private Sub sb_LoadReport_Trading()
        Dim StrMonth As String = ""
        Dim dsPL As New DS_FA_ProfitnLossAccount

        Try
            If Session("dsPL_Trading") Is Nothing Then Exit Sub
            dsPL = Session("dsPL_Trading")

            ReportFileName = Server.MapPath(".") & "\rptFA_ProfitnLossAccount_Trading.rpt"
            strCompAddress = IIf(Session("strCompAddress") Is Nothing, "", Session("strCompAddress"))
            strPhone1 = IIf(Session("strPhone1") Is Nothing, "", Session("strPhone1"))
            strPhone2 = IIf(Session("strPhone2") Is Nothing, "", Session("strPhone2"))
            strFax = IIf(Session("strFax") Is Nothing, "", Session("strFax"))
            strTIN = IIf(Session("strTIN") Is Nothing, "", Session("strTIN"))
            strCST = IIf(Session("strCST") Is Nothing, "", Session("strCST"))

            If ddlmonth.SelectedValue = "-1" Then
                StrMonth = "All"
            Else
                StrMonth = ddlmonth.SelectedItem.Text
            End If

            Dim strFromDate, strToDate As String
            strFromDate = txtDateFrom.Value
            strToDate = txtDateTo.Value
            If strFromDate = "" Then strFromDate = hidFinStartDate.Value
            If strToDate = "" Then strToDate = hidFinEndDate.Value

           

            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(dsPL.Tables("dtProfitnLoss_Trading"))

            crReportDocument.SetParameterValue("compname", IIf(Session("companynm") = Nothing, "", Session("companynm")))
            crReportDocument.SetParameterValue("rpCompAddress", strCompAddress)
            crReportDocument.SetParameterValue("rpCompPhone", strPhone1)
            crReportDocument.SetParameterValue("rpCompPhone1", strPhone2)
            crReportDocument.SetParameterValue("rpCompFax", strFax)
            crReportDocument.SetParameterValue("rpCompTIN", strTIN)
            crReportDocument.SetParameterValue("rpCompCST", strCST)
            crReportDocument.SetParameterValue("rpFromDateddMMMyyyy", txtDateFrom.Value)
            crReportDocument.SetParameterValue("rpToDateddMMMyyyy", txtDateTo.Value)
            crReportDocument.SetParameterValue("rpBranchID", IIf(cboBranch.SelectedValue = -1, "", cboBranch.SelectedValue))
            crReportDocument.SetParameterValue("rpHideZeroValues", chkHideZeroValues.Checked)
            crReportDocument.SetParameterValue("rpBranchName", "")
            crReportDocument.SetParameterValue("rpIsOpening", 0)
            crReportDocument.SetParameterValue("Month", StrMonth)
            crReportDocument.SetParameterValue("rpBranch", cboBranch.SelectedItem.Text)
            crReportDocument.SetParameterValue("rpDate", Format(CDate(strFromDate), "dd/MM/yyyy") & IIf(CDate(strFromDate) <> CDate(strToDate), " to " & Format(CDate(strToDate), "dd/MM/yyyy"), ""))


            If CDate(txtDateFrom.Value) = CDate(txtDateTo.Value) Then
                crReportDocument.SetParameterValue("rpRepTitle", "Profit and Loss Account On " & Format(CDate(txtDateFrom.Value), "dd/MM/yyyy"))
            Else
                crReportDocument.SetParameterValue("rpRepTitle", "Profit and Loss Account For The Period " & Format(CDate(txtDateFrom.Value), "dd/MM/yyyy") & " - " & Format(CDate(txtDateTo.Value), "dd/MM/yyyy"))
            End If


            crvProfitnLoss.ReportSource = crReportDocument

            crvProfitnLoss.DataBind()
            'crvProfitnLoss.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
            'crvProfitnLoss.SeparatePages = False
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Private Sub sb_LoadReport()
        Dim StrMonth As String = ""
        Dim dblOpeningStock As Double = 0
        Dim dblClosingStock As Double = 0
        Dim dblProfitnLoss As Double = 0
        Dim cFA As New clsFASys
        Dim intLoop As Integer

        Try
            If Session("DS_ProfitnLoss") Is Nothing Then Exit Sub

            dsProfitnLoss = Session("DS_ProfitnLoss")

            If Not dsProfitnLoss Is Nothing Then
                If dsProfitnLoss.Tables.Count > 0 Then
                    Dim drStockValue As DataRow

                    For intLoop = dsProfitnLoss.Tables("ProfitnLossAccount").Rows.Count - 1 To 0 Step -1
                        If dsProfitnLoss.Tables("ProfitnLossAccount").Rows(intLoop)("LedgerName") & "" = "Opening Stock" Or _
                           dsProfitnLoss.Tables("ProfitnLossAccount").Rows(intLoop)("LedgerName") & "" = "Closing Stock" Then
                            dsProfitnLoss.Tables("ProfitnLossAccount").Rows(intLoop).Delete()
                        End If
                    Next intLoop

                    'Add Opening Stock row
                    drStockValue = dsProfitnLoss.Tables("ProfitnLossAccount").NewRow
                    drStockValue("LedgerName") = "Opening Stock"
                    drStockValue("LAIE") = 69
                    drStockValue("Sorter") = -32767
                    drStockValue("Basic_FA_LedgerTypeID") = ModuleEnum.EnumBasicLedgerTypes.bltStockInHand
                    dblOpeningStock = cFA.fnGetStockValue(Session("companyid"), cboBranch.SelectedValue, Session("FinYear"), txtDateFrom.Value, 1)
                    If dblOpeningStock <> 0 Then drStockValue("Amount") = Math.Abs(dblOpeningStock)

                    If chkHideZeroValues.Checked = False Or Not IsDBNull(drStockValue("Amount")) Then
                        dsProfitnLoss.Tables("ProfitnLossAccount").Rows.Add(drStockValue)
                        dsProfitnLoss.Tables("ProfitnLossAccount").AcceptChanges()
                    Else
                        drStockValue = Nothing
                    End If

                    'Add Closing Stock row
                    drStockValue = dsProfitnLoss.Tables("ProfitnLossAccount").NewRow
                    drStockValue("LedgerName") = "Closing Stock"
                    drStockValue("LAIE") = 73
                    drStockValue("Sorter") = 32767
                    drStockValue("Basic_FA_LedgerTypeID") = ModuleEnum.EnumBasicLedgerTypes.bltStockInHand
                    dblClosingStock = cFA.fnGetStockValue(Session("companyid"), cboBranch.SelectedValue, Session("FinYear"), txtDateTo.Value, 0)
                    If dblClosingStock <> 0 Then drStockValue("Amount") = -dblClosingStock

                    If chkHideZeroValues.Checked = False Or Not IsDBNull(drStockValue("Amount")) Then
                        dsProfitnLoss.Tables("ProfitnLossAccount").Rows.Add(drStockValue)
                        dsProfitnLoss.Tables("ProfitnLossAccount").AcceptChanges()
                    Else
                        drStockValue = Nothing
                    End If

                    Dim dsPL As New DS_FA_ProfitnLossAccount
                    Dim drRow As DataRow
                    Dim lngLoop As Long
                    Dim drBS_I() As DataRow = dsProfitnLoss.Tables("ProfitnLossAccount").Select("LAIE = 73", "Sorter ASC")
                    Dim drBS_E() As DataRow = dsProfitnLoss.Tables("ProfitnLossAccount").Select("LAIE = 69", "Sorter ASC")

                    If drBS_I.Length >= drBS_E.Length Then
                        For lngLoop = 0 To drBS_I.Length - 1
                            drRow = dsPL.Tables("dtProfitnLoss").NewRow
                            drRow("FA_LedgerID_I") = drBS_I(lngLoop)("FA_LedgerID")
                            drRow("Incomes") = drBS_I(lngLoop)("LedgerName")
                            If Not IsDBNull(drBS_I(lngLoop)("Amount")) Then
                                drRow("Amount_I") = drBS_I(lngLoop)("Amount") * -1
                            End If
                            drRow("Basic_FA_LedgerTypeID_I") = drBS_I(lngLoop)("Basic_FA_LedgerTypeID")

                            If lngLoop <= drBS_E.Length - 1 Then
                                drRow("FA_LedgerID_E") = drBS_E(lngLoop)("FA_LedgerID")
                                drRow("Expenses") = drBS_E(lngLoop)("LedgerName")
                                drRow("Amount_E") = drBS_E(lngLoop)("Amount")
                                drRow("Basic_FA_LedgerTypeID_E") = drBS_E(lngLoop)("Basic_FA_LedgerTypeID")
                            End If

                            dsPL.Tables(0).Rows.Add(drRow)
                            dsPL.Tables(0).AcceptChanges()
                        Next
                    Else
                        For lngLoop = 0 To drBS_E.Length - 1
                            drRow = dsPL.Tables("dtProfitnLoss").NewRow
                            drRow("FA_LedgerID_E") = drBS_E(lngLoop)("FA_LedgerID")
                            drRow("Expenses") = drBS_E(lngLoop)("LedgerName")
                            drRow("Amount_E") = drBS_E(lngLoop)("Amount")
                            drRow("Basic_FA_LedgerTypeID_E") = drBS_E(lngLoop)("Basic_FA_LedgerTypeID")

                            If lngLoop <= drBS_I.Length - 1 Then
                                drRow("FA_LedgerID_I") = drBS_I(lngLoop)("FA_LedgerID")
                                drRow("Incomes") = drBS_I(lngLoop)("LedgerName")
                                If Not IsDBNull(drBS_I(lngLoop)("Amount")) Then
                                    drRow("Amount_I") = drBS_I(lngLoop)("Amount") * -1
                                End If
                                drRow("Basic_FA_LedgerTypeID_I") = drBS_I(lngLoop)("Basic_FA_LedgerTypeID")
                            End If

                            dsPL.Tables(0).Rows.Add(drRow)
                            dsPL.Tables(0).AcceptChanges()
                        Next
                    End If

                    'Add Profit and Loss row
                    dblProfitnLoss = cFA.fnGetProfitnLoss(Session("companyid"), cboBranch.SelectedValue, Session("FinYear"), txtDateFrom.Value, txtDateTo.Value)
                    If dblProfitnLoss > 0 Then
                        drRow = dsPL.Tables("dtProfitnLoss").NewRow
                        drRow("Incomes") = "Loss for the Period"
                        drRow("Amount_I") = Math.Abs(dblProfitnLoss)
                        dsPL.Tables(0).Rows.Add(drRow)
                        dsPL.Tables(0).AcceptChanges()
                    ElseIf dblProfitnLoss < 0 Then
                        drRow = dsPL.Tables("dtProfitnLoss").NewRow
                        drRow("Expenses") = "Profit for the Period"
                        drRow("Amount_E") = Math.Abs(dblProfitnLoss)
                        dsPL.Tables(0).Rows.Add(drRow)
                        dsPL.Tables(0).AcceptChanges()
                    End If
                    

                    If ddlmonth.SelectedValue = "-1" Then
                        StrMonth = "All"
                    Else
                        StrMonth = ddlmonth.SelectedItem.Text
                    End If

                    Dim strFromDate, strToDate As String
                    strFromDate = txtDateFrom.Value
                    strToDate = txtDateTo.Value
                    If strFromDate = "" Then strFromDate = hidFinStartDate.Value
                    If strToDate = "" Then strToDate = hidFinEndDate.Value



                    ReportFileName = Server.MapPath(".") & "\rptFA_ProfitnLossAccount.rpt"
                    strCompAddress = IIf(Session("strCompAddress") Is Nothing, "", Session("strCompAddress"))
                    strPhone1 = IIf(Session("strPhone1") Is Nothing, "", Session("strPhone1"))
                    strPhone2 = IIf(Session("strPhone2") Is Nothing, "", Session("strPhone2"))
                    strFax = IIf(Session("strFax") Is Nothing, "", Session("strFax"))
                    strTIN = IIf(Session("strTIN") Is Nothing, "", Session("strTIN"))
                    strCST = IIf(Session("strCST") Is Nothing, "", Session("strCST"))


                    crReportDocument.Load(ReportFileName)
                    crReportDocument.SetDataSource(dsPL.Tables("dtProfitnLoss"))
                    crReportDocument.SetParameterValue("compname", IIf(Session("companynm") = Nothing, "", Session("companynm")))
                    crReportDocument.SetParameterValue("rpCompAddress", strCompAddress)
                    crReportDocument.SetParameterValue("rpCompPhone", strPhone1)
                    crReportDocument.SetParameterValue("rpCompPhone1", strPhone2)
                    crReportDocument.SetParameterValue("rpCompFax", strFax)
                    crReportDocument.SetParameterValue("rpCompTIN", strTIN)
                    crReportDocument.SetParameterValue("rpCompCST", strCST)
                    crReportDocument.SetParameterValue("rpFromDateddMMMyyyy", txtDateFrom.Value)
                    crReportDocument.SetParameterValue("rpToDateddMMMyyyy", txtDateTo.Value)
                    crReportDocument.SetParameterValue("rpBranchID", IIf(cboBranch.SelectedValue = -1, "", cboBranch.SelectedValue))
                    crReportDocument.SetParameterValue("rpHideZeroValues", chkHideZeroValues.Checked)
                    crReportDocument.SetParameterValue("rpIsOpening", 0)
                    crReportDocument.SetParameterValue("rpBranchName", cboBranch.SelectedItem.Text)
                    crReportDocument.SetParameterValue("Month", StrMonth)
                    crReportDocument.SetParameterValue("rpBranch", cboBranch.SelectedItem.Text)
                    crReportDocument.SetParameterValue("rpDate", Format(CDate(strFromDate), "dd/MM/yyyy") & IIf(CDate(strFromDate) <> CDate(strToDate), " to " & Format(CDate(strToDate), "dd/MM/yyyy"), ""))



                    If CDate(txtDateFrom.Value) = CDate(txtDateTo.Value) Then
                        crReportDocument.SetParameterValue("rpRepTitle", "Profit and Loss Account On " & Format(CDate(txtDateFrom.Value), "dd/MM/yyyy"))
                    Else
                        crReportDocument.SetParameterValue("rpRepTitle", "Profit and Loss Account For The Period " & Format(CDate(txtDateFrom.Value), "dd/MM/yyyy") & " - " & Format(CDate(txtDateTo.Value), "dd/MM/yyyy"))
                    End If


                    crvProfitnLoss.ReportSource = crReportDocument

                    crvProfitnLoss.DataBind()
                    'crvProfitnLoss.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
                    'crvProfitnLoss.SeparatePages = False
                End If
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Private Sub PrepareCompInfo()
        'Company Info
        Dim dsCompanyInfo As New DataSet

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
                    End With
                End If
            End If
        End If

        If ChkBranchwise.Checked Then
            sb_LoadReportBrwise()
        ElseIf chkTradingPnL.Checked Then
            sb_LoadReport_Trading()
        Else
            sb_LoadReport()
        End If
    End Sub

    Private Sub FillDataSet()
        Dim alSQL As New ArrayList
        Dim alParam As New ArrayList
        Dim alTblNm As New ArrayList

        strparam = dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Session("companyid"), 1)
        strparam &= dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(cboBranch.SelectedValue = -1, "", cboBranch.SelectedValue), 1)
        strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
        strparam &= dbac.fn_concat("DateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDate, txtDateFrom.Value, 1)
        strparam &= dbac.fn_concat("DateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDate, txtDateTo.Value, 1)
        strparam &= dbac.fn_concat("HideZeroValues", DBAccess.DBAccess.EnumDbtype.DbTypeBoolean, chkHideZeroValues.Checked, 1)
        strparam &= dbac.fn_concat("IsOpening", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 0)


        alSQL.Add("RP_FA_00025_ProfitnLossAccount")
        alParam.Add(strparam)
        alTblNm.Add("ProfitnLossAccount")

        dsProfitnLoss.Tables.Clear()
        dsProfitnLoss = dbac.fn_sp_DataSetTblNm(alSQL, alParam, alTblNm)
        Session("DS_ProfitnLoss") = dsProfitnLoss
    End Sub

    Private Sub FillDataSet_Trading()
        Dim alParam As New ArrayList
        Dim alTblNm As New ArrayList
        Dim dsCompanyInfo As New DataSet
        Dim dsPL_Trading As New DS_FA_ProfitnLossAccount

        strparam = dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Session("companyid"), 1)
        strparam &= dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(cboBranch.SelectedValue = -1, "", cboBranch.SelectedValue), 1)
        strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
        strparam &= dbac.fn_concat("DateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDate, txtDateFrom.Value, 1)
        strparam &= dbac.fn_concat("DateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDate, txtDateTo.Value, 1)
        strparam &= dbac.fn_concat("HideZeroValues", DBAccess.DBAccess.EnumDbtype.DbTypeBoolean, chkHideZeroValues.Checked, 1)
        strparam &= dbac.fn_concat("IsOpening", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 0)

        dsPL_Trading.Tables("dtProfitnLoss_Trading").Clear()
        dbac.fn_ReportDataSet("RP_FA_00032_TradingPAndL", strparam, dsPL_Trading, "dtProfitnLoss_Trading", 120)
        Session("dsPL_Trading") = dsPL_Trading
    End Sub

    Private Sub FillDataSet_BranchWise()
        Dim alParam As New ArrayList
        Dim alTblNm As New ArrayList
        Dim dsCompanyInfo As New DataSet
        Dim dsPL As New DS_FA_ProfitnLossAccount


        strparam = dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Session("companyid"), 1)
        strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
        strparam &= dbac.fn_concat("DateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDate, txtDateFrom.Value, 1)
        strparam &= dbac.fn_concat("DateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDate, txtDateTo.Value, 1)
        strparam &= dbac.fn_concat("HideZeroValues", DBAccess.DBAccess.EnumDbtype.DbTypeBoolean, chkHideZeroValues.Checked, 1)
        strparam &= dbac.fn_concat("IsOpening", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 0)

        dsPL.Tables("dtPnLBr").Clear()
        dbac.fn_ReportDataSet("RP_FA_00030_ProfitAndLossBranchWise", strparam, dsPL, "dtPnLBr", 120)
        Session("dsPL") = dsPL
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            If chkBranchwise.Checked Then
                FillDataSet_BranchWise()
            ElseIf chkTradingPnL.Checked Then
                FillDataSet_Trading()
            Else
                FillDataSet()
            End If

            PrepareCompInfo()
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
        cboBranch.SelectedValue = Session("BranchID")
        cboBranch.Enabled = True
        chkHideZeroValues.Checked = True
        ChkBranchwise.Checked = False
        chkTradingPnL.Checked = False
        divChkBranch.Disabled = False
        divChkTrading.Disabled = False
        ddlmonth.SelectedIndex = 0
        SetDefaultDate()
        Session("DS_ProfitnLoss") = Nothing
        crReportDocument = Nothing
        crvProfitnLoss.ReportSource = Nothing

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
            crvProfitnLoss.ReportSource = Nothing
            crvProfitnLoss.DataBind()

        Catch ex As Exception

        End Try
    End Sub
End Class