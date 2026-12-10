Imports System
Imports System.Data
Imports System.Configuration
Imports System.Collections
Imports System.Web
Imports System.Web.Security
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.Web.UI.WebControls.WebParts
Imports System.Web.UI.HtmlControls
Imports System.Data.SqlClient
Imports System.IO
Imports DevExpress.Web
Imports System.Xml
Imports Microsoft.VisualBasic
Imports System.Collections.Generic
Imports System.Text
Imports System.Text.RegularExpressions


Partial Class Sales_Sales_Order
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim ds As New DataSet
    Dim dt As New DataTable
    Dim strSearchList As New SearchList
    Dim dtCollectionPlan As New DataTable
    Dim RGID As String()
    Dim guidString As String
    Dim RID As String
    Dim GID As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            'ScriptManager1.RegisterPostBackControl(BtnPdfItem)
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            sb_ModuleDet()
            lblLastSONO.Text = strSearchList.fnLastVNO("tmSaleOrders")
            pnlLastSONO.Update()


            Me.ClientScript.RegisterStartupScript(Me.GetType, "date", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDate',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:true});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "duedate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDueDate',ifFormat:'dd-M-y',button:'btnduedate',singleClick:true});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "Approvaldate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtApprovaldate',ifFormat:'dd-M-y',button:'btnAppDate',singleClick:true});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "followupdate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtFUPdate',ifFormat:'dd-M-y',button:'btnfupdate',singleClick:true});</SCRIPT>")

            Session("SalesIndex") = 1
            Session("GeneralIndex") = Nothing
            Session("StockIndex") = Nothing
            Session("OtherChargesIndex") = "11"
            Session("PurchaseIndex") = 22

            Session("sessionquery") = " tmSO.branchid=" & Session("branchid") & " and year=" & Session("FinYear")

            If Not IsPostBack Then
                Dim guid As Guid = guid.NewGuid()
                guidString = guid.ToString()
                '       Session("guidString") = guidString

                hidGID.Value = guidString
                If (Request.QueryString("id") <> Nothing) Then
                    hidso.Value = Request.QueryString("id")
                    hidImage_ValueChanged(sender, e)
                Else
                    hidso.Value = "0"
                    ImgBtnItem.ImageUrl = Nothing
                    Hvrimg.Src = Nothing
                    ImgBtnItem.Visible = False
                    DivIMG.Visible = False
                    UplImage.Update()
                    'BtnPdfItem.Visible = False
                    DivPDF.Visible = False
                    UpnlPdf.Update()
                End If
                chkisGST.Checked = True
                chkisGST.Enabled = False
                hidCustomerStateID.Value = 0
                cboGSTBillType.Enabled = False
            End If


            hidpyear.Value = Session("FinYear")
            hidDate.Value = dbac.fn_LocalDt(Session("timeoffset"))

            txtSONO.Enabled = False
            txtDate.Text = dbac.fn_LocalDt(Session("timeoffset"))

            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)

            ''---FOR SESSION HANDLING----'Sabari-5-july-24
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



                ' Generate a new GUID
            

                If Not Request.QueryString("id") Is Nothing Then
                    hidso.Value = Request.QueryString("id")
                Else
                    hidso.Value = "0"
                End If

            End If


            ReportFileNameMainMaster = Server.MapPath("~\xml") & "\IdeaGridXMLFileVer8.xml"
            xmlDoc.Load(ReportFileNameMainMaster)

            ' specificRootId = "GD_SalesInvoiceVer1"
            speRootIdOther = "SalesOrdOtherCharges"

            specificRootName = "GD_SalesOrder"

            specificLbr = "GD_ConsolidateItemPopup"

            '  specificLbr = "InvoiceLabourBillVer1"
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

    
            ' Construct the XPath query to select the specific root node for LabourCharges
            xpathQuerylabr = String.Format("//{0}", specificLbr)
            specificRootNodeother = xmlDoc.SelectSingleNode(xpathQuerylabr)
            ' Select the nodes to be updated
            sessionDtNameNodelbr = specificRootNodeother.SelectSingleNode("properties/SessionDtName")
            sessionDtDelNodelbr = specificRootNodeother.SelectSingleNode("properties/SessionDelIdName")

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


            If sessionDtNameNodelbr IsNot Nothing Then
                sessionDtNameNodelbr.InnerText &= "_" & hidGID.Value
            End If

            If sessionDtDelNodelbr IsNot Nothing Then
                sessionDtDelNodelbr.InnerText &= "_" & hidGID.Value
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

            If (Session("SalesOrderflag") <> Nothing And Request.QueryString("id") <> 0) Then
                hidmode.Value = Session("SalesOrderflag")
                'ImageViewer()
            Else
                hidmode.Value = "0"
            End If

            If (Request.QueryString("FA_VFlag") = 1) Then
                hidmode.Value = 1
                Session("SalesOrderflag") = 1
            End If

            Me.ClientScript.RegisterStartupScript(Me.GetType, "close3", "<script language='javascript'>fnload(1);</script>")

            'lblGrandTotalAmount.Text = hidGrandTotalAmount.Value

            If Not Page.IsPostBack Then
                ''divcomcan.Style.Add("display", "none")
                divCancelled.Style.Add("display", "none")
                divShortClose.Style.Add("display", "none")
                pnlPartNumber.Style.Add("display", "none")
                BtnManageimg.Style.Add("display", "none")
                pnlCollectionPlan.Style.Add("display", "none")
                btnPrintNew.Style.Add("display", "none")
                Session("SOdtCollectionPlan" + "_" + hidGID.Value) = Nothing
                HttpContext.Current.Session("SessConsolidateItemsPop" + "_" + hidGID.Value) = Nothing
                HttpContext.Current.Session("SOTax" + "_" + hidGID.Value) = Nothing
                hidChkPlan.Value = 0
                HidUpv.Value = 0
                If Session("SOdtCollectionPlan" + "_" + hidGID.Value) Is Nothing Then
                    dtCollection()
                End If
                pnlConsolidateItems.Style.Add("display", "none")
                BranchFill()

                UpdatePanelCtrl.Update()

                gv_collection.JSProperties("cpSummary") = gv_collection.GetTotalSummaryValue(gv_collection.TotalSummary("CollectionPercent"))
                gv_collection.JSProperties("cpAmountSummary") = gv_collection.GetTotalSummaryValue(gv_collection.TotalSummary("Amount"))

                gv_collection.DataSource = Session("SOdtCollectionPlan" + "_" + hidGID.Value)
                gv_collection.DataBind()

                'hidGrandTotalAmount.Value = 2000 ' drtot("Amount")



                Session("SessSOID" + "_" + hidGID.Value) = Nothing
                Session("SessConsolidateItemDetailsID" + "_" + hidGID.Value) = Nothing
                hidGridFormat.Value = dbac.fnFormatGridVer1("GD_SalesOrder", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
                hidGridFormatCI.Value = dbac.fnFormatGridVer1("GD_ConsolidateItemPopup", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
                hidGridFormatOC.Value = dbac.fnFormatGridVer1("SalesOrdOtherCharges", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
                Dim ArSQL As ArrayList = New ArrayList()
                Dim ArParam As ArrayList = New ArrayList()
                Dim ArTblNm As ArrayList = New ArrayList()
                Dim strparam As String = ""
                Dim dt As New DataTable
                modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))

                ArSQL.Add("SP_10149_S_Aoptions")
                ArParam.Add("")
                ArTblNm.Add("dtOptions")

                ArParam.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleOptions.IsProformaInvoiceRequired_SalesOrder, 0))
                ArSQL.Add("SP_00502_S_GetKeyOptions")
                ArTblNm.Add("SOAgainst")

                ArSQL.Add("USP_S_50072_S_CollectionPlanInVisible")
                ArParam.Add("")
                ArTblNm.Add("CollectionPlan")

                If (Session("SalesOrderflag") <> Nothing And Request.QueryString("id") <> 0) Then
                    Dim dbac As New DBAccess.DBAccess

                    strparam = dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Request.QueryString("id"), 1)
                    strparam &= dbac.fn_concat("Finyear", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Session("Finyear"), 0)
                    ArSQL.Add("SP_00424_S_tmSalesOrder")
                    ArParam.Add(strparam)
                    ArTblNm.Add("SRet")
                End If

                'GST Applicable from Umai 23-Jun-2017

                ArParam.Add("")
                ArSQL.Add("SP_20357_S_aOptionsGST")
                ArTblNm.Add("GSTApplicable")

                ArSQL.Add("SP_20363_S_GSTSchemeEnabledOption")
                ArParam.Add("")
                ArTblNm.Add("GstBillType")

                ArParam.Add("")
                ArSQL.Add("USP_00154_S_PaymentTerms")
                ArTblNm.Add("PaymentTerms")

                ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

                Dim lstDirect As New ListItem("Direct", "1")
                Dim lstSO As New ListItem("Quotation", "2")

                If ds.Tables("SOAgainst").Rows(0)("Value").ToString.ToLower = "required" Then
                    cmbAgainst.Items.Add(lstDirect)
                    cmbAgainst.Items.Add(lstSO)
                    hidAgainstFlag.Value = 1
                Else
                    cmbAgainst.Items.Add(lstDirect)
                    cmbAgainst.Enabled = False
                    hidAgainstFlag.Value = 0
                End If

                If cmbAgainst.SelectedValue = "1" Then
                    'panelQNo.Style.Add("display", "none")
                    'pnlQno.Update()
                Else
                    'panelQNo.Style.Add("display", "table-cell")
                    'pnlQno.Update()
                End If

                hidOptSOApproval.Value = OptionValue(ds.Tables("dtOptions"), 40025)
                If hidOptSOApproval.Value = "AUTO APPROVAL" Then
                    Me.ClientScript.RegisterStartupScript(Me.GetType, "KeyVisibleAppCtrl", "<SCRIPT type=text/javascript>VisibleAppCtrl(0);</SCRIPT>")
                Else
                    Me.ClientScript.RegisterStartupScript(Me.GetType, "KeyVisibleAppCtrl", "<SCRIPT type=text/javascript>VisibleAppCtrl(1);</SCRIPT>")
                End If

                hidEmpID.Value = Session("empid")
                hidEmpName.Value = Session("empName")

                Dim intallowdel, intIndex As Integer
                For intIndex = 1 To ds.Tables(1).Rows.Count - 1
                    intallowdel = ds.Tables(1).Rows(0)("AllowDeletion")
                Next
                If intallowdel > 0 Then
                    Dim btndel As HtmlInputButton = CType(AMDVC.FindControl("btnDel"), HtmlInputButton)
                    btndel.Visible = False
                End If

                If Not ds.Tables("CollectionPlan").Rows(0)("Value") Is Nothing Then
                    If (ds.Tables("CollectionPlan").Rows(0)("Value") = 1) Then
                        PnlCP.Style.Add("display", "table-cell")
                    Else
                        PnlCP.Style.Add("display", "none")
                    End If
                End If


                sb_FocusDDL("usrctrlCustomer")
                If Not ds Is Nothing Then
                    sb_Rights()

                    If (ds.Tables("GstBillType").Rows(0)("GSTSchemeEnabled") = 1) Then
                        cboGSTBillType.Enabled = True
                    Else
                        cboGSTBillType.Enabled = False
                    End If
                    upGstBillType.Update()

                    If Not ds.Tables("PaymentTerms") Is Nothing Then
                        dbac.sb_SelectInAssign_SI(cboPaymentTerms, "Name", "PaymentTermID", ds.Tables("PaymentTerms"))
                    End If
                    'GST Date Applicable From Umai 23-Jun-2017
                    hidGSTApplicable.Value = ds.Tables("GSTApplicable").Rows(0)("GSTApplicable")

                    If (Session("SalesOrderflag") <> Nothing And Request.QueryString("id") <> 0) Then

                        Dim dtpb As New System.Data.DataTable

                        dtpb = CType(Session("SessSO" + "_" + hidGID.Value), System.Data.DataTable)
                        dtpb = ds.Tables("SRet1")
                        Session("SessSO" + "_" + hidGID.Value) = dtpb

                        dtpb = New DataTable
                        dtpb = ds.Tables("SRet5")

                        Session("SOTax" + "_" + hidGID.Value) = dtpb

                        If ds.Tables("SRet1").Rows.Count > 0 Then
                            Session("SOTax" + "_" + hidGID.Value) = dtpb

                            gvtax.DataSource = dtpb
                            gvtax.DataBind()
                        End If

                        Dim dttot As New DataTable()
                        Dim drtot As DataRow
                        Dim Description As New DataColumn("Description")
                        Dim Amount As New DataColumn("Amount")

                        dttot.Columns.Add(Description)
                        dttot.Columns.Add(Amount)

                        drtot = dttot.NewRow
                        drtot("Description") = "Total Amount"
                        drtot("Amount") = Format(ds.Tables("SRet").Rows(0)("TotalAmount"), "F")
                        dttot.Rows.Add(drtot)
                        drtot = dttot.NewRow
                        drtot("Description") = "Total Tax Amount"
                        drtot("Amount") = Format(ds.Tables("SRet").Rows(0)("TotalTaxAmount"), "F")
                        dttot.Rows.Add(drtot)
                        drtot = dttot.NewRow
                        drtot("Description") = "Total Taxable Other Amount"
                        drtot("Amount") = Format(ds.Tables("SRet").Rows(0)("TotalOtherAmount"), "F")
                        dttot.Rows.Add(drtot)
                        drtot = dttot.NewRow
                        drtot("Description") = "Grand Total Amount"
                        drtot("Amount") = Format(ds.Tables("SRet").Rows(0)("GrandTotalAmount"), "F")
                        dttot.Rows.Add(drtot)
                        dttot.AcceptChanges()

                        hidGrandTotalAmount.Value = drtot("Amount")
                        lblGrandTotalAmount.Text = hidGrandTotalAmount.Value
                        pnlHidden.Update()
                        gvtotal.DataSource = dttot
                        gvtotal.DataBind()

                        If (ds.Tables("SRet").Rows.Count > 0) Then
                            Me.ClientScript.RegisterStartupScript(Me.GetType, "Print", "<script language='javascript'>fnPrint();</script>")
                            btnPrintNew.Style.Add("display", "table-cell")
                            If Not ds Is Nothing Then
                                If ds.Tables("SRet").Rows.Count > 0 Then
                                    Me.ClientScript.RegisterStartupScript(Me.GetType, "Print", "<script language='javascript'>fnPrint();</script>")

                                    Dim bolApproved As Boolean = ds.Tables("SRet").Rows(0)("IsApproved")
                                    If bolApproved = True Then
                                        chkIsApproved.Checked = True

                                        If Not IsDBNull(ds.Tables("SRet").Rows(0)("ApprovedExecutive")) Then
                                            usrctrlApprovedUser.UsrCtrlText = ds.Tables("SRet").Rows(0)("ApprovedExecutive")
                                        End If

                                        If Not IsDBNull(ds.Tables("SRet").Rows(0)("ApprovedBy")) Then
                                            usrctrlApprovedUser.UsrCtrlValue = ds.Tables("SRet").Rows(0)("ApprovedBy")
                                        End If
                                        usrctrlApprovedUser.UsrCtrl_AcceptChanges()

                                        If Not IsDBNull(ds.Tables("SRet").Rows(0)("ApprovedDate")) Then
                                            txtApprovaldate.Text = Format(ds.Tables("SRet").Rows(0)("ApprovedDate"), "dd-MMM-yyyy")
                                        End If

                                    Else
                                        Me.ClientScript.RegisterStartupScript(Me.GetType, "KeyEnableAppCtrl", "<SCRIPT type=text/javascript>EnableAppCtrls(0);</SCRIPT>")
                                        chkIsApproved.Checked = False
                                    End If

                                    If Not IsDBNull(ds.Tables("SRet").Rows(0)("Address1")) Then
                                        txtAddress.Text = ds.Tables("SRet").Rows(0)("Address1")
                                    End If
                                    If Not IsDBNull(ds.Tables("SRet").Rows(0)("Address2")) Then
                                        txtAddress.Text &= Environment.NewLine & ds.Tables("SRet").Rows(0)("Address2")
                                    End If
                                    If Not IsDBNull(ds.Tables("SRet").Rows(0)("City")) Then
                                        txtAddress.Text &= Environment.NewLine & ds.Tables("SRet").Rows(0)("City")
                                    End If
                                    If Not IsDBNull(ds.Tables("SRet").Rows(0)("Pincode")) Then
                                        txtAddress.Text &= " - " & ds.Tables("SRet").Rows(0)("Pincode")
                                    End If

                                    ''usrctrlCustomer.UsrCtrlEnabled = False
                                    ''usrctrlCustomer.UsrCtrl_AcceptChanges()
                                    btnnew.Style("display") = "none"
                                    btnSearch.Style("display") = "none"
                                    If hidpyear.Value = ds.Tables("SRet").Rows(0)("Year") Then
                                        If Not IsDBNull(ds.Tables("SRet").Rows(0)("No")) Then
                                            txtSONO.Text = ds.Tables("SRet").Rows(0)("No")
                                        End If
                                    Else
                                        If Not IsDBNull(ds.Tables("SRet").Rows(0)("No")) Then
                                            txtSONO.Text = ds.Tables("SRet").Rows(0)("No") & "/" & ds.Tables("SRet").Rows(0)("Year")
                                        End If
                                    End If
                                    If Not IsDBNull(ds.Tables("SRet").Rows(0)("Date")) Then
                                        txtDate.Text = Format(ds.Tables("SRet").Rows(0)("Date"), "dd-MMM-yyyy")
                                    End If

                                    If Not IsDBNull(ds.Tables("SRet").Rows(0)("Reference")) Then
                                        txtReference.Text = ds.Tables("SRet").Rows(0)("Reference")
                                    End If

                                    If Not IsDBNull(ds.Tables("SRet").Rows(0)("Against")) Then
                                        If ds.Tables("SRet").Rows(0)("Against") = 1 Then
                                            cmbAgainst.SelectedValue = 1
                                        Else
                                            cmbAgainst.SelectedValue = 2
                                        End If
                                        cmbAgainst.Enabled = False
                                    End If

                                    If Not IsDBNull(ds.Tables("SRet").Rows(0)("CustomerName")) Then
                                        usrctrlCustomer.UsrCtrlText = ds.Tables("SRet").Rows(0)("CustomerName")
                                        If cmbAgainst.SelectedValue = 2 Then
                                            usrctrlCustomer.UsrCtrlEnabled = False
                                        End If
                                        usrctrlCustomer.UsrCtrl_AcceptChanges()
                                    End If
                                    hidCustomerStateID.Value = ds.Tables("SRet").Rows(0)("StateID")

                                    If ds.Tables("SRet").Rows(0)("GstBillType") = 0 Then
                                        cboGSTBillType.SelectedValue = -1
                                    Else
                                        cboGSTBillType.SelectedValue = ds.Tables("SRet").Rows(0)("GstBillType")
                                    End If

                                    If Not IsDBNull(ds.Tables("SRet").Rows(0)("ExecutiveID")) Then
                                        usrctrlExecutive.UsrCtrlValue = ds.Tables("SRet").Rows(0)("ExecutiveID")
                                        usrctrlExecutive.UsrCtrlText = ds.Tables("SRet").Rows(0)("Executive")
                                        usrctrlExecutive.UsrCtrl_AcceptChanges()
                                        btnExeNew.Text = "View"
                                    Else
                                        btnExeNew.Text = "New"
                                    End If

                                    If Not IsDBNull(ds.Tables("SRet").Rows(0)("ProcessExecutiveID")) Then
                                        usrctrlProcessExecutive.UsrCtrlValue = ds.Tables("SRet").Rows(0)("ProcessExecutiveID")
                                        usrctrlProcessExecutive.UsrCtrlText = ds.Tables("SRet").Rows(0)("ProcessExecutive")
                                        usrctrlProcessExecutive.UsrCtrl_AcceptChanges()
                                    End If

                                    If Not IsDBNull(ds.Tables("SRet").Rows(0)("DeliveryAddress")) Then
                                        txtDeliveryAddress.Text = ds.Tables("SRet").Rows(0)("DeliveryAddress")
                                    End If

                                    If Not IsDBNull(ds.Tables("SRet").Rows(0)("CustomerID")) Then
                                        usrctrlCustomer.UsrCtrlValue = ds.Tables("SRet").Rows(0)("CustomerID")
                                        usrctrlCustomer.UsrCtrl_AcceptChanges()
                                    End If
                                    If Not IsDBNull(ds.Tables("SRet").Rows(0)("DueDate")) Then
                                        txtDueDate.Text = Format(ds.Tables("SRet").Rows(0)("DueDate"), "dd-MMM-yyyy")
                                    End If

                                    If Not IsDBNull(ds.Tables("SRet").Rows(0)("Remarks")) Then
                                        txtRemarks.Text = ds.Tables("SRet").Rows(0)("Remarks")
                                    End If

                                    If Not IsDBNull(ds.Tables("SRet").Rows(0)("FollowupDate")) Then
                                        txtFUPdate.Text = Format(ds.Tables("SRet").Rows(0)("FollowupDate"), "dd-MMM-yyyy")
                                    End If

                                    If Not IsDBNull(ds.Tables("SRet").Rows(0)("PaymentTermID")) Then
                                        cboPaymentTerms.SelectedValue = ds.Tables("SRet").Rows(0)("PaymentTermID")
                                    End If

                                    If Not IsDBNull(ds.Tables("SRet").Rows(0)("delqty")) Then
                                        hiddelflg.Value = ds.Tables("SRet").Rows(0)("delqty")
                                        If hiddelflg.Value > 0 Then
                                        End If
                                    End If

                                    If ds.Tables("SRet").Rows(0)("isGST") = 1 Then
                                        chkisGST.Checked = True
                                        chkisGST.Enabled = False
                                        'pnlisGST.Update()
                                    Else
                                        chkisGST.Checked = False
                                        chkisGST.Enabled = False
                                        'pnlisGST.Update()
                                    End If

                                    If Not IsDBNull(ds.Tables("SRet").Rows(0)("Completed")) Then
                                        If ds.Tables("SRet").Rows(0)("Completed") = 0 Then
                                            chkCompleted.Checked = False
                                        Else
                                            chkCompleted.Checked = True
                                        End If
                                    End If

                                    ''/**Selvakumar-28-Feb-2013
                                    If Not IsDBNull(ds.Tables("SRet").Rows(0)("RaiseSales")) Then
                                        Dim intRaiseSales As Integer
                                        intRaiseSales = ds.Tables("SRet").Rows(0)("RaiseSales")
                                        If intRaiseSales = 1 Then
                                            usrctrlCustomer.UsrCtrlEnabled = False
                                            usrctrlCustomer.UsrCtrl_AcceptChanges()
                                        End If
                                    End If

                                    If Not IsDBNull(ds.Tables("SRet").Rows(0)("RaiseJob")) Then
                                        Dim intRaiseJob As Integer
                                        intRaiseJob = ds.Tables("SRet").Rows(0)("RaiseJob")
                                        If intRaiseJob = 1 Then
                                            usrctrlCustomer.UsrCtrlEnabled = False
                                            usrctrlCustomer.UsrCtrl_AcceptChanges()
                                        End If
                                    End If

                                    If Not IsDBNull(ds.Tables("SRet").Rows(0)("RaiseWO")) Then
                                        Dim intRaiseWO As Integer
                                        intRaiseWO = ds.Tables("SRet").Rows(0)("RaiseWO")
                                        If intRaiseWO = 1 Then
                                            usrctrlCustomer.UsrCtrlEnabled = False
                                            usrctrlCustomer.UsrCtrl_AcceptChanges()
                                        End If
                                    End If

                                    If Not IsDBNull(ds.Tables("SRet").Rows(0)("RaisePI")) Then
                                        Dim RaisePI As Integer = CInt(ds.Tables("SRet").Rows(0)("RaisePI"))
                                        Dim RaiseSales As Integer = CInt(ds.Tables("SRet").Rows(0)("RaiseSales"))
                                        If RaisePI = 1 Then
                                            If RaiseSales = 0 Then
                                                'divCancelled.Style.Add("display", "none")
                                                divCancelled.Style.Add("display", "table-cell")
                                                'divShortClose.Style.Add("display", "table-cell")
                                            End If
                                        End If
                                    End If

                                    ''Selvakumar-28-Feb-2013**/

                                    If Not IsDBNull(ds.Tables("SRet").Rows(0)("Cancelled")) Then
                                        If ds.Tables("SRet").Rows(0)("Cancelled") = 0 Then
                                            chkCancel.Checked = False
                                        Else
                                            chkCancel.Checked = True
                                        End If
                                    End If



                                    If CInt(ds.Tables("SRet").Rows(0)("Completed")) = 0 And CInt(ds.Tables("SRet").Rows(0)("Cancelled")) = 0 Then
                                        lblStatus.Text = "Open"
                                    ElseIf CInt(ds.Tables("SRet").Rows(0)("Completed")) = 1 Then
                                        lblStatus.Text = "Completed"
                                    ElseIf CInt(ds.Tables("SRet").Rows(0)("Completed")) = 2 Then
                                        lblStatus.Text = "Short Close"
                                    ElseIf CInt(ds.Tables("SRet").Rows(0)("Cancelled")) = 1 Then
                                        lblStatus.Text = "Cancelled"
                                    End If

                                    ''Dim intCompleted As Integer = 0
                                    ''Dim intCancelled As Integer = 0
                                    ''If Not IsDBNull(ds.Tables("SRet").Rows(0)("Completed")) Then
                                    ''    intCompleted = CInt(ds.Tables("SRet").Rows(0)("Completed"))
                                    ''    If intCompleted = 1 Then
                                    ''        divcomcan.Style.Add("display", "none")
                                    ''    ElseIf intCompleted = 2 Then
                                    ''        chkCancelled.Checked = False
                                    ''        divcomcan.Style.Add("display", "none")
                                    ''    End If
                                    ''End If

                                    ''If Not IsDBNull(ds.Tables("SRet").Rows(0)("Cancelled")) Then
                                    ''    intCancelled = CInt(ds.Tables("SRet").Rows(0)("Cancelled"))
                                    ''    If intCancelled = 1 Then
                                    ''        lblStatus.Text = "Cancelled"
                                    ''        chkCancelled.Checked = True
                                    ''        divcomcan.Style.Add("display", "table-cell")
                                    ''    End If
                                    ''End If

                                    ''If intCompleted = 0 And intCancelled = 0 Then
                                    ''    If Not IsDBNull(ds.Tables("SRet").Rows(0)("Reffered")) Then
                                    ''        Dim intReffered As Integer = CInt(ds.Tables("SRet").Rows(0)("Reffered"))
                                    ''        If intReffered = 1 Then
                                    ''            divcomcan.Style.Add("display", "none")
                                    ''        Else
                                    ''            divcomcan.Style.Add("display", "table-cell")
                                    ''        End If
                                    ''    End If
                                    ''End If


                                    Dim intCompleted As Integer = 0
                                    Dim intCancelled As Integer = 0
                                    If Not IsDBNull(ds.Tables("SRet").Rows(0)("Completed")) Then
                                        intCompleted = CInt(ds.Tables("SRet").Rows(0)("Completed"))
                                        If CInt(ds.Tables("SRet").Rows(0)("Completed")) = 1 Then
                                            divShortClose.Style.Add("display", "none")
                                            divCancelled.Style.Add("display", "none")
                                            hidStatusComplete.Value = 1
                                        ElseIf CInt(ds.Tables("SRet").Rows(0)("Completed")) = 2 Then
                                            divShortClose.Style.Add("display", "table-cell")
                                            divCancelled.Style.Add("display", "none")
                                            chkShortClose.Checked = True
                                            chkCancelled.Checked = False
                                        End If
                                    End If
                                    If Not IsDBNull(ds.Tables("SRet").Rows(0)("Cancelled")) Then
                                        intCancelled = CInt(ds.Tables("SRet").Rows(0)("Cancelled"))
                                        If CInt(ds.Tables("SRet").Rows(0)("Cancelled")) = 1 Then
                                            chkShortClose.Checked = False
                                            chkCancelled.Checked = True
                                            divShortClose.Style.Add("display", "none")
                                            divCancelled.Style.Add("display", "table-cell")
                                        End If
                                    End If

                                    If intCompleted = 0 And intCancelled = 0 Then
                                        If Not IsDBNull(ds.Tables("SRet").Rows(0)("RaiseSales")) Then
                                            Dim RaiseSales As Integer = CInt(ds.Tables("SRet").Rows(0)("RaiseSales"))
                                            If RaiseSales = 1 Then
                                                divShortClose.Style.Add("display", "table-cell")
                                                divCancelled.Style.Add("display", "none")
                                            Else
                                                divShortClose.Style.Add("display", "none")
                                                divCancelled.Style.Add("display", "table-cell")
                                            End If
                                        End If
                                        ''Selva-28-Feb-2013
                                        If Not IsDBNull(ds.Tables("SRet").Rows(0)("RaiseJob")) Then
                                            Dim RaiseJob As Integer = CInt(ds.Tables("SRet").Rows(0)("RaiseJob"))
                                            Dim RaiseSales As Integer = CInt(ds.Tables("SRet").Rows(0)("RaiseSales"))
                                            If RaiseSales = 0 Then
                                                If RaiseJob = 1 Then
                                                    divCancelled.Style.Add("display", "none")
                                                End If
                                            End If
                                        End If
                                        If Not IsDBNull(ds.Tables("SRet").Rows(0)("RaiseWO")) Then
                                            Dim RaiseWO As Integer = CInt(ds.Tables("SRet").Rows(0)("RaiseWO"))
                                            Dim RaiseSales As Integer = CInt(ds.Tables("SRet").Rows(0)("RaiseSales"))
                                            If RaiseSales = 0 Then
                                                If RaiseWO = 1 Then
                                                    divCancelled.Style.Add("display", "none")
                                                End If
                                            End If
                                        End If

                                        If Not IsDBNull(ds.Tables("SRet").Rows(0)("RaisePI")) Then
                                            Dim RaisePI As Integer = CInt(ds.Tables("SRet").Rows(0)("RaisePI"))
                                            Dim RaiseSales As Integer = CInt(ds.Tables("SRet").Rows(0)("RaiseSales"))
                                            If RaiseSales = 0 Then
                                                If RaisePI = 1 Then
                                                    divCancelled.Style.Add("display", "table-cell")
                                                End If
                                            End If
                                        End If

                                    End If

                                End If

                                ''/**Selvakumar-10-Aug-2011
                                Dim bolAllowApproval As Boolean = False
                                If ds.Tables("SRet1").Rows.Count > 0 Then
                                    For intRow As Integer = 0 To ds.Tables("SRet1").Rows.Count - 1
                                        If Not IsDBNull(ds.Tables("SRet1").Rows(intRow)("AllowDeletion")) Then
                                            If Val(ds.Tables("SRet1").Rows(intRow)("AllowDeletion")) <> 0 Then
                                                bolAllowApproval = True
                                                Exit For
                                            End If
                                        End If
                                    Next

                                    If bolAllowApproval = True Then
                                        Me.ClientScript.RegisterStartupScript(Me.GetType, "KeyEnableAppCtrl", "<SCRIPT type=text/javascript>EnableAppCtrls(0);</SCRIPT>")
                                        chkIsApproved.Enabled = False
                                    ElseIf chkIsApproved.Enabled = True Then
                                        If chkIsApproved.Checked = True Then
                                            Me.ClientScript.RegisterStartupScript(Me.GetType, "KeyEnableAppCtrl", "<SCRIPT type=text/javascript>EnableAppCtrls(1);</SCRIPT>")
                                        End If
                                    End If
                                End If
                                ''/**Selvakumar-10-Aug-2011

                                If ds.Tables("SRet").Rows(0)("isCollectionPlanned") = 1 Then
                                    rbtCollectionPlan.Checked = True
                                    PnlGrid.Style.Add("display", "table-cell")
                                    PnlCollectionIncharge.Style.Add("display", "table-cell")
                                    pnlGrandTotamt.Style.Add("display", "table-cell")
                                    hidChkPlan.Value = 1
                                Else
                                    rbtNoPlan.Checked = True
                                    PnlGrid.Style.Add("display", "none")
                                    PnlCollectionIncharge.Style.Add("display", "none")
                                    pnlGrandTotamt.Style.Add("display", "none")
                                    hidChkPlan.Value = 0
                                End If

                                If ds.Tables("SRet2").Rows.Count > 0 Then
                                    gv_collection.DataSource = ds.Tables("SRet2")
                                    gv_collection.DataBind()
                                    Session("SOdtCollectionPlan" + "_" + hidGID.Value) = ds.Tables("SRet2")
                                End If

                                If Not IsDBNull(ds.Tables("SRet").Rows(0)("CollectionInchargeID")) Then
                                    usrctrlCollectionIncharge.UsrCtrlText = ds.Tables("SRet").Rows(0)("CollectionIncharge")
                                    usrctrlCollectionIncharge.UsrCtrlValue = ds.Tables("SRet").Rows(0)("CollectionInchargeID")
                                    hidCollectionIncharge.Value = ds.Tables("SRet").Rows(0)("CollectionIncharge")
                                    hidCollectionInchargeID.Value = ds.Tables("SRet").Rows(0)("CollectionInchargeID")
                                    usrctrlCollectionIncharge.UsrCtrl_AcceptChanges()
                                End If

                                If Not IsDBNull(ds.Tables("SRet").Rows(0)("IdeatecInchargeID")) Then
                                    usrctrlIdeatecIncharge.UsrCtrlValue = ds.Tables("SRet").Rows(0)("IdeatecInchargeID")
                                    usrctrlIdeatecIncharge.UsrCtrlText = ds.Tables("SRet").Rows(0)("IdeatecIncharge")
                                    usrctrlIdeatecIncharge.UsrCtrl_AcceptChanges()
                                End If

                                'CalculateTotals()

                            End If
                        End If
                    End If
                End If
            End If


            ' New Sales Order opened from an uploaded file (Uploaded Files > Form = Sales Order > View)
            If Not Page.IsPostBack AndAlso Request.QueryString("id") Is Nothing AndAlso Not String.IsNullOrEmpty(Request.QueryString("UploadFileID")) Then
                sb_FillFromUpload()
            End If

            If hidconsodrpdwnvalue.Value <> "0" And hidconsodrpdwnvalue.Value <> "" Then
                Me.ClientScript.RegisterStartupScript(Me.GetType, "hidconsodrpdwn", "<SCRIPT type=text/javascript>fnconsodrpdwnchange();</SCRIPT>")
            End If
            ' Dim script As String = "<script type=""text/javascript"">window.open('" & "../Reports/RP_SalesOrder.aspx?SaleOrderID=" + strTraID + "&MailFlag=1" & "');</script>"
            'ClientScript.RegisterStartupScript(Me.GetType, "openWindow", script)


        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub


#Region "Sales Order from uploaded file"
    ''' <summary>
    ''' Reads the uploaded customer PO (UploadedFiles, ModuleID 130), shows it on the page and fills the
    ''' header (customer by GSTIN, reference, delivery address, due date, payment terms, remarks) and the
    ''' item grid (lines matched to the Item Master). Everything stays editable; nothing is saved here.
    ''' On Add, SalesOrderService.fnAdd attaches the file and marks it used (SOUploadAutoFill.AfterSave).
    ''' </summary>
    Private Sub sb_FillFromUpload()
        Dim fileID As Integer
        If Not Integer.TryParse(Request.QueryString("UploadFileID"), fileID) Then Return
        Dim enc As Func(Of String, String) = Function(s) HttpUtility.HtmlEncode(If(s, ""))
        Try
            Dim branchID As Integer = CInt(Session("BranchID"))
            Dim r As SOUploadResult = SOUploadAutoFill.Read(fileID, branchID, Now)
            phUploadDoc.Visible = True
            If r.ErrorMessage <> "" AndAlso r.FileName = "" Then
                litUploadInfo.Text = "<div class='so-doc-err'>" & enc(r.ErrorMessage) & "</div>"
                Return
            End If
            litUploadName.Text = enc(r.FileName)
            litUploadDoc.Text = "<iframe src='SOUploadFile.aspx?FileID=" & fileID & "' title='Uploaded document'></iframe>"
            Session("SOUploadFileID_" & hidGID.Value) = fileID

            Dim h As POHeader = If(r.Header, New POHeader())
            Dim found As New List(Of String), notFound As New List(Of String)

            ' ---- customer (by GSTIN), address, state, GST bill type, incharge: as picking the customer does
            If r.CustomerID > 0 Then
                usrctrlCustomer.UsrCtrlValue = CStr(r.CustomerID)
                usrctrlCustomer.UsrCtrlText = r.CustomerName
                usrctrlCustomer.UsrCtrl_AcceptChanges()
                Dim dsC As DataSet = dbac.fn_sp_DataSetTblNm("SP_02211_S_CustomerAddress", dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, r.CustomerID, 0), "CustAddress")
                If dsC IsNot Nothing AndAlso dsC.Tables("CustAddress").Rows.Count > 0 Then
                    Dim c As DataRow = dsC.Tables("CustAddress").Rows(0)
                    txtAddress.Text = Convert.ToString(c("Address1")) & Environment.NewLine & Convert.ToString(c("Address2")) & Environment.NewLine & Convert.ToString(c("City")) & " - " & Convert.ToString(c("Pincode"))
                    hidCustomerStateID.Value = If(IsDBNull(c("StateID")), "0", Convert.ToString(c("StateID")))
                    Dim gbt As String = If(IsDBNull(c("GSTBillType")), "0", Convert.ToString(c("GSTBillType")))
                    If gbt = "0" Then gbt = "-1"
                    If cboGSTBillType.Items.FindByValue(gbt) IsNot Nothing Then cboGSTBillType.SelectedValue = gbt
                    upGstBillType.Update()
                    If Not IsDBNull(c("IdeatecInchargeID")) AndAlso Convert.ToString(c("IdeatecInchargeID")) <> "0" Then
                        usrctrlIdeatecIncharge.UsrCtrlValue = c("IdeatecInchargeID")
                        usrctrlIdeatecIncharge.UsrCtrlText = Convert.ToString(c("IdeatecIncharge"))
                        usrctrlIdeatecIncharge.UsrCtrl_AcceptChanges()
                    End If
                End If
                btnnew.Value = "View"
                found.Add("Customer (GSTIN " & h.CustomerGSTIN & ")")
            ElseIf h.CustomerGSTIN <> "" AndAlso r.CustomerMatches > 1 Then
                litUploadInfo.Text = "<div class='so-doc-note'>GSTIN " & enc(h.CustomerGSTIN) & " is used by " & r.CustomerMatches & " customers: pick the customer.</div>"
            ElseIf h.CustomerGSTIN <> "" Then
                litUploadInfo.Text = "<div class='so-doc-note'>GSTIN " & enc(h.CustomerGSTIN) & " is not in the Customer Master: pick or create the customer.</div>"
                notFound.Add("Customer: GSTIN " & h.CustomerGSTIN & " is not in the Customer Master")
            Else
                notFound.Add("Customer GSTIN")
            End If

            ' ---- header fields
            If h.PONo <> "" Then
                txtReference.Text = If(h.PONo.Length > 50, h.PONo.Substring(0, 50), h.PONo)
                found.Add("Reference (PO No)")
            ElseIf h.DocType <> "QUOTATION" Then
                notFound.Add("PO No")
            End If
            If h.DeliveryAddress <> "" Then txtDeliveryAddress.Text = h.DeliveryAddress : found.Add("Delivery address")
            If h.DeliveryDate <> "" Then txtDueDate.Text = h.DeliveryDate : found.Add("Due date (delivery date)")
            If h.PaymentTerms <> "" Then
                Dim dm As Match = Regex.Match(h.PaymentTerms, "\b([0-9]{1,3})\s*days?\b", RegexOptions.IgnoreCase)
                Dim picked As Boolean = False
                If dm.Success Then
                    For Each li As ListItem In cboPaymentTerms.Items
                        If Regex.IsMatch(li.Text, "\b" & dm.Groups(1).Value & "\s*days?\b", RegexOptions.IgnoreCase) Then
                            cboPaymentTerms.ClearSelection() : li.Selected = True : picked = True : Exit For
                        End If
                    Next
                End If
                found.Add("Payment terms" & If(picked, "", " (in Remarks)"))
            End If
            If r.ExecutiveID > 0 Then
                usrctrlExecutive.UsrCtrlValue = CStr(r.ExecutiveID)
                usrctrlExecutive.UsrCtrlText = r.ExecutiveName
                usrctrlExecutive.UsrCtrl_AcceptChanges()
                btnExeNew.Text = "View"
                found.Add("Executive")
            End If
            Dim remParts As New List(Of String)
            If h.PONo <> "" Then remParts.Add("Customer PO " & h.PONo & If(h.PODate <> "", " dt " & h.PODate, ""))
            If h.DocType = "QUOTATION" AndAlso h.QuotationRef <> "" Then remParts.Add("Against our quotation " & h.QuotationRef & If(h.PODate <> "", " dt " & h.PODate, ""))
            If h.DocType <> "QUOTATION" AndAlso h.QuotationRef <> "" Then remParts.Add("Our quotation ref " & h.QuotationRef)
            If h.PaymentTerms <> "" Then remParts.Add("Payment: " & h.PaymentTerms)
            If remParts.Count > 0 Then
                txtRemarks.Text = String.Join("; ", remParts.ToArray())
                If txtRemarks.Text.Length > 250 Then txtRemarks.Text = txtRemarks.Text.Substring(0, 250)
            End If

            ' ---- item lines: matched lines go into the grid; the rest are listed for the user
            Dim grid As DataTable = SOUploadAutoFill.BuildGridTable(r, r.CustomerID, branchID, Now)
            If grid.Rows.Count > 0 Then
                Session("SessSO" & "_" & hidGID.Value) = grid
                If cmbAgainst.SelectedValue = "1" AndAlso IsNumeric(hidCustomerStateID.Value) Then
                    HidCustomerChange_ValueChanged(Me, EventArgs.Empty)   ' tax lines + totals, as after picking a customer
                End If
            End If

            If r.ErrorMessage <> "" Then litUploadInfo.Text &= "<div class='so-doc-err'>" & enc(r.ErrorMessage) & "</div>"
        Catch ex As Exception
            phUploadDoc.Visible = True
            litUploadInfo.Text = "<div class='so-doc-err'>Could not read the uploaded file: " & enc(ex.Message) & "</div>"
        End Try
    End Sub
#End Region

    Sub sb_loadGrid(ByVal sender As Object, ByVal e As EventArgs) Handles hidGridFill.ValueChanged
        Try
            Me.THIRDLEVEL.gridFill()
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
            If (arRights(6).ToLower = "y") Then
                hidreateoverride.Value = "1"
            Else
                hidreateoverride.Value = "0"
            End If
            If ((arRights(0).ToLower = "y") Or (arRights(1).ToLower = "y")) Then
                If (hidso.Value > 0) Then
                    BtnManageimg.Style.Add("display", "table-cell")
                End If
            Else
                BtnManageimg.Style.Add("display", "none")
            End If
            If arRights(8) = "Y" Then
                chkIsApproved.Enabled = True
                usrctrlApprovedUser.UsrCtrlEnabled = True
            Else
                chkIsApproved.Enabled = False
                usrctrlApprovedUser.UsrCtrlEnabled = False
            End If
            usrctrlApprovedUser.UsrCtrl_AcceptChanges()
            hidApprovalRights.Value = arRights(8)
            uplIsApproved.Update()


            usrctrlApprovedUser.UsrCtrlEnabled = False
            usrctrlApprovedUser.UsrCtrl_AcceptChanges()


            If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        Try
            dbac.ModuleId = ModuleRights.ModuleEnumtype.SALESORDER
            hid_ModID.Value = dbac.ModuleId
            Dim strpath As String = Request.CurrentExecutionFilePath.ToString
            dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_FocusDDL(ByVal StrctrlNm As String)
        Try
            Dim usrSL As Usr_Ctrl_SearchListVer2 = CType(Me.usrctrlCustomer, Usr_Ctrl_SearchListVer2)
            Dim pn As TextBox = CType(usrSL.FindControl("txtsearch"), TextBox)
            Dim scr As ScriptManager = CType(Me.ScriptManager1, ScriptManager)
            scr.SetFocus(pn)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Sub sb_SessClear(ByVal sender As Object, ByVal e As EventArgs) Handles hid_SessClear.ValueChanged
        Try
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            hidmode.Value = "0"
            Session("SalesOrderflag") = Nothing
            Session("SessSOID" + "_" + hidGID.Value) = Nothing
            Session("SessConsolidateItemDetailsID" + "_" + hidGID.Value) = Nothing
            Session("SO_OthChargeID" + "_" + hidGID.Value) = Nothing
            If Not (Session("SessSO" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessSO" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessSO" + "_" + hidGID.Value) = dt
            End If
            Dim gv As GridView, obj As Object
            Dim dtProformaInvoiceTax As New DataTable
            If Not (Session("SOTax" + "_" + hidGID.Value) Is Nothing) Then
                dtProformaInvoiceTax = CType(Session("SOTax" + "_" + hidGID.Value), DataTable)
                dtProformaInvoiceTax.Rows.Clear()
                dtProformaInvoiceTax.AcceptChanges()
                Session("SOTax" + "_" + hidGID.Value) = dtProformaInvoiceTax
            End If
            gvtax.DataSource = dtProformaInvoiceTax
            gvtax.DataBind()
            pnlTax.Update()

            If Not (Session("SO_OthCharge" + "_" + hidGID.Value) Is Nothing) Then
                Dim dtC As DataTable
                dtC = CType(Session("SO_OthCharge" + "_" + hidGID.Value), DataTable)
                dtC.Rows.Clear()
                dtC.AcceptChanges()
                Session("SO_OthCharge" + "_" + hidGID.Value) = dtC
            End If
            obj = FIFTHLEVEL.FindControl("SECONDLEVEL") ' resetting other charges grid
            obj.bolHeaderFlag = False
            obj.GridView_DataBind()
            obj.GridHeader()
            gv = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            gv.FooterRow.Visible = False
            gv.Rows(0).Visible = False

            Me.THIRDLEVEL.gridFill()
            Me.THIRDLEVEL.sb_ctrlEnable()
            'Me.FIFTHLEVEL.sb_ctrlEnable()

            Me.FIFTHLEVEL.gridFill()
            FIFTHLEVEL.loadDropdown()

            ImgBtnItem.ImageUrl = Nothing
            Hvrimg.Src = Nothing
            ImgBtnItem.Visible = False
            DivIMG.Visible = False
            UplImage.Update()
            DivPDF.Visible = False
            UpnlPdf.Update()

            sb_FocusDDL("usrctrlCustomer")
            hidso.Value = "0"
            'BtnPdfItem.Style.Add("display", "none")
            ImgBtnItem.Style.Add("display", "none")

            If Not (Session("SOdtCollectionPlan" + "_" + hidGID.Value) Is Nothing) Then
                dtCollectionPlan = CType(Session("SOdtCollectionPlan" + "_" + hidGID.Value), DataTable)
                dtCollectionPlan.Rows.Clear()
                dtCollectionPlan.AcceptChanges()
                Session("SOdtCollectionPlan" + "_" + hidGID.Value) = dtCollectionPlan
            End If
            gv_collection.DataSource = dtCollectionPlan
            gv_collection.DataBind()
            gv_collection.CancelEdit()
            dtCollection()
            UpnlgvCollection.Update()

            If Not (Session("SessConsolidateItemDetails" + "_" + hidGID.Value) Is Nothing) Then
                Dim dtSOI As DataTable
                dtSOI = CType(Session("SessConsolidateItemDetails" + "_" + hidGID.Value), DataTable)
                dtSOI.Rows.Clear()
                dtSOI.AcceptChanges()
                Session("SessConsolidateItemDetails" + "_" + hidGID.Value) = dtSOI
            End If
            SIXTHLEVEL.gridFill()

            If Not (Session("SessConsolidateItemsPop" + "_" + hidGID.Value) Is Nothing) Then
                Dim dtSOIP As DataTable
                dtSOIP = CType(Session("SessConsolidateItemsPop" + "_" + hidGID.Value), DataTable)
                dtSOIP.Rows.Clear()
                dtSOIP.AcceptChanges()
                Session("SessConsolidateItemsPop" + "_" + hidGID.Value) = dtSOIP
            End If

            'Dim dtConSummary As New DataTable()
            'Dim PartNumberS As New DataColumn("PartNumber")
            'Dim ItemS As New DataColumn("Item")
            'Dim ItemIdS As New DataColumn("ItemId")
            'Dim QuotationIDS As New DataColumn("QuotationID")
            'Dim QuotationDetailIDS As New DataColumn("QuotationDetailID")
            'Dim ItemDetailIDS As New DataColumn("ItemDetailID")
            'Dim QtyS As New DataColumn("Qty")
            'Dim UOMS As New DataColumn("UOM")
            'Dim UOMIdS As New DataColumn("UOMId")
            'Dim uomscaleS As New DataColumn("uomscale")
            'Dim VoucherIDS As New DataColumn("VoucherID")
            'Dim VoucherDetailIDS As New DataColumn("VoucherDetailID")
            'Dim ConsolidateItemIDS As New DataColumn("ConsolidateItemID")
            'Dim AllowDeletionS As New DataColumn("AllowDeletion")
            'Dim ICURRENT_AMDS As New DataColumn("ICURRENT_AMD")

            'dtConSummary.Columns.Add(PartNumberS)
            'dtConSummary.Columns.Add(ItemS)
            'dtConSummary.Columns.Add(ItemIdS)
            'dtConSummary.Columns.Add(QuotationIDS)
            'dtConSummary.Columns.Add(QuotationDetailIDS)
            'dtConSummary.Columns.Add(ItemDetailIDS)
            'dtConSummary.Columns.Add(QtyS)
            'dtConSummary.Columns.Add(UOMS)
            'dtConSummary.Columns.Add(UOMIdS)
            'dtConSummary.Columns.Add(uomscaleS)
            'dtConSummary.Columns.Add(VoucherIDS)
            'dtConSummary.Columns.Add(VoucherDetailIDS)
            'dtConSummary.Columns.Add(ConsolidateItemIDS)
            'dtConSummary.Columns.Add(AllowDeletionS)
            'dtConSummary.Columns.Add(ICURRENT_AMDS)

            'HttpContext.Current.Session("SessConsolidateItemsPop") = dtConSummary
            Session("SOdtCollectionPlan" + "_" + hidGID.Value) = Nothing

            hidCollectionIncharge.Value = ""
            hidCollectionInchargeID.Value = ""

            usrctrlCollectionIncharge.UsrCtrlValue = ""
            usrctrlCollectionIncharge.UsrCtrlText = ""
            usrctrlCollectionIncharge.UsrCtrlEnabled = True
            usrctrlCollectionIncharge.UsrCtrl_AcceptChanges()
            hidChkPlan.Value = 0

            rbtNoPlan.Checked = True
            hidChkPlan.Value = 0
            rbtNoPlan.Enabled = True
            hidGrandTotalAmount.Value = ""
            pnlHidden.Update()
            upnlCollectionPlan.Update()

            hidconsodrpdwnvalue.Value = "0"
            pnlconsodrpdwn.Style.Add("Display", "none")
            pnlconsolidatesummary.Style.Add("Display", "none")
            uplconsodrpdwn.Update()
            uplconsolidatesummary.Update()
            UpdatePanelCtrl.Update()

            pnltaxsum.Style.Add("Display", "none")
            
            sb_FocusDDL("usrctrlCustomer")

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Private Function OptionValue(ByVal dt As DataTable, ByVal intKey As Integer) As String
        Dim dr() As DataRow
        Dim str As String = ""

        dr = dt.Select("[Key]=" & intKey)
        If dr.Length > 0 Then
            str = UCase(dr(0)("Value"))
        End If
        Return str
    End Function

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
        cmd.Parameters.AddWithValue("@TransRefID", CInt(hidso.Value))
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


            If Not Session("TBLPRIMARYV" + "_" + hidGID.Value) Is Nothing Then
                ds.Clear()
                Session("TBLPRIMARYV" + "_" + hidGID.Value) = ds.Tables
            End If

            If Not Session("TBLPDF" + "_" + hidGID.Value) Is Nothing Then
                ds.Clear()
                Session("TBLPDF" + "_" + hidGID.Value) = ds.Tables
            End If

            strparam = dbac.fn_concat("TransRefID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidso.Value, 1)
            strparam &= dbac.fn_concat("TransModID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_ModID.Value, 0)
            strSQL = "USP_S_ImagePDFViewer"
            ds = dbac.fn_sp_DataSet(strSQL, strparam, 300)
            Session("TBLPRIMARY" + "_" + hidGID.Value) = ds.Tables(0)
            Dim DT As New DataTable
            DT = Session("TBLPRIMARY" + "_" + hidGID.Value)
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
        strparam = dbac.fn_concat("TransRefID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidso.Value, 1)
        strparam &= dbac.fn_concat("TransModID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_ModID.Value, 0)
        strSQL = "USP_S_ImagePDFViewerSET"
        ds = dbac.fn_sp_DataSet(strSQL, strparam, 300)
        Session("TBLPDF" + "_" + hidGID.Value) = ds.Tables(0)
        Dim dt As New DataTable
        dt = Session("TBLPDF" + "_" + hidGID.Value)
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
    Protected Sub hidAgainstChange_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidAgainstChange.ValueChanged
        Try
            If Not (Session("SessSO" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessSO" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessSO" + "_" + hidGID.Value) = dt
            End If
            Me.THIRDLEVEL.gridFill()

            If Not (Session("SOTax" + "_" + hidGID.Value) Is Nothing) Then
                dt = CType(Session("SOTax" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SOTax" + "_" + hidGID.Value) = dt
            End If
            gvtax.DataSource = dt
            gvtax.DataBind()
            pnlTax.Update()

            'Session("SO_OthChargeID" + "_" + hidGID.Value) = Nothing
            'If Not (Session("SO_OthCharge" + "_" + hidGID.Value) Is Nothing) Then
            '    Dim dtC As DataTable
            '    dtC = CType(Session("SO_OthCharge" + "_" + hidGID.Value), DataTable)
            '    dtC.Rows.Clear()
            '    dtC.AcceptChanges()
            '    Session("SO_OthCharge" + "_" + hidGID.Value) = dtC
            'End If

            UpdatePanelCtrl.Update()

            'sb_FocusDDL("usrctrlCustomer")

            'If cmbAgainst.SelectedValue = "2" Then
            '    'panelQNo.Style.Add("display", "table-cell")
            '    'pnlQno.Update()
            '    sb_QNo(sender, e)
            'End If

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub cbotype_Init(ByVal sender As Object, ByVal e As EventArgs)
        Dim cbotype As ASPxComboBox = CType(sender, ASPxComboBox)
        Dim container As GridViewEditFormTemplateContainer = TryCast(cbotype.NamingContainer, GridViewEditFormTemplateContainer)
        If container.Grid.IsNewRowEditing = False Then
            cbotype.TextField = "Type"
            cbotype.ValueField = "CollectionType"
            cbotype.DataBind()
            cbotype.Value = (DataBinder.Eval(container.DataItem, "CollectionType"))
            cbotype.Text = (DataBinder.Eval(container.DataItem, "Type"))
        End If

    End Sub

    Protected Sub cboCollectionPlan_Init(ByVal sender As Object, ByVal e As EventArgs)
        Try
            Dim cboCollectionPlan As ASPxComboBox = CType(sender, ASPxComboBox)
            Dim container As GridViewEditFormTemplateContainer = TryCast(cboCollectionPlan.NamingContainer, GridViewEditFormTemplateContainer)
            If (container.Grid.IsNewRowEditing) Then
                cboCollectionPlan.DataSource = Session("SOcboCollectionPlan" + "_" + hidGID.Value)
                cboCollectionPlan.TextField = "Name"
                cboCollectionPlan.ValueField = "CollectionPlanID"
                cboCollectionPlan.DataBind()
                cboCollectionPlan.SelectedIndex = -1
            Else
                cboCollectionPlan.DataSource = Session("SOcboCollectionPlan" + "_" + hidGID.Value)
                cboCollectionPlan.TextField = "Name"
                cboCollectionPlan.ValueField = "CollectionPlanID"
                cboCollectionPlan.DataBind()
                cboCollectionPlan.Value = (DataBinder.Eval(container.DataItem, "CollectionPlanID"))
                cboCollectionPlan.Text = (DataBinder.Eval(container.DataItem, "CollectionPlanName"))
            End If

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub hidPostBack_ValueChanged(sender As Object, e As EventArgs) Handles hidPostBack.ValueChanged
        Try
            pnlCollectionPlan.Style.Add("display", "table-cell")
            upnlCollectionPlan.Update()
            'rbtNoPlan.Checked = True

            If hidChkPlan.Value = 1 Then
                rbtCollectionPlan.Checked = True
                PnlGrid.Style.Add("display", "table-cell")
                PnlCollectionIncharge.Style.Add("display", "table-cell")
                pnlGrandTotamt.Style.Add("display", "table-cell")

                usrctrlCollectionIncharge.UsrCtrlText = hidCollectionIncharge.Value
                usrctrlCollectionIncharge.UsrCtrlValue = hidCollectionInchargeID.Value
                usrctrlCollectionIncharge.UsrCtrl_AcceptChanges()
            Else
                If Not rbtNoPlan.Checked = True Or rbtCollectionPlan.Checked = True Then
                    rbtNoPlan.Checked = True
                    PnlGrid.Style.Add("display", "none")
                    PnlCollectionIncharge.Style.Add("display", "none")
                    pnlGrandTotamt.Style.Add("display", "none")
                End If
            End If

            pnlHidden.Update()
            upnlCollectionPlan.Update()

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub


    Protected Sub dtCollection()
        Try
            dtCollectionPlan.Columns.Add("SaleOrderCollectionPlanID", GetType(Integer))
            dtCollectionPlan.Columns.Add("SaleOrderID", GetType(Integer))
            dtCollectionPlan.Columns.Add("CollectionPlanID", GetType(Integer))
            dtCollectionPlan.Columns.Add("CollectionPlanName", GetType(String))
            dtCollectionPlan.Columns.Add("CollectionType", GetType(Integer))
            dtCollectionPlan.Columns.Add("Type", GetType(String))
            dtCollectionPlan.Columns.Add("CollectionPlanCoveringID", GetType(Integer))
            dtCollectionPlan.Columns.Add("CollectionPlanCovering", GetType(String))
            dtCollectionPlan.Columns.Add("CollectionPercent", GetType(Decimal))
            dtCollectionPlan.Columns.Add("Amount", GetType(Decimal))
            dtCollectionPlan.Columns.Add("Mode", GetType(String))
            dtCollectionPlan.AcceptChanges()
            Session("SOdtCollectionPlan" + "_" + hidGID.Value) = dtCollectionPlan
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub gv_collection_AfterPerformCallback(sender As Object, e As ASPxGridViewAfterPerformCallbackEventArgs) Handles gv_collection.AfterPerformCallback
        Dim grid As ASPxGridView = CType(sender, ASPxGridView)
        If Not grid.JSProperties.ContainsKey("cpIsEditing") Then grid.JSProperties.Add("cpIsEditing", Nothing)
        grid.JSProperties("cpIsEditing") = grid.IsEditing

        gv_collection.DataSource = Session("SOdtCollectionPlan" + "_" + hidGID.Value)
        gv_collection.DataBind()
        gv_collection.JSProperties("cpSummary") = gv_collection.GetTotalSummaryValue(gv_collection.TotalSummary("CollectionPercent"))
        gv_collection.JSProperties("cpAmountSummary") = gv_collection.GetTotalSummaryValue(gv_collection.TotalSummary("Amount"))

    End Sub

    Protected Sub gv_collection_RowDeleting(sender As Object, e As DevExpress.Web.Data.ASPxDataDeletingEventArgs) Handles gv_collection.RowDeleting
        Try
            Dim delstr As String = ""
            Dim del As String = e.Keys("SaleOrderCollectionPlanID")
            dtCollectionPlan = Session("SOdtCollectionPlan" + "_" + hidGID.Value)

            Dim drd() As DataRow
            drd = dtCollectionPlan.Select("SaleOrderCollectionPlanID =" & del)
            If Not Session("SODelCollectionPlantable" + "_" + hidGID.Value) Is Nothing Then
                delstr = Session("SODelCollectionPlantable" + "_" + hidGID.Value) & ","
            End If

            For intK As Integer = 0 To drd.Length - 1
                delstr = delstr + drd(intK)("SaleOrderCollectionPlanID").ToString & ","
            Next

            delstr = delstr.TrimEnd(",")
            Session("SODelCollectionPlantable" + "_" + hidGID.Value) = delstr
            dtCollectionPlan.Rows.Remove(drd(0))
            gv_collection.CancelEdit()
            e.Cancel = True
            dtCollectionPlan.AcceptChanges()
            gv_collection.DataSource = dtCollectionPlan
            gv_collection.DataBind()
            Session("SOdtCollectionPlan" + "_" + hidGID.Value) = dtCollectionPlan

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub hidokGrid_ValueChanged(sender As Object, e As EventArgs) Handles hidokGrid.ValueChanged
        Try
            dtCollectionPlan = Session("SOdtCollectionPlan" + "_" + hidGID.Value)

            If Not dtCollectionPlan Is Nothing Then
                If dtCollectionPlan.Rows.Count > 0 Then

                    For i = 0 To dtCollectionPlan.Rows.Count - 1

                        Dim delstr As String = ""
                        Dim del As String = ""
                        del = dtCollectionPlan.Rows(i)("SaleOrderCollectionPlanID")
                        Dim drd() As DataRow
                        drd = dtCollectionPlan.Select("SaleOrderCollectionPlanID =" & del)
                        If Not Session("SODelCollectionPlantable" + "_" + hidGID.Value) Is Nothing Then
                            delstr = Session("SODelCollectionPlantable" + "_" + hidGID.Value) & ","
                        End If
                        For intK As Integer = 0 To drd.Length - 1
                            delstr = delstr + drd(intK)("SaleOrderCollectionPlanID").ToString & ","
                        Next
                        delstr = delstr.TrimEnd(",")
                        Session("SODelCollectionPlantable" + "_" + hidGID.Value) = delstr
                        dtCollectionPlan.Rows(i).Delete()

                    Next

                    gv_collection.CancelEdit()
                    dtCollectionPlan.AcceptChanges()
                    gv_collection.DataSource = dtCollectionPlan
                    gv_collection.DataBind()
                    Session("SOdtCollectionPlan" + "_" + hidGID.Value) = dtCollectionPlan
                    UpnlgvCollection.Update()

                End If
            End If

            PnlGrid.Style.Add("display", "none")
            PnlCollectionIncharge.Style.Add("display", "none")
            pnlGrandTotamt.Style.Add("display", "none")

            hidCollectionIncharge.Value = ""
            hidCollectionInchargeID.Value = ""

            usrctrlCollectionIncharge.UsrCtrlText = hidCollectionIncharge.Value
            usrctrlCollectionIncharge.UsrCtrlValue = hidCollectionInchargeID.Value
            usrctrlCollectionIncharge.UsrCtrl_AcceptChanges()

            pnlHidden.Update()
            upnlCollectionPlan.Update()


        Catch ex As Exception

        End Try
    End Sub

    Protected Sub gv_collection_RowInserting(sender As Object, e As DevExpress.Web.Data.ASPxDataInsertingEventArgs) Handles gv_collection.RowInserting
        Try

            dtCollectionPlan = Session("SOdtCollectionPlan" + "_" + hidGID.Value)
            Dim dr As DataRow

            'Dim usrctrlCollectionPlan As Usr_Ctrl_SearchListVer2 = TryCast(gv_collection.FindEditFormTemplateControl("usrctrlCollectionPlan"), Usr_Ctrl_SearchListVer2)
            Dim cboCollectionPlan As ASPxComboBox = TryCast(gv_collection.FindEditFormTemplateControl("cboCollectionPlan"), ASPxComboBox)
            Dim cbotype As ASPxComboBox = TryCast(gv_collection.FindEditFormTemplateControl("cbotype"), ASPxComboBox)
            Dim txtCollectionPlanCovering As ASPxComboBox = TryCast(gv_collection.FindEditFormTemplateControl("cboCollectionPlanCovering"), ASPxComboBox)
            Dim txtCollectionPer As ASPxTextBox = TryCast(gv_collection.FindEditFormTemplateControl("txtCollectionPer"), ASPxTextBox)
            Dim txtAmount As ASPxTextBox = TryCast(gv_collection.FindEditFormTemplateControl("txtAmount"), ASPxTextBox)

            dr = dtCollectionPlan.NewRow
            If gv_collection.VisibleRowCount = 0 Then
                dr("SaleOrderCollectionPlanID") = 1
            Else
                dr("SaleOrderCollectionPlanID") = gv_collection.GetRowValues((gv_collection.VisibleRowCount - 1), "SaleOrderCollectionPlanID").ToString + 1
            End If

            dr("CollectionPlanID") = hidCollectionPlanID.Value
            dr("CollectionPlanName") = hidCollectionPlan.Value
            dr("CollectionType") = cbotype.SelectedItem.Value
            dr("Type") = cbotype.SelectedItem.Text
            dr("CollectionPlanCovering") = hidCollectionPlanCovering.Value
            dr("CollectionPlanCoveringID") = hidCollectionPlanCoveringID.Value
            dr("CollectionPercent") = txtCollectionPer.Text
            dr("Amount") = txtAmount.Text
            dr("Mode") = "I"


            If gv_collection.IsEditing Then
                gv_collection.CancelEdit()
            End If
            gv_collection.CancelEdit()
            e.Cancel = True
            dtCollectionPlan.Rows.Add(dr)
            gv_collection.DataSource = dtCollectionPlan
            gv_collection.DataBind()
            Session("SOdtCollectionPlan" + "_" + hidGID.Value) = dtCollectionPlan

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub gv_collection_RowUpdating(sender As Object, e As DevExpress.Web.Data.ASPxDataUpdatingEventArgs) Handles gv_collection.RowUpdating
        Try

            dtCollectionPlan = Session("SOdtCollectionPlan" + "_" + hidGID.Value)
            Dim str As String = e.Keys("SaleOrderCollectionPlanID")
            Dim dru() As DataRow

            Dim cboCollectionPlan As ASPxComboBox = TryCast(gv_collection.FindEditFormTemplateControl("cboCollectionPlan"), ASPxComboBox)
            Dim cbotype As ASPxComboBox = TryCast(gv_collection.FindEditFormTemplateControl("cbotype"), ASPxComboBox)
            Dim cboCollectionPlanCovering As ASPxComboBox = TryCast(gv_collection.FindEditFormTemplateControl("cboCollectionPlanCovering"), ASPxComboBox)
            Dim txtCollectionPer As ASPxTextBox = TryCast(gv_collection.FindEditFormTemplateControl("txtCollectionPer"), ASPxTextBox)
            Dim txtAmount As ASPxTextBox = TryCast(gv_collection.FindEditFormTemplateControl("txtAmount"), ASPxTextBox)

            dru = dtCollectionPlan.Select("SaleOrderCollectionPlanID = " & str)
            For IntJ As Integer = 0 To dru.Length - 1
                dru(IntJ)("Amount") = txtAmount.Text
                dru(IntJ)("CollectionPercent") = txtCollectionPer.Text

                If hidcboType.Value <> "" Then
                    dru(IntJ)("Type") = hidcboType.Value
                    If dru(IntJ)("Type") = cbotype.Text Then
                        dru(IntJ)("Type") = hidcboType.Value
                        dru(IntJ)("CollectionType") = hidcboTypeID.Value
                    Else
                        dru(IntJ)("Type") = cbotype.Text
                    End If
                End If
                If hidCollectionPlan.Value <> "" Then
                    dru(IntJ)("CollectionPlanName") = hidCollectionPlan.Value
                    If dru(IntJ)("CollectionPlanName") = cboCollectionPlan.Text Then
                        dru(IntJ)("CollectionPlanID") = hidCollectionPlanID.Value
                        dru(IntJ)("CollectionPlanName") = hidCollectionPlan.Value
                    Else
                        dru(IntJ)("CollectionPlanName") = cboCollectionPlan.Text
                    End If
                End If

                If hidCollectionPlanCoveringID.Value <> "" Then
                    If dru(IntJ)("CollectionPlanCovering") = cboCollectionPlanCovering.Text Then
                        dru(IntJ)("CollectionPlanCovering") = hidCollectionPlanCovering.Value
                        dru(IntJ)("CollectionPlanCoveringID") = hidCollectionPlanCoveringID.Value
                    Else
                        dru(IntJ)("CollectionPlanCovering") = cboCollectionPlanCovering.Text
                        dru(IntJ)("CollectionPlanCoveringID") = hidCollectionPlanCoveringID.Value
                    End If
                End If


            Next
            gv_collection.CancelEdit()
            e.Cancel = True
            dtCollectionPlan.AcceptChanges()
            gv_collection.DataSource = dtCollectionPlan
            gv_collection.DataBind()
            Session("SOdtCollectionPlan" + "_" + hidGID.Value) = dtCollectionPlan

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub BranchFill()
        Try
            Collection()

            Dim dtbranch As New DataTable
            dtbranch = Session("SOcboCollectionPlan" + "_" + hidGID.Value)
            Dim ds As New DataSet
            Dim strparam = ""
            strparam = dbac.fn_concat("Name ", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 0)
            ds = dbac.fn_sp_DataSet("USP_10072_S_CollectionPlan", strparam)
            dtbranch = ds.Tables(0)
            dtbranch.AcceptChanges()
            Session("SOcboCollectionPlan" + "_" + hidGID.Value) = dtbranch

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub Collection()
        Dim dtCollection As New DataTable
        dtCollection.Columns.Add("CollectionPlanID", GetType(Integer))
        dtCollection.Columns.Add("Name", GetType(String))
        dtCollection.AcceptChanges()
        Session("SOcboCollectionPlan" + "_" + hidGID.Value) = dtCollection
    End Sub


    Protected Sub cboCollectionPlanCovering_Init(ByVal sender As Object, ByVal e As EventArgs)
        Dim cboCPC As ASPxComboBox = CType(sender, ASPxComboBox)
        Dim container As GridViewEditFormTemplateContainer = TryCast(cboCPC.NamingContainer, GridViewEditFormTemplateContainer)
        If container.Grid.IsNewRowEditing = False Then
            cboCPC.TextField = "CollectionPlanCovering"
            cboCPC.ValueField = "CollectionPlanCoveringID"
            cboCPC.DataBind()
            cboCPC.Value = (DataBinder.Eval(container.DataItem, "CollectionPlanCoveringID"))
            cboCPC.Text = (DataBinder.Eval(container.DataItem, "CollectionPlanCovering"))
        End If


    End Sub

    Protected Sub hidColseGrid_ValueChanged(sender As Object, e As EventArgs) Handles hidColseGrid.ValueChanged
        Try

            hidErrmsg.Value = hidStrErrmsg.Value

            pnlCollectionPlan.Style.Add("display", "none")
            upnlCollectionPlan.Update()
            pnlHidden.Update()

        Catch ex As Exception

        End Try
    End Sub

    'Public Sub CalculateTotals()
    '    Try

    '        Dim dbltotothamt As Double, totalamt As Double, j As Integer
    '        Dim Dvaq As DataView

    '        If Not ds.Tables("SRet1") Is Nothing Then
    '            Dim dt As New DataTable
    '            dt = ds.Tables("SRet1")
    '            If Not dt Is Nothing Then
    '                If dt.Rows.Count > 0 Then
    '                    Dvaq = dt.DefaultView
    '                    Dvaq.RowFilter = "ICURRENT_AMD<>'D'"
    '                    For j = 0 To Dvaq.Count - 1
    '                        If Not IsDBNull(Dvaq(j)("Amount")) Then
    '                            totalamt += Dvaq(j)("Amount")
    '                        End If
    '                    Next
    '                End If
    '            End If
    '        End If

    '        hidGrandTotalAmount.Value = totalamt
    '        lblGrandTotalAmount.Text = hidGrandTotalAmount.Value
    '        pnlHidden.Update()

    '    Catch ex As Exception

    '    End Try
    'End Sub

    Protected Sub hidConsolidatePostBack_ValueChanged(sender As Object, e As EventArgs) Handles hidConsolidatePostBack.ValueChanged
        Try
            UpnlConsolidate.Update()
            Dim dt As New DataTable
            Dim dtPop As New DataTable
            dt = CType(HttpContext.Current.Session("SessConsolidateItemDetails" + "_" + hidGID.Value), DataTable)
            dtPop = CType(HttpContext.Current.Session("SessConsolidateItemsPop" + "_" + hidGID.Value), DataTable)

            If Not HttpContext.Current.Session("SessConsolidateItemsPop" + "_" + hidGID.Value) Is Nothing Then

                Dim drRemoveICur_AMD() As DataRow = dt.Select("ICURRENT_AMD='X'")
                If drRemoveICur_AMD.Length > 0 Then
                    dt.Rows.Remove(drRemoveICur_AMD(0))
                End If
                dt.AcceptChanges()

                Dim dritem() As DataRow

                dritem = dtPop.Select("ItemDetailID = " & CInt(hidItemDetailID.Value) & " AND QuotationDetailID = " & CInt(hidQuotationDetailID.Value))

                If dritem.Length = 0 Then
                    If Not (Session("SessConsolidateItemDetails" + "_" + hidGID.Value) Is Nothing) Then
                        dt = CType(Session("SessConsolidateItemDetails" + "_" + hidGID.Value), DataTable)
                        dt.Rows.Clear()
                        dt.AcceptChanges()
                        Session("SessConsolidateItemDetails" + "_" + hidGID.Value) = dt
                    End If
                    Me.SIXTHLEVEL.gridFill()
                    GRD_Conspop.Style.Add("Display", "table-cell")
                    UpnlConsolidate.Update()
                Else
                    'If dt.Rows.Count > 1 Then
                    If Not (Session("SessConsolidateItemDetails" + "_" + hidGID.Value) Is Nothing) Then
                        dt = CType(Session("SessConsolidateItemDetails" + "_" + hidGID.Value), DataTable)
                        dt.Rows.Clear()
                        dt.AcceptChanges()
                        Session("SessConsolidateItemDetails" + "_" + hidGID.Value) = dt
                    End If

                    For inti = 0 To dritem.Length - 1
                        'If dritem(inti)("ItemDetailID") = dritem(0)("ItemDetailID") Or dritem(inti)("QuotationDetailID") = dritem(0)("QuotationDetailID") Then
                        Dim dritemFill As DataRow = dt.NewRow()
                        dritemFill("PartNumber") = dritem(inti)("PartNumber")
                        dritemFill("Item") = dritem(inti)("Item")
                        dritemFill("ItemId") = dritem(inti)("ItemId")
                        dritemFill("QuotationID") = dritem(inti)("QuotationID")
                        dritemFill("QuotationDetailID") = dritem(inti)("QuotationDetailID")
                        dritemFill("ItemDetailID") = dritem(inti)("ItemDetailID")
                        dritemFill("Qty") = dritem(inti)("Qty")
                        dritemFill("UOM") = dritem(inti)("UOM")
                        dritemFill("UOMId") = dritem(inti)("UOMId")
                        dritemFill("uomscale") = dritem(inti)("uomscale")
                        dritemFill("VoucherID") = dritem(inti)("VoucherID")
                        dritemFill("VoucherDetailID") = dritem(inti)("VoucherDetailID")
                        dritemFill("ConsolidateItemID") = dritem(inti)("ConsolidateItemID")
                        dritemFill("AllowDeletion") = dritem(inti)("AllowDeletion")
                        dt.Rows.Add(dritemFill)
                        'End If
                    Next
                    dt.AcceptChanges()
                    HttpContext.Current.Session("SessConsolidateItemDetails" + "_" + hidGID.Value) = dt
                    Me.SIXTHLEVEL.gridFill()
                    GRD_Conspop.Style.Add("Display", "table-cell")
                    UpnlConsolidate.Update()
                    'End If
                End If
            End If
            pnlHidden.Update()
            'Me.ClientScript.RegisterStartupScript(Me.GetType, "fnLock", "<script language='javascript'>fnlock();</script>")
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub hidconsodrpdwnchange_ValueChanged(sender As Object, e As EventArgs) Handles hidconsodrpdwnchange.ValueChanged
        Try
            Dim dt As New DataTable
            Dim dtPop As New DataTable
            Dim dtItemGrid As New DataTable
            dt = CType(HttpContext.Current.Session("SessConsolidateItemDetails" + "_" + hidGID.Value), DataTable)
            dtPop = CType(HttpContext.Current.Session("SessConsolidateItemsPop" + "_" + hidGID.Value), DataTable)
            dtItemGrid = CType(HttpContext.Current.Session("SessSO" + "_" + hidGID.Value), DataTable)
            hidconsodrpdwnvalue.Value = drpconsodrpdwn.SelectedIndex
            If Not HttpContext.Current.Session("SessConsolidateItemsPop" + "_" + hidGID.Value) Is Nothing Then
                Dim tempItemID As Integer
                Dim QuotationDetailID As Integer

                If dtItemGrid.Rows.Count > 0 Then
                    For icount As Integer = 0 To dtItemGrid.Rows.Count - 1
                        'If dtsubtable.Rows(icount)("PartNumber") <> drpconsodrpdwn.SelectedItem.Text Then
                        '    dtsubtable.Rows.Remove(dtsubtable.Rows(icount))
                        '    dtsubtable.AcceptChanges()
                        'End If
                        If cmbAgainst.SelectedValue = "1" Then
                            If dtItemGrid.Rows(icount)("PartNumber") = drpconsodrpdwn.SelectedItem.Text Then
                                tempItemID = dtItemGrid.Rows(icount)("ItemID")
                                QuotationDetailID = dtItemGrid.Rows(icount)("item_DetailId_Id")
                            End If
                        Else
                            If dtItemGrid.Rows(icount)("Item_DetailId") = drpconsodrpdwn.SelectedItem.Text Then
                                tempItemID = dtItemGrid.Rows(icount)("ItemID")
                                QuotationDetailID = dtItemGrid.Rows(icount)("item_DetailId_Id")
                            End If
                        End If

                    Next
                End If



                Dim dritem() As DataRow
                dritem = dtPop.Select("ItemDetailID = " & tempItemID & " AND QuotationDetailID = " & QuotationDetailID)

                If dritem.Length = 0 Then
                    If Not (Session("SessConsolidateSummary" + "_" + hidGID.Value) Is Nothing) Then
                        dt = CType(Session("SessConsolidateSummary" + "_" + hidGID.Value), DataTable)
                        dt.Rows.Clear()
                        dt.AcceptChanges()
                        Session("SessConsolidateSummary" + "_" + hidGID.Value) = dt
                    End If
                    Me.gvconsolidatesummary.DataSource = dt
                    Me.gvconsolidatesummary.DataBind()
                Else
                    'If dt.Rows.Count > 1 Then
                    If Not (Session("SessConsolidateItemDetails" + "_" + hidGID.Value) Is Nothing) Then
                        dt = CType(Session("SessConsolidateItemDetails" + "_" + hidGID.Value), DataTable)
                        dt.Rows.Clear()
                        dt.AcceptChanges()
                        Session("SessConsolidateSummary" + "_" + hidGID.Value) = dt
                    End If

                    For inti = 0 To dritem.Length - 1
                        'If dritem(inti)("ItemDetailID") = dritem(0)("ItemDetailID") Or dritem(inti)("QuotationDetailID") = dritem(0)("QuotationDetailID") Then
                        Dim dritemFill As DataRow = dt.NewRow()
                        dritemFill("PartNumber") = dritem(inti)("PartNumber")
                        dritemFill("Item") = dritem(inti)("Item")
                        dritemFill("ItemId") = dritem(inti)("ItemId")
                        dritemFill("QuotationID") = dritem(inti)("QuotationID")
                        dritemFill("QuotationDetailID") = dritem(inti)("QuotationDetailID")
                        dritemFill("ItemDetailID") = dritem(inti)("ItemDetailID")
                        dritemFill("Qty") = dritem(inti)("Qty")
                        dritemFill("UOM") = dritem(inti)("UOM")
                        dritemFill("UOMId") = dritem(inti)("UOMId")
                        dritemFill("uomscale") = dritem(inti)("uomscale")
                        dritemFill("VoucherID") = dritem(inti)("VoucherID")
                        dritemFill("VoucherDetailID") = dritem(inti)("VoucherDetailID")
                        dritemFill("ConsolidateItemID") = dritem(inti)("ConsolidateItemID")
                        dritemFill("AllowDeletion") = dritem(inti)("AllowDeletion")
                        dt.Rows.Add(dritemFill)
                        'End If
                    Next

                    If dt.Rows.Count > 0 Then
                        For Each RW As DataRow In dt.Rows
                            Dim uomscale As Integer = CInt(RW("uomscale"))
                            RW("Qty") = Convert.ToDouble(RW("Qty")).ToString("N" & uomscale)
                        Next
                    End If
                    dt.AcceptChanges()
                    HttpContext.Current.Session("SessConsolidateSummary" + "_" + hidGID.Value) = dt
                    Me.gvconsolidatesummary.DataSource = dt
                    Me.gvconsolidatesummary.DataBind()
                    'End If
                End If
                pnlconsolidatesummary.Style.Add("Display", "table-cell")
            End If

            If drpconsodrpdwn.SelectedIndex = "0" Then
                pnlconsolidatesummary.Style.Add("Display", "none")
            End If

            pnlHidden.Update()
            uplconsolidatesummary.Update()
            'Me.ClientScript.RegisterStartupScript(Me.GetType, "fnLock", "<script language='javascript'>fnlock();</script>")
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub customerselected_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs)

        ' this subroutine will be called when customer is changed

        Try
            Dim ds As New DataSet
            Dim strparam As String = ""

            Me.ClientScript.RegisterStartupScript(Me.GetType, "clearboxes", "<script language='javascript'>clearboxes();</script>")

            Dim dt As DataTable = CType(Session("SessSI" + "_" + hidGID.Value), System.Data.DataTable)

            Dim obj As Object

            If Not (Session("SessSO" + "_" + hidGID.Value) Is Nothing) Then
                dt = CType(Session("SessSO" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessSO" + "_" + hidGID.Value) = dt
            End If

            Me.THIRDLEVEL.gridFill()
            obj = THIRDLEVEL.FindControl("SECONDLEVEL")

            Dim btnadd As Button = CType(obj.FindControl("GridView_btnAdd"), Button)
            Dim btnUpdate As Button = CType(obj.FindControl("GridView_btnUpdate"), Button)
            Dim btnClear As Button = CType(obj.FindControl("btnClear"), Button)

            btnadd.Visible = True
            btnUpdate.Visible = False
            btnClear.Visible = True

            Dim btnaddl As Button = CType(obj.FindControl("GridView_btnAdd"), Button)
            Dim btnUpdatel As Button = CType(obj.FindControl("GridView_btnUpdate"), Button)
            Dim btnClearl As Button = CType(obj.FindControl("btnClear"), Button)

            btnaddl.Visible = True
            btnUpdatel.Visible = False
            btnClearl.Visible = True

            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim btnadd2 As Button = CType(obj.FindControl("GridView_btnAdd"), Button)
            Dim btnUpdate2 As Button = CType(obj.FindControl("GridView_btnUpdate"), Button)
            Dim btnClear2 As Button = CType(obj.FindControl("btnClear"), Button)

            btnadd2.Visible = True
            btnUpdate2.Visible = False
            btnClear2.Visible = True

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Protected Sub HidCustomerChange_ValueChanged(sender As Object, e As EventArgs) Handles HidCustomerChange.ValueChanged

        'Dim grid_saleorder As New Grid_SalesOrder
        'grid_saleorder.LoadTaxGrid()


        Try
            If cmbAgainst.SelectedValue = 1 Then
                Dim dtPurBill As New DataTable
                dtPurBill = CType(HttpContext.Current.Session("SessSO" + "_" + hidGID.Value), DataTable)

                Dim intSameState As Integer

                Dim dtOtherChgTax As DataTable = CType(HttpContext.Current.Session("SO_OthCharge" + "_" + hidGID.Value), DataTable)
                Dim drPRecOther() As DataRow

                If Not HttpContext.Current.Session("SO_OthCharge" + "_" + hidGID.Value) Is Nothing Then
                    drPRecOther = dbac.fn_UpdateDetail_Dt_X(dtOtherChgTax)
                End If

                Dim strCurrentMode As String = "ICURRENT_AMD='X'"

                Dim i As Int16
                If (dtPurBill.Rows.Count >= 1) Then
                    Dim drDel() As DataRow
                    drDel = dtPurBill.Select(strCurrentMode)
                    If (drDel.Length >= 1) Then
                        For i = 0 To drDel.Length - 1
                            Dim delIndex As Int16 = dtPurBill.Rows.IndexOf(drDel(i))
                            dtPurBill.Rows(delIndex).Delete()
                        Next
                    End If
                End If
                dtPurBill.AcceptChanges()

                Dim dt As New DataTable
                Dim dtSess As New DataTable
                Dim dr As DataRow
                Dim intcnt As Int16 = 0
                Dim decAmt As Decimal
                Dim Col As New Microsoft.VisualBasic.Collection

                If (cboGSTBillType.SelectedValue = 1 Or cboGSTBillType.SelectedValue = 3 Or cboGSTBillType.SelectedValue = 5) Then
                    dt.Columns.Add("TaxType", GetType(String))
                    dt.Columns.Add("%", GetType(Decimal))
                    dt.Columns.Add("Ass.Value", GetType(Decimal))
                    dt.Columns.Add("Amount", GetType(Decimal))
                    dt.Columns.Add("TaxID", GetType(Integer))
                    dt.Columns.Add("TaxTypeID", GetType(Integer))
                    dt.Columns.Add("SaleOrderTaxID", GetType(Integer))
                    dt.Columns.Add("ICURRENT_AMD", GetType(Char))

                    If hidso.Value <> "0" Then
                        If chkisGST.Checked = True Then

                            If cboGSTBillType.SelectedValue = 1 Then
                                If CInt(hidCustomerStateID.Value) = CInt(HttpContext.Current.Session("BranchStateID")) Then
                                    intSameState = 2
                                Else
                                    intSameState = 1
                                End If
                            Else
                                intSameState = 1
                            End If

                            Dim Dv() As System.Data.DataRow
                            Dv = dtPurBill.Select("ICURRENT_AMD<>'D'")
                            For intcnt = 0 To Dv.Length - 1
                                If Not IsDBNull(dtPurBill.Rows(intcnt)("TaxID")) Then
                                    If Col.Contains(CStr(Dv(intcnt)("TaxID"))) = False Then
                                        Col.Add(Dv(intcnt)("Amount") & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                                    Else
                                        Dim strItem As String = Col.Item(CStr(Dv(intcnt)("TaxID")))
                                        Dim strSplit As String() = strItem.Split("~")
                                        decAmt = Dv(intcnt)("Amount") + CDec(strSplit(0).ToString)
                                        Col.Remove(CStr(Dv(intcnt)("TaxID")))
                                        Col.Add(decAmt & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                                    End If
                                End If
                            Next


                            If Not dtOtherChgTax Is Nothing Then
                                Dim DvOther() As System.Data.DataRow
                                DvOther = dbac.fn_UpdateDetail_Dt_DX(dtOtherChgTax)
                                For intcnt = 0 To DvOther.Length - 1
                                    Dim strTaxID() As String = DvOther(intcnt)("Tax_Id").ToString.Split("/")

                                    If strTaxID(0) <> "-1" Then
                                        If strTaxID(0) <> "" Then
                                            If Col.Contains(CStr(strTaxID(0))) = False Then
                                                Col.Add(DvOther(intcnt)("OtherAmount") & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0), CStr(strTaxID(0)))
                                            Else
                                                Dim strItem As String = Col.Item(CStr(strTaxID(0)))
                                                Dim strSplit As String() = strItem.Split("~")
                                                decAmt = DvOther(intcnt)("OtherAmount") + CDec(strSplit(0).ToString)
                                                decAmt = Math.Round(CDbl(decAmt), 2)
                                                Col.Remove(CStr(strTaxID(0)))
                                                Col.Add(decAmt & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0), CStr(strTaxID(0)))
                                            End If
                                        End If
                                    End If
                                Next
                            End If

                            Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("SOTax" + "_" + hidGID.Value), DataTable)
                            Dim intj As Integer
                            If Not dtPurBillTax Is Nothing Then

                                For intj = 0 To dtPurBillTax.Rows.Count - 1
                                    If Col.Contains(CStr(dtPurBillTax.Rows(intj)("TaxID"))) = False Then
                                        dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                        dtPurBillTax.AcceptChanges()
                                    Else
                                        'Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
                                        'Dim strSplit As String() = strItem.Split("~")
                                        'dtPurBillTax.Rows(intj)("Ass.Value") = CDec(strSplit(0).ToString)
                                        'dtPurBillTax.Rows(intj)("Amount") = ((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString))
                                        'dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
                                        'dtPurBillTax.AcceptChanges()
                                        If dtPurBillTax.Rows(intj)("TaxTypeID") = 1 And intSameState = 1 Then
                                            Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
                                            Dim strSplit As String() = strItem.Split("~")
                                            dtPurBillTax.Rows(intj)("Ass.Value") = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                                            If intSameState = 1 Then
                                                dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * (CDec(strSplit(1).ToString))), 2), "F")
                                            Else
                                                dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * (CDec(strSplit(1).ToString) / 2)), 2), "F")
                                            End If
                                            dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
                                            dtPurBillTax.AcceptChanges()
                                        ElseIf (dtPurBillTax.Rows(intj)("TaxTypeID") = 2 Or dtPurBillTax.Rows(intj)("TaxTypeID") = 3) And intSameState = 2 Then
                                            Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
                                            Dim strSplit As String() = strItem.Split("~")
                                            dtPurBillTax.Rows(intj)("Ass.Value") = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                                            If intSameState = 1 Then
                                                dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * (CDec(strSplit(1).ToString))), 2), "F")
                                            Else
                                                dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * (CDec(strSplit(1).ToString) / 2)), 2), "F")
                                            End If
                                            dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
                                            dtPurBillTax.AcceptChanges()
                                        Else
                                            dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                            dtPurBillTax.AcceptChanges()
                                        End If
                                    End If

                                Next

                                For intcnt = 1 To Col.Count

                                    Dim strItem As String = Col.Item(intcnt).ToString
                                    Dim strSplit As String() = strItem.Split("~")
                                    Dim DvTaxAdd() As System.Data.DataRow

                                    If intSameState = 1 Then
                                        DvTaxAdd = dtPurBillTax.Select("TaxID=" & CInt(strSplit(2).ToString) & "AND TaxTypeId=1")
                                    Else
                                        DvTaxAdd = dtPurBillTax.Select("TaxID=" & CInt(strSplit(2).ToString) & "AND (Taxtypeid=2 or Taxtypeid =3)")
                                    End If


                                    For intcnt1 = 1 To intSameState
                                        If DvTaxAdd.Length = 0 Then
                                            dr = dtPurBillTax.NewRow
                                            dr("Ass.Value") = CDec(strSplit(0).ToString)
                                            dr("TaxID") = CInt(strSplit(2).ToString)
                                            If intSameState = 1 Then   'For applying GST Within Same or Different state Umai 24-Jun-2017
                                                dr("%") = CDec(strSplit(1).ToString)
                                                dr("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), 2), "F")
                                                dr("TaxTypeID") = ModuleEnum.GSTEnum.IGST
                                                dr("TaxType") = ModuleEnum.GSTEnum.IGST.ToString
                                            Else
                                                dr("%") = (CDec(strSplit(1).ToString) / 2)
                                                dr("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * (CDec(strSplit(1).ToString) / 2)), 2), "F")
                                                If intcnt1 = 1 Then
                                                    dr("TaxTypeID") = ModuleEnum.GSTEnum.CGST
                                                    dr("TaxType") = ModuleEnum.GSTEnum.CGST.ToString
                                                Else
                                                    dr("TaxTypeID") = ModuleEnum.GSTEnum.SGST
                                                    dr("TaxType") = ModuleEnum.GSTEnum.SGST.ToString
                                                End If
                                            End If
                                            dr("SaleOrderTaxID") = 0
                                            dr("ICURRENT_AMD") = "I"
                                            dtPurBillTax.Rows.Add(dr)
                                            dtPurBillTax.AcceptChanges()
                                        End If
                                    Next

                                Next

                                dt = dtPurBillTax
                                HttpContext.Current.Session("SOTax" + "_" + hidGID.Value) = dtPurBillTax
                            Else
                                taxLoadtext()
                            End If
                        Else
                            Dim Dv() As System.Data.DataRow
                            Dv = dtPurBill.Select("ICURRENT_AMD<>'D'")
                            For intcnt = 0 To Dv.Length - 1
                                If Not IsDBNull(dtPurBill.Rows(intcnt)("TaxID")) Then
                                    If Col.Contains(CStr(Dv(intcnt)("TaxID"))) = False Then
                                        Col.Add(Dv(intcnt)("Amount") & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                                    Else
                                        Dim strItem As String = Col.Item(CStr(Dv(intcnt)("TaxID")))
                                        Dim strSplit As String() = strItem.Split("~")
                                        decAmt = Dv(intcnt)("Amount") + CDec(strSplit(0).ToString)
                                        Col.Remove(CStr(Dv(intcnt)("TaxID")))
                                        Col.Add(decAmt & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                                    End If
                                End If
                            Next

                            If Not dtOtherChgTax Is Nothing Then
                                Dim DvOther() As System.Data.DataRow
                                DvOther = dbac.fn_UpdateDetail_Dt_DX(dtOtherChgTax)
                                For intcnt = 0 To DvOther.Length - 1
                                    Dim strTaxID() As String = DvOther(intcnt)("Tax_Id").ToString.Split("/")

                                    If strTaxID(0) <> "-1" Then
                                        If strTaxID(0) <> "" Then
                                            If Col.Contains(CStr(strTaxID(0))) = False Then
                                                Col.Add(DvOther(intcnt)("OtherAmount") & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0), CStr(strTaxID(0)))
                                            Else
                                                Dim strItem As String = Col.Item(CStr(strTaxID(0)))
                                                Dim strSplit As String() = strItem.Split("~")
                                                decAmt = DvOther(intcnt)("OtherAmount") + CDec(strSplit(0).ToString)
                                                decAmt = Math.Round(CDbl(decAmt), 2)
                                                Col.Remove(CStr(strTaxID(0)))
                                                Col.Add(decAmt & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0), CStr(strTaxID(0)))
                                            End If
                                        End If
                                    End If
                                Next
                            End If

                            Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("SOTax" + "_" + hidGID.Value), DataTable)
                            Dim intj As Integer
                            If Not dtPurBillTax Is Nothing Then

                                For intj = 0 To dtPurBillTax.Rows.Count - 1
                                    If Col.Contains(CStr(dtPurBillTax.Rows(intj)("TaxID"))) = False Then
                                        dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                        dtPurBillTax.AcceptChanges()
                                    Else
                                        If dtPurBillTax.Rows(intj)("TaxTypeID") = 4 Then
                                            Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
                                            Dim strSplit As String() = strItem.Split("~")
                                            dtPurBillTax.Rows(intj)("Ass.Value") = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                                            dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), 2), "F")
                                            dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
                                            dtPurBillTax.AcceptChanges()
                                        Else
                                            dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                            dtPurBillTax.AcceptChanges()
                                        End If
                                    End If

                                Next

                                For intcnt = 1 To Col.Count

                                    Dim strItem As String = Col.Item(intcnt).ToString
                                    Dim strSplit As String() = strItem.Split("~")
                                    Dim DvTaxAdd() As System.Data.DataRow


                                    DvTaxAdd = dtPurBillTax.Select("TaxID=" & CInt(strSplit(2).ToString) & "And TaxTypeid =4")

                                    If DvTaxAdd.Length = 0 Then
                                        dr = dtPurBillTax.NewRow
                                        dr("%") = Format(Math.Round(CDec(strSplit(1).ToString), 2), "F")
                                        dr("Ass.Value") = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                                        dr("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), 2), "F")
                                        dr("TaxID") = CInt(strSplit(2).ToString)
                                        dr("TaxType") = ModuleEnum.GSTEnum.IsVat.ToString
                                        dr("TaxTypeID") = ModuleEnum.GSTEnum.IsVat
                                        dr("SaleOrderTaxID") = 0
                                        dr("ICURRENT_AMD") = "I"
                                        dtPurBillTax.Rows.Add(dr)
                                        dtPurBillTax.AcceptChanges()
                                    End If

                                Next

                                dt = dtPurBillTax
                                HttpContext.Current.Session("SOTax" + "_" + hidGID.Value) = dtPurBillTax
                            Else
                                taxLoadtext()
                            End If
                        End If
                    Else
                        taxLoadtext()
                        dt = HttpContext.Current.Session("SOTax" + "_" + hidGID.Value)
                    End If

                    Dim DVFin As DataView
                    DVFin = dt.DefaultView
                    DVFin.RowFilter = "ICURRENT_AMD='I' OR ICURRENT_AMD='U'"

                    If DVFin.Count > 0 Then
                        pnltaxsum.Style.Add("display", "block")
                        upnltaxsum.Update()
                    Else
                        pnltaxsum.Style.Add("display", "none")
                        upnltaxsum.Update()
                    End If
                    gvtax.DataSource = DVFin
                    gvtax.DataBind()
                    pnlTax.Update()
                Else
                    dt = HttpContext.Current.Session("SOTax" + "_" + hidGID.Value)
                    If dt.Rows.Count > 0 Then
                        For k As Integer = 0 To dt.Rows.Count - 1
                            dt.Rows(k)("ICURRENT_AMD") = "D"
                        Next
                        dt.AcceptChanges()

                    End If
                    HttpContext.Current.Session("SOTax" + "_" + hidGID.Value) = dt
                    gvtax.DataSource = Nothing
                    gvtax.DataBind()
                    pnlTax.Update()
                End If

                CalculateTotals()
            End If
        Catch ex As Exception

        End Try
    End Sub
    Public Sub taxLoadtext()

        Dim dtPurBill As New DataTable
        dtPurBill = CType(HttpContext.Current.Session("SessSO" + "_" + hidGID.Value), DataTable)
        Dim dtOtherChgTax As DataTable = CType(HttpContext.Current.Session("SO_OthCharge" + "_" + hidGID.Value), DataTable)


        Dim intSameState As Integer

        Dim dt As New DataTable
        Dim dtSess As New DataTable
        Dim dr As DataRow
        Dim intcnt As Int16 = 0
        Dim decAmt As Decimal
        Dim Col As New Microsoft.VisualBasic.Collection

        dt.Columns.Add("TaxType", GetType(String))
        dt.Columns.Add("%", GetType(Decimal))
        dt.Columns.Add("Ass.Value", GetType(Decimal))
        dt.Columns.Add("Amount", GetType(Decimal))
        dt.Columns.Add("TaxID", GetType(Integer))
        dt.Columns.Add("TaxTypeID", GetType(Integer))
        dt.Columns.Add("SaleOrderTaxID", GetType(Integer))
        dt.Columns.Add("ICURRENT_AMD", GetType(Char))

        If chkisGST.Checked = True Then

            If cboGSTBillType.SelectedValue = 1 Then
                If CInt(hidCustomerStateID.Value) = CInt(HttpContext.Current.Session("BranchStateID")) Then
                    intSameState = 2
                Else
                    intSameState = 1
                End If
            Else
                intSameState = 1
            End If

            For intcnt = 0 To dtPurBill.Rows.Count - 1
                If Not IsDBNull(dtPurBill.Rows(intcnt)("TaxID")) Then
                    If Col.Contains(CStr(dtPurBill.Rows(intcnt)("TaxID"))) = False Then
                        Col.Add(dtPurBill.Rows(intcnt)("Amount") & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
                    Else
                        Dim strItem As String = Col.Item(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                        Dim strSplit As String() = strItem.Split("~")
                        decAmt = dtPurBill.Rows(intcnt)("Amount") + CDec(strSplit(0).ToString)
                        Col.Remove(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                        Col.Add(decAmt & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
                    End If
                End If
            Next

            If Not dtOtherChgTax Is Nothing Then
                Dim DvOther() As System.Data.DataRow
                DvOther = dtOtherChgTax.Select("ICURRENT_AMD<>'X'")

                For intcnt = 0 To DvOther.Length - 1
                    Dim strTaxID() As String = DvOther(intcnt)("Tax_Id").ToString.Split("/")

                    If strTaxID(0) <> "-1" Then
                        If strTaxID(0) <> "" Then
                            If Col.Contains(CStr(strTaxID(0))) = False Then
                                Col.Add(DvOther(intcnt)("OtherAmount") & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0), CStr(strTaxID(0)))
                            Else
                                Dim strItem As String = Col.Item(CStr(strTaxID(0)))
                                Dim strSplit As String() = strItem.Split("~")
                                decAmt = DvOther(intcnt)("OtherAmount") + CDec(strSplit(0).ToString)
                                decAmt = Math.Round(CDbl(decAmt), 2)
                                Col.Remove(CStr(strTaxID(0)))
                                Col.Add(decAmt & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0), CStr(strTaxID(0)))
                            End If
                        End If
                    End If
                Next
            End If

            dt.Rows.Clear()
            For intcnt = 1 To Col.Count
                For intcnt1 = 1 To intSameState
                    dr = dt.NewRow
                    Dim strItem As String = Col.Item(intcnt).ToString
                    Dim strSplit As String() = strItem.Split("~")
                    dr("Ass.Value") = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                    dr("TaxID") = CInt(strSplit(2).ToString)
                    If intSameState = 1 Then   'For applying GST Within Same or Different state Umai 24-Jun-2017
                        dr("%") = CDec(strSplit(1).ToString)
                        dr("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), 2), "F")
                        dr("TaxTypeID") = ModuleEnum.GSTEnum.IGST
                        dr("TaxType") = ModuleEnum.GSTEnum.IGST.ToString
                    Else
                        dr("%") = CDec(strSplit(1).ToString) / 2
                        dr("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * (CDec(strSplit(1).ToString) / 2)), 2), "F")
                        If intcnt1 = 1 Then
                            dr("TaxTypeID") = ModuleEnum.GSTEnum.CGST
                            dr("TaxType") = ModuleEnum.GSTEnum.CGST.ToString
                        Else
                            dr("TaxTypeID") = ModuleEnum.GSTEnum.SGST
                            dr("TaxType") = ModuleEnum.GSTEnum.SGST.ToString
                        End If
                    End If
                    dr("SaleOrderTaxID") = 0
                    dr("ICURRENT_AMD") = "I"
                    dt.Rows.Add(dr)
                    dt.AcceptChanges()
                Next
            Next
            HttpContext.Current.Session("SOTax" + "_" + hidGID.Value) = dt
        End If


    End Sub

    Public Sub CalculateTotals()
        Try
            Dim dt As New DataTable
            Dim dbltotothamt As Double, totalamt As Double, j As Integer, totaltaxamt As Double

            Dim intSameState As Integer

            Dim GID As String = hidGID.Value
            Dim dblTaxOtherCharge As Double = 0
            dt = CType(HttpContext.Current.Session("SessSO" + "_" + hidGID.Value), System.Data.DataTable)
            If CInt(hidCustomerStateID.Value) = CInt(HttpContext.Current.Session("BranchStateID")) Then
                intSameState = 2
            Else
                intSameState = 1
            End If

            Dim dttax As DataTable = CType(HttpContext.Current.Session("SOTax" + "_" + hidGID.Value), System.Data.DataTable)
            Dim Dvaq() As System.Data.DataRow

            If Not HttpContext.Current.Session("SessSO" + "_" + hidGID.Value) Is Nothing Then
                Dvaq = dt.Select("ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")

                For j = 0 To Dvaq.Length - 1
                    totalamt += Dvaq(j)("Amount")
                Next
            End If


            If Not HttpContext.Current.Session("SOTax" + "_" + hidGID.Value) Is Nothing Then

                Dvaq = dttax.Select("ICURRENT_AMD='I' OR ICURRENT_AMD='U' OR ICURRENT_AMD='N'")
                For j = 0 To Dvaq.Length - 1
                    If intSameState = 1 Then
                        totaltaxamt += Dvaq(j)("Amount")
                    Else

                        totaltaxamt += Dvaq(j)("Amount")
                        'totalamt += Dvaq(j)("Ass.Value")
                    End If
                Next
            End If

            Dim dtother As System.Data.DataTable
            dtother = CType(HttpContext.Current.Session("SO_OthCharge" + "_" + hidGID.Value), System.Data.DataTable)

            If (Not HttpContext.Current.Session("SO_OthCharge" + "_" + hidGID.Value) Is Nothing) Then
                Dvaq = dtother.Select("ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
                For intj = 0 To Dvaq.Length - 1
                    Dim strTaxableID() As String = Dvaq(intj)("OtherCharges_Id").ToString.Split("/")
                    If strTaxableID(1) = 1 Then
                        dblTaxOtherCharge += Format(CDbl(Dvaq(intj)("OtherAmount")), "F")
                    Else
                        dbltotothamt += Format(CDbl(Dvaq(intj)("OtherAmount")), "F")
                    End If
                Next
            End If


        

            Dim dttot As New DataTable()
            Dim drtot As DataRow
            Dim Description As New DataColumn("Description")
            Dim Amount As New DataColumn("Amount")

            dttot.Columns.Add(Description)
            dttot.Columns.Add(Amount)

            drtot = dttot.NewRow
            drtot("Description") = "Total Amount"
            drtot("Amount") = Format(totalamt, "F")
            dttot.Rows.Add(drtot)

            'drtot = dttot.NewRow
            'drtot("Description") = "Total Taxable Other Amount"
            'drtot("Amount") = Format(dblTaxOtherCharge, "F")
            'dttot.Rows.Add(drtot)

            drtot = dttot.NewRow
            drtot("Description") = "Total Taxable Other Amount"
            drtot("Amount") = Format(dblTaxOtherCharge, "F")
            dttot.Rows.Add(drtot)

            drtot = dttot.NewRow
            drtot("Description") = "Total Tax Amount"
            drtot("Amount") = Format(totaltaxamt, "F")
            dttot.Rows.Add(drtot)

            drtot = dttot.NewRow
            drtot("Description") = "Total Non Taxable Other Amount"
            drtot("Amount") = Format(dbltotothamt, "F")
            dttot.Rows.Add(drtot)

            Dim dbltamt As Double = 0
            dbltamt = Math.Round(dbltotothamt, 2) + Math.Round(totaltaxamt, 2) + Math.Round(totalamt, 2) + Math.Round(dblTaxOtherCharge, 2)

          

            hidGrandTotalAmount.Value = dbltamt
            lblGrandTotalAmount.Text = hidGrandTotalAmount.Value
            pnlHidden.Update()

            drtot = dttot.NewRow
            drtot("Description") = "Grand Total Amount"
            drtot("Amount") = Format(dbltamt, "F")
            dttot.Rows.Add(drtot)
            dttot.AcceptChanges()

            gvtotal.DataSource = dttot
            gvtotal.DataBind()
            pnlGridTotal.Update()

        Catch ex As Exception

        End Try
    End Sub

End Class