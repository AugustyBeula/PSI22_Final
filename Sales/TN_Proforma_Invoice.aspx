<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="TN_Proforma_Invoice.aspx.vb" Inherits="Sales_TN_Proforma_Invoice" Title="Proforma Invoice" %>

<%@ Register Assembly="System.Web.Extensions" Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Src="../Usr_Ctrl/FocusColoring.ascx" TagName="FocusColoring" TagPrefix="uc4" %>
<%@ Register Src="~/Usr_Ctrl/UsrCtrlProformaInvoiceOtherCharges.ascx" TagName="ProformaInvoicesOtherCharges"
    TagPrefix="uc3" %>
<%@ Register Src="../Usr_Ctrl/SessionRefresher.ascx" TagName="SessionRefresher" TagPrefix="uc1" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%--<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/InvoiceGridVer1.ascx"  %>--%>
<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Invoice.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Labour" Src="~/Usr_Ctrl/ProformaInvoiceLabourBill.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />

    <script language='javascript' src="../js/ProformaInvoice.js?ver=2.7"></script>

    <script language='javascript' src="../js/ideavalidation.js"></script>

    <script language='javascript' src="../js/calendar.js"></script>

    <script language='javascript' src="../js/calendar-en.js"></script>

    <script language='javascript' src="../js/calendar-setup.js"></script>

    <script language='javascript' src="../js/Grid_ProformaInvoice.js?v=1.5"></script>

    <script language='javascript' src="../js/UsrCtrl.js"></script>

    <script language='JavaScript' src='../js/ProformaLabourBill.js?v=1'></script>

    <script language='JavaScript' src='../js/ProformaOtherChargesGrid.js?v=1'></script>

    <!-- Global redesign CSS is in css/stylz.css (loaded by the master); this
         page-scoped sheet makes Proforma Invoice match the Sales Order redesign. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <style type="text/css">
        /* Neutralize the legacy .bor_table frame; pin the 950-wide layout table. */
        .qtn-app table.bor_table[width="950"] {
            table-layout: fixed; width: 100% !important;
            background: transparent !important; border: none !important;
            box-shadow: none !important;
            -webkit-backdrop-filter: none !important; backdrop-filter: none !important;
        }
        /* Line Items grid scrolls inside its own card, not the page. */
        .qtn-app table.qsx-gridwrap { table-layout: fixed; width: 100% !important; }
        #qsxLineBody { overflow-x: auto; overflow-y: hidden; max-width: 100%; width: 100%; }
        /* Flat solid grid headers. */
        .qtn-app .grd_head, .qtn-app td.grd_head, .qtn-app th.grd_head {
            background: #2563eb !important; background-image: none !important;
        }

        /* Header controls: shrink to fit (no overflow at higher zoom), keep
           input-groups on one line (field flexes, button stays put). */
        .qtn-app .qsx-headcard .qsx-col,
        .qtn-app .qsx-headcard .qs-form-row__ctrl,
        .qtn-app .qsx-headcard .qsx-igrp,
        .qtn-app .qsx-headcard .qsx-sl { min-width: 0; }
        .qtn-app .qsx-headcard .qs-form-row__ctrl select,
        .qtn-app .qsx-headcard .qs-form-row__ctrl input,
        .qtn-app .qsx-headcard .qs-form-row__ctrl textarea { max-width: 100%; box-sizing: border-box; }
        .qtn-app .qsx-headcard .qs-form-row__ctrl > input.txtbox,
        .qtn-app .qsx-headcard .qs-form-row__ctrl > input.txtbox_big { width: 100% !important; }
        .qtn-app .qsx-headcard .qsx-igrp { flex-wrap: nowrap; }
        .qtn-app .qsx-headcard .qsx-igrp > input.txtbox_disable { flex: 1 1 auto; min-width: 0; }
        .qtn-app .qsx-headcard .qsx-igrp > .btn,
        .qtn-app .qsx-headcard .qsx-igrp .btn,
        .qtn-app .qsx-headcard .qsx-igrp > div[id*="divdt"] { flex: 0 0 auto; }

        /* Available-New-Part-Number popup → modern modal card */
        .qtn-app .ANewPartNo {
            position: fixed !important;
            left: 50% !important; top: 50% !important; right: auto !important; bottom: auto !important;
            transform: translate(-50%, -50%);
            z-index: 10000 !important; max-width: 94vw;
        }
        .qtn-app .ANewPartNo::before {
            content: ""; position: fixed; inset: 0;
            background: rgba(15, 23, 42, .45); z-index: -1;
        }
        .qtn-app .ANewPartNo > table.bor_table {
            background: #ffffff !important; border: none !important;
            border-radius: 14px !important; box-shadow: 0 24px 60px rgba(2, 20, 60, .35) !important;
        }
        .qtn-app .ANewPartNo td.head {
            background: linear-gradient(135deg, #2563eb 0%, #3b82f6 100%) !important;
            color: #fff !important; font-weight: 600; font-size: 15px;
            padding: 13px 20px !important; border: none !important; border-radius: 14px 14px 0 0;
        }
    </style>

    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="../WebService/ProformaInvoiceService.asmx"></asp:ServiceReference>
                <asp:ServiceReference Path="../webservice/SearchList.asmx" />
            </Services>
        </asp:ScriptManager>
        <asp:HiddenField ID="hidAddXML" runat="server" Value="" />
        <asp:HiddenField ID="hidUpdateXML" runat="server" Value="" />
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="False"
            RenderMode="Inline">
            <ContentTemplate>
                <div id="qsxFitRoot"><div class="qsx-page qtn-app">
                <%-- Blue page-header card (matches the Sales Order redesign). The
                     action bar (AMDVC + Send Mail) and Last number were moved up here. --%>
                <div class="qsx-header">
                    <div class="qsx-header__left">
                        <div class="qsx-header__icon">&#129534;</div>
                        <div>
                            <div class="qs-title">Proforma Invoice</div>
                            <div class="qs-subtitle">Sales / Transaction Entry</div>
                        </div>
                    </div>
                    <div class="qsx-header__right">
                        <div class="qsx-header__actions qsx-header__actions--stack">
                            <div class="qsx-header__actions-row">
                                <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server" UpdateMode="conditional">
                                    <ContentTemplate>
                                        <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                        <input id="btnMail" class="btn" onclick="fnMail();" type="button" value="Send Mail" runat="server" width="70" />
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                        <span class="qsx-lastno" title="Previous Proforma Invoice number">
                            Last:&nbsp;
                            <asp:UpdatePanel ID="pnlprevinvno" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:Label ID="lblprevinvno" runat="server" Text="" CssClass="lbl_invoice"></asp:Label>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </span>
                    </div>
                </div>
                <table class="bor_table" cellspacing="0" cellpadding="0" width="950" align="center"
                    border="0">
                    <tbody>
                        <tr style="display:none;">
                            <td class="head">
                                Proforma Invoice
                            </td>
                        </tr>
                        <tr>
                            <td height="20">
                                <asp:UpdatePanel ID="pnlHidden" runat="server" RenderMode="Inline" ChildrenAsTriggers="False"
                                    UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:HiddenField ID="hidbranch" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidpyear" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidpb" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidcustomerid" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidOtherDelete" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="Hid_ChangeIndex" runat="server" Value="0"></asp:HiddenField>
                                        <asp:HiddenField ID="Hidvat_tax" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidqtyoverride" runat="server" Value="0"></asp:HiddenField>
                                        <asp:HiddenField ID="hidBAChange" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidGridFill" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="HidPopUp" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidreateoverride" runat="server" Value="0"></asp:HiddenField>
                                        <asp:HiddenField ID="hidMaxUomScale" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidGridFormat" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidservicetaxpercent" runat="server" Value="0"></asp:HiddenField>
                                        <asp:HiddenField ID="hidswacchtaxpercent" runat="server" Value="0"></asp:HiddenField>
                                        <asp:HiddenField ID="hidkrishitaxpercent" runat="server" Value="0"></asp:HiddenField>
                                        <asp:HiddenField ID="hidservicetaxyesno" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidDate" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="customerselected" runat="server" OnValueChanged="customerselected_ValueChanged">
                                        </asp:HiddenField>
                                        <asp:HiddenField ID="formreset" runat="server" OnValueChanged="formreset_ValueChanged">
                                        </asp:HiddenField>
                                        <asp:HiddenField ID="taxpercent" runat="server" Value="0"></asp:HiddenField>
                                        <asp:HiddenField ID="hidGridFormatLabour" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidGridFormatOC" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidPrintPrePrint" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidOnlineSaleOrder" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidOnlineSaleOrderID" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidGSTApplicableDate" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidCustomerStateID" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidCustomerGST" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hid_GSTBillType" runat="Server"></asp:HiddenField>
                                         <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidCountryID" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="HidCustomerChange" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidcount" runat="server"></asp:HiddenField>


                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <!--top-->
                        <tr>
                            <td>
                                <div class="qs-card qs-gap qsx-headcard">
                                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Header Details</div>
                                    <div class="qs-card__body">
                                    <div class="qsx-head-grid">
                                        <!--Left-->
                                        <div class="qsx-col">
                                            <div class="qsx-topgrid">
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">V.No</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:TextBox ID="txtVNO" TabIndex="1" runat="server" CssClass="txtbox_no" Width="100" ReadOnly="True"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">Date</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:UpdatePanel ID="UpdatePaneldate" runat="server" RenderMode="Inline" ChildrenAsTriggers="False" UpdateMode="Conditional">
                                                            <ContentTemplate>
                                                                <div class="qsx-igrp">
                                                                    <asp:TextBox ID="txtDate" runat="server" ReadOnly="True" CssClass="txtbox_disable" MaxLength="50" Enabled="false" BorderWidth="1px" TabIndex="2"></asp:TextBox>
                                                                    <div style="position: relative; display: inline-block;" id="divdt" runat="server">
                                                                        <button id="btndt" class="btn" type="reset" causesvalidation="false" tabindex="3" title="Pick date">&#128197;</button>
                                                                    </div>
                                                                </div>
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Customer</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <div class="qsx-igrp">
                                                        <div class="qsx-sl">
                                                            <usrctrl:SearchList ID="usrctrlCustomer" UsrCtrlListWidth="450" TabIndex="5" runat="server" ValidateJsFn="fnCustomerValidate();" ItemSelectedJsFn="fncustomerselected();" IDFieldName="CustomerID" FirstInstance="true" DelayTime="250" ContentID="ContentPlaceHolder1" MasterID="IdeatecTransaction" PmtrName="CustomerName" PmtrType="DbTypeVarChar" TextFieldName="Name" SPName="SP_CustSearch" ScriptRegistration="INLINEBLOCK" ListHeight="200" MaxLength="50" UsrCtrlWidth="288" UsrCtrlMaxLength="50" WebFunctionName="GetCustData" WebServiceName="ProformaInvoiceService"></usrctrl:SearchList>
                                                        </div>
                                                        <input id="btnSearch" class="btn" tabindex="0" onclick="fnCustomerSearch(1);" type="button" value="..." runat="server" />
                                                        <input id="btnnew" class="btn" tabindex="0" onclick="fnCustomerSearch(2);" type="button" value="New" runat="server" />
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="qs-form-row qs-form-row--top">
                                                <div class="qs-form-row__label"><span class="qs-label">Address</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:TextBox ID="txtAddress" runat="server" Enabled="false" ReadOnly="True" TextMode="multiline" Height="61" Width="288" CssClass="txtbox_bold" TabIndex="7"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="qs-form-row qs-form-row--top">
                                                <div class="qs-form-row__label"><span class="qs-label">Delivery Address</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:UpdatePanel ID="uplDelAddress" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <asp:TextBox ID="txtDeliveryAddress" runat="server" TextMode="multiline" Height="61" Width="288" CssClass="txtbox_bold" TabIndex="19"></asp:TextBox>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                            </div>
                                        </div>
                                        <!--End Left-->
                                        <!--Right-->
                                        <div class="qsx-col">
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Reference</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:TextBox ID="txtReference" TabIndex="4" runat="server" CssClass="txtbox_big" Width="226" MaxLength="50"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Sales Executive</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <div class="qsx-igrp">
                                                        <div class="qsx-sl">
                                                            <asp:UpdatePanel ID="uplExecutive" runat="server" UpdateMode="Conditional">
                                                                <ContentTemplate>
                                                                    <usrctrl:SearchList ID="ExecutiveSearch" TabIndex="8" runat="server" ItemSelectedJsFn="fnExecutiveselected();" DelayTime="250" ListHeight="200" UsrCtrlWidth="226" UsrCtrlMaxLength="50" WebFunctionName="GetExeData" WebServiceName="ProformaInvoiceService" ValidateJsFn="fnExecutiveValidate();"></usrctrl:SearchList>
                                                                </ContentTemplate>
                                                            </asp:UpdatePanel>
                                                        </div>
                                                        <input id="btnSearchExe" class="btn" tabindex="0" type="button" value="..." runat="server" />
                                                        <asp:UpdatePanel ID="uplbtnnew" runat="server" UpdateMode="Conditional">
                                                            <ContentTemplate>
                                                                <asp:Button ID="btnSalesNew" TabIndex="0" runat="server" CssClass="btn" Text="New" OnClientClick="fnopenexecutive();"></asp:Button>
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Executive Mobile No</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:UpdatePanel ID="uplExemob" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <asp:TextBox ID="txt_ExeMobile" TabIndex="4" runat="server" CssClass="txtbox" ReadOnly="true" Enabled="false" Width="226" MaxLength="50"></asp:TextBox>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"></div>
                                                <div class="qs-form-row__ctrl">
                                                    <div class="qsx-igrp" style="flex-wrap: wrap;">
                                                        <asp:UpdatePanel ID="pnlisGST" runat="server" RenderMode="Inline" ChildrenAsTriggers="False" UpdateMode="Conditional">
                                                            <ContentTemplate>
                                                                <asp:CheckBox ID="chkisGST" onclick="cboGST()" runat="server" CssClass="lbl_chk" TabIndex="9" Text="Is GST?"></asp:CheckBox>
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                        <asp:UpdatePanel ID="pnlISVat" runat="server" RenderMode="Inline" ChildrenAsTriggers="False" UpdateMode="Conditional">
                                                            <ContentTemplate>
                                                                <asp:CheckBox ID="chkIsVat" TabIndex="9" onclick="cbovatED()" runat="server" CssClass="lbl_chk" Text="Is Vat?" Checked="True"></asp:CheckBox>
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                        <span class="qs-label" style="margin-left:8px;">Tax</span>
                                                        <asp:DropDownList ID="cboTax" TabIndex="10" runat="server" CssClass="txtbox_big" Width="105" onchange="cbovatED()"></asp:DropDownList>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Against</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <div class="qsx-igrp qsx-against" style="flex-wrap: wrap;">
                                                        <asp:DropDownList ID="cboBillAgainst" TabIndex="11" runat="server" CssClass="txtbox" Width="105" onchange="BillAgainstChanged()"></asp:DropDownList>
                                                        <asp:CheckBox ID="chkForm17" TabIndex="12" runat="server" CssClass="lbl_chk qsx-against__form17" Text="Form17"></asp:CheckBox>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">GSTBillType</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:UpdatePanel ID="upGstBillType" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <asp:DropDownList ID="cboGSTBillType" runat="server" CssClass="txtbox" onchange="GSTBillTypeChange();" TabIndex="18" Width="200">
                                                                <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                                                                <asp:ListItem Text="Regular" Value="1"></asp:ListItem>
                                                                <asp:ListItem Text="SEZ WO Payment" Value="2"></asp:ListItem>
                                                                <asp:ListItem Text="SEZ With Payment" Value="3"></asp:ListItem>
                                                                <asp:ListItem Text="WO Tax" Value="4"></asp:ListItem>
                                                                <asp:ListItem Text="With Tax" Value="5"></asp:ListItem>
                                                            </asp:DropDownList>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                            </div>
                                        </div>
                                        <!--End Right-->
                                    </div><%-- /qsx-head-grid --%>
                                    </div><%-- /qs-card__body --%>
                                </div><%-- /qs-card Header Details --%>
                            </td>
                        </tr>
                        <!--end top-->
                        <!--middle-->
                        <tr>
                            <td>
                                <table class="qsx-gridwrap" cellspacing="0" cellpadding="0" width="950" border="0">
                                    <tbody>
                                        <!--itemgrid-->
                                        <tr>
                                            <td>
                                                <div class="qs-card qs-gap">
                                                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Line Items</div>
                                                    <div class="qs-card__body" id="qsxLineBody" style="padding: 8px; overflow-x: auto; max-width: 100%;">
                                                        <asp:UpdatePanel ID="pnlItemGrid" runat="server" UpdateMode="Conditional">
                                                            <ContentTemplate>
                                                                <asp:Panel ID="pnlTHIRDLEVEL" runat="server">
                                                                    <asp:Label ID="lblmsgdisplay" runat="server" CssClass="error_msg"></asp:Label>
                                                                    <usrctrl:GRID ID="THIRDLEVEL" runat="server"></usrctrl:GRID>
                                                                </asp:Panel>
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                    </div>
                                                </div>
                                            </td>
                                        </tr>
                                        <!--enditemgrid-->
                                        <!--labourchargesgrid-->
                                        <tr>
                                            <td>
                                                <asp:Panel ID="pLabour" runat="server">
                                                    <table cellspacing="0" cellpadding="0" width="950" border="0">
                                                        <tbody>
                                                            <tr>
                                                                <td>
                                                                    <asp:UpdatePanel ID="pnllblLabour" runat="server" RenderMode="Inline" ChildrenAsTriggers="False"
                                                                        UpdateMode="Conditional">
                                                                        <ContentTemplate>
                                                                            <asp:Label ID="lblLabour" runat="server" CssClass="lbl_gridHeading">LABOUR CHARGES</asp:Label>
                                                                        </ContentTemplate>
                                                                    </asp:UpdatePanel>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="height: 197px">
                                                                    <asp:UpdatePanel ID="pnlLabour" runat="server" UpdateMode="Conditional">
                                                                        <ContentTemplate>
                                                                            <asp:GridView ID="gvLabour" runat="server" AutoGenerateColumns="False" ShowFooter="True">
                                                                                <FooterStyle CssClass="grd_head"></FooterStyle>
                                                                                <Columns>
                                                                                    <asp:BoundField DataField="SNO" HeaderText="SNo">
                                                                                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                                                    </asp:BoundField>
                                                                                    <asp:BoundField DataField="JobNo" HeaderText="Job No"></asp:BoundField>
                                                                                    <asp:BoundField DataField="Description" HeaderText="Description">
                                                                                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                                                                    </asp:BoundField>
                                                                                    <asp:BoundField HtmlEncode="False" DataFormatString="{0:F2}" DataField="Amount" HeaderText="Fixed Amount">
                                                                                        <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle"></ItemStyle>
                                                                                    </asp:BoundField>
                                                                                    <asp:BoundField HtmlEncode="False" DataFormatString="{0:F2}" DataField="Amount_Item"
                                                                                        HeaderText="Labour Charge">
                                                                                        <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                                                        <FooterStyle HorizontalAlign="Right" VerticalAlign="Middle"></FooterStyle>
                                                                                    </asp:BoundField>
                                                                                    <asp:BoundField HtmlEncode="False" DataFormatString="{0:F2}" DataField="Amount_TaxPer"
                                                                                        HeaderText="S.Tax %">
                                                                                        <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle"></ItemStyle>
                                                                                        <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle"></HeaderStyle>
                                                                                    </asp:BoundField>
                                                                                    <asp:BoundField HtmlEncode="False" DataFormatString="{0:F2}" DataField="Amount_Tax"
                                                                                        HeaderText="S.Tax">
                                                                                        <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                                                        <FooterStyle HorizontalAlign="Right" VerticalAlign="Middle"></FooterStyle>
                                                                                    </asp:BoundField>
                                                                                    <asp:BoundField HtmlEncode="False" DataFormatString="{0:F2}" DataField="SwachhB_Cess_Per"
                                                                                        HeaderText="SBC.Tax %">
                                                                                        <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                                                        <FooterStyle HorizontalAlign="Right" VerticalAlign="Middle"></FooterStyle>
                                                                                    </asp:BoundField>
                                                                                    <asp:BoundField HtmlEncode="False" DataFormatString="{0:F2}" DataField="SwachhB_Cess_Amount"
                                                                                        HeaderText="SBC.Tax">
                                                                                        <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                                                        <FooterStyle HorizontalAlign="Right" VerticalAlign="Middle"></FooterStyle>
                                                                                    </asp:BoundField>
                                                                                    <asp:BoundField HtmlEncode="False" DataFormatString="{0:F2}" DataField="KrishiK_Cess_Per"
                                                                                        HeaderText="KKC.Tax %">
                                                                                        <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                                                        <FooterStyle HorizontalAlign="Right" VerticalAlign="Middle"></FooterStyle>
                                                                                    </asp:BoundField>
                                                                                    <asp:BoundField HtmlEncode="False" DataFormatString="{0:F2}" DataField="KrishiK_Cess_Amount"
                                                                                        HeaderText="KKC.Tax">
                                                                                        <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                                                        <FooterStyle HorizontalAlign="Right" VerticalAlign="Middle"></FooterStyle>
                                                                                    </asp:BoundField>
                                                                                    <asp:BoundField HtmlEncode="False" DataFormatString="{0:F2}" DataField="Amount" HeaderText="Total Amount">
                                                                                        <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle"></ItemStyle>
                                                                                        <FooterStyle HorizontalAlign="Right" VerticalAlign="Middle"></FooterStyle>
                                                                                    </asp:BoundField>
                                                                                </Columns>
                                                                                <RowStyle CssClass="grd_content"></RowStyle>
                                                                                <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                                                                <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                                                            </asp:GridView>
                                                                        </ContentTemplate>
                                                                    </asp:UpdatePanel>
                                                                </td>
                                                            </tr>
                                                        </tbody>
                                                    </table>
                                                </asp:Panel>
                                            </td>
                                        </tr>
                                        <!--end labourchargesgrid-->
                                        <!--labourcharges1-->
                                        <tr>
                                            <td>
                                                <asp:UpdatePanel ID="upnlLabFour" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <asp:Panel ID="pnlFOURTHLEVEL" runat="server">
                                                            <usrctrl:Labour ID="FOURTHLEVEL" runat="server"></usrctrl:Labour>
                                                        </asp:Panel>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td height="20">
                                            </td>
                                        </tr>
                                        <!--end labourcharges1-->
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                        <!--end middle-->
                        <!--middle1-->
                        <tr>
                            <td>
                                <div class="qsx-totals-grid">
                                    <!--Tax Summary-->
                                    <div class="qs-card qsx-subcard">
                                        <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Tax Summary</div>
                                        <div class="qs-card__body" style="padding: 8px; overflow-x: auto;">
                                            <asp:UpdatePanel ID="upnltaxsum" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <asp:Panel Style="display: none" ID="pnltaxsum" runat="server">TAX SUMMARY</asp:Panel>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                            <asp:UpdatePanel ID="pnlTax" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <asp:GridView ID="gvtax" runat="server" AutoGenerateColumns="False">
                                                        <RowStyle CssClass="grd_content"></RowStyle>
                                                        <Columns>
                                                            <asp:BoundField DataField="TaxType" HeaderText="TaxType" HtmlEncode="false" FooterStyle-HorizontalAlign="Left">
                                                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle"></ItemStyle>
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="Ass.Value" HeaderText="Ass.Value" HtmlEncode="false" DataFormatString="{0:F2}">
                                                                <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle"></ItemStyle>
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="%" HeaderText="Tax %" HtmlEncode="false" DataFormatString="{0:F2}">
                                                                <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle"></ItemStyle>
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="Amount" HeaderText="Amount" HtmlEncode="false" DataFormatString="{0:F2}">
                                                                <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle"></ItemStyle>
                                                            </asp:BoundField>
                                                        </Columns>
                                                        <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                                        <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                                    </asp:GridView>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </div>
                                    </div>
                                    <!--Other Charges-->
                                    <div class="qs-card qsx-subcard">
                                        <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Other Charges</div>
                                        <div class="qs-card__body" style="padding: 8px; overflow-x: auto;">
                                            <asp:UpdatePanel ID="pnlOTherCharges" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <table cellspacing="0" cellpadding="0" width="100%" border="0">
                                                        <tbody>
                                                            <tr>
                                                                <td>
                                                                    <uc3:ProformaInvoicesOtherCharges ID="FIFTHLEVEL" runat="server"></uc3:ProformaInvoicesOtherCharges>
                                                                </td>
                                                            </tr>
                                                        </tbody>
                                                    </table>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </div>
                                    </div>
                                    <!--Summary-->
                                    <div class="qs-card qsx-subcard qsx-ordercard">
                                        <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Summary</div>
                                        <div class="qs-card__body" style="padding: 8px; overflow-x: auto;">
                                            <asp:UpdatePanel ID="pnlGridTotal" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <asp:GridView ID="gvtotal" runat="server" AutoGenerateColumns="False" ShowHeader="False" CssClass="qsx-ordersummary">
                                                        <Columns>
                                                            <asp:BoundField DataField="Description" HeaderText="Description"></asp:BoundField>
                                                            <asp:BoundField DataField="Amount" HeaderText="Total Amount">
                                                                <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle"></ItemStyle>
                                                            </asp:BoundField>
                                                        </Columns>
                                                        <RowStyle CssClass="grd_content"></RowStyle>
                                                        <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                                        <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                                    </asp:GridView>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </div>
                                    </div>
                                </div><!-- /qsx-totals-grid -->
                            </td>
                        </tr>
                        <!--endmiddle1-->
                        <!--bottom-->
                        <tr>
                            <td>
                                <div class="qs-card qs-gap qsx-headcard">
                                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Remarks</div>
                                    <div class="qs-card__body">
                                    <div class="qsx-head-grid">
                                        <div class="qsx-col">
                                            <div class="qs-form-row qs-form-row--top">
                                                <div class="qs-form-row__label"><span class="qs-label">Remarks</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:TextBox ID="txtRemarks" TabIndex="76" runat="server" CssClass="txtbox" Width="290" TextMode="MultiLine" Height="40"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Prepared by</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <div class="qsx-sl">
                                                        <usrctrl:SearchList ID="Preaparedby" TabIndex="77" runat="server" ItemSelectedJsFn="" DelayTime="250" ListHeight="200" UsrCtrlWidth="226" UsrCtrlMaxLength="50" WebFunctionName="fnExecutives" WebServiceName="ProformaInvoiceService"></usrctrl:SearchList>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="qsx-col"></div>
                                    </div>
                                    </div>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:UpdatePanel ID="PnlSessrefresh" runat="server" RenderMode="Inline" ChildrenAsTriggers="False"
                                    UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <uc1:SessionRefresher ID="SessionRefresher1" runat="server" SessionPingTime="18">
                                        </uc1:SessionRefresher>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td height="15">
                            </td>
                        </tr>
                        <!--Part Number Panel-->
                        <tr>
                            <td>
                                <asp:UpdatePanel ID="upnlPartNumber" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:Panel ID="pnlPartNumber" runat="server" CssClass="ANewPartNo">
                                            <table border="0" cellpadding="0" cellspacing="0" width="410" class="bor_table">
                                                <tr>
                                                    <td class="head">
                                                        Available New Part Number
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="20">
                                                        <asp:HiddenField ID="hidNewItemID" runat="Server"></asp:HiddenField>
                                                        <asp:HiddenField ID="hidNewPartNumber" runat="Server"></asp:HiddenField>
                                                        <asp:HiddenField ID="hidOLDItemID" runat="Server"></asp:HiddenField>
                                                        <asp:HiddenField ID="hidOLDPartNumber" runat="Server"></asp:HiddenField>
                                                        <asp:HiddenField ID="hidStockFlag" runat="Server" Value="0"></asp:HiddenField>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <table border="0" cellpadding="0" cellspacing="0" width="400">
                                                            <tr>
                                                                <td width="395" align="center">
                                                                    <asp:Label ID="lblItems" runat="server" CssClass="error_msg"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td height="20">
                                                                    <asp:UpdateProgress ID="udpMsg" runat="server">
                                                                        <ProgressTemplate>
                                                                            <span class="error_msg">Inprogress...</span><img src="../images/Progress.gif" />&nbsp;
                                                                        </ProgressTemplate>
                                                                    </asp:UpdateProgress>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td width="395" align="center">
                                                                    <asp:Label ID="lblItemStock" runat="server" CssClass="msg_Green"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td height="20">
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td align="center">
                                                                    <table border="0" cellpadding="0" cellspacing="0" width="170">
                                                                        <tr>
                                                                            <td>
                                                                                <input id="btnOk" class="btn" onclick="fnPartnoSelect(1);" type="button" value="OK"
                                                                                    runat="Server" style="width: 80px;" tabindex="32" />
                                                                            </td>
                                                                            <td>
                                                                                <input id="btnCancel" class="btn" onclick="fnPartnoSelect(0);" type="button" value="Cancel"
                                                                                    runat="Server" style="width: 80px;" tabindex="33" />
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="20">
                                                    </td>
                                                </tr>
                                            </table>
                                        </asp:Panel>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <!--Part Number Panel-->
                        <tr>
                            <td height="20">
                            </td>
                        </tr>
                        <tr>
                            <td align="center">
                                <asp:Label ID="lblEmailmsg" runat="server" CssClass="alert_msg"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td height="5">
                            </td>
                        </tr>
                        <!--end bottom-->
                    </tbody>
                </table>
                </div></div><%-- /qsx-page /qsxFitRoot --%>
            </ContentTemplate>
        </asp:UpdatePanel>
        <br />
    </div>
    <uc4:FocusColoring ID="FocusColoring1" runat="server"></uc4:FocusColoring>
</asp:Content>
