Imports System.Data
Imports System.Xml
Imports System.IO
Partial Class Sales_Sales_Return
    Inherits System.Web.UI.Page
    Dim DBAC As New DBAccess.DBAccess
    Dim dt As New DataTable
    Dim ds As New DataSet
    Dim ds1 As New DataSet
    Dim modRights As New ModuleRights
    Public Shared intind As Int16
    Dim strSearchList As New SearchList
    Dim RGID As String()
    Dim guidString As String
    Dim RID As String
    Dim GID As String
    Dim Einv As New EInvoiceNew
    Dim strEInvoiceDetails As String

    
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Me.ClientScript.RegisterStartupScript(Me.GetType, "date", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDate',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
        Me.ClientScript.RegisterStartupScript(Me.GetType, "Ackdate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtAckDate',ifFormat:'dd-M-y',button:'btnAckDate',singleClick:false});</SCRIPT>")

        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            sb_ModuleDet()

            ' ''lblLastSRNO.Text = strSearchList.fnLastVNO("tmSaleReturns")
            ' ''pnlLastSRNO.Update()

            Dim dtother As DataTable
            Dim dttax As New DataTable
            hidDate.Value = DBAC.fn_LocalDt(Session("timeoffset"))
            Session("sessionquery") = " tmSR.branchid=" & Session("branchid") & " and year=" & Session("FinYear")
            Session("sessionPopUpQuery") = "Customerid" & Request.QueryString("Customerid")
            Session("PurchaseIndex") = Nothing
            Session("SalesIndex") = "5"
            Session("OtherChargesIndex") = "9"
            Session("SerialIndex") = "4"

            hidsr.Value = Request.QueryString("id")
            hidyear.Value = Session("FinYear")
            txtVNO.Enabled = False

            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            If (Session("SalesReturnflag") <> Nothing And Request.QueryString("id") <> 0) Then
                hidmode.Value = Session("SalesReturnflag")
            Else
                hidmode.Value = "0"
            End If

            If (Request.QueryString("FA_VFlag") = 1) Then
                hidmode.Value = 1
                Session("SalesReturnflag") = 1
            End If

            'btn.Attributes.Add("onclick", "fnchangeDate();")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "close1", "<script language='javascript'>fnload(1);</script>")

            If (Not Request.QueryString("id") Is Nothing) Then
                hidsr.Value = Request.QueryString("id").ToString()
            Else
                hidsr.Value = 0
            End If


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

            specificRootName = "GD_SalesReturn"
            speRootIdOther = "GD_SalRetOtherCharges"
            '  specificLbr = "InvoiceLabourBillVer1"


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
            If Not Page.IsPostBack Then

                LastVoucherNo(sender, e)

                pnlSerialNo.Style.Add("display", "none")
                upnlSerialNo.Update()


                hidCustomerStateID.Value = 0
                hidCustomerGSTNo.Value = ""
                btnGenerateJson.Style.Add("display", "none")
                pnlEinvoice.Style.Add("display", "none")
                hidIRN.Value = ""
                hidCustomerGSTNo.Value = ""
                HidUpv.Value = 0
                HttpContext.Current.Session("EinvupdateStatus") = 0

                txtDate.Text = DBAC.fn_LocalDt(Session("timeoffset"))
                hid_chageDate.Value = DBAC.fn_LocalDt(Session("timeoffset"))
                'chkVat.Checked = True

                Me.ClientScript.RegisterStartupScript(Me.GetType, "chkVat", "<script language='javascript'>fnloadchkVat();</script>")

                'If chkVat.Checked = True Then
                '    cboTax.Enabled = False
                'Else
                '    cboTax.Enabled = True
                'End If

                Session("SessSalesRetID" + "_" + hidGID.Value) = Nothing
                'cboInvoiceNO.Attributes.Add("onchange", "fnInvoiceChange();")
                hidGridFormat.Value = DBAC.fnFormatGridVer1("GD_SalesReturn", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
                Dim strparam As String = ""
                Dim ArSQL As ArrayList = New ArrayList()
                Dim ArParam As ArrayList = New ArrayList()
                Dim ArTblNm As ArrayList = New ArrayList
                modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, DBAC.ModuleId, Session("empid"))
                strparam = DBAC.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
                ArSQL.Add("USP_S_50084_BranchStockPoint")
                ArTblNm.Add("StockPoint")
                ArParam.Add(strparam)

                strparam = ""
                ArTblNm.Add("NVatTax")
                ArSQL.Add("sp_00401_s_TaxVat")
                ArParam.Add(strparam)

                ArParam.Add("")
                ArSQL.Add("SP_20357_S_aOptionsGST")
                ArTblNm.Add("GSTApplicable")

                'GSTBillType Enabled Based on aoptions Umai 16-Feb-2018
                ArSQL.Add("SP_20363_S_GSTSchemeEnabledOption")
                ArParam.Add("")
                ArTblNm.Add("GstBillType")

                ArParam.Add(DBAC.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 224, 0))
                ArSQL.Add("SP_00502_S_GetKeyOptions")
                ArTblNm.Add("E-Invoice")


                ArParam.Add(DBAC.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 225, 0))
                ArSQL.Add("SP_00502_S_GetKeyOptions")
                ArTblNm.Add("EInvoiceApp")

                ' ''If (Request.QueryString("id") = 0) Then
                ' ''    sb_invLoaddropdown(sender, e)
                ' ''End If

                If (Session("SalesReturnflag") <> Nothing And Request.QueryString("id") <> 0) Then
                    strparam = DBAC.fn_concat("SaleReturnid", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidsr.Value, 1) 'Request.QueryString("id"), 0)
                    strparam &= DBAC.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 0)
                    ArTblNm.Add("SalRet")
                    ArSQL.Add("SP_00465_S_SalRetItemDet")
                    ArParam.Add(strparam)
                End If
                ds = DBAC.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

                If dt.Rows.Count > 0 Then
                    lblTax.Style.Add("display", "table-cell")
                    upnlTax.Update()
                Else
                    lblTax.Style.Add("display", "none")
                    upnlTax.Update()
                End If
                gvTax.DataSource = dt
                gvTax.DataBind()

                If Page.IsPostBack Then
                    Exit Sub
                End If

                hid_ctrldisplay.Value = 0
                If Not ds Is Nothing Then
                    sb_Rights()
                    hidGSTApplicable.Value = ds.Tables("GSTApplicable").Rows(0)("GSTApplicable")
                    hidEInvoice.Value = ds.Tables("E-Invoice").Rows(0)("Value")
                    hidEinvoiceApplicable.Value = ds.Tables("EInvoiceApp").Rows(0)("Value")
                    If CDate(txtDate.Text) < CDate(hidGSTApplicable.Value) Then
                        chkIsGST.Checked = True
                        chkIsGST.Enabled = False
                        chkVat.Checked = False
                        chkVat.Enabled = False
                        cboTax.Enabled = False
                        pnlVat.Update()
                        pnlISGST.Update()
                    Else
                        chkIsGST.Checked = True
                        chkIsGST.Enabled = False
                        chkVat.Checked = False
                        chkVat.Enabled = False
                        cboTax.Enabled = False
                        pnlVat.Update()
                        pnlISGST.Update()
                    End If

                    'If (ds.Tables("GstBillType").Rows(0)("GSTSchemeEnabled") = 1) Then
                    '    cboGSTBillType.Enabled = True
                    'Else
                    '    cboGSTBillType.Enabled = False
                    'End If
                    'upGstBillType.Update()

                    cboGSTBillType.Enabled = False
                    upGstBillType.Update()

                    DBAC.sb_SelectInAssign_SI(cboStockPoint, "Name", "StockPointID", ds.Tables("StockPoint"))
                    If cboStockPoint.Items.Count > 2 Then
                        If Not IsDBNull(ds.Tables("StockPoint").Rows(0)("BranchID")) Then
                            Dim i As Integer = 0
                            For Each row As DataRow In ds.Tables("StockPoint").Rows
                                Dim SID As Integer = CInt(row("BranchID"))
                                i += 1
                                If SID > 0 Then
                                    cboStockPoint.SelectedIndex = i
                                    Exit For
                                End If
                            Next
                        End If
                    Else
                        cboStockPoint.SelectedIndex = "1"
                    End If
                    DBAC.sb_SelectInAssign_SI(cboTax, "Name", "TaxID", ds.Tables("NVatTax"))
                    sb_FocusDDL("usrctrlCustomer")
                    If (Session("SalesReturnflag") <> Nothing And Request.QueryString("id") <> 0) Then
                        Dim bolisvat As String
                        Dim bolisGST As Boolean
                        If ds.Tables("SalRet").Rows.Count > 0 Then
                            Me.ClientScript.RegisterStartupScript(Me.GetType, "Print", "<script language='javascript'>fnPrint();</script>")
                            usrctrlCustomer.UsrCtrlEnabled = False
                            usrctrlCustomer.UsrCtrl_AcceptChanges()
                            btnnew.Style("display") = "none"
                            btnSearch.Style("display") = "none"
                            hid_ctrldisplay.Value = 1
                            If hidyear.Value = ds.Tables("SalRet").Rows(0)("Year") Then
                                If Not IsDBNull(ds.Tables("SalRet").Rows(0)("No")) Then
                                    txtVNO.Text = ds.Tables("SalRet").Rows(0)("No")
                                End If
                            Else
                                If Not IsDBNull(ds.Tables("SalRet").Rows(0)("No")) Then
                                    txtVNO.Text = ds.Tables("SalRet").Rows(0)("No") & "/" & ds.Tables("SalRet").Rows(0)("Year")
                                End If
                            End If
                            If Not IsDBNull(ds.Tables("SalRet").Rows(0)("Date")) Then
                                txtDate.Text = ds.Tables("SalRet").Rows(0)("Date")
                            End If
                            If Not IsDBNull(ds.Tables("SalRet").Rows(0)("Reference")) Then
                                txtReference.Text = ds.Tables("SalRet").Rows(0)("Reference")
                            End If

                            If Not IsDBNull(ds.Tables("SalRet").Rows(0)("CustomerName")) Then
                                usrctrlCustomer.UsrCtrlText = ds.Tables("SalRet").Rows(0)("CustomerName")
                                usrctrlCustomer.UsrCtrl_AcceptChanges()
                            End If

                            If Not IsDBNull(ds.Tables("SalRet").Rows(0)("CustomerID")) Then
                                usrctrlCustomer.UsrCtrlValue = ds.Tables("SalRet").Rows(0)("CustomerID")
                                usrctrlCustomer.UsrCtrl_AcceptChanges()
                                hidCustomerID.Value = ds.Tables("SalRet").Rows(0)("CustomerID")
                            End If
                            If Not IsDBNull(ds.Tables("SalRet").Rows(0)("StockPointId")) Then
                                DBAC.sb_SelectIn_AddList(cboStockPoint, ds.Tables("SalRet").Rows(0)("SName"), ds.Tables("SalRet").Rows(0)("StockPointId"))
                                hidStockPoint.Value = ds.Tables("SalRet").Rows(0)("StockPointId")
                                cboStockPoint.Enabled = False
                            End If
                            If Not IsDBNull(ds.Tables("SalRet").Rows(0)("SaleId")) Then
                                hidinvid.Value = ds.Tables("SalRet").Rows(0)("SaleId")
                            End If

                            If Not IsDBNull(ds.Tables("SalRet").Rows(0)("CustStateID")) Then
                                hidCustomerStateID.Value = ds.Tables("SalRet").Rows(0)("CustStateID")
                            End If


                            If Not IsDBNull(ds.Tables("SalRet").Rows(0)("GSTNo")) Then
                                hidCustomerGSTNo.Value = ds.Tables("SalRet").Rows(0)("GSTNo")
                            End If

                            If hidEInvoice.Value = 1 Then
                                If CDate(txtDate.Text) >= CDate(hidEinvoiceApplicable.Value) Then
                                    If hidCustomerGSTNo.Value > "" Then
                                        pnlEinvoice.Style.Add("display", "table-cell")

                                        If Not IsDBNull(ds.Tables("SalRet").Rows(0)("ESalRetFlag")) Then
                                            If ds.Tables("SalRet").Rows(0)("ESalRetFlag") > 1 Then
                                                pnlEinvoice.Attributes.Add("disabled", True)
                                                txtIRN.ReadOnly = True
                                                txtAckno.ReadOnly = True
                                                txtAckDate.ReadOnly = True
                                                txtQRCode.ReadOnly = True
                                                div4.Style.Add("display", "none")
                                            End If
                                        End If
                                    End If

                                    If Not IsDBNull(ds.Tables("SalRet").Rows(0)("IRN")) Then
                                        txtIRN.Text = ds.Tables("SalRet").Rows(0)("IRN")
                                        hidIRN.Value = ds.Tables("SalRet").Rows(0)("IRN")
                                        If ds.Tables("SalRet").Rows(0)("IRN") = "" Then
                                            If hidCustomerGSTNo.Value > "" Then
                                                btnGenerateJson.Style.Add("display", "table-cell")
                                            Else
                                                btnGenerateJson.Style.Add("display", "none")
                                            End If
                                        Else
                                            btnGenerateJson.Style.Add("display", "none")
                                            'pnlEinvoice.Attributes.Add("disabled", True)
                                            'txtIRN.ReadOnly = True
                                            'txtAckno.ReadOnly = True
                                            'txtAckDate.ReadOnly = True
                                            'txtQRCode.ReadOnly = True
                                        End If
                                    End If

                                    If Not IsDBNull(ds.Tables("SalRet").Rows(0)("AckNo")) Then
                                        txtAckno.Text = ds.Tables("SalRet").Rows(0)("AckNo")
                                    End If

                                    If Not IsDBNull(ds.Tables("SalRet").Rows(0)("AckDate")) Then
                                        txtAckDate.Text = Format(ds.Tables("SalRet").Rows(0)("AckDate"), "dd-MMM-yyyy")
                                    End If

                                    If txtAckDate.Text <> "" Then
                                        Dim btnDelete As HtmlInputButton = CType(AMDVC.FindControl("btnDel"), HtmlInputButton)
                                        btnDelete.Disabled = True
                                    End If

                                    If Not IsDBNull(ds.Tables("SalRet").Rows(0)("QRCode")) Then
                                        txtQRCode.Text = ds.Tables("SalRet").Rows(0)("QRCode")
                                    End If

                                End If
                            End If
                            ''

                            If Not IsDBNull(ds.Tables("SalRet").Rows(0)("CustStateID")) Then
                                hidCustomerStateID.Value = ds.Tables("SalRet").Rows(0)("CustStateID")
                            End If




                            If Not IsDBNull(ds.Tables("SalRet").Rows(0)("GSTExempted")) Then
                                hidCustomerGST.Value = ds.Tables("SalRet").Rows(0)("GSTExempted")
                            End If



                            If Not IsDBNull(ds.Tables("SalRet").Rows(0)("isGST")) Then
                                bolisGST = ds.Tables("SalRet").Rows(0)("isGST")
                                If bolisGST = True Then
                                    chkIsGST.Checked = True
                                    chkIsGST.Enabled = False
                                    cboTax.Enabled = False
                                    chkVat.Enabled = False
                                    chkVat.Checked = False
                                Else
                                    chkIsGST.Checked = False
                                    chkIsGST.Enabled = False
                                End If
                            End If

                            If Not IsDBNull(ds.Tables("SalRet").Rows(0)("IsVat")) Then
                                bolisvat = ds.Tables("SalRet").Rows(0)("IsVat")
                                If bolisvat = True Then
                                    chkIsGST.Checked = False
                                    chkIsGST.Enabled = False
                                    chkVat.Checked = True
                                    chkVat.Enabled = False
                                    cboTax.Enabled = False
                                Else
                                    If chkIsGST.Checked = False Then
                                        chkVat.Checked = False
                                        chkVat.Checked = False
                                        cboTax.Enabled = False
                                        chkIsGST.Enabled = False
                                        If Not IsDBNull(ds.Tables("SalRet").Rows(0)("Taxid")) Then
                                            DBAC.sb_SelectIn_AddList(cboTax, ds.Tables("SalRet").Rows(0)("TaxName"), ds.Tables("SalRet").Rows(0)("Taxid"))
                                        End If
                                    End If
                                End If
                            End If
                            pnlISGST.Update()
                            pnlVat.Update()

                            If ds.Tables("SalRet").Rows(0)("GstBillType") = 0 Then
                                cboGSTBillType.SelectedValue = -1
                            ElseIf ds.Tables("SalRet").Rows(0)("GstBillType") = 1 Then
                                cboGSTBillType.SelectedValue = 1
                            ElseIf ds.Tables("SalRet").Rows(0)("GstBillType") = 2 Then
                                cboGSTBillType.SelectedValue = 2
                            Else
                                cboGSTBillType.SelectedValue = ds.Tables("SalRet").Rows(0)("GstBillType")
                            End If
                            cboGSTBillType.Enabled = False
                            upGstBillType.Update()

                            If Not IsDBNull(ds.Tables("SalRet").Rows(0)("Remarks")) Then
                                txtRemarks.Text = ds.Tables("SalRet").Rows(0)("Remarks")
                            End If

                            If Not IsDBNull(ds.Tables("SalRet").Rows(0)("Saleid")) Then
                                hidinvid.Value = ds.Tables("SalRet").Rows(0)("Saleid")
                                'DBAC.sb_SelectIn_AddList(cboInvoiceNO, ds.Tables("SalRet").Rows(0)("no1"), ds.Tables("SalRet").Rows(0)("Saleid"))
                                ''cboInvoiceNO.Enabled = False
                                txtInvoiceNo.Text = ds.Tables("SalRet").Rows(0)("no1")
                                txtInvoiceNo.Enabled = False
                            End If

                            If Not IsDBNull(ds.Tables("SalRet").Rows(0)("Type")) Then
                                DBAC.sb_SelectIn_AddList(cboInvoiceType, ds.Tables("SalRet").Rows(0)("typeName"), ds.Tables("SalRet").Rows(0)("Type"))
                                cboInvoiceType.Enabled = False
                            End If

                            dtother = CType(Session("SalReturnOthCharge" + "_" + hidGID.Value), DataTable)
                            dtother = ds.Tables("SalRet2")
                            dttax = ds.Tables("SalRet3")
                            Session("SalReturnOthCharge" + "_" + hidGID.Value) = dtother
                            Session("SalReturnTax" + "_" + hidGID.Value) = dttax

                            If Not dtother Is Nothing Then
                                If dtother.Rows.Count > 0 Then
                                    FIFTHLEVEL.gridFill()
                                    pnlOTherCharges.Update()
                                End If
                            End If
                            If Not dttax Is Nothing Then
                                If dttax.Rows.Count > 0 Then
                                    gvTax.DataSource = dttax
                                    gvTax.DataBind()
                                    lblTax.Style.Add("display", "table-cell")
                                    upnlTax.Update()
                                Else
                                    lblTax.Style.Add("display", "none")
                                    upnlTax.Update()
                                End If
                            End If
                            displaygridtotal()
                            'cboInvoiceType.Enabled = False
                            cboTax.Enabled = False
                            chkVat.Enabled = False
                            cboCreditAcct.Enabled = False
                            cboDebitAcct.Enabled = False
                            pnlInvNo.Update()


                            If Not IsDBNull(ds.Tables("SalRet").Rows(0)("VocDel")) Then
                                If CInt(ds.Tables("SalRet").Rows(0)("VocDel")) > 0 Then
                                    Dim btnDelete As HtmlInputButton = CType(AMDVC.FindControl("btnDel"), HtmlInputButton)
                                    btnDelete.Disabled = True
                                End If
                            End If


                            If Not IsDBNull(ds.Tables("SalRet").Rows(0)("Audited")) Then
                                If ds.Tables("SalRet").Rows(0)("Audited") = 1 Then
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

                            If Not IsDBNull(ds.Tables("SalRet").Rows(0)("Year")) Then
                                If ds.Tables("SalRet").Rows(0)("Year") <> Session("FinYear") Then
                                    pnlAMDVC.Style.Add("display", "none")
                                End If
                            End If

                            If Not IsDBNull(ds.Tables("SalRet").Rows(0)("BranchID")) Then
                                If ds.Tables("SalRet").Rows(0)("BranchID") <> Session("BranchID") Then
                                    pnlAMDVC.Style.Add("display", "none")
                                End If
                            End If

                        End If
                    End If
                End If
            End If
            cboInvoiceType.Attributes.Add("onchange", "fnLastVNo()")

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    ' ''Sub sb_invLoaddropdown(ByVal sender As Object, ByVal e As EventArgs) Handles hid_InvLoaddropdown.ValueChanged
    ' ''    Dim strparam As String
    ' ''    strparam = ""
    ' ''    strparam = DBAC.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
    ' ''    strparam &= DBAC.fn_concat("CustomerId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidCustomerID.Value, 1)
    ' ''    strparam &= DBAC.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtDate.Text, 1)
    ' ''    strparam &= DBAC.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 0)
    ' ''    ds = DBAC.fn_sp_DataSetTblNm("SP_00476_S_InvNo", strparam, "InvNo")
    ' ''    If Not ds Is Nothing Then
    ' ''        DBAC.sb_SelectInAssign_SI(cboInvoiceNO, "No", "SaleId", ds.Tables("InvNo"))
    ' ''        pnlInvNo.Update()
    ' ''    End If
    ' ''    If cboInvoiceNO.Items.Count = 2 Then
    ' ''        cboInvoiceNO_SelectedIndexChanged(sender, e)
    ' ''    End If
    ' ''End Sub
    Private Sub LastVoucherNo(ByVal sender As Object, ByVal e As EventArgs)
        ' getting previous SaleReturn number
        Dim strPreParam As String = ""
        Dim dsPerInvNo As New DataSet
        strPreParam = DBAC.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
        strPreParam &= DBAC.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
        strPreParam &= dbac.fn_concat("SaleType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboInvoiceType.SelectedItem.Value, 0)
        dsPerInvNo = DBAC.fn_sp_DataSetTblNm("USP_10032_S_GetPrevSalRetNo", strPreParam, "SelRetPrevInv")

        If Not dsPerInvNo Is Nothing Then
            If dsPerInvNo.Tables("SelRetPrevInv").Rows.Count > 0 Then
                If Not IsDBNull(dsPerInvNo.Tables("SelRetPrevInv").Rows(0)("LtNO")) Then
                    lblLastSRNO.Text = dsPerInvNo.Tables("SelRetPrevInv").Rows(0)("LtNO")
                    pnlLastSRNO.Update()
                End If
            End If
        End If
        dsPerInvNo = Nothing
    End Sub

    Protected Sub chkVat_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkVat.CheckedChanged
        THIRDLEVEL.LoadTaxGrid()
    End Sub

    Protected Sub cboTax_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboTax.SelectedIndexChanged
        THIRDLEVEL.LoadTaxGrid()
    End Sub
    Protected Sub HidChangeIndex_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs)

    End Sub
    Protected Sub sb_vattax(ByVal sender As Object, ByVal e As System.EventArgs) Handles Hidvat_tax.ValueChanged

        'If Hid_ChangeIndex.Value = "1" Then
        '    THIRDLEVEL.gridFill()
        '    'THIRDLEVEL.LoadTaxGrid()
        'Else : Hid_ChangeIndex.Value = "2"
        '    'THIRDLEVEL.LoadTaxGrid()
        '    THIRDLEVEL.gridFill()
        'End If
        Try
            Dim ds2 As New DataSet
            Dim strparam2 As String = DBAC.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboTax.SelectedValue, 0)
            ds2 = DBAC.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam2, "Tax")
            If Not ds2 Is Nothing Then
                If ds2.Tables("Tax").Rows.Count > 0 Then
                    taxpercent.Value = ds2.Tables("Tax").Rows(0)("Tax")
                    pnlHidden.Update()
                End If
            End If

            If chkIsGST.Checked = True Then
                chkVat.Checked = False
                chkVat.Enabled = False
                cboTax.Enabled = False
                'cboTax.SelectedItem.Value = "0"
                pnlVat.Update()
                pnlISGST.Update()
                chkIsGST.Enabled = False
            End If

            Dim intIndex, intTaxable As Integer
            If Not Session("SalReturnOthCharge" + "_" + hidGID.Value) Is Nothing Then
                Dim dt As DataTable = CType(Session("SalReturnOthCharge" + "_" + hidGID.Value), DataTable)
                Dim dr() As DataRow
                dr = dt.Select("ICURRENT_AMD='X'")
                If dt.Rows.Count > 0 And dr.Length <= 0 Then
                    For intIndex = 0 To dt.Rows.Count - 1
                        If CDbl(dt.Rows(intIndex)("TaxPercent")) > "0.00" Or CDbl(dt.Rows(intIndex)("TaxPercent")) > "0" Then
                            intTaxable = 1
                            Exit For
                        Else
                            intTaxable = 0
                        End If
                    Next
                End If
                If intTaxable = 1 Then
                    For intIndex = 0 To dt.Rows.Count - 1
                        If dt.Rows(intIndex)("SaleReturnOtherID" + "_" + hidGID.Value) <> "0" Then
                            dt.Rows(intIndex)("ICURRENT_AMD") = "'D'"
                            Session("SessSalesRetID" + "_" + hidGID.Value) += dt.Rows(intIndex)("SaleReturnOtherID") & ","
                            dt.Rows(intIndex).Delete()
                        Else
                            dt.Rows.Clear()
                            Exit For
                        End If
                    Next
                    lblOtherError.Text = "Tax was changed should enter Taxable Other Charges as per changed Tax Value"
                    Dim drNew As DataRow = dt.NewRow()
                    drNew("ICURRENT_AMD") = "X"
                    dt.Rows.Add(drNew)
                    dt.AcceptChanges()
                    Session("SalReturnOthCharge" + "_" + hidGID.Value) = dt
                    FIFTHLEVEL.gridFill()
                    pnlOTherCharges.Update()
                End If
            End If

            If Hid_ChangeIndex.Value = "1" Or Hid_ChangeIndex.Value = "2" Then
                THIRDLEVEL.gridFill()
            End If

            'If chkVat.Checked = True Then
            '    cboTax.Enabled = False
            'Else
            '    cboTax.Enabled = True
            'End If

            THIRDLEVEL.HideCol()
            FIFTHLEVEL.gridFill()
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try

    End Sub

    Sub sb_Rights()

        Try
            If (Not ds.Tables("ModulesUserRights") Is Nothing) Then
                If (ds.Tables("ModulesUserRights").Rows.Count > 0) Then
                    DBAC.ModuleName = ds.Tables("ModulesUserRights").Rows(0)("Name")
                    Me.Title = ds.Tables("ModulesUserRights").Rows(0)("PageTitle")
                End If
            End If
            If (Session("isSupervisor") = False) Then
                If (ds.Tables("ModulesUserRights1") Is Nothing And ds.Tables("ModulesUserRights2") Is Nothing) Then
                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                End If
            End If
            Dim HidRights As HiddenField = CType(AMDVC.FindControl("hid_Rights"), HiddenField)
            HidRights.Value = DBAC.fn_Get2DTString(ds.Tables("ModulesUserRights"), ds.Tables("ModulesUserRights1"), ds.Tables("ModulesUserRights2"), Session("isSupervisor"))
            Dim strRights As String = HidRights.Value
            If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
            Dim arRights = strRights.Split("_")
            Dim strDateRights As String = arRights(ConfigurationManager.AppSettings("dtRightsIndex"))
            If (strDateRights.ToLower = "y") Then
                divdt.Style.Add("Display", "table-cell")
            Else
                divdt.Style.Add("Display", "none")
            End If
            If (arRights(6).ToLower = "y") Then
                hidreateoverride.Value = "1"
            Else
                hidreateoverride.Value = "0"
            End If

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        DBAC.ModuleId = ModuleRights.ModuleEnumtype.SALESRETURN
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        DBAC.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub
    Private Sub displaygridtotal()
        Dim dttot As New DataTable()
        Dim drtot As DataRow
        Dim Description As New DataColumn("Description")
        Dim Amount As New DataColumn("Amount")

        dttot.Columns.Add(Description)
        dttot.Columns.Add(Amount)

        drtot = dttot.NewRow
        drtot("Description") = "Total Amount"
        drtot("Amount") = Format(ds.Tables("SalRet").Rows(0)("TotalAmount"), "F")
        dttot.Rows.Add(drtot)
        drtot = dttot.NewRow
        drtot("Description") = "Total Tax Amount"
        drtot("Amount") = Format(ds.Tables("SalRet").Rows(0)("TotalTaxAmount"), "F")
        dttot.Rows.Add(drtot)
        drtot = dttot.NewRow
        drtot("Description") = "Total Other Amount"
        drtot("Amount") = Format(ds.Tables("SalRet").Rows(0)("TotalOtherAmount"), "F")
        dttot.Rows.Add(drtot)
        drtot = dttot.NewRow
        drtot("Description") = "Sub Total Amount"
        drtot("Amount") = Format(ds.Tables("SalRet").Rows(0)("SubTotalAmount"), "F")
        dttot.Rows.Add(drtot)
        drtot = dttot.NewRow
        drtot("Description") = "Round Off"
        drtot("Amount") = Format(ds.Tables("SalRet").Rows(0)("RoundOff"), "F")
        dttot.Rows.Add(drtot)
        drtot = dttot.NewRow
        drtot("Description") = "Grand Total Amount"
        drtot("Amount") = Format(ds.Tables("SalRet").Rows(0)("GrandTotalAmount"), "F")
        dttot.Rows.Add(drtot)
        dttot.AcceptChanges()

        gvtotal.DataSource = dttot
        gvtotal.DataBind()
    End Sub

    ' ''Protected Sub cboInvoiceNO_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboInvoiceNO.SelectedIndexChanged
    ' ''    ''Dim strparam As String = ""
    ' ''    ''Dim dt As New DataTable
    ' ''    ''Dim strparam1 As String = ""
    ' ''    ''Dim dtother As New DataTable
    ' ''    ''Dim dttax As New DataTable
    ' ''    ''Dim ArSQL As ArrayList = New ArrayList()
    ' ''    ''Dim ArParam As ArrayList = New ArrayList()
    ' ''    ''Dim ArTblNm As ArrayList = New ArrayList()
    ' ''    ''Dim bolisvat As String
    ' ''    ''Dim saleid As Integer
    ' ''    ''Dim strFinYear As String = ""
    ' ''    ''Dim strYear() As String = cboInvoiceNO.SelectedItem.Text.ToString.Split("/")
    ' ''    ''If strYear.Length > 1 Then
    ' ''    ''    strFinYear = strYear(1)
    ' ''    ''End If
    ' ''    ''hidsr.Value = Request.QueryString("id")
    ' ''    ''strparam1 = DBAC.fn_concat("No", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strYear(0), 1) 'cboInvoiceNO.SelectedItem.Text, 1)
    ' ''    ''strparam1 &= DBAC.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
    ' ''    ''If strFinYear <> "" Then
    ' ''    ''    strparam1 &= DBAC.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strFinYear, 1)
    ' ''    ''Else
    ' ''    ''    strparam1 &= DBAC.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
    ' ''    ''End If


    ' ''    ''strparam1 &= DBAC.fn_concat("CustomerId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidCustomerID.Value, 0)
    ' ''    ''ArSQL.Add("SP_00477_S_taxDetails")
    ' ''    ''ArTblNm.Add("Tax")
    ' ''    ''ArParam.Add(strparam1)

    ' ''    ''ds = DBAC.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
    ' ''    ''dttax = ds.Tables("tax")
    ' ''    ''If dtother.Rows.Count > 0 Then
    ' ''    ''    Session("SalReturnOthCharge") = dtother
    ' ''    ''    FIFTHLEVEL.gridFill()
    ' ''    ''End If
    ' ''    ''If dttax.Rows.Count > 0 Then
    ' ''    ''    gvTax.DataSource = dttax
    ' ''    ''    gvTax.DataBind()
    ' ''    ''End If

    ' ''    ''If ds.Tables("Tax").Rows.Count > 0 Then

    ' ''    ''    If Not IsDBNull(ds.Tables("Tax").Rows(0)("IsVat")) Then
    ' ''    ''        bolisvat = ds.Tables("Tax").Rows(0)("IsVat")
    ' ''    ''        If bolisvat = 1 Then
    ' ''    ''            chkVat.Checked = True
    ' ''    ''        Else
    ' ''    ''            chkVat.Checked = False
    ' ''    ''            If Not IsDBNull(ds.Tables("Tax").Rows(0)("TaxId")) Then
    ' ''    ''                cboTax.SelectedValue = ds.Tables("Tax").Rows(0)("TaxId")
    ' ''    ''            End If
    ' ''    ''        End If
    ' ''    ''        If Not IsDBNull(ds.Tables("Tax").Rows(0)("SaleType")) Then
    ' ''    ''            cboInvoiceType.SelectedValue = ds.Tables("Tax").Rows(0)("SaleType")
    ' ''    ''        End If
    ' ''    ''        If Not IsDBNull(ds.Tables("Tax").Rows(0)("Saleid")) Then
    ' ''    ''            hidinvid.Value = ds.Tables("Tax").Rows(0)("Saleid")
    ' ''    ''        End If
    ' ''    ''        pnlInvNo.Update()
    ' ''    ''    End If
    ' ''    ''    saleid = ds.Tables("Tax").Rows(0)("Saleid")
    ' ''    ''    Dim gridsalRet As New Grid_SalesReturn
    ' ''    ''    sb_LoadInvoiceDet(saleid)
    ' ''    ''    dtother = Session("SalReturnOthCharge")
    ' ''    ''    dttax = Session("SalReturnTax")
    ' ''    ''End If
    ' ''    ' ''If Not dttax Is Nothing Then
    ' ''    ' ''    If dttax.Rows.Count > 0 Then
    ' ''    ' ''        gvTax.DataSource = dttax
    ' ''    ' ''        gvTax.DataBind()
    ' ''    ' ''    End If
    ' ''    ' ''End If
    ' ''    ' ''If Not dtother Is Nothing Then
    ' ''    ' ''    If dtother.Rows.Count > 0 Then
    ' ''    ' ''        Session("SalReturnOthCharge") = dtother
    ' ''    ' ''        FOURTHLEVEL.gridFill()
    ' ''    ' ''        pnlOTherCharges.Update()
    ' ''    ' ''    End If
    ' ''    ' ''End If

    ' ''    ' ''cboInvoiceType.Enabled = False
    ' ''    ''cboTax.Enabled = False
    ' ''    ''chkVat.Enabled = False
    ' ''    ''cboCreditAcct.Enabled = False
    ' ''    ''cboDebitAcct.Enabled = False
    ' ''    ''cboInvoiceNO.Enabled = False
    ' ''    ''pnlInvoice.Update()
    ' ''    ''pnlVat.Update()
    ' ''    ' ''THIRDLEVEL.gridFill()
    ' ''    ' ''Dim SR As New Grid_SalesReturn
    ' ''    ' ''Dim gv As GridView, obj As Object
    ' ''    ' ''obj = THIRDLEVEL.FindControl("SECONDLEVEL")
    ' ''    ' ''gv = CType(obj.FindControl("GV_IdeaGrid"), GridView)
    ' ''    ' ''SR.GetParentObj(Me.THIRDLEVEL)
    ' ''    ' ''SR.HideCol(gv)

    ' ''    Try
    ' ''        Dim gv As GridView, obj As Object
    ' ''        Dim strparam As String = ""
    ' ''        Dim ds As New DataSet
    ' ''        Dim dt As New DataTable
    ' ''        Dim dtother As DataTable = CType(Session("SalReturnOthCharge"), System.Data.DataTable)
    ' ''        Dim dttax As New DataTable
    ' ''        If dtother.Rows.Count > 0 Then
    ' ''            dtother.Rows.Clear()
    ' ''            dtother.AcceptChanges()
    ' ''            Session("SalReturnOthCharge") = dtother

    ' ''            obj = FIFTHLEVEL.FindControl("SECONDLEVEL") ' resetting other charges grid
    ' ''            obj.bolHeaderFlag = False
    ' ''            obj.GridView_DataBind()
    ' ''            obj.GridHeader()
    ' ''            gv = CType(obj.FindControl("GV_IdeaGrid"), GridView)
    ' ''            gv.FooterRow.Visible = False
    ' ''            gv.Rows(0).Visible = False
    ' ''            FIFTHLEVEL.gridFill()
    ' ''        End If
    ' ''        strparam = DBAC.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, cboInvoiceNO.SelectedValue, 0)
    ' ''        ds = DBAC.fn_sp_DataSet("sp_00479_S_SaleItemsDet", strparam)
    ' ''        If Not ds Is Nothing Then
    ' ''            If (ds.Tables(0).Rows.Count > 0) Then

    ' ''                ''If Not IsDBNull(ds.Tables(0).Rows(0)("Date")) Then
    ' ''                ''    txtInvoiceDate.Text = ds.Tables(0).Rows(0)("Date")
    ' ''                ''    pnlInvoice.Update()
    ' ''                ''End If
    ' ''                If Not IsDBNull(ds.Tables(0).Rows(0)("SaleType")) Then
    ' ''                    cboInvoiceType.SelectedValue = ds.Tables(0).Rows(0)("SaleType")
    ' ''                End If
    ' ''                If Not IsDBNull(ds.Tables(0).Rows(0)("IsVat")) Then
    ' ''                    Dim bolisvat As Boolean
    ' ''                    bolisvat = ds.Tables(0).Rows(0)("IsVat")
    ' ''                    If bolisvat = True Then
    ' ''                        chkVat.Checked = True
    ' ''                        cboTax.SelectedValue = "-1"
    ' ''                    Else
    ' ''                        If Not IsDBNull(ds.Tables(0).Rows(0)("TaxId")) Then
    ' ''                            DBAC.sb_SelectIn_AddList(cboTax, ds.Tables(2).Rows(0)("TaxName"), ds.Tables(2).Rows(0)("TaxId"))
    ' ''                            'cboTax.SelectedValue = CInt(ds.Tables(2).Rows(0)("TaxId"))
    ' ''                            chkVat.Checked = False
    ' ''                        End If
    ' ''                    End If
    ' ''                    'pnlIsVat.Update()
    ' ''                End If
    ' ''                dt = ds.Tables(0)
    ' ''                Session("SessSalesRet") = dt
    ' ''                dt = CType(Session("SessSalesRet"), System.Data.DataTable)
    ' ''                Session("SessSalesRet") = dt
    ' ''                THIRDLEVEL.gridFill()


    ' ''                ''dttax = ds.Tables(2)
    ' ''                ''Session("SalReturnTax") = dttax
    ' ''                ''dttax = CType(Session("SalReturnTax"), System.Data.DataTable)
    ' ''                ''Session("SalReturnTax") = dttax
    ' ''                If ds.Tables(1).Rows.Count > 0 Then
    ' ''                    dtother = ds.Tables(1)
    ' ''                    Session("SalReturnOthCharge") = dtother 'SalesReturnOthCharge
    ' ''                    FIFTHLEVEL.gridFill()
    ' ''                End If
    ' ''            End If
    ' ''        End If

    ' ''        If cboInvoiceNO.SelectedValue = "-1" Then
    ' ''            Session("SessSalesRetID") = Nothing
    ' ''            If Not (Session("SessSalesRet") Is Nothing) Then
    ' ''                dt = CType(Session("SessSalesRet"), DataTable)
    ' ''                dt.Rows.Clear()
    ' ''                dt.AcceptChanges()
    ' ''                Session("SessSalesRet") = dt
    ' ''            End If
    ' ''            Me.THIRDLEVEL.gridFill()
    ' ''            Me.THIRDLEVEL.sb_ctrlEnable()
    ' ''        End If
    ' ''        cboTax.Enabled = False
    ' ''        chkVat.Enabled = False
    ' ''        cboCreditAcct.Enabled = False
    ' ''        cboDebitAcct.Enabled = False
    ' ''        'cboInvoiceNO.Enabled = False
    ' ''        pnlInvoice.Update()
    ' ''        pnlVat.Update()
    ' ''        sb_FocusCbo("cboInvoiceType")

    ' ''        'THIRDLEVEL.gridFill()
    ' ''        'pnltax.Update()
    ' ''        'pnlIsVat.Update()
    ' ''        'gvTax.DataSource = dttax
    ' ''        'gvTax.DataBind()
    ' ''    Catch ex As Exception
    ' ''        CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
    ' ''    End Try
    ' ''End Sub

    Public Sub sb_LoadInvoiceDet(ByVal saleid As Integer)
        Try
            Dim strparam As String = ""
            Dim ds As New DataSet
            Dim dt As New DataTable
            Dim dtother As New DataTable
            Dim dttax As New DataTable
            strparam = DBAC.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, saleid, 0)
            ds = DBAC.fn_sp_DataSet("sp_00479_S_SaleItemsDet", strparam)
            If Not ds Is Nothing Then
                If (ds.Tables(0).Rows.Count > 0) Then
                    dt = ds.Tables(0)
                    Session("SessSalesRet" + "_" + hidGID.Value) = dt
                    dt = CType(Session("SessSalesRet" + "_" + hidGID.Value), System.Data.DataTable)
                    Session("SessSalesRet" + "_" + hidGID.Value) = dt

                    dttax = ds.Tables(2)
                    Session("SalReturnTax" + "_" + hidGID.Value) = dttax
                    dttax = CType(Session("SalReturnTax" + "_" + hidGID.Value), System.Data.DataTable)
                    Session("SalReturnTax" + "_" + hidGID.Value) = dttax

                    THIRDLEVEL.gridFill()
                    'Me.SECONDLEVEL.GridViewDataBind("SessSalesRet")
                    'objGridGen.sbSelectMaxUomScale("SessSalesRet", Me.SECONDLEVEL)
                    dtother = ds.Tables(1)
                    Session("SalReturnOthCharge" + "_" + hidGID.Value) = dtother
                    dtother = CType(Session("SalReturnOthCharge" + "_" + hidGID.Value), System.Data.DataTable)
                    Session("SalReturnOthCharge" + "_" + hidGID.Value) = dtother
                    FIFTHLEVEL.gridFill()
                End If

            End If
        Catch ex As Exception
           CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Sub sb_FocusTxt(ByVal StrctrlNm As String)
        Try
            Dim txt_Ctrl As TextBox = CType(Me.Parent.FindControl("StrctrlNm"), TextBox)
            Dim scr As ScriptManager = CType(Me.ScriptManager1, ScriptManager)
            scr.SetFocus(txt_Ctrl)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Sub sb_FocusCbo(ByVal StrctrlNm As String)
        Try
            Dim txt_Ctrl As DropDownList = CType(Me.Parent.FindControl("StrctrlNm"), DropDownList)
            Dim scr As ScriptManager = CType(Me.ScriptManager1, ScriptManager)
            scr.SetFocus(txt_Ctrl)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_hidInvoiceChanged(ByVal sender As Object, ByVal e As EventArgs) Handles Hid_InvoiceChanged.ValueChanged
        Try
            Dim gv As GridView, obj As Object
            Dim dt As New DataTable
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            hidmode.Value = "0"
            If Not (Session("SalReturnTax" + "_" + hidGID.Value) Is Nothing) Then
                dt = CType(Session("SalReturnTax" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SalReturnTax" + "_" + hidGID.Value) = dt
            End If
            gvTax.DataSource = dt
            gvTax.DataBind()
            lblTax.Style.Add("display", "none")
            upnlTax.Update()
            pnltax.Update()

            Session("SalesReturnflag") = Nothing
            Session("SessSalesRetID" + "_" + hidGID.Value) = Nothing
            If Not (Session("SessSalesRet" + "_" + hidGID.Value) Is Nothing) Then
                dt = CType(Session("SessSalesRet" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessSalesRet") = dt
            End If
            Me.THIRDLEVEL.gridFill()
            Me.THIRDLEVEL.sb_ctrlEnable()
            Session("SalReturnOthChargeID" + "_" + hidGID.Value) = Nothing
            If Not (Session("SalReturnOthCharge" + "_" + hidGID.Value) Is Nothing) Then
                dt = CType(Session("SalReturnOthCharge" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SalReturnOthCharge" + "_" + hidGID.Value) = dt
            End If

            Session("DT_SalesRetSerialNoID" + "_" + hidGID.Value) = Nothing
            Session("SalesRetserialSummDelFlag" + "_" + hidGID.Value) = Nothing

            If Not (Session("DT_SalesRetSerialNo" + "_" + hidGID.Value) Is Nothing) Then
                dt = CType(Session("DT_SalesRetSerialNo" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("DT_SalesRetSerialNo" + "_" + hidGID.Value) = dt
                grdSerialNo.DataSource = dt
                grdSerialNo.DataBind()
            End If
            
            pnlSerialNo.Style.Add("display", "none")
            lblQtyErrMsg.Text = ""
            upnlSerialNo.Update()

            If Not (Session("DT_SalesRetSNoSummary" + "_" + hidGID.Value) Is Nothing) Then
                dt = CType(Session("DT_SalesRetSNoSummary" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("DT_SalesRetSNoSummary") = dt
                grdSNOSummary.DataSource = dt
                grdSNOSummary.DataBind()
            End If
            upnlSNOSummary.Update()

            obj = FIFTHLEVEL.FindControl("SECONDLEVEL") ' resetting other charges grid
            obj.bolHeaderFlag = False
            obj.GridView_DataBind()
            obj.GridHeader()
            gv = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            gv.FooterRow.Visible = False
            gv.Rows(0).Visible = False

            Me.FIFTHLEVEL.gridFill()
            Me.FIFTHLEVEL.sb_ctrlEnable()

            'If chkVat.Checked = True Then
            '    cboTax.Enabled = False
            'Else
            '    cboTax.Enabled = True
            'End If            
            GSTBillTypeBind()
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Sub sb_SessClear(ByVal sender As Object, ByVal e As EventArgs) Handles hid_SessClear.ValueChanged
        Try
            sessionclear()
            LastVoucherNo(sender, e)
            cboGSTBillType.Focus()
        Catch ex As Exception

        End Try
    End Sub
    Sub sb_FocusDDL(ByVal StrctrlNm As String)
        Try
            Dim usrSL As Usr_Ctrl_SearchListVer2 = CType(Me.usrctrlCustomer, Usr_Ctrl_SearchListVer2)
            Dim pn As TextBox = CType(usrSL.FindControl("txtsearch"), TextBox)
            Dim scr As ScriptManager = CType(Me.ScriptManager1, ScriptManager)
            scr.SetFocus(pn)
        Catch ex As Exception
            ' CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Protected Sub sb_SerialNo(ByVal sender As Object, ByVal e As EventArgs) Handles HidSerialNo.ValueChanged
        Try
            chkShowAllBatch.Checked = False
            pnlShowAllItems.Style.Add("display", "none")

            If HidSerialType.Value = 3 Then
                ' ''If hidShowAllItems.Value = "1" Then
                ' ''    chkShowAllBatch.Checked = False
                ' ''    pnlShowAllItems.Style.Add("display", "table-cell")
                ' ''End If
            End If
            IDSerialNoGrid.sb_SerialNo()
            pnlSerialNo.Style.Add("display", "table-cell")
            upnlSerialNo.Update()
        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub sb_SNoSessionAdd(ByVal sender As Object, ByVal e As EventArgs) Handles HidSNoSessionAdd.ValueChanged
        Try
            IDSerialNoGrid.sb_SNoSessionAdd()

            If lblQtyErrMsg.Text <> "" Then
                Exit Sub
            Else
                pnlSerialNo.Style.Add("display", "none")
                upnlSerialNo.Update()

                Dim obj As Object
                obj = THIRDLEVEL.FindControl("SECONDLEVEL")
                Dim GVIdeaGrid As GridView
                GVIdeaGrid = CType(obj.FindControl("GV_IdeaGrid"), GridView)
                Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
                Dim txtPacking As TextBox = CType(headerRow.FindControl("txt_Packing"), TextBox)
                ScriptManager1.SetFocus(txtPacking)
            End If

        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub grdSerialNo_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles grdSerialNo.RowCommand
        If e.CommandName = "ADD" Then
            IDSerialNoGrid.grdSerialNo_RowCommand()
            '''''for focus
            Dim inti As Integer = grdSerialNo.Rows.Count
            Dim txtSerialNo As TextBox = CType(grdSerialNo.Rows(inti - 1).FindControl("txtSerialNo"), TextBox)
            If txtSerialNo.Enabled = True Then
                ScriptManager1.SetFocus(txtSerialNo)
            End If
        End If
    End Sub

    Protected Sub grdSerialNo_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles grdSerialNo.RowDeleting
        Try
            intind = e.RowIndex
            IDSerialNoGrid.sb_grdSerialNo_RowDeleting(intind)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Protected Sub sb_SNoSessionClear(ByVal sender As Object, ByVal e As EventArgs) Handles HidSNoSessionClear.ValueChanged
        Try
            HideCol()
            'THIRDLEVEL.ControlClear(True)
            IDSerialNoGrid.sb_SerialNo()

            pnlSerialNo.Style.Add("display", "none")
            upnlSerialNo.Update()

            Dim obj As Object
            obj = THIRDLEVEL.FindControl("SECONDLEVEL")
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txtPacking As TextBox = CType(headerRow.FindControl("txt_Packing"), TextBox)
            ScriptManager1.SetFocus(txtPacking)

            HttpContext.Current.Session("SalesRetserialSummDelFlag" + "_" + hidGID.Value) = Nothing
        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub sb_hidpageUnload(ByVal sender As Object, ByVal e As EventArgs) Handles hidpageUnload.ValueChanged

        Session("DT_SalesRetSerialNoID" + "_" + hidGID.Value) = Nothing
        Session("SalesRetserialSummDelFlag" + "_" + hidGID.Value) = Nothing

        If Not (Session("DT_SalesRetSerialNo" + "_" + hidGID.Value) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("DT_SalesRetSerialNo" + "_" + hidGID.Value), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("DT_SalesRetSerialNo" + "_" + hidGID.Value) = dt
        End If
        If Not (Session("DT_SalesRetSNoSummary" + "_" + hidGID.Value) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("DT_SalesRetSNoSummary" + "_" + hidGID.Value), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("DT_SalesRetSNoSummary" + "_" + hidGID.Value) = dt
        End If

    End Sub

    Protected Sub sb_hidCboInvoiceTypChange(ByVal sender As Object, ByVal e As EventArgs) Handles hidCboInvoiceTypChange.ValueChanged
        Try
            LastVoucherNo(sender, e)
            Dim gv As GridView, obj As Object
            Dim dt As New DataTable
            If Not (Session("SalReturnTax" + "_" + hidGID.Value) Is Nothing) Then
                dt = CType(Session("SalReturnTax" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SalReturnTax" + "_" + hidGID.Value) = dt
            End If
            gvTax.DataSource = dt
            gvTax.DataBind()
            lblTax.Style.Add("display", "none")
            upnlTax.Update()
            pnltax.Update()

            Session("SalesReturnflag") = Nothing
            Session("SessSalesRetID" + "_" + hidGID.Value) = Nothing
            If Not (Session("SessSalesRet" + "_" + hidGID.Value) Is Nothing) Then
                dt = CType(Session("SessSalesRet" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessSalesRet" + "_" + hidGID.Value) = dt
            End If
            Me.THIRDLEVEL.gridFill()
            Me.THIRDLEVEL.sb_ctrlEnable()
            Session("SalReturnOthChargeID" + "_" + hidGID.Value) = Nothing
            If Not (Session("SalReturnOthCharge" + "_" + hidGID.Value) Is Nothing) Then
                dt = CType(Session("SalReturnOthCharge" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SalReturnOthCharge" + "_" + hidGID.Value) = dt
            End If

            Session("DT_SalesRetSerialNoID" + "_" + hidGID.Value) = Nothing
            Session("SalesRetserialSummDelFlag" + "_" + hidGID.Value) = Nothing

            If Not (Session("DT_SalesRetSerialNo" + "_" + hidGID.Value) Is Nothing) Then
                dt = CType(Session("DT_SalesRetSerialNo" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("DT_SalesRetSerialNo" + "_" + hidGID.Value) = dt
            End If
            grdSerialNo.DataSource = dt
            grdSerialNo.DataBind()
            pnlSerialNo.Style.Add("display", "none")
            lblQtyErrMsg.Text = ""
            upnlSerialNo.Update()

            If Not (Session("DT_SalesRetSNoSummary" + "_" + hidGID.Value) Is Nothing) Then
                dt = CType(Session("DT_SalesRetSNoSummary" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("DT_SalesRetSNoSummary" + "_" + hidGID.Value) = dt
            End If
            grdSNOSummary.DataSource = dt
            grdSNOSummary.DataBind()
            upnlSNOSummary.Update()

            obj = FIFTHLEVEL.FindControl("SECONDLEVEL") ' resetting other charges grid
            obj.bolHeaderFlag = False
            obj.GridView_DataBind()
            obj.GridHeader()
            gv = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            gv.FooterRow.Visible = False
            gv.Rows(0).Visible = False

            Me.FIFTHLEVEL.gridFill()
            Me.FIFTHLEVEL.sb_ctrlEnable()
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Private Sub HideCol()
        Try
            Dim obj As Object
            obj = THIRDLEVEL.FindControl("SECONDLEVEL")
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim txtPartnumber As Usr_Ctrl_SearchListVer2
            Dim txt_Item As Usr_Ctrl_SearchListVer2
            txtPartnumber = CType(headerRow.FindControl("txt_PartNumber"), Usr_Ctrl_SearchListVer2)
            txt_Item = CType(headerRow.FindControl("txt_Item"), Usr_Ctrl_SearchListVer2)

            txtPartnumber.UsrCtrlText = txtPartnumber.UsrCtrlText
            txtPartnumber.UsrCtrlValue = txtPartnumber.UsrCtrlValue
            txtPartnumber.UsrCtrlEnabled = False
            txtPartnumber.UsrCtrl_AcceptChanges()

            txt_Item.UsrCtrlText = txt_Item.UsrCtrlText
            txt_Item.UsrCtrlValue = txt_Item.UsrCtrlValue
            txt_Item.UsrCtrlEnabled = False
            txt_Item.UsrCtrl_AcceptChanges()

        Catch ex As Exception

        End Try
    End Sub
    Protected Sub sessionclear()
        Try

            Dim gv As GridView, obj As Object
            Dim dt As New DataTable
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            hidmode.Value = "0"
            If Not (Session("SalReturnTax" + "_" + hidGID.Value) Is Nothing) Then
                dt = CType(Session("SalReturnTax" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SalReturnTax" + "_" + hidGID.Value) = dt
            End If
            gvTax.DataSource = dt
            gvTax.DataBind()
            lblTax.Style.Add("display", "none")
            upnlTax.Update()
            pnltax.Update()

            Session("SalesReturnflag") = Nothing
            Session("SessSalesRetID" + "_" + hidGID.Value) = Nothing
            If Not (Session("SessSalesRet" + "_" + hidGID.Value) Is Nothing) Then
                dt = CType(Session("SessSalesRet" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessSalesRet" + "_" + hidGID.Value) = dt
            End If
            Me.THIRDLEVEL.gridFill()
            Me.THIRDLEVEL.sb_ctrlEnable()
            Session("SalReturnOthChargeID" + "_" + hidGID.Value) = Nothing
            If Not (Session("SalReturnOthCharge" + "_" + hidGID.Value) Is Nothing) Then
                dt = CType(Session("SalReturnOthCharge" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SalReturnOthCharge" + "_" + hidGID.Value) = dt
            End If

            Session("DT_SalesRetSerialNoID" + "_" + hidGID.Value) = Nothing
            Session("SalesRetserialSummDelFlag" + "_" + hidGID.Value) = Nothing

            If Not (Session("DT_SalesRetSerialNo" + "_" + hidGID.Value) Is Nothing) Then
                dt = CType(Session("DT_SalesRetSerialNo" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("DT_SalesRetSerialNo" + "_" + hidGID.Value) = dt
            End If
            grdSerialNo.DataSource = dt
            grdSerialNo.DataBind()
            pnlSerialNo.Style.Add("display", "none")
            pnlEinvoice.Style.Add("display", "none")
            lblQtyErrMsg.Text = ""
            upnlSerialNo.Update()

            If Not (Session("DT_SalesRetSNoSummary" + "_" + hidGID.Value) Is Nothing) Then
                dt = CType(Session("DT_SalesRetSNoSummary" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("DT_SalesRetSNoSummary" + "_" + hidGID.Value) = dt
            End If
            grdSNOSummary.DataSource = dt
            grdSNOSummary.DataBind()
            upnlSNOSummary.Update()

            obj = FIFTHLEVEL.FindControl("SECONDLEVEL") ' resetting other charges grid
            obj.bolHeaderFlag = False
            obj.GridView_DataBind()
            obj.GridHeader()
            gv = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            gv.FooterRow.Visible = False
            gv.Rows(0).Visible = False

            Me.FIFTHLEVEL.gridFill()
            Me.FIFTHLEVEL.sb_ctrlEnable()

            ' ''cboInvoiceNO.Enabled = True
            txtInvoiceNo.Enabled = True
            cboInvoiceType.Enabled = True
            pnlInvNo.Update()
            '            cboTax.Enabled = True
            cboTax.SelectedValue = "-1"
            'cboStockPoint.SelectedValue = "-1"
            chkVat.Enabled = False
            chkVat.Checked = False
            cboTax.Enabled = False
            cboTax.SelectedValue = "-1"
            chkIsGST.Enabled = False
            chkIsGST.Checked = True
            cboCreditAcct.Enabled = True
            cboDebitAcct.Enabled = True
            cboStockPoint.Enabled = True
            pnlInvoice.Update()
            pnlVat.Update()
            pnlISGST.Update()
            ' ''sb_invLoaddropdown(sender, e)
            sb_FocusDDL("usrctrlCustomer")
            If hid_ctrldisplay.Value > 0 Then
                UpdatePanelCtrl.Update()
                hid_ctrldisplay.Value = 0
            End If
            'If cboStockPoint.Items.Count = 2 Then
            '    cboStockPoint.SelectedIndex = 1
            'ElseIf cboStockPoint.Items.Count >= 1 Then
            '    cboStockPoint.SelectedIndex = 0
            'End If
            'If chkVat.Checked = True Then
            '    cboTax.Enabled = False
            'Else
            '    cboTax.Enabled = True
            'End If
            lblOtherError.Text = ""
            pnlOTherCharges.Update()
           
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Protected Sub FormReset_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles FormReset.ValueChanged
        Try
            sessionclear()
            LastVoucherNo(sender, e)
            Dim dsGSTBillType As New DataSet
            dsGSTBillType = DBAC.fn_sp_DataSetTblNm("SP_20363_S_GSTSchemeEnabledOption", "", "GSTBillType")
            'If (dsGSTBillType.Tables("GstBillType").Rows(0)("GSTSchemeEnabled") = 1) Then
            '    cboGSTBillType.Enabled = True
            'Else
            '    cboGSTBillType.Enabled = False
            'End If
            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()
            Dim strparam As String = ""
            strparam = DBAC.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
            ArSQL.Add("USP_S_50084_BranchStockPoint")
            ArTblNm.Add("mStockPoints")
            ArParam.Add(strparam)
            Dim ds1 As New DataSet
            ds1 = DBAC.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            If cboStockPoint.Items.Count > 2 Then
                If Not IsDBNull(ds1.Tables("mStockPoints").Rows(0)("BranchID")) Then
                    Dim i As Integer = 0
                    For Each row As DataRow In ds1.Tables("mStockPoints").Rows
                        Dim SID As Integer = CInt(row("BranchID"))
                        i += 1
                        If SID > 0 Then
                            cboStockPoint.SelectedIndex = i
                            Exit For
                        Else
                            cboStockPoint.SelectedIndex = "-1"
                        End If
                    Next
                End If
            Else
                cboStockPoint.SelectedIndex = "1"
            End If
            pnlStockpoint.Update()
            cboGSTBillType.Enabled = False
            cboGSTBillType.SelectedValue = "-1"
            upGstBillType.Update()
        Catch ex As Exception

        End Try
    End Sub
    Protected Sub hid_GSTBillType_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hid_GSTBillType.ValueChanged
        Try
            If cboGSTBillType.SelectedValue <> 1 Then
                If Not Session("SalReturnTax" + "_" + hidGID.Value) Is Nothing Then
                    dt = CType(Session("SalReturnTax" + "_" + hidGID.Value), System.Data.DataTable)
                    dt.Rows.Clear()
                    dt.AcceptChanges()
                    Session("SalReturnTax" + "_" + hidGID.Value) = dt
                End If
                gvTax.DataSource = Session("SalReturnTax" + "_" + hidGID.Value)
                gvTax.DataBind()
                lblTax.Style.Add("display", "none")
                upnlTax.Update()
                pnlTax.Update()
            End If

            THIRDLEVEL.gridFill()
            FIFTHLEVEL.gridFill()
            cboGSTBillType.Focus()
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub cboInvoiceType_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboInvoiceType.SelectedIndexChanged
        GSTBillTypeBind()
    End Sub
    Protected Sub GSTBillTypeBind()
        Dim dsGSTBillType As New DataSet
        Dim strsplit() As String
        Dim strparam As String
        strsplit = txtInvoiceNo.Text.Split("/")
        strparam = DBAC.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplit(0), 1)
        strparam &= DBAC.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
        If InStr(txtInvoiceNo.Text, "/") Then
            strparam &= DBAC.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplit(1), 1)
        Else
            strparam &= DBAC.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
        End If
        strparam &= DBAC.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidCustomerID.Value, 1)
        strparam &= DBAC.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboInvoiceType.SelectedValue, 0)

        dsGSTBillType = DBAC.fn_sp_DataSetTblNm("SP_20374_S_InvoiceGSTBillType", strparam, "GSTBillType")
        If Not dsGSTBillType Is Nothing Then
            If dsGSTBillType.Tables("GSTBillType").Rows.Count > 0 Then
                cboGSTBillType.SelectedValue = dsGSTBillType.Tables("GSTBillType").Rows(0)("GSTBillType")
            Else
                cboGSTBillType.SelectedValue = -1
            End If
        End If
        upGstBillType.Update()
    End Sub

    Protected Sub GSTBillTypeClear_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles GSTBillTypeClear.ValueChanged
        GSTBillTypeBind()
    End Sub
End Class
