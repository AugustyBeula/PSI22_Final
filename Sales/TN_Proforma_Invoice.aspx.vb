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
Imports System.Xml
Imports System.IO
Partial Class Sales_TN_Proforma_Invoice
    Inherits System.Web.UI.Page
    Public Shared intind As Int64
    Dim dbac As New DBAccess.DBAccess
    Dim dt As DataTable
    Dim ds As DataSet
    Dim modRights As New ModuleRights
    Dim RGID As String()
    Dim guidString As String
    Dim RID As String
    Dim GID As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Session("PurchaseIndex") = Nothing
        Session("SalesIndex") = "7"

        Try

            ' Loading module details
            sb_ModuleDet()
            ' if empid is nothing then redirect to session error page
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If

            txtVNO.Enabled = False
            ' getting amdvc mode hidden field to set update mode or insert mode

            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)


            Page.Title = "Proforma Invoice"

            '' loading previous invoice no
            ''-------------------------------------------------------------
            Dim astrData2 As New ArrayList
            Dim astrSql2 As New ArrayList
            Dim astrNme2 As New ArrayList
            Dim dspi As New DataSet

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

                'If Not Request.QueryString("id") Is Nothing Then
                '    hidpb.Value = Request.QueryString("id")
                'Else
                '    hidpb.Value = "0"
                'End If

            End If


            ReportFileNameMainMaster = Server.MapPath("~\xml") & "\IdeaGridXMLFileVer8.xml"
            xmlDoc.Load(ReportFileNameMainMaster)

            ' specificRootId = "GD_SalesInvoiceVer1"
            speRootIdOther = "ProformaInvoicesOtherCharges"

            specificRootName = "GD_ProformaInvoices"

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


            If Not Page.IsPostBack Then
                pnlPartNumber.Style.Add("display", "none")
                hidPrintPrePrint.Value = Session("BranchID")
                Session("SessProInvID" + "_" + hidGID.Value) = Nothing
                Session("ProInvLabChgDel" + "_" + hidGID.Value) = Nothing
                Session("ProInvTax" + "_" + hidGID.Value) = Nothing
                hidCustomerStateID.Value = 0
                hidcount.Value = 0
                hidCountryID.Value = 1
                ''cboSaleType.Enabled = False
            End If
            UpdatePanelCtrl.Update()
            If Page.IsPostBack Then Exit Sub
            sb_Calculation()
            ' assigning query string to hidden field to store invoice id
            If Not Request.QueryString("id") Is Nothing Then
                hidpb.Value = Request.QueryString("id")
            Else
                hidpb.Value = "0"
            End If

            btnMail.Style.Add("display", "none")

            If Not Request.QueryString("SessFlag") Is Nothing Then
                Session("Proinvoiceflag") = Request.QueryString("SessFlag")
            End If

            ' pnltaxsum.Style.Add("display", "none")

            ' setting hidmode for amdvc update or add mode
            If (Session("Proinvoiceflag") <> Nothing And hidpb.Value <> "0") Then
                hidmode.Value = Session("Proinvoiceflag")
                If Page.IsPostBack Then
                    Session("Proinvoiceflag") = Nothing
                End If
            Else
                hidmode.Value = "0"
            End If


            '' setting hidmode for amdvc update or add mode
            'If (Session("invoiceflag") <> Nothing And hidpb.Value <> "0") Then
            '    hidmode.Value = Session("invoiceflag")
            '    ' Session("invoiceflag") = Nothing
            '    If Page.IsPostBack Then
            '        Session("invoiceflag") = Nothing
            '    End If
            'Else
            '    hidmode.Value = "0"
            'End If

            If (Request.QueryString("FA_VFlag") = 1) Then
                hidmode.Value = 1
                Session("Proinvoiceflag") = 1
            End If

            Me.ClientScript.RegisterStartupScript(Me.GetType, "close1", "<script language='javascript'>fnload(1);</script>")

            ' adding attribute for executive search button
            btnSearchExe.Attributes.Add("onclick", "fnExecutivePopup()")

            ' in insert mode setting focus to customer 
            Dim pn As TextBox = CType(usrctrlCustomer.FindControl("txtsearch"), TextBox)
            ScriptManager1.SetFocus(pn)

            ' reading xml and assigning values to the hidden field for formatting

            hidGridFormat.Value = dbac.fnFormatGridVer1("GD_ProformaInvoices", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
            hidGridFormatLabour.Value = dbac.fnFormatGridVer1("ProformaInvoicesLabourBill", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
            hidGridFormatOC.Value = dbac.fnFormatGridVer1("ProformaInvoicesOtherCharges", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))


            'setting date
            txtDate.Text = dbac.fn_LocalDt(Session("timeoffset"))
            hidDate.Value = dbac.fn_LocalDt(Session("timeoffset"))


            ' generating columns for labour charges static grid
            '-----------------------------------------------------------------------------
            Dim SNO As New DataColumn("SNO")
            Dim ProformaInvoiceServiceID As New DataColumn("ProformaInvoiceServiceID")
            Dim ProformaInvoiceID As New DataColumn("ProformaInvoiceID")
            Dim JobID As New DataColumn("JobID")
            Dim JobServiceID As New DataColumn("JobServiceID")
            Dim DescriptionLC As New DataColumn("Description")
            Dim Amount_Item As New DataColumn("Amount_Item")
            Dim Amount_Tax As New DataColumn("Amount_Tax")
            Dim SwachhB_Cess_Amount As New DataColumn("SwachhB_Cess_Amount")
            Dim KrishiK_Cess_Amount As New DataColumn("KrishiK_Cess_Amount")
            Dim AmountLC As New DataColumn("Amount")
            Dim ICURRENT_AMDLC As New DataColumn("ICURRENT_AMD")


            Dim DTLC As New DataTable
            DTLC.Columns.Add(SNO)
            DTLC.Columns.Add(ProformaInvoiceServiceID)
            DTLC.Columns.Add(ProformaInvoiceID)
            DTLC.Columns.Add(JobID)
            DTLC.Columns.Add(JobServiceID)
            DTLC.Columns.Add(DescriptionLC)
            DTLC.Columns.Add(Amount_Item)
            DTLC.Columns.Add(Amount_Tax)
            DTLC.Columns.Add(SwachhB_Cess_Amount)
            DTLC.Columns.Add(KrishiK_Cess_Amount)
            DTLC.Columns.Add(AmountLC)
            DTLC.Columns.Add(ICURRENT_AMDLC)

            Session("ProInvLabChg" + "_" + hidGID.Value) = DTLC


            '-----------------------------------------------------------------------------


            ' setting year and branch ids

            hidbranch.Value = Session("BranchID")
            hidpyear.Value = Session("FinYear")


            ' registering startup script for date control

            Me.ClientScript.RegisterStartupScript(Me.GetType, "DateScr", "<SCRIPT type='text/javascript'>Calendar.setup({ inputField     :    '" & ConfigurationManager.AppSettings("TransactionId").ToString() & "_" & ConfigurationManager.AppSettings("ContentId").ToString() & "_txtDate', ifFormat       :    'dd-M-y', button         :    'btndt', singleClick    :    false}); </SCRIPT>")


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
                strParam = dbac.fn_concat("ProformaInvoiceID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidpb.Value, 1)
                strParam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 0)
                astrData.Add(strParam)
                astrSql.Add("USP_20163_S_ProformaInvoice")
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

            astrData.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleOptions.IsJobAssesmentRequired_Invoice, 0))
            astrSql.Add("SP_00502_S_GetKeyOptions")
            astrNme.Add("SelJobAs")
            '-------------------------------------------------------------


            ' selecting vat

            astrData.Add("")
            astrSql.Add("sp_00401_s_TaxVat")
            astrNme.Add("SelVAT")

            'selecting stock point
            'astrData.Add(dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidbranch.Value, 0))
            'astrSql.Add("SP_00362_S_StockPointsBranch")
            'astrNme.Add("Selsp")

            'GST Applicable from Umai 23-Jun-2017
            astrData.Add("")
            astrSql.Add("SP_20357_S_aOptionsGST")
            astrNme.Add("GSTApplicable")

            'GSTBillType Enabled Based on aoptions Umai 16-Feb-2018
            astrSql.Add("SP_20363_S_GSTSchemeEnabledOption")
            astrData.Add("")
            astrNme.Add("GstBillType")


            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)

            If Not ds Is Nothing Then
                sb_Rights()

                'GST Date Applicable From Umai 23-Jun-2017
                hidGSTApplicableDate.Value = ds.Tables("GSTApplicable").Rows(0)("GSTApplicable")

                If (ds.Tables("GstBillType").Rows(0)("GSTSchemeEnabled") = 1) Then
                    cboGSTBillType.Enabled = True
                Else
                    cboGSTBillType.Enabled = False
                End If
                upGstBillType.Update()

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

                ' setting values for swbcess tax percent hidden field and assigning service tax percent for the labour grids

                If ds.Tables("SelSBTP").Rows.Count > 0 Then
                    If hidpb.Value = "0" Then
                        hidswacchtaxpercent.Value = ds.Tables("SelSBTP").Rows(0)("Value")
                    Else
                        hidswacchtaxpercent.Value = ds.Tables("SelPI").Rows(0)("SwachhB_Cess_Percent")
                    End If
                End If

                If ds.Tables("SelKKTP").Rows.Count > 0 Then
                    If hidpb.Value = "0" Then
                        hidkrishitaxpercent.Value = ds.Tables("SelKKTP").Rows(0)("Value")
                    Else
                        hidkrishitaxpercent.Value = ds.Tables("SelPI").Rows(0)("KrishiK_Cess_Percent")
                    End If
                End If

                ' setting against optiond from aoptions table

                '-------------------------------------------------------------

                Dim lstDirect As New ListItem("Direct", "1")
                Dim lstSO As New ListItem("Sales Order", "2")
                Dim lstDC As New ListItem("DC Sales", "3")
                Dim lstJob As New ListItem("Job No", "4")
                Dim lstAMC As New ListItem("AMC", "5")
                Dim lstJobAss As New ListItem("Job Assesment", "6")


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

                If ds.Tables("SelJobAs").Rows(0)("Value").ToString.ToLower <> "not required" Then
                    cboBillAgainst.Items.Add(lstJobAss)
                Else
                    If cboBillAgainst.Items.Contains(lstJobAss) Then
                        cboBillAgainst.Items.Remove(lstJobAss)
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

                'chkIsVat.Checked = True
                'cboTax.Enabled = False
                chkisGST.Checked = True
                chkisGST.Enabled = True
                chkIsVat.Checked = False
                chkIsVat.Enabled = False
                pnlISVat.Update()
                pnlisGST.Update()
                cboTax.Enabled = False
                '-------------------------------------------------------------

                If chkisGST.Checked = True Then
                    pnlFOURTHLEVEL.Style.Add("display", "none") 'Labour Charge Not Needed for GST
                    FOURTHLEVEL.Visible = False
                    upnlLabFour.Update()
                End If

                ' hiding columns if service tax percent exists or not

                If hidservicetaxyesno.Value = "yes" Then
                    gvLabour.Columns(4).Visible = True
                Else
                    gvLabour.Columns(4).Visible = False
                End If

                ' assigning values for tax and stock point

                dbac.sb_SelectInAssign_SI(cboTax, "Name", "TaxID", ds.Tables("SelVAT"))
                ''dbac.sb_SelectInAssign_SI(cboStockPoint, "Name", "StockPointID", ds.Tables("Selsp"))


                ' calling calculate totals to intitialize total grid
                CalculateTotals()

                If Page.IsPostBack Then Exit Sub

                If hidpb.Value <> "0" Then

                    'btnMail.Visible = True
                    btnMail.Style.Add("display", "table-cell")

                    ' in update mode setting the customer search control disabled and changing class
                    txt_SearchCtrl.CssClass = "txtbox_bold"

                    ' assigning datatable for invoice main grid
                    Dim dtpb As System.Data.DataTable
                    dtpb = CType(Session("SessProfInv" + "_" + hidGID.Value), System.Data.DataTable)
                    dtpb = ds.Tables("SelPI1")
                    Session("SessProfInv" + "_" + hidGID.Value) = dtpb



                    ' assigning datable for other charges grid

                    Dim dtother As System.Data.DataTable
                    dtother = ds.Tables("SelPI2")
                    Session("DT_OthChargeProf" + "_" + hidGID.Value) = dtother


                    ' assigning datatable for tax

                    dtpb = New Data.DataTable
                    dtpb = ds.Tables("SelPI3")

                    Session("ProInvTax" + "_" + hidGID.Value) = dtpb

                    'If ds.Tables("SelPI3").Rows.Count > 0 Then
                    '    Session("ProInvTax") = dtpb
                    'Else
                    '    Session("ProInvTax") = Nothing
                    'End If


                    If ds.Tables("SelPI1").Rows.Count > 0 Then
                        Session("ProInvTax" + "_" + hidGID.Value) = dtpb

                        gvtax.DataSource = dtpb
                        gvtax.DataBind()
                    End If

                    ' assigning datable for labour charge

                    Session("ProInvLabChg" + "_" + hidGID.Value) = ds.Tables("SelPI4")

                    If ds.Tables("SelPI").Rows(0)("Against") = 4 Then

                        Dim dtlcg As System.Data.DataTable
                        dtlcg = CType(HttpContext.Current.Session("ProInvLabChg" + "_" + hidGID.Value), System.Data.DataTable)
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

                        If (Not HttpContext.Current.Session("ProInvLabChg" + "_" + hidGID.Value) Is Nothing) Then
                            For intj = 0 To dtlcg.Rows.Count - 1
                                totalSeramt += CDec(dtlcg.Rows(intj)("Amount_Item"))
                                totalSerTaxAmt += CDec(dtlcg.Rows(intj)("Amount_Tax"))
                                totalSBCTaxAmt += CDec(dtlcg.Rows(intj)("SwachhB_Cess_Amount"))
                                totalKKCTaxAmt += CDec(dtlcg.Rows(intj)("KrishiK_Cess_Amount"))
                                totalamt += CDec(dtlcg.Rows(intj)("Amount"))
                            Next
                        End If
                        If hidpb.Value <> "0" Then
                            If (Not HttpContext.Current.Session("ProInvLabChg" + "_" + hidGID.Value) Is Nothing) Then
                                For intj = 0 To dtlcg.Rows.Count - 1
                                    dtlcg.Rows(intj)("SNO") = intj + 1
                                Next
                            End If
                            dtlcg.AcceptChanges()
                            HttpContext.Current.Session("ProInvLabChg" + "_" + hidGID.Value) = dtlcg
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
                        gvLabour.DataSource = CType(HttpContext.Current.Session("ProInvLabChg" + "_" + hidGID.Value), DataTable)
                        gvLabour.DataBind()
                        pnlLabour.Update()

                        If hidswacchtaxpercent.Value = 0 Then
                            gvLabour.Columns(8).Visible = False

                            gvLabour.Columns(7).Visible = False
                        End If

                        If hidkrishitaxpercent.Value = 0 Then
                            gvLabour.Columns(10).Visible = False

                            gvLabour.Columns(9).Visible = False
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

                    If ds.Tables("SelPI").Rows(0)("Against") = 4 Or ds.Tables("SelPI").Rows(0)("Against") = 1 Or ds.Tables("SelPI").Rows(0)("Against") = 5 Or ds.Tables("SelPI").Rows(0)("Against") = 6 Then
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
                            drtot("Amount") = Format(ds.Tables("SelPI").Rows(0)("TotalKrishiKCessTaxAmount"), "F")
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

                    If hidswacchtaxpercent.Value = 0 Then
                        gvtotal.Rows(5).Visible = False
                    End If
                    If hidkrishitaxpercent.Value = 0 Then
                        gvtotal.Rows(6).Visible = False
                    End If

                    If ds.Tables("SelPI").Rows.Count > 0 Then
                        Me.ClientScript.RegisterStartupScript(Me.GetType, "Print", "<script language='javascript'>fnPrint();</script>")
                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("No")) Then
                            If Session("FinYear") <> ds.Tables("SelPI").Rows(0)("Year") Then
                                txtVNO.Text = ds.Tables("SelPI").Rows(0)("No") & "/" & ds.Tables("SelPI").Rows(0)("Year")
                            Else
                                txtVNO.Text = ds.Tables("SelPI").Rows(0)("No")
                            End If
                        End If
                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("Date")) Then
                            txtDate.Text = Format(ds.Tables("SelPI").Rows(0)("Date"), "dd-MMM-yyyy")
                        End If
                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("Reference")) Then
                            txtReference.Text = ds.Tables("SelPI").Rows(0)("Reference")
                        End If

                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("DeliveryAddress")) Then
                            txtDeliveryAddress.Text = ds.Tables("SelPI").Rows(0)("DeliveryAddress")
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

                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("Remarks")) Then
                            txtRemarks.Text = ds.Tables("SelPI").Rows(0)("Remarks")
                        End If
                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("BranchID")) Then
                            hidbranch.Value = ds.Tables("SelPI").Rows(0)("BranchID")
                        End If
                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("Year")) Then
                            hidpyear.Value = ds.Tables("SelPI").Rows(0)("Year")
                        End If

                        'If Not IsDBNull(ds.Tables("SelPI").Rows(0)("SaleType")) Then
                        '    cboInvoiceType.SelectedValue = ds.Tables("SelPI").Rows(0)("SaleType")
                        '    If Val(ds.Tables("SelPI").Rows(0)("SaleType")) = 4 Then
                        '        hidOnlineSaleOrder.Value = "1"
                        '        cboInvoiceType.Style.Add("disabled", "table-cell")
                        '        cboInvoiceType.Enabled = False
                        '    End If
                        'End If

                        'If Not IsDBNull(ds.Tables("SelPI").Rows(0)("ReceivedAmountFlag")) Then
                        '    Dim inttype As Integer = CInt(ds.Tables("SelPI").Rows(0)("ReceivedAmountFlag"))
                        '    If inttype = 1 Then
                        '        cboInvoiceType.Enabled = False
                        '    End If
                        'End If

                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("Form17")) Then
                            Dim bolForm17 As Boolean = ds.Tables("SelPI").Rows(0)("Form17")
                            If bolForm17 = True Then
                                chkForm17.Checked = True
                            Else
                                chkForm17.Checked = False
                            End If
                            chkForm17.Enabled = False
                        End If

                        hidCustomerStateID.Value = ds.Tables("SelPI").Rows(0)("StateID")
                        hidCustomerGST.Value = ds.Tables("SelPI").Rows(0)("GSTApplicable")
                        hidCountryID.Value = ds.Tables("SelPI").Rows(0)("CountryID")

                        If ds.Tables("SelPI").Rows(0)("isGST") = 1 Then
                            chkisGST.Checked = True
                            chkisGST.Enabled = False
                            chkIsVat.Checked = False
                            chkIsVat.Enabled = False
                            pnlISVat.Update()
                            pnlisGST.Update()
                            cboTax.Enabled = False
                            cboTax.SelectedValue = "-1"
                            pnlFOURTHLEVEL.Style.Add("display", "none") 'Labour Charge Not Needed for GST
                            FOURTHLEVEL.Visible = False
                            upnlLabFour.Update()
                        ElseIf ds.Tables("SelPI").Rows(0)("IsVat") = 1 Then
                            chkisGST.Checked = False
                            chkisGST.Enabled = False
                            chkIsVat.Checked = True
                            chkIsVat.Enabled = True
                            pnlISVat.Update()
                            pnlisGST.Update()
                            cboTax.Enabled = False
                            cboTax.SelectedValue = "-1"
                            pnlFOURTHLEVEL.Style.Add("display", "table-cell")
                            FOURTHLEVEL.Visible = True
                            upnlLabFour.Update()
                        Else
                            chkisGST.Checked = False
                            chkisGST.Enabled = False
                            chkIsVat.Checked = False
                            chkIsVat.Enabled = True
                            pnlISVat.Update()
                            pnlisGST.Update()
                            cboTax.Enabled = True
                            cboTax.SelectedValue = ds.Tables("SelPI").Rows(0)("TaxID")
                            pnlFOURTHLEVEL.Style.Add("display", "table-cell")
                            FOURTHLEVEL.Visible = True
                            upnlLabFour.Update()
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
                        '            cboTax.SelectedValue = -1
                        '        End If
                        '    Else
                        '        chkIsVat.Checked = True
                        '        cboTax.Enabled = False
                        '        cboTax.SelectedValue = -1
                        '    End If
                        'End If

                        ''If Not IsDBNull(ds.Tables("SelPI").Rows(0)("StockPointID")) Then
                        ''    cboStockPoint.SelectedValue = ds.Tables("SelPI").Rows(0)("StockPointID")
                        ''    cboStockPoint.Enabled = False
                        ''End If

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

                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("SalesExecutiveID")) Then
                            ExecutiveSearch.UsrCtrlValue = ds.Tables("SelPI").Rows(0)("SalesExecutiveID")
                            ExecutiveSearch.UsrCtrlText = GetExecutiveName(ds.Tables("SelPI").Rows(0)("SalesExecutiveID"))
                            ExecutiveSearch.UsrCtrl_AcceptChanges()
                            btnSalesNew.Text = "View"

                            txt_ExeMobile.Text = ds.Tables("SelPI").Rows(0)("ExeMobile")
                        End If

                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("PreparedbyID")) Then
                            Preaparedby.UsrCtrlValue = ds.Tables("SelPI").Rows(0)("PreparedbyID")
                            Preaparedby.UsrCtrlText = GetExecutiveName(ds.Tables("SelPI").Rows(0)("PreparedbyID"))
                            Preaparedby.UsrCtrl_AcceptChanges()


                        End If

                        ''If Not IsDBNull(ds.Tables("SelPI").Rows(0)("SaleVoucherType")) Then
                        ''    cboSaleType.SelectedValue = ds.Tables("SelPI").Rows(0)("SaleVoucherType")
                        ''End If

                        ''If cboSaleType.SelectedValue = 2 Then
                        ''    'pLabour.Style.Add("display", "none")
                        ''    'pnlFOURTHLEVEL.Style.Add("display", "none")
                        ''    FIFTHLEVEL.Visible = False
                        ''    pnlOTherCharges.Update()
                        ''    btnSearchExe.Style.Add("Display", "none")
                        ''    btnSalesNew.Style.Add("Display", "none")
                        ''    ExecutiveSearch.UsrCtrlEnabled = False
                        ''    ExecutiveSearch.UsrCtrl_AcceptChanges()
                        ''    cboInvoiceType.Enabled = False
                        ''    chkIsVat.Enabled = False
                        ''    cboTax.Enabled = False
                        ''    FOURTHLEVEL.Visible = False
                        ''    upnlLabFour.Update()

                        ''    'lblLabour.Visible = False
                        ''    'pnlLabour.Update()
                        ''    Dim btnsearch As HtmlInputButton = CType(AMDVC.FindControl("btnsearch"), HtmlInputButton)
                        ''    btnsearch.Value = "List"
                        ''    Dim btnupdate As HtmlInputButton = CType(AMDVC.FindControl("btnMod"), HtmlInputButton)
                        ''    btnupdate.Disabled = True
                        ''    Dim btndelete As HtmlInputButton = CType(AMDVC.FindControl("btnDel"), HtmlInputButton)
                        ''    btndelete.Disabled = True
                        ''    'Dim btnPrint As HtmlInputButton = CType(AMDVC.FindControl("btnPrint"), HtmlInputButton)
                        ''    'btnPrint.Disabled = True
                        ''End If

                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("Against")) Then
                            cboBillAgainst.SelectedValue = ds.Tables("SelPI").Rows(0)("Against")
                            cboBillAgainst.Enabled = False

                            If ds.Tables("SelPI").Rows(0)("Against") = 5 Then
                                chkIsVat.Enabled = False
                            End If
                            ''If ds.Tables("SelPI").Rows(0)("Against") = 1 Or ds.Tables("SelPI").Rows(0)("Against") = 2 Then

                            ''    cboStockPoint.Enabled = True
                            ''Else
                            ''cboStockPoint.Enabled = False
                            ''End If
                            If ds.Tables("SelPI").Rows(0)("Against") = 1 Then
                                'txtReference.Enabled = False
                                pnlFOURTHLEVEL.Style.Add("display", "table-cell")
                                ScriptManager1.SetFocus(ExecutiveSearch.FindControl("txtsearch"))
                            Else
                                'txtReference.Enabled = True
                                pnlFOURTHLEVEL.Style.Add("display", "none")
                                ScriptManager1.SetFocus(txtReference)
                            End If

                            If ds.Tables("SelPI").Rows(0)("Against") = 4 Then
                                pLabour.Style.Add("display", "table-cell")
                            Else
                                pLabour.Style.Add("display", "none")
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
                                Me.ClientScript.RegisterStartupScript(Me.GetType, "lock", "<script language='javascript'>fnlock();</script>")
                            End If
                        End If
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
                            ''If Not IsDBNull(ds.Tables("OLSoMasDet1").Rows(0)("InvoiceType")) Then
                            ''    cboInvoiceType.SelectedValue = ds.Tables("OLSoMasDet1").Rows(0)("InvoiceType")
                            ''    cboInvoiceType.Enabled = False
                            ''End If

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

            Session("sessionQuery") = " tmPI.branchid=" & Session("branchid") & " and tmPI.year=" & Session("FinYear")
            LastVoucherNo(sender, e)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Private Sub LastVoucherNo(ByVal sender As Object, ByVal e As EventArgs)
        ' getting previous invoice number
        Dim strPreParam As String = ""
        Dim dsPerInvNo As New DataSet
        strPreParam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidbranch.Value, 1)
        ''strPreParam &= dbac.fn_concat("VoucherTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, cboSaleType.SelectedValue, 1)
        strPreParam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidpyear.Value, 0)
        dsPerInvNo = dbac.fn_sp_DataSetTblNm("USP_20170_S_GetPrevProInvNo", strPreParam, "SelPrevInv")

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

            'If (ds.Tables("ModulesUserRights1").Rows.Count = 0 And ds.Tables("ModulesUserRights2").Rows.Count = 0) Then
            '    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            'End If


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


            'If (HidRights.Value.Trim = "") Then
            If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet() ' assigning module id to dbaccess
        dbac.ModuleId = ModuleRights.ModuleEnumtype.PROFORMAINVOICE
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
            sb_FocusCbo("cboTax")
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Private Sub ReCalculateTax() ' this function will be called if user changes vat to tax or vice versa

        Try
            Dim dt As DataTable, intCnt As Integer, bolModified As Boolean = False

            dt = CType(Session("SessProfInv" + "_" + hidGID.Value), DataTable)


            If chkIsVat.Checked = True Then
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
            Else
                Dim ds2 As New DataSet
                Dim strparam2 As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboTax.SelectedValue, 0)
                ds2 = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam2, "Tax")
                If Not ds2 Is Nothing Then
                    If ds2.Tables("Tax").Rows.Count > 0 Then
                        For intCnt = 0 To dt.Rows.Count - 1
                            If Not IsDBNull(dt.Rows(intCnt)("fixedrate")) Then
                                dt.Rows(intCnt)("Rate") = dt.Rows(intCnt)("fixedrate") / CDbl((1 + (ds2.Tables("Tax").Rows(0)("Tax") / 100)))
                                dt.Rows(intCnt)("SaleRate") = dt.Rows(intCnt)("Rate") - ((dt.Rows(intCnt)("Rate") / 100) * dt.Rows(intCnt)("IDisPer")) - ((dt.Rows(intCnt)("Rate") / 100) * dt.Rows(intCnt)("CDisPer"))
                                dt.Rows(intCnt)("Amount") = dt.Rows(intCnt)("SaleRate") * dt.Rows(intCnt)("Qty")
                                dt.Rows(intCnt)("ICURRENT_AMD") = "U"
                                dt.AcceptChanges()
                                bolModified = True
                            End If
                        Next
                    End If
                End If
            End If

            Session("SessProfInv" + "_" + hidGID.Value) = dt

            FIFTHLEVEL.loadDropdown()
            If bolModified Then Me.THIRDLEVEL.gridFill()
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
   
    Protected Sub hidBAChange_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidBAChange.ValueChanged

        ' this sub will be called when the user changes against drop down

        Try
            Dim gv As GridView, obj As Object

            ' invoice main grid is reset here

            Dim dt As System.Data.DataTable
            dt = CType(Session("SessProfInv" + "_" + hidGID.Value), System.Data.DataTable)
            dt.Rows.Clear()
            Session("SessProfInv" + "_" + hidGID.Value) = dt

            obj = THIRDLEVEL.FindControl("SECONDLEVEL")
            obj.bolHeaderFlag = False
            obj.GridView_DataBind()
            obj.GridHeader()
            gv = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            gv.FooterRow.Visible = False
            gv.Rows(0).Visible = False

            ' labour charges grid is cleared here

            Dim dtInvoiceTax As New DataTable
            If Not (Session("ProInvTax" + "_" + hidGID.Value) Is Nothing) Then
                dtInvoiceTax = CType(Session("ProInvTax" + "_" + hidGID.Value), DataTable)
                dtInvoiceTax.Rows.Clear()
                dtInvoiceTax.AcceptChanges()
                Session("ProInvTax" + "_" + hidGID.Value) = dtInvoiceTax
                gvtax.DataSource = dtInvoiceTax
                'gvtax.Visible = False
                gvtax.DataBind()
                pnlTax.Update()
            End If

            Dim dtLC As DataTable
            dtLC = CType(Session("ProInvLabChg" + "_" + hidGID.Value), DataTable)
            dtLC.Clear()
            Session("ProInvLabChg" + "_" + hidGID.Value) = dtLC

            Dim pi As New Grid_Invoices
            'pi.GetParentObj(Me.THIRDLEVEL)
            'pi.HideCol(gv)
            Me.THIRDLEVEL.gridFill()


            If cboBillAgainst.SelectedValue = "4" Then
                pi.FillLaborCharge() ' to fill labour charges static grid
            ElseIf cboBillAgainst.SelectedValue = "1" Or cboBillAgainst.SelectedValue = "6" Then
                obj = FOURTHLEVEL.FindControl("SECONDLEVEL")             ' to reset labour charges entry grid
                obj.bolHeaderFlag = False
                obj.GridView_DataBind()
                obj.GridHeader()
                gv = CType(obj.FindControl("GV_IdeaGrid"), GridView)
                gv.FooterRow.Visible = False
                gv.Rows(0).Visible = False
            End If


            Dim dtOt As DataTable
            dtOt = CType(Session("DT_OthChargeProf" + "_" + hidGID.Value), DataTable)
            dtOt.Clear()
            Session("DT_OthChargeProf" + "_" + hidGID.Value) = dtOt

            obj = FIFTHLEVEL.FindControl("SECONDLEVEL") ' resetting other charges grid
            obj.bolHeaderFlag = False
            obj.GridView_DataBind()
            obj.GridHeader()
            gv = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            gv.FooterRow.Visible = False
            gv.Rows(0).Visible = False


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
            'pnlTax.Update()
            'pnlOTherCharges.Update()
            'pnlGridTotal.Update()
            UpdatePanelSecond.Update()
            If hidcount.Value = 0 Then
                hidcount.Value = 1
                hidBAChange_ValueChanged(sender, e)
            End If
            hidcount.Value = 0
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_loadGrid(ByVal sender As Object, ByVal e As EventArgs) Handles hidGridFill.ValueChanged
        Me.THIRDLEVEL.gridFill() ' calling the grid fill routine in third level when the grid is loaded from popup
        FIFTHLEVEL.loadDropdown()
        If cboBillAgainst.SelectedValue = "2" Then
            SOExecutiveFill()
        End If

    End Sub
    Private Sub SOExecutiveFill()
        Dim dtPurBill As DataTable = CType(HttpContext.Current.Session("SessProfInv" + "_" + hidGID.Value), DataTable)
        Dim SaleOrderID As String = ""
        If cboBillAgainst.SelectedValue = "2" Then
            If Not dtPurBill Is Nothing Then
                If dtPurBill.Rows.Count > 0 Then
                    For inti = 0 To dtPurBill.Rows.Count - 1
                        SaleOrderID = dtPurBill.Rows(inti)("ID")
                    Next
                End If
            End If
        End If

        If SaleOrderID <> "" Then
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrNme As New ArrayList
            Dim strParam As String = ""

            strParam = dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, SaleOrderID, 0)
            astrData.Add(strParam)
            astrSql.Add("SP_20379_S_SOExeDetails")
            astrNme.Add("SoExe")

            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
            If Not ds Is Nothing Then
                If ds.Tables.Count > 0 Then
                    If ds.Tables("SoExe").Rows.Count > 0 Then
                        txtDeliveryAddress.Text = ds.Tables("SoExe").Rows(0)("DeliveryAddress")
                        uplDelAddress.Update()
                        If ds.Tables("SoExe").Rows(0)("ExecutiveID") > "0" Then
                            ExecutiveSearch.UsrCtrlValue = ds.Tables("SoExe").Rows(0)("ExecutiveID")
                            ExecutiveSearch.UsrCtrlText = ds.Tables("SoExe").Rows(0)("Executive")
                            ExecutiveSearch.UsrCtrl_AcceptChanges()
                            uplExecutive.Update()
                            btnSalesNew.Text = "View"
                            uplbtnnew.Update()
                        End If
                        txt_ExeMobile.Text = ds.Tables("SoExe").Rows(0)("Mobile")
                        uplExemob.Update()
                    End If
                End If
            End If
        End If
    End Sub
    Protected Sub customerselected_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs)

        ' this subroutine will be called when customer is changed

        Try
            If cboBillAgainst.SelectedValue <> "1" Then
                hidBAChange_ValueChanged(sender, e)
                Exit Sub
            End If

            Me.ClientScript.RegisterStartupScript(Me.GetType, "clearboxes", "<script language='javascript'>clearboxes();</script>")

            Dim dt As DataTable = CType(Session("SessProfInv" + "_" + hidGID.Value), System.Data.DataTable)
            Dim dr As DataRow, bolmodified As Boolean = False

            For Each dr In dt.Rows

                Dim strparam As String, ds3 As DataSet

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
                        If chkIsVat.Checked = True Then
                            dr("Rate") = ds3.Tables(0).Rows(0)("fixedrate") / CDbl((1 + (ds3.Tables(0).Rows(0)("TaxPercent") / 100)))
                        Else
                            Dim ds4 As New DataSet
                            Dim strparam2 As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboTax.SelectedValue, 0)
                            ds4 = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam2, "Tax")
                            If Not ds4 Is Nothing Then
                                If ds4.Tables("Tax").Rows.Count > 0 Then
                                    dr("Rate") = ds3.Tables(0).Rows(0)("fixedrate") / CDbl((1 + (ds4.Tables("Tax").Rows(0)("Tax") / 100)))
                                    taxpercent.Value = ds4.Tables("Tax").Rows(0)("Tax")
                                    pnlHidden.Update()
                                End If
                            End If
                        End If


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
            Dim obj As Object
            If bolmodified Then
                Session("SessProfInv" + "_" + hidGID.Value) = dt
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

            hidCustomerStateID.Value = 0
            hidCountryID.Value = 1
            hidCustomerGST.Value = 0
            chkisGST.Checked = True
            chkisGST.Enabled = True
            pnlisGST.Update()

            txtVNO.Text = ""
            txtAddress.Text = ""

            chkIsVat.Enabled = False
            chkIsVat.Checked = False
            pnlISVat.Update()

            cboTax.Enabled = False
            cboTax.SelectedValue = "-1"

            FIFTHLEVEL.Visible = True
            pnlOTherCharges.Update()
            FOURTHLEVEL.Visible = True
            upnlLabFour.Update()
            'clearing invoice flag for form reset
            Session("Proinvoiceflag") = Nothing

            ' resetting ither charges grid

            dt = CType(Session("DT_OthChargeProf" + "_" + hidGID.Value), System.Data.DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("DT_OthChargeProf" + "_" + hidGID.Value) = dt
            hidBAChange_ValueChanged(sender, e)
            hidcount.Value = 0
            Dim dtProformaInvoiceTax As New DataTable
            If Not (Session("ProInvTax" + "_" + hidGID.Value) Is Nothing) Then
                dtProformaInvoiceTax = CType(Session("ProInvTax" + "_" + hidGID.Value), DataTable)
                dtProformaInvoiceTax.Rows.Clear()
                dtProformaInvoiceTax.AcceptChanges()
                Session("ProInvTax" + "_" + hidGID.Value) = dtProformaInvoiceTax
            End If
            gvtax.DataSource = dtProformaInvoiceTax
            gvtax.DataBind()
            pnlTax.Update()


            Dim obj As Object



            'updating other charges update panel
            pnlOTherCharges.Update()

            ' resetting branch year and date hidden fields
            hidbranch.Value = Session("BranchID")
            hidpyear.Value = Session("FinYear")
            txtDate.Text = dbac.fn_LocalDt(Session("timeoffset"))
            hidDate.Value = dbac.fn_LocalDt(Session("timeoffset"))



            'if customer search list control is disabled then enabling
            usrctrlCustomer.UsrCtrlEnabled = True
            usrctrlCustomer.UsrCtrl_AcceptChanges()

            're-enabling Against dropdown / Form17 (they get disabled when a saved record is viewed)
            cboBillAgainst.Enabled = True
            chkForm17.Enabled = True



            obj = THIRDLEVEL.FindControl("SECONDLEVEL")


            'resetting main grid buttons


            Dim btnadd As Button = CType(obj.FindControl("GridView_btnAdd"), Button)
            Dim btnUpdate As Button = CType(obj.FindControl("GridView_btnUpdate"), Button)
            Dim btnClear As Button = CType(obj.FindControl("btnClear"), Button)


            btnadd.Visible = True
            btnUpdate.Visible = False
            btnClear.Visible = True

            btnMail.Style.Add("display", "none")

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

            pnlHidden.Update()
            UpdatePanelCtrl.Update()

            ScriptManager1.SetFocus(usrctrlCustomer.FindControl("txtsearch"))


            FIFTHLEVEL.loadDropdown()
            LastVoucherNo(sender, e)

            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrNme As New ArrayList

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

            'GSTBillType Enabled Based on aoptions Umai 16-Feb-2018
            astrSql.Add("SP_20363_S_GSTSchemeEnabledOption")
            astrData.Add("")
            astrNme.Add("GstBillType")

            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)


            hidservicetaxpercent.Value = ds.Tables("SelSTP1").Rows(0)("Value")
            hidswacchtaxpercent.Value = ds.Tables("SelSBTP2").Rows(0)("Value")
            hidkrishitaxpercent.Value = ds.Tables("SelKKTP2").Rows(0)("Value")

            'GST Date Applicable From Umai 23-Jun-2017
            hidGSTApplicableDate.Value = ds.Tables("GSTApplicable").Rows(0)("GSTApplicable")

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

            If chkisGST.Checked = True Then
                pnlFOURTHLEVEL.Style.Add("display", "none") 'Labour Charge Not Needed for GST
                FOURTHLEVEL.Visible = False
                upnlLabFour.Update()
            End If

            'refresh header region so re-enabled Against dropdown / Form17 render
            UpdatePanelSecond.Update()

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
                    drtot = dttot.NewRow
                    drtot("Description") = "Total KrishiKCess Tax Amount"
                    drtot("Amount") = "0.00"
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

    Protected Sub hid_GSTBillType_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hid_GSTBillType.ValueChanged
        Try
            If cboGSTBillType.SelectedValue <> 1 Then
                If Not Session("ProInvTax" + "_" + hidGID.Value) Is Nothing Then
                    dt = CType(Session("ProInvTax" + "_" + hidGID.Value), System.Data.DataTable)
                    'dt.Rows.Clear()
                    'dt.AcceptChanges()
                    'Session("ProInvTax") = dt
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
                'gvtax.DataSource = Session("ProInvTax")
                'gvtax.DataBind()
                'pnlTax.Update()
            End If

            THIRDLEVEL.gridFill()
            FIFTHLEVEL.gridFill()

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub HidCustomerChange_ValueChanged(sender As Object, e As EventArgs) Handles HidCustomerChange.ValueChanged
        Try
            If cboBillAgainst.SelectedValue = 1 Then
                Dim dtPurBill As New DataTable
                Dim GID As String = hidGID.Value
                dtPurBill = CType(HttpContext.Current.Session("SessProfInv" + "_" + GID), DataTable)
                Dim intSameState As Integer
                Dim dtOtherChgTax As DataTable = CType(HttpContext.Current.Session("DT_OthChargeProf" + "_" + GID), DataTable)

                Dim dt As New DataTable
                Dim dtSess As New DataTable
                Dim dr As DataRow
                Dim intcnt As Int16 = 0
                Dim decAmt As Decimal
                Dim Col As New Collection

                If (cboGSTBillType.SelectedValue = 1 Or cboGSTBillType.SelectedValue = 3 Or cboGSTBillType.SelectedValue = 5) Then
                    dt.Columns.Add("TaxType", GetType(String))
                    dt.Columns.Add("%", GetType(Decimal))
                    dt.Columns.Add("Ass.Value", GetType(Decimal))
                    dt.Columns.Add("Amount", GetType(Decimal))
                    dt.Columns.Add("TaxID", GetType(Integer))
                    dt.Columns.Add("TaxTypeID", GetType(Integer))
                    dt.Columns.Add("ProformaInvoiceTaxID", GetType(Integer))
                    dt.Columns.Add("ICURRENT_AMD", GetType(Char))

                    If hidpb.Value <> "0" Then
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

                            Dim Dv() As Data.DataRow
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
                                Dim DvOther() As Data.DataRow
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

                            Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("ProInvTax" + "_" + GID), DataTable)
                            Dim intj As Integer
                            If Not dtPurBillTax Is Nothing Then

                                For intj = 0 To dtPurBillTax.Rows.Count - 1
                                    If Col.Contains(CStr(dtPurBillTax.Rows(intj)("TaxID"))) = False Then
                                        dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                        dtPurBillTax.AcceptChanges()
                                    Else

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
                                    Dim DvTaxAdd() As Data.DataRow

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
                                            dr("ProformaInvoiceTaxID") = 0
                                            dr("ICURRENT_AMD") = "I"
                                            dtPurBillTax.Rows.Add(dr)
                                            dtPurBillTax.AcceptChanges()
                                        End If
                                    Next

                                Next

                                dt = dtPurBillTax
                                HttpContext.Current.Session("ProInvTax" + "_" + GID) = dtPurBillTax
                            Else
                                taxLoadtext()
                            End If
                        Else
                            If chkIsVat.Checked = True Then

                                Dim Dv() As Data.DataRow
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
                                    Dim DvOther() As Data.DataRow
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

                                Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("ProInvTax" + "_" + GID), DataTable)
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
                                        Dim DvTaxAdd() As Data.DataRow


                                        DvTaxAdd = dtPurBillTax.Select("TaxID=" & CInt(strSplit(2).ToString) & "And TaxTypeid =4")

                                        If DvTaxAdd.Length = 0 Then
                                            dr = dtPurBillTax.NewRow
                                            dr("%") = Format(Math.Round(CDec(strSplit(1).ToString), 2), "F")
                                            dr("Ass.Value") = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                                            dr("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), 2), "F")
                                            dr("TaxID") = CInt(strSplit(2).ToString)
                                            dr("TaxType") = ModuleEnum.GSTEnum.IsVat.ToString
                                            dr("TaxTypeID") = ModuleEnum.GSTEnum.IsVat
                                            dr("ProformaInvoiceTaxID") = 0
                                            dr("ICURRENT_AMD") = "I"
                                            dtPurBillTax.Rows.Add(dr)
                                            dtPurBillTax.AcceptChanges()
                                        End If

                                    Next

                                    dt = dtPurBillTax
                                    HttpContext.Current.Session("ProInvTax" + "_" + GID) = dtPurBillTax
                                Else
                                    taxLoadtext()
                                End If

                            Else

                                If cboTax.SelectedValue <> "-1" Then

                                    Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("ProInvTax" + "_" + GID), DataTable)
                                    Dim intj As Integer
                                    If Not dtPurBillTax Is Nothing Then


                                        For intj = 0 To dtPurBillTax.Rows.Count - 1
                                            dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                            dtPurBillTax.AcceptChanges()
                                        Next

                                        Dim Dv() As DataRow
                                        Dv = dtPurBill.Select("ICURRENT_AMD<>'D'")

                                        For intcnt = 0 To Dv.Length - 1
                                            If Not IsDBNull(Dv(intcnt)("Amount")) Then
                                                decAmt = decAmt + Dv(intcnt)("Amount")
                                            End If
                                        Next

                                        'Other Charges Grid
                                        If Not dtOtherChgTax Is Nothing Then
                                            Dim DvOther() As Data.DataRow
                                            DvOther = dbac.fn_UpdateDetail_Dt_DX(dtOtherChgTax)
                                            For intcnt = 0 To DvOther.Length - 1
                                                Dim strTaxID() As String = DvOther(intcnt)("Tax_Id").ToString.Split("/")

                                                If strTaxID(0) <> "-1" Then
                                                    If Not IsDBNull(DvOther(intcnt)("OtherAmount")) Then
                                                        decAmt = decAmt + DvOther(intcnt)("OtherAmount")
                                                    End If
                                                End If
                                            Next
                                        End If


                                        dr = dtPurBillTax.NewRow
                                        Dim ds As New DataSet
                                        Dim strparam As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboTax.SelectedValue, 0)
                                        ds = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")

                                        dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                                        dr("Ass.Value") = Format(Math.Round(decAmt, 2), "F")
                                        dr("Amount") = Format(Math.Round(((decAmt / 100) * dr("%")), 2), "F")
                                        dr("TaxID") = cboTax.SelectedValue
                                        dr("TaxType") = ModuleEnum.GSTEnum.NonVat.ToString
                                        dr("TaxTypeID") = ModuleEnum.GSTEnum.NonVat
                                        dr("ProformaInvoiceTaxID") = 0
                                        dr("ICURRENT_AMD") = "I"
                                        dtPurBillTax.Rows.Add(dr)
                                        dtPurBillTax.AcceptChanges()
                                        HttpContext.Current.Session("ProInvTax" + "_" + GID) = dtPurBillTax
                                        dt = dtPurBillTax
                                    Else
                                        taxLoadtext()
                                    End If
                                End If
                            End If
                        End If
                    Else
                        taxLoadtext()
                        dt = HttpContext.Current.Session("ProInvTax" + "_" + GID)
                    End If

                    Dim DVFin As DataView
                    DVFin = dt.DefaultView
                    DVFin.RowFilter = "ICURRENT_AMD='I' OR ICURRENT_AMD='U'"
                    '  Dim upnltaxsum As UpdatePanel = CType(ParentObj.Parent.FindControl("upnltaxsum"), UpdatePanel)
                    '  Dim pnltaxsum As Panel = CType(ParentObj.Parent.FindControl("pnltaxsum"), Panel)
                    If DVFin.Count > 0 Then
                        pnltaxsum.Style.Add("display", "table-cell")
                        upnltaxsum.Update()
                    Else
                        pnltaxsum.Style.Add("display", "none")
                        upnltaxsum.Update()
                    End If
                    gvtax.DataSource = DVFin
                    gvtax.DataBind()
                    pnlTax.Update()
                Else
                    dt = HttpContext.Current.Session("ProInvTax" + "_" + hidGID.Value)
                    If dt.Rows.Count > 0 Then
                        For k As Integer = 0 To dt.Rows.Count - 1
                            dt.Rows(k)("ICURRENT_AMD") = "D"
                        Next
                        dt.AcceptChanges()

                    End If
                    HttpContext.Current.Session("ProInvTax" + "_" + hidGID.Value) = dt
                    gvtax.DataSource = Nothing
                    gvtax.DataBind()
                    pnlTax.Update()
                End If
                CalculateTotals()
            End If
        Catch ex As Exception
            ' CType(ParentObj.Parent.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Public Sub CalculateTotals()

        Try
            Dim intSameState As Integer
            Dim dblTaxOtherCharge As Double = 0

            Dim GID As String = hidGID.Value
            If CInt(hidCustomerStateID.Value) = CInt(HttpContext.Current.Session("BranchStateID")) Then
                intSameState = 2
            Else
                intSameState = 1
            End If


            LoadServiceTaxPercent()

            Dim dbltotothamt As Double, totalamt As Double, totaltaxamt As Double, j As Integer
            Dim dt As DataTable = CType(HttpContext.Current.Session("SessProfInv" + "_" + GID), System.Data.DataTable)
            Dim Dvaq() As Data.DataRow

           
            Dim dttax As DataTable = CType(HttpContext.Current.Session("ProInvTax" + "_" + GID), System.Data.DataTable)

            If Not HttpContext.Current.Session("SessProfInv" + "_" + GID) Is Nothing Then
                Dvaq = dt.Select("ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")

                For j = 0 To Dvaq.Length - 1
                    totalamt += Dvaq(j)("Amount")
                Next
            End If


            If Not HttpContext.Current.Session("ProInvTax" + "_" + GID) Is Nothing Then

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
            dtother = CType(HttpContext.Current.Session("DT_OthChargeProf" + "_" + GID), System.Data.DataTable)

            If (Not HttpContext.Current.Session("DT_OthChargeProf" + "_" + GID) Is Nothing) Then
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

            Dim dtlcg As System.Data.DataTable
            dtlcg = CType(HttpContext.Current.Session("ProInvLabChg" + "_" + hidGID.Value), System.Data.DataTable)
            Dim totalSeramt As Decimal, totalSerTaxAmt As Decimal, totalSBCTaxAmt As Decimal, totalKKCTaxAmt As Decimal

            If (Not HttpContext.Current.Session("ProInvLabChg" + "_" + hidGID.Value) Is Nothing) Then
                Dvaq = dtlcg.Select("ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
                For intj = 0 To Dvaq.Length - 1
                    totalSeramt += CDbl(Dvaq(intj)("Amount_Item"))
                    totalSerTaxAmt += CDbl(Dvaq(intj)("Amount_Tax"))
                    totalSBCTaxAmt += CDbl(Dvaq(intj)("SwachhB_Cess_Amount"))
                    totalKKCTaxAmt += CDbl(Dvaq(intj)("KrishiK_Cess_Amount"))
                Next
                ' Dim lblLabour As Label = CType(ParentObj.Parent.FindControl("lblLabour"), Label)
                '  Dim pnllblLabour As UpdatePanel = CType(ParentObj.Parent.FindControl("pnllblLabour"), UpdatePanel)

                If Dvaq.Length > 0 Then
                    lblLabour.Style.Add("display", "table-cell")
                Else
                    lblLabour.Style.Add("display", "none")
                End If

                pnllblLabour.Update()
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


            If cboBillAgainst.SelectedValue = "4" Or cboBillAgainst.SelectedValue = "1" Or cboBillAgainst.SelectedValue = "5" Or cboBillAgainst.SelectedValue = "6" Then
                drtot = dttot.NewRow
                drtot("Description") = "Total Labour Charges"
                drtot("Amount") = Format(totalSeramt, "F")
                dttot.Rows.Add(drtot)

                '     Dim hidservicetaxyesno As HiddenField = CType(ParentObj.Parent.FindControl("hidservicetaxyesno"), HiddenField)

                If hidservicetaxyesno.Value = "yes" Then
                    drtot = dttot.NewRow
                    drtot("Description") = "Total Service Tax Amount"
                    drtot("Amount") = Format(totalSerTaxAmt, "F")
                    dttot.Rows.Add(drtot)
                    drtot = dttot.NewRow
                    drtot("Description") = "Total SwachhBCess Tax Amount"
                    drtot("Amount") = Format(totalSBCTaxAmt, "F")
                    dttot.Rows.Add(drtot)
                    drtot = dttot.NewRow
                    drtot("Description") = "Total KrishKCess Tax Amount"
                    drtot("Amount") = Format(totalKKCTaxAmt, "F")
                    dttot.Rows.Add(drtot)
                End If
            End If

            Dim dbltamt As Double = 0
            dbltamt = Math.Round(dbltotothamt, 2) + Math.Round(totaltaxamt, 2) + Math.Round(totalamt, 2) + Math.Round(totalSeramt, 2) + Math.Round(totalSerTaxAmt, 2) + Math.Round(totalSBCTaxAmt, 2) + Math.Round(totalKKCTaxAmt, 2) + Math.Round(dblTaxOtherCharge, 2)

            drtot = dttot.NewRow
            drtot("Description") = "Sub Total Amount"
            drtot("Amount") = Format(dbltamt, "F")
            dttot.Rows.Add(drtot)
            Dim tot As Decimal = Format(dbltamt, "F")
            drtot = dttot.NewRow
            drtot("Description") = "Round Off"
            Dim strTot As String = CStr(tot)
            Dim strTotSplit() As String = strTot.Split(".")
            If strTotSplit.Length > 1 Then
                If CDbl(strTotSplit(1)) >= 50 Then
                    drtot("Amount") = Format(Math.Ceiling(tot) - (tot), "F")
                Else
                    drtot("Amount") = Format(Math.Floor(tot) - (tot), "F")
                End If
            Else
                drtot("Amount") = 0
            End If
            dttot.Rows.Add(drtot)
            drtot = dttot.NewRow
            drtot("Description") = "Grand Total Amount"
            If strTotSplit.Length > 1 Then
                If CDbl(strTotSplit(1)) >= 50 Then
                    drtot("Amount") = Format(Math.Ceiling(tot), "F")
                Else
                    drtot("Amount") = Format(Math.Floor(tot), "F")
                End If
            Else
                drtot("Amount") = Format(tot, "F")
            End If

            dttot.Rows.Add(drtot)
            dttot.AcceptChanges()
            gvtotal.DataSource = dttot
            gvtotal.DataBind()
            pnlGridTotal.Update()

        Catch ex As Exception

        End Try
    End Sub

   


    Public Sub taxLoadtext()

        Dim GID As String = hidGID.Value
        Dim dtPurBill As New DataTable
       
        dtPurBill = CType(HttpContext.Current.Session("SessProfInv" + "_" + hidGID.Value), DataTable)
       
        Dim dtOtherChgTax As DataTable = CType(HttpContext.Current.Session("DT_OthChargeProf" + "_" + hidGID.Value), DataTable)

        Dim intSameState As Integer

        Dim dt As New DataTable
        Dim dtSess As New DataTable
        Dim dr As DataRow
        Dim intcnt As Int16 = 0
        Dim decAmt As Decimal
        Dim Col As New Collection

        dt.Columns.Add("TaxType", GetType(String))
        dt.Columns.Add("%", GetType(Decimal))
        dt.Columns.Add("Ass.Value", GetType(Decimal))
        dt.Columns.Add("Amount", GetType(Decimal))
        dt.Columns.Add("TaxID", GetType(Integer))
        dt.Columns.Add("TaxTypeID", GetType(Integer))
        dt.Columns.Add("ProformaInvoiceTaxID", GetType(Integer))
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
                Dim DvOther() As Data.DataRow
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
                    dr("ProformaInvoiceTaxID") = 0
                    dr("ICURRENT_AMD") = "I"
                    dt.Rows.Add(dr)
                    dt.AcceptChanges()
                Next
            Next
            HttpContext.Current.Session("ProInvTax" + "_" + GID) = dt
        Else
            If chkIsVat.Checked = True Then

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
                    Dim DvOther() As Data.DataRow
                    DvOther = dtOtherChgTax.Select("ICURRENT_AMD<>'X'")
                    For intcnt = 0 To DvOther.Length - 1
                        Dim strTaxID() As String = DvOther(intcnt)("Tax_Id").ToString.Split("/")

                        If strTaxID(0) <> "-1" Then
                            If Not IsDBNull(DvOther(intcnt)("OtherAmount")) Then
                                decAmt = decAmt + DvOther(intcnt)("OtherAmount")
                            End If
                        End If
                    Next
                End If

                dt.Rows.Clear()
                For intcnt = 1 To Col.Count
                    dr = dt.NewRow
                    Dim strItem As String = Col.Item(intcnt).ToString
                    Dim strSplit As String() = strItem.Split("~")
                    dr("%") = CDec(strSplit(1).ToString)
                    dr("TaxType") = ModuleEnum.GSTEnum.IsVat.ToString
                    dr("TaxTypeID") = ModuleEnum.GSTEnum.IsVat
                    dr("Ass.Value") = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                    dr("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), 2), "F")
                    dr("TaxID") = CInt(strSplit(2).ToString)
                    dr("ProformaInvoiceTaxID") = 0
                    dr("ICURRENT_AMD") = "I"
                    dt.Rows.Add(dr)
                    dt.AcceptChanges()
                Next

                HttpContext.Current.Session("ProInvTax" + "_" + GID) = dt

            Else

                If cboTax.SelectedValue <> "-1" Then

                    For intcnt = 0 To dtPurBill.Rows.Count - 1
                        If Not IsDBNull(dtPurBill.Rows(intcnt)("Amount")) Then
                            decAmt = decAmt + dtPurBill.Rows(intcnt)("Amount")
                        End If
                    Next

                    If Not dtOtherChgTax Is Nothing Then
                        Dim DvOther() As Data.DataRow
                        DvOther = dtOtherChgTax.Select("ICURRENT_AMD<>'X'")
                        For intcnt = 0 To DvOther.Length - 1
                            Dim strTaxID() As String = DvOther(intcnt)("Tax_Id").ToString.Split("/")

                            If strTaxID(0) <> "-1" Then
                                If Not IsDBNull(DvOther(intcnt)("OtherAmount")) Then
                                    decAmt = decAmt + DvOther(intcnt)("OtherAmount")
                                End If
                            End If
                        Next
                    End If


                    dt.Rows.Clear()
                    dr = dt.NewRow
                    Dim ds As New DataSet
                    Dim strparam As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboTax.SelectedValue, 0)
                    ds = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")

                    dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                    dr("TaxType") = ModuleEnum.GSTEnum.NonVat.ToString
                    dr("TaxTypeID") = ModuleEnum.GSTEnum.NonVat
                    dr("Ass.Value") = decAmt
                    dr("Amount") = ((decAmt / 100) * dr("%"))
                    dr("TaxID") = cboTax.SelectedValue
                    dr("ProformaInvoiceTaxID") = 0
                    dr("ICURRENT_AMD") = "I"
                    dt.Rows.Add(dr)
                    dt.AcceptChanges()
                    HttpContext.Current.Session("ProInvTax" + "_" + GID) = dt
                End If
            End If
        End If
    End Sub


    Public Sub LoadServiceTaxPercent()
        Try
            ''   Dim sp As HiddenField = CType(ParentObj.Parent.FindControl("hidservicetaxpercent"), HiddenField)
            'Dim obj As Object, FLEVEL As Object
            'FLEVEL = ParentObj.Parent.FindControl("FOURTHLEVEL")
            'obj = FLEVEL.FindControl("SECONDLEVEL")
            'Dim GVIdeaGrid2 As GridView
            'GVIdeaGrid2 = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            'If Not GVIdeaGrid2.HeaderRow Is Nothing Then
            '    Dim headerRow2 As GridViewRow = GVIdeaGrid2.HeaderRow
            '    'Dim lblsp As Label = headerRow2.Cells(4).Controls(0)
            '    'Nathan 3-Mar-2009
            '    'lblsp.Text = "Service Tax @ " & sp.Value & "%"
            'End If
        Catch ex As Exception
        End Try
    End Sub

End Class
