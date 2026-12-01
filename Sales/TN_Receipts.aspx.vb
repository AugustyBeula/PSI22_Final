Imports System
Imports System.Data
Imports System.Configuration
Imports System.Collections
Imports System.Web
Imports System.Web.Security
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.Web.UI.WebControls.WebParts

Imports System.Xml
Imports System.IO
Partial Class TN_Receipts
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim ds As New DataSet
    Shared stragain, strPureAdvance As Integer
    Dim strSearchList As New SearchList
    Dim hidmode As HiddenField
    Dim RGID As String()
    Dim guidString As String
    Dim RID As String
    Dim GID As String

    Protected Sub LastVoucherNo(ByVal sender As Object, ByVal e As EventArgs) Handles hid_LastVoNo.ValueChanged
        Dim strparam As String = ""
        If cboType.SelectedValue = 2 Then
            txtOpeningAmount.Text = 0
            'txtOpeningAmount.Enabled = False
            udpOpAmount.Update()
            If cboAdjustmentType.SelectedValue <> -1 Then
                strparam = dbac.fn_concat("AdjustmentTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, cboAdjustmentType.SelectedValue, 0)
                ds = dbac.fn_sp_DataSetTblNm("USP_10438_S_AdjusmentVoucherTypeID", strparam, "AdjustmentVoucherID")
                lblLastRectNO.Text = strSearchList.fnLastVNO_FA("tmFA_Vouchers", ds.Tables("AdjustmentVoucherID").Rows(0)("FA_VoucherTypeID"), 1)
                pnlLastRectNO.Update()
            Else
                lblLastRectNO.Text = 0
                pnlLastRectNO.Update()
            End If
            'lblLastRectNO.Text = strSearchList.fnLastVNO_FA("tmReceipts", 2, 0)
            'pnlLastRectNO.Update()
        ElseIf cboType.SelectedValue = 1 Then
            'txtOpeningAmount.Enabled = True
            udpOpAmount.Update()

            lblLastRectNO.Text = strSearchList.fnLastVNO_FA("tmFA_Vouchers", 1, 1)
            pnlLastRectNO.Update()
        ElseIf cboType.SelectedValue = 3 Then
            txtOpeningAmount.Text = 0
            'txtOpeningAmount.Enabled = False
            udpOpAmount.Update()
            lblLastRectNO.Text = strSearchList.fnLastVNO_FA("tmFA_Vouchers", 5, 1)
            pnlLastRectNO.Update()
        ElseIf cboType.SelectedValue = 4 Then

            strparam = dbac.fn_concat("ReturnCredit", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 20017, 0)
            ds = dbac.fn_sp_DataSetTblNm("USP_20203_S_VouchertypeID_aOptions", strparam, "ReturnCredit")
            lblLastRectNO.Text = strSearchList.fnLastVNO_FA("tmFA_Vouchers", ds.Tables("ReturnCredit").Rows(0)("ReturnCreditVoucherTypeID"), 1)
            pnlLastRectNO.Update()
        End If
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            Session("CustSuppIndex") = Nothing
            Session("PurchaseIndex") = Nothing
            Session("SalesIndex") = 9
            Session("OtherChargesIndex") = 8
            ' Session("PayRecIndex") = 2
            sb_ModuleDet()
            lblReconsileDate.Style.Add("display", "none")

            'If Page.IsPostBack Then Exit Sub


            Dim ReportFileNameMainMaster As String
            Dim xmlDoc As New XmlDocument()
            Dim specificRootId As String
            Dim speRootIdOther As String
            Dim specificRootName As String
            Dim specificLbr As String
            Dim xpathQuery As String
            Dim specificRootNode As XmlNode
            Dim sessionDtNameNode As XmlNode
            Dim sessionDelIdNameNode As XmlNode
            Dim xpathQueryother As String
            Dim specificRootNodeother As XmlNode
            Dim sessionDtNameNodeother As XmlNode
            Dim sessionDtDelNodeother As XmlNode

            Dim xpathQuerylabr As String
            Dim sessionDtNameNodelbr As XmlNode
            Dim sessionDtDelNodelbr As XmlNode


            If Not Page.IsPostBack Then

                Dim guid As Guid = guid.NewGuid()     ' Generate a new GUID
                guidString = guid.ToString()
                hidGID.Value = guidString

            End If



            'Loading XML
            ReportFileNameMainMaster = Server.MapPath("~\xml") & "\IdeaGridXMLFileVer8.xml"
            xmlDoc.Load(ReportFileNameMainMaster)

            specificRootName = "GD_Receipts"
            speRootIdOther = "GD_OnBeHalfReceipt"
         

            ' Construct the XPath query to select the specific root node For Item Grid
            xpathQuery = String.Format("//{0}", specificRootName)
            specificRootNode = xmlDoc.SelectSingleNode(xpathQuery)
            ' Select the nodes to be updated
            sessionDtNameNode = specificRootNode.SelectSingleNode("properties/SessionDtName")
            sessionDelIdNameNode = specificRootNode.SelectSingleNode("properties/SessionDelIdName")


            ' Construct the XPath query to select the specific root node for Othercharges
            xpathQueryother = String.Format("//{0}", speRootIdOther)
            specificRootNodeother = xmlDoc.SelectSingleNode(xpathQueryother)
            ' Select the nodes to be updated
            sessionDtNameNodeother = specificRootNodeother.SelectSingleNode("properties/SessionDtName")
            sessionDtDelNodeother = specificRootNodeother.SelectSingleNode("properties/SessionDelIdName")



    


            ' Check if nodes are found and update their values by appending the GUID
            If sessionDtNameNode IsNot Nothing Then
                sessionDtNameNode.InnerText &= "_" & hidGID.Value
            End If

            If sessionDelIdNameNode IsNot Nothing Then
                sessionDelIdNameNode.InnerText &= "_" & hidGID.Value
            End If
            If sessionDtNameNodeother IsNot Nothing Then
                sessionDtNameNodeother.InnerText &= "_" & hidGID.Value
            End If

            If sessionDtDelNodeother IsNot Nothing Then
                sessionDtDelNodeother.InnerText &= "_" & hidGID.Value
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

            Me.ClientScript.RegisterStartupScript(Me.GetType, "ReceiptDate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtreqdt',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
            If txtChqDate.Visible = True Then
                Me.ClientScript.RegisterStartupScript(Me.GetType, "ChqDate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtChqDate',ifFormat:'dd-M-y',button:'btnChqDate',singleClick:false});</SCRIPT>")
            End If
            Session("sessionquery") = "tmRep.branchid=" & Session("branchid") & " and year=" & Session("FinYear")

            txtVoucherNo.Enabled = False
            txtUnAdjAmt.Enabled = False
            hidyear.Value = Session("FinYear")
            hiddate.Value = dbac.fn_LocalDt(Session("offset"))
            cboType.Attributes.Add("OnLoad", "return fntype1();")
            txtreqdt.Text = dbac.fn_LocalDt(Session("timeoffset"))

            If (Not Request.QueryString("id") Is Nothing) Then
                hidReceiptid.Value = Request.QueryString("id").ToString()
            Else
                hidReceiptid.Value = 0
            End If
            '  hidCustomerid.Value =  
            hid_branch.Value = Session("BranchID")
            hidmode = CType(AMDVC.FindControl("ctrlmode"), HiddenField)

            If Not Request.QueryString("SessFlag") Is Nothing Then
                Session("Receiptflag") = Request.QueryString("SessFlag")
            End If
            If (Session("Receiptflag") <> Nothing And Request.QueryString("id") <> 0) Then
                hidmode.Value = Session("Receiptflag")
            Else
                hidmode.Value = "0"
                Me.ClientScript.RegisterStartupScript(Me.GetType, "Type", "<script language='javascript'>fntype();</script>")
                Me.ClientScript.RegisterStartupScript(Me.GetType, "ChCash", "<script language='javascript'>fnchequedel();</script>")
            End If

            If (Request.QueryString("FA_VFlag") = 1) Then
                hidmode.Value = 1
                Session("Receiptflag") = 1
            End If

            Me.ClientScript.RegisterStartupScript(Me.GetType, "Load", "<script language='javascript'>fnload(1);</script>")

            Me.ClientScript.RegisterStartupScript(Me.GetType, "OnBeHalf", "<script language='javascript'>fnpnlOnBeHalfPopup();</script>")
            chkCash.Checked = True
            'If chkCash.Checked = True Then
            '     Me.ClientScript.RegisterStartupScript(Me.GetType,"ChCash", "<script language='javascript'>fnchequedel();</script>")
            'End If


            If Not Page.IsPostBack Then
                Session("SessReceiptID" + "_" + hidGID.Value) = Nothing
                Session("SessOnBehalfReceiptID" + "_" + hidGID.Value) = Nothing
                hidGridFormat.Value = dbac.fnFormatGridVer1("GD_Receipts", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
                hidOnBeHalfFormat.Value = dbac.fnFormatGridVer1("GD_OnBeHalfReceipt", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
                Dim ArSQL As ArrayList = New ArrayList()
                Dim ArParam As ArrayList = New ArrayList()
                Dim ArTblNm As ArrayList = New ArrayList()
                Dim strparam As String = ""
                modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
                strparam = ""
                ArSQL.Add("SP_01091_S_AdjTypes")
                ArTblNm.Add("AdjType")
                ArParam.Add(strparam)
                strparam = ""
                Dim pn As TextBox = CType(usrctrlCustomer.FindControl("txtsearch"), TextBox)
                ScriptManager1.SetFocus(pn)

                strparam = dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 139, 0)
                ArSQL.Add("SP_10300_S_ReceiptAOption")
                ArTblNm.Add("AOptionDate")
                ArParam.Add(strparam)

                'Dhanam
                strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
                ArSQL.Add("USP_11056_S_ReceiptBankBooks")
                ArTblNm.Add("Bank Book")
                ArParam.Add(strparam)
                'Dhanam


                If Request.QueryString("id") <> 0 And Session("Receiptflag") <> Nothing Then
                    strparam = dbac.fn_concat("ReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Request.QueryString("id"), 1)
                    strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 0)
                    ArSQL.Add("SP_01096_S_Receipts")
                    ArParam.Add(strparam)
                    ArTblNm.Add("Rep")
                End If


                ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

                If Not ds Is Nothing Then
                    sb_Rights()

                    If ds.Tables("AOptionDate").Rows.Count > 0 Then
                        hid_AODate.Value = ds.Tables("AOptionDate").Rows(0)("Value")
                    End If

                    dbac.sb_SelectInAssign(cboAdjustmentType, "Name", "Adjustmentid", ds.Tables("AdjType"))
                    dbac.sb_SelectInList(cboAdjustmentType, -1)
                    dbac.sb_SelectInAssign(cboBankBook, "Name", "Fa_LedgerID", ds.Tables("Bank Book")) 'Dhanam

                    If ds.Tables("Bank Book1").Rows.Count > 0 Then
                        hid_BankBook1.Value = ds.Tables("Bank Book1").Rows(0)("Fa_LedgerID")
                    End If

                    If cboAdjustmentType.Items.Count = 2 Then
                        cboAdjustmentType.SelectedIndex = "1"
                    End If


                    If Request.QueryString("id") <> 0 And Session("Receiptflag") <> Nothing Then
                        If (ds.Tables("Rep").Rows.Count > 0) Then
                            If ds.Tables("Rep1").Rows.Count >= 1 Then
                                usrctrlCustomer.UsrCtrlEnabled = False
                                usrctrlCustomer.UsrCtrl_AcceptChanges()
                            End If

                            If CInt(ds.Tables("Rep").Rows(0)("Against")) = 3 Then
                                usrctrlCustomer.UsrCtrlEnabled = False
                                usrctrlCustomer.UsrCtrl_AcceptChanges()
                            End If
                            Me.ClientScript.RegisterStartupScript(Me.GetType, "Print", "<script language='javascript'>fnPrint();</script>")

                            If Not IsDBNull(ds.Tables("Rep").Rows(0)("ReceiptType")) Then
                                dbac.sb_SelectIn_AddList(cboType, ds.Tables("Rep").Rows(0)("RepTypeName"), ds.Tables("Rep").Rows(0)("ReceiptType"))
                                cboType.Enabled = False

                                If cboType.SelectedValue <> 1 Or cboType.SelectedValue <> 4 Then
                                    txtOpeningAmount.Text = 0
                                    'txtOpeningAmount.Enabled = False
                                    udpOpAmount.Update()
                                Else
                                    txtOpeningAmount.Text = 0
                                    'txtOpeningAmount.Enabled = True
                                    udpOpAmount.Update()
                                End If

                            End If

                            If Not IsDBNull(ds.Tables("Rep").Rows(0)("AdjustmentTypeID")) Then
                                dbac.sb_SelectIn_AddList(cboAdjustmentType, ds.Tables("Rep").Rows(0)("AdjustmentType"), ds.Tables("Rep").Rows(0)("AdjustmentTypeID"))
                                cboAdjustmentType.Enabled = False
                            End If


                            If hidyear.Value = ds.Tables("Rep").Rows(0)("Year") Then
                                If Not IsDBNull(ds.Tables("Rep").Rows(0)("No")) Then
                                    txtVoucherNo.Text = ds.Tables("Rep").Rows(0)("No")
                                    txtVoucherNo.Enabled = False
                                End If
                            Else
                                If Not IsDBNull(ds.Tables("Rep").Rows(0)("No")) Then
                                    txtVoucherNo.Text = ds.Tables("Rep").Rows(0)("No") & "/" & ds.Tables("Rep").Rows(0)("Year")
                                    txtVoucherNo.Enabled = False
                                End If
                            End If

                            If Not IsDBNull(ds.Tables("Rep").Rows(0)("Reconsiled")) Then
                                If ds.Tables("Rep").Rows(0)("Reconsiled") = 1 Then
                                    lblReconsileDate.Style.Add("display", "table-cell")
                                    lblReconsileDate.Text = "ReconsileDate : " & ds.Tables("Rep").Rows(0)("ReconsiledDate")
                                    divdt.Style.Add("display", "none")
                                End If
                            End If

                            If Not IsDBNull(ds.Tables("Rep").Rows(0)("Date")) Then
                                txtreqdt.Text = ds.Tables("Rep").Rows(0)("Date")
                            End If

                            If Not IsDBNull(ds.Tables("Rep").Rows(0)("Reference")) Then
                                txtReference.Text = ds.Tables("Rep").Rows(0)("Reference")
                            End If

                            If Not IsDBNull(ds.Tables("Rep").Rows(0)("CustomerName")) Then
                                'txtCustomer.Text = ds.Tables("Rep").Rows(0)("CustomerName")
                                'txtCustomer.Enabled = False
                                usrctrlCustomer.UsrCtrlText = ds.Tables("Rep").Rows(0)("CustomerName")
                                usrctrlCustomer.UsrCtrl_AcceptChanges()
                            End If

                            If Not IsDBNull(ds.Tables("Rep").Rows(0)("CustomerID")) Then
                                hidCustomerid.Value = ds.Tables("Rep").Rows(0)("CustomerID")
                                usrctrlCustomer.UsrCtrlValue = ds.Tables("Rep").Rows(0)("CustomerID")
                                usrctrlCustomer.UsrCtrl_AcceptChanges()
                            End If

                            If Not IsDBNull(ds.Tables("Rep").Rows(0)("ChequeNumber")) Then
                                txtNo.Text = ds.Tables("Rep").Rows(0)("ChequeNumber")
                            End If

                            If Not IsDBNull(ds.Tables("Rep").Rows(0)("ChequeDate")) Then
                                txtChqDate.Text = ds.Tables("Rep").Rows(0)("ChequeDate")
                            End If

                            If Not IsDBNull(ds.Tables("Rep").Rows(0)("InchargeID")) Then
                                ExecutiveSearch.UsrCtrlValue = ds.Tables("Rep").Rows(0)("InchargeID")
                                ExecutiveSearch.UsrCtrl_AcceptChanges()
                            End If

                            If Not IsDBNull(ds.Tables("Rep").Rows(0)("ExecutiveName")) Then
                                ExecutiveSearch.UsrCtrlText = ds.Tables("Rep").Rows(0)("ExecutiveName")
                                ExecutiveSearch.UsrCtrl_AcceptChanges()
                            End If

                            If Not IsDBNull(ds.Tables("Rep").Rows(0)("PreParedByID")) Then
                                Preparedby.UsrCtrlValue = ds.Tables("Rep").Rows(0)("PreParedByID")
                                Preparedby.UsrCtrl_AcceptChanges()
                            End If

                            If Not IsDBNull(ds.Tables("Rep").Rows(0)("PreParedByName")) Then
                                Preparedby.UsrCtrlText = ds.Tables("Rep").Rows(0)("PreParedByName")
                                Preparedby.UsrCtrl_AcceptChanges()
                            End If


                            If Not IsDBNull(ds.Tables("Rep").Rows(0)("ReceivedBy")) Then
                                txtReceivedThourgh.Text = ds.Tables("Rep").Rows(0)("ReceivedBy")
                            End If

                            If Not IsDBNull(ds.Tables("Rep").Rows(0)("ChequeBank")) Then
                                txtBankDeatails.Text = ds.Tables("Rep").Rows(0)("ChequeBank")
                            End If

                            If Not IsDBNull(ds.Tables("Rep").Rows(0)("FA_LedgerID")) Then
                                dbac.sb_SelectIn_AddList(cboBankBook, ds.Tables("Rep").Rows(0)("BankBook"), ds.Tables("Rep").Rows(0)("FA_LedgerID"))
                            End If


                            If Not IsDBNull(ds.Tables("Rep").Rows(0)("Against")) Then
                                hid_ChkAgainst.Value = ds.Tables("Rep").Rows(0)("Against")
                                dbac.sb_SelectIn_AddList(cboAgainst, ds.Tables("Rep").Rows(0)("AgainstName"), ds.Tables("Rep").Rows(0)("Against"))
                                stragain = ds.Tables("Rep").Rows(0)("Against")
                            End If

                            Dim intAgainst As Integer
                            If Not IsDBNull(ds.Tables("Rep").Rows(0)("Against")) Then
                                intAgainst = ds.Tables("Rep").Rows(0)("Against")
                                If intAgainst = 1 Then
                                    cboAgainst.Enabled = False
                                Else
                                    'griddisplay(sender, e)
                                    griddisplayupdatemode()
                                End If
                            End If

                            If Not IsDBNull(ds.Tables("Rep").Rows(0)("OpeningAmount")) Then
                                txtOpeningAmount.Text = ds.Tables("Rep").Rows(0)("OpeningAmount")
                            End If


                            If Not IsDBNull(ds.Tables("Rep").Rows(0)("Amount")) Then
                                txtAmount.Text = ds.Tables("Rep").Rows(0)("Amount")
                                'if cboAgainst.SelectedValue<>
                                If intAgainst <> 2 Then
                                    txtAmount.Enabled = False
                                    btnfill.Visible = False
                                Else
                                    txtAmount.Enabled = True
                                    btnfill.Visible = False
                                End If
                                If cboType.SelectedValue = 3 Then
                                    FIFTHLEVEL.Visible = False
                                    pnlOtherBranchInfo.Style.Add("display", "table-cell")
                                    pnlOnbehalfInfo.Update()
                                    pnlgridother.Update()
                                    txtAmount.Enabled = False
                                    btnfill.Visible = False
                                End If
                                If cboType.SelectedValue = 4 Then
                                    FIFTHLEVEL.Visible = False
                                    pnlOnbehalfInfo.Update()
                                    pnlgridother.Update()
                                    txtAmount.Enabled = False
                                    btnfill.Visible = False
                                End If
                            End If

                            If Not IsDBNull(ds.Tables("Rep").Rows(0)("AllDelFlg")) Then
                                Dim intAllowedDeleted As Integer = CInt(ds.Tables("Rep").Rows(0)("AllDelFlg"))

                                If intAllowedDeleted = 1 Then
                                    Dim btnDelete As HtmlInputButton = CType(AMDVC.FindControl("btnDel"), HtmlInputButton)
                                    btnDelete.Disabled = True
                                    divdt.Style.Add("display", "none")
                                End If
                            End If


                            If Not IsDBNull(ds.Tables("Rep").Rows(0)("PureAdvance")) Then
                                strPureAdvance = ds.Tables("Rep").Rows(0)("PureAdvance")
                            End If

                            If Not IsDBNull(ds.Tables("Rep").Rows(0)("UnAdjustedAmount")) Then
                                txtUnAdjAmt.Text = ds.Tables("Rep").Rows(0)("UnAdjustedAmount")
                                'hidtotal.Value = Format(ds.Tables("Rep").Rows(0)("UnAdjustedAmount"), "F")
                            End If

                            If Not IsDBNull(ds.Tables("Rep").Rows(0)("Remarks")) Then
                                txtNarration.Text = ds.Tables("Rep").Rows(0)("Remarks")
                            End If

                            If Not IsDBNull(ds.Tables("Rep").Rows(0)("FReceiptID")) Then
                                hidFromReceiptID.Value = ds.Tables("Rep").Rows(0)("FReceiptID")
                            End If

                            If Not IsDBNull(ds.Tables("Rep").Rows(0)("FDate")) Then
                                txtFromReceiptDate.Text = ds.Tables("Rep").Rows(0)("FDate")
                            End If
                            If Not IsDBNull(ds.Tables("Rep").Rows(0)("FNo")) Then
                                txtFromReceiptNo.Text = ds.Tables("Rep").Rows(0)("FNo")
                            End If

                            If Not IsDBNull(ds.Tables("Rep").Rows(0)("Name")) Then
                                txtFromBranch.Text = ds.Tables("Rep").Rows(0)("Name")
                            End If

                            If Not IsDBNull(ds.Tables("Rep").Rows(0)("SaleReturnID")) Then
                                hidSaleReturnID.Value = ds.Tables("Rep").Rows(0)("SaleReturnID")
                            End If

                            If Not IsDBNull(ds.Tables("Rep").Rows(0)("Mode")) Then
                                Dim inttype As Int16
                                inttype = ds.Tables("Rep").Rows(0)("Mode")
                                If inttype = 1 Then
                                    chkCash.Checked = True
                                    cboBankBook.Enabled = False
                                ElseIf inttype = 2 Then
                                    chkCheque.Checked = True
                                    cboBankBook.Enabled = True
                                ElseIf inttype = 3 Then
                                    chkBankTr.Checked = True
                                    cboBankBook.Enabled = True
                                    'pnlOnBeHalf.Style.Add("display", "hiddencol")
                                    'pnlOnBeJournal.Update()
                                    'pnlOtherBranchInfo.Style.Add("display", "none")
                                    'pnlOnbehalfInfo.Update()
                                    'chkJournal.Checked = True
                                End If
                            End If
                            btnSearch.Style.Add("display", "none")
                            ' btnnew.Style.Add("display", "none")
                            If stragain = 1 And strPureAdvance = 1 Then
                                lblagainst.Text = "Actually Collected as Advance later Adjusted"
                            End If
                            If intAgainst = 2 Then
                                sb_FocusCBO("cboAgainst")
                            End If

                            If Not IsDBNull(ds.Tables("Rep").Rows(0)("Ref_FA_ChequeBounce")) Then
                                Dim intRef_FA_VoucherID As Integer
                                intRef_FA_VoucherID = ds.Tables("Rep").Rows(0)("Ref_FA_ChequeBounce")
                                If intRef_FA_VoucherID >= 1 Then
                                    lblReconsileDate.Style.Add("display", "table-cell")
                                    lblReconsileDate.Text = "ChequeBounceDate : " & ds.Tables("Rep").Rows(0)("ReconsiledDate")
                                    divdt.Style.Add("display", "none")
                                    Dim btnUpdate As HtmlInputButton = CType(AMDVC.FindControl("btnMod"), HtmlInputButton)
                                    Dim btnDelete As HtmlInputButton = CType(AMDVC.FindControl("btnDel"), HtmlInputButton)
                                    btnUpdate.Disabled = True
                                    btnDelete.Disabled = True
                                End If
                            End If


                            If Not IsDBNull(ds.Tables("Rep").Rows(0)("Audited")) Then
                                If ds.Tables("Rep").Rows(0)("Audited") = 1 Then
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

                        End If
                    End If

                End If
            End If
            Session("sessionPopUpQuery") = " tmsales.Customerid =" & hidCustomerid.Value & " and tmsales.branchid=" & Session("branchid")
            If Not IsPostBack Then
                LastVoucherNo(sender, e)
            End If

            If Request.QueryString("VoucherFinYear") <> Nothing Then
                If Request.QueryString("VoucherFinYear") <> Session("Finyear") Then
                    Me.ClientScript.RegisterStartupScript(Me.GetType, "lock", "<script language='javascript'>fnlock();</script>")

                End If
            End If


        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_loadGrid(ByVal sender As Object, ByVal e As EventArgs) Handles hidGridFill.ValueChanged
        Me.THIRDLEVEL.gridFill()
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
            If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try

    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.RECEIPTS
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub

    Sub griddisplayupdatemode()
        Try
            Dim dt As New DataTable
            Dim obj As Object
            hidcustomerchage.Value = True
            If cboAgainst.SelectedValue = "2" Then
                'Me.THIRDLEVEL.Visible = False
                PnlThirdLevel.Style.Add("display", "none")
                lblagainst.Visible = True
                pnlgrid.Update()
                If txtAmount.Text <> "" Then
                    If txtOpeningAmount.Text = "" Then
                        txtOpeningAmount.Text = "0"
                    End If
                    If hid_Gridtotal.Value = "" Then
                        hid_Gridtotal.Value = "0"
                    End If
                    If hid_OnBeGridtot.Value = "" Then
                        hid_OnBeGridtot.Value = "0"
                    End If
                    txtUnAdjAmt.Text = Format(CDbl(txtAmount.Text - (CDbl(txtOpeningAmount.Text) + CDbl(hid_OnBeGridtot.Value) + CDbl(hid_Gridtotal.Value))), "F")


                    'txtUnAdjAmt.Text = Format(CDbl(txtAmount.Text), "F")
                End If
                pnlUnAdjAmount.Update()
                btnfill.Visible = False
                pnlautofill.Update()
            Else
                'Me.THIRDLEVEL.Visible = True
                PnlThirdLevel.Style.Add("display", "table-cell")
                'lblagainst.Text = ""
                lblagainst.Visible = False
                pnlgrid.Update()
                'If hidReceiptid.Value = "0" Then
                btnfill.Visible = False
                pnlautofill.Update()
                'End If
                dt = CType(Session("SessReceipt" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessReceipt" + "_" + hidGID.Value) = dt
                Me.THIRDLEVEL.gridFill()
            End If
            If cboType.SelectedValue = 2 Then
                'lblAdjtype.CssClass = "viscol"
                'cboAdjustmentType.CssClass = "viscol"
                'cboAgainst.Enabled = False
                lblAdjtype.Style.Add("display", "table-cell")
                cboAdjustmentType.Style.Add("display", "table-cell")
                cboAgainst.Enabled = False
                cboType.Focus()
            Else
                'lblAdjtype.CssClass = "hiddencol"
                'cboAdjustmentType.CssClass = "hiddencol"
                lblAdjtype.Style.Add("display", "none")
                cboAdjustmentType.Style.Add("display", "none")
                cboAgainst.Enabled = True
            End If
            If cboType.SelectedValue <> "2" Then
                If chkCash.Checked = True Then
                    pnlCheque.Style.Add("display", "none")
                Else
                    pnlCheque.Style.Add("display", "table-cell")
                End If
            End If
            If cboAgainst.SelectedValue = "2" Then
                If (Session("Receiptflag") <> Nothing And Request.QueryString("id") <> 0) Then
                    If Not Session("SessReceipt" + "_" + hidGID.Value) Is Nothing Then
                        dt = CType(Session("SessReceipt" + "_" + hidGID.Value), DataTable)
                        dt.Rows.Clear()
                        dt.AcceptChanges()
                        Session("SessReceipt" + "_" + hidGID.Value) = dt
                        Me.THIRDLEVEL.gridFill()
                    End If
                End If
            End If
            If hid_SetFocus.Value = "1" Then
                cboType.Focus()
            End If
            lblErr.Text = ""
            pnlLblError.Update()

            'Dhanam
            If cboAgainst.SelectedValue = "3" Then
                'Me.THIRDLEVEL.Visible = False
                PnlThirdLevel.Style.Add("display", "none")
                FIFTHLEVEL.Visible = False
                btnfill.Visible = False
                pnlautofill.Update()
            End If
            'Dhanam

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Protected Sub griddisplay(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidagainst.ValueChanged
        Try
            Dim dt, dtOnBehalf As New DataTable
            Dim gv As GridView
            Dim obj As Object
            'Dhanam
            If Not Session("SessReceipt" + "_" + hidGID.Value) Is Nothing Then
                dt = CType(Session("SessReceipt" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessReceipt" + "_" + hidGID.Value) = dt
                Me.THIRDLEVEL.gridFill()
            End If

            'If Not (Session("SessOnBehalfReceipt") Is Nothing) Then
            '    'Dim dtOnBehalf As DataTable
            '    dtOnBehalf = CType(Session("SessOnBehalfReceipt"), DataTable)
            '    dtOnBehalf.Rows.Clear()
            '    dtOnBehalf.AcceptChanges()
            '    Session("SessOnBehalfReceipt") = dtOnBehalf
            '    'Me.FIFTHLEVEL.gridFill()
            'End If

            'obj = FIFTHLEVEL.FindControl("SECONDLEVEL") ' resetting other charges grid
            'obj.bolHeaderFlag = False
            'obj.GridView_DataBind()
            'obj.GridHeader()
            'gv = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            'gv.FooterRow.Visible = False
            'gv.Rows(0).Visible = False

            'Me.FIFTHLEVEL.gridFill()
            'Me.FIFTHLEVEL.sb_ctrlEnable()

            'pnlOtherBranchInfo.Style.Add("display", "none")
            'pnlOnbehalfInfo.Update()
            'pnlgridother.Update()

            'hidcustomerchage.Value = True
            If cboAgainst.SelectedValue = "2" Then
                'Me.THIRDLEVEL.Visible = False
                PnlThirdLevel.Style.Add("display", "none")
                lblagainst.Visible = True
                pnlgrid.Update()
                If txtAmount.Text <> "" Then

                    If txtOpeningAmount.Text = "" Then
                        txtOpeningAmount.Text = "0"
                    End If
                    If hid_Gridtotal.Value = "" Then
                        hid_Gridtotal.Value = "0"
                    End If
                    hid_Gridtotal.Value = "0"
                    If hid_OnBeGridtot.Value = "" Then
                        hid_OnBeGridtot.Value = "0"
                    End If
                    txtUnAdjAmt.Text = Format(CDbl(txtAmount.Text - (CDbl(txtOpeningAmount.Text) + CDbl(hid_Gridtotal.Value) + CDbl(hid_OnBeGridtot.Value))), "F")

                    'txtUnAdjAmt.Text = Format(CDbl(txtAmount.Text), "F")
                End If
                'If (Request.QueryString("id") Is Nothing) Then
                '    txtAmount.Text = ""
                '    txtUnAdjAmt.Text = ""
                'End If
                pnlUnAdjAmount.Update()
                btnfill.Visible = False
                pnlautofill.Update()
                If (Request.QueryString("id") Is Nothing) Then
                    ' txtAmount.Text = ""
                    ' txtUnAdjAmt.Text = ""
                    'dtOnBehalf = CType(Session("SessOnBehalfReceipt"), DataTable)
                    'dtOnBehalf.Rows.Clear()
                    'dtOnBehalf.AcceptChanges()
                    'Session("SessOnBehalfReceipt") = dtOnBehalf
                    'Me.FIFTHLEVEL.gridFill()
                    'pnlgridother.Update()
                End If
            Else
                If (Request.QueryString("id") Is Nothing) Then
                    'txtAmount.Text = ""
                    ' txtUnAdjAmt.Text = ""
                    'dtOnBehalf = CType(HttpContext.Current.Session("SessOnBehalfReceipt"), DataTable)
                    'dtOnBehalf.Rows.Clear()
                    'dtOnBehalf.AcceptChanges()
                    'Session("SessOnBehalfReceipt") = dtOnBehalf
                    'Me.FIFTHLEVEL.gridFill()
                    'pnlgridother.Update()
                End If

                'Me.THIRDLEVEL.Visible = True
                PnlThirdLevel.Style.Add("display", "table-cell")
                'lblagainst.Text = ""
                lblagainst.Visible = False
                pnlgrid.Update()
                'If hidReceiptid.Value = "0" Then
                If cboAgainst.SelectedValue <> "3" Then 'Dhanam
                    btnfill.Visible = False
                    pnlautofill.Update()
                End If
                'End If
                dt = CType(Session("SessReceipt" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessReceipt" + "_" + hidGID.Value) = dt
                Me.THIRDLEVEL.gridFill()
            End If
            If cboType.SelectedValue = 2 Then
                'lblAdjtype.CssClass = "viscol"
                'cboAdjustmentType.CssClass = "viscol"
                'cboAgainst.Enabled = False
                lblAdjtype.Style.Add("display", "table-cell")
                cboAdjustmentType.Style.Add("display", "table-cell")
                cboAgainst.Enabled = False
                cboType.Focus()
            Else
                'lblAdjtype.CssClass = "hiddencol"
                'cboAdjustmentType.CssClass = "hiddencol"
                lblAdjtype.Style.Add("display", "none")
                cboAdjustmentType.Style.Add("display", "none")
                cboAgainst.Enabled = True
            End If
            If cboType.SelectedValue <> "2" Then
                If chkCash.Checked = True Then
                    pnlCheque.Style.Add("display", "none")
                Else
                    pnlCheque.Style.Add("display", "table-cell")
                End If
            End If
            If cboAgainst.SelectedValue = "2" Then
                If (Session("Receiptflag") <> Nothing And Request.QueryString("id") <> 0) Then
                    dt = CType(Session("SessReceipt" + "_" + hidGID.Value), DataTable)
                    dt.Rows.Clear()
                    dt.AcceptChanges()
                    Session("SessReceipt" + "_" + hidGID.Value) = dt
                    Me.THIRDLEVEL.gridFill()
                End If
            End If
            If hid_SetFocus.Value = "1" Then
                cboType.Focus()
            End If
            lblErr.Text = ""
            pnlLblError.Update()

            'Dhanam
            If cboAgainst.SelectedValue = "3" Then
                'Me.THIRDLEVEL.Visible = False
                PnlThirdLevel.Style.Add("display", "none")
                FIFTHLEVEL.Visible = False
                btnfill.Visible = False
                pnlautofill.Update()
            End If
           
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Protected Sub dropdowndisplay(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidtype.ValueChanged
        'If cboType.SelectedValue = 2 Then
        '    cboAdjustmentType.Visible = True
        '    lblAdjtype.Visible = True
        '    UpdatePanelSecond.Update()
        '    pnlCheck.Visible = False
        '    pnlCheque.Visible = False
        '    cboAgainst.SelectedItem.Text = "Sales"
        '    cboAgainst.Enabled = False
        '    Me.THIRDLEVEL.Visible = True
        '    UpdatePanelSecond.Update()
        'Else
        '    cboAdjustmentType.Visible = False
        '    lblAdjtype.Visible = False
        '    UpdatePanelSecond.Update()
        '    pnlCheck.Visible = True
        '    pnlCheque.Visible = False
        '    cboAgainst.Enabled = True
        'End If
    End Sub

    Protected Sub displaycheque(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidchkdetails.ValueChanged
        'If chkCash.Checked = True Then
        '    pnlCheque.Visible = False
        '    UpdatePanelSecond.Update()
        'ElseIf chkCheque.Checked = True Then
        '    lblCheDel.Text = "Cheque Details"
        '    pnlCheque.Visible = True
        '    UpdatePanelSecond.Update()
        'ElseIf chkDD.Checked = True Then
        '    lblCheDel.Text = "DD Details"
        '    pnlCheque.Visible = True
        '    UpdatePanelSecond.Update()
        'End If
    End Sub

    'Protected Sub totalchk(ByVal sender As Object, ByVal e As System.EventArgs) Handles Hidtesting.ValueChanged

    '    Dim GVIdeaGrid As New GridView
    '    Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
    '    Dim txtCurrCollected As TextBox = CType(headerRow.FindControl("txt_CurrCollected"), TextBox)
    '    Dim dt As DataTable = CType(HttpContext.Current.Session("SessReceipt"), DataTable)
    '    Dim dritem() As DataRow
    '    If dt.Rows.Count > 0 Then
    '        hidtotal.Value = Val(hidtotal.Value) + Val(txtCurrCollected.Text) + dt.Rows(0)("CurrCollected")
    '    Else
    '        hidtotal.Value = Val(hidtotal.Value) + Val(txtCurrCollected.Text)
    '    End If
    'End Sub

    Protected Sub autofill(ByVal sender As Object, ByVal e As System.EventArgs) Handles Hidtesting.ValueChanged
        Try
            Dim dtinvoice As DataTable = CType(HttpContext.Current.Session("SessReceipt" + "_" + hidGID.Value), DataTable)
            Dim obj As Object
            Dim strparam As String
            ' strparam = dbac.fn_concat("CustomerId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidCustomerid.Value, 0)

            strparam = dbac.fn_concat("CustomerId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidCustomerid.Value, 0)


            ds = dbac.fn_sp_DataSetTblNm("SP_01099_S_Invoices", strparam, "Autofill")
            dtinvoice = ds.Tables("Autofill")
            Dim dblAmount As Double
            Dim against As Integer
            dblAmount = CDbl(txtAmount.Text)
            against = cboAgainst.SelectedValue
            Dim intIndex As Int16
            hidtotal.Value = 0
            If against <> 2 Then
                For intIndex = 0 To dtinvoice.Rows.Count - 1
                    If (CDbl(dblAmount - hidtotal.Value) <= 0) Then
                        Exit For
                    End If
                    If (CDbl(dblAmount - hidtotal.Value) >= dtinvoice.Rows(intIndex)("PrevBalance")) Then
                        dtinvoice.Rows(intIndex)("CurrCollected") = dtinvoice.Rows(intIndex)("PrevBalance")
                        hidtotal.Value = CDbl(hidtotal.Value) + CDbl(dtinvoice.Rows(intIndex)("PrevBalance"))
                        dtinvoice.Rows(intIndex)("NewBalance") = 0
                    Else
                        dtinvoice.Rows(intIndex)("CurrCollected") = CDbl(dblAmount - hidtotal.Value)
                        hidtotal.Value = CDbl(hidtotal.Value) + CDbl(dblAmount - hidtotal.Value)
                        dtinvoice.Rows(intIndex)("NewBalance") = dtinvoice.Rows(intIndex)("PrevBalance") - dtinvoice.Rows(intIndex)("CurrCollected")
                    End If
                Next
            End If
            Dim drDel() As DataRow
            drDel = dtinvoice.Select("CurrCollected=0")
            For intIndex = 0 To drDel.Length - 1
                Dim delIndex As Int16 = dtinvoice.Rows.IndexOf(drDel(intIndex))
                dtinvoice.Rows(delIndex).Delete()
            Next
            dtinvoice.AcceptChanges()

            If txtAmount.Text <> "" Then

                If txtOpeningAmount.Text = "" Then
                    txtOpeningAmount.Text = "0"
                End If
                If hid_Gridtotal.Value = "" Then
                    hid_Gridtotal.Value = "0"
                End If

                If hid_OnBeGridtot.Value = "" Then
                    hid_OnBeGridtot.Value = "0"
                End If
                txtUnAdjAmt.Text = Format(CDbl(txtAmount.Text - (CDbl(txtOpeningAmount.Text) + CDbl(hid_Gridtotal.Value) + CDbl(hid_OnBeGridtot.Value))), "F")

                'txtUnAdjAmt.Text = Format(CDbl(txtAmount.Text) - CDbl(hidtotal.Value), "F")
            End If

            pnlUnAdjAmount.Update()
            If ds.Tables("Autofill").Rows.Count > 0 Then
                Session("SessReceipt" + "_" + hidGID.Value) = dtinvoice
                Me.THIRDLEVEL.gridFill()
                btnfill.Style.Add("display", "none")
                pnlautofill.Update()

                lblErr.Text = ""
                pnlLblError.Update()
            Else
                lblErr.Text = "No Pending Receivable Bills for this Customer" '"Receipt Voucher Doesn't Existing for this Customer"
                pnlLblError.Update()

            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Public Sub sessionclear(ByVal sender As Object, ByVal e As EventArgs) Handles hid_Sessclr.ValueChanged
        Try
            Session("Receiptflag") = Nothing
            Dim gv As GridView, obj As Object
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            hidmode.Value = Session("Receiptflag")
            If Not (Session("SessReceipt" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessReceipt" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessReceipt" + "_" + hidGID.Value) = dt
            End If
            Me.THIRDLEVEL.gridFill()
            txtAmount.Enabled = True
            'txtUnAdjAmt.Enabled = True
            chkCash.Enabled = True
            chkCheque.Enabled = True
            'chkJournal.Enabled = True
            cboType.Enabled = True
            cboAdjustmentType.Style.Add("display", "none")
            lblAdjtype.Style.Add("display", "none")
            pnlCheque.Style.Add("display", "none")
            usrctrlCustomer.UsrCtrlText = " "
            usrctrlCustomer.UsrCtrlValue = "0"
            'btnfill.Style.Add("display", "table-cell")
            griddisplay(sender, e)
            btnfill.Visible = False
            pnlautofill.Update()
            THIRDLEVEL.sb_ctrlEnable()
            Session("Receiptflag") = Nothing
            Session("SessReceiptID" + "_" + hidGID.Value) = Nothing
            lblErr.Text = ""
            lblReconsileDate.Style.Add("display", "none")
            pnlLblError.Update()
            'UpdatePanelSecond.Update()
            FIFTHLEVEL.Visible = True
            Session("SessOnBehalfReceiptID" + "_" + hidGID.Value) = Nothing
            If Not (Session("SessOnBehalfReceipt" + "_" + hidGID.Value) Is Nothing) Then
                Dim dtOnBehalf As DataTable
                dtOnBehalf = CType(Session("SessOnBehalfReceipt" + "_" + hidGID.Value), DataTable)
                dtOnBehalf.Rows.Clear()
                dtOnBehalf.AcceptChanges()
                Session("SessOnBehalfReceipt" + "_" + hidGID.Value) = dtOnBehalf
            End If

            obj = FIFTHLEVEL.FindControl("SECONDLEVEL") ' resetting other charges grid
            obj.bolHeaderFlag = False
            obj.GridView_DataBind()
            obj.GridHeader()
            gv = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            gv.FooterRow.Visible = False
            gv.Rows(0).Visible = False

            Me.FIFTHLEVEL.gridFill()
            Me.FIFTHLEVEL.sb_ctrlEnable()

            pnlOtherBranchInfo.Style.Add("display", "none")
            pnlOnbehalfInfo.Update()
            pnlgridother.Update()
            ScriptManager1.SetFocus(CType(usrctrlCustomer.FindControl("txtsearch"), TextBox))

        Catch ex As Exception
            Dim lblerrmsg As Label = CType(THIRDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Public Sub CustomerChange(ByVal sender As Object, ByVal e As EventArgs) Handles hidcustomerchage.ValueChanged
        Try
            If hidReceiptid.Value = "0" Then
                If Not (Session("SessReceipt" + "_" + hidGID.Value) Is Nothing) Then
                    Dim dt As New DataTable
                    dt = CType(Session("SessReceipt" + "_" + hidGID.Value), DataTable)
                    dt.Rows.Clear()
                    dt.AcceptChanges()
                    Session("SessReceipt" + "_" + hidGID.Value) = dt
                    Me.THIRDLEVEL.gridFill()
                End If
                If cboAgainst.SelectedValue <> "3" Then 'Dhanam
                    btnfill.Style.Add("display", "none")
                    pnlautofill.Update()
                    If txtAmount.Text <> "" Then

                        If txtOpeningAmount.Text = "" Then
                            txtOpeningAmount.Text = "0"
                        End If
                        If hid_Gridtotal.Value = "" Then
                            hid_Gridtotal.Value = "0"
                        End If

                        If hid_OnBeGridtot.Value = "" Then
                            hid_OnBeGridtot.Value = "0"
                        End If
                        txtUnAdjAmt.Text = Format(CDbl(txtAmount.Text - (CDbl(txtOpeningAmount.Text) + CDbl(hid_Gridtotal.Value) + CDbl(hid_OnBeGridtot.Value))), "F")
                        pnlUnAdjAmount.Update()
                    End If
                End If

            End If


            'Dhanam
            If cboAgainst.SelectedValue = "3" Then
                btnfill.Style.Add("display", "none")
                pnlautofill.Update()
                txtUnAdjAmt.Text = "0.00"
                pnlUnAdjAmount.Update()
            End If
            'Dhanam

            lblErr.Text = ""
            pnlLblError.Update()
            sb_FocusBtn("btnfill")

            If hid_SetFocus.Value = "1" Then
                sb_FocusCBO("cboType")
                hid_SetFocus.Value = "0"
            End If

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Sub sb_FocusBtn(ByVal StrctrlNm As String)
        Try
            Dim btn_Ctrl As HtmlButton = CType(Me.btnfill, HtmlButton)
            Dim scr As ScriptManager = CType(Me.ScriptManager1, ScriptManager)
            scr.SetFocus(btn_Ctrl)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Sub sb_FocusCBO(ByVal StrctrlNm As String)
        Try
            Dim btn_Ctrl As DropDownList = CType(Me.cboType, DropDownList)
            Dim scr As ScriptManager = CType(Me.ScriptManager1, ScriptManager)
            scr.SetFocus(btn_Ctrl)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_FocusDDL(ByVal StrctrlNm As String)
        Try
            Dim DDL_Ctrl As Usr_Ctrl_SearchListVer2 = CType(Me.usrctrlCustomer, Usr_Ctrl_SearchListVer2)
            Dim txt_Ctrl As TextBox = CType(DDL_Ctrl.FindControl("txtsearch"), TextBox)
            Dim scr As ScriptManager = CType(Me.ScriptManager1, ScriptManager)
            scr.SetFocus(txt_Ctrl)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_OnBeHalfGrid(ByVal sender As Object, ByVal e As EventArgs) Handles hid_OnBeHalf.ValueChanged
        Try
            Dim dtOnBeHalf As DataTable
            'Dim dt As DataTable
            Dim gv As GridView, obj As Object
            Dim strParam As String = ""
            Dim intIndex As Integer
            Dim ds As New DataSet
            lblPndReceipt.Text = ""
            If hidReceiptid.Value <> 0 Then
                If cboType.SelectedValue = 3 Then
                    pnlOtherBranchInfo.Style.Add("display", "table-cell")
                    pnlOnbehalfInfo.Update()
                    pnlgridother.Update()
                End If
            Else
                If cboType.SelectedValue = 3 Then
                    'If chkJournal.Checked = True Then
                    dtOnBeHalf = CType(Session("SessOnBehalfReceipt" + "_" + hidGID.Value), DataTable)
                    dtOnBeHalf.Rows.Clear()
                    dtOnBeHalf.AcceptChanges()
                    Session("SessOnBehalfReceipt" + "_" + hidGID.Value) = dtOnBeHalf
                    Me.FIFTHLEVEL.gridFill()
                    pnlgridother.Update()
                    FIFTHLEVEL.Visible = False
                    strParam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
                    strParam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidCustomerid.Value, 1)
                    strParam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 0)
                    ds = dbac.fn_sp_DataSetTblNm("SP_02205_S_txReceiptsOnBeHalf", strParam, "OnBeHalf")
                    If ds.Tables("OnBeHalf").Rows.Count > 0 Then
                        For intIndex = 0 To ds.Tables("OnBeHalf").Rows.Count - 1
                            ds.Tables("OnBeHalf").Rows(intIndex)("sno") = intIndex + 1
                        Next
                        ds.AcceptChanges()
                        gvwJournal.DataSource = ds.Tables("OnBeHalf")
                        gvwJournal.DataBind()

                    Else
                        lblPndReceipt.Text = "There is no Pending Journal Against Receipts."
                        pnlErrorLbl.Update()
                    End If

                    pnlOtherBranchInfo.Style.Add("display", "table-cell")
                    pnlOnbehalfInfo.Update()
                    pnlgridother.Update()
                    pnlJournal.Update()
                Else
                    pnlOnBeHalf.Style.Add("display", "none")
                    pnlOnBeJournal.Update()
                    txtAmount.Enabled = True
                    'txtAmount.Text = ""
                    If cboAgainst.SelectedValue <> "3" Then 'Dhanam
                        btnfill.Style.Add("display", "none")
                        pnlautofill.Update()
                    Else
                        btnfill.Style.Add("display", "none")
                        pnlautofill.Update()
                    End If

                    'txtUnAdjAmt.Text = ""
                    pnlautofill.Update()
                    txtFromBranch.Text = ""
                    txtFromReceiptDate.Text = ""
                    txtFromReceiptNo.Text = ""
                    hidFromReceiptID.Value = ""
                    pnlOtherBranchInfo.Style.Add("display", "none")
                    pnlOnbehalfInfo.Update()

                    'Dhanam
                    If cboAgainst.SelectedValue <> "3" Then
                        If cboType.SelectedValue = 1 Then
                            FIFTHLEVEL.Visible = True
                        Else
                            FIFTHLEVEL.Visible = False
                        End If
                        dtOnBeHalf = CType(Session("SessOnBehalfReceipt" + "_" + hidGID.Value), DataTable)
                        dtOnBeHalf.Rows.Clear()
                        dtOnBeHalf.AcceptChanges()
                        Session("SessOnBehalfReceipt" + "_" + hidGID.Value) = dtOnBeHalf

                        obj = FIFTHLEVEL.FindControl("SECONDLEVEL") ' resetting other charges grid
                        obj.bolHeaderFlag = False
                        obj.GridView_DataBind()
                        obj.GridHeader()
                        gv = CType(obj.FindControl("GV_IdeaGrid"), GridView)
                        gv.FooterRow.Visible = False
                        gv.Rows(0).Visible = False

                        Me.FIFTHLEVEL.gridFill()
                        pnlgridother.Update()
                    Else
                        FIFTHLEVEL.Visible = False
                        pnlgridother.Update()
                    End If
                    'Dhanam

                End If
            ' Else
            'FIFTHLEVEL.Visible = False
            'pnlgridother.Update()
            'End If
            ScriptManager1.SetFocus("txtAmount")
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Protected Sub gvwJournal_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvwJournal.RowCommand
        sb_OnBehalfFill(CStr(e.CommandArgument()))
    End Sub
    Sub sb_OnBehalfFill(ByVal strReceiptID As String)
        Try
            If hidReceiptid.Value <> 0 Then

            Else
                Dim strParam As String = ""
                Dim ds As New DataSet
                strParam = dbac.fn_concat("ReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strReceiptID, 1)
                strParam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
                strParam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 0)
                ds = dbac.fn_sp_DataSetTblNm("SP_02206_S_ReceiptsOnBeHalfFillAmount", strParam, "FromOnBeFill")
                If ds.Tables("FromOnBeFill").Rows.Count > 0 Then
                    pnlOnBeHalf.Style.Add("display", "none")
                    pnlOnBeJournal.Update()
                    If Not IsDBNull(ds.Tables("FromOnBeFill").Rows(0)("No")) Then
                        txtFromReceiptNo.Text = ds.Tables("FromOnBeFill").Rows(0)("No")
                    End If

                    If Not IsDBNull(ds.Tables("FromOnBeFill").Rows(0)("ReceiptID")) Then
                        hidFromReceiptID.Value = ds.Tables("FromOnBeFill").Rows(0)("ReceiptID")
                    End If

                    If Not IsDBNull(ds.Tables("FromOnBeFill").Rows(0)("Date")) Then
                        txtFromReceiptDate.Text = ds.Tables("FromOnBeFill").Rows(0)("Date")
                    End If

                    If Not IsDBNull(ds.Tables("FromOnBeFill").Rows(0)("Name")) Then
                        txtFromBranch.Text = ds.Tables("FromOnBeFill").Rows(0)("Name")
                    End If

                    If Not IsDBNull(ds.Tables("FromOnBeFill").Rows(0)("Amount")) Then
                        txtAmount.Text = ds.Tables("FromOnBeFill").Rows(0)("Amount")
                        'If (Session("Receiptflag") = Nothing And Request.QueryString("id") = 0) Then
                        txtUnAdjAmt.Text = ds.Tables("FromOnBeFill").Rows(0)("Amount")
                        pnlUnAdjAmount.Update()
                        'End If
                        txtAmount.Enabled = False
                    End If
                    pnlOnbehalfInfo.Update()
                    btnfill.Style.Add("display", "none")
                    pnlautofill.Update()
                    sb_FocusDDL("usrctrlCustomer")
            End If
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Protected Sub hidAmountChange_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidAmountChange.ValueChanged
        Try
            Dim gv As GridView, obj As Object
            If hidReceiptid.Value = "0" Then
                If Not (Session("SessReceipt" + "_" + hidGID.Value) Is Nothing) Then
                    Dim dt As New DataTable
                    dt = CType(Session("SessReceipt" + "_" + hidGID.Value), DataTable)
                    dt.Rows.Clear()
                    dt.AcceptChanges()
                    Session("SessReceipt" + "_" + hidGID.Value) = dt
                    Me.THIRDLEVEL.gridFill()
                End If
                If cboAgainst.SelectedValue <> "3" Then 'Dhanam
                    btnfill.Style.Add("display", "none")
                    pnlautofill.Update()
                    If txtAmount.Text <> "" Then

                        If txtOpeningAmount.Text = "" Then
                            txtOpeningAmount.Text = "0"
                        End If
                        If hid_Gridtotal.Value = "" Then
                            hid_Gridtotal.Value = "0"
                        End If

                        If hid_OnBeGridtot.Value = "" Then
                            hid_OnBeGridtot.Value = "0"
                        End If
                        txtUnAdjAmt.Text = Format(CDbl(txtAmount.Text - (CDbl(txtOpeningAmount.Text) + CDbl(hid_Gridtotal.Value) + CDbl(hid_OnBeGridtot.Value))), "F")
                        pnlUnAdjAmount.Update()
                    End If
                End If

            End If


            'Dhanam
            If cboAgainst.SelectedValue = "3" Then
                btnfill.Style.Add("display", "none")
                pnlautofill.Update()
                txtUnAdjAmt.Text = "0.00"
                pnlUnAdjAmount.Update()
            End If
            'Dhanam

            lblErr.Text = ""
            pnlLblError.Update()
            sb_FocusBtn("btnfill")

            If hid_SetFocus.Value = "1" Then
                sb_FocusCBO("cboType")
                hid_SetFocus.Value = "0"
            End If

            Session("SessOnBehalfReceiptID" + "_" + hidGID.Value) = Nothing
            If Not (Session("SessOnBehalfReceipt" + "_" + hidGID.Value) Is Nothing) Then
                Dim dtOnBehalf As DataTable
                dtOnBehalf = CType(Session("SessOnBehalfReceipt" + "_" + hidGID.Value), DataTable)
                dtOnBehalf.Rows.Clear()
                dtOnBehalf.AcceptChanges()
                Session("SessOnBehalfReceipt" + "_" + hidGID.Value) = dtOnBehalf
            End If

            obj = FIFTHLEVEL.FindControl("SECONDLEVEL") ' resetting other charges grid
            obj.bolHeaderFlag = False
            obj.GridView_DataBind()
            obj.GridHeader()
            gv = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            gv.FooterRow.Visible = False
            gv.Rows(0).Visible = False

            Me.FIFTHLEVEL.gridFill()
            Me.FIFTHLEVEL.sb_ctrlEnable()

            pnlOtherBranchInfo.Style.Add("display", "none")
            pnlOnbehalfInfo.Update()
            pnlgridother.Update()


        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
End Class
