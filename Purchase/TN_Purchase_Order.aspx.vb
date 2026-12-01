Imports System
Imports System.Data
Imports System.Configuration
Imports System.Collections
Imports System.Web
Imports System.Web.Security
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.Web.UI.WebControls.WebParts
'' For Session Handling
Imports System.Xml
Imports System.IO
'' For Session Handling
Imports System.Web.UI.HtmlControls

Partial Class Purchase_System_Purchase_Order
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim lngsearchlist As New SearchList
    Dim ds As New DataSet
    Dim CurrentSession As String = "PurchaseIndex#SalesIndex#PurchaseOrderflag#SessPO#SessPOID"
    '' For Session Handling
    Dim RGID As String()
    Dim guidString As String
    Dim RID As String
    Dim GID As String
    '' For Session Handling
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            Session("PurchaseIndex") = "1"
            Session("SalesIndex") = Nothing
            Session("OtherChargesIndex") = "6"

            Session("TobeRemoved") = "SessPO#SessPOID"
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            sb_ModuleDet()
            lblLastPONO.Text = lngsearchlist.fnLastVNO("tmPurchaseOrders")
            pnlLastPONO.Update()
            ClientScript.RegisterStartupScript(Me.GetType, "PODate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDate',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
            ClientScript.RegisterStartupScript(Me.GetType, "PODueDate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDueDate',ifFormat:'dd-M-y',button:'btnduedate',singleClick:false});</SCRIPT>")
            Session("sessionquery") = "tmPO.branchid=" & Session("branchid") & " and tmPO.year=" & Session("Finyear")
            hidpyear.Value = Session("FinYear")
            txtDate.Text = dbac.fn_LocalDt(Session("timeoffset"))
            hidDate.Value = dbac.fn_LocalDt(Session("timeoffset"))
            If (Not Request.QueryString("id") Is Nothing) Then
                hidpo.Value = Request.QueryString("id").ToString()
            Else
                hidpo.Value = 0
            End If
           
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)

            ''---FOR SESSION HANDLING----'Sabari-5-july-24
            Dim ReportFileNameMainMaster As String
            Dim xmlDoc As New XmlDocument()
            Dim specificRootId As String
            Dim speRootIdOther As String
            Dim specificRootName As String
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
                ' Generate a new GUID
                Dim guid As Guid = guid.NewGuid()
                guidString = guid.ToString()
                '       Session("guidString") = guidString

                hidGID.Value = guidString
            End If

            ReportFileNameMainMaster = Server.MapPath("~\xml") & "\IdeaGridXMLFileVer8.xml"
            xmlDoc.Load(ReportFileNameMainMaster)

            ' specificRootId = "GD_SalesInvoiceVer1"
            speRootIdOther = "GD_PurOrderOtherCharges"

            specificRootName = "GD_PurchaseOrder"

            ' Construct the XPath query to select the specific root node
            xpathQuery = String.Format("//{0}", specificRootName)
            specificRootNode = xmlDoc.SelectSingleNode(xpathQuery)
            ' Select the nodes to be updated
            sessionDtNameNode = specificRootNode.SelectSingleNode("properties/SessionDtName")
            sessionDelIdNameNode = specificRootNode.SelectSingleNode("properties/SessionDelIdName")


            ' Construct the XPath query to select the specific root node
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





            'ReportFileNameMainMaster = Server.MapPath("~\xml") & "\Search2005XML.xml"
            'xmlDoc.Load(ReportFileNameMainMaster)

            '' specificRootId = "GD_SalesInvoiceVer1"
            'speRootIdOther = "sr_PurchaseOrder"

            '' specificRootName = "GD_PurchaseOrder"

            '' Construct the XPath query to select the specific root node
            'xpathQuery = String.Format("//{0}", speRootIdOther)
            'specificRootNode = xmlDoc.SelectSingleNode(xpathQuery)
            '' Select the nodes to be updated
            'sessionDtNameNode = specificRootNode.SelectSingleNode("properties/sessionname")
            ''  sessionDelIdNameNode = specificRootNode.SelectSingleNode("properties/SessionDelIdName")



            '' Check if nodes are found and update their values by appending the GUID
            'If sessionDtNameNode IsNot Nothing Then
            '    sessionDtNameNode.InnerText &= "_" & hidGID.Value
            'End If



            'maxRetries = 3
            'retryDelay = 2000 ' milliseconds
            'retryCount = 0
            'While retryCount < maxRetries
            '    Try
            '        Dim xmlFilePath As String = Server.MapPath("~\xml") & "\Search2005XML_New.xml"
            '        xmlDoc.Save(xmlFilePath)
            '        Exit While ' Exit loop if save is successful
            '    Catch ex As IOException
            '        retryCount += 1
            '        System.Threading.Thread.Sleep(retryDelay)
            '    End Try
            'End While

            'If retryCount >= maxRetries Then
            '    ' Handle failure after multiple retries
            '    MsgBox("Failed to save XML file after multiple retries.")
            'End If





            If (Session("PurchaseOrderflag") <> Nothing And Request.QueryString("id") <> 0) Then
                hidmode.Value = Session("PurchaseOrderflag")
            Else
                hidmode.Value = "0"
            End If

            If (Request.QueryString("FA_VFlag") = 1) Then
                hidmode.Value = 1
                Session("PurchaseOrderflag") = 1
            End If

            ClientScript.RegisterStartupScript(Me.GetType, "Load", "<script language='javascript'>fnload(1);</script>")

            If Page.IsPostBack Then Exit Sub

            If Not Page.IsPostBack Then
                pnlPartNumber.Style.Add("display", "none")
                HidGSTScheme.Value = 0
                'chkVat.Checked = True
                'cboTax.Enabled = False
                chkGST.Checked = True
                chkGST.Enabled = True
                chkVat.Checked = False
                chkVat.Enabled = False
                cboTax.Enabled = False
                divCancelled.Style.Add("display", "none")
                divShortClose.Style.Add("display", "none")
                tr1.Style.Add("display", "none")
                'Session("SessPOID") = Nothing

                chkExcTax.Checked = True

                hidGridFormat.Value = dbac.fnFormatGridVer1("GD_PurchaseOrder", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
                hidGridFormatOC.Value = dbac.fnFormatGridVer1("GD_ReceiptOtherCharges", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
                Dim dt1 As New DataTable()
                Dim OtherCharges_Id As New DataColumn("OtherCharges_Id")
                Dim OtherCharges As New DataColumn("OtherCharges")
                Dim Amount As New DataColumn("OtherAmount")
                Dim PurchaseOrderOtherID As New DataColumn("PurchaseOrderOtherID")
                Dim ICURRENT_AMD As New DataColumn("ICURRENT_AMD")
                dt1.Columns.Add(OtherCharges)
                dt1.Columns.Add(OtherCharges_Id)
                dt1.Columns.Add(Amount)
                dt1.Columns.Add(PurchaseOrderOtherID)
                dt1.Columns.Add(ICURRENT_AMD)


                Dim ArSQL As ArrayList = New ArrayList()
                Dim ArParam As ArrayList = New ArrayList()
                Dim ArTblNm As ArrayList = New ArrayList()
                Dim strparam As String = ""

                modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))

                ' modRights.sb_aoptions(ArSQL, ArTblNm, ArParam, dbac.ModuleId)
                modRights.sb_aDefaultvalues(ArSQL, ArTblNm, ArParam, dbac.ModuleId)

                ArSQL.Add("sp_00391_s_PurReceiptTax")
                ArTblNm.Add("mTaxes")
                ArParam.Add(strparam)

                ArSQL.Add("sp_00411_s_OtherCharges")
                ArTblNm.Add("OthCharge")
                ArParam.Add(strparam)

                strparam = dbac.fn_concat("key", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, ModuleRights.ModuleOptions.MultipleUom, 0)
                ArSQL.Add("USP_00252_Options")
                ArTblNm.Add("aOpt")
                ArParam.Add(strparam)

                strparam = ""
                ArParam.Add(strparam)
                ArSQL.Add("SP_20357_S_aOptionsGST")
                ArTblNm.Add("GST")

                If (Session("PurchaseOrderflag") <> Nothing And Request.QueryString("id") <> 0) Then
                    strparam = dbac.fn_concat("PurchaseOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("id"), 0)
                    ArSQL.Add("SP_00165_S_tmPurchaseOrder")
                    ArParam.Add(strparam)
                    ArTblNm.Add("POMAS")
                End If
                ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
                sb_FocusDDL("usrctrlSupplier")
                If Not ds Is Nothing Then
                    sb_Rights()

                    dbac.sb_SelectInAssign(cboTax, "Name", "TaxID", ds.Tables("mTaxes"))
                    If cboTax.Items.Count = 2 Then
                        cboTax.SelectedIndex = "1"
                    End If

                    If Not IsDBNull(ds.Tables("aOpt").Rows(0)("Value")) Then
                        hidMultiUomController.Value = ds.Tables("aOpt").Rows(0)("Value")
                    End If

                    If ds.Tables("GST").Rows.Count > 0 Then
                        hidGSTApplicable.Value = ds.Tables("GST").Rows(0)("GSTApplicable")
                    End If

                    If CDate(txtDate.Text) < CDate(hidGSTApplicable.Value) Then
                        chkGST.Checked = False
                        chkVat.Checked = True
                        chkVat.Enabled = True
                        cboTax.Enabled = False
                    Else
                        chkGST.Checked = True
                        chkVat.Enabled = False
                        chkVat.Checked = False
                        cboTax.Enabled = False
                    End If

                    If (Session("PurchaseOrderflag") <> Nothing And Request.QueryString("id") <> 0) Then
                        usrctrlSupplier.UsrCtrlEnabled = False
                        usrctrlSupplier.UsrCtrl_AcceptChanges()
                        'btnnew.Attributes.Add("display", "none")
                        'btnSearch.Attributes.Add("display", "none")
                        btnnew.Style("display") = "none"
                        btnSearch.Style("display") = "none"
                        dbac.fn_SessionRemoval("SessPOID#SessPO")
                        If (ds.Tables("POMAS").Rows.Count > 0) Then
                            Dim blnIsvat As Boolean
                            ClientScript.RegisterStartupScript(Me.GetType, "Print", "<script language='javascript'>fnPrint();</script>")
                            If hidpyear.Value = ds.Tables("POMAS").Rows(0)("Year") Then
                                If Not IsDBNull(ds.Tables("POMAS").Rows(0)("No")) Then
                                    txtPONO.Text = ds.Tables("POMAS").Rows(0)("No")
                                End If
                            Else
                                If Not IsDBNull(ds.Tables("POMAS").Rows(0)("No")) Then
                                    txtPONO.Text = ds.Tables("POMAS").Rows(0)("No") & "/" & ds.Tables("POMAS").Rows(0)("Year")
                                End If
                            End If
                            If Not IsDBNull(ds.Tables("POMAS").Rows(0)("Date")) Then
                                txtDate.Text = Format(ds.Tables("POMAS").Rows(0)("Date"), "dd-MMM-yyyy")
                            End If

                            If Not IsDBNull(ds.Tables("POMAS").Rows(0)("Reference")) Then
                                txtReference.Text = ds.Tables("POMAS").Rows(0)("Reference")
                            End If


                            'If Not ds.Tables("POMAS").Rows(0)("Address1") = "" Then
                            'txtAddress.Text = ds.Tables("POMAS").Rows(0)("Address1") & Chr(13)
                            'End If
                            'If Not ds.Tables("POMAS").Rows(0)("Address2") = "" Then
                            'txtAddress.Text &= ds.Tables("POMAS").Rows(0)("Address2") & Chr(13)

                            'End If
                            'If Not ds.Tables("POMAS").Rows(0)("City") = "" Then
                            'txtAddress.Text &= ds.Tables("POMAS").Rows(0)("City")
                            'End If
                            'If Not ds.Tables("POMAS").Rows(0)("Pincode") = "" Then
                            'txtAddress.Text &= "-" + ds.Tables("POMAS").Rows(0)("Pincode") & Chr(13)
                            ' End If
                            '  If Not ds.Tables("POMAS").Rows(0)("Mobile") = "" Then
                            'txtMobile.Text = ds.Tables("POMAS").Rows(0)("Mobile")
                            '  End If

                            If Not IsDBNull(ds.Tables("POMAS").Rows(0)("SupplierName")) Then
                                usrctrlSupplier.UsrCtrlText = ds.Tables("POMAS").Rows(0)("SupplierName")
                                usrctrlSupplier.UsrCtrl_AcceptChanges()
                                ' txtSupplier.Text = ds.Tables("POMAS").Rows(0)("SupplierName")
                            End If

                            If Not IsDBNull(ds.Tables("POMAS").Rows(0)("SupplierID")) Then
                                usrctrlSupplier.UsrCtrlValue = ds.Tables("POMAS").Rows(0)("SupplierID")
                                usrctrlSupplier.UsrCtrl_AcceptChanges()
                            End If


                            If Not IsDBNull(ds.Tables("POMAS").Rows(0)("Executive")) Then
                                OurExecutive.UsrCtrlText = ds.Tables("POMAS").Rows(0)("Executive")
                                OurExecutive.UsrCtrl_AcceptChanges()
                            End If
                            If Not IsDBNull(ds.Tables("POMAS").Rows(0)("ExecutiveID")) Then
                                OurExecutive.UsrCtrlValue = ds.Tables("POMAS").Rows(0)("ExecutiveID")
                                btnExeNew.Value = "View"
                                OurExecutive.UsrCtrl_AcceptChanges()
                            End If
                            If Not IsDBNull(ds.Tables("POMAS").Rows(0)("PreparedBy")) Then
                                Preaparedby.UsrCtrlText = ds.Tables("POMAS").Rows(0)("PreparedBy")
                                Preaparedby.UsrCtrl_AcceptChanges()
                            End If
                            If Not IsDBNull(ds.Tables("POMAS").Rows(0)("PreparedByID")) Then
                                Preaparedby.UsrCtrlValue = ds.Tables("POMAS").Rows(0)("PreparedByID")
                                Preaparedby.UsrCtrl_AcceptChanges()
                            End If
                            If Not IsDBNull(ds.Tables("POMAS").Rows(0)("SupplierContactID")) Then
                                UsrCtrlSupIncharge.UsrCtrlValue = ds.Tables("POMAS").Rows(0)("SupplierContactID")
                                UsrCtrlSupIncharge.UsrCtrl_AcceptChanges()
                            End If
                            If Not IsDBNull(ds.Tables("POMAS").Rows(0)("SupplierIncharge")) Then
                                UsrCtrlSupIncharge.UsrCtrlText = ds.Tables("POMAS").Rows(0)("SupplierIncharge")
                                UsrCtrlSupIncharge.UsrCtrl_AcceptChanges()
                            End If
                            If Not IsDBNull(ds.Tables("POMAS").Rows(0)("SupplierInchargePhone")) Then
                                txtInchargeMobile.Text = ds.Tables("POMAS").Rows(0)("SupplierInchargePhone")
                            End If
                            If Not IsDBNull(ds.Tables("POMAS").Rows(0)("SupplierInchargeEmail")) Then
                                txtInchargeEmail.Text = ds.Tables("POMAS").Rows(0)("SupplierInchargeEmail")
                            End If
                            If Not IsDBNull(ds.Tables("POMAS").Rows(0)("SupplierInchargeDesignation")) Then
                                txtInchargeDesignation.Text = ds.Tables("POMAS").Rows(0)("SupplierInchargeDesignation")
                            End If
                            If Not IsDBNull(ds.Tables("POMAS").Rows(0)("InternalReference")) Then
                                txtIntReference.Text = ds.Tables("POMAS").Rows(0)("InternalReference")
                            End If


                            If Not IsDBNull(ds.Tables("POMAS").Rows(0)("DueDate")) Then
                                txtDueDate.Text = Format(ds.Tables("POMAS").Rows(0)("DueDate"), "dd-MMM-yyyy")
                            End If

                            If Not IsDBNull(ds.Tables("POMAS").Rows(0)("GSTScheme")) Then
                                HidGSTScheme.Value = ds.Tables("POMAS").Rows(0)("GSTScheme")
                            End If

                            If Not IsDBNull(ds.Tables("POMAS").Rows(0)("PaymentTerms")) Then
                                txtPaymentTerms.Text = ds.Tables("POMAS").Rows(0)("PaymentTerms")
                            Else
                                txtPaymentTerms.Text = ""
                            End If

                            If Not IsDBNull(ds.Tables("POMAS").Rows(0)("DeliveryTerms")) Then
                                txtDeliveryTerms.Text = ds.Tables("POMAS").Rows(0)("DeliveryTerms")
                            Else
                                txtDeliveryTerms.Text = ""
                            End If
                            If Not IsDBNull(ds.Tables("POMAS").Rows(0)("OtherInformation")) Then
                                txtOthers.Text = ds.Tables("POMAS").Rows(0)("OtherInformation")
                            Else
                                txtOthers.Text = ""
                            End If

                            If Not IsDBNull(ds.Tables("POMAS").Rows(0)("Terms")) Then
                                txtTermsConiditions.Text = ds.Tables("POMAS").Rows(0)("Terms")
                            Else
                                txtTermsConiditions.Text = ""
                            End If

                            If Not IsDBNull(ds.Tables("POMAS").Rows(0)("Remarks")) Then
                                txtRemarks.Text = ds.Tables("POMAS").Rows(0)("Remarks")
                            Else
                                txtRemarks.Text = ""
                            End If

                            If Not IsDBNull(ds.Tables("POMAS").Rows(0)("GSTApplicable")) Then
                                hidSupplierGST.Value = ds.Tables("POMAS").Rows(0)("GSTApplicable")
                            End If

                            If Not IsDBNull(ds.Tables("POMAS").Rows(0)("StateID")) Then
                                hidSupplierStateID.Value = ds.Tables("POMAS").Rows(0)("StateID")
                            End If


                            If Not IsDBNull(ds.Tables("POMAS").Rows(0)("Remarks2")) Then
                                txtRemarks2.Text = ds.Tables("POMAS").Rows(0)("Remarks2")
                            Else
                                txtRemarks2.Text = ""
                            End If

                            Dim bolisGST As Boolean
                            If Not IsDBNull(ds.Tables("POMAS").Rows(0)("IsGST")) Then
                                bolisGST = ds.Tables("POMAS").Rows(0)("IsGST")
                                If bolisGST = True Then
                                    chkGST.Checked = True
                                    chkGST.Enabled = False
                                    'cboTax.Enabled = False
                                    'chkVat.Enabled = False
                                    chkVat.Checked = False
                                    'pnlIsvat.Style.Add("display", "table-cell")
                                Else
                                    chkGST.Checked = False
                                    'pnlIsvat.Style.Add("display", "table-cell")
                                    'chkGST.Enabled = False
                                End If
                            End If

                            If Not IsDBNull(ds.Tables("POMAS").Rows(0)("IsVat")) Then
                                blnIsvat = ds.Tables("POMAS").Rows(0)("IsVat")
                                If blnIsvat = True Then
                                    'chkGST.Checked = False
                                    chkGST.Enabled = False
                                    chkVat.Checked = True
                                    chkVat.Enabled = False
                                    cboTax.Enabled = False
                                Else
                                    chkVat.Checked = False
                                    If Not IsDBNull(ds.Tables("POMAS").Rows(0)("Taxid")) Then
                                        If ds.Tables("POMAS").Rows(0)("Taxid") > 0 Then
                                            dbac.sb_SelectIn_AddList(cboTax, ds.Tables("POMAS").Rows(0)("TaxName"), ds.Tables("POMAS").Rows(0)("Taxid"))
                                            cboTax.Enabled = False
                                        End If
                                    End If
                                    'If chkGST.Checked = False Then

                                    '    chkVat.Checked = False
                                    '    chkVat.Enabled = True
                                    '    chkGST.Enabled = False
                                    'End If
                                    'cboTax.Enabled = True
                                End If
                            End If

                            If Not IsDBNull(ds.Tables("POMAS").Rows(0)("TaxExtra")) Then
                                Dim bolExTax As Boolean = ds.Tables("POMAS").Rows(0)("TaxExtra")
                                If bolExTax = True Then
                                    chkExcTax.Checked = True
                                Else
                                    chkExcTax.Checked = False
                                End If
                            End If

                            If CInt(ds.Tables("POMAS").Rows(0)("Completed")) = 0 And CInt(ds.Tables("POMAS").Rows(0)("Cancelled")) = 0 Then
                                lblStatus.Text = "Open"
                            ElseIf CInt(ds.Tables("POMAS").Rows(0)("Completed")) = 1 Then
                                lblStatus.Text = "Completed"
                            ElseIf CInt(ds.Tables("POMAS").Rows(0)("Completed")) = 2 Then
                                lblStatus.Text = "Short Close"
                            ElseIf CInt(ds.Tables("POMAS").Rows(0)("Cancelled")) = 1 Then
                                lblStatus.Text = "Cancelled"
                            End If

                            Dim intCompleted As Integer = 0
                            Dim intCancelled As Integer = 0
                            If Not IsDBNull(ds.Tables("POMAS").Rows(0)("Completed")) Then
                                intCompleted = CInt(ds.Tables("POMAS").Rows(0)("Completed"))
                                If intCompleted = 1 Then
                                    divShortClose.Style.Add("display", "none")
                                    tr1.Style.Add("display", "none")
                                    divCancelled.Style.Add("display", "none")
                                    hidStatusComplete.Value = 1
                                ElseIf intCompleted = 2 Then
                                    chkShortClose.Checked = True
                                    chkCancelled.Checked = False
                                    divShortClose.Style.Add("display", "table-cell")
                                    tr1.Style.Add("display", "table-cell")
                                    divCancelled.Style.Add("display", "none")
                                End If
                            End If


                            If Not IsDBNull(ds.Tables("POMAS").Rows(0)("Cancelled")) Then
                                intCancelled = CInt(ds.Tables("POMAS").Rows(0)("Cancelled"))
                                If intCancelled = 1 Then
                                    lblStatus.Text = "Cancelled"
                                    chkShortClose.Checked = False
                                    chkCancelled.Checked = True
                                    divShortClose.Style.Add("display", "none")
                                    tr1.Style.Add("display", "none")
                                    divCancelled.Style.Add("display", "table-cell")
                                End If
                            End If

                            If intCompleted = 0 And intCancelled = 0 Then
                                If Not IsDBNull(ds.Tables("POMAS").Rows(0)("RaisePO")) Then
                                    Dim RaisePO As Integer = CInt(ds.Tables("POMAS").Rows(0)("RaisePO"))
                                    If RaisePO = 1 Then
                                        divShortClose.Style.Add("display", "table-cell")
                                        tr1.Style.Add("display", "table-cell")
                                        divCancelled.Style.Add("display", "none")
                                    Else
                                        divShortClose.Style.Add("display", "none")
                                        tr1.Style.Add("display", "none")
                                        divCancelled.Style.Add("display", "table-cell")
                                    End If
                                End If
                            End If

                        End If 'row count
                    End If 'data set nothing
                End If ' session checking
                UpdatePanelCtrl.Update()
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
            If (arRights(6).ToLower = "y") Then
                hidreateoverride.Value = "1"
            Else
                hidreateoverride.Value = "0"
            End If

            If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
            sb_OptionalChanges(True)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        Dim a = ModuleRights.ModuleEnumtype.PO
        dbac.ModuleId = ModuleRights.ModuleEnumtype.PO
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub
    Sub sb_SupplierSessClear(ByVal sender As Object, ByVal e As EventArgs) Handles hidSupplierSessClear.ValueChanged
        Try
            'Session("SessPOID") = Nothing
            'If Not (Session("SessPO") Is Nothing) Then
            '    Dim dt As DataTable
            '    dt = CType(Session("SessPO"), DataTable)
            '    dt.Rows.Clear()
            '    dt.AcceptChanges()
            '    Session("SessPO") = dt
            'End If
            'Me.THIRDLEVEL.gridFill()
            'Me.THIRDLEVEL.sb_ctrlEnable()
            'UpdatePanelCtrl.Update()
            'If hidSupplierID.Value = "" Then
            '    btnnew.Value = "New"
            'Else
            '    btnnew.Value = "View"
            'End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_SessClear(ByVal sender As Object, ByVal e As EventArgs) Handles hid_SessClear.ValueChanged
        Try
            Dim obj As Object
            Dim gv As GridView
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            hidmode.Value = "0"
            Session("PurchaseOrderflag") = Nothing
            'Session("SessPOID") = Nothing

            'chkVat.Checked = True
            'cboTax.Enabled = False

            If Not (Session("SessPO" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessPO" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessPO" + "_" + hidGID.Value) = dt
            End If

            If Not (Session("PurOrd_OthCharge" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("PurOrd_OthCharge" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("PurOrd_OthCharge" + "_" + hidGID.Value) = dt
            End If

            If Not (Session("purOrdtax" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("purOrdtax" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("purOrdtax" + "_" + hidGID.Value) = dt
            End If

            Me.THIRDLEVEL.gridFill()
            Me.THIRDLEVEL.sb_ctrlEnable()
            'Me.FIFTHLEVEL.gridFill()
            'FIFTHLEVEL.loadDropdown()

            obj = FIFTHLEVEL.FindControl("SECONDLEVEL") ' resetting other charges grid
            obj.bolHeaderFlag = False
            obj.GridView_DataBind()
            obj.GridHeader()
            gv = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            gv.FooterRow.Visible = False
            gv.Rows(0).Visible = False
            Me.FIFTHLEVEL.gridFill()

            UpdatePanelCtrl.Update()
            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()
            Dim strparam As String = ""
            'modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, ModuleRights.ModuleEnumtype.PURCHASEORDER, Session("empid"))

            modRights.sb_aDefaultvalues(ArSQL, ArTblNm, ArParam, ModuleRights.ModuleEnumtype.PURCHASEORDER)
            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            If Not ds Is Nothing Then
                'sb_Rights()
                'UpdatePanelCtrl.Update()
                sb_OptionalChanges(True)
                pnlDefaultValues.Update()
                pnlOthers.Update()
                pnlTermsAndConiditions.Update()
            End If
            lblStatus.Text = ""
            'btnnew.Attributes.Add("display", "table-cell")
            'btnSearch.Attributes.Add("display", "table-cell")
            'btnnew.Visible = True
            'btnSearch.Visible = True
            divCancelled.Style.Add("display", "none")
            divShortClose.Style.Add("display", "none")
            tr1.Style.Add("display", "none")
            sb_FocusDDL("usrctrlSupplier")
            chkGST.Enabled = True
            uplGST.Update()
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_FocusTxt(ByVal StrctrlNm As String)
        Try
            Dim txt_Ctrl As TextBox = CType(ScriptManager1.FindControl(StrctrlNm), TextBox)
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
    Sub sb_OptionalChanges(ByVal flag)
        Try

            If (flag = True) Then
                If (ds.Tables("aOptionsMACGRP").Rows.Count > 0) Then

                    Dim dr() As DataRow = ds.Tables("aOptionsMACGRP").Select("FieldName='Remarks'")
                    If (dr.Length = 1) Then
                        'If Not IsDBNull(dr(0)("DefaultValue")) Then
                        txtRemarks.Text = dr(0)("DefaultValue")
                        'End If
                    End If

                    dr = ds.Tables("aOptionsMACGRP").Select("FieldName='PaymentTerms'")
                    If (dr.Length = 1) Then
                        'If Not IsDBNull(dr(0)("DefaultValue")) Then
                        txtPaymentTerms.Text = dr(0)("DefaultValue")
                        'End If
                    End If
                    dr = ds.Tables("aOptionsMACGRP").Select("FieldName='DeliveryTerms'")
                    If (dr.Length = 1) Then
                        txtDeliveryTerms.Text = dr(0)("DefaultValue")
                    End If

                    dr = ds.Tables("aOptionsMACGRP").Select("FieldName='Terms Coniditions'")
                    If (dr.Length = 1) Then
                        txtTermsConiditions.Text = dr(0)("DefaultValue")
                    End If

                    dr = ds.Tables("aOptionsMACGRP").Select("FieldName='Others'")
                    If (dr.Length = 1) Then
                        txtOthers.Text = dr(0)("DefaultValue")
                    End If
                End If
            End If

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try

    End Sub
    Protected Sub sb_vattax(ByVal sender As Object, ByVal e As System.EventArgs) Handles Hidvat_tax.ValueChanged
        Me.THIRDLEVEL.LoadTaxGrid()
        If hidsetfocus.Value = "1" Then
            ScriptManager1.SetFocus(chkGST)
        ElseIf hidsetfocus.Value = "2" Then
            ScriptManager1.SetFocus(chkExcTax)
        End If
        If chkGST.Checked = False And chkVat.Checked = True Then
            chkVat.Checked = True
            chkVat.Enabled = True
            cboTax.Enabled = False
            'cboTax.SelectedItem.Value = "0"
            pnlVAT.Update()
        End If
    End Sub

    Protected Sub sb_hidChkStatus(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidChkStatus.ValueChanged
        Dim dt As DataTable = CType(Session("SessPO") + "_" + hidGID.Value, DataTable)
        Dim dr() As DataRow
        If Not dt Is Nothing Then
            dr = dt.Select("ICURRENT_AMD<>'X'")
        End If
        'If dr.Length > 0 Then
        THIRDLEVEL.HideCol()
        'End If
        If hidsetfocus.Value = "1" Then
            ScriptManager1.SetFocus(chkVat)
        ElseIf hidsetfocus.Value = "2" Then
            ScriptManager1.SetFocus(chkExcTax)
        End If
    End Sub

    Protected Sub cboTax_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboTax.SelectedIndexChanged

    End Sub

    Protected Sub chkVat_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkVat.CheckedChanged
    End Sub
End Class

 