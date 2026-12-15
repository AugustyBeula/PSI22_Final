<%@ Page Language="VB" AutoEventWireup="false" MasterPageFile="~/General/Transaction.master" CodeFile="RP_ReceivablesBillwiseExecutives.aspx.vb" Inherits="RP_ReceivablesBillwiseExecutives" Title="Receivables BillWise(Executives)" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>
    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>
    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>
    <script language='javascript' src="../js/RP_ReceivableExecutivewise.js" type="text/javascript"></script>
    <script language='javascript' src="../js/RP_TextListSearch.js" type="text/javascript"></script>

    <!-- Redesign: same look as Reports/RP_SalesOrderReg.aspx (qsx header, Filter card,
         Report card shown only while a report is loaded).
         Original markup: RP_ReceivablesBillwiseExecutives.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* report-redesign.css hides a filter card that has no PnlDateFilter panel; keep it visible.
           Customer / Executive suggestion lists open over the Report card below. */
        .qtn-app .qsx-filtercard { display: block !important; position: relative; z-index: 20; overflow: visible !important; }
        .qtn-app .qsx-filtercard .qs-card__body { overflow: visible !important; }
        /* Sort order row: three small ASC/DESC boxes, centred under the fields. */
        .qtn-app .rbe-sort { margin-top: 12px; padding-top: 10px; border-top: 1px dashed #c9d8ee; }
        .qtn-app .rbe-sort__title { text-align: center; font-weight: 600; font-size: 12px; color: #24598c; margin-bottom: 8px; }
        /* Crystal report: centred in its card, scrolls sideways if wider than the card. */
        .qtn-app .qrg-crystal { display: flex; flex-direction: column; align-items: safe center; overflow-x: auto; }
        /* Report card only while a report is shown: once loaded, the viewer renders child
           elements whose IDs start with "...ReceivableBillwise_" (toolbar, pages). Before
           Search and after Clear it renders none, so the card stays hidden. */
        .qtn-app .qrg-rptcard:not(:has([id*="ReceivableBillwise_"])) { display: none; }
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
                <div class="qsx-header__icon">&#128176;</div>
                <div>
                    <div class="qs-title">Receivable Billwise Report (Executives)</div>
                    <div class="qs-subtitle">Sales / Reports</div>
                </div>
            </div>
        </div>

    <table border="0" cellpadding="0" cellspacing="0" width="100%" align="center" class="bor_table qsx-maintable">
        <tr style="display: none;">
            <td>
                <asp:HiddenField ID="hidCurrDt" runat="server" />
                <asp:HiddenField ID="hid_validatereturn" runat="server" />
                <asp:HiddenField ID="hid_WEFDate" runat="server" />
                <asp:HiddenField ID="hidExecutive" runat="server" />
                <asp:HiddenField ID="hidExecutiveID" runat="server" />
                <asp:HiddenField ID="hidCustomer" runat="server" />
                <asp:HiddenField ID="hidCustomerID" runat="server" />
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
                            <span class="qs-label">As on Date</span>
                            <div class="qrg-date">
                                <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" width="81px"
                                    maxlength="50" borderwidth="1px" type="text" readonly="readOnly" tabindex="1" />
                                <button id="btndtfrm" tabindex="2" type="reset" causesvalidation="false" class="btn" title="Pick date">&#128197;</button>
                            </div>
                            <span class="qs-label">Branch</span>
                            <div>
                                <asp:DropDownList ID="cboBranch" TabIndex="3" runat="server" CssClass="txtbox"></asp:DropDownList>
                            </div>

                            <span class="qs-label">E.Branch</span>
                            <div>
                                <asp:DropDownList ID="cboExecutiveBranch" TabIndex="4" runat="server" CssClass="txtbox" onchange="ExecutiveBRChange()"></asp:DropDownList>
                            </div>
                            <span class="qs-label">Executive</span>
                            <div class="qrg-cust">
                                <usrctrl:SearchList ID="usrctrlExecutive" TabIndex="5" runat="server" MaxLength="50" UsrCtrlWidth="280"
                                    ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnExecutiveSelected1();" WebServiceName="SearchList"
                                    WebFunctionName="fnExecutives_SpecificBR" ValidateJsFn="fnExecutiveValidate();"
                                    TextOnChangeJSFn="fnExecutiveChanged1();" UsrCtrlListWidth="205"></usrctrl:SearchList>
                            </div>

                            <span class="qs-label">Customer</span>
                            <div class="qrg-cust">
                                <usrctrl:SearchList ID="usrctrlCustomer" UsrCtrlListWidth="450" runat="server" MaxLength="50" UsrCtrlWidth="280"
                                    TabIndex="6" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnCustomerSelected1();"
                                    ValidateJsFn="ValidateCustomer();" WebServiceName="SearchList" WebFunctionName="GetCustDataOfRanch"
                                    TextOnChangeJSFn="fnCustomerChanged1();"></usrctrl:SearchList>
                            </div>
                            <span class="qs-label"></span>
                            <div></div>
                        </div>

                        <div class="rbe-sort">
                            <div class="rbe-sort__title">Sort Order</div>
                            <div class="qrg-fgrid" style="--qrg-cols:3; --qrg-fw:90px;">
                                <span class="qs-label">Executive</span>
                                <div>
                                    <asp:DropDownList ID="cboExecutiveOrder" runat="server" CssClass="txtbox" TabIndex="7">
                                        <asp:ListItem Text="ASC" Value="1"></asp:ListItem>
                                        <asp:ListItem Text="DESC" Value="2"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <span class="qs-label">Customer</span>
                                <div>
                                    <asp:DropDownList ID="cboCustomerOrder" runat="server" CssClass="txtbox" TabIndex="8">
                                        <asp:ListItem Text="ASC" Value="1"></asp:ListItem>
                                        <asp:ListItem Text="DESC" Value="2"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <span class="qs-label">Balance</span>
                                <div>
                                    <asp:DropDownList ID="cboBalance" runat="server" CssClass="txtbox" TabIndex="9">
                                        <asp:ListItem Text="ASC" Value="1"></asp:ListItem>
                                        <asp:ListItem Text="DESC" Value="2"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>

                        <div class="qrg-actions">
                            <asp:Button ID="btnSearch" CssClass="btn" runat="server" Text="Search" OnClientClick="return fnValidate();" TabIndex="10"></asp:Button>
                            <asp:Button runat="server" CssClass="btn" ID="btnClear" Text="Clear" UseSubmitBehavior="False" TabIndex="11"></asp:Button>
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
                        <CR:CrystalReportViewer ID="ReceivableBillwise" runat="server" ToolPanelView="None" AutoDataBind="true"
                            HasSearchButton="False" HasToggleGroupTreeButton="False" />
                    </div>
                </div>
            </td>
        </tr>
        <!--End Report-->
    </table>
    </div>
    </div>
</asp:Content>
