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
Imports DevExpress.Web.ASPxGridView
Imports DevExpress.Web
'--FOR SESSION HANDLING--'Sabari-5-july-24
Imports System.Xml
Imports System.IO
Imports System.Net

Partial Class Sales_TN_InvoiceV1
    Inherits System.Web.UI.Page
    Public Shared intind As Int16
    Dim dbac As New DBAccess.DBAccess
    Dim dt As DataTable
    Dim ds As DataSet
    Dim modRights As New ModuleRights
    Dim dtCollectionPlan As New DataTable
    ''---FOR SESSION HANDLING----'Sabari-5-july-24
    Dim RGID As String()
    Dim guidString As String
    Dim RID As String
    Dim GID As String
    ''--FOR SESSION HANDLING--'Sabari-5-july-24
    Dim Einv As New EInvoiceNew
    Dim strEInvoiceDetails As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Session("PurchaseIndex") = Nothing
        Session("SalesIndex") = "4"
        Session("SerialIndex") = "2"

        Try
            ' Loading module details
            sb_ModuleDet()
            ' if empid is nothing then redirect to session error page
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If

            pnlPInvNo.Style.Add("display", "none")

            ' getting amdvc mode hidden field to set update mode or insert mode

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
                Dim guid As Guid = guid.NewGuid()
                guidString = guid.ToString()
                '       Session("guidString") = guidString

                hidGID.Value = guidString

                If Not Request.QueryString("id") Is Nothing Then
                    hidpb.Value = Request.QueryString("id")
                Else
                    hidpb.Value = "0"
                End If

            End If


            ReportFileNameMainMaster = Server.MapPath("~\xml") & "\IdeaGridXMLFileVer8.xml"
            xmlDoc.Load(ReportFileNameMainMaster)

            ' specificRootId = "GD_SalesInvoiceVer1"
            speRootIdOther = "InvOtherChargesVer1"

            specificRootName = "GD_SalesInvoiceVer1"

            specificLbr = "InvoiceLabourBillVer1"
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

            If Page.IsPostBack Then
                ' Session("invoiceflag") = Nothing
            End If

            If Not Page.IsPostBack Then
                hidPrintPrePrint.Value = Session("BranchID")
                Session("SessSIID" + "_" + hidGID.Value) = Nothing
                Session("InvTax" + "_" + hidGID.Value) = Nothing
                Session("InvLabChgDel" + "_" + hidGID.Value) = Nothing
                cboSaleType.Enabled = False
                hidCustomerStateID.Value = 0
                hidCountryID.Value = 1
                pnlFOURTHLEVEL.Style.Add("display", "none") 'Labour Charge Not Needed for GST
                FOURTHLEVEL.Visible = False
                upnlLabFour.Update()
                cboNo.Style.Add("display", "none")
                lblNo.Style.Add("display", "none")
                pnlCollectionPlan.Style.Add("display", "none")
                pnlShipping.Style.Add("display", "none")
                Session("dtCollectionPlan" + "_" + hidGID.Value) = Nothing
                Session("DelCollectionPlantable" + "_" + hidGID.Value) = Nothing
                Session("DT_OthCharge" + "_" + hidGID.Value) = Nothing
                Session("DT_OthDelete" + "_" + hidGID.Value) = Nothing
                pnlEinvoice.Style.Add("display", "none")
                PnlEInvCancel.Style.Add("display", "none")
                btnGenerateJson.Style.Add("display", "none")
                hidIRN.Value = ""
                hidChkPlan.Value = 0
                hidCustomerGSTNo.Value = ""
                HidUpv.Value = 0
                HttpContext.Current.Session("EinvupdateStatus" + "_" + hidGID.Value) = 0
                If Session("dtCollectionPlan" + "_" + hidGID.Value) Is Nothing Then
                    dtCollection()
                End If
                BranchFill()
            End If
            ''---FOR SESSION HANDLING----'Sabari-5-july-24


            UpdatePanelCtrl.Update()
            'Request.QueryString("invflag") = 1


            gv_collection.JSProperties("cpSummary") = gv_collection.GetTotalSummaryValue(gv_collection.TotalSummary("CollectionPercent"))
            gv_collection.JSProperties("cpAmountSummary") = gv_collection.GetTotalSummaryValue(gv_collection.TotalSummary("Amount"))

            Page.Title = "Invoice"

            '' loading previous invoice no
            ''-------------------------------------------------------------
            Dim astrData2 As New ArrayList
            Dim astrSql2 As New ArrayList
            Dim astrNme2 As New ArrayList
            Dim dspi As New DataSet

            Dim VYear As Integer = 0
            Dim VBranchID As Integer = 0

            'astrData2.Add(dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1) & _
            '            dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 0))
            'astrSql2.Add("SP_00503_S_GetPrevInvNo")
            'astrNme2.Add("SelPrevInv")


            'dspi = dbac.fn_sp_DataSetTblNm(astrSql2, astrData2, astrNme2)


            'dspi = Nothing

            ''-------------------------------------------------------------

            ' resetting customer search list control to original class
            Dim txt_SearchCtrl As TextBox = CType(usrctrlCustomer.FindControl("txtsearch"), TextBox)
            txt_SearchCtrl.CssClass = "txtbox"


            If Page.IsPostBack Then Exit Sub

            sb_Calculation()
            ' assigning query string to hidden field to store invoice id
            If Not Request.QueryString("id") Is Nothing Then
                hidpb.Value = Request.QueryString("id")
            Else
                hidpb.Value = "0"
            End If

            If (Request.QueryString("FA_VFlag") = 1) Then
                hidmode.Value = 1
                Session("invoiceflag") = 1
                Session("invoiceApprovalflag") = Nothing
                hidFAFlag.Value = 1
            Else
                hidFAFlag.Value = 0
            End If

            If (Request.QueryString("invflag") = 1) Then
                hidmode.Value = 1
                Session("invoiceflag") = 1
            End If

            If Not Request.QueryString("SessFlag") Is Nothing Then
                Session("invoiceflag") = Request.QueryString("SessFlag")
            End If

            ' pnltaxsum.Style.Add("display", "none")

            ' setting hidmode for amdvc update or add mode
            If (Session("invoiceflag") <> Nothing And hidpb.Value <> "0") Then
                hidmode.Value = Session("invoiceflag")
                ' Session("invoiceflag") = Nothing
                If Page.IsPostBack Then
                    Session("invoiceflag") = Nothing
                End If
            Else
                hidmode.Value = "0"
            End If
            Me.ClientScript.RegisterStartupScript(Me.GetType, "close1", "<script language='javascript'>fnload(1);</script>")

            ' adding attribute for executive search button
            btnSearchExe.Attributes.Add("onclick", "fnExecutivePopup()")

            ' in insert mode setting focus to customer 
            Dim pn As TextBox = CType(usrctrlCustomer.FindControl("txtsearch"), TextBox)
            ScriptManager1.SetFocus(pn)

            ' reading xml and assigning values to the hidden field for formatting

            hidGridFormat.Value = dbac.fnFormatGridVer1("GD_SalesInvoiceVer1", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
            hidGridFormatLabour.Value = dbac.fnFormatGridVer1("InvoiceLabourBillVer1", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
            hidGridFormatOC.Value = dbac.fnFormatGridVer1("InvOtherChargesVer1", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))


            'setting date
            txtDate.Text = dbac.fn_LocalDt(Session("timeoffset"))
            hidDate.Value = dbac.fn_LocalDt(Session("timeoffset"))

            hidApprovedDate.Value = dbac.fn_LocalDt(Session("timeoffset"))

            ' generating columns for labour charges static grid
            '-----------------------------------------------------------------------------
            Dim SNO As New DataColumn("SNO")
            Dim SaleServiceDetailID As New DataColumn("SaleServiceDetailID")
            Dim SaleID As New DataColumn("SaleID")
            Dim JobID As New DataColumn("JobID")
            Dim JobServiceID As New DataColumn("JobServiceID")
            Dim DescriptionLC As New DataColumn("Description")
            Dim Amount_Item As New DataColumn("Amount_Item")
            Dim Amount_Tax As New DataColumn("Amount_Tax")
            Dim SwachhB_Cess_Amount As New DataColumn("SwachhB_Cess_Amount")
            Dim Krishi_Kalyan_Cess_Amount As New DataColumn("Krishi_Kalyan_Cess_Amount")
            Dim AmountLC As New DataColumn("Amount")
            Dim ICURRENT_AMDLC As New DataColumn("ICURRENT_AMD")


            Dim DTLC As New DataTable
            DTLC.Columns.Add(SNO)
            DTLC.Columns.Add(SaleServiceDetailID)
            DTLC.Columns.Add(SaleID)
            DTLC.Columns.Add(JobID)
            DTLC.Columns.Add(JobServiceID)
            DTLC.Columns.Add(DescriptionLC)
            DTLC.Columns.Add(Amount_Item)
            DTLC.Columns.Add(Amount_Tax)
            DTLC.Columns.Add(SwachhB_Cess_Amount)
            DTLC.Columns.Add(Krishi_Kalyan_Cess_Amount)
            DTLC.Columns.Add(AmountLC)
            DTLC.Columns.Add(ICURRENT_AMDLC)

            Session("InvLabChg" + "_" + hidGID.Value) = DTLC  ''---FOR SESSION HANDLING----'Sabari-5-july-24


            '-----------------------------------------------------------------------------


            ' setting year and branch ids

            hidbranch.Value = Session("BranchID")
            hidpyear.Value = Session("FinYear")


            ' registering startup script for date control

            Me.ClientScript.RegisterStartupScript(Me.GetType, "DateScr", "<SCRIPT type='text/javascript'>Calendar.setup({ inputField     :    '" & ConfigurationManager.AppSettings("TransactionId").ToString() & "_" & ConfigurationManager.AppSettings("ContentId").ToString() & "_txtDate', ifFormat       :    'dd-M-y', button         :    'btndt', singleClick    :    false}); </SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "Shippingdate", "<SCRIPT type='text/javascript'>Calendar.setup({ inputField     :    '" & ConfigurationManager.AppSettings("TransactionId").ToString() & "_" & ConfigurationManager.AppSettings("ContentId").ToString() & "_txtShippingDate', ifFormat       :    'dd-M-y', button         :    'btnShippingdate', singleClick    :    false}); </SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "AckDate", "<SCRIPT type='text/javascript'>Calendar.setup({ inputField     :    '" & ConfigurationManager.AppSettings("TransactionId").ToString() & "_" & ConfigurationManager.AppSettings("ContentId").ToString() & "_txtAckDate', ifFormat       :    'dd-M-y', button         :    'btnAckDate', singleClick    :    false}); </SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "CancelDate", "<SCRIPT type='text/javascript'>Calendar.setup({ inputField     :    '" & ConfigurationManager.AppSettings("TransactionId").ToString() & "_" & ConfigurationManager.AppSettings("ContentId").ToString() & "_txtcanceldate', ifFormat       :    'dd-M-y', button         :    'btncanceldate', singleClick    :    false}); </SCRIPT>")

            ' setting customer id and text from query string
            '-------------------------------------------------------------

            If Not Request.QueryString("customerid") Is Nothing Then
                hidcustomerid.Value = Request.QueryString("customerid")
                usrctrlCustomer.UsrCtrlValue = Request.QueryString("customerid")
                usrctrlCustomer.UsrCtrl_AcceptChanges()
            Else
                hidcustomerid.Value = ""
            End If

            If Not Request.QueryString("customername") Is Nothing Then
                usrctrlCustomer.UsrCtrlText = Request.QueryString("customername")
                usrctrlCustomer.UsrCtrl_AcceptChanges()
            Else
                usrctrlCustomer.UsrCtrlText = ""
                usrctrlCustomer.UsrCtrl_AcceptChanges()
            End If

            '-------------------------------------------------------------

            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrNme As New ArrayList

            'User Rights
            modRights.sb_RightsProc(astrSql, astrNme, astrData, dbac.ModuleId, Session("empid"))
            'User Rights

            ' checking for update mode and to get values in update mode

            Dim strParam As String = ""

            'Again OnLinr SaleOrder
            If Not Request.QueryString("onlineID") Is Nothing Then
                hidOnlineSaleOrderID.Value = Request.QueryString("onlineID")
                hidOnlineSaleOrder.Value = 1
                strParam = dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidOnlineSaleOrderID.Value, 1)
                strParam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
                strParam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 0)
                astrData.Add(strParam)
                astrSql.Add("SP_OL_00303_S_OnlSOInv")
                astrNme.Add("OLSoMasDet1")
            End If
            'Again OnLinr SaleOrder

            If hidpb.Value <> "0" Then
                hidOnlineSaleOrder.Value = ""
                strParam = dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidpb.Value, 1)
                strParam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 0)
                astrData.Add(strParam)
                astrSql.Add("SP_00485_S_Sales")
                astrNme.Add("SelPI")
            End If


            ' getting values form aoptions table

            '-------------------------------------------------------------

            astrData.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleOptions.IsServiceTaxRequired_Invoice, 0))
            astrSql.Add("SP_00502_S_GetKeyOptions")
            astrNme.Add("SelSTR")

            astrData.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleOptions.ServiceTaxPercent_Invoice, 0))
            astrSql.Add("SP_00502_S_GetKeyOptions")
            astrNme.Add("SelSTP")

            astrData.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleOptions.SwachhTaxPercent_Invoice, 0))
            astrSql.Add("SP_00502_S_GetKeyOptions")
            astrNme.Add("SelSBTP")

            astrData.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleOptions.KrishiKTaxPercent_Invoice, 0))
            astrSql.Add("SP_00502_S_GetKeyOptions")
            astrNme.Add("SelKKTP")

            astrData.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleOptions.IsSORequired_Invoice, 0))
            astrSql.Add("SP_00502_S_GetKeyOptions")
            astrNme.Add("SelSO")

            astrData.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleOptions.IsSDCRequired_Invoice, 0))
            astrSql.Add("SP_00502_S_GetKeyOptions")
            astrNme.Add("SelDC")

            astrData.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleOptions.IsJobRequired_Invoice, 0))
            astrSql.Add("SP_00502_S_GetKeyOptions")
            astrNme.Add("SelJob")

            astrData.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleOptions.IsAMCRequired_Invoice, 0))
            astrSql.Add("SP_00502_S_GetKeyOptions")
            astrNme.Add("SelAMC")
            '-------------------------------------------------------------


            ' selecting vat

            astrData.Add("")
            astrSql.Add("sp_00401_s_TaxVat")
            astrNme.Add("SelVAT")

            'selecting stock point
            astrData.Add(dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidbranch.Value, 0))
            astrSql.Add("USP_S_50084_BranchStockPoint")
            astrNme.Add("Selsp")

            'GST Applicable from Umai 23-Jun-2017
            astrData.Add("")
            astrSql.Add("SP_20357_S_aOptionsGST")
            astrNme.Add("GSTApplicable")

            'InvoiceNo Editable Or Not based on aoptions 09-Feb-2018
            astrData.Add("")
            astrSql.Add("SP_20371_S_InvoiceNoEditable")
            astrNme.Add("InvoiceNotEditable")

            'GSTBillType Enabled Based on aoptions Umai 16-Feb-2018
            astrSql.Add("SP_20363_S_GSTSchemeEnabledOption")
            astrData.Add("")
            astrNme.Add("GstBillType")

            astrSql.Add("USP_00057_S_UserRloe")
            strParam = dbac.fn_concat("EmpId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("empid"), 0)
            astrData.Add(strParam)
            astrNme.Add("UserRole")

            astrSql.Add("USP_S_50072_S_CollectionPlanInVisible")
            astrData.Add("")
            astrNme.Add("CollectionPlan")

            astrSql.Add("USP_20352_S_PortCode")
            astrData.Add("")
            astrNme.Add("PortCode")

            astrData.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 224, 0))
            astrSql.Add("SP_00502_S_GetKeyOptions")
            astrNme.Add("E-Invoice")

            astrData.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 225, 0))
            astrSql.Add("SP_00502_S_GetKeyOptions")
            astrNme.Add("EInvoiceApp")

            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)

            'If hidOptWOApproval.Value = "AUTO APPROVAL" Then
            '    Me.RegisterStartupScript("KeyVisibleAppCtrl", "<SCRIPT type=text/javascript>VisibleAppCtrl(0);</SCRIPT>")
            'Else
            '    Me.RegisterStartupScript("KeyVisibleAppCtrl", "<SCRIPT type=text/javascript>VisibleAppCtrl(1);</SCRIPT>")
            'End If

            hidEmpID.Value = Session("empid")
            hidEmpName.Value = Session("empName")
            hidUserRole.Value = ds.Tables("UserRole").Rows(0)("IsSupervisor")

            If Not ds Is Nothing Then
                pnlSerialNo.Style.Add("display", "none")
                upnlSerialNo.Update()
                sb_Rights()

                'GST Date Applicable From Umai 23-Jun-2017
                hidGSTApplicable.Value = ds.Tables("GSTApplicable").Rows(0)("GSTApplicable")

                hidEInvoice.Value = ds.Tables("E-Invoice").Rows(0)("Value")
                hidEinvoiceApplicable.Value = ds.Tables("EInvoiceApp").Rows(0)("Value")

                If CDate(txtDate.Text) < CDate(hidGSTApplicable.Value) Then
                    'pnlGST.Style.add("display", "none")
                    'pnlchkVat.style.add("display", "table-cell")
                Else
                    'pnlGST.Style.add("display", "table-cell")
                    'pnlchkVat.style.add("display", "none")
                End If

                If (ds.Tables("GstBillType").Rows(0)("GSTSchemeEnabled") = 1) Then
                    cboGSTBillType.Enabled = True
                Else
                    cboGSTBillType.Enabled = False
                End If
                upGstBillType.Update()

                If (ds.Tables("CollectionPlan").Rows(0)("Value") = 1) Then
                    PnlCP.Style.Add("display", "table-cell")
                Else
                    PnlCP.Style.Add("display", "none")
                End If

                'InvoiceNo Editable Or Not based on aoptions Umai 12-feb-2018
                If Not ds.Tables("InvoiceNotEditable").Rows(0)("Value") Is Nothing Then
                    If ds.Tables("InvoiceNotEditable").Rows(0)("Value") = 1 Then
                        txtVNO.Enabled = True
                    Else
                        txtVNO.Enabled = False
                    End If
                    upnlVNo.Update()
                End If

                ' setting values for service tax percent hidden field and assigning service tax percent for the labour grids

                If ds.Tables("SelSTR").Rows.Count > 0 And ds.Tables("SelSTP").Rows.Count > 0 Then
                    hidservicetaxyesno.Value = ds.Tables("SelSTR").Rows(0)("Value").ToString.ToLower
                    If hidpb.Value = "0" Then
                        hidservicetaxpercent.Value = ds.Tables("SelSTP").Rows(0)("Value")

                        'gvLabour.Columns(4).HeaderText = gvLabour.Columns(4).HeaderText & " " & hidservicetaxpercent.Value & "%"
                    Else
                        hidservicetaxpercent.Value = ds.Tables("SelPI").Rows(0)("ServiceTaxPercent")

                        'gvLabour.Columns(4).HeaderText = gvLabour.Columns(4).HeaderText & " " & hidservicetaxpercent.Value & "%"
                    End If
                End If

                If ds.Tables("SelSBTP").Rows.Count > 0 Then
                    If hidpb.Value = "0" Then
                        hidswacchtaxpercent.Value = ds.Tables("SelSBTP").Rows(0)("Value")
                    Else
                        hidswacchtaxpercent.Value = ds.Tables("SelPI").Rows(0)("SwachhB_Cess_Percent")
                    End If
                End If

                If ds.Tables("SelKKTP").Rows.Count > 0 Then
                    If hidpb.Value = "0" Then
                        hidKrishitaxPercent.Value = ds.Tables("SelKKTP").Rows(0)("Value")
                    Else
                        hidKrishitaxPercent.Value = ds.Tables("SelPI").Rows(0)("Krishi_Kalyan_Cess_Percent")
                    End If
                End If

                ' setting against optiond from aoptions table

                '-------------------------------------------------------------

                Dim lstDirect As New ListItem("Direct", "1")
                Dim lstSO As New ListItem("Sales Order", "2")
                Dim lstDC As New ListItem("DC Sales", "3")
                Dim lstJob As New ListItem("Job No", "4")
                Dim lstAMC As New ListItem("AMC", "5")


                If ds.Tables("Seljob").Rows(0)("Value").ToString.ToLower = "required" Then
                    cboBillAgainst.Items.Add(lstJob)
                Else
                    If cboBillAgainst.Items.Contains(lstJob) Then
                        cboBillAgainst.Items.Remove(lstJob)
                    End If
                End If
                If ds.Tables("Seldc").Rows(0)("Value").ToString.ToLower = "required" Then
                    cboBillAgainst.Items.Add(lstDC)
                    If cboBillAgainst.Items.Contains(lstDirect) Then
                        cboBillAgainst.Items.Remove(lstDirect)
                    End If
                    If cboBillAgainst.Items.Contains(lstSO) Then
                        cboBillAgainst.Items.Remove(lstSO)
                    End If
                ElseIf ds.Tables("Seldc").Rows(0)("Value").ToString.ToLower = "not required" Then
                    If cboBillAgainst.Items.Contains(lstDC) Then
                        cboBillAgainst.Items.Remove(lstDC)
                    End If
                ElseIf ds.Tables("Seldc").Rows(0)("Value").ToString.ToLower = "optional" Then
                    cboBillAgainst.Items.Add(lstDC)
                    If ds.Tables("Selso").Rows(0)("Value").ToString.ToLower = "required" Then
                        cboBillAgainst.Items.Add(lstSO)
                    End If
                End If

                If ds.Tables("Selso").Rows(0)("Value").ToString.ToLower = "required" Then
                    cboBillAgainst.Items.Add(lstSO)
                ElseIf ds.Tables("Selso").Rows(0)("Value").ToString.ToLower = "optional" Then
                    cboBillAgainst.Items.Add(lstSO)
                    cboBillAgainst.Items.Add(lstDirect)
                ElseIf ds.Tables("Selso").Rows(0)("Value").ToString.ToLower = "not required" Then
                    cboBillAgainst.Items.Add(lstDirect)
                End If

                If ds.Tables("SelAMC").Rows(0)("Value").ToString.ToLower = "required" Then
                    cboBillAgainst.Items.Add(lstAMC)
                ElseIf ds.Tables("SelAMC").Rows(0)("Value").ToString.ToLower = "optional" Then
                    cboBillAgainst.Items.Add(lstAMC)
                ElseIf ds.Tables("SelAMC").Rows(0)("Value").ToString.ToLower = "not required" Then
                    If cboBillAgainst.Items.Contains(lstAMC) Then
                        cboBillAgainst.Items.Remove(lstAMC)
                    End If
                End If


                If cboBillAgainst.SelectedValue <> "1" Then
                    If cboBillAgainst.Items.Contains(lstDirect) Then
                        cboBillAgainst.SelectedValue = "1"
                    End If
                End If

                '-------------------------------------------------------------

                ' setting default values for tax

                '-------------------------------------------------------------
                chkisGST.Checked = True
                chkisGST.Enabled = True
                chkIsVat.Checked = False
                chkIsVat.Enabled = False
                'chkIsVat.Attributes.Add("disabled", "true")
                pnlISVat.Update()
                pnlisGST.Update()
                cboTax.Enabled = False
                '-------------------------------------------------------------


                ' hiding columns if service tax percent exists or not

                If hidservicetaxyesno.Value = "yes" Then
                    gvLabour.Columns(4).Visible = True
                Else
                    gvLabour.Columns(4).Visible = False
                End If

                ' assigning values for tax and stock point

                dbac.sb_SelectInAssign(cboTax, "Name", "TaxID", ds.Tables("SelVAT"))
                dbac.sb_SelectInAssign_SI(cboStockPoint, "Name", "StockPointID", ds.Tables("Selsp"))
                dbac.sb_SelectInAssign_SI(cboPortCode, "Code", "PortID", ds.Tables("PortCode"))

                If cboStockPoint.Items.Count > 2 Then
                    If Not IsDBNull(ds.Tables("Selsp").Rows(0)("BranchID")) Then
                        Dim i As Integer = 0
                        For Each row As DataRow In ds.Tables("Selsp").Rows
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

              
                ' calling calculate totals to intitialize total grid
                CalculateTotals()

                If Page.IsPostBack Then Exit Sub
                pnlPartNumber.Style.Add("display", "none")

                If hidpb.Value <> "0" Then

                    txtVNO.Enabled = False

                    ' in update mode setting the customer search control disabled and changing class
                    txt_SearchCtrl.CssClass = "txtbox_bold"

                    ' assigning datatable for invoice main grid
                    Dim dtpb As System.Data.DataTable
                    dtpb = CType(Session("SessSI" + "_" + hidGID.Value), System.Data.DataTable)  ''---FOR SESSION HANDLING----'Sabari-5-july-24
                    dtpb = ds.Tables("SelPI1")
                    Session("SessSI" + "_" + hidGID.Value) = dtpb



                    ' assigning datable for other charges grid

                    Dim dtother As System.Data.DataTable
                    dtother = ds.Tables("SelPI2")
                    Session("DT_OthCharge" + "_" + hidGID.Value) = dtother  ''---FOR SESSION HANDLING----'Sabari-5-july-24


                    ' assigning datatable for tax

                    dtpb = New System.Data.DataTable
                    dtpb = ds.Tables("SelPI3")

                    If ds.Tables("SelPI1").Rows.Count > 0 Then
                        Session("InvTax" + "_" + hidGID.Value) = dtpb  ''---FOR SESSION HANDLING----'Sabari-5-july-24

                        gvtax.DataSource = dtpb
                        gvtax.DataBind()
                    End If

                    ' assigning datable for labour charge

                    Session("InvLabChg" + "_" + hidGID.Value) = ds.Tables("SelPI4")  ''---FOR SESSION HANDLING----'Sabari-5-july-24

                    If ds.Tables("SelPI").Rows(0)("Against") = 4 Then

                        Dim dtlcg As System.Data.DataTable
                        dtlcg = CType(HttpContext.Current.Session("InvLabChg" + "_" + hidGID.Value), System.Data.DataTable)  ''---FOR SESSION HANDLING----'Sabari-5-july-24
                        Dim totalSeramt As Decimal, totalSerTaxAmt As Decimal, totalamt As Decimal, totalSBCTaxAmt As Decimal, totalKKCTaxAmt As Decimal, intj As Integer

                        Dim intIndex As Integer
                        Dim bolAllowDelete As Boolean = True
                        For intIndex = 0 To dtlcg.Rows.Count - 1
                            If Not IsDBNull(dtlcg.Rows(intIndex)("Deletion")) Then
                                If dtlcg.Rows(intIndex)("Deletion") = 1 Then
                                    bolAllowDelete = False
                                    Exit For
                                Else
                                    bolAllowDelete = True
                                End If
                            End If
                        Next
                        'Dim amdvc As Object
                        'amdvc = Parent.FindControl("AMDVC")
                        If bolAllowDelete = False Then
                            Dim btnDelete As HtmlInputButton
                            btnDelete = CType(AMDVC.FindControl("btnDel"), HtmlInputButton)
                            btnDelete.Disabled = True
                        End If


                        If (Not HttpContext.Current.Session("InvLabChg" + "_" + hidGID.Value) Is Nothing) Then  ''---FOR SESSION HANDLING----'Sabari-5-july-24
                            For intj = 0 To dtlcg.Rows.Count - 1
                                totalSeramt += CDec(dtlcg.Rows(intj)("Amount_Item"))
                                totalSerTaxAmt += CDec(dtlcg.Rows(intj)("Amount_Tax"))
                                totalSBCTaxAmt += CDec(dtlcg.Rows(intj)("SwachhB_Cess_Amount"))
                                totalKKCTaxAmt += CDec(dtlcg.Rows(intj)("Krishi_Kalyan_Cess_Amount"))
                                totalamt += CDec(dtlcg.Rows(intj)("Amount"))
                            Next
                        End If
                        If hidpb.Value <> "0" Then
                            If (Not HttpContext.Current.Session("InvLabChg" + "_" + hidGID.Value) Is Nothing) Then  ''---FOR SESSION HANDLING----'Sabari-5-july-24
                                For intj = 0 To dtlcg.Rows.Count - 1
                                    dtlcg.Rows(intj)("SNO") = intj + 1
                                Next
                            End If
                            dtlcg.AcceptChanges()
                            HttpContext.Current.Session("InvLabChg" + "_" + hidGID.Value) = dtlcg  ''---FOR SESSION HANDLING----'Sabari-5-july-24
                        End If
                        gvLabour.Columns(3).FooterText = "Total"
                        gvLabour.Columns(4).FooterText = Format(totalSeramt, "F")
                        If gvLabour.Columns(6).Visible = True Then
                            gvLabour.Columns(6).FooterText = Format(totalSerTaxAmt, "F")
                        End If
                        If gvLabour.Columns(8).Visible = True Then
                            gvLabour.Columns(8).FooterText = Format(totalSBCTaxAmt, "F")
                        End If
                        If gvLabour.Columns(10).Visible = True Then
                            gvLabour.Columns(10).FooterText = Format(totalKKCTaxAmt, "F")
                        End If
                        gvLabour.Columns(11).FooterText = Format(totalamt, "F")
                        gvLabour.DataSource = CType(HttpContext.Current.Session("InvLabChg" + "_" + hidGID.Value), DataTable)  ''---FOR SESSION HANDLING----'Sabari-5-july-24
                        gvLabour.DataBind()
                        pnlLabour.Update()

                        If hidswacchtaxpercent.Value = 0 Then
                            gvLabour.Columns(8).Visible = False

                            gvLabour.Columns(7).Visible = False
                        End If
                        If hidKrishitaxPercent.Value = 0 Then
                            gvLabour.Columns(9).Visible = False

                            gvLabour.Columns(10).Visible = False
                        End If

                        'Dim inv As New Grid_Invoices
                        'inv.GetParentObj(Me.THIRDLEVEL)
                        'inv.FillLaborCharge()
                        'Nathan 28-Jan-2009
                        'Me.THIRDLEVEL.gridFill()

                        If ds.Tables("SelPI4").Rows.Count > 0 Then
                            lblLabour.Style.Add("display", "table-cell")
                        Else
                            lblLabour.Style.Add("display", "none")
                        End If

                    End If

                    If ds.Tables("SelPI8").Rows.Count > 0 Then
                        gv_collection.DataSource = ds.Tables("SelPI8")
                        gv_collection.DataBind()
                        Session("dtCollectionPlan" + "_" + hidGID.Value) = ds.Tables("SelPI8")  ''---FOR SESSION HANDLING----'Sabari-5-july-24
                    End If

                    'initializing total grid

                    Dim dttot As New DataTable()
                    Dim drtot As DataRow
                    Dim Description As New DataColumn("Description")
                    Dim Amount As New DataColumn("Amount")

                    dttot.Columns.Add(Description)
                    dttot.Columns.Add(Amount)

                    drtot = dttot.NewRow
                    drtot("Description") = "Total Amount"
                    drtot("Amount") = Format(ds.Tables("SelPI").Rows(0)("TotalAmount"), "F")
                    dttot.Rows.Add(drtot)
                    drtot = dttot.NewRow
                    drtot("Description") = "Total Tax Amount"
                    drtot("Amount") = Format(ds.Tables("SelPI").Rows(0)("TotalTaxAmount"), "F")
                    dttot.Rows.Add(drtot)
                    drtot = dttot.NewRow
                    drtot("Description") = "Total Other Amount"
                    drtot("Amount") = Format(ds.Tables("SelPI").Rows(0)("TotalOtherAmount"), "F")
                    dttot.Rows.Add(drtot)


                    usrctrlCustomer.UsrCtrlEnabled = False
                    usrctrlCustomer.UsrCtrl_AcceptChanges()

                    If ds.Tables("SelPI").Rows(0)("Against") = 4 Or ds.Tables("SelPI").Rows(0)("Against") = 1 Or ds.Tables("SelPI").Rows(0)("Against") = 5 Then
                        drtot = dttot.NewRow
                        drtot("Description") = "Total Labour Charges"
                        drtot("Amount") = Format(ds.Tables("SelPI").Rows(0)("TotalServiceAmount"), "F")
                        dttot.Rows.Add(drtot)

                        If hidservicetaxyesno.Value = "yes" Then
                            drtot = dttot.NewRow
                            drtot("Description") = "Total Service Tax Amount"
                            drtot("Amount") = Format(ds.Tables("SelPI").Rows(0)("TotalServiceTaxAmount"), "F")
                            dttot.Rows.Add(drtot)
                            drtot = dttot.NewRow
                            drtot("Description") = "Total SwachhBCess Tax Amount"
                            drtot("Amount") = Format(ds.Tables("SelPI").Rows(0)("TotalSwachhBCessTaxAmount"), "F")
                            dttot.Rows.Add(drtot)
                            drtot = dttot.NewRow
                            drtot("Description") = "Total KrishiKCess Tax Amount"
                            drtot("Amount") = Format(ds.Tables("SelPI").Rows(0)("TotalKrishiKalyanCessTaxAmount"), "F")
                            dttot.Rows.Add(drtot)
                        End If
                    End If


                    drtot = dttot.NewRow
                    drtot("Description") = "Sub Total Amount"
                    drtot("Amount") = Format(ds.Tables("SelPI").Rows(0)("SubTotalAmount"), "F")
                    dttot.Rows.Add(drtot)
                    drtot = dttot.NewRow
                    drtot("Description") = "Round Off"
                    drtot("Amount") = Format(ds.Tables("SelPI").Rows(0)("RoundOff"), "F")
                    dttot.Rows.Add(drtot)
                    drtot = dttot.NewRow
                    drtot("Description") = "Grand Total Amount"
                    drtot("Amount") = Format(ds.Tables("SelPI").Rows(0)("GrandTotalAmount"), "F")
                    dttot.Rows.Add(drtot)

                    dttot.AcceptChanges()


                    gvtotal.DataSource = dttot
                    gvtotal.DataBind()

                    hidGrandTotalAmount.Value = drtot("Amount")
                    lblGrandTotalAmount.Text = hidGrandTotalAmount.Value

                    pnlHidden.Update()

                    If hidswacchtaxpercent.Value = 0 Then
                        gvtotal.Rows(5).Visible = False
                    End If
                    If hidKrishitaxPercent.Value = 0 Then
                        gvtotal.Rows(6).Visible = False
                    End If
                    BranchFill()
                    If ds.Tables("SelPI").Rows.Count > 0 Then
                        Me.ClientScript.RegisterStartupScript(Me.GetType, "Print", "<script language='javascript'>fnPrint();</script>")
                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("No")) Then
                            If Session("FinYear") <> ds.Tables("SelPI").Rows(0)("Year") Then
                                txtVNO.Text = ds.Tables("SelPI").Rows(0)("No") & "/" & ds.Tables("SelPI").Rows(0)("Year")
                            Else
                                txtVNO.Text = ds.Tables("SelPI").Rows(0)("No")
                            End If
                            upnlVNo.Update()
                        End If
                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("Date")) Then
                            txtDate.Text = Format(ds.Tables("SelPI").Rows(0)("Date"), "dd-MMM-yyyy")
                            ' hidDate.Value = Format(ds.Tables("SelPI").Rows(0)("Date"), "dd-MMM-yyyy")
                        End If
                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("Reference")) Then
                            txtReference.Text = ds.Tables("SelPI").Rows(0)("Reference")
                        End If
                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("CustomerID")) Then
                            hidcustomerid.Value = ds.Tables("SelPI").Rows(0)("CustomerID")
                            usrctrlCustomer.UsrCtrlValue = ds.Tables("SelPI").Rows(0)("CustomerID")
                            usrctrlCustomer.UsrCtrl_AcceptChanges()
                        End If
                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("Name")) Then
                            usrctrlCustomer.UsrCtrlText = ds.Tables("SelPI").Rows(0)("Name")
                            usrctrlCustomer.UsrCtrl_AcceptChanges()
                        End If

                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("CustPANNo")) Then
                            HidCustPanNo.Value = ds.Tables("SelPI").Rows(0)("CustPANNo")
                        End If
                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("CompPANNo")) Then
                            HidCompPanNo.Value = ds.Tables("SelPI").Rows(0)("CompPANNo")
                        End If

                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("Remarks")) Then
                            txtRemarks.Text = ds.Tables("SelPI").Rows(0)("Remarks")
                        End If

                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("DeliveryAddress")) Then
                            txtDeliveryAddress.Text = ds.Tables("SelPI").Rows(0)("DeliveryAddress")
                        End If


                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("Audited")) Then
                            If ds.Tables("SelPI").Rows(0)("Audited") = 1 Then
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

                        If ds.Tables("SelPI").Rows(0)("isCollectionPlanned") = 1 Then
                            rbtCollectionPlan.Checked = True
                            PnlGrid.Style.Add("display", "table-cell")
                            PnlCollectionIncharge.Style.Add("display", "table-cell")
                            pnlGrandTotamt.Style.Add("display", "table-cell")
                            'pnlauthorized.Style.Add("display", "table-cell")
                            hidChkPlan.Value = 1
                        Else
                            rbtNoPlan.Checked = True
                            PnlGrid.Style.Add("display", "none")
                            PnlCollectionIncharge.Style.Add("display", "none")
                            pnlGrandTotamt.Style.Add("display", "none")
                            pnlauthorized.Style.Add("display", "none")
                            hidChkPlan.Value = 0
                        End If

                        Dim bolApproved As Boolean = ds.Tables("SelPI").Rows(0)("isApproved")
                        If bolApproved = True Then
                            chkIsApproved.Checked = True
                            'hidApproved.Value = 1
                            If Not IsDBNull(ds.Tables("SelPI").Rows(0)("ApprovedName")) Then
                                usrctrlApprovedUser.UsrCtrlText = ds.Tables("SelPI").Rows(0)("ApprovedName")
                                hidApprovedName.Value = ds.Tables("SelPI").Rows(0)("ApprovedName")
                            End If

                            If Not IsDBNull(ds.Tables("SelPI").Rows(0)("ApprovedBy")) Then
                                usrctrlApprovedUser.UsrCtrlValue = ds.Tables("SelPI").Rows(0)("ApprovedBy")
                                hidApprovedID.Value = ds.Tables("SelPI").Rows(0)("ApprovedBy")
                            End If
                            usrctrlApprovedUser.UsrCtrl_AcceptChanges()

                            If Not IsDBNull(ds.Tables("SelPI").Rows(0)("ApprovedDate")) Then
                                txtApprovaldate.Text = ds.Tables("SelPI").Rows(0)("ApprovedDate")
                                hidAppdate.Value = ds.Tables("SelPI").Rows(0)("ApprovedDate")
                            End If

                            'If hidApproved.Value = 1 Then
                            '    hidApprovedID.Value = 1
                            'Else
                            '    hidApprovedID.Value = 0
                            'End If

                        Else
                            chkIsApproved.Checked = False
                            'If hidApproved.Value = 1 Then
                            '    hidApprovedID.Value = 1
                            'Else
                            '    hidApprovedID.Value = 0
                            'End If
                        End If

                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("CollectionInchargeID")) Then
                            If Not IsDBNull(ds.Tables("SelPI").Rows(0)("CollectionIncharge")) Then
                                usrctrlCollectionIncharge.UsrCtrlText = ds.Tables("SelPI").Rows(0)("CollectionIncharge")
                                hidCollectionIncharge.Value = ds.Tables("SelPI").Rows(0)("CollectionIncharge")
                            End If
                            usrctrlCollectionIncharge.UsrCtrlValue = ds.Tables("SelPI").Rows(0)("CollectionInchargeID")
                            hidCollectionInchargeID.Value = ds.Tables("SelPI").Rows(0)("CollectionInchargeID")
                            usrctrlCollectionIncharge.UsrCtrl_AcceptChanges()
                        End If

                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("BranchID")) Then
                            hidbranch.Value = ds.Tables("SelPI").Rows(0)("BranchID")
                        End If
                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("Year")) Then
                            hidpyear.Value = ds.Tables("SelPI").Rows(0)("Year")
                        End If

                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("SaleType")) Then
                            cboInvoiceType.SelectedValue = ds.Tables("SelPI").Rows(0)("SaleType")
                            If Val(ds.Tables("SelPI").Rows(0)("SaleType")) = 4 Then
                                hidOnlineSaleOrder.Value = "1"
                                cboInvoiceType.Style.Add("disabled", "table-cell")
                                cboInvoiceType.Enabled = False
                            End If
                        End If

                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("ReceivedAmountFlag")) Then
                            Dim inttype As Integer = CInt(ds.Tables("SelPI").Rows(0)("ReceivedAmountFlag"))
                            If inttype = 1 Then
                                cboInvoiceType.Enabled = False
                                divdt.Style.Add("display", "none")
                            End If
                        End If

                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("Form17")) Then
                            Dim bolForm17 As Boolean = ds.Tables("SelPI").Rows(0)("Form17")
                            If bolForm17 = True Then
                                chkForm17.Checked = True
                            Else
                                chkForm17.Checked = False
                            End If
                            chkForm17.Enabled = False
                        End If

                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("ProformaInvoiceID")) Then
                            usrctrlProINVNo.UsrCtrlText = ds.Tables("SelPI").Rows(0)("PInvNo")
                            usrctrlProINVNo.UsrCtrlValue = ds.Tables("SelPI").Rows(0)("ProformaInvoiceID")
                            usrctrlProINVNo.UsrCtrlEnabled = False
                            hidProformaInvoiceID.Value = ds.Tables("SelPI").Rows(0)("ProformaInvoiceID")

                        End If


                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("IdeatecInchargeID")) Then
                            usrctrlIdeatecIncharge.UsrCtrlValue = ds.Tables("SelPI").Rows(0)("IdeatecInchargeID")
                            usrctrlIdeatecIncharge.UsrCtrlText = ds.Tables("SelPI").Rows(0)("IdeatecIncharge")
                            usrctrlIdeatecIncharge.UsrCtrl_AcceptChanges()
                        End If

                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("StockPointID")) Then
                            cboStockPoint.SelectedValue = ds.Tables("SelPI").Rows(0)("StockPointID")
                            cboStockPoint.Enabled = False
                        End If


                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("SalesExecutiveID")) Then
                            ExecutiveSearch.UsrCtrlValue = ds.Tables("SelPI").Rows(0)("SalesExecutiveID")
                            ExecutiveSearch.UsrCtrlText = GetExecutiveName(ds.Tables("SelPI").Rows(0)("SalesExecutiveID"))
                            ExecutiveSearch.UsrCtrl_AcceptChanges()

                            btnSalesNew.Text = "View"
                        End If

                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("PreparedbyID")) Then
                            Preaparedby.UsrCtrlValue = ds.Tables("SelPI").Rows(0)("PreparedbyID")
                            Preaparedby.UsrCtrlText = GetExecutiveName(ds.Tables("SelPI").Rows(0)("PreparedbyID"))
                            Preaparedby.UsrCtrl_AcceptChanges()
                        End If

                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("SaleVoucherType")) Then
                            cboSaleType.SelectedValue = ds.Tables("SelPI").Rows(0)("SaleVoucherType")
                        End If

                        If cboSaleType.SelectedValue = 2 Then
                            'pLabour.Style.Add("display", "none")
                            'pnlFOURTHLEVEL.Style.Add("display", "none")
                            'FIFTHLEVEL.Visible = False 'Labour Charge Not Needed for GST
                            pnlOTherCharges.Update()
                            btnSearchExe.Style.Add("Display", "none")
                            btnSalesNew.Style.Add("Display", "none")
                            ExecutiveSearch.UsrCtrlEnabled = False
                            ExecutiveSearch.UsrCtrl_AcceptChanges()
                            cboInvoiceType.Enabled = False
                            chkIsVat.Enabled = False
                            cboTax.Enabled = False
                            'FOURTHLEVEL.Visible = False 'Labour Charge Not Needed for GST
                            upnlLabFour.Update()

                            'lblLabour.Visible = False
                            'pnlLabour.Update()
                            Dim btnsearch As HtmlInputButton = CType(AMDVC.FindControl("btnsearch"), HtmlInputButton)
                            btnsearch.Value = "List"
                            Dim btnupdate As HtmlInputButton = CType(AMDVC.FindControl("btnMod"), HtmlInputButton)
                            btnupdate.Disabled = True
                            Dim btndelete As HtmlInputButton = CType(AMDVC.FindControl("btnDel"), HtmlInputButton)
                            btndelete.Disabled = True
                            'Dim btnPrint As HtmlInputButton = CType(AMDVC.FindControl("btnPrint"), HtmlInputButton)
                            'btnPrint.Disabled = True
                        End If

                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("Against")) Then
                            cboBillAgainst.SelectedValue = ds.Tables("SelPI").Rows(0)("Against")
                            cboBillAgainst.Enabled = False

                            If ds.Tables("SelPI").Rows(0)("Against") = 5 Then
                                chkIsVat.Enabled = False
                            End If
                            If ds.Tables("SelPI").Rows(0)("Against") = 1 Or ds.Tables("SelPI").Rows(0)("Against") = 5 Then
                                'pnlPInvNo.Style.Add("display", "table-cell")
                            Else
                                'pnlPInvNo.Style.Add("display", "none")
                            End If

                            'If ds.Tables("SelPI").Rows(0)("Against") = 1 Or ds.Tables("SelPI").Rows(0)("Against") = 2 Then

                            '    cboStockPoint.Enabled = True
                            'Else
                            cboStockPoint.Enabled = False
                            'End If
                            If ds.Tables("SelPI").Rows(0)("Against") = 1 Then
                                'txtReference.Enabled = False
                                'pnlFOURTHLEVEL.Style.Add("display", "table-cell")  'Labour charges not needed GST
                                ScriptManager1.SetFocus(ExecutiveSearch.FindControl("txtsearch"))
                            Else
                                'txtReference.Enabled = True
                                'pnlFOURTHLEVEL.Style.Add("display", "none") 'Labour Charges Not Needed for GST
                                ScriptManager1.SetFocus(txtReference)
                            End If



                            If ds.Tables("SelPI").Rows(0)("Against") = 4 Then
                                pLabour.Style.Add("display", "table-cell")
                            Else
                                pLabour.Style.Add("display", "none")
                            End If
                        End If

                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("Against")) Then
                            If ds.Tables("SelPI").Rows(0)("Against") = 2 Or ds.Tables("SelPI").Rows(0)("Against") = 3 Then
                                cboNo.Style.Add("display", "table-cell")
                                lblNo.Style.Add("display", "table-cell")
                                SalesOrderno()
                            Else
                                cboNo.Style.Add("display", "none")
                                lblNo.Style.Add("display", "none")
                            End If
                        End If

                        If hidpb.Value <> "0" Then
                            If ds.Tables("SelPI6").Rows.Count > 0 Then
                                Dim strCustAddress As String
                                strCustAddress = ds.Tables("SelPI6").Rows(0)("Address1") & Chr(13)
                                strCustAddress += ds.Tables("SelPI6").Rows(0)("Address2") & Chr(13)
                                strCustAddress += ds.Tables("SelPI6").Rows(0)("City") & " - " & ds.Tables("SelPI6").Rows(0)("Pincode")
                                txtAddress.Text = strCustAddress
                            End If
                        End If

                        If Not Request.QueryString("VoucherFinYear") Is Nothing Then
                            If Request.QueryString("VoucherFinYear") <> Session("Finyear") Then
                                Me.RegisterStartupScript("lock", "<script language='javascript'>fnlock();</script>")
                            End If
                        End If

                        hidCustomerStateID.Value = ds.Tables("SelPI").Rows(0)("StateID")
                        hidCustomerGST.Value = ds.Tables("SelPI").Rows(0)("GSTApplicable")
                        hidCountryID.Value = ds.Tables("SelPI").Rows(0)("CountryID")

                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("GSTNo")) Then
                            hidCustomerGSTNo.Value = ds.Tables("SelPI").Rows(0)("GSTNo")
                        End If

                        If hidEInvoice.Value = "1" Then
                            If CDate(txtDate.Text) >= CDate(hidEinvoiceApplicable.Value) Then
                                If Not IsDBNull(ds.Tables("SelPI").Rows(0)("SalRetFlag")) Then
                                    hidSRRaised.Value = ds.Tables("SelPI").Rows(0)("SalRetFlag")
                                End If
                                If hidCustomerGSTNo.Value > "" Then
                                    pnlEinvoice.Style.Add("display", "table-cell")
                                    If Not IsDBNull(ds.Tables("SelPI").Rows(0)("EInvFlag")) Then
                                        If ds.Tables("SelPI").Rows(0)("EInvFlag") >= 24 Then
                                            pnlEinvoice.Attributes.Add("disabled", True)
                                        End If
                                    End If
                                End If

                                If Not IsDBNull(ds.Tables("SelPI").Rows(0)("IRN")) Then
                                    txtIRN.Text = ds.Tables("SelPI").Rows(0)("IRN")
                                    hidIRN.Value = ds.Tables("SelPI").Rows(0)("IRN")
                                    If ds.Tables("SelPI").Rows(0)("IRN") = "" Then
                                        If hidCustomerGSTNo.Value > "" Then
                                            btnGenerateJson.Style.Add("display", "table-cell")
                                        Else
                                            btnGenerateJson.Style.Add("display", "none")
                                        End If
                                    Else
                                        btnGenerateJson.Style.Add("display", "none")
                                        PnlEInvCancel.Style.Add("display", "table-cell")
                                    End If
                                End If

                                If Not IsDBNull(ds.Tables("SelPI").Rows(0)("AckNo")) Then
                                    txtAckno.Text = ds.Tables("SelPI").Rows(0)("AckNo")
                                End If

                                If Not IsDBNull(ds.Tables("SelPI").Rows(0)("AckDate")) Then
                                    txtAckDate.Text = Format(ds.Tables("SelPI").Rows(0)("AckDate"), "dd-MMM-yyyy")
                                End If

                                If txtAckDate.Text <> "" Then
                                    If ds.Tables("SelPI").Rows(0)("Editable_E-Invoice") > 1 Then
                                        'pnlEinvoice.Attributes.Add("disabled", True)
                                        pnlEinvoice.Attributes.Add("style", "pointer-events: none; opacity: 0.5;")
                                        div4.Style.Add("display", "none")
                                        txtIRN.ReadOnly = True
                                        txtAckno.ReadOnly = True
                                        txtAckDate.ReadOnly = True
                                        txtQRCode.ReadOnly = True
                                    End If
                                End If

                                If Not IsDBNull(ds.Tables("SelPI").Rows(0)("CancelledReason")) Then
                                    txtCancelReason.Text = ds.Tables("SelPI").Rows(0)("CancelledReason")
                                End If

                                If Not IsDBNull(ds.Tables("SelPI").Rows(0)("IRNCancelDate")) Then
                                    txtcanceldate.Text = Format(ds.Tables("SelPI").Rows(0)("IRNCancelDate"), "dd-MMM-yyyy")
                                Else
                                    txtcanceldate.Text = ""
                                End If

                                If txtAckDate.Text <> "" Then
                                    If txtcanceldate.Text = "" Then
                                        If ds.Tables("SelPI").Rows(0)("Allow_Cancel_E-Invoice") > 1 Then
                                            'PnlEInvCancel.Attributes.Add("disabled", True)
                                            PnlEInvCancel.Attributes.Add("style", "pointer-events: none; opacity: 0.5;")
                                            txtcanceldate.ReadOnly = True
                                            txtCancelReason.ReadOnly = True
                                            div5.Style.Add("display", "none")
                                        End If '
                                    Else
                                        If ds.Tables("SelPI").Rows(0)("Allow_Cancel_Editable") > 1 Then
                                            'PnlEInvCancel.Attributes.Add("disabled", True)
                                            PnlEInvCancel.Attributes.Add("style", "pointer-events: none; opacity: 0.5;")
                                            txtcanceldate.ReadOnly = True
                                            txtCancelReason.ReadOnly = True
                                            div5.Style.Add("display", "none")
                                        End If
                                    End If
                                End If


                                If Not IsDBNull(ds.Tables("SelPI").Rows(0)("QRCode")) Then
                                    txtQRCode.Text = ds.Tables("SelPI").Rows(0)("QRCode")
                                End If
                            End If
                        End If

                        'E-Invoice

                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("CountryID")) Then
                            If ds.Tables("SelPI").Rows(0)("CountryID") = 2 Then
                                pnlShipping.Style.Add("display", "table-cell")
                            Else
                                pnlShipping.Style.Add("display", "none")
                            End If
                        Else
                            pnlShipping.Style.Add("display", "none")
                        End If

                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("ShippingBillDate")) Then
                            txtShippingDate.Text = Format(ds.Tables("SelPI").Rows(0)("ShippingBillDate"), "dd-MMM-yyyy")
                        End If
                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("ShippingBillNo")) Then
                            txtShippingNo.Text = ds.Tables("SelPI").Rows(0)("ShippingBillNo")
                        End If

                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("PortID")) Then
                            cboPortCode.SelectedValue = ds.Tables("SelPI").Rows(0)("PortID")
                        End If

                        'If Not IsDBNull(ds.Tables("SelPI").Rows(0)("IsVat")) Then
                        '    If ds.Tables("SelPI").Rows(0)("IsVat") = 0 Then
                        '        chkIsVat.Checked = False
                        '        cboTax.Enabled = True
                        '        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("TaxID")) Then
                        '            cboTax.SelectedValue = ds.Tables("SelPI").Rows(0)("TaxID")
                        '        Else
                        '            chkIsVat.Enabled = False
                        '            cboTax.Enabled = False
                        '        End If
                        '    Else
                        '        chkIsVat.Checked = True
                        '        cboTax.Enabled = False
                        '    End If
                        'End If

                        If ds.Tables("SelPI").Rows(0)("isGST") = 1 Then
                            chkisGST.Checked = True
                            chkisGST.Enabled = False
                            chkIsVat.Checked = False
                            chkIsVat.Enabled = False
                            pnlISVat.Update()
                            pnlisGST.Update()
                            cboTax.Enabled = False
                            cboTax.SelectedValue = "-1"
                        ElseIf ds.Tables("SelPI").Rows(0)("IsVat") = 1 Then
                            chkisGST.Checked = False
                            chkisGST.Enabled = False
                            chkIsVat.Checked = True
                            chkIsVat.Enabled = True
                            pnlISVat.Update()
                            pnlisGST.Update()
                            cboTax.Enabled = False
                            cboTax.SelectedValue = "-1"
                        Else
                            chkisGST.Checked = False
                            chkisGST.Enabled = False
                            chkIsVat.Checked = False
                            chkIsVat.Enabled = True
                            pnlISVat.Update()
                            pnlisGST.Update()
                            cboTax.Enabled = True
                            cboTax.SelectedValue = ds.Tables("SelPI").Rows(0)("TaxID")
                        End If

                        If Not ds.Tables("SelPI").Rows(0)("isGST") Is Nothing Then
                            If ds.Tables("SelPI").Rows(0)("isGST") = 1 Then
                                If ds.Tables("SelPI").Rows(0)("GstBillType") = 0 Then
                                    cboGSTBillType.SelectedValue = -1
                                Else
                                    cboGSTBillType.SelectedValue = ds.Tables("SelPI").Rows(0)("GstBillType")
                                End If
                                'cboGSTBillType.Enabled = False
                            Else
                                If ds.Tables("SelPI").Rows(0)("GstBillType") = 0 Then
                                    cboGSTBillType.SelectedValue = -1
                                Else
                                    cboGSTBillType.SelectedValue = ds.Tables("SelPI").Rows(0)("GstBillType")
                                End If
                                cboGSTBillType.Enabled = False
                            End If
                        Else
                            cboGSTBillType.SelectedValue = 1
                            cboGSTBillType.Enabled = False
                        End If

                        upGstBillType.Update()

                        'If Not IsDBNull(ds.Tables("SelPI").Rows(0)("IsVat")) Then
                        '    If ds.Tables("SelPI").Rows(0)("IsVat") = 0 Then
                        '        chkIsVat.Checked = False
                        '        chkIsVat.Enabled = True
                        '        cboTax.Enabled = True
                        '        pnlISVat.Update()
                        '        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("TaxID")) Then
                        '            cboTax.SelectedValue = ds.Tables("SelPI").Rows(0)("TaxID")
                        '            'Else
                        '            '    chkIsVat.Enabled = False
                        '            '    cboTax.Enabled = False
                        '        End If
                        '    Else
                        '        chkIsVat.Checked = True
                        '        cboTax.Enabled = False
                        '        pnlISVat.Update()
                        '    End If
                        'End If

                        'If ds.Tables("SelPI").Rows(0)("isGST") = 0 Then
                        '    chkisGST.Checked = False
                        '    chkisGST.Enabled = False
                        '    'pnlchkVat.Style.Add("display", "table-cell")
                        'Else
                        '    chkisGST.Checked = True
                        '    chkisGST.Enabled = False
                        '    chkIsVat.Enabled = False
                        '    cboTax.Enabled = False
                        '    pnlISVat.Update()
                        '    'pnlchkVat.Style.Add("display", "none")
                        'End If

                    End If
                End If
            End If


            'Again OnLinr SaleOrder
            If Not ds Is Nothing Then
                If hidOnlineSaleOrder.Value = "1" Then
                    If Not ds.Tables("OLSoMasDet1") Is Nothing Then
                        If ds.Tables("OLSoMasDet1").Rows.Count > 0 Then
                            If Not IsDBNull(ds.Tables("OLSoMasDet1").Rows(0)("CustomerID")) Then
                                hidcustomerid.Value = ds.Tables("OLSoMasDet1").Rows(0)("CustomerID")
                                usrctrlCustomer.UsrCtrlValue = ds.Tables("OLSoMasDet1").Rows(0)("CustomerID")
                                usrctrlCustomer.UsrCtrlEnabled = False
                                usrctrlCustomer.UsrCtrl_AcceptChanges()
                                btnSearch.Style.Add("display", "none")
                            End If
                            If Not IsDBNull(ds.Tables("OLSoMasDet1").Rows(0)("CustomerName")) Then
                                usrctrlCustomer.UsrCtrlText = ds.Tables("OLSoMasDet1").Rows(0)("CustomerName")
                                usrctrlCustomer.UsrCtrl_AcceptChanges()
                            End If

                            If Not ds Is Nothing Then
                                If ds.Tables("OLSoMasDet12").Rows.Count > 0 Then
                                    Dim strCustAddress As String
                                    strCustAddress = ds.Tables("OLSoMasDet12").Rows(0)("Address1") & Chr(13)
                                    strCustAddress += ds.Tables("OLSoMasDet12").Rows(0)("Address2") & Chr(13)
                                    strCustAddress += ds.Tables("OLSoMasDet12").Rows(0)("City") & " - " & ds.Tables("OLSoMasDet12").Rows(0)("Pincode") & Chr(13)
                                    txtAddress.Text = strCustAddress
                                End If
                            End If

                            If Not IsDBNull(ds.Tables("OLSoMasDet1").Rows(0)("Form17")) Then
                                Dim bolForm17 As Boolean = ds.Tables("OLSoMasDet1").Rows(0)("Form17")
                                If bolForm17 = True Then
                                    chkForm17.Checked = True
                                Else
                                    chkForm17.Checked = False
                                End If
                                chkForm17.Enabled = False
                            End If
                            If Not IsDBNull(ds.Tables("OLSoMasDet1").Rows(0)("Against")) Then
                                cboBillAgainst.SelectedValue = ds.Tables("OLSoMasDet1").Rows(0)("Against")
                                cboBillAgainst.Enabled = False
                            End If
                            If Not IsDBNull(ds.Tables("OLSoMasDet1").Rows(0)("InvoiceType")) Then
                                cboInvoiceType.SelectedValue = ds.Tables("OLSoMasDet1").Rows(0)("InvoiceType")
                                cboInvoiceType.Enabled = False
                            End If

                        End If
                    End If
                End If
            End If
            'Again OnLinr SaleOrder

            ' to intitialize the js function for hiding columns in client side

            Me.ClientScript.RegisterStartupScript(Me.GetType, "close13", "<SCRIPT type=text/javascript>fnaggrid()</SCRIPT>")
            cboBillAgainst.Attributes.Add("onchange", "fnaggrid();BillAgainstChanged()")

            ' to pass customer id and other details for appending to popup's queries 
            If (cboBillAgainst.SelectedItem.Value = "2") Then
                Session("sessionPopUpQuery") = " customerid =" & hidcustomerid.Value & " and tm.branchid=" & Session("branchid")
            ElseIf cboBillAgainst.SelectedItem.Value = "3" Then
                Session("sessionPopUpQuery") = " customerid =" & hidcustomerid.Value & " and tm.branchid=" & Session("branchid")
            ElseIf cboBillAgainst.SelectedItem.Value = "4" Then
                Session("sessionPopUpQuery") = " customerid =" & hidcustomerid.Value & " and jobbranchid=" & Session("branchid") & " and JobID NOT IN (SELECT ISNULL(JobID,0) FROM txSales)"
            End If

            Session("sessionQuery") = " tmS.branchid=" & Session("branchid") & " and tmS.year=" & Session("FinYear")
            LastVoucherNo(sender, e)


            'If hidmode.Value <> "0" Then
            '    btnPrintNew.Style.Add("Display", "table-cell")
            'Else
            '    btnPrintNew.Style.Add("Display", "None")
            'End If


            If hidFAFlag.Value = 1 Then
                If hidbranch.Value = Session("branchid") And hidpyear.Value = Session("FinYear") Then
                    pnlAMDVC.Style.Add("display", "table-cell")
                Else
                    pnlAMDVC.Style.Add("display", "none")
                End If
            Else
                pnlAMDVC.Style.Add("display", "table-cell")
            End If

            gv_collection.DataSource = Session("dtCollectionPlan" + "_" + hidGID.Value)  ''---FOR SESSION HANDLING----'Sabari-5-july-24
            gv_collection.DataBind()

            If (Request.QueryString("invflag") = 1) Then
                hidPostBack_ValueChanged(sender, e)
            End If
            If cboBillAgainst.SelectedItem.Text = "DC Sales" Then
                cboStockPoint.SelectedIndex = "-1"
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Private Sub LastVoucherNo(ByVal sender As Object, ByVal e As EventArgs)
        ' getting previous invoice number
        Dim strPreParam As String = ""
        Dim dsPerInvNo As New DataSet
        strPreParam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidbranch.Value, 1)
        strPreParam &= dbac.fn_concat("VoucherTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, cboSaleType.SelectedValue, 1)
        strPreParam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidpyear.Value, 0)
        dsPerInvNo = dbac.fn_sp_DataSetTblNm("SP_00503_S_GetPrevInvNo", strPreParam, "SelPrevInv")

        If Not dsPerInvNo Is Nothing Then
            If dsPerInvNo.Tables("SelPrevInv").Rows.Count > 0 Then
                If Not IsDBNull(dsPerInvNo.Tables("SelPrevInv").Rows(0)("LtNO")) Then
                    lblprevinvno.Text = dsPerInvNo.Tables("SelPrevInv").Rows(0)("LtNO")
                    pnlprevinvno.Update()
                End If
            End If
        End If
        dsPerInvNo = Nothing
    End Sub
    Sub sb_Rights() ' assigning rights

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

            If (arRights(5).ToLower = "y") Then
                hidqtyoverride.Value = "1"
            Else
                hidqtyoverride.Value = "0"
            End If

            If arRights(8) = "Y" Then
                pnlauthorized.Style.Add("Display", "table-cell")
            Else
                pnlauthorized.Style.Add("Display", "none")
            End If

            If arRights(8) = "Y" Then
                hidApproved.Value = 1
            Else
                hidApproved.Value = 0
            End If

            'If (HidRights.Value.Trim = "") Then
            If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet() ' assigning module id to dbaccess
        dbac.ModuleId = ModuleRights.ModuleEnumtype.INVOICE
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub
    Protected Sub Hidvat_tax_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles Hidvat_tax.ValueChanged
        ' this function will be called if user changes vat or tax

        Try
            If chkisGST.Checked = False Then
                chkIsVat.Enabled = True
                pnlISVat.Update()
            End If

            If chkIsVat.Checked = False Then
                cboTax.Enabled = True
            Else
                cboTax.Enabled = False
            End If
            ' updating tax hiddenfeils with tax percent

            Dim ds2 As New DataSet
            Dim strparam2 As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboTax.SelectedValue, 0)
            ds2 = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam2, "Tax")
            If Not ds2 Is Nothing Then
                If ds2.Tables("Tax").Rows.Count > 0 Then
                    taxpercent.Value = ds2.Tables("Tax").Rows(0)("Tax")
                    pnlHidden.Update()
                End If
            End If

            Call ReCalculateTax()  ' this function is to re calculate tax as per user selection
            'Nathan changes for 8-Oct-2008
            'THIRDLEVEL.LoadTaxGrid()
            'Dim inv As New Grid_Invoices
            'Dim gv As GridView, obj As Object

            'obj = THIRDLEVEL.FindControl("SECONDLEVEL")
            'gv = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            'inv.GetParentObj(Me.THIRDLEVEL)
            'inv.HideCol(gv) ' this function is to hide columns as per user tax selection
            ' THIRDLEVEL.gridFill()
            FIFTHLEVEL.loadDropdown()
            FIFTHLEVEL.loadtaxdropdown()
            sb_FocusCbo("cboTax")
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Private Sub ReCalculateTax() ' this function will be called if user changes vat to tax or vice versa

        Try
            Dim dt As DataTable, intCnt As Integer, bolModified As Boolean = False

            dt = CType(Session("SessSI" + "_" + hidGID.Value), DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24

            'Nathan 21-Dec-2013 CST Related Changes
            'If chkIsVat.Checked = True Then
            For intCnt = 0 To dt.Rows.Count - 1
                If Not IsDBNull(dt.Rows(intCnt)("fixedrate")) Then
                    dt.Rows(intCnt)("Rate") = dt.Rows(intCnt)("fixedrate") / CDbl((1 + (dt.Rows(intCnt)("TaxPercent") / 100)))
                    dt.Rows(intCnt)("SaleRate") = dt.Rows(intCnt)("Rate") - ((dt.Rows(intCnt)("Rate") / 100) * dt.Rows(intCnt)("IDisPer")) - ((dt.Rows(intCnt)("Rate") / 100) * dt.Rows(intCnt)("CDisPer"))
                    dt.Rows(intCnt)("Amount") = dt.Rows(intCnt)("SaleRate") * dt.Rows(intCnt)("Qty")
                    dt.Rows(intCnt)("ICURRENT_AMD") = "U"
                    dt.AcceptChanges()
                    bolModified = True
                End If
            Next
            'Else
            '    Dim ds2 As New DataSet
            '    Dim strparam2 As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboTax.SelectedValue, 0)
            '    ds2 = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam2, "Tax")
            '    If Not ds2 Is Nothing Then
            '        If ds2.Tables("Tax").Rows.Count > 0 Then
            '            For intCnt = 0 To dt.Rows.Count - 1
            '                If Not IsDBNull(dt.Rows(intCnt)("fixedrate")) Then
            '                    dt.Rows(intCnt)("Rate") = dt.Rows(intCnt)("fixedrate") / CDbl((1 + (ds2.Tables("Tax").Rows(0)("Tax") / 100)))
            '                    dt.Rows(intCnt)("SaleRate") = dt.Rows(intCnt)("Rate") - ((dt.Rows(intCnt)("Rate") / 100) * dt.Rows(intCnt)("IDisPer")) - ((dt.Rows(intCnt)("Rate") / 100) * dt.Rows(intCnt)("CDisPer"))
            '                    dt.Rows(intCnt)("Amount") = dt.Rows(intCnt)("SaleRate") * dt.Rows(intCnt)("Qty")
            '                    dt.Rows(intCnt)("ICURRENT_AMD") = "U"
            '                    dt.AcceptChanges()
            '                    bolModified = True
            '                End If
            '            Next
            '        End If
            '    End If
            'End If

            Session("SessSI" + "_" + hidGID.Value) = dt ''----FOR SESSION HANDLING- 'Sabari-5-july-24

            FIFTHLEVEL.loadDropdown()
            If bolModified Then Me.THIRDLEVEL.gridFill()
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Public Sub CalculateTotals() ' this function calls the calculate totals function in third level user control

        Try

            'Dim salesinv As Grid_Invoices = New Grid_Invoices
            'salesinv.GetParentObj(Me.THIRDLEVEL)
            'salesinv.CalculateTotals()
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Protected Sub hidBAChange_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidBAChange.ValueChanged

        ' this sub will be called when the user changes against drop down

        Try
            Dim gv As GridView, obj As Object

            ' invoice main grid is reset here
            ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            Dim dt As System.Data.DataTable
            dt = CType(Session("SessSI" + "_" + hidGID.Value), System.Data.DataTable)
            dt.Rows.Clear()
            Session("SessSI" + "_" + hidGID.Value) = dt

            'serialNo Session Clear
            HttpContext.Current.Session("serialInvSummDelFlag" + "_" + hidGID.Value) = Nothing
            HttpContext.Current.Session("DT_InvoiceSerialNoID" + "_" + hidGID.Value) = Nothing

            If Not (Session("DT_InvoiceSerialNo" + "_" + hidGID.Value) Is Nothing) Then
                Dim dtSno As DataTable
                dtSno = CType(Session("DT_InvoiceSerialNo" + "_" + hidGID.Value), DataTable)
                dtSno.Rows.Clear()
                dtSno.AcceptChanges()
                Session("DT_InvoiceSerialNo" + "_" + hidGID.Value) = dtSno
            End If
            grdSerialNo.DataSource = Nothing
            grdSerialNo.DataBind()
            pnlSerialNo.Style.Add("display", "none")
            lblQtyErrMsg.Text = ""
            upnlSerialNo.Update()

            If Not (Session("DT_InvoiceSNoSummary" + "_" + hidGID.Value) Is Nothing) Then
                Dim dtSnoSummary As DataTable
                dtSnoSummary = CType(Session("DT_InvoiceSNoSummary" + "_" + hidGID.Value), DataTable)
                dtSnoSummary.Rows.Clear()
                dtSnoSummary.AcceptChanges()
                Session("DT_InvoiceSNoSummary" + "_" + hidGID.Value) = dtSnoSummary
            End If
            grdSNOSummary.DataSource = Nothing
            grdSNOSummary.DataBind()
            upnlSNOSummary.Update()

            Dim dtInvoiceTax As New DataTable
            If Not (Session("InvTax" + "_" + hidGID.Value) Is Nothing) Then
                dtInvoiceTax = CType(Session("InvTax" + "_" + hidGID.Value), DataTable)
                dtInvoiceTax.Rows.Clear()
                dtInvoiceTax.AcceptChanges()
                Session("InvTax" + "_" + hidGID.Value) = dtInvoiceTax
            End If
            'gvtax.DataSource = dtInvoiceTax
            'gvtax.DataBind()
            'pnlTax.Update()

            obj = THIRDLEVEL.FindControl("SECONDLEVEL")
            obj.bolHeaderFlag = False
            obj.GridView_DataBind()
            obj.GridHeader()
            gv = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            gv.FooterRow.Visible = False
            gv.Rows(0).Visible = False

            ' labour charges grid is cleared here

            Dim dtLC As DataTable
            dtLC = CType(Session("InvLabChg" + "_" + hidGID.Value), DataTable)
            dtLC.Clear()
            Session("InvLabChg" + "_" + hidGID.Value) = dtLC
            ''----FOR SESSION HANDLING- 'Sabari-5-july-24


            Dim pi As New Grid_Invoices
            'pi.GetParentObj(Me.THIRDLEVEL)
            'pi.HideCol(gv)
            Me.THIRDLEVEL.gridFill()


            If cboBillAgainst.SelectedValue = "4" Then
                pi.FillLaborCharge() ' to fill labour charges static grid

            ElseIf cboBillAgainst.SelectedValue = "1" Then
                obj = FOURTHLEVEL.FindControl("SECONDLEVEL")             ' to reset labour charges entry grid
                obj.bolHeaderFlag = False
                obj.GridView_DataBind()
                obj.GridHeader()
                gv = CType(obj.FindControl("GV_IdeaGrid"), GridView)
                gv.FooterRow.Visible = False
                gv.Rows(0).Visible = False
            End If
            Me.FOURTHLEVEL.gridFill()

            obj = FIFTHLEVEL.FindControl("SECONDLEVEL") ' resetting other charges grid
            obj.bolHeaderFlag = False
            obj.GridView_DataBind()
            obj.GridHeader()
            gv = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            gv.FooterRow.Visible = False
            gv.Rows(0).Visible = False
            Me.FIFTHLEVEL.gridFill()

            'THIRDLEVEL.LoadTaxGrid()  ' resetting tax grid

            FIFTHLEVEL.loadDropdown()
            ' re assigning values to the popup queries amendment
            If (cboBillAgainst.SelectedItem.Value = "2") Then
                Session("sessionPopUpQuery") = " customerid =" & hidcustomerid.Value & " and tm.branchid=" & Session("branchid")
            ElseIf cboBillAgainst.SelectedItem.Value = "3" Then
                Session("sessionPopUpQuery") = " customerid =" & hidcustomerid.Value & " and tm.branchid=" & Session("branchid")
            ElseIf cboBillAgainst.SelectedItem.Value = "4" Then
                Session("sessionPopUpQuery") = " customerid =" & hidcustomerid.Value & " and jobbranchid=" & Session("branchid") & " and JobID NOT IN (SELECT ISNULL(JobID,0) FROM txSales)"
            End If



            'resetting service tax display


            obj = FOURTHLEVEL.FindControl("SECONDLEVEL")
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            'Dim lblsp As Label = headerRow.Cells(4).Controls(0)
            'nathan 3-Mar-2009
            'lblsp.Text = "Service Tax @ " & hidservicetaxpercent.Value & "%"

            obj = THIRDLEVEL.FindControl("SECONDLEVEL")


            'resetting main grid buttons


            Dim btnadd As Button = CType(obj.FindControl("GridView_btnAdd"), Button)
            Dim btnUpdate As Button = CType(obj.FindControl("GridView_btnUpdate"), Button)
            Dim btnClear As Button = CType(obj.FindControl("btnClear"), Button)


            btnadd.Visible = True
            btnUpdate.Visible = False
            btnClear.Visible = True

            If cboBillAgainst.SelectedValue = "4" Then
                btnadd.Visible = False
                btnUpdate.Visible = False
                btnClear.Visible = True
            End If



            'resetting labour charges grid buttons
            obj = FOURTHLEVEL.FindControl("SECONDLEVEL")

            Dim btnaddl As Button = CType(obj.FindControl("GridView_btnAdd"), Button)
            Dim btnUpdatel As Button = CType(obj.FindControl("GridView_btnUpdate"), Button)
            Dim btnClearl As Button = CType(obj.FindControl("btnClear"), Button)


            btnaddl.Visible = True
            btnUpdatel.Visible = False
            btnClearl.Visible = True

            ' resetting other charges grid buttons
            obj = FIFTHLEVEL.FindControl("SECONDLEVEL")

            Dim btnadd2 As Button = CType(obj.FindControl("GridView_btnAdd"), Button)
            Dim btnUpdate2 As Button = CType(obj.FindControl("GridView_btnUpdate"), Button)
            Dim btnClear2 As Button = CType(obj.FindControl("btnClear"), Button)


            btnadd2.Visible = True
            btnUpdate2.Visible = False
            btnClear2.Visible = True

            Me.ClientScript.RegisterStartupScript(Me.GetType, "clearboxes", "<script language='javascript'>clearboxes();</script>")

            cboBillAgainst.Focus()
            ScriptManager1.SetFocus(cboBillAgainst)
            'Nathan 3-Mar-2009
            If cboBillAgainst.SelectedValue = "5" Then
                Me.THIRDLEVEL.Visible = False
            Else
                Me.THIRDLEVEL.Visible = True
            End If

            FIFTHLEVEL.loadtaxdropdown()

            SalesOrderno()
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_loadGrid(ByVal sender As Object, ByVal e As EventArgs) Handles hidGridFill.ValueChanged
        Me.THIRDLEVEL.gridFill() ' calling the grid fill routine in third level when the grid is loaded from popup
        FIFTHLEVEL.loadDropdown()
    End Sub
    Protected Sub customerselected_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs)

        ' this subroutine will be called when customer is changed

        Try
            Dim ds As New DataSet
            Dim strparam As String = ""

            If cboBillAgainst.SelectedValue <> "1" Then
                hidBAChange_ValueChanged(sender, e)
                Exit Sub
            End If


            Me.ClientScript.RegisterStartupScript(Me.GetType, "clearboxes", "<script language='javascript'>clearboxes();</script>")

            Dim dt As DataTable = CType(Session("SessSI" + "_" + hidGID.Value), System.Data.DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            Dim dr As DataRow, bolmodified As Boolean = False

            For Each dr In dt.Rows

                Dim ds3 As DataSet

                strparam = dbac.fn_concat("itemcode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dr("PartNumber"), 1)
                strparam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidcustomerid.Value, 1)
                strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
                strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtDate.Text, 0)

                ds3 = dbac.fn_sp_DataSet("sp_00494_S_ItemsDet", strparam)

                ' getting customer rate 

                If Not ds3 Is Nothing Then

                    If ds3.Tables(0).Rows.Count > 0 Then

                        dr("TaxPercent") = ds3.Tables(0).Rows(0)("TaxPercent")
                        dr("TaxID") = ds3.Tables(0).Rows(0)("TaxID")
                        'Nathan 21-Dec-2013 CST Related Changes
                        'If chkIsVat.Checked = True Then
                        dr("Rate") = ds3.Tables(0).Rows(0)("fixedrate") / CDbl((1 + (ds3.Tables(0).Rows(0)("TaxPercent") / 100)))
                        'Else
                        '    Dim ds4 As New DataSet
                        '    Dim strparam2 As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboTax.SelectedValue, 0)
                        '    ds4 = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam2, "Tax")
                        '    If Not ds4 Is Nothing Then
                        '        If ds4.Tables("Tax").Rows.Count > 0 Then
                        '            dr("Rate") = ds3.Tables(0).Rows(0)("fixedrate") / CDbl((1 + (ds4.Tables("Tax").Rows(0)("Tax") / 100)))
                        '            taxpercent.Value = ds4.Tables("Tax").Rows(0)("Tax")
                        '            pnlHidden.Update()
                        '        End If
                        '    End If
                        'End If


                        'if customer rate is true then setting item discount and customer discount to 0

                        If ds3.Tables(0).Rows(0)("RateType") = 1 Then

                            dr("SaleRate") = dr("Rate")
                            dr("IDisPer") = 0
                            dr("CDisPer") = 0
                        Else

                            dr("SaleRate") = dr("Rate") - ((dr("Rate") / 100) * ds3.Tables(0).Rows(0)("idisper")) - ((dr("Rate") / 100) * ds3.Tables(0).Rows(0)("cdisper"))
                            dr("IDisPer") = ds3.Tables(0).Rows(0)("idisper")
                            dr("CDisPer") = ds3.Tables(0).Rows(0)("cdisper")
                        End If

                        dr("FixedRate") = ds3.Tables(0).Rows(0)("fixedrate")
                        dr("Amount") = dr("SaleRate") * dr("Qty")
                        dr("RateType") = ds3.Tables(0).Rows(0)("RateType")
                        dt.AcceptChanges()
                        bolmodified = True
                    End If
                End If
            Next



            'if data table is modified then calling the grid fill routine and load tax grid routine
            Dim gv As GridView, obj As Object
            If bolmodified Then
                Session("SessSI" + "_" + hidGID.Value) = dt ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                THIRDLEVEL.LoadTaxGrid()
                'Dim inv As New Grid_Invoices
                'obj = THIRDLEVEL.FindControl("SECONDLEVEL")
                'gv = CType(obj.FindControl("GV_IdeaGrid"), GridView)
                ''inv.GetParentObj(Me.THIRDLEVEL)
                'inv.HideCol(gv)
                Me.THIRDLEVEL.gridFill()
            End If

            FIFTHLEVEL.loadDropdown()





            obj = THIRDLEVEL.FindControl("SECONDLEVEL")


            'resetting main grid buttons


            Dim btnadd As Button = CType(obj.FindControl("GridView_btnAdd"), Button)
            Dim btnUpdate As Button = CType(obj.FindControl("GridView_btnUpdate"), Button)
            Dim btnClear As Button = CType(obj.FindControl("btnClear"), Button)


            btnadd.Visible = True
            btnUpdate.Visible = False
            btnClear.Visible = True

            If cboBillAgainst.SelectedValue = "4" Then
                btnadd.Visible = False
                btnUpdate.Visible = False
                btnClear.Visible = True
            End If

            'resetting labour charges grid buttons
            obj = FOURTHLEVEL.FindControl("SECONDLEVEL")

            Dim btnaddl As Button = CType(obj.FindControl("GridView_btnAdd"), Button)
            Dim btnUpdatel As Button = CType(obj.FindControl("GridView_btnUpdate"), Button)
            Dim btnClearl As Button = CType(obj.FindControl("btnClear"), Button)


            btnaddl.Visible = True
            btnUpdatel.Visible = False
            btnClearl.Visible = True


            'resetting service tax display

            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            'Dim lblsp As Label = headerRow.Cells(4).Controls(0)
            'Nathan 3-Mar-2009
            'lblsp.Text = "Service Tax @ " & hidservicetaxpercent.Value & "%"



            ' resetting other charges grid buttons
            obj = FIFTHLEVEL.FindControl("SECONDLEVEL")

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
    Protected Sub formreset_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs)

        'this sub will be called when the form is resetted

        Try
            Dim intGstBillEnabled As Integer

            'pnlGST.Style.Add("display", "table-cell")
            'pnlchkVat.Style.Add("display", "none")

            hidCustomerStateID.Value = 0
            hidCustomerGST.Value = 0
            hidCountryID.Value = 1
            cboStockPoint.Enabled = True
            'Dim ArSQL As ArrayList = New ArrayList()
            'Dim ArParam As ArrayList = New ArrayList()
            'Dim ArTblNm As ArrayList = New ArrayList()
            'Dim strparam As String = ""
            'strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
            'ArSQL.Add("USP_S_50084_BranchStockPoint")
            'ArTblNm.Add("mStockPoints")
            'ArParam.Add(strparam)
            'Dim ds1 As New DataSet
            'ds1 = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            'If cboStockPoint.Items.Count > 2 Then
            '    If Not IsDBNull(ds1.Tables("mStockPoints").Rows(0)("BranchID")) Then
            '        Dim i As Integer = 0
            '        For Each row As DataRow In ds1.Tables("mStockPoints").Rows
            '            Dim SID As Integer = CInt(row("BranchID"))
            '            i += 1
            '            If SID > 0 Then
            '                cboStockPoint.SelectedIndex = i
            '                pnlstockpoint.Update()
            '                Exit For
            '            End If
            '        Next
            '    End If
            'Else
            '    cboStockPoint.SelectedIndex = "1"
            '    pnlstockpoint.Update()
            'End If


            chkisGST.Checked = True
            chkisGST.Enabled = True
            pnlisGST.Update()

            chkIsVat.Enabled = False
            chkIsVat.Checked = False
            pnlISVat.Update()

            cboTax.Enabled = False
            cboTax.SelectedValue = "-1"

            FIFTHLEVEL.Visible = True
            pnlOTherCharges.Update()

            'FOURTHLEVEL.Visible = True 'Labour Charge Not Needed for GST
            upnlLabFour.Update()
            'clearing invoice flag for form reset
            ' Session("invoiceflag") = Nothing

            ' resetting ither charges grid
            ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            dt = CType(Session("DT_OthCharge" + "_" + hidGID.Value), System.Data.DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("DT_OthCharge" + "_" + hidGID.Value) = dt
            hidBAChange_ValueChanged(sender, e)

            Dim obj As Object

            'updating other charges update panel
            pnlOTherCharges.Update()

            'serialNo Session Clear
            HttpContext.Current.Session("serialInvSummDelFlag" + "_" + hidGID.Value) = Nothing
            HttpContext.Current.Session("DT_InvoiceSerialNoID" + "_" + hidGID.Value) = Nothing

            If Not (Session("DT_InvoiceSerialNo" + "_" + hidGID.Value) Is Nothing) Then
                Dim dtSno As DataTable
                dtSno = CType(Session("DT_InvoiceSerialNo" + "_" + hidGID.Value), DataTable)
                dtSno.Rows.Clear()
                dtSno.AcceptChanges()
                Session("DT_InvoiceSerialNo" + "_" + hidGID.Value) = dtSno
            End If
            grdSerialNo.DataSource = Nothing
            grdSerialNo.DataBind()
            pnlSerialNo.Style.Add("display", "none")
            lblQtyErrMsg.Text = ""
            upnlSerialNo.Update()

            If Not (Session("DT_InvoiceSNoSummary" + "_" + hidGID.Value) Is Nothing) Then
                Dim dtSnoSummary As DataTable
                dtSnoSummary = CType(Session("DT_InvoiceSNoSummary" + "_" + hidGID.Value), DataTable)
                dtSnoSummary.Rows.Clear()
                dtSnoSummary.AcceptChanges()
                Session("DT_InvoiceSNoSummary" + "_" + hidGID.Value) = dtSnoSummary
            End If
            grdSNOSummary.DataSource = Nothing
            grdSNOSummary.DataBind()
            upnlSNOSummary.Update()

            Dim dtInvoiceTax As New DataTable
            If Not (Session("InvTax" + "_" + hidGID.Value) Is Nothing) Then
                dtInvoiceTax = CType(Session("InvTax" + "_" + hidGID.Value), DataTable)
                dtInvoiceTax.Rows.Clear()
                dtInvoiceTax.AcceptChanges()
                Session("InvTax" + "_" + hidGID.Value) = dtInvoiceTax
            End If
            gvtax.DataSource = dtInvoiceTax
            gvtax.DataBind()
            pnlTax.Update()
            ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            sb_SerialNoSessClear(sender, e)

            ' resetting branch year and date hidden fields
            hidbranch.Value = Session("BranchID")
            hidpyear.Value = Session("FinYear")
            txtDate.Text = dbac.fn_LocalDt(Session("timeoffset"))
            hidDate.Value = dbac.fn_LocalDt(Session("timeoffset"))

            hidApprovedDate.Value = dbac.fn_LocalDt(Session("timeoffset"))

            'if customer search list control is disabled then enabling
            usrctrlCustomer.UsrCtrlEnabled = True
            usrctrlCustomer.UsrCtrl_AcceptChanges()



            obj = THIRDLEVEL.FindControl("SECONDLEVEL")


            'resetting main grid buttons


            Dim btnadd As Button = CType(obj.FindControl("GridView_btnAdd"), Button)
            Dim btnUpdate As Button = CType(obj.FindControl("GridView_btnUpdate"), Button)
            Dim btnClear As Button = CType(obj.FindControl("btnClear"), Button)


            btnadd.Visible = True
            btnUpdate.Visible = False
            btnClear.Visible = True



            'resetting labour charges grid buttons
            obj = FOURTHLEVEL.FindControl("SECONDLEVEL")

            Dim btnaddl As Button = CType(obj.FindControl("GridView_btnAdd"), Button)
            Dim btnUpdatel As Button = CType(obj.FindControl("GridView_btnUpdate"), Button)
            Dim btnClearl As Button = CType(obj.FindControl("btnClear"), Button)


            btnaddl.Visible = True
            btnUpdatel.Visible = False
            btnClearl.Visible = True


            'resetting service tax display

            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            'Dim lblsp As Label = headerRow.Cells(4).Controls(0)
            'Nathan 3-Mar-2009
            'lblsp.Text = "Service Tax @ " & hidservicetaxpercent.Value & "%"



            ' resetting other charges grid buttons
            obj = FIFTHLEVEL.FindControl("SECONDLEVEL")

            Dim btnadd2 As Button = CType(obj.FindControl("GridView_btnAdd"), Button)
            Dim btnUpdate2 As Button = CType(obj.FindControl("GridView_btnUpdate"), Button)
            Dim btnClear2 As Button = CType(obj.FindControl("btnClear"), Button)


            btnadd2.Visible = True
            btnUpdate2.Visible = False
            btnClear2.Visible = True

            'repopulating dropdown when form is resetted

            FIFTHLEVEL.loadDropdown()

            ' setting amdvc to add mode
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            hidmode.Value = "0"

            Me.ClientScript.RegisterStartupScript(Me.GetType, "close1", "<script language='javascript'>fnload(1);</script>")

            'clearing any temporary data in the grid textboxes

            Me.ClientScript.RegisterStartupScript(Me.GetType, "clearboxes", "<script language='javascript'>clearboxes();</script>")
            hidOnlineSaleOrder.Value = ""

            'If hidmode.Value <> "0" Then
            '    btnPrintNew.Style.Add("Display", "table-cell")
            'Else
            '    btnPrintNew.Style.Add("Display", "None")
            'End If

            pnlHidden.Update()
            UpdatePanelCtrl.Update()

            ScriptManager1.SetFocus(usrctrlCustomer.FindControl("txtsearch"))


            FIFTHLEVEL.loadDropdown()
            LastVoucherNo(sender, e)

            'If Not Request.QueryString("id") Is Nothing Then
            '    hidpb.Value = Request.QueryString("id")
            'Else
            '    hidpb.Value = "0"
            'End If

            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrNme As New ArrayList

            modRights.sb_RightsProc(astrSql, astrNme, astrData, dbac.ModuleId, Session("empid"))

            astrData.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleOptions.ServiceTaxPercent_Invoice, 0))
            astrSql.Add("SP_00502_S_GetKeyOptions")
            astrNme.Add("SelSTP1")

            astrData.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleOptions.SwachhTaxPercent_Invoice, 0))
            astrSql.Add("SP_00502_S_GetKeyOptions")
            astrNme.Add("SelSBTP2")

            astrData.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleOptions.KrishiKTaxPercent_Invoice, 0))
            astrSql.Add("SP_00502_S_GetKeyOptions")
            astrNme.Add("SelKKTP2")

            'GST Applicable from Umai 23-Jun-2017
            astrData.Add("")
            astrSql.Add("SP_20357_S_aOptionsGST")
            astrNme.Add("GSTApplicable")

            'InvoiceNo Editable Or Not based on aoptions 09-Feb-2018
            astrData.Add("")
            astrSql.Add("SP_20371_S_InvoiceNoEditable")
            astrNme.Add("InvoiceNotEditable")

            'GSTBillType Enabled Based on aoptions Umai 16-Feb-2018
            astrSql.Add("SP_20363_S_GSTSchemeEnabledOption")
            astrData.Add("")
            astrNme.Add("GstBillType")
            astrData.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 224, 0))
            astrSql.Add("SP_00502_S_GetKeyOptions")
            astrNme.Add("E-Invoice")

            astrData.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 225, 0))
            astrSql.Add("SP_00502_S_GetKeyOptions")
            astrNme.Add("EInvoiceApp")

            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)


            hidservicetaxpercent.Value = ds.Tables("SelSTP1").Rows(0)("Value")
            hidswacchtaxpercent.Value = ds.Tables("SelSBTP2").Rows(0)("Value")
            hidKrishitaxPercent.Value = ds.Tables("SelKKTP2").Rows(0)("Value")

            'GST Date Applicable From Umai 23-Jun-2017
            hidGSTApplicable.Value = ds.Tables("GSTApplicable").Rows(0)("GSTApplicable")
            hidEInvoice.Value = ds.Tables("E-Invoice").Rows(0)("Value")
            hidEinvoiceApplicable.Value = ds.Tables("EInvoiceApp").Rows(0)("Value")

            If CDate(txtDate.Text) < CDate(hidGSTApplicable.Value) Then
                'pnlGST.Style.Add("display", "none")
                'pnlchkVat.Style.Add("display", "table-cell")
                'pnlisGST.Update()
                'pnlISVat.Update()
            Else
                'pnlGST.Style.Add("display", "table-cell")
                'pnlchkVat.Style.Add("display", "none")
                'chkisGST.Checked = True
                'pnlisGST.Update()
                'pnlISVat.update()
            End If

            'InvoiceNo Editable Or Not based on aoptions Umai 12-feb-2018
            If Not ds.Tables("InvoiceNotEditable").Rows(0)("Value") Is Nothing Then
                If ds.Tables("InvoiceNotEditable").Rows(0)("Value") = 1 Then
                    txtVNO.Enabled = True
                Else
                    txtVNO.Enabled = False
                End If
                upnlVNo.Update()
            End If

            gv_collection.Enabled = True
            lblErrorMessage.Text = ""
            hidApprovedID.Value = ""
            hidApprovedName.Value = ""
            hidAppdate.Value = ""
            txtApprovaldate.Text = ""
            chkIsApproved.Checked = False
            usrctrlApprovedUser.UsrCtrlText = ""
            usrctrlApprovedUser.UsrCtrlValue = ""
            usrctrlApprovedUser.UsrCtrl_AcceptChanges()

            ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            If Not (Session("dtCollectionPlan" + "_" + hidGID.Value) Is Nothing) Then
                dtCollectionPlan = CType(Session("dtCollectionPlan" + "_" + hidGID.Value), DataTable)
                dtCollectionPlan.Rows.Clear()
                dtCollectionPlan.AcceptChanges()
                Session("dtCollectionPlan" + "_" + hidGID.Value) = dtCollectionPlan
            End If
            gv_collection.DataSource = dtCollectionPlan
            gv_collection.DataBind()
            gv_collection.CancelEdit()
            dtCollection()
            UpnlgvCollection.Update()

            'Session("dtCollectionPlan") = Nothing

            hidCollectionIncharge.Value = ""
            hidCollectionInchargeID.Value = ""

            usrctrlCollectionIncharge.UsrCtrlValue = ""
            usrctrlCollectionIncharge.UsrCtrlText = ""
            usrctrlCollectionIncharge.UsrCtrlEnabled = True
            usrctrlCollectionIncharge.UsrCtrl_AcceptChanges()
            hidChkPlan.Value = 0
            sb_Rights()

            'If hidApproved.Value = 1 Then
            rbtNoPlan.Checked = True
            hidChkPlan.Value = 0
            'Else
            'rbtNoPlan.Checked = False
            'rbtCollectionPlan.Checked = False
            'End If

            rbtNoPlan.Enabled = True
            hidGrandTotalAmount.Value = ""
            pnlHidden.Update()
            upnlCollectionPlan.Update()

            If Not ds Is Nothing Then
                If ds.Tables("GstBillType").Rows.Count > 0 Then
                    intGstBillEnabled = ds.Tables("GstBillType").Rows(0)("GSTSchemeEnabled")
                    If intGstBillEnabled = 1 Then
                        cboGSTBillType.Enabled = True
                    Else
                        cboGSTBillType.Enabled = False
                    End If
                End If
            End If
            cboGSTBillType.SelectedValue = "-1"
            upGstBillType.Update()

            hidIRN.Value = ""
            txtAckDate.Text = ""
            pnlEinvoice.Style.Add("display", "none")
            upnlEinvoice.Update()
            btnGenerateJson.Style.Add("display", "none")
            hidCustomerGSTNo.Value = ""
            PnlEInvCancel.Style.Add("display", "none")
            upnlEInvCancel.Update()
            HttpContext.Current.Session("EinvupdateStatus" + "_" + hidGID.Value) = 0
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try

    End Sub

    Protected Sub cboInvoiceType_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)

    End Sub

    Protected Sub customerselected_ValueChanged1(ByVal sender As Object, ByVal e As System.EventArgs) Handles customerselected.ValueChanged

    End Sub
    Private Function GetExecutiveName(ByVal ExecutiveID As Long) As String

        'this function is to assign default value for executive as per the user login.

        Try
            Dim dsexec As DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrNme As New ArrayList

            astrData.Add(dbac.fn_concat("@ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ExecutiveID, 0))
            astrSql.Add("SP_00122_S_Executives")
            astrNme.Add("SalExe")


            dsexec = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)

            If Not dsexec Is Nothing Then
                If dsexec.Tables("SalExe").Rows.Count > 0 Then
                    Return dsexec.Tables("SalExe").Rows(0)("Name")
                Else
                    Return ""
                End If
            Else
                Return ""
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Function

    Sub sb_FocusCbo(ByVal StrctrlNm As String)
        Try
            Dim txt_Ctrl As DropDownList = CType(Me.cboTax, DropDownList)
            Dim scr As ScriptManager = CType(Me.ScriptManager1, ScriptManager)
            scr.SetFocus(txt_Ctrl)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Public Sub sb_Calculation()
        Try

            Dim dttot As New DataTable()
            Dim drtot As DataRow
            Dim Description As New DataColumn("Description")
            Dim Amount As New DataColumn("Amount")

            dttot.Columns.Add(Description)
            dttot.Columns.Add(Amount)

            drtot = dttot.NewRow
            drtot("Description") = "Total Amount"
            drtot("Amount") = "0.00"
            dttot.Rows.Add(drtot)

            drtot = dttot.NewRow
            drtot("Description") = "Total Tax Amount"
            drtot("Amount") = "0.00"
            dttot.Rows.Add(drtot)

            drtot = dttot.NewRow
            drtot("Description") = "Total Other Amount"
            drtot("Amount") = "0.00"
            dttot.Rows.Add(drtot)

            If cboBillAgainst.SelectedValue = "4" Or cboBillAgainst.SelectedValue = "1" Or cboBillAgainst.SelectedValue = "5" Then
                drtot = dttot.NewRow
                drtot("Description") = "Total Labour Charges"
                drtot("Amount") = "0.00"
                dttot.Rows.Add(drtot)

                If hidservicetaxyesno.Value = "yes" Then
                    drtot = dttot.NewRow
                    drtot("Description") = "Total Service Tax Amount"
                    drtot("Amount") = "0.00"
                    dttot.Rows.Add(drtot)
                    drtot = dttot.NewRow
                    drtot("Description") = "Total SwachhBCess Tax Amount"
                    drtot("Amount") = "0.00"
                    dttot.Rows.Add(drtot)
                    drtot = dttot.NewRow
                    drtot("Description") = "Total KrishiKCess Tax Amount"
                    drtot("Amount") = "0.00"
                    dttot.Rows.Add(drtot)
                End If
            End If

            drtot = dttot.NewRow
            drtot("Description") = "Sub Total Amount"
            drtot("Amount") = "0.00"
            dttot.Rows.Add(drtot)
            Dim tot As Decimal = "0.00"
            drtot = dttot.NewRow
            drtot("Description") = "Round Off"
            drtot("Amount") = "0.00"
            dttot.Rows.Add(drtot)

            drtot = dttot.NewRow
            drtot("Description") = "Grand Total Amount"
            drtot("Amount") = "0.00"
            dttot.Rows.Add(drtot)
            dttot.AcceptChanges()
            gvtotal.DataSource = dttot
            gvtotal.DataBind()
            pnlGridTotal.Update()

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Sub sb_AgainstProformaInv(ByVal sender As Object, ByVal e As EventArgs) Handles hidAgainsPInvNo.ValueChanged
        Dim strData As String
        Dim dsPInvDet As New DataSet

        strData = dbac.fn_concat("ProformaInvoiceID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidProformaInvoiceID.Value, 1)
        strData &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Session("FinYear"), 0)
        dsPInvDet = dbac.fn_sp_DataSetTblNm("USP_10102_S_PInvDet", strData, "PInvDet")
        ''----FOR SESSION HANDLING- 'Sabari-5-july-24
        If Not dsPInvDet Is Nothing Then
            If dsPInvDet.Tables.Count > 0 Then
                If dsPInvDet.Tables("PInvDet2").Rows.Count > 0 Then
                    Session("DT_OthCharge" + "_" + hidGID.Value) = dsPInvDet.Tables("PInvDet2")
                End If

                If dsPInvDet.Tables("PInvDet").Rows.Count > 0 Then
                    Session("SessSI" + "_" + hidGID.Value) = dsPInvDet.Tables("PInvDet")
                End If
                If dsPInvDet.Tables("PInvDet1").Rows.Count > 0 Then
                    Session("InvLabChg" + "_" + hidGID.Value) = dsPInvDet.Tables("PInvDet1")
                End If
            End If
        End If
        Me.THIRDLEVEL.gridFill()
        Me.FOURTHLEVEL.gridFill()
        Me.FIFTHLEVEL.gridFill()

        FIFTHLEVEL.loadDropdown()
    End Sub


    Protected Sub sb_SerialNo(ByVal sender As Object, ByVal e As EventArgs) Handles HidSerialNo.ValueChanged
        Try

            chkShowAllBatch.Checked = False
            pnlShowAllItems.Style.Add("display", "none")

            ''If HidSerialType.Value = 3 Then
            ''    If hidShowAllItems.Value = "1" Then
            ''        chkShowAllBatch.Checked = False
            ''        pnlShowAllItems.Style.Add("display", "table-cell")
            ''    End If
            ''End If
            IDSerialNoGrid.sb_SerialNo()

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
                'umai 19-jan-2015
                'pnlSerialNo.Style.Add("display", "none")
                upnlSerialNo.Update()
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
    Protected Sub Page_LoadComplete(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.LoadComplete
        Try

            ''Dim dtItem As New DataTable
            ''Dim dtSummary As New DataTable
            ''Dim dtSerialNo As New DataTable
            ''dtItem = CType(Session("SessSI"), DataTable)
            ' '' ''Session("serialInvSummDelFlag") = Nothing

            ''If Not dtItem Is Nothing Then
            ''    Dim drSno() As DataRow
            ''    drSno = dbac.fn_UpdateDetail_Dt_X(dtItem)

            ''    If drSno.Length <= 0 Then
            ''        dtSummary = CType(Session("DT_InvoiceSNoSummary"), DataTable)
            ''        If Not dtSummary Is Nothing Then
            ''            dtSummary.Rows.Clear()
            ''            dtSummary.AcceptChanges()
            ''        End If
            ''        Session("DT_InvoiceSNoSummary") = dtSummary
            ''        Session("serialInvSummDelFlag") = Nothing
            ''        Session("DT_InvoiceSerialNoID") = Nothing
            ''        upnlSerialNo.Update()
            ''    End If
            ''Else
            ''    dtSummary = CType(Session("DT_InvoiceSNoSummary"), DataTable)
            ''    If Not dtSummary Is Nothing Then
            ''        dtSummary.Rows.Clear()
            ''        dtSummary.AcceptChanges()
            ''    End If
            ''    Session("DT_InvoiceSNoSummary") = dtSummary
            ''    Session("serialInvSummDelFlag") = Nothing
            ''    Session("DT_InvoiceSerialNoID") = Nothing
            ''    upnlSerialNo.Update()
            ''End If

        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub sb_SerialNoSessClear(ByVal sender As Object, ByVal e As EventArgs) Handles hidSerialSessClear.ValueChanged
        Dim dts As New DataTable

        ''----FOR SESSION HANDLING- 'Sabari-5-july-24
        If Not (HttpContext.Current.Session("DT_InvoiceSerialNo" + "_" + hidGID.Value) Is Nothing) Then
            dts = CType(HttpContext.Current.Session("DT_InvoiceSerialNo" + "_" + hidGID.Value), DataTable)
            dts.Rows.Clear()
            dts.AcceptChanges()
            HttpContext.Current.Session("DT_InvoiceSerialNo" + "_" + hidGID.Value) = dts
        End If
        grdSerialNo.DataSource = dts
        grdSerialNo.DataBind()
        pnlSerialNo.Style.Add("display", "none")
        upnlSerialNo.Update()
    End Sub

    Protected Sub sb_hidpageUnload(ByVal sender As Object, ByVal e As EventArgs) Handles hidpageUnload.ValueChanged

        ''----FOR SESSION HANDLING- 'Sabari-5-july-24
        If Not (Session("DT_InvoiceSerialNo" + "_" + hidGID.Value) Is Nothing) Then
            Dim dtSno As DataTable
            dtSno = CType(Session("DT_InvoiceSerialNo" + "_" + hidGID.Value), DataTable)
            dtSno.Rows.Clear()
            dtSno.AcceptChanges()
            Session("DT_InvoiceSerialNo" + "_" + hidGID.Value) = dtSno
        End If

        If Not (Session("DT_InvoiceSNoSummary" + "_" + hidGID.Value) Is Nothing) Then
            Dim dtSnoSummary As DataTable
            dtSnoSummary = CType(Session("DT_InvoiceSNoSummary" + "_" + hidGID.Value), DataTable)
            dtSnoSummary.Rows.Clear()
            dtSnoSummary.AcceptChanges()
            Session("DT_InvoiceSNoSummary" + "_" + hidGID.Value) = dtSnoSummary
        End If

        Session("serialInvSummDelFlag" + "_" + hidGID.Value) = Nothing
        Session("DT_InvoiceSerialNoID" + "_" + hidGID.Value) = Nothing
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
            Dim txtPacking As TextBox = CType(headerRow.FindControl("txt_PKG"), TextBox)
            ScriptManager1.SetFocus(txtPacking)

            HttpContext.Current.Session("serialInvSummDelFlag" + "_" + hidGID.Value) = Nothing ''----FOR SESSION HANDLING- 'Sabari-5-july-24
        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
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
            Dim txtSONo As Usr_Ctrl_SearchListVer2
            Dim txt_Item As Usr_Ctrl_SearchListVer2
            Dim ddSOItems As Usr_Ctrl_SearchListVer2
            txtPartnumber = CType(headerRow.FindControl("DDL_PartNumber"), Usr_Ctrl_SearchListVer2)
            txt_Item = CType(headerRow.FindControl("txt_Item"), Usr_Ctrl_SearchListVer2)
            txtSONo = CType(headerRow.FindControl("DDL_NO"), Usr_Ctrl_SearchListVer2)
            ddSOItems = CType(headerRow.FindControl("DDL_PN"), Usr_Ctrl_SearchListVer2)

            txtPartnumber.UsrCtrlText = txtPartnumber.UsrCtrlText
            txtPartnumber.UsrCtrlValue = txtPartnumber.UsrCtrlValue
            txtPartnumber.UsrCtrlEnabled = False
            txtPartnumber.UsrCtrl_AcceptChanges()

            txt_Item.UsrCtrlText = txt_Item.UsrCtrlText
            txt_Item.UsrCtrlValue = txt_Item.UsrCtrlValue
            txt_Item.UsrCtrlEnabled = False
            txt_Item.UsrCtrl_AcceptChanges()

            txtSONo.UsrCtrlText = txtSONo.UsrCtrlText
            txtSONo.UsrCtrlValue = txtSONo.UsrCtrlValue
            txtSONo.UsrCtrlEnabled = False
            txtSONo.UsrCtrl_AcceptChanges()

            ddSOItems.UsrCtrlText = ddSOItems.UsrCtrlText
            ddSOItems.UsrCtrlValue = ddSOItems.UsrCtrlValue
            ddSOItems.UsrCtrlEnabled = False
            ddSOItems.UsrCtrl_AcceptChanges()

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub hidOtherChargeTax_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidOtherChargeTax.ValueChanged
        Try
            FIFTHLEVEL.loadtaxdropdown()
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub hidAgainstNo_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidAgainstNo.ValueChanged
        Dim inti As Integer
        Dim strInwID As Integer
        Dim ds As System.Data.DataSet, strparam As String
        Dim dtAutoFill As DataTable
        dtAutoFill = CType(HttpContext.Current.Session("SessSI" + "_" + hidGID.Value), DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24

        Try

            strparam = dbac.fn_concat("ID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, cboNo.SelectedValue, 1)
            strparam &= dbac.fn_concat("CurrentSaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidpb.Value, 1)
            strparam &= dbac.fn_concat("Form17", DBAccess.DBAccess.EnumDbtype.DbTypeBoolean, chkForm17.Checked, 1)
            strparam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidcustomerid.Value, 1)
            strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
            strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
            strparam &= dbac.fn_concat("Against", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboBillAgainst.SelectedValue, 0)

            ds = dbac.fn_sp_DataSet("sp_20362_S_ItemsDets", strparam)

            Dim drRemoveICur_AMD() As DataRow = dtAutoFill.Select("ICURRENT_AMD='X'")
            If drRemoveICur_AMD.Length > 0 Then
                dtAutoFill.Rows.Remove(drRemoveICur_AMD(0))
            End If
            dtAutoFill.AcceptChanges()

            Dim dr() As DataRow
            Dim drSalesOrder() As DataRow

            If Not ds Is Nothing Then
                If ds.Tables(0).Rows.Count > 0 Then
                    For inti = 0 To ds.Tables(0).Rows.Count - 1

                        If cboBillAgainst.SelectedValue = 2 Then
                            drSalesOrder = dtAutoFill.Select("ID=" & ds.Tables(0).Rows(inti)("ID"))
                            If drSalesOrder.Length >= 1 Then
                            Else
                                If (txtReference.Text <> "") Then
                                    If Not IsDBNull(ds.Tables(0).Rows(inti)("Reference")) Then
                                        txtReference.Text = txtReference.Text & "," & ds.Tables(0).Rows(inti)("Reference")
                                    End If
                                Else
                                    If Not IsDBNull(ds.Tables(0).Rows(inti)("Reference")) Then
                                        txtReference.Text = ds.Tables(0).Rows(inti)("Reference")
                                    End If
                                End If
                                UpnlRef.Update()
                                'If Not IsDBNull(ds.Tables(0).Rows(inti)("DeliveryAddress")) Then
                                '    txtDeliveryAddress.Text = ds.Tables(0).Rows(inti)("DeliveryAddress")
                                'End If
                                'uplDeladdress.Update()
                                'If Not IsDBNull(ds.Tables(0).Rows(inti)("ExecutiveID")) Then

                                '    ExecutiveSearch.UsrCtrlValue = ds.Tables(0).Rows(inti)("ExecutiveID")
                                '    ExecutiveSearch.UsrCtrl_AcceptChanges()
                                '    btnSalesNew.Text = "View"
                                'Else
                                '    btnSalesNew.Text = "New"
                                'End If

                                'If Not IsDBNull(ds.Tables(0).Rows(inti)("Executive")) Then
                                '    ExecutiveSearch.UsrCtrlText = ds.Tables(0).Rows(inti)("Executive")
                                '    ExecutiveSearch.UsrCtrl_AcceptChanges()
                                'End If
                                'uplExecutive.Update()
                            End If
                        End If

                        dr = dtAutoFill.Select("ItemId=" & ds.Tables(0).Rows(inti)("ItemID") & " AND Item_DetailId_Id=" & ds.Tables(0).Rows(inti)("Item_DetailId_Id"))
                        'If cboBillAgainst.SelectedValue = 2 Then
                        If (dr.Length >= 1) Then
                        Else
                            Dim drFill As DataRow = dtAutoFill.NewRow()
                            drFill("No") = ds.Tables(0).Rows(inti)("No")
                            drFill("ID") = ds.Tables(0).Rows(inti)("ID")
                            drFill("Item_DetailId") = ds.Tables(0).Rows(inti)("Item_DetailId")
                            drFill("Item_DetailId_id") = ds.Tables(0).Rows(inti)("Item_DetailId_Id")
                            drFill("PartNumber") = ds.Tables(0).Rows(inti)("PartNumber")
                            drFill("ItemId") = ds.Tables(0).Rows(inti)("ItemID")
                            drFill("ItemName") = ds.Tables(0).Rows(inti)("ItemName")
                            drFill("ItemDescription") = ds.Tables(0).Rows(inti)("ItemDescription")
                            drFill("TaxID") = ds.Tables(0).Rows(inti)("TaxID")
                            drFill("InvDetailId") = ds.Tables(0).Rows(inti)("InvDetailId")
                            drFill("FixedRate") = ds.Tables(0).Rows(inti)("FixedRate")
                            drFill("Rate") = ds.Tables(0).Rows(inti)("Rate")
                            drFill("IDisPer") = ds.Tables(0).Rows(inti)("IDisPer")
                            drFill("CDisPer") = ds.Tables(0).Rows(inti)("CDisPer")
                            drFill("SaleRate") = ds.Tables(0).Rows(inti)("SaleRate")
                            drFill("Qty") = ds.Tables(0).Rows(inti)("Qty")
                            drFill("UOM") = ds.Tables(0).Rows(inti)("UOM")
                            drFill("UOMId") = ds.Tables(0).Rows(inti)("UOMId")
                            drFill("Amount") = ds.Tables(0).Rows(inti)("Amount")
                            drFill("UOMScale") = ds.Tables(0).Rows(inti)("UOMScale")
                            drFill("TaxPercent") = ds.Tables(0).Rows(inti)("TaxPercent")
                            drFill("AllowDeletion") = ds.Tables(0).Rows(inti)("AllowDeletion")
                            drFill("RateType") = ds.Tables(0).Rows(inti)("RateType")
                            drFill("PKG") = ds.Tables(0).Rows(inti)("PKG")
                            drFill("SerialNoType") = ds.Tables(0).Rows(inti)("SerialNoType")
                            drFill("SerialNoName") = ds.Tables(0).Rows(inti)("SerialNoName")
                            drFill("isService") = ds.Tables(0).Rows(inti)("isService")
                            drFill("CommodityID") = ds.Tables(0).Rows(inti)("CommodityID")
                            drFill("Commoditycode") = ds.Tables(0).Rows(inti)("Commoditycode")
                            drFill("ICURRENT_AMD") = ds.Tables(0).Rows(inti)("ICURRENT_AMD")
                            dtAutoFill.Rows.Add(drFill)
                            dtAutoFill.AcceptChanges()
                        End If

                        'Else
                        '    If (dr.Length >= 1) Then
                        '    Else
                        '        Dim drFill As DataRow = dtAutoFill.NewRow()
                        '        drFill("No") = ds.Tables(0).Rows(inti)("No")
                        '        drFill("ID") = ds.Tables(0).Rows(inti)("ID")
                        '        drFill("Item_DetailId") = ds.Tables(0).Rows(inti)("Item_DetailId")
                        '        drFill("Item_DetailId_id") = ds.Tables(0).Rows(inti)("Item_DetailId_Id")
                        '        drFill("PartNumber") = ds.Tables(0).Rows(inti)("PartNumber")
                        '        drFill("ItemId") = ds.Tables(0).Rows(inti)("ItemID")
                        '        drFill("ItemName") = ds.Tables(0).Rows(inti)("ItemName")
                        '        drFill("ItemDescription") = ds.Tables(0).Rows(inti)("ItemDescription")
                        '        drFill("TaxID") = ds.Tables(0).Rows(inti)("TaxID")
                        '        drFill("InvDetailId") = ds.Tables(0).Rows(inti)("InvDetailId")
                        '        drFill("FixedRate") = ds.Tables(0).Rows(inti)("FixedRate")
                        '        drFill("Rate") = ds.Tables(0).Rows(inti)("Rate")
                        '        'If ds.Tables(0).Rows(inti)("Rate") = 1 Then
                        '        '    drFill("IDisPer") = 0
                        '        '    drFill("CDisPer") = 0
                        '        '    drFill("SaleRate") = ds.Tables(0).Rows(inti)("Rate")
                        '        'Else
                        '        drFill("IDisPer") = ds.Tables(0).Rows(inti)("IDisPer")
                        '        drFill("CDisPer") = ds.Tables(0).Rows(inti)("CDisPer")
                        '        drFill("SaleRate") = ds.Tables(0).Rows(inti)("SaleRate")
                        '        'End If

                        '        drFill("Qty") = ds.Tables(0).Rows(inti)("Qty")
                        '        drFill("UOM") = ds.Tables(0).Rows(inti)("UOM")
                        '        drFill("UOMId") = ds.Tables(0).Rows(inti)("UOMId")
                        '        drFill("Amount") = ds.Tables(0).Rows(inti)("Amount")
                        '        drFill("UOMScale") = ds.Tables(0).Rows(inti)("UOMScale")
                        '        drFill("TaxPercent") = ds.Tables(0).Rows(inti)("TaxPercent")
                        '        drFill("AllowDeletion") = ds.Tables(0).Rows(inti)("AllowDeletion")
                        '        drFill("RateType") = ds.Tables(0).Rows(inti)("RateType")
                        '        drFill("PKG") = ds.Tables(0).Rows(inti)("PKG")
                        '        drFill("SerialNoType") = ds.Tables(0).Rows(inti)("SerialNoType")
                        '        drFill("SerialNoName") = ds.Tables(0).Rows(inti)("SerialNoName")
                        '        drFill("isService") = ds.Tables(0).Rows(inti)("isService")
                        '        drFill("ICURRENT_AMD") = ds.Tables(0).Rows(inti)("ICURRENT_AMD")
                        '        dtAutoFill.Rows.Add(drFill)
                        '        dtAutoFill.AcceptChanges()
                        '    End If
                        'End If

                    Next
                End If
            End If

            Session("SessPR" + "_" + hidGID.Value) = dtAutoFill ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            Me.THIRDLEVEL.gridFill()

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Protected Sub SalesOrderno()
        Dim strparam As String = ""
        Dim dsNo As New DataSet
        If cboBillAgainst.SelectedValue = "2" Then
            strparam = dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtDate.Text, 1)
            strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
            strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
            strparam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidcustomerid.Value, 1)
            strparam &= dbac.fn_concat("CurrentSaleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidpb.Value, 0)
            dsNo = dbac.fn_sp_DataSetTblNm("sp_20360_S_SalesOrderNo", strparam, "SalesOrderNo")
            dbac.sb_SelectInAssign(cboNo, "Sno", "SaleOrderID", dsNo.Tables("SalesOrderNo"))
            cboNo.Style.Add("display", "table-cell")
            lblNo.Style.Add("display", "table-cell")
        ElseIf cboBillAgainst.SelectedValue = "3" Then
            strparam = dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtDate.Text, 1)
            strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
            strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
            strparam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidcustomerid.Value, 1)
            strparam &= dbac.fn_concat("CurrentSaleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidpb.Value, 0)
            dsNo = dbac.fn_sp_DataSetTblNm("sp_20361_S_DCSalesNo", strparam, "DcSalesNo")
            dbac.sb_SelectInAssign(cboNo, "Dcno", "DCSaleID", dsNo.Tables("DcSalesNo"))
            cboNo.Style.Add("display", "table-cell")
            lblNo.Style.Add("display", "table-cell")
        Else
            cboNo.Style.Add("display", "none")
            lblNo.Style.Add("display", "none")
        End If
        upnlNo.Update()
        upnllblNo.Update()
    End Sub
    Private Function RepNull(ByVal DtField As Object)
        Try
            If IsDBNull(DtField) Then
                DtField = ""
                Return DtField
            Else
                Return DtField
            End If

        Catch ex As Exception
            Return DtField = 0
        End Try
    End Function
    Protected Sub hid_GSTBillType_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hid_GSTBillType.ValueChanged
        Try
            ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            If cboGSTBillType.SelectedValue <> 1 Then
                If Not Session("InvTax" + "_" + hidGID.Value) Is Nothing Then
                    dt = CType(Session("InvTax" + "_" + hidGID.Value), System.Data.DataTable)
                    'dt.Rows.Clear()
                    'dt.AcceptChanges()
                    'Session("InvTax") = dt
                    For inti As Integer = 0 To dt.Rows.Count - 1
                        dt.Rows(inti)("ICURRENT_AMD") = "D"
                    Next
                    dt.AcceptChanges()
                End If
                If dt.Rows.Count > 0 Then
                    Dim DVTax As DataView
                    DVTax = dt.DefaultView
                    DVTax.RowFilter = "ICURRENT_AMD='I' OR ICURRENT_AMD='U'"

                    gvtax.DataSource = DVTax
                    gvtax.DataBind()
                    pnlTax.Update()
                End If
            End If

            THIRDLEVEL.gridFill()
            FIFTHLEVEL.gridFill()

        Catch ex As Exception

        End Try
    End Sub
    Protected Sub hidPostBack_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidPostBack.ValueChanged
        Try
            pnlCollectionPlan.Style.Add("display", "table-cell")

            If hidChkPlan.Value = 1 Then
                rbtCollectionPlan.Checked = True
                PnlGrid.Style.Add("display", "table-cell")
                PnlCollectionIncharge.Style.Add("display", "table-cell")
                pnlGrandTotamt.Style.Add("display", "table-cell")

                If hidApproved.Value = 0 Then
                    pnlauthorized.Style.Add("display", "none")

                    If gv_collection.VisibleRowCount > 0 And chkIsApproved.Checked = True Then
                        pnlauthorized.Style.Add("display", "table-cell")
                        If hidApproved.Value = 1 Then
                            usrctrlApprovedUser.UsrCtrlEnabled = True
                            usrctrlApprovedUser.UsrCtrl_AcceptChanges()
                            rbtNoPlan.Enabled = True
                            txtApprovaldate.ClientEnabled = True
                            usrctrlCollectionIncharge.UsrCtrlEnabled = True
                            usrctrlCollectionIncharge.UsrCtrl_AcceptChanges()
                        Else
                            usrctrlApprovedUser.UsrCtrlEnabled = False
                            usrctrlApprovedUser.UsrCtrl_AcceptChanges()
                            usrctrlCollectionIncharge.UsrCtrlEnabled = False
                            usrctrlCollectionIncharge.UsrCtrl_AcceptChanges()
                            chkIsApproved.Enabled = False
                            txtApprovaldate.ClientEnabled = False
                            rbtNoPlan.Enabled = False
                            gv_collection.Enabled = False
                            usrctrlApprovedUser.UsrCtrlText = hidApprovedName.Value
                            usrctrlApprovedUser.UsrCtrlValue = hidApprovedID.Value
                            usrctrlApprovedUser.UsrCtrl_AcceptChanges()
                        End If
                    End If
                End If

                If hidApproved.Value = 1 Then
                    pnlauthorized.Style.Add("display", "table-cell")
                    usrctrlApprovedUser.UsrCtrlText = hidApprovedName.Value
                    usrctrlApprovedUser.UsrCtrlValue = hidApprovedID.Value
                    usrctrlApprovedUser.UsrCtrl_AcceptChanges()
                    txtApprovaldate.Text = hidAppdate.Value

                    If gv_collection.VisibleRowCount > 0 And chkIsApproved.Checked = True Then
                        If hidApproved.Value = 1 Then
                            usrctrlApprovedUser.UsrCtrlEnabled = True
                            usrctrlApprovedUser.UsrCtrl_AcceptChanges()
                            rbtNoPlan.Enabled = True
                            usrctrlCollectionIncharge.UsrCtrlEnabled = True
                            usrctrlCollectionIncharge.UsrCtrl_AcceptChanges()
                        Else
                            usrctrlApprovedUser.UsrCtrlEnabled = False
                            usrctrlApprovedUser.UsrCtrl_AcceptChanges()
                            usrctrlCollectionIncharge.UsrCtrlEnabled = False
                            usrctrlCollectionIncharge.UsrCtrl_AcceptChanges()
                            chkIsApproved.Enabled = False
                            rbtNoPlan.Enabled = False
                            gv_collection.Enabled = False
                        End If
                    End If

                    If chkIsApproved.Checked = True Then
                        txtApprovaldate.ClientEnabled = True
                        'txtApprovaldate.SetClientSideEventHandler("disabled", True)
                    Else
                        txtApprovaldate.ClientEnabled = False
                        'txtApprovaldate.SetClientSideEventHandler("disabled", False)
                    End If

                    If hidUserRole.Value = 1 And chkIsApproved.Checked = True Then
                        usrctrlApprovedUser.UsrCtrlEnabled = True
                        usrctrlApprovedUser.UsrCtrl_AcceptChanges()
                    Else
                        usrctrlApprovedUser.UsrCtrlEnabled = False
                        usrctrlApprovedUser.UsrCtrl_AcceptChanges()
                    End If

                Else
                    'pnlauthorized.Style.Add("display", "none")
                    'usrctrlApprovedUser.UsrCtrlText = ""
                    'usrctrlApprovedUser.UsrCtrlValue = ""
                    'usrctrlApprovedUser.UsrCtrl_AcceptChanges()
                End If
                usrctrlCollectionIncharge.UsrCtrlText = hidCollectionIncharge.Value
                usrctrlCollectionIncharge.UsrCtrlValue = hidCollectionInchargeID.Value
                usrctrlCollectionIncharge.UsrCtrl_AcceptChanges()
            Else

                If hidApproved.Value = "1" Then
                    'rbtNoPlan.Checked = True
                    rbtCollectionPlan.Checked = True
                    PnlGrid.Style.Add("display", "table-cell")
                    PnlCollectionIncharge.Style.Add("display", "table-cell")
                    pnlGrandTotamt.Style.Add("display", "table-cell")
                    pnlauthorized.Style.Add("display", "table-cell")
                    hidChkPlan.Value = 1
                Else

                    If Not rbtNoPlan.Checked = True Or rbtCollectionPlan.Checked = True Then
                        'rbtNoPlan.Checked = True
                        rbtCollectionPlan.Checked = True
                        PnlGrid.Style.Add("display", "table-cell")
                        PnlCollectionIncharge.Style.Add("display", "table-cell")
                        pnlGrandTotamt.Style.Add("display", "table-cell")
                        pnlauthorized.Style.Add("display", "none")
                        hidChkPlan.Value = 1

                        usrctrlApprovedUser.UsrCtrlEnabled = False
                        usrctrlApprovedUser.UsrCtrl_AcceptChanges()
                        usrctrlCollectionIncharge.UsrCtrlEnabled = True
                        usrctrlCollectionIncharge.UsrCtrl_AcceptChanges()
                        chkIsApproved.Enabled = False
                        txtApprovaldate.ClientEnabled = False

                    End If
                End If

            End If
            pnlHidden.Update()
            upnlCollectionPlan.Update()
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Protected Sub hidFillGrid_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidColseGrid.ValueChanged
        Try

            hidErrmsg.Value = hidStrErrmsg.Value

            pnlCollectionPlan.Style.Add("display", "none")
            upnlCollectionPlan.Update()
            pnlHidden.Update()
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub gv_collection_AfterPerformCallback(ByVal sender As Object, ByVal e As ASPxGridViewAfterPerformCallbackEventArgs) Handles gv_collection.AfterPerformCallback
        Dim grid As ASPxGridView = CType(sender, ASPxGridView)
        If Not grid.JSProperties.ContainsKey("cpIsEditing") Then grid.JSProperties.Add("cpIsEditing", Nothing)
        grid.JSProperties("cpIsEditing") = grid.IsEditing

        gv_collection.DataSource = Session("dtCollectionPlan" + "_" + hidGID.Value) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
        gv_collection.DataBind()
        gv_collection.JSProperties("cpSummary") = gv_collection.GetTotalSummaryValue(gv_collection.TotalSummary("CollectionPercent"))
        gv_collection.JSProperties("cpAmountSummary") = gv_collection.GetTotalSummaryValue(gv_collection.TotalSummary("Amount"))
    End Sub

    Protected Sub gv_collection_HtmlDataCellPrepared(ByVal sender As Object, ByVal e As ASPxGridViewTableDataCellEventArgs) Handles gv_collection.HtmlDataCellPrepared

    End Sub

    Protected Sub gv_collection_RowDeleting(ByVal sender As Object, ByVal e As DevExpress.Web.Data.ASPxDataDeletingEventArgs) Handles gv_collection.RowDeleting
        Try
            Dim delstr As String = ""
            ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            Dim del As String = e.Keys("SaleCollectionPlanID")
            dtCollectionPlan = Session("dtCollectionPlan" + "_" + hidGID.Value)

            Dim drd() As DataRow
            drd = dtCollectionPlan.Select("SaleCollectionPlanID =" & del)
            If Not Session("DelCollectionPlantable" + "_" + hidGID.Value) Is Nothing Then
                delstr = Session("DelCollectionPlantable" + "_" + hidGID.Value) & ","
            End If

            For intK As Integer = 0 To drd.Length - 1
                delstr = delstr + drd(intK)("SaleCollectionPlanID").ToString & ","
            Next
            delstr = delstr.TrimEnd(",")
            Session("DelCollectionPlantable" + "_" + hidGID.Value) = delstr
            dtCollectionPlan.Rows.Remove(drd(0))
            gv_collection.CancelEdit()
            e.Cancel = True
            dtCollectionPlan.AcceptChanges()
            gv_collection.DataSource = dtCollectionPlan
            gv_collection.DataBind()
            Session("dtCollectionPlan" + "_" + hidGID.Value) = dtCollectionPlan
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub hidokGrid_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidokGrid.ValueChanged

        Try
            ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            dtCollectionPlan = Session("dtCollectionPlan" + "_" + hidGID.Value)

            If Not dtCollectionPlan Is Nothing Then
                If dtCollectionPlan.Rows.Count > 0 Then

                    For i = 0 To dtCollectionPlan.Rows.Count - 1

                        Dim delstr As String = ""
                        Dim del As String = ""
                        del = dtCollectionPlan.Rows(i)("SaleCollectionPlanID")
                        Dim drd() As DataRow
                        drd = dtCollectionPlan.Select("SaleCollectionPlanID =" & del)
                        If Not Session("DelCollectionPlantable" + "_" + hidGID.Value) Is Nothing Then
                            delstr = Session("DelCollectionPlantable" + "_" + hidGID.Value) & ","
                        End If
                        For intK As Integer = 0 To drd.Length - 1
                            delstr = delstr + drd(intK)("SaleCollectionPlanID").ToString & ","
                        Next
                        delstr = delstr.TrimEnd(",")
                        Session("DelCollectionPlantable" + "_" + hidGID.Value) = delstr
                        dtCollectionPlan.Rows(i).Delete()

                    Next

                    gv_collection.CancelEdit()
                    'e.Cancel = True
                    dtCollectionPlan.AcceptChanges()
                    gv_collection.DataSource = dtCollectionPlan
                    gv_collection.DataBind()
                    Session("dtCollectionPlan" + "_" + hidGID.Value) = dtCollectionPlan
                    UpnlgvCollection.Update()

                End If
            End If

            PnlGrid.Style.Add("display", "none")
            PnlCollectionIncharge.Style.Add("display", "none")
            pnlGrandTotamt.Style.Add("display", "none")
            pnlauthorized.Style.Add("display", "none")

            hidCollectionIncharge.Value = ""
            hidCollectionInchargeID.Value = ""

            usrctrlCollectionIncharge.UsrCtrlText = hidCollectionIncharge.Value
            usrctrlCollectionIncharge.UsrCtrlValue = hidCollectionInchargeID.Value
            usrctrlCollectionIncharge.UsrCtrl_AcceptChanges()

            hidApprovedID.Value = ""
            hidApprovedName.Value = ""
            hidAppdate.Value = ""

            usrctrlApprovedUser.UsrCtrlText = hidApprovedName.Value
            usrctrlApprovedUser.UsrCtrlValue = hidApprovedID.Value
            usrctrlApprovedUser.UsrCtrl_AcceptChanges()

            chkIsApproved.Checked = False
            txtApprovaldate.Text = ""

            pnlHidden.Update()
            upnlCollectionPlan.Update()


        Catch ex As Exception

        End Try

    End Sub
    Protected Sub gv_collection_RowInserting(ByVal sender As Object, ByVal e As DevExpress.Web.Data.ASPxDataInsertingEventArgs) Handles gv_collection.RowInserting
        Try

            dtCollectionPlan = Session("dtCollectionPlan" + "_" + hidGID.Value) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            Dim dr As DataRow

            'Dim usrctrlCollectionPlan As Usr_Ctrl_SearchListVer2 = TryCast(gv_collection.FindEditFormTemplateControl("usrctrlCollectionPlan"), Usr_Ctrl_SearchListVer2)
            Dim cboCollectionPlan As ASPxComboBox = TryCast(gv_collection.FindEditFormTemplateControl("cboCollectionPlan"), ASPxComboBox)
            Dim cbotype As ASPxComboBox = TryCast(gv_collection.FindEditFormTemplateControl("cbotype"), ASPxComboBox)
            Dim txtDueDate As ASPxDateEdit = TryCast(gv_collection.FindEditFormTemplateControl("txtDueDate"), ASPxDateEdit)
            Dim txtCollectionPer As ASPxTextBox = TryCast(gv_collection.FindEditFormTemplateControl("txtCollectionPer"), ASPxTextBox)
            Dim txtAmount As ASPxTextBox = TryCast(gv_collection.FindEditFormTemplateControl("txtAmount"), ASPxTextBox)

            dr = dtCollectionPlan.NewRow
            If gv_collection.VisibleRowCount = 0 Then
                dr("SaleCollectionPlanID") = 1
            Else
                dr("SaleCollectionPlanID") = gv_collection.GetRowValues((gv_collection.VisibleRowCount - 1), "SaleCollectionPlanID").ToString + 1
            End If
            dr("CollectionPlanID") = hidCollectionPlanID.Value
            dr("CollectionPlanName") = hidCollectionPlan.Value
            dr("CollectionType") = cbotype.SelectedItem.Value
            dr("Type") = cbotype.SelectedItem.Text
            dr("DueDate") = txtDueDate.Text
            dr("CollectionPercent") = txtCollectionPer.Text
            dr("Amount") = txtAmount.Text
            'dr("CollectionInchargeID") = hidCollectionInchargeID.Value
            'dr("CollectionIncharge") = hidCollectionIncharge.Value
            dr("Mode") = "I"

            'If dtCollectionPlan.Rows.Count > 0 Then

            '    For i = 0 To dtCollectionPlan.Rows.Count - 1

            '        Dim delstr As String = ""
            '        Dim CollectionPlanID As String = ""
            '        Dim CollectionType As String = ""
            '        Dim SaleID As String = ""

            '        CollectionPlanId = dtCollectionPlan.Rows(i)("CollectionPlanID")
            '        CollectionType = dtCollectionPlan.Rows(i)("CollectionType")

            '        If dr("CollectionPlanID") = CollectionPlanID And dr("CollectionType") = CollectionType Then
            '            hidStrErrmsg.Value = 1
            '            pnlHidden.Update()
            '        End If
            '    Next
            'End If

            If gv_collection.IsEditing Then
                gv_collection.CancelEdit()
            End If
            gv_collection.CancelEdit()
            e.Cancel = True
            dtCollectionPlan.Rows.Add(dr)
            gv_collection.DataSource = dtCollectionPlan
            gv_collection.DataBind()
            Session("dtCollectionPlan" + "_" + hidGID.Value) = dtCollectionPlan ''----FOR SESSION HANDLING- 'Sabari-5-july-24

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub gv_collection_RowUpdating(ByVal sender As Object, ByVal e As DevExpress.Web.Data.ASPxDataUpdatingEventArgs) Handles gv_collection.RowUpdating
        Try

            dtCollectionPlan = Session("dtCollectionPlan" + "_" + hidGID.Value) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            Dim str As String = e.Keys("SaleCollectionPlanID")
            Dim dru() As DataRow

            Dim cboCollectionPlan As ASPxComboBox = TryCast(gv_collection.FindEditFormTemplateControl("cboCollectionPlan"), ASPxComboBox)
            Dim cbotype As ASPxComboBox = TryCast(gv_collection.FindEditFormTemplateControl("cbotype"), ASPxComboBox)
            Dim txtDueDate As ASPxDateEdit = TryCast(gv_collection.FindEditFormTemplateControl("txtDueDate"), ASPxDateEdit)
            Dim txtCollectionPer As ASPxTextBox = TryCast(gv_collection.FindEditFormTemplateControl("txtCollectionPer"), ASPxTextBox)
            Dim txtAmount As ASPxTextBox = TryCast(gv_collection.FindEditFormTemplateControl("txtAmount"), ASPxTextBox)

            dru = dtCollectionPlan.Select("SaleCollectionPlanID = " & str)
            For IntJ As Integer = 0 To dru.Length - 1
                dru(IntJ)("Amount") = txtAmount.Text
                dru(IntJ)("CollectionPercent") = txtCollectionPer.Text
                dru(IntJ)("DueDate") = txtDueDate.Text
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
                'If hidCollectionIncharge.Value <> "" Then
                '    dru(IntJ)("CollectionIncharge") = hidCollectionIncharge.Value
                '    If dru(IntJ)("CollectionIncharge") = usrctrlCollectionIncharge.UsrCtrlText Then
                '        dru(IntJ)("CollectionInchargeID") = hidCollectionInchargeID.Value
                '        dru(IntJ)("CollectionIncharge") = hidCollectionIncharge.Value
                '    Else
                '        dru(IntJ)("CollectionIncharge") = usrctrlCollectionIncharge.UsrCtrlText
                '    End If
                'End If
            Next
            gv_collection.CancelEdit()
            e.Cancel = True
            dtCollectionPlan.AcceptChanges()
            gv_collection.DataSource = dtCollectionPlan
            gv_collection.DataBind()
            Session("dtCollectionPlan" + "_" + hidGID.Value) = dtCollectionPlan ''----FOR SESSION HANDLING- 'Sabari-5-july-24

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub Collection()
        Dim dtCollection As New DataTable
        dtCollection.Columns.Add("CollectionPlanID", GetType(Integer))
        dtCollection.Columns.Add("Name", GetType(String))
        dtCollection.AcceptChanges()
        Session("cboCollectionPlan" + "_" + hidGID.Value) = dtCollection ''----FOR SESSION HANDLING- 'Sabari-5-july-24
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
    Protected Sub DueDate_Init(ByVal sender As Object, ByVal e As EventArgs)
        Dim txtDueDate As ASPxDateEdit = CType(sender, ASPxDateEdit)
        Dim container As GridViewEditFormTemplateContainer = TryCast(txtDueDate.NamingContainer, GridViewEditFormTemplateContainer)
        If container.Grid.IsNewRowEditing = False Then
            txtDueDate.Text = (DataBinder.Eval(container.DataItem, "DueDate"))
        End If

    End Sub

    Protected Sub cboCollectionPlan_Init(ByVal sender As Object, ByVal e As EventArgs)
        Try
            Dim cboCollectionPlan As ASPxComboBox = CType(sender, ASPxComboBox)
            Dim container As GridViewEditFormTemplateContainer = TryCast(cboCollectionPlan.NamingContainer, GridViewEditFormTemplateContainer)
            If (container.Grid.IsNewRowEditing) Then
                cboCollectionPlan.DataSource = Session("cboCollectionPlan" + "_" + hidGID.Value) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                cboCollectionPlan.TextField = "Name"
                cboCollectionPlan.ValueField = "CollectionPlanID"
                cboCollectionPlan.DataBind()
                cboCollectionPlan.SelectedIndex = -1
            Else
                cboCollectionPlan.DataSource = Session("cboCollectionPlan" + "_" + hidGID.Value) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                cboCollectionPlan.TextField = "Name"
                cboCollectionPlan.ValueField = "CollectionPlanID"
                cboCollectionPlan.DataBind()
                cboCollectionPlan.Value = (DataBinder.Eval(container.DataItem, "CollectionPlanID"))
                cboCollectionPlan.Text = (DataBinder.Eval(container.DataItem, "CollectionPlanName"))
            End If

        Catch ex As Exception

        End Try
    End Sub
    Protected Sub BranchFill()
        Try
            Collection()

            Dim dtbranch As New DataTable
            dtbranch = Session("cboCollectionPlan" + "_" + hidGID.Value) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            Dim ds As New DataSet
            Dim strparam = ""
            strparam = dbac.fn_concat("Name ", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 0)
            ds = dbac.fn_sp_DataSet("USP_10072_S_CollectionPlan", strparam)
            dtbranch = ds.Tables(0)
            dtbranch.AcceptChanges()
            Session("cboCollectionPlan" + "_" + hidGID.Value) = dtbranch ''----FOR SESSION HANDLING- 'Sabari-5-july-24

        Catch ex As Exception

        End Try
    End Sub
    Protected Sub dtCollection()
        Try
            dtCollectionPlan.Columns.Add("SaleCollectionPlanID", GetType(Integer))
            dtCollectionPlan.Columns.Add("SaleID", GetType(Integer))
            dtCollectionPlan.Columns.Add("CollectionPlanID", GetType(Integer))
            dtCollectionPlan.Columns.Add("CollectionPlanName", GetType(String))
            dtCollectionPlan.Columns.Add("CollectionType", GetType(Integer))
            dtCollectionPlan.Columns.Add("Type", GetType(String))
            dtCollectionPlan.Columns.Add("DueDate", GetType(String))
            dtCollectionPlan.Columns.Add("CollectionPercent", GetType(Decimal))
            dtCollectionPlan.Columns.Add("Amount", GetType(Decimal))
            dtCollectionPlan.Columns.Add("Mode", GetType(String))
            dtCollectionPlan.AcceptChanges()
            Session("dtCollectionPlan" + "_" + hidGID.Value) = dtCollectionPlan ''----FOR SESSION HANDLING- 'Sabari-5-july-24
        Catch ex As Exception

        End Try
    End Sub
    Public Sub Stkclear(ByVal sender As Object, ByVal e As EventArgs) Handles HidSTkClear.ValueChanged
        Dim strparam As String = ""
        Dim ArSQL As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim ArTblNm As ArrayList = New ArrayList
        strparam = DBAC.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
        ArSQL.Add("USP_S_50084_BranchStockPoint")
        ArTblNm.Add("StockPoint")
        ArParam.Add(strparam)
        Dim ds1 As New DataSet
        ds1 = DBAC.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
        DBAC.sb_SelectInAssign_SI(cboStockPoint, "Name", "StockPointID", ds1.Tables("StockPoint"))
        If cboStockPoint.Items.Count > 2 Then
            If Not IsDBNull(ds1.Tables("StockPoint").Rows(0)("BranchID")) Then
                Dim i As Integer = 0
                For Each row As DataRow In ds1.Tables("StockPoint").Rows
                    Dim SID As Integer = CInt(row("BranchID"))
                    i += 1
                    If SID > 0 Then
                        cboStockPoint.Enabled = True
                        cboStockPoint.SelectedIndex = i
                        pnlstockpoint.Update()
                        Exit For
                    Else
                        cboStockPoint.Enabled = True
                        cboStockPoint.SelectedIndex = "-1"
                        pnlstockpoint.Update()
                    End If
                Next
            End If
        Else
            cboStockPoint.Enabled = True
            cboStockPoint.SelectedIndex = "1"
            pnlstockpoint.Update()
        End If
    End Sub
    Protected Sub btnGenerateJson_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGenerateJson.Click
        Dim alSQL As New ArrayList
        Dim alParam As New ArrayList
        Dim alTblNm As New ArrayList
        Dim strParam As String = ""
        Dim SaleID As Int64 = hidpb.Value
        Dim strEmail As String = ""
        Dim strIP As String = ""
        Dim strClientID As String = ""
        Dim ClientSecret As String = ""
        Dim strUsername As String = ""
        Dim strPassword As String = ""
        Dim strGSTIN As String = ""
        Dim strvoucherID As Integer
        Dim strParamdel As String = ""
        Dim strresult As String = ""
        Dim strerror As String = ""
        Dim strAuthtoken As String = ""
        Dim strTokenExpiry As String = ""
        Dim strCompanyName As String = ""
        Dim strsiteLink As String = ""

        strCompanyName = HttpContext.Current.Session("companynm")
        ' strGSTIN = "29AAGCB1286Q000"""
        'strCompanyName = "ABC Company PVT LTD"
        'strCompanyName = "TEST CUSTOMER"
        'strsiteLink = ConfigurationManager.AppSettings("EInvoiceGenerate")

        If HidUpv.Value = "1" Then
            Dim btnupdate As HtmlInputButton
            Dim btndel As HtmlInputButton
            btnupdate = CType(AMDVC.FindControl("btnMod"), HtmlInputButton)
            btndel = CType(AMDVC.FindControl("btnDel"), HtmlInputButton)
            'btnupdate.Style.Add("display", "none")
            'btnupdate.Disabled = True
            btnupdate.Disabled = True
            btndel.Disabled = True
            ' Me.ClientScript.RegisterStartupScript(Me.GetType, "clearUpdate", "<script language='javascript'>fnctrlSetting();</script>")
        End If

        If Not HttpContext.Current.Session("EinvupdateStatus" + "_" + hidGID.Value) Is Nothing Then
            If HttpContext.Current.Session("EinvupdateStatus" + "_" + hidGID.Value) = 1 Then
                strerror = "Please Update Voucher and then click Generate E-Invoice"
            End If
        End If


        If hidSRRaised.Value = 1 Then
            If strerror = "" Then
                strerror = "Sales Return Raised!!!.Delete And Try Again.."
            Else
                strerror = strerror + Environment.NewLine + "Sales Return Raised!!!.Delete And Try Again.."
            End If
        End If

        If strerror <> "" Then
            lblErrorMessage.Text = strerror
            Exit Sub
        Else
            lblErrorMessage.Text = ""
        End If

        strvoucherID = HttpContext.Current.Request.QueryString("id")

        strParam = dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, SaleID, 0)
        alSQL.Add("USP_00050_S_EInvoice")
        alParam.Add(strParam)
        alTblNm.Add("Einvoice")

        strParam = ""
        alSQL.Add("USP_00070_S_GSTAPISettings")
        alParam.Add(strParam)
        alTblNm.Add("API")

        alParam.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleEnum.GSTR.EInvoiceGeneration, 0))
        alSQL.Add("SP_00502_S_GetKeyOptions")
        alTblNm.Add("EInvGenrate")

        ds = dbac.fn_sp_DataSetTblNm(alSQL, alParam, alTblNm)

        Dim txt As String = String.Empty
        Dim Header As String = ""

        If Not ds Is Nothing Then
            If ds.Tables.Count > 0 Then

                If ds.Tables("EInvGenrate").Rows.Count > 0 Then
                    strsiteLink = ds.Tables("EInvGenrate").Rows(0)("Value")
                End If

                Header = ds.Tables("Einvoice13").Rows(0)("No")
                'Build the Text file data.

                strGSTIN = ds.Tables("Einvoice14").Rows(0)("GSTNo")

                txt += "{" & vbCr & vbLf

                For Each row As DataRow In ds.Tables("Einvoice6").Rows
                    For Each column As DataColumn In ds.Tables("Einvoice6").Columns
                        'Add the Header row for Text file.
                        txt += row(column.ColumnName).ToString() & vbCr & vbLf
                    Next
                Next

                For Each row As DataRow In ds.Tables("Einvoice").Rows
                    For Each column As DataColumn In ds.Tables("Einvoice").Columns
                        'Add the Header row for Text file.
                        txt += vbTab & column.ColumnName & ":" & row(column.ColumnName).ToString() & vbCr & vbLf
                    Next
                Next

                'txt += vbTab & vbTab

                txt += "}," & vbCr & vbLf

                For Each row As DataRow In ds.Tables("Einvoice7").Rows
                    For Each column As DataColumn In ds.Tables("Einvoice7").Columns
                        'Add the Header row for Text file.
                        txt += row(column.ColumnName).ToString() & vbCr & vbLf
                    Next
                Next

                For Each row As DataRow In ds.Tables("Einvoice1").Rows
                    For Each column As DataColumn In ds.Tables("Einvoice1").Columns
                        'Add the Header row for Text file.
                        txt += vbTab & column.ColumnName & ":" & row(column.ColumnName).ToString() & vbCr & vbLf
                    Next
                Next

                txt += "}," & vbCr & vbLf

                For Each row As DataRow In ds.Tables("Einvoice8").Rows
                    For Each column As DataColumn In ds.Tables("Einvoice8").Columns
                        'Add the Header row for Text file.
                        txt += row(column.ColumnName).ToString() & vbCr & vbLf
                    Next
                Next

                For Each row As DataRow In ds.Tables("Einvoice2").Rows
                    For Each column As DataColumn In ds.Tables("Einvoice2").Columns
                        'Add the Header row for Text file.
                        txt += vbTab & column.ColumnName & ":" & row(column.ColumnName).ToString() & vbCr & vbLf
                    Next
                Next

                txt += "}," & vbCr & vbLf

                For Each row As DataRow In ds.Tables("Einvoice9").Rows
                    For Each column As DataColumn In ds.Tables("Einvoice9").Columns
                        'Add the Header row for Text file.
                        txt += row(column.ColumnName).ToString() & vbCr & vbLf
                    Next
                Next

                For Each row As DataRow In ds.Tables("Einvoice3").Rows
                    For Each column As DataColumn In ds.Tables("Einvoice3").Columns
                        'Add the Header row for Text file.
                        txt += vbTab & column.ColumnName & ":" & row(column.ColumnName).ToString() & vbCr & vbLf
                    Next
                Next

                txt += "}," & vbCr & vbLf

                For Each row As DataRow In ds.Tables("Einvoice10").Rows
                    For Each column As DataColumn In ds.Tables("Einvoice10").Columns
                        'Add the Header row for Text file.
                        txt += row(column.ColumnName).ToString() & vbCr & vbLf
                    Next
                Next


                For Each row As DataRow In ds.Tables("Einvoice4").Rows
                    Dim intX As Integer = 0
                    For Each column As DataColumn In ds.Tables("Einvoice4").Columns
                        'Add the Header row for Text file.
                        If intX = 0 Then
                            txt += vbTab & vbTab & column.ColumnName & ":" & row(column.ColumnName).ToString()
                            intX += 1
                        Else
                            txt += "," & vbCr & vbLf & vbTab & vbTab & column.ColumnName & ":" & row(column.ColumnName).ToString()
                        End If

                        'txt += vbTab & column.ColumnName & ":" & row(column.ColumnName).ToString() & "," & vbCr & vbLf
                    Next
                Next

                txt += vbCr & vbLf & "}," & vbCr & vbLf

                For Each row As DataRow In ds.Tables("Einvoice11").Rows
                    For Each column As DataColumn In ds.Tables("Einvoice11").Columns
                        'Add the Header row for Text file.
                        txt += row(column.ColumnName).ToString() & vbCr & vbLf
                    Next
                Next

                For Each row As DataRow In ds.Tables("Einvoice12").Rows
                    For Each column As DataColumn In ds.Tables("Einvoice12").Columns
                        'Add the Header row for Text file.
                        txt += vbTab & row(column.ColumnName).ToString()
                    Next
                Next
                Dim intJ As Integer = 0
                For Each row As DataRow In ds.Tables("Einvoice5").Rows
                    If intJ = 0 Then
                        txt += "{" & vbCr & vbLf
                        intJ += 1
                    Else
                        txt += "," & vbCr & vbLf & vbTab & vbTab & "{" & vbCr & vbLf
                    End If

                    Dim intK As Integer = 0
                    For Each column As DataColumn In ds.Tables("Einvoice5").Columns
                        'Add the Header row for Text file.

                        If intK = 0 Then
                            txt += vbTab & vbTab & column.ColumnName & ":" & row(column.ColumnName).ToString()
                            intK += 1
                        Else
                            txt += "," & vbCr & vbLf & vbTab & vbTab & column.ColumnName & ":" & row(column.ColumnName).ToString()
                        End If

                    Next
                    txt += vbCr & vbLf & vbTab & vbTab & "}" & vbCr & vbLf
                Next

                txt += vbTab & vbTab & "]" & vbCr & vbLf & vbTab & "}"

                'If ds.Tables("API").Rows.Count > 0 Then
                '    strEmail = ds.Tables("API").Rows(0)("eMail")
                '    strIP = ds.Tables("API").Rows(0)("IPAddress")
                '    strClientID = ds.Tables("API").Rows(0)("ClientID")
                '    ClientSecret = ds.Tables("API").Rows(0)("ClientSecret")
                '    strUsername = ds.Tables("API").Rows(0)("Username")
                '    strPassword = ds.Tables("API").Rows(0)("Password")
                '    strGSTIN = ds.Tables("API").Rows(0)("GSTIN")
                '    strAuthtoken = ds.Tables("API").Rows(0)("AuthenticationToken")
                '    strTokenExpiry = ds.Tables("API").Rows(0)("AuthenticationTokenDate")
                'End If
            End If
        End If

        'Dim filename As String = Server.MapPath("..\TempEinv\SWC.json")
        'strEInvoiceDetails = Einv.fnGenerateEinvoice(filename)

        'strEmail = "pathy@ideatec.co.in"
        'strIP = "103.79.74.61"
        'strClientID = "f13032e7-cccc-4046-93ea-57d06bb24e41"
        'ClientSecret = "355be1f1-7185-4eed-925f-df1dddd14b95"
        'strUsername = "API_kpmprocessing"
        'strPassword = "Kpm@12345"
        'strGSTIN = "33AAECK1574A1Z2"
        'strEInvoiceDetails = Einv.fnGenerateEinvoice(txt, strEmail, strUsername, strPassword, strIP, strClientID, ClientSecret, strGSTIN, strAuthtoken, strTokenExpiry)

        Dim request As WebRequest = WebRequest.Create(strsiteLink)
        request.Method = "POST"
        request.ContentType = "application/x-www-form-urlencoded"

        Dim postData As String = "PostData=" & HttpUtility.UrlEncode(txt) & "&Companyname=" & HttpUtility.UrlEncode(strCompanyName) & "&GSTNo=" & HttpUtility.UrlEncode(strGSTIN)

        Dim byteArray As Byte() = System.Text.Encoding.UTF8.GetBytes(postData)
        request.ContentLength = byteArray.Length

        Using dataStream = request.GetRequestStream()
            dataStream.Write(byteArray, 0, byteArray.Length)
        End Using
        Dim streamText As String = ""

        Try
            Using response As WebResponse = request.GetResponse()
                Using streamResponse As Stream = response.GetResponseStream()
                    Using reader As New StreamReader(streamResponse)
                        streamText = reader.ReadToEnd()
                    End Using
                End Using
            End Using
        Catch ex As Exception
            Dim strError1 As String = ex.Message
            Exit Sub
        End Try


        Dim inti As Integer
        If Not streamText Is Nothing And streamText.Contains("data") Then
            Dim strData As String = streamText
            strData = strData.Replace("data:", "")
            Dim strsplit As String() = strData.Split(",")
            For inti = 0 To strsplit.Length - 1
                If strsplit(inti).Contains("AckNo:") Then
                    txtAckno.Text = strsplit(inti).Replace("AckNo:", "").ToString
                End If
                If strsplit(inti).Contains("AckDt:") Then
                    Dim AckDate As DateTime = strsplit(inti).Replace("AckDt:", "").ToString
                    Dim AD As String = AckDate.ToString("dd-MMM-yyyy")
                    txtAckDate.Text = AD
                End If
                If strsplit(inti).Contains("Irn:") Then
                    txtIRN.Text = strsplit(inti).Replace("Irn:", "").ToString
                End If
                If strsplit(inti).Contains("SignedQRCode:") Then
                    txtQRCode.Text = strsplit(inti).Replace("SignedQRCode:", "").ToString
                End If
            Next
            alSQL.Clear()
            alParam.Clear()
            alTblNm.Clear()
            If txtAckno.Text <> "" Then
                strParamdel = dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strvoucherID, 1)
                strParamdel &= dbac.fn_concat("IRN", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtIRN.Text, 1)
                strParamdel &= dbac.fn_concat("ACKNO", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, txtAckno.Text, 1)
                strParamdel &= dbac.fn_concat("ACDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, txtAckDate.Text, 1)
                strParamdel &= dbac.fn_concat("QRCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtQRCode.Text, 0)
                'dbac.fn_sp_ExecuteScalar("USP_00071_IU_tmSales", strParamdel)
                alSQL.Add("USP_00071_IU_tmSales")
                alParam.Add(strParamdel)
                alTblNm.Add("")
                strresult = dbac.fn_InsMasDet_RetAutos(alSQL, alParam, 360000)
                Dim btnDel As HtmlInputButton = CType(AMDVC.FindControl("btnDel"), HtmlInputButton)
                btnDel.Disabled = True
                Me.THIRDLEVEL.gridFill()
            End If
        Else
            'Dim btnMod As HtmlInputButton = CType(AMDVC.FindControl("btnMod"), HtmlInputButton)
            'btnMod.Attributes.Add("OnClick", "fnCall('update');")
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = streamText.ToString
        End If
        upnlEinvoice.Update()

        'Dim obj As Object
        ''resetting labour charges grid buttons
        'obj = FOURTHLEVEL.FindControl("SECONDLEVEL")

        'Dim btnaddl As Button = CType(obj.FindControl("GridView_btnAdd"), Button)
        'Dim btnUpdatel As Button = CType(obj.FindControl("GridView_btnUpdate"), Button)
        'Dim btnClearl As Button = CType(obj.FindControl("btnClear"), Button)


        'btnaddl.Visible = True
        'btnUpdatel.Visible = False
        'btnClearl.Visible = True


        '' resetting other charges grid buttons
        'obj = FIFTHLEVEL.FindControl("SECONDLEVEL")

        'Dim btnadd2 As Button = CType(obj.FindControl("GridView_btnAdd"), Button)
        'Dim btnUpdate2 As Button = CType(obj.FindControl("GridView_btnUpdate"), Button)
        'Dim btnClear2 As Button = CType(obj.FindControl("btnClear"), Button)


        'btnadd2.Visible = True
        'btnUpdate2.Visible = False
        'btnClear2.Visible = True


    End Sub
End Class









