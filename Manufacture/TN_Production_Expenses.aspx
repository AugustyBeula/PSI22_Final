<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="TN_Production_Expenses.aspx.vb" Inherits="FA_TN_Production_Expenses" Title="Production Expenses" %>

<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Manufacture.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />
    <script type="text/javascript" language="javascript" src="../js/ideavalidation.js"></script>
    <script type="text/javascript" language="javascript" src="../js/calendar.js"></script>
    <script type="text/javascript" language="javascript" src="../js/calendar-en.js"></script>
    <script type="text/javascript" language="javascript" src="../js/calendar-setup.js"></script>
    <script type="text/javascript" language="javascript" src="../js/UsrCtrl.js"></script>
    <script type="text/javascript" language="javascript" src="../js/ProductionExpenses.js?ver=1.2"></script>
    <script type="text/javascript" language="javascript" src="../js/UOMConversion.js"></script>

    <!-- Redesign (matches Invoice / Work Order). Global look comes from
         css/psi-redesign.css (injected by the master for pages listed in App_Code/PSIRedesign.vb);
         this page-scoped sheet adds the card layout. Markup-only change: every server control ID,
         UpdatePanel, TabIndex and JS hook is the same as before
         (backup: TN_Production_Expenses.aspx.bak_predesign_20261204). -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <style type="text/css">
        /* Legacy 853 frame stretches to full width; drop the bor_table chrome so only the cards show. */
        .qtn-app table.bor_table[width="853"] {
            table-layout: fixed; width: 100% !important;
            background: transparent !important; border: none !important; box-shadow: none !important;
            -webkit-backdrop-filter: none !important; backdrop-filter: none !important;
        }
        /* The item grid scrolls inside its own card, never the page. */
        .qtn-app table.qsx-gridwrap { table-layout: fixed; width: 100% !important; }
        .qtn-app table.qsx-gridwrap > tbody > tr > td { max-width: 100%; }
        #qsxLineBody { overflow-x: auto; overflow-y: hidden; max-width: 100%; width: 100%; }
        .qtn-app .qsx-gridcard { overflow-x: auto; max-width: 100%; }
        /* The cards are separate layers (backdrop-filter): lift the Header card above the grid card
           so the Ledger Name drop-down list is not painted under the grid. */
        .qtn-app .qsx-headcard--top { position: relative; z-index: 40; } /* above the grid card (z 30) so header search lists show on top */
        /* Header / footer cards: equal-height rows so left/right line up; every field fills its column. */
        .qtn-app .qsx-headcard .qs-form-row { min-height: 44px; align-items: center; }
        .qtn-app .qsx-headcard .qs-form-row__ctrl input,
        .qtn-app .qsx-headcard .qs-form-row__ctrl select,
        .qtn-app .qsx-headcard .qs-form-row__ctrl textarea { max-width: 100%; box-sizing: border-box; }
        .qtn-app .qsx-headcard .qs-form-row__ctrl > input[type="text"],
        .qtn-app .qsx-headcard .qs-form-row__ctrl > textarea,
        .qtn-app .qsx-headcard .qs-form-row__ctrl > select { width: 100% !important; }
        /* Search list (Ledger Name) fills its column. */
        .qtn-app .qsx-sl > div,
        .qtn-app .qsx-sl table { width: 100% !important; }
        .qtn-app .qsx-sl input[id*="txtsearch"] { width: 100% !important; box-sizing: border-box; }
        /* Date box: text box + calendar button on one line. */
        .qtn-app .qsx-igrp { display: flex; align-items: center; gap: 6px; flex-wrap: nowrap; }
        .qtn-app .qsx-igrp > input[type="text"] { flex: 1 1 auto; width: auto !important; min-width: 0; }
        /* divdt: only fix its position. */
        .qtn-app .qsx-igrp > div[id$="divdt"] { flex: 0 0 auto; position: static !important; }
        .qtn-app .qsx-igrp button.btn { height: 28px; min-width: 38px; padding: 0 10px; }
        /* Type: Cash / Credit radio buttons side by side. */
        .qtn-app div[id$="pnlCheck"] { display: flex; align-items: center; gap: 24px; flex-wrap: wrap; }
        /* Item grid column headings: each header <th> is <span.lable/><br><hr>[entry box];
           normalise so every heading and every entry box sits on one line (same fix as Item Conversion). */
        html body .qtn-app #qsxLineBody [id*="GV_IdeaGrid"] > tbody > tr.grd_head > th {
            vertical-align: top !important;
            padding-top: 8px !important; padding-bottom: 8px !important;
        }
        #qsxLineBody [id*="GV_IdeaGrid"] tr.grd_head > th > span.lable {
            display: block; height: 18px; line-height: 18px; white-space: nowrap; text-align: center;
        }
        #qsxLineBody [id*="GV_IdeaGrid"] tr.grd_head > th > br { display: none; }
        #qsxLineBody [id*="GV_IdeaGrid"] tr.grd_head > th > hr {
            margin: 4px 0 6px !important; height: 0; border: 0; border-top: 1px solid rgba(255,255,255,.55);
        }
        #qsxLineBody [id*="GV_IdeaGrid"] tr.grd_head > th table {
            margin: 0 !important; border-spacing: 0 !important; border-collapse: collapse !important;
        }
        #qsxLineBody [id*="GV_IdeaGrid"] tr.grd_head > th table td {
            padding: 0 2px !important; vertical-align: top !important; border: 0 !important;
        }
        #qsxLineBody [id*="GV_IdeaGrid"] tr.grd_head > th input[type="text"],
        #qsxLineBody [id*="GV_IdeaGrid"] tr.grd_head > th select {
            height: 26px !important; box-sizing: border-box; margin: 0 !important; vertical-align: top;
        }
        #qsxLineBody [id*="GV_IdeaGrid"] tr.grd_head > th input[type="submit"] {
            height: 26px !important; min-width: 26px; padding: 0 6px !important; margin: 0 !important;
        }
        /* Flat blue grid headers (no legacy gradient), same as Invoice. */
        .qtn-app .grd_head,
        .qtn-app td.grd_head,
        .qtn-app th.grd_head { background: #2563eb !important; background-image: none !important; }
    </style>

    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="../webservice/SearchList.asmx" />
                <asp:ServiceReference Path="../webservice/ProductionExpensesService.asmx" />
            </Services>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <div id="qsxFitRoot"><div class="qsx-page qtn-app">
                <%-- Blue page-header card (matches the Invoice redesign) --%>
                <div class="qsx-header">
                    <div class="qsx-header__left">
                        <div class="qsx-header__icon">&#128176;</div>
                        <div>
                            <div class="qs-title">Production Expenses</div>
                            <div class="qs-subtitle">Manufacture / Transaction Entry</div>
                        </div>
                    </div>
                    <div class="qsx-header__right">
                        <%-- Action bar relocated from the old bottom bar. --%>
                        <div class="qsx-header__actions">
                            <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                        <%-- Last voucher number pill (was the Last_VNO / arrow images). --%>
                        <span class="qsx-lastno" title="Last voucher number">Last:&nbsp;
                            <asp:UpdatePanel ID="pnlLastVoucherNo" runat="server" ChildrenAsTriggers="False" UpdateMode="Conditional" RenderMode="Inline">
                                <ContentTemplate>
                                    <asp:Label ID="lblLastVoucherNo" runat="server" CssClass="lbl_invoice" Text="12"></asp:Label>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </span>
                    </div>
                </div>
                <table cellspacing="0" cellpadding="0" width="853" border="0" class="bor_table" align="center">
                    <tr style="display: none;">
                        <td class="head">Production Expenses</td>
                    </tr>
                    <tr>
                        <td height="20">
                            <asp:HiddenField ID="hidID" runat="server" />
                            <asp:HiddenField ID="hidyear" runat="server" />
                            <asp:HiddenField ID="hidGridFormat" runat="server" />
                            <asp:HiddenField ID="hid_LedgerID" runat="server" />
                            <asp:HiddenField ID="hidDate" runat="server" />
                            <asp:HiddenField ID="HidPopUp" runat="server" />
                            <asp:HiddenField ID="hid_SessClear" runat="server" />

          <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>

                        </td>
                    </tr>
                    <!--Top-->
                    <tr>
                        <td>
                            <div class="qs-card qs-gap qsx-headcard qsx-headcard--top">
                                <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Header Details</div>
                                <div class="qs-card__body">
                                <%-- Rows follow the tab order, left to right: V.No(1)|Date(2-3),
                                     Ledger Name(4)|Type Cash(5) / Credit(6). TabIndex values are the original ones. --%>
                                <div class="qsx-head-grid">
                                    <!--Left-->
                                    <div class="qsx-col">
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">V.No</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:TextBox ID="txtVoucherNo" TabIndex="1" runat="server" Width="80" CssClass="txtbox"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Ledger Name</span></div>
                                            <div class="qs-form-row__ctrl qsx-sl">
                                                <usrctrl:SearchList ID="usrctrlLedgerName" TabIndex="4" runat="server" MaxLength="50" UsrCtrlWidth="220" UsrCtrlListWidth="230" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnLedgerselected();" ValidateJsFn="fnLedgerValidate();" WebServiceName="ProductionExpensesService" WebFunctionName="GetLedgerOpen"></usrctrl:SearchList>
                                            </div>
                                        </div>
                                    </div>
                                    <!--End Left-->
                                    <!--Right-->
                                    <div class="qsx-col">
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Date</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:UpdatePanel ID="UpdatePaneldate" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <div class="qsx-igrp">
                                                            <asp:TextBox ID="txtDate" TabIndex="2" runat="server" MaxLength="50" CssClass="txtbox_disable" Enabled="false" BorderWidth="1px"></asp:TextBox>
                                                            <div style="display: inline-block;" id="divdt" runat="server">
                                                                <button id="btnDate" class="btn" tabindex="3" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                                                            </div>
                                                        </div>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Type</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:Panel ID="pnlCheck" runat="server">
                                                    <asp:RadioButton ID="chkCash" runat="server" CssClass="lbl_chk" Text="Cash" GroupName="optVmode" value="1" onclick="fnCashCredit();" TabIndex="5"></asp:RadioButton>
                                                    <asp:RadioButton ID="chkCredit" runat="server" CssClass="lbl_chk" Text="Credit" GroupName="optVmode" value="2" onclick="fnCashCredit();" TabIndex="6"></asp:RadioButton>
                                                </asp:Panel>
                                            </div>
                                        </div>
                                    </div>
                                    <!--End Right-->
                                </div><%-- /qsx-head-grid --%>
                                </div><%-- /qs-card__body --%>
                            </div><%-- /qs-card Header Details --%>
                        </td>
                    </tr>
                    <!--End Top-->
                    <!--Middle-->
                    <tr>
                        <td>
                            <table class="qsx-gridwrap" cellspacing="0" cellpadding="0" border="0">
                                <tr>
                                    <td>
                                        <div class="qs-card qs-gap qsx-gridcard">
                                            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Expense Items</div>
                                            <div class="qs-card__body" id="qsxLineBody" style="padding: 10px 12px; overflow-x: auto; max-width: 100%;">
                                                <usrctrl:GRID ID="THIRDLEVEL" runat="server"></usrctrl:GRID>
                                            </div>
                                        </div>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <!--End Middle-->
                    <!--Bottom-->
                    <tr>
                        <td>
                            <div class="qs-card qs-gap qsx-headcard">
                                <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Additional Details</div>
                                <div class="qs-card__body">
                                <div class="qsx-head-grid">
                                    <!--Left-->
                                    <div class="qsx-col">
                                        <div class="qs-form-row qs-form-row--top">
                                            <div class="qs-form-row__label"><span class="qs-label">Remarks</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:TextBox ID="txtRemarks" runat="server" CssClass="txtbox" TextMode="MultiLine" Width="233" Height="50" TabIndex="28"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                    <!--End Left-->
                                    <!--Right-->
                                    <div class="qsx-col"></div>
                                    <!--End Right-->
                                </div><%-- /qsx-head-grid --%>
                                </div><%-- /qs-card__body --%>
                            </div><%-- /qs-card Additional Details --%>
                        </td>
                    </tr>
                    <!--End Bottom-->
                    <tr>
                        <td height="10"></td>
                    </tr>
                </table>
                </div></div><%-- /qsx-page /qsxFitRoot --%>
            </ContentTemplate>
        </asp:UpdatePanel>
        <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    </div>
    <script type="text/javascript">
        // Tab order (04-12-2026, user request): after the last grid field
        // (Total Amount, TabIndex 23) go to the grid's Add/Update, then Clear,
        // then Remarks (28). Only tabIndex is set — no click/handler changes.
        // Re-applied after every partial postback because the grid re-renders.
        function qsxGridTabOrder() {
            var body = document.getElementById('qsxLineBody');
            if (!body) return;
            var add = body.querySelector('input[id$="GridView_btnAdd"]');
            var upd = body.querySelector('input[id$="GridView_btnUpdate"]');
            var clr = body.querySelector('input[id$="SECONDLEVEL_btnClear"]');
            if (add) add.tabIndex = 25;
            if (upd) upd.tabIndex = 25;
            if (clr) clr.tabIndex = 26;
        }
        qsxGridTabOrder();
        if (window.Sys && Sys.WebForms && Sys.WebForms.PageRequestManager) {
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(qsxGridTabOrder);
        }
    </script>
    <br />
</asp:Content>
