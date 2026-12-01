Imports System.Data
Imports System.Xml
Imports System.IO
Imports System.Data.SqlClient
Partial Class Purchase_System_Purchase_Receipt
    Inherits System.Web.UI.Page
    'Dim DBAC As New DBAccess.DBAccess
    Dim DBAC As New ClsDBAccess.ClsDBAccess
    Dim gv As GridView
    Dim ds As New DataSet
    Dim dtcol As DataColumn
    Dim dt As New DataTable
    Dim inti As Int16
    Public Shared intind As Int16
    Dim ArSQL As ArrayList = New ArrayList()
    Dim ArParam As ArrayList = New ArrayList()
    Dim ArTblNm As ArrayList = New ArrayList()
    Dim strparam As String = ""
    Dim modRights As New ModuleRights
    Dim lngsearchlist As New SearchList
    Dim RGID As String()
    Dim guidString As String
    Dim RID As String
    Dim GID As String

    Protected Sub LastVoucherNo(ByVal sender As Object, ByVal e As EventArgs) Handles hid_LastVoNo.ValueChanged
        If cboPurchaseType.SelectedValue = 1 Then
            Dim strBill As Long
            Dim strReceipt As Long
            strBill = CLng(lngsearchlist.fnLastVNO("tmDCPurchaseBills"))
            strReceipt = CLng(lngsearchlist.fnLastVNO_FA("tmPurchaseReceipts", 1, 0))
            If strBill > strReceipt Then
                lblLastPurReceiptNO.Text = strBill
                pnlPurReceiptNo.Update()
            Else
                lblLastPurReceiptNO.Text = strReceipt
                pnlPurReceiptNo.Update()
            End If
        Else
            lblLastPurReceiptNO.Text = lngsearchlist.fnLastVNO_FA("tmPurchaseReceipts", 2, 0)
            pnlPurReceiptNo.Update()
        End If

        'ScriptManager1.SetFocus(cboPurchaseType)
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'ScriptManager1.RegisterPostBackControl(BtnPdfItem)
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        sb_ModuleDet()

        Me.ClientScript.RegisterStartupScript(Me.GetType, "close1", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDate',ifFormat:'dd-M-y',button:'btnDate',singleClick:false});</SCRIPT>")
        Me.ClientScript.RegisterStartupScript(Me.GetType, "close2", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtsuDate',ifFormat:'dd-M-y',button:'btnsuDate',singleClick:false});</SCRIPT>")
        'cboAgainst.Attributes.Add("onchange", "fnaggrid();")
        'cboAgainst.Attributes.Add("onchange", "AgainsChange();")
        'Me.RegisterStartupScript("Against", "<script language='javascript'>fnaggrid();</script>")
        'Me.ClientScript.RegisterStartupScript(Me.GetType(), "onchange", "<script language='javascript'>AgainsChange(1);</script>")

        Session("sessionquery") = "tmPR.branchid=" & Session("branchid") & " and tmPR.year=" & Session("Finyear")
        Session("SalesIndex") = Nothing
        Session("GeneralIndex") = Nothing
        Session("PurchaseIndex") = "4"
        Session("OtherChargesIndex") = "4"
        Session("OtherExpensesIndex") = "4"
        Session("SerialIndex") = "1"
        If (Session("purreceipttflag") = Nothing And Request.QueryString("id") Is Nothing) Then
            btnBarcode.Style.Add("display", "none")
        End If

        Dim ReportFileNameMainMaster As String
        Dim xmlDoc As New XmlDocument()
        Dim specificRootId As String
        Dim speRootIdOther As String
        Dim specificRootName As String
        Dim specificExp As String
        Dim xpathQuery As String
        Dim specificRootNode As XmlNode
        Dim sessionDtNameNode As XmlNode
        Dim sessionDelIdNameNode As XmlNode
        Dim xpathQueryother As String
        Dim specificRootNodeother As XmlNode
        Dim sessionDtNameNodeother As XmlNode
        Dim sessionDtDelNodeother As XmlNode

        Dim xpathQueryExp As String
        Dim sessionDtNameNodeExp As XmlNode
        Dim sessionDtDelNodeExp As XmlNode

        If Not Page.IsPostBack Then
            Dim guid As Guid = guid.NewGuid()     ' Generate a new GUID
            guidString = guid.ToString()
            hidGID.Value = guidString
        End If

        'Loading XML
        ReportFileNameMainMaster = Server.MapPath("~\xml") & "\IdeaGridXMLFileVer8.xml"
        xmlDoc.Load(ReportFileNameMainMaster)

        specificRootName = "GD_PurchaseReceipt"
        speRootIdOther = "GD_ReceiptOtherCharges"
        specificExp = "GD_ReceiptOtherExpenses"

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

        ' Construct the XPath query to select the specific root node for LabourCharges
        xpathQueryExp = String.Format("//{0}", specificExp)
        specificRootNodeother = xmlDoc.SelectSingleNode(xpathQueryExp)
        ' Select the nodes to be updated
        sessionDtNameNodeExp = specificRootNodeother.SelectSingleNode("properties/SessionDtName")
        sessionDtDelNodeExp = specificRootNodeother.SelectSingleNode("properties/SessionDelIdName")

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

        If sessionDtNameNodeExp IsNot Nothing Then
            sessionDtNameNodeExp.InnerText &= "_" & hidGID.Value
        End If

        If sessionDtDelNodeExp IsNot Nothing Then
            sessionDtDelNodeExp.InnerText &= "_" & hidGID.Value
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

        If Page.IsPostBack Then Exit Sub
        pnlPartNumber.Style.Add("display", "none")

        chkGST.Checked = True
        chkGST.Enabled = True
        chkVat.Checked = False
        chkVat.Enabled = False
        cboTax.Enabled = False
        'pnlIsvat.Style.Add("display", "none")
        'pnlVAT.Update()
        hidSupplierStateID.Value = 0

        If Not Page.IsPostBack Then
            BtnManageimg.Style.Add("display", "none")
            BtnBarcodeprint.Style.Add("display", "none")

            HidUpv.Value = 0
        End If

        pnlE1sales.Style.Add("display", "none")
        btnImportedInwPrint.Style.Add("display", "none")
        hidyear.Value = Session("Finyear")
        txtDate.Text = DBAC.fn_LocalDt(Session("timeoffset"))
        'txtsuDate.Text = DBAC.fn_LocalDt(Session("timeoffset"))
        hidDate.Value = DBAC.fn_LocalDt(Session("timeoffset"))
        hidbranchid.Value = Session("branchid")
        If (Not Request.QueryString("Supplierid") Is Nothing) Then
            hidSid.Value = Request.QueryString("Supplierid")
        Else
            hidSid.Value = ""
        End If
        'If (Not Request.QueryString("Suppliername") Is Nothing) Then
        '    txtSupplier.Text = Request.QueryString("Suppliername")
        'Else
        '    txtSupplier.Text = ""
        'End If
        If (Not Request.QueryString("id") Is Nothing) Then
            Hidid.Value = Request.QueryString("id").ToString()
            hidImage_ValueChanged(sender, e)
        Else
            Hidid.Value = 0
            ImgBtnItem.ImageUrl = Nothing
            Hvrimg.Src = Nothing
            DivIMG.Visible = False
            ImgBtnItem.Visible = False
            UplImage.Update()
            'BtnPdfItem.Visible = False
            DivPDF.Visible = False
            UpnlPdf.Update()
        End If
        Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
        If (Session("purreceipttflag") <> Nothing And Hidid.Value <> 0) Then
            hidmode.Value = Session("purreceipttflag")
        Else
            hidmode.Value = "0"
        End If
  
        If (Request.QueryString("FA_VFlag") = 1) Then
            hidmode.Value = 1
            Session("purreceipttflag") = 1
        End If

        'Me.RegisterStartupScript("test", "<script language='javascript'>RequestHandlerload();</script>")
        Me.ClientScript.RegisterStartupScript(Me.GetType, "close1", "<script language='javascript'>fnload(1);</script>")
        modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, DBAC.ModuleId, Session("empid"))

        ArSQL.Add("sp_00391_s_PurReceiptTax")
        ArTblNm.Add("mTaxes")
        ArParam.Add(strparam)

        ArSQL.Add("sp_00411_s_OtherCharges")
        ArTblNm.Add("OthCharge")
        ArParam.Add(strparam)

        strparam = DBAC.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, ModuleRights.ModuleOptions.PO, 0)
        ArParam.Add(strparam)
        ArSQL.Add("SP_00425_Options") 'This script also refer on Purcahse Module & Sales Rtn Ramakrishnan 27-Sep-2011
        ArTblNm.Add("AG")

        strparam = ""
        ArParam.Add(strparam)
        ArSQL.Add("USP_00425_Options")
        ArTblNm.Add("UOM")


        strparam = ""
        ArParam.Add(strparam)
        ArSQL.Add("SP_20357_S_aOptionsGST")
        ArTblNm.Add("GST")

        strparam = ""
        ArParam.Add(strparam)
        ArSQL.Add("SP_20367_S_GSTSchemeStatus")
        ArTblNm.Add("GSTScheme")

        strparam = DBAC.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
        ArSQL.Add("USP_S_50084_BranchStockPoint")
        ArTblNm.Add("mStockPoints")
        ArParam.Add(strparam)
        strparam = ""
        If (Hidid.Value <> "0") Then
            strparam = DBAC.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Hidid.Value, 1)
            strparam &= DBAC.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 0)
            ArSQL.Add("SP_00396_S_MTPurReceipt")
            ArTblNm.Add("PurReceipt")
            ArParam.Add(strparam)
        Else
            'Me.RegisterStartupScript("close3", "<SCRIPT type=text/javascript>fnaggrid();</SCRIPT>")
        End If

        ds = DBAC.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

        Try
            If Not Page.IsPostBack Then

                'Session("DT_PurReceiptSerialNo") = Nothing
                'Session("PurserialSummaryDelFlag") = Nothing
                'Session("DT_PurReceiptSNoSummary") = Nothing

                pnlSerialNo.Style.Add("display", "none")
                upnlSerialNo.Update()

                If ds.Tables("AG").Rows.Count > 0 Then
                    If ds.Tables("AG").Rows(0)("Value").ToString.ToLower = "not required" Then
                        cboAgainst.SelectedValue = "1"
                        cboAgainst.Enabled = False
                    ElseIf ds.Tables("AG").Rows(0)("Value").ToString.ToLower = "compulsory" Then
                        cboAgainst.SelectedValue = "2"
                        cboAgainst.Enabled = False
                        btnnew.Value = "View"
                    ElseIf ds.Tables("AG").Rows(0)("Value").ToString.ToLower = "optional" Then
                        cboAgainst.Enabled = True
                        cboAgainst.SelectedValue = "1"
                    End If
                End If

                If ds.Tables("GSTScheme").Rows.Count > 0 Then
                    If ds.Tables("GSTScheme").Rows(0)("Value") = 1 Then
                        cboGSTScheme.Enabled = True
                    Else
                        cboGSTScheme.Enabled = False
                    End If
                End If

                If ds.Tables("UOM").Rows.Count > 0 Then
                    hidUomConversion.Value = ds.Tables("UOM").Rows(0)("UomCnVersion")
                End If

                If ds.Tables("GST").Rows.Count > 0 Then
                    hidGSTApplicable.Value = ds.Tables("GST").Rows(0)("GSTApplicable")
                End If

                If CDate(txtDate.Text) < CDate(hidGSTApplicable.Value) Then
                    'pnlGST.Style.Add("display", "none")
                    'pnlIsvat.Style.Add("display", "table-cell")
                    chkGST.Checked = False
                    chkVat.Checked = True
                    chkVat.Enabled = True
                    cboTax.Enabled = False
                    'cboTax.SelectedValue = "-1"
                Else
                    chkGST.Checked = True
                    chkVat.Enabled = False
                    chkVat.Checked = False
                    cboTax.Enabled = False
                    'cboTax.SelectedValue = "-1"
                End If

                HttpContext.Current.Session("SessPurReceiptID" & "_" & hidGID.Value) = Nothing
                HttpContext.Current.Session("purRectax" & "_" & hidGID.Value) = Nothing

                hidGridFormat.Value = DBAC.fnFormatGridVer1("GD_PurchaseReceipt", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
                hidGridFormatOC.Value = DBAC.fnFormatGridVer1("GD_ReceiptOtherCharges", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
                Dim dt1 As New DataTable()
                Dim OtherCharges_Id As New DataColumn("OtherCharges_Id")
                Dim OtherCharges As New DataColumn("OtherCharges")
                Dim Amount As New DataColumn("OtherAmount")
                Dim PurchaseReceiptOtherID As New DataColumn("PurchaseReceiptOtherID")
                Dim ICURRENT_AMD As New DataColumn("ICURRENT_AMD")
                dt1.Columns.Add(OtherCharges)
                dt1.Columns.Add(OtherCharges_Id)
                dt1.Columns.Add(Amount)
                dt1.Columns.Add(PurchaseReceiptOtherID)
                dt1.Columns.Add(ICURRENT_AMD)
                '  Session("PurRep_OthCharge") = dt1
                'btnOtherGridUpdate.Visible = False
                'btnOtherGridAdd.Attributes.Add("Onclick", "return fnothergrid();")
                'btnOtherGridUpdate.Attributes.Add("Onclick", "return fnothergrid();")


                Dim pn As TextBox = CType(usrctrlSupplier.FindControl("txtsearch"), TextBox)
                ScriptManager1.SetFocus(pn)


                If Not ds Is Nothing Then

                    DBAC.sb_SelectInAssign(cboTax, "Name", "TaxID", ds.Tables("mTaxes"))
                    DBAC.sb_SelectInAssign_SI(cboStockPoint, "Name", "StockPointID", ds.Tables("mStockPoints"))


                    If cboStockPoint.Items.Count > 2 Then
                        If Not IsDBNull(ds.Tables("mStockPoints").Rows(0)("BranchID")) Then
                            Dim i As Integer = 0
                            For Each row As DataRow In ds.Tables("mStockPoints").Rows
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
                    If cboTax.Items.Count = 2 Then
                        cboTax.SelectedIndex = "1"
                    End If
                End If
            End If



            If Not ds Is Nothing Then
                sb_Rights()
                'If (Session("purreceipttflag") <> "0" And Hidid.Value <> "0") Then
                If (Hidid.Value <> "0") Then
                    Dim dtother, dttax, dtPurBillTax As DataTable
                    ''  dtother = CType(Session("PurRep_OthCharge"), DataTable)
                    Dim dr As DataRow
                    Dim intIndex As Int16
                    Dim gvitem As DataRow
                    ''   Session("PurRep_OthCharge") = dtother
                    Session("PurchaseIndexPopup") = True

                    dtother = ds.Tables("PurReceipt2")
                    ''   Session("PurRep_OthCharge") = dtother
                    If dtother.Rows.Count > 0 Then
                        'grdOthercharge.DataSource = dtother
                        'grdOthercharge.DataBind()
                    End If

                    dttax = ds.Tables("PurReceipt3")
                    dtPurBillTax = ds.Tables("PurReceipt3")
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

                    If (ds.Tables("PurReceipt").Rows.Count > 0) Then
                        usrctrlSupplier.UsrCtrlEnabled = False
                        usrctrlSupplier.UsrCtrl_AcceptChanges()
                        Me.ClientScript.RegisterStartupScript(Me.GetType, "Print", "<script language='javascript'>fnPrint();</script>")
                        btnBarcode.Style.Add("display", "table-cell")
                        Dim bolisvat As Boolean
                        Dim bolisGST As Boolean

                        If hidyear.Value = ds.Tables("PurReceipt").Rows(0)("Year") Then
                            If Not IsDBNull(ds.Tables("PurReceipt").Rows(0)("No")) Then
                                txtPONO.Text = ds.Tables("PurReceipt").Rows(0)("No")
                            End If
                        Else
                            If Not IsDBNull(ds.Tables("PurReceipt").Rows(0)("No")) Then
                                txtPONO.Text = ds.Tables("PurReceipt").Rows(0)("No") & "/" & ds.Tables("PurReceipt").Rows(0)("Year")
                            End If
                        End If


                        If Not IsDBNull(ds.Tables("PurReceipt").Rows(0)("Type")) Then
                            cboType.Text = ds.Tables("PurReceipt").Rows(0)("Type")
                        End If

                        If Not IsDBNull(ds.Tables("PurReceipt").Rows(0)("PaymentAmountFlag")) Then
                            Dim intType As Integer = CInt(ds.Tables("PurReceipt").Rows(0)("PaymentAmountFlag"))
                            If intType = 1 Then
                                cboType.Enabled = False
                                divdt.Style.Add("display", "none")
                            End If
                        End If

                        If Not IsDBNull(ds.Tables("PurReceipt").Rows(0)("Date")) Then
                            txtDate.Text = Format(ds.Tables("PurReceipt").Rows(0)("Date"), "dd-MMM-yyyy")
                        End If

                        If Not IsDBNull(ds.Tables("PurReceipt").Rows(0)("Reference")) Then
                            txtReference.Text = ds.Tables("PurReceipt").Rows(0)("Reference")
                        End If
                        If Not IsDBNull(ds.Tables("PurReceipt").Rows(0)("SupplierID")) Then
                            hidSid.Value = ds.Tables("PurReceipt").Rows(0)("SupplierID")
                            hidSupplierID.Value = ds.Tables("PurReceipt").Rows(0)("SupplierID")
                        End If

                        'If Not IsDBNull(ds.Tables("PurReceipt").Rows(0)("SupplierName")) Then
                        '    txtSupplier.Text = ds.Tables("PurReceipt").Rows(0)("SupplierName")
                        'End If
                        If Not IsDBNull(ds.Tables("PurReceipt").Rows(0)("SupplierName")) Then
                            usrctrlSupplier.UsrCtrlText = ds.Tables("PurReceipt").Rows(0)("SupplierName")
                            usrctrlSupplier.UsrCtrlValue = ds.Tables("PurReceipt").Rows(0)("SupplierID")
                            hidSupplierName.Value = ds.Tables("PurReceipt").Rows(0)("SupplierName")
                            usrctrlSupplier.UsrCtrl_AcceptChanges()
                        End If

                        If Not IsDBNull(ds.Tables("PurReceipt").Rows(0)("GSTApplicable")) Then
                            hidSupplierGST.Value = ds.Tables("PurReceipt").Rows(0)("GSTApplicable")
                        End If

                        If Not IsDBNull(ds.Tables("PurReceipt").Rows(0)("StateID")) Then
                            hidSupplierStateID.Value = ds.Tables("PurReceipt").Rows(0)("StateID")
                        End If

                        If Not IsDBNull(ds.Tables("PurReceipt").Rows(0)("SupplierInvoiceNo")) Then
                            txtSuppRefNo.Text = ds.Tables("PurReceipt").Rows(0)("SupplierInvoiceNo")
                        End If
                        If Not IsDBNull(ds.Tables("PurReceipt").Rows(0)("SupplierInvoiceDate")) Then
                            txtsuDate.Text = Format(ds.Tables("PurReceipt").Rows(0)("SupplierInvoiceDate"), "dd-MMM-yyyy")
                        End If
                        If Not IsDBNull(ds.Tables("PurReceipt").Rows(0)("StockPointID")) Then
                            ' cboStockPoint.SelectedValue = ds.Tables("PurReceipt").Rows(0)("StockPointID")
                            DBAC.sb_SelectIn_AddList(cboStockPoint, ds.Tables("PurReceipt").Rows(0)("StockPointName"), ds.Tables("PurReceipt").Rows(0)("StockPointID"))
                            hidStockPoint.Value = ds.Tables("PurReceipt").Rows(0)("StockPointID")
                            cboStockPoint.Enabled = False
                        End If
                        If Not IsDBNull(ds.Tables("PurReceipt").Rows(0)("Remarks")) Then
                            txtRemarks.Text = ds.Tables("PurReceipt").Rows(0)("Remarks")
                        End If

                        If Not IsDBNull(ds.Tables("PurReceipt").Rows(0)("IsGST")) Then
                            bolisGST = ds.Tables("PurReceipt").Rows(0)("IsGST")
                            If bolisGST = True Then
                                chkGST.Checked = True
                                chkGST.Enabled = False
                                cboTax.Enabled = False
                                chkVat.Enabled = False
                                chkVat.Checked = False
                                'pnlIsvat.Style.Add("display", "table-cell")
                            Else
                                chkGST.Checked = False
                                'pnlIsvat.Style.Add("display", "table-cell")
                                chkGST.Enabled = False
                            End If
                        End If

                        If Not IsDBNull(ds.Tables("PurReceipt").Rows(0)("IsVat")) Then
                            bolisvat = ds.Tables("PurReceipt").Rows(0)("IsVat")
                            If bolisvat = True Then
                                chkGST.Checked = False
                                chkGST.Enabled = False
                                chkVat.Checked = True
                                chkVat.Enabled = True
                                'pnlIsvat.Style.Add("display", "table-cell")
                                'chkGST.Checked = False
                                cboTax.Enabled = False
                            Else
                                If chkGST.Checked = False Then
                                    'pnlIsvat.Style.Add("display", "table-cell")
                                    If Not IsDBNull(ds.Tables("PurReceipt").Rows(0)("Taxid")) And ds.Tables("PurReceipt").Rows(0)("Taxid") <> "-1" Then
                                        DBAC.sb_SelectIn_AddList(cboTax, ds.Tables("PurReceipt").Rows(0)("TaxName"), ds.Tables("PurReceipt").Rows(0)("Taxid"))
                                        'cboTax.SelectedValue = ds.Tables("PurReceipt").Rows(0)("Taxid")
                                    End If
                                    cboTax.Enabled = True
                                    chkVat.Checked = False
                                    chkVat.Enabled = True
                                    chkGST.Enabled = False
                                End If
                            End If
                        End If

                        If Not IsDBNull(ds.Tables("PurReceipt").Rows(0)("TaxExtra")) Then
                            Dim bolExTax As Boolean = ds.Tables("PurReceipt").Rows(0)("TaxExtra")
                            If bolExTax = True Then
                                chkExcTax.Checked = True
                            Else
                                chkExcTax.Checked = False
                            End If
                        End If
                        If Not IsDBNull(ds.Tables("PurReceipt").Rows(0)("IsCapitalGoods")) Then
                            Dim bolCapGoods As Boolean = ds.Tables("PurReceipt").Rows(0)("IsCapitalGoods")
                            If bolCapGoods = True Then
                                chkCapGoods.Checked = True
                            Else
                                chkCapGoods.Checked = False
                            End If
                        End If

                        If Not IsDBNull(ds.Tables("PurReceipt").Rows(0)("GSTSchemeID")) Then
                            DBAC.sb_SelectIn_AddList(cboGSTScheme, ds.Tables("PurReceipt").Rows(0)("GSTScheme"), ds.Tables("PurReceipt").Rows(0)("GSTSchemeID"))
                            ' cboAgainst.SelectedValue = ds.Tables("PurReceipt").Rows(0)("Against")
                            cboGSTScheme.Enabled = False

                            'If ds.Tables("PurReceipt").Rows(0)("GSTSchemeID") = 3 Or ds.Tables("PurReceipt").Rows(0)("GSTSchemeID") = 2 Or ds.Tables("PurReceipt").Rows(0)("GSTSchemeID") = 4 Then
                            '    chkExcTax.Enabled = False
                            'Else
                            '    chkExcTax.Enabled = True
                            'End If
                        End If

                        If Not IsDBNull(ds.Tables("PurReceipt").Rows(0)("Against")) Then
                            DBAC.sb_SelectIn_AddList(cboAgainst, ds.Tables("PurReceipt").Rows(0)("AgainstName"), ds.Tables("PurReceipt").Rows(0)("Against"))
                            ' cboAgainst.SelectedValue = ds.Tables("PurReceipt").Rows(0)("Against")
                            cboAgainst.Enabled = False
                        End If
                        btnSearch.Style.Add("display", "none")
                        btnnew.Style.Add("display", "none")
                        btnImportedInwPrint.Style.Add("display", "table-cell")
                        BtnManageimg.Style.Add("display", "table-cell")
                        BtnBarcodeprint.Style.Add("display", "table-cell")

                        If Not IsDBNull(ds.Tables("PurReceipt").Rows(0)("BranchID")) Then
                            If CInt(Session("BranchID")) <> CInt(ds.Tables("PurReceipt").Rows(0)("BranchID")) Then
                                pnlAMDVC.Style.Add("display", "none")
                            End If
                        End If
                        If Not IsDBNull(ds.Tables("PurReceipt").Rows(0)("Year")) Then
                            If (CInt(ds.Tables("PurReceipt").Rows(0)("Year")) <> CInt(Session("FinYear"))) Then
                                pnlAMDVC.Style.Add("display", "none")
                            End If
                        End If

                        If Not IsDBNull(ds.Tables("PurReceipt").Rows(0)("Audited")) Then
                            If ds.Tables("PurReceipt").Rows(0)("Audited") = 1 Then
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

                        If Not IsDBNull(ds.Tables("PurReceipt").Rows(0)("PurchaseVoucherType")) Then
                            cboPurchaseType.SelectedValue = ds.Tables("PurReceipt").Rows(0)("PurchaseVoucherType")
                            cboPurchaseType.Enabled = False
                        End If
                        If cboPurchaseType.SelectedValue = 2 Then
                            If Not IsDBNull(ds.Tables("PurReceipt5").Rows(0)("SaleID")) Then
                                hid_SaleID.Value = ds.Tables("PurReceipt5").Rows(0)("SaleID")
                            End If
                            If Not IsDBNull(ds.Tables("PurReceipt5").Rows(0)("No")) Then
                                hid_SaleNo.Value = ds.Tables("PurReceipt5").Rows(0)("No")
                            End If
                            If Not IsDBNull(ds.Tables("PurReceipt5").Rows(0)("CustomerID")) Then
                                usrctrlCustomer.UsrCtrlValue = ds.Tables("PurReceipt5").Rows(0)("CustomerID")
                                hid_CustomerID.Value = ds.Tables("PurReceipt5").Rows(0)("CustomerID")
                            End If
                            If Not IsDBNull(ds.Tables("PurReceipt5").Rows(0)("CustomerName")) Then
                                usrctrlCustomer.UsrCtrlText = ds.Tables("PurReceipt5").Rows(0)("CustomerName")
                            End If
                            If Not IsDBNull(ds.Tables("PurReceipt5").Rows(0)("SaleType")) Then
                                cboInvoiceType.SelectedValue = ds.Tables("PurReceipt5").Rows(0)("SaleType")
                            End If
                            If Not IsDBNull(ds.Tables("PurReceipt5").Rows(0)("SalesExecutiveID")) Then
                                ExecutiveSearch.UsrCtrlValue = ds.Tables("PurReceipt5").Rows(0)("SalesExecutiveID")
                            End If
                            If Not IsDBNull(ds.Tables("PurReceipt5").Rows(0)("ExecutiveName")) Then
                                ExecutiveSearch.UsrCtrlText = ds.Tables("PurReceipt5").Rows(0)("ExecutiveName")
                            End If

                            If Not IsDBNull(ds.Tables("PurReceipt5").Rows(0)("SaleTaxID")) Then
                                hid_SaleTaxID.Value = ds.Tables("PurReceipt5").Rows(0)("SaleTaxID")
                            End If

                            usrctrlCustomer.UsrCtrlEnabled = False
                            usrctrlCustomer.UsrCtrl_AcceptChanges()
                            ExecutiveSearch.UsrCtrlEnabled = False
                            ExecutiveSearch.UsrCtrl_AcceptChanges()

                            'chkVat.Checked = False
                            'chkVat.Enabled = False
                            'cboTax.Enabled = True
                            'pnlVAT.Update()
                            pnlE1sales.Style.Add("display", "table-cell")
                            pnlE1PurSales.Update()
                            FIFTHLEVEL.Visible = False
                            pnlOTherCharges.Update()
                            If Not Page.IsPostBack Then
                                Session("SessE1SalDetailID" & "_" & hidGID.Value) = ""
                            End If

                            Dim btnupdate As HtmlInputButton = CType(AMDVC.FindControl("btnMod"), HtmlInputButton)
                            btnupdate.Disabled = True
                            cboTax.Enabled = False
                            cboInvoiceType.Enabled = False
                            cboType.Enabled = False
                        End If

                        Dim strCustAddress As String = ""
                        strCustAddress = ds.Tables("PurReceipt").Rows(0)("Address1")
                        strCustAddress += IIf(ds.Tables("PurReceipt").Rows(0)("Address2") = "", "", Chr(13) & ds.Tables("PurReceipt").Rows(0)("Address2"))
                        strCustAddress += IIf(ds.Tables("PurReceipt").Rows(0)("City") = "", "", Chr(13) & ds.Tables("PurReceipt").Rows(0)("City"))
                        strCustAddress += IIf(ds.Tables("PurReceipt").Rows(0)("Pincode") = "", "", " - " & ds.Tables("PurReceipt").Rows(0)("Pincode"))
                        strCustAddress += IIf(ds.Tables("PurReceipt").Rows(0)("StateName") = "", "", Chr(13) & ds.Tables("PurReceipt").Rows(0)("StateName"))
                        strCustAddress += Chr(13) & ds.Tables("PurReceipt").Rows(0)("GST")
                        txtAddress.Text = strCustAddress

                    End If
                End If
            End If
            'Session("sessionPopUpQuery") = " supplierid =" & hidSid.Value & " and tm.branchid=" & Session("branchid")
            Session("sessionPopUpQuery") = " supplierid =" & usrctrlSupplier.UsrCtrlValue & " and tm.branchid=" & Session("branchid")

            If Not IsPostBack Then
                LastVoucherNo(sender, e)
            End If

            '  UpdatePanelCtrl.Update()
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Protected Sub loadDropdown()
        Try
            'If Not ds Is Nothing Then
            '    If (ds.Tables("mTaxes").Rows.Count > 0) Then
            '        DBAC.sb_SelectInAssign(cboTax, "Name", "TaxID", ds.Tables("mTaxes"))
            '    End If
            '    If (ds.Tables("mStockPoints").Rows.Count > 0) Then
            '        DBAC.sb_SelectInAssign(cboStockPoint, "Name", "StockPointID", ds.Tables("mStockPoints"))
            '    End If
            '    If (ds.Tables("OthCharge").Rows.Count > 0) Then
            '        DBAC.sb_SelectInAssign(cboOthercharges, "Name", "OtherChargeID", ds.Tables("OthCharge"))
            '    End If
            'End If
            ' If Not ds Is Nothing Then
            'DBAC.sb_SelectInAssign_SI(cboTax, "Name", "TaxID", ds.Tables("mTaxes"))
            ' DBAC.sb_SelectInAssign_SI(cboStockPoint, "Name", "StockPointID", ds.Tables("mStockPoints"))
            ' DBAC.sb_SelectInAssign_SI(cboOthercharges, "Name", "OtherChargeID", ds.Tables("OthCharge"))
            ' End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
  
    Sub gridctrclear()
        Try
            'btnOtherGridAdd.Visible = True
            'btnOtherGridUpdate.Visible = False
            'cboOthercharges.SelectedValue = "-1"
            'txtAmount.Text = ""
            'lblerr.Text = ""
            intind = 0
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    
    'Protected Sub grdOthercharge_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles grdOthercharge.RowCommand
    '    Try
    '        intind = e.CommandArgument
    '        dt = CType(Session("DT_OthCharge"), System.Data.DataTable)
    '        If e.CommandName = "Select" Then
    '            cboOthercharges.SelectedValue = dt.Rows(intind)("otherchargesid")
    '            txtAmount.Text = dt.Rows(intind)("OtherAmount")
    '            btnOtherGridAdd.Visible = False
    '            btnOtherGridUpdate.Visible = True
    '        ElseIf e.CommandName = "Delete" Then
    '            If dt.Rows(intind)("PurchaseReceiptOtherID") <> 0 Then
    '                hidOtherDelete.Value += CType(dt.Rows(intind)("PurchaseReceiptOtherID"), String) & ","
    '            End If
    '            dt.Rows(intind).Delete()
    '            dt.AcceptChanges()
    '            Session("DT_OthCharge") = dt
    '            grdOthercharge.DataSource = dt
    '            grdOthercharge.DataBind()
    '            Session("DT_OthDelete") = hidOtherDelete.Value
    '            'THIRDLEVEL.LoadTaxGrid()
    '            CalculateTotals()
    '        End If
    '    Catch ex As Exception
    '        CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
    '    End Try
    'End Sub

    'Protected Sub btnOtherGridAdd_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    '    Try
    '        dt = CType(Session("DT_OthCharge"), System.Data.DataTable)
    '        Dim dr As DataRow
    '        If Not dt Is Nothing Then
    '            dr = dt.NewRow
    '            For inti = 1 To dt.Rows.Count
    '                If cboOthercharges.SelectedItem.Value = dt.Rows(inti - 1).Item("OtherChargesId") Then
    '                    Call gridctrclear()
    '                    lblerr.Text = "Item - Duplicate"
    '                    Exit Sub
    '                End If
    '            Next
    '            dr("OtherChargesId") = cboOthercharges.SelectedItem.Value 'OtherChargesId
    '            dr("OtherCharges") = cboOthercharges.SelectedItem.Text
    '            dr("OtherAmount") = txtAmount.Text
    '            dr("PurchaseReceiptOtherID") = 0
    '            dr("ICURRENT_AMD") = "I"
    '            dt.Rows.Add(dr)
    '        End If
    '        dt.AcceptChanges()
    '        Session("DT_OthCharge") = dt
    '        grdOthercharge.DataSource = dt
    '        grdOthercharge.DataBind()
    '        'THIRDLEVEL.LoadTaxGrid()
    '        CalculateTotals()
    '        Call gridctrclear()
    '    Catch ex As Exception
    '        CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
    '    End Try
    'End Sub
    'Protected Sub btnOtherGridUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    '    Try
    '        CalculateTotals()
    '        dt = CType(Session("DT_OthCharge"), System.Data.DataTable)
    '        If Not dt Is Nothing Then
    '            dt.Rows(intind)("OtherAmount") = txtAmount.Text
    '            dt.Rows(intind)("ICURRENT_AMD") = "U"
    '        End If
    '        dt.AcceptChanges()
    '        Session("DT_OthCharge") = dt
    '        grdOthercharge.DataSource = dt
    '        grdOthercharge.DataBind()
    '        'THIRDLEVEL.LoadTaxGrid()
    '        CalculateTotals()
    '        Call gridctrclear()
    '    Catch ex As Exception
    '        CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
    '    End Try
    'End Sub
    'Protected Sub grdOthercharge_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles grdOthercharge.RowDeleting

    'End Sub

    'Protected Sub btnOtherGridReset_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnOtherGridReset.Click
    '    gridctrclear()
    'End Sub

    Protected Sub cboTax_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboTax.SelectedIndexChanged

    End Sub

    Protected Sub chkVat_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkVat.CheckedChanged

    End Sub

    Protected Sub HidChangeIndex_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs)

    End Sub
    Protected Sub sb_vattax(ByVal sender As Object, ByVal e As System.EventArgs) Handles Hidvat_tax.ValueChanged
        ''UpdatePanelSecond.Update()
        'If Hid_ChangeIndex.Value = "1" Then
        '    THIRDLEVEL.LoadTaxGrid()
        'Else : Hid_ChangeIndex.Value = "2"
        '    THIRDLEVEL.LoadTaxGrid()
        'End If
        'shan
        'If Not Session("purRectax") Is Nothing Then
        '    Dim dttax As DataTable = CType(Session("purRectax"), DataTable)
        '    dttax.Rows.Clear()
        '    dttax.AcceptChanges()
        '    Session("purRectax") = dttax
        'End If

        If chkGST.Checked = False And chkVat.Checked = True Then
            chkVat.Checked = True
            chkVat.Enabled = True
            cboTax.Enabled = False
            'cboTax.SelectedItem.Value = "0"
            uplVat.Update()
        End If

        Dim dt As DataTable = CType(Session("SessPurReceipt" & "_" & hidGID.Value), DataTable)

        THIRDLEVEL.LoadTaxGrid()
        THIRDLEVEL.HideCol()
    End Sub

    Protected Sub sb_hidChkStatus(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidChkStatus.ValueChanged
        Dim dt As DataTable = CType(Session("SessPurReceipt" & "_" & hidGID.Value), DataTable)
        Dim dr() As DataRow
        dr = dt.Select("ICURRENT_AMD<>'X'")
        'If dr.Length > 0 Then
        THIRDLEVEL.HideCol()
        FIFTHLEVEL.loadTaxDropdown()
        'End If
        
    End Sub

    Protected Sub sb_DisplayCol()
        Try
            
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Protected Sub sb_seeclear(ByVal sender As Object, ByVal e As System.EventArgs) Handles Hid_against.ValueChanged
        Try
            '   Dim obj As Object
            If Hidid.Value = "0" Or Hidid.Value = "" Then

                Dim dt As System.Data.DataTable
                'HttpContext.Current.Session("purreceipttflag") = Nothing
                If Not (Session("SessPurReceipt" & "_" & hidGID.Value) Is Nothing) Then
                    dt = CType(Session("SessPurReceipt" & "_" & hidGID.Value), DataTable)
                    dt.Rows.Clear()
                    dt.AcceptChanges()
                    Session("SessPurReceipt" & "_" & hidGID.Value) = dt
                End If
                Me.THIRDLEVEL.gridFill()

            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Public Sub sessionclear(ByVal sender As Object, ByVal e As EventArgs) Handles hid_SessionClear.ValueChanged
        Try
            Dim gv As GridView, obj As Object
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            HttpContext.Current.Session("SessPurReceiptID" & "_" & hidGID.Value) = Nothing
            
            If Not (Session("SessPurReceipt" & "_" & hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessPurReceipt" & "_" & hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessPurReceipt" & "_" & hidGID.Value) = dt
            End If
            If Not (Session("PurRep_OthCharge" & "_" & hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("PurRep_OthCharge" & "_" & hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("PurRep_OthCharge" & "_" & hidGID.Value) = dt
            End If
            If Not (Session("purRectax" & "_" & hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("purRectax" & "_" & hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("purRectax" & "_" & hidGID.Value) = dt
            End If
            If Not (Session("PurRep_OthExpenses" & "_" & hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("PurRep_OthExpenses" & "_" & hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("PurRep_OthExpenses" & "_" & hidGID.Value) = dt
            End If

            Session("DT_PurReceiptSerialNoID" & "_" & hidGID.Value) = Nothing
            Session("PurserialSummaryDelFlag" & "_" & hidGID.Value) = Nothing

            If Not (Session("DT_PurReceiptSerialNo" & "_" & hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("DT_PurReceiptSerialNo" & "_" & hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("DT_PurReceiptSerialNo" & "_" & hidGID.Value) = dt

                grdSerialNo.DataSource = dt
                grdSerialNo.DataBind()
            End If

            pnlSerialNo.Style.Add("display", "none")
            lblQtyErrMsg.Text = ""
            upnlSerialNo.Update()

            If Not (Session("DT_PurReceiptSNoSummary" & "_" & hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("DT_PurReceiptSNoSummary" & "_" & hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("DT_PurReceiptSNoSummary" & "_" & hidGID.Value) = dt

                grdSNOSummary.DataSource = dt
                grdSNOSummary.DataBind()
            End If
            upnlSNOSummary.Update()

            hidSupplierStateID.Value = 0

            chkVat.Checked = False
            cboType.Enabled = True
            cboInvoiceType.Enabled = True
            gvTax.DataSource = Session("purRectax" & "_" & hidGID.Value)
            gvTax.DataBind()
            pnltax.Update()

            lblTax.Style.Add("display", "none")
            upnlTax.Update()


            obj = FIFTHLEVEL.FindControl("SECONDLEVEL") ' resetting other charges grid
            obj.bolHeaderFlag = False
            obj.GridView_DataBind()
            obj.GridHeader()
            gv = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            gv.FooterRow.Visible = False
            gv.Rows(0).Visible = False

            obj = SIXTHLEVEL.FindControl("SECONDLEVEL") ' resetting other charges grid
            obj.bolHeaderFlag = False
            obj.GridView_DataBind()
            obj.GridHeader()
            gv = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            gv.FooterRow.Visible = False
            gv.Rows(0).Visible = False

            'If Hidid.Value <> 0 Then
            '    cboTax.SelectedItem.Value = "-1"
            '    pnltax.Update()
            'End If

            Me.THIRDLEVEL.gridFill()
            Me.FIFTHLEVEL.gridFill()
            FIFTHLEVEL.loadDropdown()
            Me.SIXTHLEVEL.gridFill()
            SIXTHLEVEL.loadDropdown()
            ImgBtnItem.ImageUrl = Nothing
            Hvrimg.Src = Nothing
            ImgBtnItem.Visible = False
            DivIMG.Visible = False
            UplImage.Update()
            DivPDF.Visible = False
            UpnlPdf.Update()
            ImgBtnItem.Style.Add("display", "none")
            CalculateTotals()
            hidmode.Value = "0"

            UpdatePanelCtrl.Update()
            Me.THIRDLEVEL.sb_ctrlEnable()
            
            'ScriptManager1.SetFocus(usrctrlSupplier.FindControl("txtsearch"))
            FIFTHLEVEL.sb_ctrlEnable()
            SIXTHLEVEL.sb_ctrlEnable()


            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            Dim strparam As String

            strparam = DBAC.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
            ArSQL.Add("USP_S_50084_BranchStockPoint")
            ArTblNm.Add("mStockPoints")
            ArParam.Add(strparam)

            strparam = DBAC.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, ModuleRights.ModuleOptions.PO, 0)
            ArParam.Add(strparam)
            ArSQL.Add("SP_00425_Options")
            ArTblNm.Add("AG")

            strparam = ""
            ArParam.Add(strparam)
            ArSQL.Add("USP_00425_Options")
            ArTblNm.Add("UOM")

            strparam = ""
            ArParam.Add(strparam)
            ArSQL.Add("SP_20367_S_GSTSchemeStatus")
            ArTblNm.Add("GSTScheme")

            ds = DBAC.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            If Not ds Is Nothing Then
                DBAC.sb_SelectInAssign_SI(cboStockPoint, "Name", "StockPointID", ds.Tables("mStockPoints"))
            End If

            If ds.Tables("AG").Rows.Count > 0 Then
                If ds.Tables("AG").Rows(0)("Value").ToString.ToLower = "not required" Then
                    cboAgainst.SelectedValue = "1"
                    cboAgainst.Enabled = False
                ElseIf ds.Tables("AG").Rows(0)("Value").ToString.ToLower = "compulsory" Then
                    cboAgainst.SelectedValue = "2"
                    cboAgainst.Enabled = False
                    btnnew.Value = "View"
                ElseIf ds.Tables("AG").Rows(0)("Value").ToString.ToLower = "optional" Then
                    cboAgainst.Enabled = True
                    cboAgainst.SelectedValue = "1"
                End If
            End If

            If ds.Tables("UOM").Rows.Count > 0 Then
                hidUomConversion.Value = ds.Tables("UOM").Rows(0)("UomCnVersion")
            End If

            If ds.Tables("GSTScheme").Rows.Count > 0 Then
                If ds.Tables("GSTScheme").Rows(0)("Value") = 1 Then
                    cboGSTScheme.Enabled = True
                Else
                    cboGSTScheme.Enabled = False
                End If

            End If

            pnlAgainst.Update()
            ScriptManager1.SetFocus(usrctrlSupplier.FindControl("txtsearch"))
            Hidid.Value = "0"

            If cboStockPoint.Items.Count > 2 Then
                If Not IsDBNull(ds.Tables("mStockPoints").Rows(0)("BranchID")) Then
                    Dim i As Integer = 0
                    For Each row As DataRow In ds.Tables("mStockPoints").Rows
                        Dim SID As Integer = CInt(row("BranchID"))
                        i += 1
                        If SID > 0 Then
                            cboStockPoint.SelectedIndex = i
                            cboStockPoint.Enabled = True
                            Exit For
                        Else
                            cboStockPoint.SelectedIndex = "-1"
                            cboStockPoint.Enabled = True
                        End If
                    Next
                End If
            Else
                cboStockPoint.Enabled = True
                cboStockPoint.SelectedIndex = "1"
            End If


            'If cboTax.Items.Count = 2 Then
            '    cboTax.SelectedIndex = "1"
            '    UpdatePanelSecond.Update()
            'End If
            'HttpContext.Current.Session("PurRep_OthCharge") = Nothing
            'HttpContext.Current.Session("purreceipttflag") = Nothing

            Session("SessE1SalDetailID" & "_" & hidGID.Value) = ""
            If Not (Session("E1Sales" & "_" & hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("E1Sales" & "_" & hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("E1Sales" & "_" & hidGID.Value) = dt
            End If

            chkGST.Checked = True
            chkGST.Enabled = True
            chkVat.Checked = False
            chkVat.Enabled = False
            cboTax.Enabled = False

            'pnlIsvat.Style.Add("display", "none")
            uplGST.Update()
            uplVat.Update()
            pnlstockpoint.Update()
            gvwE1Sales.DataSource = dt
            gvwE1Sales.DataBind()
            pnlE1SalGrid.Update()
            sb_VoucherType(sender, e)
            LastVoucherNo(sender, e)
            btnBarcode.Style.Add("display", "none")
            btnImportedInwPrint.Style.Add("display", "none")
            BtnManageimg.Style.Add("display", "none")
            BtnBarcodeprint.Style.Add("display", "none")

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Public Sub sb_supplierSelect(ByVal sender As Object, ByVal e As EventArgs) Handles hidSupplierSelect.ValueChanged
        Try
            Dim gv As GridView, obj As Object
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            HttpContext.Current.Session("SessPurReceiptID" & "_" & hidGID.Value) = Nothing

            If Not (Session("SessPurReceipt" & "_" & hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessPurReceipt" & "_" & hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessPurReceipt" & "_" & hidGID.Value) = dt
            End If
            If Not (Session("PurRep_OthCharge" & "_" & hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("PurRep_OthCharge" & "_" & hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("PurRep_OthCharge" & "_" & hidGID.Value) = dt
            End If
            If Not (Session("purRectax" & "_" & hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("purRectax" & "_" & hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("purRectax" & "_" & hidGID.Value) = dt
            End If
            If Not (Session("PurRep_OthExpenses" & "_" & hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("PurRep_OthExpenses" & "_" & hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("PurRep_OthExpenses" & "_" & hidGID.Value) = dt
            End If
            'chkVat.Checked = False
            cboType.Enabled = True
            cboInvoiceType.Enabled = True
            obj = FIFTHLEVEL.FindControl("SECONDLEVEL")
            obj.bolHeaderFlag = False
            obj.GridView_DataBind()
            obj.GridHeader()
            gv = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            gv.FooterRow.Visible = False
            gv.Rows(0).Visible = False

            obj = SIXTHLEVEL.FindControl("SECONDLEVEL")
            obj.bolHeaderFlag = False
            obj.GridView_DataBind()
            obj.GridHeader()
            gv = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            gv.FooterRow.Visible = False
            gv.Rows(0).Visible = False

            Me.THIRDLEVEL.gridFill()
            Me.FIFTHLEVEL.gridFill()
            FIFTHLEVEL.loadDropdown()
            Me.SIXTHLEVEL.gridFill()
            SIXTHLEVEL.loadDropdown()

            CalculateTotals()
            hidmode.Value = "0"

            lblTax.Style.Add("display", "none")
            upnlTax.Update()

            UpdatePanelCtrl.Update()
            Me.THIRDLEVEL.sb_ctrlEnable()


            FIFTHLEVEL.sb_ctrlEnable()
            SIXTHLEVEL.sb_ctrlEnable()


            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            Dim strparam As String

            strparam = DBAC.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
            ArSQL.Add("sp_s_00396_MasPurReceiptStock")
            ArTblNm.Add("mStockPoints")
            ArParam.Add(strparam)

            strparam = DBAC.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, ModuleRights.ModuleOptions.PO, 0)
            ArParam.Add(strparam)
            ArSQL.Add("SP_00425_Options")
            ArTblNm.Add("AG")

            strparam = ""
            ArParam.Add(strparam)
            ArSQL.Add("USP_00425_Options")
            ArTblNm.Add("UOM")

            strparam = DBAC.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidSupplierID.Value, 0)
            ArParam.Add(strparam)
            ArSQL.Add("SP_20358_S_SupplierState")
            ArTblNm.Add("State")

            ds = DBAC.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            If Not ds Is Nothing Then
                DBAC.sb_SelectInAssign_SI(cboStockPoint, "Name", "StockPointID", ds.Tables("SP"))
            End If

            'If ds.Tables("AG").Rows.Count > 0 Then
            '    If ds.Tables("AG").Rows(0)("Value").ToString.ToLower = "not required" Then
            '        cboAgainst.SelectedValue = "1"
            '        cboAgainst.Enabled = False
            '    ElseIf ds.Tables("AG").Rows(0)("Value").ToString.ToLower = "compulsory" Then
            '        cboAgainst.SelectedValue = "2"
            '        cboAgainst.Enabled = False
            '        btnnew.Value = "View"
            '    ElseIf ds.Tables("AG").Rows(0)("Value").ToString.ToLower = "optional" Then
            '        cboAgainst.Enabled = True
            '        cboAgainst.SelectedValue = "1"
            '    End If
            'End If

            'If hidSupplierID.Value <> "" Then
            '    btnnew.Value = "View"
            'Else
            '    btnnew.Value = "New"
            'End If

            If ds.Tables("UOM").Rows.Count > 0 Then
                hidUomConversion.Value = ds.Tables("UOM").Rows(0)("UomCnVersion")
            End If

            If ds.Tables("State").Rows.Count > 0 Then
                hidSupplierStateID.Value = ds.Tables("State").Rows(0)("StateID")
                pnlHidden.Update()
            End If

            pnlAgainst.Update()
            Hidid.Value = "0"
            If cboStockPoint.Items.Count = 2 Then
                cboStockPoint.SelectedIndex = "1"
                pnlstockpoint.Update()
            End If

            Session("SessE1SalDetailID" & "_" & hidGID.Value) = ""
            If Not (Session("E1Sales" & "_" & hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("E1Sales" & "_" & hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("E1Sales" & "_" & hidGID.Value) = dt
            End If
            gvwE1Sales.DataSource = dt
            gvwE1Sales.DataBind()
            pnlE1SalGrid.Update()
            sb_VoucherType(sender, e)
            LastVoucherNo(sender, e)
            btnBarcode.Style.Add("display", "none")
            btnImportedInwPrint.Style.Add("display", "none")
            ScriptManager1.SetFocus(cboStockPoint)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub


    Sub sb_Rights()
        Try
            If (ds.Tables("ModulesUserRights").Rows.Count > 0) Then
                DBAC.ModuleName = ds.Tables("ModulesUserRights").Rows(0)("Name")
                Me.Title = ds.Tables("ModulesUserRights").Rows(0)("PageTitle")
            End If
            If (Session("isSupervisor") = False) Then
                If (ds.Tables("ModulesUserRights1").Rows.Count = 0 And ds.Tables("ModulesUserRights2").Rows.Count = 0) Then
                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                End If
            End If

            Dim HidRights As HiddenField = CType(AMDVC.FindControl("hid_Rights"), HiddenField)
            HidRights.Value = DBAC.fn_Get2DTString(ds.Tables("ModulesUserRights"), ds.Tables("ModulesUserRights1"), ds.Tables("ModulesUserRights2"), Session("isSupervisor"))
            Dim strRights As String = HidRights.Value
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
            If (arRights(5).ToLower = "y") Then
                hidqtyoverridable.Value = "1"
            Else
                hidqtyoverridable.Value = "0"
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
        Try
            DBAC.ModuleId = ModuleRights.ModuleEnumtype.PURCHASERECEIPT
            hid_ModID.Value = DBAC.ModuleId
            Dim strpath As String = Request.CurrentExecutionFilePath.ToString
            DBAC.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_loadGrid(ByVal sender As Object, ByVal e As EventArgs) Handles hidGridFill.ValueChanged
        Try
            Me.THIRDLEVEL.gridFill()
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Protected Sub btnPrint_Click(ByVal sender As Object, ByVal e As System.EventArgs)

    End Sub
    Public Sub CalculateTotals()
        Try
            Dim PurReceipt As PurchaseReceipt = New PurchaseReceipt
            PurReceipt.GetParentObj(Me.THIRDLEVEL.Parent)
            PurReceipt.CalculateTotals()
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    'E1 Sales Nathan - 23-Dec-2009
    Private Sub sb_VoucherType(ByVal sender As Object, ByVal e As EventArgs) Handles hid_VoucherType.ValueChanged
        Try

            If Not (Session("SessPurReceipt" & "_" & hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessPurReceipt" & "_" & hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessPurReceipt" & "_" & hidGID.Value) = dt
            End If
            If Not (Session("PurRep_OthCharge" & "_" & hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("PurRep_OthCharge" & "_" & hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("PurRep_OthCharge" & "_" & hidGID.Value) = dt
            End If
            If Not (Session("purRectax" & "_" & hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("purRectax" & "_" & hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("purRectax" & "_" & hidGID.Value) = dt
            End If

            If cboPurchaseType.SelectedValue = 1 Then
                'cboType.Enabled = True
                'chkVat.Checked = True
                'chkVat.Enabled = True
                'cboTax.Enabled = False
                'cboTax.SelectedValue = "-1"
                'pnlVAT.Update()
                pnlE1sales.Style.Add("display", "none")
                pnlE1PurSales.Update()
                FIFTHLEVEL.Visible = True
                pnlOTherCharges.Update()
            Else
                'chkVat.Checked = False
                'chkVat.Enabled = False
                'cboTax.Enabled = True
                'pnlVAT.Update()
                Dim dtE1Sales As New DataTable
                Dim dcPartNumber As New DataColumn("PartNumber")
                Dim dcItem As New DataColumn("ItemName")
                Dim dcItemID As New DataColumn("ItemID")
                Dim dcRate As New DataColumn("Rate")
                Dim dcQty As New DataColumn("Qty")
                Dim dcAmount As New DataColumn("Amount")
                Dim dcTaxID As New DataColumn("TaxID")
                Dim dcRateType As New DataColumn("RateType")
                Dim dcCostPrice As New DataColumn("CostPrice")
                Dim dcPurchaseReceiptID As New DataColumn("PurchaseReceiptID")
                Dim dcPurchaseReceiptDetailID As New DataColumn("PurchaseReceiptDetailID")
                Dim dcSalesDetailID As New DataColumn("SalesDetailID")
                Dim dcscale As New DataColumn("scale")
                Dim ICURRENT_AMD As New DataColumn("ICURRENT_AMD")
                dtE1Sales.Columns.Add(dcPartNumber)
                dtE1Sales.Columns.Add(dcItem)
                dtE1Sales.Columns.Add(dcItemID)
                dtE1Sales.Columns.Add(dcRate)
                dtE1Sales.Columns.Add(dcQty)
                dtE1Sales.Columns.Add(dcAmount)
                dtE1Sales.Columns.Add(dcTaxID)
                dtE1Sales.Columns.Add(dcRateType)
                dtE1Sales.Columns.Add(dcCostPrice)
                dtE1Sales.Columns.Add(dcPurchaseReceiptID)
                dtE1Sales.Columns.Add(dcPurchaseReceiptDetailID)
                dtE1Sales.Columns.Add(dcSalesDetailID)
                dtE1Sales.Columns.Add(dcscale)
                dtE1Sales.Columns.Add(ICURRENT_AMD)
                Session("E1Sales" & "_" & hidGID.Value) = dtE1Sales
                pnlE1sales.Style.Add("display", "table-cell")
                pnlE1PurSales.Update()
                FIFTHLEVEL.Visible = False
                pnlOTherCharges.Update()
            End If
            THIRDLEVEL.gridFill()
            FIFTHLEVEL.gridFill()
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Private Sub sb_E1SalesGrid(ByVal sender As Object, ByVal e As EventArgs) Handles hid_E1SalesGrid.ValueChanged
        Try
            If Not HttpContext.Current.Session("E1Sales" & "_" & hidGID.Value) Is Nothing Then
                Dim dtE1salGvw As DataTable = CType(HttpContext.Current.Session("E1Sales" & "_" & hidGID.Value), DataTable)
                Dim intIndex As Integer
                For intIndex = 0 To gvwE1Sales.Rows.Count - 1
                    Dim txtRate As TextBox = CType(gvwE1Sales.Rows(intIndex).FindControl("txtRate"), TextBox)
                    If txtRate.Text = "" Then
                        txtRate.Text = "0"
                    End If
                    dtE1salGvw.Rows(intIndex)("Rate") = Format(CDbl(txtRate.Text), "F")
                    dtE1salGvw.Rows(intIndex)("Amount") = Format(CDbl(txtRate.Text) * CDbl(dtE1salGvw.Rows(intIndex)("Qty")), "F")
                Next
                dtE1salGvw.AcceptChanges()
                HttpContext.Current.Session("E1Sales" & "_" & hidGID.Value) = dtE1salGvw
                gvwE1Sales.DataSource = dtE1salGvw

                Dim strTotalQty As Double = "0"
                Dim strTotalAmount As Double = "0"
                For intIndex = 0 To dtE1salGvw.Rows.Count - 1
                    strTotalQty = strTotalQty + CDbl(dtE1salGvw.Rows(intIndex)("Qty"))
                    strTotalAmount = strTotalAmount + CDbl(dtE1salGvw.Rows(intIndex)("Amount"))
                Next
                If dtE1salGvw.Rows.Count = 0 Then
                    gvwE1Sales.FooterRow.Visible = False
                Else
                    gvwE1Sales.FooterRow.Visible = True
                    gvwE1Sales.Columns(6).FooterText = Format(strTotalAmount, "F")
                End If

                gvwE1Sales.DataBind()
                For intIndex = 0 To gvwE1Sales.Rows.Count - 1
                    Dim txtRate As TextBox = CType(gvwE1Sales.Rows(intIndex).FindControl("txtRate"), TextBox)
                    txtRate.Text = Format(CDbl(dtE1salGvw.Rows(intIndex)("Rate")), "F")
                    If txtRate.Text = "0" Then
                        txtRate.Text = ""
                    End If
                Next
                pnlE1SalGrid.Update()
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Protected Sub gvwE1Sales_DataBinding(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvwE1Sales.DataBinding
        Try
            'If Not HttpContext.Current.Session("E1Sales") Is Nothing Then
            '    Dim dtE1salGvw As DataTable = CType(HttpContext.Current.Session("E1Sales"), DataTable)
            '    If dtE1salGvw.Rows.Count = 0 Then
            '        gvwE1Sales.FooterRow.Visible = False
            '        gvwE1Sales.Rows(0).Visible = False
            '        gvwE1Sales.DataBind()
            '    Else
            '        gvwE1Sales.FooterRow.Visible = True
            '        gvwE1Sales.Rows(0).Visible = True
            '        gvwE1Sales.DataBind()
            '    End If
            'End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Protected Sub sb_SerialNo(ByVal sender As Object, ByVal e As EventArgs) Handles HidSerialNo.ValueChanged
        Try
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
    Protected Sub sb_SNoSessionClear(ByVal sender As Object, ByVal e As EventArgs) Handles HidSNoSessionClear.ValueChanged
        Try
            Dim obj As Object
            obj = THIRDLEVEL.FindControl("SECONDLEVEL")
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txt_PONo As Usr_Ctrl_SearchListVer2
            Dim dd_POItem_PODetailId As Usr_Ctrl_SearchListVer2
            Dim txt_Item As Usr_Ctrl_SearchListVer2
            txt_PONo = CType(headerRow.FindControl("txt_PONo"), Usr_Ctrl_SearchListVer2)
            dd_POItem_PODetailId = CType(headerRow.FindControl("dd_POItem_PODetailId"), Usr_Ctrl_SearchListVer2)
            txt_Item = CType(headerRow.FindControl("txt_Item"), Usr_Ctrl_SearchListVer2)
            txt_PONo.UsrCtrlText = txt_PONo.UsrCtrlText
            txt_PONo.UsrCtrlValue = txt_PONo.UsrCtrlValue
            txt_PONo.UsrCtrlEnabled = False
            txt_PONo.UsrCtrl_AcceptChanges()
            dd_POItem_PODetailId.UsrCtrlText = dd_POItem_PODetailId.UsrCtrlText
            dd_POItem_PODetailId.UsrCtrlValue = dd_POItem_PODetailId.UsrCtrlValue
            dd_POItem_PODetailId.UsrCtrlEnabled = False
            dd_POItem_PODetailId.UsrCtrl_AcceptChanges()
            txt_Item.UsrCtrlText = txt_Item.UsrCtrlText
            txt_Item.UsrCtrlValue = txt_Item.UsrCtrlValue
            txt_Item.UsrCtrlEnabled = False
            txt_Item.UsrCtrl_AcceptChanges()

            pnlSerialNo.Style.Add("display", "none")
            upnlSerialNo.Update()

            If hid_RowStatus.Value = 0 Then
                Dim dt As DataTable
                dt = HttpContext.Current.Session("DT_PurReceiptSerialNo" & "_" & hidGID.Value)
                dt.Rows.Clear()
                dt.AcceptChanges()
                HttpContext.Current.Session("DT_PurReceiptSerialNo" & "_" & hidGID.Value) = dt
            End If

            HttpContext.Current.Session("PurserialSummaryDelFlag" & "_" & hidGID.Value) = Nothing
            Dim txtPacking As TextBox = CType(headerRow.FindControl("txt_Packing"), TextBox)
            ScriptManager1.SetFocus(txtPacking)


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

    Protected Sub sb_hidpageUnload(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidpageUnload.ValueChanged
        HttpContext.Current.Session("DT_PurReceiptSerialNoID" & "_" & hidGID.Value) = Nothing
        HttpContext.Current.Session("PurserialSummaryDelFlag" & "_" & hidGID.Value) = Nothing

        If Not (Session("DT_PurReceiptSerialNo" & "_" & hidGID.Value) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("DT_PurReceiptSerialNo" & "_" & hidGID.Value), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("DT_PurReceiptSerialNo" & "_" & hidGID.Value) = dt
        End If
        If Not (Session("DT_PurReceiptSNoSummary" & "_" & hidGID.Value) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("DT_PurReceiptSNoSummary" & "_" & hidGID.Value), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("DT_PurReceiptSNoSummary" & "_" & hidGID.Value) = dt
        End If
    End Sub

    Protected Sub hidGST_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidGST.ValueChanged
        Try
            If chkGST.Checked = True Then
                chkGST.Checked = True
                chkVat.Checked = False
                uplGST.Update()
                uplVat.Update()
            End If
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub hidOtherChargeTax_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidOtherChargeTax.ValueChanged
        Try
            FIFTHLEVEL.loadTaxDropdown()
        Catch ex As Exception

        End Try
    End Sub
    Protected Sub hidGSTScheme_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidGSTScheme.ValueChanged
        Try
            If cboGSTScheme.SelectedValue <> 1 Then
                If Not Session("purRectax" & "_" & hidGID.Value) Is Nothing Then
                    dt = CType(Session("purRectax" & "_" & hidGID.Value), System.Data.DataTable)
                    dt.Rows.Clear()
                    dt.AcceptChanges()
                    Session("purRectax" & "_" & hidGID.Value) = dt
                End If
                gvTax.DataSource = Session("purRectax" & "_" & hidGID.Value)
                gvTax.DataBind()
                pnltax.Update()
            End If

            THIRDLEVEL.gridFill()
            FIFTHLEVEL.gridFill()

        Catch ex As Exception

        End Try
    End Sub
    Public Sub ImageViewer()
        Dim MainFolderName As String
        Dim SubFolderImage As String
        Dim SubFolderThmb As String

        MainFolderName = ConfigurationManager.AppSettings("MainFolder")
        SubFolderImage = ConfigurationManager.AppSettings("SubFolderImage")
        SubFolderThmb = ConfigurationManager.AppSettings("SubFolderThumb")

        Dim strcon As String = ConfigurationManager.AppSettings("sqlConnection")
        Dim dS As New DataSet
        Dim dt As New DataTable
        Dim Path, Thmpath, FPath, imgName As String
        Path = Server.MapPath("~/")
        Dim con As SqlConnection = New SqlConnection(strcon)
        con.Open()
        Dim cmd As New SqlCommand("USP_S_PrimaryImageViewer", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@TransRefID", CInt(Hidid.Value))
        cmd.Parameters.AddWithValue("@TransModID", CInt(hid_ModID.Value))
        Dim Da As SqlDataAdapter = New SqlDataAdapter(cmd)
        Da.Fill(dS)
        If dS IsNot Nothing Then
            dt = dS.Tables(0)
            If dt.Rows.Count > 0 Then
                imgName = dt.Rows(0)("ImgName")
                For intI As Integer = 0 To dt.Rows.Count - 1
                    FPath = Path + MainFolderName + "\" + SubFolderImage + "\"
                    Dim fileStream As New FileStream(FPath + dt.Rows(intI)("ImgName"), FileMode.Create, FileAccess.ReadWrite)
                    fileStream.Write(dt.Rows(intI)("OrgImgData"), 0, dt.Rows(intI)("OrgBytLength"))
                    fileStream.Close()
                Next
                For intJ As Integer = 0 To dt.Rows.Count - 1
                    Path = Server.MapPath("~/")
                    Thmpath = Path + MainFolderName + "\" + SubFolderThmb + "\thumb_"
                    Dim fileStream As New FileStream(Thmpath + dt.Rows(intJ)("ImgName"), FileMode.Create, FileAccess.ReadWrite)
                    fileStream.Write(dt.Rows(intJ)("ThmbImgData"), 0, dt.Rows(intJ)("ThmbBytLength"))
                    fileStream.Close()
                Next
                hid_Imght.Value = dt.Rows(0)("OrgImageht")
                hid_ImgWidth.Value = dt.Rows(0)("OrgImageWidth")
                hid_PImgURL.Value = "~/" + MainFolderName + "/" + SubFolderImage + "/" + imgName
                'ImageEnlargerView.ImageUrl = hid_PImgURL.Value
                'ImgBtnItem.Visible = True
                'ImgBtnItem.ImageUrl = "~/" + MainFolderName + "/" + SubFolderThmb + "/thumb_" + imgName
                DivIMG.Visible = True
                'Hvrimg.Src = "~/" + MainFolderName + "/" + SubFolderThmb + "/thumb_" + imgName
                Hvrimg.Src = "~/images/FA_Image.png"
                con.Close()
            Else
                ImgBtnItem.ImageUrl = Nothing
                ImgBtnItem.Visible = False
                Hvrimg.Src = Nothing
                DivIMG.Visible = False
            End If
        Else
            ImgBtnItem.ImageUrl = Nothing
            Hvrimg.Src = Nothing
            ImgBtnItem.Visible = False
            DivIMG.Visible = False
        End If
        UplImage.Update()
    End Sub
    Protected Sub hidImage_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidImage.ValueChanged
        Try
            Dim strSQL As String
            Dim ds As New DataSet
            Dim strparam As String

            If Not Session("TBLPRIMARYV" & "_" & hidGID.Value) Is Nothing Then
                ds.Clear()
                Session("TBLPRIMARYV" & "_" & hidGID.Value) = ds.Tables
            End If

            If Not Session("TBLPDF" & "_" & hidGID.Value) Is Nothing Then
                ds.Clear()
                Session("TBLPDF" & "_" & hidGID.Value) = ds.Tables
            End If
            strparam = DBAC.fn_concat("TransRefID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Hidid.Value, 1)
            strparam &= DBAC.fn_concat("TransModID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_ModID.Value, 0)
            strSQL = "USP_S_ImagePDFViewer"
            ds = DBAC.fn_sp_DataSet(strSQL, strparam, 300)
            Session("TBLPRIMARY" & "_" & hidGID.Value) = ds.Tables(0)
            Dim DT As New DataTable
            DT = Session("TBLPRIMARY" & "_" & hidGID.Value)
            If ds.Tables(0).Rows.Count > 0 Then
                If DT.Rows(0)("FileType") = "application/pdf" Then
                    PDFViewer()
                    ImgBtnItem.ImageUrl = ""
                    Hvrimg.Src = Nothing
                    ImgBtnItem.Visible = False
                    DivIMG.Visible = False
                    'BtnPdfItem.Visible = True
                    DivPDF.Visible = True
                Else
                    ImageViewer()
                    'ImgBtnItem.Visible = True
                    'BtnPdfItem.Visible = False
                    DivIMG.Visible = True
                    DivPDF.Visible = False
                End If
            Else
                DivPDF.Visible = False
                DivIMG.Visible = False
            End If
            UplImage.Update()
            UpnlPdf.Update()
            If Not Page.IsPostBack Then
                ImageViewer()
            End If
            'PDFViewer()
        Catch ex As Exception

        End Try
    End Sub
    Private Sub PDFViewer()
        Dim strSQL As String
        Dim ds As New DataSet
        Dim strparam As String
        strparam = DBAC.fn_concat("TransRefID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Hidid.Value, 1)
        strparam &= dbac.fn_concat("TransModID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_ModID.Value, 0)
        strSQL = "USP_S_ImagePDFViewerSET"
        ds = dbac.fn_sp_DataSet(strSQL, strparam, 300)
        Session("TBLPDF" & "_" & hidGID.Value) = ds.Tables(0)
        Dim dt As New DataTable
        dt = Session("TBLPDF" & "_" & hidGID.Value)
        If ds.Tables(0).Rows.Count > 0 Then
            'BtnPdfItem.Visible = True
            DivPDF.Visible = True
        Else
            'BtnPdfItem.Visible = False
            DivPDF.Visible = False
        End If
        UpnlPdf.Update()
    End Sub
    'Protected Sub BtnImgBtnPdf_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles BtnPdfItem.Click
    '    Try
    '        Dim dt As New DataTable
    '        dt = Session("TBLPDF")
    '        Dim bytes As Byte()
    '        bytes = dt.Rows(0)("PDFData")
    '        Response.Clear()
    '        Response.Buffer = True
    '        Response.Charset = ""
    '        Response.Cache.SetCacheability(HttpCacheability.NoCache)
    '        Response.ContentType = "application/pdf"
    '        Response.AppendHeader("Content-Disposition", "attachment; filename=" + dt.Rows(0)("ImgName").ToString)
    '        Response.BinaryWrite(bytes)
    '        Response.Flush()
    '        Response.End()
    '    Catch ex As Exception

    '    End Try
    'End Sub

    'Protected Sub btnImportedInwPrint_Click(sender As Object, e As EventArgs) Handles btnImportedInwPrint.Click
    '    If HidUpv.Value = "1" Then
    '        Dim btnupdate As HtmlInputButton
    '        btnupdate = CType(AMDVC.FindControl("btnMod"), HtmlInputButton)         
    '        btnupdate.Disabled = True
    '    Else
    '        Dim btnadd As HtmlInputButton
    '        btnadd = CType(AMDVC.FindControl("btnadd"), HtmlInputButton)
    '        btnadd.Disabled = True
    '    End If
    'End Sub

End Class
