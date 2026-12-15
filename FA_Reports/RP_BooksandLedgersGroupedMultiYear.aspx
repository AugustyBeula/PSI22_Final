<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="RP_BooksandLedgersGroupedMultiYear.aspx.vb" Inherits="RP_BooksandLedgersGroupedMultiYear"
    Title="Books And Ledgers Grouped Multi Year" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language="javascript" src="../js/FARepBooksandLedgersGroupedMultiYr.js?v=1.2" type="text/javascript"></script>
    <script language='JavaScript' src="../js/RP_Date_RequestHandler.js" type='text/javascript'></script>
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <!-- Redesign: same look as Reports/RP_SalesOrderReg.aspx (qsx header, Filter card,
         Report card shown only while a report is loaded). Fields keep the old two-column order.
         Original markup: RP_BooksandLedgersGroupedMultiYear.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* report-redesign.css hides a filter card that has no PnlDateFilter panel; keep it visible.
           Customer Group / Ledger suggestion lists open over the Report card below. */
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
        /* Search list + Add button on one row. */
        .qtn-app .bl-add { gap: 6px; }
        .qtn-app .bl-add > input.btn { flex: 0 0 auto !important; width: auto !important; height: 26px; padding: 0 12px; }
        .qtn-app .bl-cols textarea.txtbox { width: 100% !important; height: 64px !important; box-sizing: border-box; resize: vertical; }
        /* Selected ledgers list with the Remove button under its label. */
        .qtn-app .bl-listlbl { display: flex; flex-direction: column; align-items: flex-end; gap: 6px; align-self: start; padding-top: 4px; }
        .qtn-app .bl-listlbl input.btn { height: 26px; width: auto !important; padding: 0 12px; }
        .qtn-app .bl-list { align-items: stretch !important; }
        .qtn-app .bl-list > div { width: 100% !important; box-sizing: border-box; border: 1px solid #c9d7e5; border-radius: 6px; background: #fff; }
        .qtn-app .bl-list select { width: 100% !important; min-width: 100%; height: 166px !important; border: 0; outline: none; }
        .qtn-app .bl-checks { display: grid !important; grid-template-columns: auto auto; gap: 6px 16px; justify-content: start; }
        .qtn-app .bl-checks > * { flex: none !important; }
        .qtn-app .bl-checks .lbl_chk { display: inline-flex; align-items: center; }
        .qtn-app .bl-checks .lbl_chk input { margin: 0 .4em 0 0; }
        /* Crystal report: centred in its card, scrolls sideways if wider than the card. */
        .qtn-app .qrg-crystal { display: flex; flex-direction: column; align-items: safe center; overflow-x: auto; }
        /* Report card only while a report is shown: once loaded, the viewer renders child
           elements whose IDs start with "...BooksAndLedgersGrouped_" (toolbar, pages). */
        .qtn-app .qrg-rptcard:not(:has([id*="BooksAndLedgersGrouped_"])) { display: none; }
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
                <asp:HiddenField ID="hidCusGroupLedger" runat="server" />
                <asp:HiddenField ID="hidCusGroupLedgerID" runat="server" />
                <asp:HiddenField ID="hidlist_ledger" runat="server" />
            </td>
        </tr>
        <!--Filter-->
        <tr>
            <td>
                <div class="qrg-err">
                    <asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg" Visible="False"></asp:Label>
                </div>
                <div class="qs-card qs-gap qsx-filtercard">
                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filter</div>
                    <div class="qs-card__body">
                        <div class="bl-cols">
                            <!--Left-->
                            <div class="qrg-fgrid" style="--qrg-cols:1; --qrg-fw:360px;">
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
                                    <asp:DropDownList ID="cboBook" onchange="cboBook_Click();" runat="server" CssClass="txtbox" TabIndex="7"></asp:DropDownList>
                                </div>

                                <span class="qs-label">Voucher Type</span>
                                <div>
                                    <asp:DropDownList ID="cboVoucherType" runat="server" CssClass="txtbox" TabIndex="8"></asp:DropDownList>
                                </div>

                                <span class="qs-label">Amount</span>
                                <div class="bl-amount">
                                    <asp:DropDownList ID="cboAmount" onchange="CboAmount_Click();" CssClass="txtbox" runat="server" TabIndex="9">
                                        <asp:ListItem Value="-1">All</asp:ListItem>
                                        <asp:ListItem Value="1">></asp:ListItem>
                                        <asp:ListItem Value="2">=</asp:ListItem>
                                        <asp:ListItem Value="3"><</asp:ListItem>
                                        <asp:ListItem Value="4"><=</asp:ListItem>
                                        <asp:ListItem Value="5">>=</asp:ListItem>
                                        <asp:ListItem Value="6"><></asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:TextBox ID="txtAmount" onkeypress="return PrecessKeyDecimal(this,event)" CssClass="txtbox" runat="server" TabIndex="10"></asp:TextBox>
                                </div>

                                <span class="qs-label">Customer Group</span>
                                <div class="qrg-cust bl-add">
                                    <div>
                                        <usrctrl:SearchList ID="usrctrlCustomer" TabIndex="11" runat="server" MaxLength="50"
                                            UsrCtrlWidth="290" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnCusGroupLedgerSelected();"
                                            WebServiceName="FARepSearchList" WebFunctionName="GetGroupBasedLedgerList" ValidateJsFn="fnValidateCusGroupLedger();"
                                            TextOnChangeJSFn="fnCusGroupLedgerChanged();" UsrCtrlListWidth="290"></usrctrl:SearchList>
                                    </div>
                                    <asp:Button ID="btnAdd_Custom" CssClass="btn" runat="server" Text="Add" OnClientClick="fnAddCustomerValidation();" TabIndex="12"></asp:Button>
                                </div>

                                <span class="qs-label">Ledger</span>
                                <div class="qrg-cust bl-add">
                                    <div>
                                        <usrctrl:SearchList ID="usrctrlLedger" TabIndex="14" runat="server" MaxLength="50"
                                            UsrCtrlWidth="290" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnLedgerSelected();"
                                            WebServiceName="FARepSearchList" WebFunctionName="GetLedgerCustomerList" ValidateJsFn="fnValidateLedger();"
                                            TextOnChangeJSFn="fnLedgerChanged();" UsrCtrlListWidth="420"></usrctrl:SearchList>
                                    </div>
                                    <asp:Button ID="btnAdd" CssClass="btn" runat="server" Text="Add" OnClientClick="fnAddLedgerValidation();" TabIndex="15"></asp:Button>
                                </div>

                                <span class="qs-label">Narration</span>
                                <div>
                                    <asp:TextBox ID="txtNarration" CssClass="txtbox" oncopy="return false;" onpaste="return false;"
                                        runat="server" Enabled="true" TabIndex="20" TextMode="multiline" MaxLength="500"></asp:TextBox>
                                </div>
                            </div>
                            <!--Right-->
                            <div class="qrg-fgrid" style="--qrg-cols:1; --qrg-fw:400px;">
                                <span class="qs-label">Branch</span>
                                <div>
                                    <asp:DropDownList ID="cboBranch" runat="server" CssClass="txtbox" TabIndex="5"></asp:DropDownList>
                                </div>

                                <span class="qs-label">Totals By</span>
                                <div>
                                    <asp:DropDownList ID="cboTotalsBy" runat="server" CssClass="txtbox" TabIndex="6">
                                        <asp:ListItem Value="1">No Totals</asp:ListItem>
                                        <asp:ListItem Value="2">Every Day</asp:ListItem>
                                        <asp:ListItem Value="3">Every Week</asp:ListItem>
                                        <asp:ListItem Value="4">Every Month</asp:ListItem>
                                    </asp:DropDownList>
                                </div>

                                <div class="qs-label bl-listlbl">
                                    <span>Selected</span>
                                    <asp:Button ID="btnRemove" CssClass="btn" runat="server" Text="Remove" TabIndex="13"></asp:Button>
                                </div>
                                <div class="bl-list">
                                    <asp:Panel ID="Panel1" runat="server" Height="168" ScrollBars="Horizontal">
                                        <asp:ListBox ID="lstbox_ledger" runat="server" TabIndex="19" Height="166px"></asp:ListBox>
                                    </asp:Panel>
                                </div>

                                <span class="qs-label"></span>
                                <div class="bl-checks">
                                    <asp:CheckBox ID="chkNarrationRequired" runat="server" Text="Show Narration" CssClass="lbl_chk" TabIndex="16"></asp:CheckBox>
                                    <asp:CheckBox ID="chkAsPerDetailsRequired" runat="server" Text="Show As Per Details Breakup" CssClass="lbl_chk" TabIndex="17"></asp:CheckBox>
                                    <asp:RadioButton ID="chkCombinedLedger" runat="server" CssClass="lbl_chk" Text="Combined Ledgers"
                                        value="1" TabIndex="18" GroupName="optpaymode" Checked="true"></asp:RadioButton>
                                    <asp:RadioButton ID="chkSeparateLedger" runat="server" CssClass="lbl_chk" Text="Separate Ledgers"
                                        value="2" TabIndex="19" GroupName="optpaymode" Checked="false"></asp:RadioButton>
                                    <asp:CheckBox ID="chkRefNo" runat="server" CssClass="lbl_chk" Text="Show RefNo" TabIndex="20"></asp:CheckBox>
                                </div>
                            </div>
                        </div>
                        <div class="qrg-actions">
                            <asp:Button ID="btnSearch" OnClientClick="return btnSearchBLFinYear_Click();" CssClass="btn"
                                runat="server" Text="Search" TabIndex="21"></asp:Button>
                            <asp:Button ID="btnClear" OnClientClick="buttonStatus(2);" CssClass="btn" runat="server"
                                Text="Clear" TabIndex="22"></asp:Button>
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
                        <CR:CrystalReportViewer ID="BooksAndLedgersGrouped" runat="server" HyperlinkTarget="_blank" AutoDataBind="true"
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
