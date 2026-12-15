<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_SalesInvoiceReg.aspx.vb" Inherits="Reports_RP_SalesInvoiceReg" Title="Sales Invoice Register" %>
<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="CustomerProperty" Src="~/Usr_Ctrl/UsrCtrk_CustProperty_Search.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>
    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>
    <script language='javascript' src="../js/RP_SalesInvoice.js" type="text/javascript"></script>
    <script language='javascript' src="../js/UsrCtrlCustProperty.js" type="text/javascript"></script>
    <asp:HiddenField ID="hidCurrDt" runat="server" />
    <script language='javascript' src="../js/SalesInvoicedateandNo.js" type="text/javascript"></script>

    <!-- Redesign: same look as Reports/RP_SalesOrderReg.aspx (qsx header, Filter card,
         Report card shown only while a report is loaded); field layout and Customer Property
         Search block as on Reports/RP_ProformaInvoiceReg_new.aspx.
         Original markup: RP_SalesInvoiceReg.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* report-redesign.css hides a filter card that has no PnlDateFilter panel; keep it visible.
           Suggestion lists open over the Report card below. */
        .qtn-app .qsx-filtercard { display: block !important; position: relative; z-index: 20; overflow: visible !important; }
        .qtn-app .qsx-filtercard .qs-card__body { overflow: visible !important; }
        /* Customer search box and its "..." popup button side by side; the box grows so the
           button ends at the same right edge as the other fields. */
        .qtn-app .qrg-custbtn { display: flex; align-items: center; gap: 6px; }
        .qtn-app .qrg-custbtn > div { flex: 1 1 auto; min-width: 0; }
        .qtn-app .qrg-custbtn > input.btn { flex: 0 0 auto; width: 36px !important; height: 26px; padding: 0; }
        /* Filter fields span the same width as the Customer Property Search box (853px):
           left labels start at its left edge, right fields end at its right edge, and the
           flexible third column leaves the free space between the two halves. */
        .qtn-app .prf-fgrid {
            width: 853px; max-width: 100%; margin: 0 auto;
            grid-template-columns: max-content minmax(0, 290px) 1fr minmax(0, 290px);
            justify-content: stretch;
        }
        .qtn-app .prf-fgrid > .qs-label { padding-left: 0; }
        /* Crystal report: centred in its card, scrolls sideways if wider than the card. */
        .qtn-app .qrg-crystal { display: flex; flex-direction: column; align-items: safe center; overflow-x: auto; }
        /* Report card only while a report is shown: once loaded, the viewer renders child
           elements whose IDs start with "...CRVSalesInvoiceReg_" (toolbar, pages). Before
           Search and after Clear it renders none, so the card stays hidden. */
        .qtn-app .qrg-rptcard:not(:has([id*="CRVSalesInvoiceReg_"])) { display: none; }

        /* Customer Property Search block: same blue box, steel-blue title bar. */
        .qtn-app .qrg-custprop { margin-top: 10px; }
        .qtn-app .qrg-custprop table { width: auto !important; margin-left: auto; margin-right: auto; }
        .qtn-app .qrg-custprop table[bgcolor] { min-width: 853px; border: 1px solid #7fa7d4; border-radius: 6px; overflow: hidden; }
        .qtn-app .qrg-custprop td.head {
            background: #24598c !important; color: #fff !important; text-align: center;
            font-weight: 700; font-size: 12px; letter-spacing: .3px; padding: 6px 10px; height: auto;
        }
        .qtn-app .qrg-custprop td.lbl {
            width: auto !important; text-align: right; white-space: nowrap;
            padding: 4px 8px 4px 12px !important;
        }
        .qtn-app .qrg-custprop td.lbl + td { width: auto !important; padding: 4px 4px 4px 0 !important; }
        .qtn-app .qrg-custprop td.lbl + td select { width: 200px !important; height: 26px; box-sizing: border-box; }
        .qtn-app .qrg-custprop td:not(.lbl):not(:has(*)) { padding: 0 !important; }
    </style>

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>

    <div id="qsxFitRoot">
    <div class="qsx-page qtn-app">
        <div class="qsx-header">
            <div class="qsx-header__left">
                <div class="qsx-header__icon">&#129534;</div>
                <div>
                    <div class="qs-title">Sales Invoice Register Report</div>
                    <div class="qs-subtitle">Sales / Reports</div>
                </div>
            </div>
        </div>

    <table border="0" cellpadding="0" cellspacing="0" width="100%" align="center" class="bor_table qsx-maintable">
        <tr style="display: none;">
            <td>
                <asp:HiddenField ID="hiditem" runat="server" />
                <asp:HiddenField ID="hidCustomer" runat="server" />
                <asp:HiddenField ID="hidExec" runat="server" />
                <asp:HiddenField ID="hidExecname" runat="server" />
                <asp:HiddenField ID="hidItemID" runat="server" />
                <asp:HiddenField ID="hidoption" runat="server" />
                <asp:HiddenField runat="server" ID="hidPartNumber" />
                <asp:HiddenField ID="hidCustID" runat="server" />
                <asp:HiddenField ID="hidCustName" runat="server" />
            </td>
        </tr>
        <!--Filter-->
        <tr>
            <td>
                <div class="qrg-err">
                    <asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg"></asp:Label>
                </div>
                <div class="qs-card qs-gap qsx-filtercard">
                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filter</div>
                    <div class="qs-card__body">
                        <div class="qrg-fgrid prf-fgrid">
                            <span class="qs-label">V.Date From</span>
                            <div class="qrg-date">
                                <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" width="80px"
                                    maxlength="50" borderwidth="1px" type="text" readonly="readOnly" tabindex="1" />
                                <button id="btndtfrm" type="reset" causesvalidation="false" class="btn" tabindex="2" title="Pick date">&#128197;</button>
                            </div>
                            <span class="qs-label">V.Date To</span>
                            <div class="qrg-date">
                                <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50" width="80px"
                                    enabled="false" class="txtbox_date" type="text" readonly="readOnly" tabindex="3" />
                                <button class="btn" id="btnreqdt" type="reset" causesvalidation="false" tabindex="4" title="Pick date">&#128197;</button>
                            </div>

                            <span class="qs-label">V.No From</span>
                            <div onkeypress="if ( isNaN( String.fromCharCode(event.keyCode) )) return false;">
                                <asp:TextBox runat="server" ID="txtVoucherFrom" CssClass="txtbox" TabIndex="5"></asp:TextBox>
                            </div>
                            <span class="qs-label">V.No To</span>
                            <div onkeypress="if ( isNaN( String.fromCharCode(event.keyCode) )) return false;">
                                <asp:TextBox runat="server" ID="txtVoucherTo" CssClass="txtbox" TabIndex="6"></asp:TextBox>
                            </div>

                            <span class="qs-label">Customer</span>
                            <div class="qrg-cust qrg-custbtn">
                                <usrctrl:SearchList ID="usrctrlCustomer" runat="server" MaxLength="50" UsrCtrlWidth="250"
                                    ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnCustomerSelected();" WebServiceName="SearchList"
                                    WebFunctionName="GetCustData" ValidateJsFn="fnCustomerValidate();" UsrCtrlListWidth="450"
                                    TabIndex="7"></usrctrl:SearchList>
                                <input id="btnCustSearch" class="btn" tabindex="0" onclick="fnCustomerSearch(1);"
                                    type="button" value="..." runat="server" title="Search customer" />
                            </div>
                            <span class="qs-label">Stock Point</span>
                            <div>
                                <asp:DropDownList ID="cboStockPoint" runat="server" CssClass="txtbox" TabIndex="8">
                                </asp:DropDownList>
                            </div>

                            <span class="qs-label">Part Number</span>
                            <div class="qrg-cust">
                                <usrctrl:SearchList ID="usrctrlPartNumber" runat="server" MaxLength="50" UsrCtrlWidth="280"
                                    ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnItemselectedPart();" WebServiceName="SearchList"
                                    WebFunctionName="GetItemData" UsrCtrlListWidth="275" TabIndex="9" ValidateJsFn="fnPartNumberValidate();"></usrctrl:SearchList>
                            </div>
                            <span class="qs-label">Item</span>
                            <div class="qrg-cust">
                                <usrctrl:SearchList ID="usrctrlItem" runat="server" MaxLength="50" UsrCtrlWidth="280"
                                    ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnItemselected();" WebServiceName="SearchList"
                                    WebFunctionName="GetUsrCtrlItemName" UsrCtrlListWidth="275" TabIndex="10"></usrctrl:SearchList>
                            </div>

                            <span class="qs-label">S.Executive</span>
                            <div class="qrg-cust">
                                <usrctrl:SearchList ID="usrctrlExec" runat="server" MaxLength="50" UsrCtrlWidth="280"
                                    ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnExecutiveSelected();" WebServiceName="SearchList"
                                    WebFunctionName="fnAllBranchExecutives" UsrCtrlListWidth="275" TabIndex="11" ValidateJsFn="fnExecutiveValidate();"></usrctrl:SearchList>
                            </div>
                            <span class="qs-label">Tax</span>
                            <div>
                                <asp:DropDownList runat="server" CssClass="txtbox" ID="CboTax" TabIndex="12">
                                </asp:DropDownList>
                            </div>

                            <span class="qs-label">Against</span>
                            <div>
                                <asp:DropDownList ID="cboBillAgainst" runat="server" CssClass="txtbox" TabIndex="13"
                                    onchange="return fnTypechange(1);">
                                    <asp:ListItem Value="0">All</asp:ListItem>
                                    <asp:ListItem Value="1">Direct</asp:ListItem>
                                    <asp:ListItem Value="2">Sales Order</asp:ListItem>
                                    <asp:ListItem Value="3">DC Sales </asp:ListItem>
                                    <asp:ListItem Value="4">Job No</asp:ListItem>
                                    <asp:ListItem Value="5">AMC</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <span class="qs-label">Type</span>
                            <div>
                                <asp:DropDownList ID="cboInvoiceType" runat="server" CssClass="txtbox" TabIndex="14">
                                    <asp:ListItem Value="0">All</asp:ListItem>
                                    <asp:ListItem Value="1">Cash</asp:ListItem>
                                    <asp:ListItem Value="2">Credit</asp:ListItem>
                                    <asp:ListItem Value="3">Card</asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <span class="qs-label">Order By</span>
                            <div>
                                <asp:DropDownList ID="cboOrderBy" runat="server" CssClass="txtbox" TabIndex="17">
                                    <asp:ListItem Value="1">Voucher No</asp:ListItem>
                                    <asp:ListItem Value="2">Voucher Date</asp:ListItem>
                                    <asp:ListItem Value="3">Customer</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <span class="qs-label">Sale Type</span>
                            <div>
                                <asp:DropDownList ID="cboSaleVoucherType" runat="server" CssClass="txtbox" TabIndex="15">
                                    <asp:ListItem Value="0">All</asp:ListItem>
                                    <asp:ListItem Value="1">Default</asp:ListItem>
                                    <asp:ListItem Value="2">E1 Sales</asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <span class="qs-label"></span>
                            <div></div>
                            <span class="qs-label"></span>
                            <div>
                                <asp:CheckBox ID="chkReportType" runat="server" CssClass="lbl_chk" Text="Detailed"
                                    Checked="True" TabIndex="18" OnClick="fnchkchange(2);" />
                            </div>
                        </div>
                        <%-- "Option" (charge type): the page scripts always hide it; kept for the code-behind. --%>
                        <div style="display: none;">
                            <asp:Label ID="lblChargeType" runat="server" Text="Option" CssClass="lbl"></asp:Label>
                            <asp:DropDownList ID="cbochargetype" runat="server" CssClass="txtbox" Width="103" TabIndex="13">
                                <asp:ListItem Value="0">All</asp:ListItem>
                                <asp:ListItem Value="1">Spare</asp:ListItem>
                                <asp:ListItem Value="2">Labour Charge</asp:ListItem>
                                <asp:ListItem Value="3">Both</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="qrg-custprop">
                            <usrctrl:CustomerProperty ID="CustomerPropertyGRID" runat="server"></usrctrl:CustomerProperty>
                        </div>
                        <div class="qrg-actions">
                            <asp:Button ID="btnSearch" CssClass="btn" runat="server" Text="Search" TabIndex="19"></asp:Button>
                            <asp:Button runat="server" CssClass="btn" ID="btnClear" Text="Clear" UseSubmitBehavior="False"
                                TabIndex="20"></asp:Button>
                        </div>
                    </div>
                </div>
            </td>
        </tr>
        <!--Report-->
        <tr>
            <td>
                <div class="qs-card qs-gap qrg-rptcard">
                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Report</div>
                    <div class="qs-card__body qrg-crystal">
                        <CR:CrystalReportViewer ID="CRVSalesInvoiceReg" runat="server" AutoDataBind="true"
                            HasSearchButton="False" HasToggleGroupTreeButton="False"
                            CssFilename="../css/stylz_rept.css" ToolPanelView="None"></CR:CrystalReportViewer>
                    </div>
                </div>
            </td>
        </tr>
        <!--End Report-->
    </table>
    </div>
    </div>
</asp:Content>
