Imports System.Data
Imports System.Xml
Imports System.IO

Partial Class Payment_voucher
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim ds As New DataSet
    Dim modRights As New ModuleRights
    Shared stragain, strInitialAsAdvance As Integer
    Dim strSearchList As New SearchList
    Dim RGID As String()
    Dim guidString As String
    Dim RID As String
    Dim GID As String

    Protected Sub LastVoucherNo(ByVal sender As Object, ByVal e As EventArgs) Handles hid_LastVoNo.ValueChanged
        Dim strparam As String = ""
        If cboType.SelectedValue <> 1 Then

            txtOpeningAmount.Text = 0
            txtOpeningAmount.Enabled = False
            udpOpAmount.Update()

            If cboAdjustmentType.SelectedValue <> -1 Then
                strparam = dbac.fn_concat("AdjustmentTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, cboAdjustmentType.SelectedValue, 0)
                ds = dbac.fn_sp_DataSetTblNm("USP_10438_S_AdjusmentVoucherTypeID", strparam, "AdjustmentVoucherID")

                lblLastPayNO.Text = strSearchList.fnLastVNO_FA("tmFA_Vouchers", ds.Tables("AdjustmentVoucherID").Rows(0)("FA_VoucherTypeID"), 1)
                pnlLastPayNO.Update()
            Else
                lblLastPayNO.Text = 0
                pnlLastPayNO.Update()
            End If

            '    lblLastPayNO.Text = strSearchList.fnLastVNO_FA("tmPayments", 2, 0)
            '    pnlLastPayNO.Update()
        Else
            txtOpeningAmount.Enabled = True
            udpOpAmount.Update()

            lblLastPayNO.Text = strSearchList.fnLastVNO_FA("tmFA_Vouchers", 2, 1)
            pnlLastPayNO.Update()
        End If
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If

            Session("CustSuppIndex") = Nothing
            Session("PurchaseIndex") = Nothing
            Session("SalesIndex") = Nothing
            Session("PurchaseIndex") = "8"
            'If Not IsPostBack Then
            '    chkDD.Enabled = True
            '    chkCash.Enabled = True
            '    chkCheque.Enabled = True
            'End If
            cboAgainst.Enabled = True
            sb_ModuleDet()
            lblReconsileDate.Style.Add("display", "none")
            If Not IsPostBack Then
                LastVoucherNo(sender, e)
            End If

            Dim ReportFileNameMainMaster As String
            Dim xmlDoc As New XmlDocument()
            Dim specificRootName As String
            Dim xpathQuery As String
            Dim specificRootNode As XmlNode
            Dim sessionDtNameNode As XmlNode
            Dim sessionDelIdNameNode As XmlNode

            If Not Page.IsPostBack Then
                Dim guid As Guid = guid.NewGuid()     ' Generate a new GUID
                guidString = guid.ToString()
                hidGID.Value = guidString
            End If

            'Loading XML
            ReportFileNameMainMaster = Server.MapPath("~\xml") & "\IdeaGridXMLFileVer8.xml"
            xmlDoc.Load(ReportFileNameMainMaster)

            specificRootName = "GD_Payment"

            ' Construct the XPath query to select the specific root node For Item Grid
            xpathQuery = String.Format("//{0}", specificRootName)
            specificRootNode = xmlDoc.SelectSingleNode(xpathQuery)
            ' Select the nodes to be updated
            sessionDtNameNode = specificRootNode.SelectSingleNode("properties/SessionDtName")
            sessionDelIdNameNode = specificRootNode.SelectSingleNode("properties/SessionDelIdName")

            ' Check if nodes are found and update their values by appending the GUID
            If sessionDtNameNode IsNot Nothing Then
                sessionDtNameNode.InnerText &= "_" & hidGID.Value
            End If

            If sessionDelIdNameNode IsNot Nothing Then
                sessionDelIdNameNode.InnerText &= "_" & hidGID.Value
            End If

            'With retrys and delays Makes XML load easier while working in multiple systems at same time
            Dim maxRetries As Integer = 3
            Dim retryDelay As Integer = 2000 ' milliseconds
            Dim retryCount As Integer = 0
            While retryCount < maxRetries
                Try
                    Dim xmlFilePath As String = Server.MapPath("~\xml") & "\IdeaGridXMLFileVer8_New.xml"
                    xmlDoc.Save(xmlFilePath)
                    Exit While ' Exit loop if save is successful
                Catch ex As IOException
                    retryCount += 1
                    System.Threading.Thread.Sleep(retryDelay)
                End Try
            End While

            If retryCount >= maxRetries Then
                ' Handle failure after multiple retries
                MsgBox("Failed to save XML file after multiple retries.")
            End If

            If Page.IsPostBack Then
                Exit Sub
            End If

            Session("sessionquery") = " tmPay.branchid=" & Session("branchid") & " and year=" & Session("FinYear")
            chkCash.Checked = True

            txtVoucherNo.Enabled = False
            txtUnAdjAmt.Enabled = False
            txtDate.Text = dbac.fn_LocalDt(Session("timeoffset"))
            txtChqDate.Text = dbac.fn_LocalDt(Session("timeoffset"))
            hid_Date.Value = dbac.fn_LocalDt(Session("timeoffset"))
            hid_Year.Value = Session("Finyear")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "VoucherDate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDate',ifFormat:'dd-M-y',button:'btnDate',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "ChqDate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtChqDate',ifFormat:'dd-M-y',button:'btnChqDate',singleClick:false});</SCRIPT>")

            If Not IsPostBack Then
                Session("SessPaymentID" & "_" & hidGID.Value) = Nothing
                If (Not Request.QueryString("id") Is Nothing) Then
                    hid_id.Value = Request.QueryString("id").ToString()
                Else
                    hid_id.Value = "0"
                End If
            End If
            hid_branch.Value = Session("BranchID")
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            If (hid_id.Value <> "0") Then
                hidmode.Value = Session("Paymentflag")
            Else
                hidmode.Value = "0"
                Me.RegisterStartupScript("Type", "<script language='javascript'>fntype();</script>")
                Me.RegisterStartupScript("Chequedel", "<script language='javascript'>fnchequedel();</script>")
            End If
            If (Request.QueryString("FA_VFlag") = 1) Then
                hidmode.Value = 1
                Session("Paymentflag") = 1
            End If
            Me.RegisterStartupScript("TestLoad", "<script language='javascript'>fnload(1);</script>")

            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()
            Dim strparam As String = ""

            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
            strparam = ""
            ArSQL.Add("SP_01111_S_AdjusmentTypes")
            ArTblNm.Add("AdjustmentType")
            ArParam.Add(strparam)

            strparam = dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 140, 0)
            ArSQL.Add("SP_10300_S_ReceiptAOption")
            ArTblNm.Add("AOptionDate")
            ArParam.Add(strparam)

            'Dhanam
            strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
            ArSQL.Add("USP_11055_S_PaymentBankBooks")
            ArTblNm.Add("BankBook")
            ArParam.Add(strparam)
            'Dhanam

            hid_GridFormat.Value = dbac.fnFormatGridVer1("GD_Payment", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))

            If (hid_id.Value <> "0") Then
                strparam = dbac.fn_concat("PaymentID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hid_id.Value, 0)
                ArSQL.Add("SP_01116_S_Payments")
                ArTblNm.Add("Payment")
                ArParam.Add(strparam)
            End If

            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            If Not ds Is Nothing Then
                sb_Rights()
                If (Not Page.IsPostBack) Then
                    dbac.sb_SelectInAssign_SI(cboAdjustmentType, "Name", "Adjustmentid", ds.Tables("AdjustmentType"))
                    dbac.sb_SelectInAssign(cboBankBook, "Name", "Fa_LedgerID", ds.Tables("BankBook")) 'Dhanam
                    'dbac.sb_SelectInAssign(cboBankBook, "Name", "Fa_LedgerID", ds.Tables("BankBook1"))
                End If
                'If (chkCheque.Checked = True Or chkDD.Checked = True Or chkBankTr.Checked = True) Then
                '    If Not (ds.Tables("BankBook1")) Is Nothing Then
                '        cboBankBook.SelectedItem.Value = ds.Tables("BankBook1").Rows(0)("FA_LedgerID")
                '    End If
                'End If
                If ds.Tables("BankBook1").Rows.Count > 0 Then
                    hid_BankBook1.Value = ds.Tables("BankBook1").Rows(0)("FA_LedgerID")
                End If
                If ds.Tables("AOptionDate").Rows.Count > 0 Then
                    hid_AODate.Value = ds.Tables("AOptionDate").Rows(0)("Value")
                End If
            End If


            sb_FocusDDL("usrctrlSupplier")

            If Not ds Is Nothing Then
                If (hid_id.Value <> "0" And Session("Paymentflag") <> Nothing) Then
                    If ds.Tables("Payment").Rows.Count > 0 Then
                        If ds.Tables("Payment1").Rows.Count > 0 Then
                            usrctrlSupplier.UsrCtrlEnabled = False
                            usrctrlSupplier.UsrCtrl_AcceptChanges()
                        End If

                        If CInt(ds.Tables("Payment").Rows(0)("Against")) = 3 Then
                            usrctrlSupplier.UsrCtrlEnabled = False
                            usrctrlSupplier.UsrCtrl_AcceptChanges()
                        End If
                        Me.RegisterStartupScript("Print", "<script language='javascript'>fnPrint();</script>")
                        If Not IsDBNull(ds.Tables("Payment").Rows(0)("PaymentType")) Then
                            dbac.sb_SelectIn_AddList(cboType, ds.Tables("Payment").Rows(0)("PayTypeName"), ds.Tables("Payment").Rows(0)("PaymentType"))
                            cboType.Enabled = False


                            If cboType.SelectedValue <> 1 Then
                                txtOpeningAmount.Text = 0
                                txtOpeningAmount.Enabled = False
                                udpOpAmount.Update()
                            Else
                                txtOpeningAmount.Text = 0
                                txtOpeningAmount.Enabled = True
                                udpOpAmount.Update()
                            End If

                        End If

                        If Not IsDBNull(ds.Tables("Payment").Rows(0)("AdjustmentTypeID")) Then
                            dbac.sb_SelectIn_AddList(cboAdjustmentType, ds.Tables("Payment").Rows(0)("AdjustmentType"), ds.Tables("Payment").Rows(0)("AdjustmentTypeID"))
                            cboAdjustmentType.Enabled = False
                        End If

                        If hid_Year.Value = ds.Tables("Payment").Rows(0)("Year") Then
                            If Not IsDBNull(ds.Tables("Payment").Rows(0)("No")) Then
                                txtVoucherNo.Text = ds.Tables("Payment").Rows(0)("No")
                                txtVoucherNo.Enabled = False
                            End If
                        Else
                            If Not IsDBNull(ds.Tables("Payment").Rows(0)("No")) Then
                                txtVoucherNo.Text = ds.Tables("Payment").Rows(0)("No") & "/" & ds.Tables("Payment").Rows(0)("Year")
                                txtVoucherNo.Enabled = False
                            End If
                        End If

                        If Not IsDBNull(ds.Tables("Payment").Rows(0)("Reconsiled")) Then
                            If ds.Tables("Payment").Rows(0)("Reconsiled") = 1 Then
                                lblReconsileDate.Style.Add("display", "table-cell")
                                lblReconsileDate.Text = "ReconsileDate : " & ds.Tables("Payment").Rows(0)("ReconsiledDate")
                                divdt.Style.Add("display", "none")
                            End If
                        End If

                        If Not IsDBNull(ds.Tables("Payment").Rows(0)("Date")) Then
                            txtDate.Text = ds.Tables("Payment").Rows(0)("Date")
                        End If

                        If Not IsDBNull(ds.Tables("Payment").Rows(0)("Reference")) Then
                            txtReference.Text = ds.Tables("Payment").Rows(0)("Reference")
                        End If

                        If Not IsDBNull(ds.Tables("Payment").Rows(0)("ReceivedBy")) Then
                            txtPaidThourgh.Text = ds.Tables("Payment").Rows(0)("ReceivedBy")
                        End If
                        If Not IsDBNull(ds.Tables("Payment").Rows(0)("SupplierName")) Then
                            usrctrlSupplier.UsrCtrlText = ds.Tables("Payment").Rows(0)("SupplierName")
                            usrctrlSupplier.UsrCtrl_AcceptChanges()
                            'txtSupplier.Text = ds.Tables("Payment").Rows(0)("SupplierName")
                        End If

                        If Not IsDBNull(ds.Tables("Payment").Rows(0)("SupplierID")) Then
                            hid_SupplierID.Value = ds.Tables("Payment").Rows(0)("SupplierID")
                            usrctrlSupplier.UsrCtrlValue = ds.Tables("Payment").Rows(0)("SupplierID")
                            usrctrlSupplier.UsrCtrl_AcceptChanges()
                            ' hid_SupplierID.Value = ds.Tables("Payment").Rows(0)("SupplierID")
                        End If

                        If Not IsDBNull(ds.Tables("Payment").Rows(0)("InchargeID")) Then
                            ExecutiveSearch.UsrCtrlValue = ds.Tables("Payment").Rows(0)("InchargeID")
                            ExecutiveSearch.UsrCtrl_AcceptChanges()
                        End If

                        If Not IsDBNull(ds.Tables("Payment").Rows(0)("ExecutiveName")) Then
                            ExecutiveSearch.UsrCtrlText = ds.Tables("Payment").Rows(0)("ExecutiveName")
                            ExecutiveSearch.UsrCtrl_AcceptChanges()
                        End If

                        If Not IsDBNull(ds.Tables("Payment").Rows(0)("ChequeNumber")) Then
                            txtNo.Text = ds.Tables("Payment").Rows(0)("ChequeNumber")
                        End If

                        If Not IsDBNull(ds.Tables("Payment").Rows(0)("ChequeDate")) Then
                            txtChqDate.Text = ds.Tables("Payment").Rows(0)("ChequeDate")
                        End If

                        If Not IsDBNull(ds.Tables("Payment").Rows(0)("FA_LedgerID")) Then
                            'txtBankDeatails.Text = ds.Tables("Payment").Rows(0)("ChequeBank")
                            dbac.sb_SelectIn_AddList(cboBankBook, ds.Tables("Payment").Rows(0)("ChequeBank"), ds.Tables("Payment").Rows(0)("FA_LedgerID"))
                            'upnlBankName.Update()

                        End If

                        If Not IsDBNull(ds.Tables("Payment").Rows(0)("Amount")) Then
                            txtAmount.Text = ds.Tables("Payment").Rows(0)("Amount")
                            txtAmount.Enabled = False
                            pnlautofill.Update()
                        End If

                        If Not IsDBNull(ds.Tables("Payment").Rows(0)("Against")) Then
                            hid_ChkAgainst.Value = ds.Tables("Payment").Rows(0)("Against")
                            dbac.sb_SelectIn_AddList(cboAgainst, ds.Tables("Payment").Rows(0)("AgainstName"), ds.Tables("Payment").Rows(0)("Against"))
                            stragain = ds.Tables("Payment").Rows(0)("Against")
                        End If

                        If Not IsDBNull(ds.Tables("Payment").Rows(0)("InitialAsAdvance")) Then
                            strInitialAsAdvance = ds.Tables("Payment").Rows(0)("InitialAsAdvance")
                        End If

                        If Not IsDBNull(ds.Tables("Payment").Rows(0)("OpeningAmount")) Then
                            txtOpeningAmount.Text = ds.Tables("Payment").Rows(0)("OpeningAmount")
                        End If


                        If Not IsDBNull(ds.Tables("Payment").Rows(0)("UnAdjustedAmount")) Then
                            txtUnAdjAmt.Text = ds.Tables("Payment").Rows(0)("UnAdjustedAmount")
                            txtUnAdjAmt.Enabled = False
                        End If

                        If Not IsDBNull(ds.Tables("Payment").Rows(0)("Remarks")) Then
                            txtNarration.Text = ds.Tables("Payment").Rows(0)("Remarks")
                        End If
                        If Not IsDBNull(ds.Tables("Payment").Rows(0)("Mode")) Then
                            Dim inttype As Int16
                            inttype = ds.Tables("Payment").Rows(0)("Mode")
                            If inttype = 1 Then
                                chkCash.Checked = True
                                cboBankBook.Enabled = False
                                btnCheqPrint.Style.Add("display", "none")
                            ElseIf inttype = 2 Then
                                chkCheque.Checked = True
                                cboBankBook.Enabled = True
                                btnCheqPrint.Style.Add("display", "table-cell")
                            ElseIf inttype = 3 Then
                                chkDD.Checked = True
                                cboBankBook.Enabled = True
                                btnCheqPrint.Style.Add("display", "none")
                            Else
                                chkBankTr.Checked = True
                                cboBankBook.Enabled = True
                                btnCheqPrint.Style.Add("display", "none")
                            End If
                            hid_PrevMode.Value = inttype
                            If Not IsDBNull(ds.Tables("Payment").Rows(0)("Against")) Then
                                Dim intAgainst As Integer = ds.Tables("Payment").Rows(0)("Against")
                                If intAgainst = 1 Then
                                    If ds.Tables("Payment1").Rows.Count > 0 Then
                                        cboAgainst.Enabled = False
                                    End If
                                    'cboAgainst.Attributes.Add("disabled", True)
                                Else
                                    griddisplay(sender, e)
                                End If
                            End If
                            '  chkCash.Enabled = False
                            '    pnlCheck.Enabled = False

                        End If
                        'btnAutofill.Visible = False
                        btnAutofill.Style.Add("display", "none")
                        btnSearch.Style.Add("display", "none")
                        'btnnew.Style.Add("display", "none")

                        If stragain = 1 And strInitialAsAdvance = 1 Then
                            lblagainst.Text = "Actually Paid as Advance later Adjusted"
                        End If

                        If Not IsDBNull(ds.Tables("Payment").Rows(0)("BranchID")) Then
                            If CInt(Session("BranchID")) <> CInt(ds.Tables("Payment").Rows(0)("BranchID")) Then
                                pnlAMDVC.Style.Add("display","none")
                            End If
                        End If
                        'If (CInt(Request.QueryString("FinYear"))) > 0 Then
                        '    If (CInt(Request.QueryString("FinYear")) <> CInt(Session("FinYear"))) Then
                        '        AMDVC.Visible = False
                        '    End If
                        'End If

                        If (CInt(ds.Tables("Payment").Rows(0)("Year"))) > 0 Then
                            If (CInt(ds.Tables("Payment").Rows(0)("Year")) <> CInt(Session("FinYear"))) Then
                                pnlAMDVC.Style.Add("display", "none")
                            End If
                        End If

                        If Not IsDBNull(ds.Tables("Payment").Rows(0)("AllDelFlg")) Then
                            Dim intAllowedDeleted As Integer = CInt(ds.Tables("Payment").Rows(0)("AllDelFlg"))

                            If intAllowedDeleted = 1 Then
                                Dim btnDelete As HtmlInputButton = CType(AMDVC.FindControl("btnDel"), HtmlInputButton)
                                btnDelete.Disabled = True
                                divdt.Style.Add("display", "none")
                            End If
                        End If


                        If Not IsDBNull(ds.Tables("Payment").Rows(0)("Audited")) Then
                            If ds.Tables("Payment").Rows(0)("Audited") = 1 Then
                                If (Session("isSupervisor") = False) Then
                                    Dim btndel As HtmlInputButton = CType(AMDVC.FindControl("btnDel"), HtmlInputButton)
                                    Dim btnMod As HtmlInputButton = CType(AMDVC.FindControl("btnMod"), HtmlInputButton)
                                    btndel.Disabled = True
                                    btnMod.Disabled = True
                                End If
                                lblStatus.Text = "Audited"
                            Else
                                lblStatus.Text = ""
                            End If
                        End If

                        If Not IsDBNull(ds.Tables("Payment").Rows(0)("Ref_FA_VoucherID")) Then
                            Dim intRef_FA_VoucherID As Integer
                            intRef_FA_VoucherID = ds.Tables("Payment").Rows(0)("Ref_FA_VoucherID")
                            If intRef_FA_VoucherID >= 1 Then
                                lblReconsileDate.Style.Add("display", "table-cell")
                                lblReconsileDate.Text = "ChequeBounceDate : " & ds.Tables("Payment").Rows(0)("ReconsiledDate")
                                divdt.Style.Add("display", "none")
                                Dim btnUpdate As HtmlInputButton = CType(AMDVC.FindControl("btnMod"), HtmlInputButton)
                                Dim btnDelete As HtmlInputButton = CType(AMDVC.FindControl("btnDel"), HtmlInputButton)
                                btnUpdate.Disabled = True
                                btnDelete.Disabled = True
                            End If
                        End If

                    End If
                End If
            End If


            ' Session("sessionPopUpQuery") = " supplierid =" & hid_SupplierID.Value & " and branchid=" & Session("branchid")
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
            If (Session("isSupervisor") = False) Then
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

            'If (HidRights.Value.Trim = "") Then
            If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.PAYMENTS
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub
    Protected Sub griddisplay(ByVal sender As Object, ByVal e As System.EventArgs) Handles hid_against.ValueChanged
        Try

            hid_SupplierChange.Value = True
            Dim dt As New DataTable
            'If hid_id.Value = "0" Or hid_id.Value = "" Then

            If cboAgainst.SelectedValue = "2" Then
                Me.THIRDLEVEL.Visible = False
                btnAutofill.Visible = False
                lblagainst.Visible = True
                pnlGrid.Update()
                pnlautofill.Update()
                If txtAmount.Text <> "" Then
                    txtUnAdjAmt.Text = Format(CDbl(txtAmount.Text), "F")
                    If txtOpeningAmount.Text <> "" Then
                        txtUnAdjAmt.Text = Format(CDbl(txtUnAdjAmt.Text) - CDbl(txtOpeningAmount.Text), "F")
                    End If

                    pnlUnadjAmount.Update()
                End If

                'sb_FocusDD("cboType")
            Else
                Me.THIRDLEVEL.Visible = True
                'lblagainst.Text = ""
                lblagainst.Visible = False
                'btnAutofill.Style.Add("display", "table-cell")
                pnlGrid.Update()
                'If hid_id.Value = "0" Then
                btnAutofill.Visible = False
                pnlautofill.Update()
                'End If
                dt = CType(Session("SessPayment" & "_" & hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessPayment" & "_" & hidGID.Value) = dt
                Me.THIRDLEVEL.gridFill()
            End If

            If cboType.SelectedValue = 2 Then
                lblAdjtype.Style.Add("display", "table-cell")
                'lblAdjtype.CssClass = "viscol"
                cboAdjustmentType.Style.Add("display", "table-cell")
                'cboAdjustmentType.CssClass = "viscol"
                cboAgainst.Enabled = False
                cboType.Focus()
            Else
                lblAdjtype.Style.Add("display", "none")
                'lblAdjtype.CssClass = "hiddencol"
                cboAdjustmentType.Style.Add("display", "none")
                'cboAdjustmentType.CssClass = "hiddencol"
                If hid_id.Value = "0" Then
                    cboAgainst.Enabled = True
                Else
                    cboAgainst.Enabled = False
                End If
            End If
            'If cboType.SelectedValue <> "2" Then
            '    If chkCash.Checked = True Then
            '        pnlCheque.Style.Add("display", "none")
            '    Else
            '        pnlCheque.Style.Add("display", "table-cell")
            '    End If
            '    'Else
            '    '    'pnlCheck.Visible = False
            '    '    'pnlCheque.Visible = False
            '    '    pnlCheck.CssClass = "hiddencol"
            '    '    pnlCheque.CssClass = "hiddencol"
            '    '    'pnlCheck.Style.Add("display", "none")
            '    '    'pnlCheque.Style.Add("display", "none")
            '    '    'pnlCheque.Attributes.Add("display", False)
            'End If
            If cboAgainst.SelectedValue = "2" Then
                If (Session("Paymentflag") <> Nothing And hid_id.Value <> 0) Then
                    'lblagainst.Text = "Actually Collected as Advance later Adjusted"
                    dt = CType(Session("SessPayment" & "_" & hidGID.Value), DataTable)
                    dt.Rows.Clear()
                    dt.AcceptChanges()
                    Session("SessPayment" & "_" & hidGID.Value) = dt
                    Me.THIRDLEVEL.gridFill()
                End If
            End If
            'End If
            If hid_SetFocus.Value = "1" Then
                cboType.Focus()
            End If
            lblError.Text = ""
            pnlLblError.Update()

            'Dhanam
            If cboAgainst.SelectedValue = "3" Then
                Me.THIRDLEVEL.Visible = False
                btnAutofill.Visible = False
                pnlautofill.Update()
            End If
            'Dhanam
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_loadGrid(ByVal sender As Object, ByVal e As EventArgs) Handles hidGridFill.ValueChanged
        Me.THIRDLEVEL.gridFill()
        'If hid_id.Value <> "0" Then
        '    btnAutofill.Style.Add("display", "none")
        '    pnlautofill.Update()
        'End If
    End Sub
    Protected Sub autofill(ByVal sender As Object, ByVal e As System.EventArgs) Handles Hidtesting.ValueChanged
        Try
            Dim dtPayment As New DataTable, obj As Object
            Dim strparam

            strparam = dbac.fn_concat("SupplierId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_SupplierID.Value, 1)
            strparam &= dbac.fn_concat("BranchId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_01119_S_PaymentAutoFill", strparam, "Autofill")
            dtPayment = ds.Tables("Autofill")
            Dim dblAmount As Double
            Dim against As Integer
            dblAmount = CDbl(txtAmount.Text)
            against = cboAgainst.SelectedValue
            Dim intIndex As Int16
            hid_total.Value = 0
            If against <> 2 Then
                For intIndex = 0 To dtPayment.Rows.Count - 1
                    If (CDbl(dblAmount - hid_total.Value) <= 0) Then
                        Exit For
                    End If
                    If (CDbl(dblAmount - hid_total.Value) >= dtPayment.Rows(intIndex)("PrevBalance")) Then
                        dtPayment.Rows(intIndex)("CurrPayment") = CDbl(dtPayment.Rows(intIndex)("PrevBalance"))
                        dtPayment.Rows(intIndex)("NewBalance") = 0
                        hid_total.Value = CDbl(hid_total.Value) + CDbl(dtPayment.Rows(intIndex)("PrevBalance"))
                    Else
                        dtPayment.Rows(intIndex)("CurrPayment") = CDbl(dblAmount - hid_total.Value)
                        dtPayment.Rows(intIndex)("NewBalance") = dtPayment.Rows(intIndex)("PrevBalance") - dtPayment.Rows(intIndex)("CurrPayment")
                        hid_total.Value = CDbl(hid_total.Value) + CDbl(dblAmount - hid_total.Value)
                    End If
                    dtPayment.AcceptChanges()
                Next
            End If

            Dim drDel() As DataRow
            drDel = dtPayment.Select("CurrPayment=0")
            For intIndex = 0 To drDel.Length - 1
                Dim delIndex As Int16 = dtPayment.Rows.IndexOf(drDel(intIndex))
                dtPayment.Rows(delIndex).Delete()
            Next
            dtPayment.AcceptChanges()
            'If cboAgainst.SelectedValue <> "3" Then
            txtUnAdjAmt.Text = Format(CDbl(txtAmount.Text) - CDbl(hid_total.Value), "F")
            pnlUnadjAmount.Update()
            If ds.Tables("Autofill").Rows.Count > 0 Then
                Session("SessPayment" & "_" & hidGID.Value) = dtPayment
                Me.THIRDLEVEL.gridFill()
                btnAutofill.Style.Add("display", "none")
                lblError.Text = ""
                pnlLblError.Update()
            Else
                lblError.Text = "No Pending Payable Bills for this Supplier"
                pnlLblError.Update()
            End If
            If chkCash.Checked = False Then
                sb_FocusChkNoTxt("txtNo")
            End If
            'End If

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Sub sb_FocusChkNoTxt(ByVal StrctrlNm As String)
        Try
            Dim txt_Ctrl As TextBox = CType(Me.txtNo, TextBox)
            Dim scr As ScriptManager = CType(Me.ScriptManager1, ScriptManager)
            scr.SetFocus(txt_Ctrl)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Public Sub sessionclear(ByVal sender As Object, ByVal e As EventArgs) Handles hid_Sessclr.ValueChanged
        Try
            Session("Paymentflag") = Nothing
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            hidmode.Value = Session("Paymentflag")
            If Not (Session("SessPayment" & "_" & hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessPayment" & "_" & hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessPayment" & "_" & hidGID.Value) = dt
            End If
            Me.THIRDLEVEL.gridFill()
            txtAmount.Enabled = True
            txtUnAdjAmt.Enabled = False
            chkCash.Enabled = True
            chkCheque.Enabled = True
            chkDD.Enabled = True
            cboType.Enabled = True
            cboAgainst.Enabled = True
            btnAutofill.Style.Add("display", "none")
            cboAdjustmentType.Style.Add("display", "none")
            lblAdjtype.Style.Add("display", "none")
            pnlCheque.Style.Add("display", "none")
            usrctrlSupplier.UsrCtrlText = " "
            usrctrlSupplier.UsrCtrlValue = "0"
            griddisplay(sender, e)
            Me.THIRDLEVEL.sb_ctrlEnable()
            Session("Paymentflag") = Nothing
            'chkCash.Enabled = True
            'chkCheque.Enabled = True
            'chkDD.Enabled = True
            'cboType.Enabled = True
            'cboAgainst.Enabled = True
            'txtAmount.Text = ""
            pnlautofill.Update()
            lblError.Text = ""
            pnlLblError.Update()
            lblError.Text = ""
            pnlLblError.Update()
            'cboBankBook.Items.Clear()
            'UpdatePanelSecond.Update()
            ScriptManager1.SetFocus(CType(usrctrlSupplier.FindControl("txtsearch"), TextBox))
        Catch ex As Exception
            Dim lblerrmsg As Label = CType(THIRDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Public Sub suppChange(ByVal sender As Object, ByVal e As EventArgs) Handles hid_SupplierChange.ValueChanged
        Try
            txtOpeningAmount.Text = "0.00"
            udpOpAmount.Update()


            If hid_id.Value = "0" Then
                If Not (Session("SessPayment" & "_" & hidGID.Value) Is Nothing) Then
                    Dim dt As New DataTable
                    dt = CType(Session("SessPayment" & "_" & hidGID.Value), DataTable)
                    dt.Rows.Clear()
                    dt.AcceptChanges()
                    Session("SessPayment" & "_" & hidGID.Value) = dt
                    Me.THIRDLEVEL.gridFill()
                End If

                If cboAgainst.SelectedValue <> "3" Then 'Dhanam
                    btnAutofill.Style.Add("display", "none")
                    pnlautofill.Update()
                    If txtAmount.Text <> "" Then
                        txtUnAdjAmt.Text = Format(CDbl(txtAmount.Text), "F")

                        If txtOpeningAmount.Text <> "" Then
                            txtUnAdjAmt.Text = Format(CDbl(txtUnAdjAmt.Text) - CDbl(txtOpeningAmount.Text), "F")
                        End If

                        pnlUnadjAmount.Update()
                    End If
                End If
            End If

            'Dhanam
            If cboAgainst.SelectedValue = "3" Then
                btnAutofill.Style.Add("display", "none")
                pnlautofill.Update()
                txtUnAdjAmt.Text = "0.00"
                pnlUnadjAmount.Update()
            End If
            'Dhanam

            lblError.Text = ""
            pnlLblError.Update()
            If cboAgainst.SelectedValue <> "3" Then
                sb_FocusBtn("btnAutofill")
            End If

            If hid_SetFocus.Value = "1" Then
                sb_FocusDD("cboType")
                hid_SetFocus.Value = "0"
            End If

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Sub sb_FocusBtn(ByVal StrctrlNm As String)
        Try
            Dim btn_Ctrl As Button = CType(Me.btnAutofill, Button)
            Dim scr As ScriptManager = CType(Me.ScriptManager1, ScriptManager)
            scr.SetFocus(btn_Ctrl)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Sub sb_FocusTxt(ByVal StrctrlNm As String)
        Try
            Dim txt_Ctrl As TextBox = CType(Me.txtReference, TextBox)
            Dim scr As ScriptManager = CType(Me.ScriptManager1, ScriptManager)
            scr.SetFocus(txt_Ctrl)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_FocusDDL(ByVal StrctrlNm As String)
        Try
            Dim usrSL As Usr_Ctrl_SearchListVer2 = CType(Me.usrctrlSupplier, Usr_Ctrl_SearchListVer2)
            Dim pn As TextBox = CType(usrSL.FindControl("txtsearch"), TextBox)
            Dim scr As ScriptManager = CType(Me.ScriptManager1, ScriptManager)
            scr.SetFocus(pn)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_FocusDD(ByVal StrctrlNm As String)
        Try
            Dim pn As DropDownList = CType(Me.cboType, DropDownList)
            Dim scr As ScriptManager = CType(Me.ScriptManager1, ScriptManager)
            scr.SetFocus(pn)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
End Class
