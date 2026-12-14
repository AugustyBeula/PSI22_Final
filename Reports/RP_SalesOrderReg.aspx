<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="RP_SalesOrderReg.aspx.vb" Inherits="Reports_RP_SalesOrderReg" Title="Sales Order Register Report" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>
    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>
    <script language='javascript' src="../js/SalesOrderDateandVoucherNo.js" type="text/javascript"></script>

    <!-- Redesign: same look as Reports/RP_PurchaseOrderReg.aspx (qsx header, Filter card,
         Report card shown only while a report is loaded).
         Original markup: RP_SalesOrderReg.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* report-redesign.css hides a filter card that has no PnlDateFilter panel; keep it visible.
           Customer / Part Number suggestion lists open over the Report card below. */
        .qtn-app .qsx-filtercard { display: block !important; position: relative; z-index: 20; overflow: visible !important; }
        .qtn-app .qsx-filtercard .qs-card__body { overflow: visible !important; }
        /* Crystal report: centred in its card, scrolls sideways if wider than the card. */
        .qtn-app .qrg-crystal { display: flex; flex-direction: column; align-items: safe center; overflow-x: auto; }
        /* Report card only while a report is shown: once loaded, the viewer renders child
           elements whose IDs start with "...crvSalesOrderReg_" (toolbar, pages). Before
           Search and after Clear it renders none, so the card stays hidden. */
        .qtn-app .qrg-rptcard:not(:has([id*="crvSalesOrderReg_"])) { display: none; }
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
                <div class="qsx-header__icon">&#128722;</div>
                <div>
                    <div class="qs-title">Sales Order Register Report</div>
                    <div class="qs-subtitle">Sales / Reports</div>
                </div>
            </div>
        </div>

    <table border="0" cellpadding="0" cellspacing="0" width="100%" align="center" class="bor_table qsx-maintable">
        <tr style="display: none;">
            <td>
                <asp:HiddenField ID="hidCurrDt" runat="server" />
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
                        <div class="qrg-fgrid" style="--qrg-cols:2; --qrg-fw:290px;">
                            <span class="qs-label">Customer</span>
                            <div class="qrg-cust">
                                <usrctrl:SearchList ID="usrctrlCustomer" runat="server" ValidateJsFn="fnCustomerValidate();"
                                    WebServiceName="SearchList" WebFunctionName="fnCustomers" ItemSelectedJsFn="fnCustSelected();"
                                    DelayTime="250" ListHeight="75" MaxLength="50" UsrCtrlWidth="280"></usrctrl:SearchList>
                                <asp:HiddenField ID="hidCustomer" runat="server" />
                            </div>
                            <span class="qs-label">Status</span>
                            <div>
                                <asp:DropDownList runat="server" ID="cboStatus" CssClass="txtbox">
                                    <asp:ListItem Value="-1">All</asp:ListItem>
                                    <asp:ListItem Value="1">Active</asp:ListItem>
                                    <asp:ListItem Value="0">InActive</asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <span class="qs-label">Voucher Date From</span>
                            <div class="qrg-date">
                                <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" width="81px"
                                    maxlength="50" borderwidth="1px" type="text" readonly="readOnly" />
                                <button class="btn" id="btndtfrm" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                            </div>
                            <span class="qs-label">Voucher Date To</span>
                            <div class="qrg-date">
                                <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50" width="81px"
                                    enabled="false" class="txtbox_date" type="text" readonly="readOnly" />
                                <button id="btnreqdt" type="reset" causesvalidation="false" class="btn" title="Pick date">&#128197;</button>
                            </div>

                            <span class="qs-label">Due Date From</span>
                            <div class="qrg-date">
                                <input id="txtDueDateFrom" runat="server" width="81px" maxlength="50" borderwidth="1px"
                                    type="text" class="txtbox_date" readonly="readOnly" />
                                <button id="btnDueDate" class="btn" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                            </div>
                            <span class="qs-label">Due Date To</span>
                            <div class="qrg-date">
                                <input id="txtDueDateTo" runat="server" width="81px" maxlength="50" borderwidth="1px"
                                    type="text" class="txtbox_date" readonly="readOnly" />
                                <button id="btnDueDateTo" class="btn" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                            </div>

                            <span class="qs-label">Voucher No From</span>
                            <div onkeypress="if ( isNaN( String.fromCharCode(event.keyCode) )) return false;">
                                <asp:TextBox runat="server" ID="txtVoucherFrom" CssClass="txtbox"></asp:TextBox>
                            </div>
                            <span class="qs-label">Voucher No To</span>
                            <div onkeypress="if ( isNaN( String.fromCharCode(event.keyCode) )) return false;">
                                <asp:TextBox runat="server" ID="txtVoucherTo" CssClass="txtbox"></asp:TextBox>
                            </div>

                            <span class="qs-label">Part Number</span>
                            <div class="qrg-cust">
                                <usrctrl:SearchList ID="usrctrlPartNumber" runat="server" MaxLength="50" UsrCtrlWidth="280"
                                    ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnItemselectedPartNumber();"
                                    WebServiceName="SearchList" WebFunctionName="GetItemData" UsrCtrlListWidth="275"
                                    TabIndex="10" ValidateJsFn="fnPartNumberValidate();"></usrctrl:SearchList>
                                <asp:HiddenField ID="hidPartNumber" runat="server" />
                            </div>
                            <span class="qs-label">Item</span>
                            <div>
                                <asp:TextBox ID="txtItem" Enabled="false" Width="280" CssClass="txtbox" runat="server"></asp:TextBox>
                                <asp:HiddenField ID="hiditem" runat="server" />
                                <asp:HiddenField ID="hidItemId" runat="server" />
                            </div>

                            <span class="qs-label">Order By</span>
                            <div>
                                <asp:DropDownList ID="cboOrderBy" runat="server" CssClass="txtbox">
                                    <asp:ListItem>Voucher No</asp:ListItem>
                                    <asp:ListItem>Voucher Date</asp:ListItem>
                                    <asp:ListItem>Customer</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <span class="qs-label"></span>
                            <div>
                                <asp:CheckBox ID="chkReportType" runat="server" onClick="fnchkDetail();" CssClass="lbl_chk"
                                    Text="Detailed" />
                            </div>
                        </div>
                        <div class="qrg-actions">
                            <asp:Button ID="btnSearch" CssClass="btn" runat="server" Text="Search" OnClientClick="return fnvoucherDateandNo();"></asp:Button>
                            <asp:Button runat="server" CssClass="btn" ID="btnClear" Text="Clear" UseSubmitBehavior="False">
                            </asp:Button>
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
                        <CR:CrystalReportViewer ID="crvSalesOrderReg" runat="server" AutoDataBind="true"
                            CssFilename="../css/stylz_rept.css" HasSearchButton="False"
                            HasToggleGroupTreeButton="False" ToolPanelView="None" />
                    </div>
                </div>
            </td>
        </tr>
        <!--End Report-->
    </table>
    </div>
    </div>
</asp:Content>
