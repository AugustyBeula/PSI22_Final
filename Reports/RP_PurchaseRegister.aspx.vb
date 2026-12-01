Imports System.Data.SqlClient
Imports System.Data
Imports CrystalDecisions.CrystalReports.Engine
Partial Class Reports_RP_PurchaseRegister
    Inherits System.Web.UI.Page
    Dim DSPurchaseReg As New DSPurchaseRegister

    Dim DsPRRegSubTax As New DSPurchaseReceiptSubTax
  
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim dsUR As New DataSet
    Dim strparam As String
    Dim strparamSubTax As String
    Dim strparamSubOthers As String
    Dim alstrSQL As String
    Dim alstrSQLMaster As String
    Dim alstrSQLSubTax As String
    Dim alstrSQLSubOthers As String
    Dim strdatime As String
    Dim strVat As String
    Dim strCurDate As String
    Dim rpPRDate As String
    Dim rpPRNo As String
    Dim rpSupplier As String
    Dim rpSuppRefNo As String
    Dim rpStockpint As String
    Dim rpItem As String
    Dim crReportDocument As New ReportDocument()
    Dim ReportFileName As String
    Dim rporderby As String
    Dim rporderdisp As String
    Dim strPartNumber As String
    Dim strType As String
    Dim strVType As String
    Dim strPurchaseType As String
    Private Sub sb_FillDatasets()
        alstrSQL = "RP_00163_S_PurchaseReg"
        alstrSQLSubTax = "RP_00164_S_PurchaseRegisterTax"
        alstrSQLSubOthers = "RP_00165_S_PurchaseRegisterOthers"
       
        strparam = ""
        strparamSubTax = ""
        strparamSubOthers = ""


        strparam = dbac.fn_concat("DateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtDateFrom.Value, 1)
        strparam &= dbac.fn_concat("DateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtDateTo.Value, 1)
        strparam &= dbac.fn_concat("VNoFrom", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.txtVoucherFrom.Text, 1)
        strparam &= dbac.fn_concat("VNoTo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Me.txtVoucherTo.Text, 1)
        If hidItemId.Value = "" Or hidItemId.Value = "0" Then
            strparam &= dbac.fn_concat("PartNumber", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
        Else
            strparam &= dbac.fn_concat("PartNumber", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.hidItemId.Value, 1)
        End If
        strparam &= dbac.fn_concat("Item", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.hiditem.Value, 1)


        strparam &= dbac.fn_concat("Supplier", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, hidSupplier.Value, 1)
        strparam &= dbac.fn_concat("SuppRefNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.txtSuppRefNo.Text, 1)
        If cboType.SelectedIndex = 0 Then
            strparam &= dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
        Else
            strparam &= dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboType.SelectedItem.Value, 1)
        End If
        strparam &= dbac.fn_concat("VType", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, cboVType.SelectedItem.Text, 1)
        strparam &= dbac.fn_concat("PurchaseVoucherType", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, cboE1voucher.SelectedValue, 1)
        If Me.cboStockPoint.SelectedIndex = 0 Then
            strparam &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
        Else
            strparam &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, cboStockPoint.SelectedItem.Text, 1)
        End If
        If Me.cboVat.SelectedIndex = 0 Then
            strparam &= dbac.fn_concat("Vat", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
        Else
            strparam &= dbac.fn_concat("Vat", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboVat.SelectedValue, 1)
        End If

        strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)

        strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 0)



        strparamSubTax &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
        strparamSubTax &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 0)


        strparamSubOthers &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
        strparamSubOthers &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 0)


        DSPurchaseReg.Clear()
        dbac.fn_ReportDataSet(alstrSQL, strparam, DSPurchaseReg, "PurchaseReg")
        dbac.fn_ReportDataSet(alstrSQLSubTax, strparamSubTax, DSPurchaseReg, "PurchaseRegisterTax")
        dbac.fn_ReportDataSet(alstrSQLSubOthers, strparamSubOthers, DSPurchaseReg, "PurchaseRegisterOthers")

        Session("DSPurchaseReg") = DSPurchaseReg.Tables("PurchaseReg")
        Session("DsPRRegSubTax") = DSPurchaseReg.Tables("PurchaseRegisterTax")
        Session("DsPRRegSubOthers") = DSPurchaseReg.Tables("PurchaseRegisterOthers")

    End Sub

    Private Sub sb_LoadReport()
        Try
            If Me.chkIsDetailed.Checked = False Then
                ReportFileName = Server.MapPath(".") & "\PurchaseRegisterMaster.rpt"
                crReportDocument.Load(ReportFileName)
                crReportDocument.SetDataSource(Session("DSPurchaseReg"))
                crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
                crReportDocument.SetParameterValue("ReportDateTime", strdatime)
                crReportDocument.SetParameterValue("strPRDate", rpPRDate)
                crReportDocument.SetParameterValue("strPRNo", rpPRNo)
                crReportDocument.SetParameterValue("strSupplier", rpSupplier)
                crReportDocument.SetParameterValue("strSuppRefNo", rpSuppRefNo)
                crReportDocument.SetParameterValue("strStockpoint", rpStockpint)
                crReportDocument.SetParameterValue("strItem", rpItem)
                crReportDocument.SetParameterValue("strPartNumber", strPartNumber)
                crReportDocument.SetParameterValue("strType", strType)
                crReportDocument.SetParameterValue("strVType", strVType)
                crReportDocument.SetParameterValue("strTax", strVat)
                crReportDocument.SetParameterValue("strOrderDisp", rporderdisp)
                crReportDocument.SetParameterValue("strPurchaseType", strPurchaseType)
                crReportDocument.DataDefinition.FormulaFields(0).Text = rporderby
                PurchaseRegister.DataBind()
                PurchaseRegister.ReportSource = crReportDocument
                'PurchaseRegister.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
                'PurchaseRegister.SeparatePages = False
            Else
                ReportFileName = Server.MapPath(".") & "\PurchaseRegister.rpt"
                crReportDocument.Load(ReportFileName)
                crReportDocument.SetDataSource(Session("DSPurchaseReg"))
                crReportDocument.Subreports("PurRegTax1").SetDataSource(Session("DsPRRegSubTax"))
                crReportDocument.Subreports("PurRegOther").SetDataSource(Session("DsPRRegSubOthers"))
                crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
                crReportDocument.SetParameterValue("ReportDateTime", strdatime)
                crReportDocument.SetParameterValue("strPRDate", rpPRDate)
                crReportDocument.SetParameterValue("strPRNo", rpPRNo)
                crReportDocument.SetParameterValue("strSupplier", rpSupplier)
                crReportDocument.SetParameterValue("strSuppRefNo", rpSuppRefNo)
                crReportDocument.SetParameterValue("strStockpoint", rpStockpint)
                crReportDocument.SetParameterValue("strItem", rpItem)
                crReportDocument.SetParameterValue("strPartNumber", strPartNumber)
                crReportDocument.SetParameterValue("strType", strType)
                crReportDocument.SetParameterValue("strVType", strVType)
                crReportDocument.SetParameterValue("strTax", strVat)
                crReportDocument.SetParameterValue("strOrderDisp", rporderdisp)
                crReportDocument.SetParameterValue("strPurchaseType", strPurchaseType)
                crReportDocument.DataDefinition.FormulaFields(0).Text = rporderby
                PurchaseRegister.DataBind()
                PurchaseRegister.ReportSource = crReportDocument
                'PurchaseRegister.PrintMode = CrystalDecisions.Web.PrintMode.ActiveX
                'PurchaseRegister.SeparatePages = False
            End If

            If hidPartNumber.Value = "" Then
                hidItemId.Value = ""
            End If

            txtItem.Text = hiditem.Value
            usrctrlPartNumber.UsrCtrlText = hidPartNumber.Value
            usrctrlPartNumber.UsrCtrl_AcceptChanges()
            usrctrlSupplier.UsrCtrlText = hidSupplier.Value
            usrctrlSupplier.UsrCtrl_AcceptChanges()
        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If

            strdatime = dbac.fn_LocalDt(Session("offset"))
            hidCurrDt.Value = strdatime

            Me.ClientScript.RegisterStartupScript(Me.GetType, "test", "<script language='javascript'>RequestHandlerload();</script>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
            Me.btnSearch.Attributes.Add("OnClick", "return fnFromToDateCompare();")
            'Me.chkIsDetailed.Attributes.Add("OnClick", "return fnCheck();")
            If Not Page.IsPostBack Then
                sb_ModuleDet()
                sb_Rights()

                db_loaddropdown()
                sb_SetParamValues()
                strCurDate = strdatime
                rpPRDate = "Date From: " & CStr(Format(CDate(strCurDate), "dd-MMM-yyyy"))

            Else
                sb_SetParamValues()
                sb_FillDatasets()
                sb_LoadReport()
            End If

            'If chkIsDetailed.Checked = True Then

            '    Me.usrctrlPartNumber.UsrCtrlEnabled = True
            '    Me.usrctrlPartNumber.UsrCtrl_AcceptChanges()
            '    Me.usrctrlItem.UsrCtrlEnabled = True
            '    Me.usrctrlItem.UsrCtrl_AcceptChanges()
            'Else
            '    usrctrlPartNumber.UsrCtrlText = ""
            '    usrctrlItem.UsrCtrlText = ""
            '    hiditem.Value = ""
            '    hidPartNumber.Value = ""
            '    Me.usrctrlPartNumber.UsrCtrlEnabled = False
            '    Me.usrctrlPartNumber.UsrCtrl_AcceptChanges()
            '    Me.usrctrlItem.UsrCtrlEnabled = False
            '    Me.usrctrlItem.UsrCtrl_AcceptChanges()
            'End If
            'If chkIsDetailed.Checked = True Then
            '    If usrctrlPartNumber.UsrCtrlText <> "" Then
            '        usrctrlItem.UsrCtrlEnabled = False
            '    Else
            '        usrctrlItem.UsrCtrlEnabled = True
            '    End If
            'End If
            usrctrlSupplier.UsrCtrlText = hidSupplier.Value
            usrctrlSupplier.UsrCtrl_AcceptChanges()
            If cboVType.SelectedValue = 1 Then
                cboStockPoint.Enabled = False
                'cboE1voucher.Visible = False
                'PurVoucherType.Visible = False
                cboE1voucher.Style.Add("display", "none")
                PurVoucherType.Style.Add("display", "none")
            ElseIf cboVType.SelectedValue = 2 Then
                cboE1voucher.Visible = True
                cboE1voucher.Style.Add("display", "table-cell")
                PurVoucherType.Style.Add("display", "table-cell")
                'cboStockPoint.Enabled = True
                'PurVoucherType.Visible = True
            Else
                cboStockPoint.Enabled = True
                cboE1voucher.Style.Add("display", "none")
                PurVoucherType.Style.Add("display", "none")
                'cboE1voucher.Visible = False
                'PurVoucherType.Visible = False
            End If
            Me.ClientScript.RegisterStartupScript(Me.GetType, "usrctrlDiable", "<script language='javascript'>fnchkDetail();</script>")
        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try
    End Sub
    'Govind
#Region "Rights"
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.PURCHASEREGISTER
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
    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Try
            DSPurchaseReg.Clear()

            DsPRRegSubTax.Clear()

            txtDateFrom.Value = ""
            txtDateTo.Value = ""
            txtVoucherFrom.Text = ""
            txtVoucherTo.Text = ""
            Me.usrctrlSupplier.UsrCtrlText = ""
            Me.usrctrlSupplier.UsrCtrlValue = ""
            Me.usrctrlSupplier.UsrCtrl_AcceptChanges()

            txtSuppRefNo.Text = ""
            cboStockPoint.SelectedIndex = -1
            cboOrderBy.SelectedIndex = 0
            hiditem.Value = ""
            hidPartNumber.Value = ""
            hidSupplier.Value = ""
            hidItemId.Value = ""

            'cboE1voucher.Visible = False
            'PurVoucherType.Visible = False

            txtItem.Text = ""
            usrctrlPartNumber.UsrCtrlText = ""
            usrctrlPartNumber.UsrCtrl_AcceptChanges()
            chkIsDetailed.Checked = False

            
           
            If chkIsDetailed.Checked = True Then
                chkIsDetailed.Checked = True
            Else
                chkIsDetailed.Checked = False
            End If

            'If chkIsDetailed.Checked = True Then
            '    Me.usrctrlPartNumber.UsrCtrlEnabled = True
            '    Me.usrctrlPartNumber.UsrCtrl_AcceptChanges()
            '    Me.usrctrlItem.UsrCtrlEnabled = True
            '    Me.usrctrlItem.UsrCtrl_AcceptChanges()
            'Else
            '    Me.usrctrlPartNumber.UsrCtrlEnabled = False
            '    Me.usrctrlPartNumber.UsrCtrl_AcceptChanges()
            '    Me.usrctrlItem.UsrCtrlEnabled = False
            '    Me.usrctrlItem.UsrCtrl_AcceptChanges()
            'End If

            cboE1voucher.SelectedIndex = 0
            cboType.SelectedIndex = 0
            cboVType.SelectedIndex = 0
            cboVat.SelectedIndex = 0
            'cboStockPoint.Enabled = True
            Session("DSPurchaseReg").clear()
            Session("DsPRRegSubTax").clear()
            Session("DsPRRegSubOthers").clear()
            PurchaseRegister.ReportSource = ""
            PurchaseRegister.DataBind()

            If cboVType.SelectedValue = 1 Then
                cboStockPoint.Enabled = False
                'cboE1voucher.Visible = False
                'PurVoucherType.Visible = False
                cboE1voucher.Style.Add("display", "none")
                PurVoucherType.Style.Add("display", "none")
            ElseIf cboVType.SelectedValue = 2 Then
                cboE1voucher.Visible = True
                cboE1voucher.Style.Add("display", "table-cell")
                PurVoucherType.Style.Add("display", "table-cell")
                'cboStockPoint.Enabled = True
                'PurVoucherType.Visible = True
            Else
                cboStockPoint.Enabled = True
                cboE1voucher.Style.Add("display", "none")
                PurVoucherType.Style.Add("display", "none")
                'cboE1voucher.Visible = False
                'PurVoucherType.Visible = False
            End If


        Catch ex As Exception
            Me.lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Private Sub db_loaddropdown()
        Try
            Dim ds As DataSet
            Dim stringparam As String = ""
            stringparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
            ds = dbac.fn_sp_DataSet("RP_00033_S_StockPoint", stringparam)
            If Not ds Is Nothing Then
                dbac.sb_SelectInAssign(cboStockPoint, "Name", "StockPointID", ds.Tables(0))
                dbac.sb_SelectInList(cboStockPoint, -1)
            End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            'If chkIsDetailed.Checked = True Then
            '    Me.usrctrlPartNumber.UsrCtrlEnabled = True
            '    Me.usrctrlPartNumber.UsrCtrl_AcceptChanges()
            '    Me.usrctrlItem.UsrCtrlEnabled = True
            '    Me.usrctrlItem.UsrCtrl_AcceptChanges()
            'Else
            '    Me.usrctrlPartNumber.UsrCtrlEnabled = False
            '    Me.usrctrlPartNumber.UsrCtrl_AcceptChanges()
            '    Me.usrctrlItem.UsrCtrlEnabled = False
            '    Me.usrctrlItem.UsrCtrl_AcceptChanges()
            'End If
            'If chkIsDetailed.Checked = True Then
            '    If usrctrlPartNumber.UsrCtrlText <> "" Then
            '        usrctrlItem.UsrCtrlEnabled = False
            '    Else
            '        usrctrlItem.UsrCtrlEnabled = True
            '    End If
            'End If
            usrctrlSupplier.UsrCtrlText = hidSupplier.Value
            usrctrlSupplier.UsrCtrl_AcceptChanges()
            If cboVType.SelectedValue = 1 Then
                cboStockPoint.Enabled = False
            Else
                cboStockPoint.Enabled = True

            End If

            sb_SetParamValues()
            sb_FillDatasets()
            sb_LoadReport()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub chkIsDetailed_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkIsDetailed.CheckedChanged
        Try
            'If chkReportType.Checked Then
            '    txtItem.Enabled = True
            'Else
            '    txtItem.Text = ""
            '    txtItem.Enabled = False
            'End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub sb_SetParamValues()

        If IsDate(Me.txtDateFrom.Value) And IsDate(Me.txtDateTo.Value) Then
            rpPRDate = "Date From " & CStr(Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")) & " to " & CStr(Format(CDate(txtDateTo.Value), "dd-MMM-yyyy"))
        ElseIf IsDate(txtDateFrom.Value) Then
            rpPRDate = "Date From " & CStr(Format(CDate(txtDateFrom.Value), "dd-MMM-yyyy")) & ", " & WeekdayName(CDate(txtDateFrom.Value).DayOfWeek + 1)
        ElseIf IsDate(txtDateTo.Value) Then
        Else
            rpPRDate = ""
        End If
        If IsNumeric(Me.txtVoucherFrom.Text) And IsNumeric(Me.txtVoucherTo.Text) Then
            rpPRNo = "V.No  " & Me.txtVoucherFrom.Text & " to " & Me.txtVoucherTo.Text
        ElseIf IsNumeric(Me.txtVoucherFrom.Text) Then
            rpPRNo = "V.No From " & Me.txtVoucherFrom.Text
        ElseIf IsNumeric(Me.txtVoucherTo.Text) Then
            rpPRNo = "V.No upto " & Me.txtVoucherTo.Text
        Else
            rpPRNo = ""
        End If
        If Me.usrctrlSupplier.UsrCtrlText <> "" Then
            rpSupplier = "Supplier : " & Me.usrctrlSupplier.UsrCtrlText
        Else
            rpSupplier = ""
        End If
        If Me.txtSuppRefNo.Text.Trim.Length > 0 Then
            rpSuppRefNo = "Supplier Ref : " & Me.txtSuppRefNo.Text.Trim & "*"
        Else
            rpSuppRefNo = ""
        End If
        If Me.cboStockPoint.SelectedIndex = 0 Then
            rpStockpint = ""
        Else
            rpStockpint = "Stock Point : " & Me.cboStockPoint.SelectedItem.Text
        End If
        If Me.usrctrlPartNumber.UsrCtrlText <> "" Then
            strPartNumber = "Part Number : " + Me.usrctrlPartNumber.UsrCtrlText
        Else
            strPartNumber = ""
        End If
        If txtItem.Text.Trim.Length > 0 Then
            rpItem = "Item: " & txtItem.Text.Trim & "*"
        Else
            rpItem = ""
        End If
        If chkIsDetailed.Checked = True Then
            If Me.cboOrderBy.SelectedItem.Value = 1 Then
                rporderby = "{PurchaseReg.No}"
                rporderdisp = "Order By : No "
            ElseIf Me.cboOrderBy.SelectedItem.Value = 2 Then
                rporderby = "{PurchaseReg.Date}"
                rporderdisp = "Order By : Date"
            Else
                rporderby = "{PurchaseReg.Supplier}"
                rporderdisp = "Order By : Supplier"
            End If
        Else
            If Me.cboOrderBy.SelectedItem.Value = 1 Then
                rporderby = "{PurchaseReg.No}"
                rporderdisp = "Order By : No "

            ElseIf Me.cboOrderBy.SelectedItem.Value = 2 Then
                rporderby = "{PurchaseReg.Date}"
                rporderdisp = "Order By : Date"

            Else
                rporderby = "{PurchaseReg.Supplier}"
                rporderdisp = "Order By : Supplier"

            End If
        End If

        If cboType.SelectedIndex = 0 Then
            strType = ""
        Else
            strType = "Type : " & cboType.SelectedItem.Text
        End If
        If cboVType.SelectedIndex = 1 Then
            strVType = ""
        Else
            strVType = "V.Type : " & cboVType.SelectedItem.Text
        End If
        If cboVType.SelectedIndex = 2 Then
            strVType = ""
        Else
            strVType = "V.Type : " & cboVType.SelectedItem.Text
        End If

        If cboVat.SelectedIndex = 0 Then
            strVat = ""
        Else
            strVat = "Tax : " & cboVat.SelectedItem.Text
        End If
        If cboVType.SelectedValue = 2 Then
            strPurchaseType = "Pur Type:" & cboE1voucher.SelectedItem.Text
        Else
            strPurchaseType = ""
        End If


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
End Class
