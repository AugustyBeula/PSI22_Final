<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="RP_FinYearWiseBooksAndLedgers.aspx.vb" Inherits="FA_Reports_RP_FinYearWiseBooksAndLedgers"
    Title="FinYearWise Books & Ledgers" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='javascript' src="../js/FARepBooksAndLedgers.js?v=1.2" type='text/javascript'></script>
    <script language='JavaScript' src="../js/UsrCtrl.js" type='text/javascript'></script>
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <!-- Redesign: same look as Reports/RP_SalesOrderReg.aspx (qsx header, Filter card,
         Report card shown only while a report is loaded). Fields keep the old two-column order.
         Original markup: RP_FinYearWiseBooksAndLedgers.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* report-redesign.css hides a filter card that has no PnlDateFilter panel; keep it visible.
           Ledger / Against Ledger / Customer Group suggestion lists open over the Report card below. */
        .qtn-app .qsx-filtercard { display: block !important; position: relative; z-index: 20; overflow: visible !important; }
        .qtn-app .qsx-filtercard .qs-card__body { overflow: visible !important; }
        /* Old order: two columns side by side, each a label/field list. */
        .qtn-app .bl-cols { display: flex; justify-content: center; align-items: flex-start; gap: 40px; flex-wrap: wrap; }
        .qtn-app .bl-cols > .qrg-fgrid > .qs-label { padding-left: 0; }
        .qtn-app .bl-cols > .qrg-fgrid > div { min-height: 26px; display: flex; align-items: center; }
        .qtn-app .bl-cols > .qrg-fgrid > div > * { flex: 1 1 auto; min-width: 0; }
        /* Date From [..] To [..] on one row. */
        .qtn-app .bl-dates { gap: 8px; }
        .qtn-app .bl-dates > .qrg-date { flex: 1 1 0; }
        .qtn-app .bl-dates > .qs-label { flex: 0 0 auto; }
        /* Amount: operator + value. */
        .qtn-app .bl-amount { gap: 6px; }
        .qtn-app .bl-amount > select { flex: 0 0 76px !important; width: 76px !important; }
        .qtn-app .bl-hint { font-size: 11px; }
        .qtn-app .bl-hint .lbl_red { white-space: normal; }
        .qtn-app .bl-cols textarea.txtbox { width: 100% !important; height: 64px !important; box-sizing: border-box; resize: vertical; }
        .qtn-app .bl-checks { display: grid !important; grid-template-columns: auto auto; gap: 6px 16px; justify-content: start; }
        .qtn-app .bl-checks > * { flex: none !important; }
        /* Crystal report: centred in its card, scrolls sideways if wider than the card. */
        .qtn-app .qrg-crystal { display: flex; flex-direction: column; align-items: safe center; overflow-x: auto; }
        /* Report card only while a report is shown: once loaded, the viewer renders child
           elements whose IDs start with "...BooksAndLedgers_" (toolbar, pages). */
        .qtn-app .qrg-rptcard:not(:has([id*="BooksAndLedgers_"])) { display: none; }
    </style>

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/FARepSearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>

    <div id="qsxFitRoot">
    <div class="qsx-page qtn-app">
        <div class="qsx-header">
            <div class="qsx-header__left">
                <div class="qsx-header__icon">&#128210;</div>
                <div>
                    <div class="qs-title"><asp:Label ID="lblHeader" runat="server"></asp:Label></div>
                    <div class="qs-subtitle">Finance / Reports</div>
                </div>
            </div>
        </div>

    <table border="0" cellpadding="0" cellspacing="0" width="100%" align="center" class="bor_table qsx-maintable">
        <tr style="display: none;">
            <td>
                <asp:HiddenField ID="hidButtunStatus" runat="server" />
                <asp:HiddenField ID="hidLedger" runat="server" />
                <asp:HiddenField ID="hidLedgerID" runat="server" />
                <asp:HiddenField ID="hidAgainstLedgerID" runat="server" />
                <asp:HiddenField ID="hidAgainstLedger" runat="server" />
                <asp:HiddenField ID="hidCusGroupLedger" runat="server" />
                <asp:HiddenField ID="hidCusGroupLedgerID" runat="server" />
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
                        <div class="bl-cols">
                            <!--Left-->
                            <div class="qrg-fgrid" style="--qrg-cols:1; --qrg-fw:340px;">
                                <span class="qs-label">Month</span>
                                <div>
                                    <asp:DropDownList ID="ddlmonth" runat="server" CssClass="txtbox" TabIndex="1" AutoPostBack="true">
                                        <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                                        <asp:ListItem Text="Jan" Value="1"></asp:ListItem>
                                        <asp:ListItem Text="Feb" Value="2"></asp:ListItem>
                                        <asp:ListItem Text="Mar" Value="3"></asp:ListItem>
                                        <asp:ListItem Text="Apr" Value="4"></asp:ListItem>
                                        <asp:ListItem Text="May" Value="5"></asp:ListItem>
                                        <asp:ListItem Text="Jun" Value="6"></asp:ListItem>
                                        <asp:ListItem Text="Jul" Value="7"></asp:ListItem>
                                        <asp:ListItem Text="Aug" Value="8"></asp:ListItem>
                                        <asp:ListItem Text="Sep" Value="9"></asp:ListItem>
                                        <asp:ListItem Text="Oct" Value="10"></asp:ListItem>
                                        <asp:ListItem Text="Nov" Value="11"></asp:ListItem>
                                        <asp:ListItem Text="Dec" Value="12"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>

                                <span class="qs-label">Date From</span>
                                <div class="bl-dates">
                                    <div class="qrg-date">
                                        <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false"
                                            maxlength="50" borderwidth="1px" type="text" readonly="readOnly" tabindex="1" />
                                        <button id="btnDtFrom" type="reset" causesvalidation="false" class="btn" tabindex="2" title="Pick date">&#128197;</button>
                                    </div>
                                    <span class="qs-label">To</span>
                                    <div class="qrg-date">
                                        <input id="txtDateTo" runat="server" class="txtbox_date" enabled="false"
                                            maxlength="50" borderwidth="1px" type="text" readonly="readOnly" tabindex="3" />
                                        <button id="btnDtTo" type="reset" causesvalidation="false" class="btn" tabindex="4" title="Pick date">&#128197;</button>
                                    </div>
                                </div>

                                <span class="qs-label">Book</span>
                                <div>
                                    <asp:DropDownList ID="cboBook" onchange="cboBook_Click();" runat="server" CssClass="txtbox" TabIndex="6"></asp:DropDownList>
                                </div>

                                <span class="qs-label">Ledger Group</span>
                                <div>
                                    <asp:DropDownList ID="cboLedgerGroup" onchange="cboLedgerGroup_Click();" runat="server" CssClass="txtbox" TabIndex="8"></asp:DropDownList>
                                </div>

                                <span class="qs-label">Voucher Type</span>
                                <div>
                                    <asp:DropDownList ID="cboVoucherType" runat="server" CssClass="txtbox" TabIndex="10"></asp:DropDownList>
                                </div>

                                <span class="qs-label">Amount</span>
                                <div class="bl-amount">
                                    <asp:DropDownList ID="cboAmount" onchange="CboAmount_Click();" CssClass="txtbox" runat="server" TabIndex="12">
                                        <asp:ListItem Value="-1">All</asp:ListItem>
                                        <asp:ListItem Value="1">></asp:ListItem>
                                        <asp:ListItem Value="2">=</asp:ListItem>
                                        <asp:ListItem Value="3"><</asp:ListItem>
                                        <asp:ListItem Value="4"><=</asp:ListItem>
                                        <asp:ListItem Value="5">>=</asp:ListItem>
                                        <asp:ListItem Value="6"><></asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:TextBox ID="txtAmount" onkeypress="return PrecessKeyDecimal(this,event)" CssClass="txtbox" runat="server" TabIndex="13"></asp:TextBox>
                                </div>

                                <span class="qs-label"></span>
                                <div class="bl-hint">
                                    <asp:Label ID="lblRef" runat="server" CssClass="lbl_red" Text="(Ex : Supp Ref No,Invoice Reference,Cheque Number)"></asp:Label>
                                </div>

                                <span class="qs-label">Reference No</span>
                                <div>
                                    <asp:TextBox ID="txtReferenceNo" runat="server" CssClass="txtbox" TabIndex="14" MaxLength="100" AutoCompleteType="Disabled"></asp:TextBox>
                                </div>

                                <span class="qs-label">Customer Group</span>
                                <div class="qrg-cust">
                                    <usrctrl:SearchList ID="usrctrlCustomerGroup" TabIndex="15" runat="server" MaxLength="50"
                                        UsrCtrlWidth="330" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnCusGroupLedgerSelected();"
                                        WebServiceName="FARepSearchList" WebFunctionName="GetGroupBasedLedgerList" ValidateJsFn="fnValidateLedger();"
                                        TextOnChangeJSFn="fnCusGroupLedgerChanged();" UsrCtrlListWidth="400"></usrctrl:SearchList>
                                </div>
                            </div>
                            <!--Right-->
                            <div class="qrg-fgrid" style="--qrg-cols:1; --qrg-fw:340px;">
                                <span class="qs-label">Branch</span>
                                <div>
                                    <asp:DropDownList ID="cboBranch" runat="server" CssClass="txtbox" TabIndex="5"></asp:DropDownList>
                                </div>

                                <span class="qs-label">Ledger</span>
                                <div class="qrg-cust">
                                    <usrctrl:SearchList ID="usrctrlLedger" TabIndex="7" runat="server" MaxLength="50"
                                        UsrCtrlWidth="330" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnLedgerSelected();"
                                        WebServiceName="FARepSearchList" WebFunctionName="GetLedgerList" ValidateJsFn="fnValidateLedger();"
                                        TextOnChangeJSFn="fnLedgerChanged();" UsrCtrlListWidth="420"></usrctrl:SearchList>
                                </div>

                                <span class="qs-label">Against Ledger</span>
                                <div class="qrg-cust">
                                    <usrctrl:SearchList ID="usrctrlAgainstLedger" TabIndex="9" runat="server" MaxLength="50"
                                        UsrCtrlWidth="330" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnAgainstLedgerSelected();"
                                        WebServiceName="FARepSearchList" WebFunctionName="GetAgainstLedgerList" ValidateJsFn="fnValidateAgainstLedger();"
                                        TextOnChangeJSFn="fnAgainstLedgerChanged();" UsrCtrlListWidth="330"></usrctrl:SearchList>
                                </div>

                                <span class="qs-label">Totals By</span>
                                <div>
                                    <asp:DropDownList ID="cboTotalsBy" runat="server" CssClass="txtbox" TabIndex="11">
                                        <asp:ListItem Value="1">No Totals</asp:ListItem>
                                        <asp:ListItem Value="2">Every Day</asp:ListItem>
                                        <asp:ListItem Value="3">Every Week</asp:ListItem>
                                        <asp:ListItem Value="4">Every Month</asp:ListItem>
                                    </asp:DropDownList>
                                </div>

                                <span class="qs-label">Narration</span>
                                <div>
                                    <asp:TextBox ID="txtNarration" CssClass="txtbox" oncopy="return false;" onpaste="return false;"
                                        runat="server" Enabled="true" TabIndex="12" TextMode="multiline"></asp:TextBox>
                                </div>

                                <span class="qs-label"></span>
                                <div class="bl-checks">
                                    <asp:CheckBox ID="chkNarrationRequired" runat="server" Text="Show Narration" CssClass="lbl_chk" TabIndex="16"></asp:CheckBox>
                                    <asp:CheckBox ID="chkOnNewPage" runat="server" Text="Each Ledger in New Page" CssClass="lbl_chk" TabIndex="17"></asp:CheckBox>
                                    <asp:CheckBox ID="chkRefNo" runat="server" Text="Show Ref No" CssClass="lbl_chk" TabIndex="18"></asp:CheckBox>
                                    <asp:CheckBox ID="chkAsPerDetailsRequired" runat="server" Text="Show As Per Details Breakup" CssClass="lbl_chk" TabIndex="19"></asp:CheckBox>
                                </div>
                            </div>
                        </div>
                        <div class="qrg-actions">
                            <asp:Button ID="btnSearch" OnClientClick="return btnSearchBLFinYear_Click();" CssClass="btn"
                                runat="server" Text="Search" TabIndex="20"></asp:Button>
                            <asp:Button ID="btnClear" OnClientClick="buttonStatus(2);" CssClass="btn" runat="server"
                                Text="Clear" TabIndex="21"></asp:Button>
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
                        <CR:CrystalReportViewer ID="BooksAndLedgers" runat="server" HyperlinkTarget="_blank" AutoDataBind="true"
                            EnableDrillDown="False" HasDrillUpButton="False" HasSearchButton="False"
                            HasToggleGroupTreeButton="False" ToolPanelView="None"></CR:CrystalReportViewer>
                    </div>
                </div>
            </td>
        </tr>
        <!--End Report-->
    </table>
    </div>
    </div>
</asp:Content>
