<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" EnableEventValidation="false" AutoEventWireup="false" CodeFile="RP_OPeningStockStatement.aspx.vb" Inherits="Reports_RP_OPeningStock" Title="" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="Header" Src="~/Usr_Ctrl/UsrCtrk_ItemSearchQuery_Stock_Property.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='JavaScript' src="../js/RP_OpeningS.js" type='text/javascript'></script>
    <script language='JavaScript' src="../js/UsrCtrl.js" type='text/javascript'></script>
    <%--<script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>--%>
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' src="../js/UsrCtrlReport.js" type="text/javascript"></script>
    <script src="../js/BrowserPrint-3.1.250.min.js" type="text/javascript"></script>
    <script src="../js/sweetalert2@11.js" type="text/javascript"></script>
    <script src="../js/RP_StockBarcodePrint.js?v=2" type="text/javascript"></script>
    <link href="../css/stock-barcode-print.css?v=1" rel="stylesheet" type="text/css" />
    <%--<script language='javascript' src="../js/calendar1.js" type="text/javascript" ></script>--%>
    <%--<script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript" ></script>--%>
    <%--<script language='javascript' src="../js/ideavalidation.js" type="text/javascript" ></script>--%>
    <!-- Redesign: qsx header, Filter card laid out like the old page (one filter row, the item search
         panel and the options box), Report card shown only while a report is loaded.
         Original markup: RP_OPeningStockStatement.aspx.bak_predesign. All control IDs unchanged. -->    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* report-redesign.css hides a filter card that has no PnlDateFilter panel; keep it visible.
           Search lists drop down over the Report card instead of being clipped. */
        .qtn-app .qsx-filtercard { display: block !important; position: relative; z-index: 20; overflow: visible !important; }
        .qtn-app .qsx-filtercard .qs-card__body { overflow: visible !important; }
        .qtn-app .qrg-property { margin-top: 14px; }

        /* Item search panel (Part Number / Item Name / Property Group and the property rows):
           same label | field widths as Sales Delivery Return Register, so the columns line up. */
        .qtn-app .qrg-property table { width: auto !important; margin-left: auto; margin-right: auto; }
        .qtn-app .qrg-property td.lbl {
            width: 110px; min-width: 110px; text-align: right; white-space: nowrap;
            padding: 4px 8px 4px 0 !important;
        }
        .qtn-app .qrg-property td.lbl + td { width: 204px; min-width: 204px; padding: 4px 4px 4px 0 !important; }
        .qtn-app .qrg-property table:not([id$="GVProperties"]) > tbody > tr > td.lbl:nth-child(1),
        .qtn-app .qrg-property table[id$="GVProperties"] > tbody > tr > td.lbl:nth-child(2) { width: 92px; min-width: 92px; }
        .qtn-app .qrg-property table:not([id$="GVProperties"]) > tbody > tr > td.lbl:nth-child(3),
        .qtn-app .qrg-property table[id$="GVProperties"] > tbody > tr > td.lbl:nth-child(5) { width: 66px; min-width: 66px; }
        .qtn-app .qrg-property table:not([id$="GVProperties"]) > tbody > tr > td.lbl:nth-child(5),
        .qtn-app .qrg-property table[id$="GVProperties"] > tbody > tr > td.lbl:nth-child(8) { width: 92px; min-width: 92px; }
        .qtn-app .qrg-property td:not(.lbl):not(:has(*)) { width: 0 !important; padding: 0 !important; }
        .qtn-app .qrg-property td.lbl + td select { width: 200px !important; height: 26px; box-sizing: border-box; }
        /* Labels level with the middle of their 26px boxes. The search-list cells are taller than
           the box (hidden list/message rows), so align both cells to the top and give the label a
           26px line box instead of using vertical-align:middle. */
        .qtn-app .qrg-property td.lbl { vertical-align: top !important; line-height: 26px !important; }
        .qtn-app .qrg-property td.lbl + td { vertical-align: top !important; }
        .qtn-app .qrg-property td.lbl + td input.txtbox { height: 26px; box-sizing: border-box; }
        /* Same space above the fields as below them inside the blue item-search box. */
        /* The blue fill is on the user control's own table, so fill the added space with the same blue. */
        .qtn-app .qrg-property > table.bor_table > tbody > tr > td { padding-top: 8px !important; background-color: #9dc7f6; }

        /* Options strip (Order By radios etc.) in one small bordered box, centred, as on the old page.
           An option group the server hides (no input left inside) takes no divider. */
        .qtn-app .stk-opts { display: flex; justify-content: center; margin-top: 14px; }
        .qtn-app .stk-opts__box { display: inline-flex; align-items: center; border: 1px solid #c9d7e5; border-radius: 8px; background: #f7fafd; }
        .qtn-app .stk-opts__box > * { display: inline-flex; align-items: center; gap: 14px; padding: 8px 16px; }
        .qtn-app .stk-opts__box > * + * { border-left: 1px solid #c9d7e5; }
        .qtn-app .stk-opts__box > :not(:has(input)) { display: none; }
        .qtn-app .stk-opts__box span.lbl_chk, .qtn-app .stk-opts__box span.lbl_chk label { display: inline-flex; align-items: center; gap: 0.4em; white-space: nowrap; }
        .qtn-app .stk-opts__box .qs-label { padding: 0; }
        /* Crystal report: centred in its card, scrolls sideways if wider than the card. */
        .qtn-app .qrg-crystal { display: flex; flex-direction: column; align-items: safe center; overflow-x: auto; }
        /* Report card only while a report is shown: once loaded, the viewer renders child
           elements whose IDs start with "...Stock_" (toolbar, pages). */
        .qtn-app .qrg-rptcard:not(:has([id*="Stock_"])) { display: none; }
        /* Filter laid out like the old page: one centred row
             Branch [....]  Stock Point [....]  Qty [..]  Status [..]  (SerialNoType [..]  Date [..])
           The server hides SerialNoType and Date for the Opening Stock report. */
        .qtn-app .ost-row { display: flex; flex-wrap: wrap; justify-content: center; align-items: center; gap: 10px 22px; }
        .qtn-app .ost-f { display: inline-flex; align-items: center; gap: 8px; }
        .qtn-app .ost-f:not(:has(select, input)) { display: none; }
        .qtn-app .ost-f .qs-label, .qtn-app .ost-f span.lbl { padding: 0; white-space: nowrap; }
        .qtn-app .ost-f select.txtbox { height: 26px; box-sizing: border-box; }
        .qtn-app .ost-w180 select { width: 180px !important; }
        .qtn-app .ost-w195 select { width: 195px !important; }
        .qtn-app .ost-w90 select { width: 90px !important; }
        .qtn-app .ost-w110 select { width: 110px !important; }
        .qtn-app .ost-f .qrg-date input { width: 110px !important; }
    </style>
    <asp:ScriptManager ID="SM_OpeningStock" runat="server">
        <Services>
            <asp:ServiceReference Path="../webservice/RP_OpeningStockService.asmx"></asp:ServiceReference>
            <asp:ServiceReference Path="../WebService/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <div id="qsxFitRoot">
    <div class="qsx-page qtn-app">
        <div class="qsx-header">
            <div class="qsx-header__left">
                <div class="qsx-header__icon">&#128230;</div>
                <div>
                    <div class="qs-title"><asp:Label ID="lblTitle" runat="Server"></asp:Label></div>
                    <div class="qs-subtitle">Stock / Reports</div>
                </div>
            </div>
        </div>
        <div style="display: none;">
            <asp:HiddenField ID="Hid_postback" runat="server"></asp:HiddenField>
            <asp:HiddenField ID="hid_Curdate" runat="server"></asp:HiddenField>
        </div>

        <div class="qrg-err">
            <asp:Label ID="lblerrmsg" runat="server" CssClass="error_msg"></asp:Label>
        </div>

        <!--Filter-->
        <div class="qs-card qs-gap qsx-filtercard">
            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filter</div>
            <div class="qs-card__body">
                <div class="ost-row">
                    <div class="ost-f ost-w180">
                        <span class="qs-label">Branch</span>
                        <asp:DropDownList ID="cboBranch" TabIndex="1" runat="server" onchange="fnbranch();" CssClass="txtbox"></asp:DropDownList>
                    </div>
                    <div class="ost-f ost-w195">
                        <span class="qs-label">Stock Point</span>
                        <asp:UpdatePanel ID="upl_StockPoint" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:DropDownList ID="cboStockPoint" TabIndex="2" runat="server" onchange="fnstockpoint();" CssClass="txtbox"></asp:DropDownList>
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="cboBranch" EventName="SelectedIndexChanged"></asp:AsyncPostBackTrigger>
                            </Triggers>
                        </asp:UpdatePanel>
                    </div>
                    <div class="ost-f ost-w90">
                        <span class="qs-label">Qty</span>
                        <asp:UpdatePanel ID="upl_Qty" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:DropDownList ID="cboQty" TabIndex="3" runat="server" CssClass="txtbox">
                                    <asp:ListItem Selected="True" Value="-1">All</asp:ListItem>
                                    <asp:ListItem Value="1">=0</asp:ListItem>
                                    <asp:ListItem Value="2"><>0</asp:ListItem>
                                    <asp:ListItem Value="3">>0</asp:ListItem>
                                    <asp:ListItem Value="4"><0</asp:ListItem>
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                    <div class="ost-f ost-w90">
                        <span class="qs-label">Status</span>
                        <asp:UpdatePanel ID="upl_ItemStatus" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:DropDownList ID="cboIsActive" TabIndex="4" runat="server" CssClass="txtbox">
                                    <asp:ListItem Selected="True" Value="-1">All</asp:ListItem>
                                    <asp:ListItem Value="1">Active</asp:ListItem>
                                    <asp:ListItem Value="0">InActive</asp:ListItem>
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                    <div class="ost-f ost-w110">
                        <asp:Label ID="lbl_SerialNo" class="lbl qs-label" runat="server" Text="SerialNoType"></asp:Label>
                        <asp:DropDownList ID="cboSerialNoType" TabIndex="3" runat="server" CssClass="txtbox">
                            <asp:ListItem Selected="True" Value="4">All</asp:ListItem>
                            <asp:ListItem Value="0">No SerialNo</asp:ListItem>
                            <asp:ListItem Value="1">Single Item</asp:ListItem>
                            <asp:ListItem Value="2">Pack Item</asp:ListItem>
                            <asp:ListItem Value="3">Batch Item</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div id="divDate" runat="server" class="ost-f">
                        <span class="qs-label">Date</span>
                        <div class="qrg-date">
                            <input id="txtDtAsOn" class="txtbox_date" tabindex="5" readonly="readonly" type="text" name="text" runat="server" width="90px" />
                            <button id="btnDtAsOn" class="btn" tabindex="6" onclick="return btnDt_onclick()" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                        </div>
                    </div>
                </div>
                <div class="qrg-property">
                    <table border="0" cellpadding="0" cellspacing="0" class="bor_table" align="center">
                        <tr>
                            <td align="center">
                                <usrctrl:Header ID="GRID" runat="server"></usrctrl:Header>
                            </td>
                        </tr>
                    </table>
                </div>
                <div class="stk-opts">
                    <div class="stk-opts__box">
                        <div>
                            <span class="qs-label">Order By</span>
                            <asp:RadioButton ID="optPartNumber" TabIndex="13" runat="server" CssClass="lbl_chk" GroupName="optOrderBy" Text="Part Number"></asp:RadioButton>
                            <asp:RadioButton ID="optName" runat="server" CssClass="lbl_chk" GroupName="optOrderBy" Text="Name" TabIndex="14"></asp:RadioButton>
                        </div>
                        <asp:UpdatePanel ID="upl_RepType" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:RadioButton ID="optConsolidated" TabIndex="15" runat="server" CssClass="lbl_chk" GroupName="optReport" Text="Consolidated"></asp:RadioButton>
                                <asp:RadioButton ID="optDetailed" runat="server" CssClass="lbl_chk" GroupName="optReport" Text="Detailed" TabIndex="16"></asp:RadioButton>
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="cboBranch" EventName="SelectedIndexChanged"></asp:AsyncPostBackTrigger>
                            </Triggers>
                        </asp:UpdatePanel>
                        <div>
                            <asp:CheckBox ID="chkTransit" runat="server" CssClass="lbl_chk" Text="Include Transit Stock" TabIndex="15"></asp:CheckBox>
                        </div>
                    </div>
                </div>

                <div class="qrg-actions">
                    <asp:Button ID="btnSearch" TabIndex="16" OnClientClick="return fnDtValidate();" runat="server" CssClass="btn" Text="Search"></asp:Button>
                    <asp:Button ID="btnClear" TabIndex="17" runat="server" CssClass="btn" Text="Clear"></asp:Button>
                    <asp:PlaceHolder ID="phBarcode" runat="server" Visible="false">
                        <button type="button" class="btn bcp-launch" tabindex="18" onclick="bcpOpen();" title="Print barcode stickers for the items in this report">
                            <svg width="12" height="12" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.4" style="vertical-align: -2px"><rect x="3" y="3" width="7" height="7" rx="1" /><rect x="14" y="3" width="7" height="7" rx="1" /><rect x="3" y="14" width="7" height="7" rx="1" /><path d="M14 14h3v3h-3zM20 14v.01M14 20h.01M17 20h4v-3" /></svg>
                            Barcode Print</button>
                    </asp:PlaceHolder>
                </div>
            </div>
        </div>
        <!--Report-->
        <div class="qs-card qs-gap qrg-rptcard">
            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Report</div>
            <div class="qs-card__body qrg-crystal">
                <CR:CrystalReportViewer ID="Stock" runat="server" AutoDataBind="true" EnableDrillDown="False" HasDrillUpButton="False" HasSearchButton="False" HasToggleGroupTreeButton="False" ToolPanelView="None"></CR:CrystalReportViewer>
            </div>
        </div>
    </div>
    </div>

    <%-- ============ Barcode Print popups (driven by js/RP_StockBarcodePrint.js) ============ --%>
    <div class="bcp-overlay" id="bcpMain">
        <div class="bcp-pop">
            <div class="bcp-pophd"><span>Barcode Print</span><button type="button" class="bcp-x" data-bcp-close="bcpMain" title="Close">&#10005;</button></div>
            <div class="bcp-popbody">
                <div class="bcp-card">
                    <div class="bcp-cardhd">
                        <div class="bcp-ic"><svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="#fff" stroke-width="2"><rect x="3" y="3" width="7" height="7" rx="1" /><rect x="14" y="3" width="7" height="7" rx="1" /><rect x="3" y="14" width="7" height="7" rx="1" /><path d="M14 14h3v3h-3zM20 14v.01M14 20h.01M17 20h4v-3" /></svg></div>
                        <div><h4>Barcode Print</h4><p id="bcpMainSub"></p></div>
                    </div>
                    <div class="bcp-tools">
                        <div class="bcp-seg" id="bcpTypeSeg"></div>
                        <input type="text" class="bcp-search" id="bcpSearch" placeholder="Search part # / item..." autocomplete="off" />
                        <div class="bcp-right">Default stickers for non-serial:
                            <div class="bcp-seg" id="bcpDefSeg"><button type="button" data-d="stock" class="on">= Stock qty</button><button type="button" data-d="1">1 each</button><button type="button" data-d="0">0</button></div>
                        </div>
                    </div>
                    <div class="bcp-gridwrap" style="max-height: 420px">
                        <table class="bcp-g">
                            <thead><tr><th style="width: 42px"><input type="checkbox" id="bcpAll" title="Select / unselect all listed rows" /></th><th>Part #</th><th>Item</th><th>UOM</th><th>Stock</th><th>Type</th><th>Serial No</th><th style="width: 120px">#Stickers</th></tr></thead>
                            <tbody id="bcpBody"></tbody>
                        </table>
                    </div>
                    <div class="bcp-pager" id="bcpPager"></div>
                    <div class="bcp-foot">
                        <div class="bcp-tot">Selected items <b id="bcpTSel">0</b> &middot; Stickers (selected) <b id="bcpTSelSt">0</b> &middot; All rows <b id="bcpTAll">0</b></div>
                        <div class="bcp-warn" id="bcpOddWarn" style="display: none">&#9888; Odd sticker count leaves one label empty on the 2-up roll.</div>
                        <div class="bcp-btns"><button type="button" class="bcp-btnp" id="bcpPrint">&#128424; Print</button><button type="button" class="bcp-btnp" id="bcpPrintAll">&#128424; Print All</button></div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div class="bcp-overlay" id="bcpSer" style="z-index: 1045">
        <div class="bcp-pop bcp-sm">
            <div class="bcp-pophd"><span>Select Serial Numbers</span><button type="button" class="bcp-x" id="bcpSerX" title="Close">&#10005;</button></div>
            <div class="bcp-popbody">
                <div class="bcp-card">
                    <div class="bcp-cardhd" style="padding-bottom: 10px">
                        <div class="bcp-ic v"><svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="#fff" stroke-width="2"><path d="M4 6h16M4 12h16M4 18h10" /></svg></div>
                        <div><h4>Select Serial Numbers</h4><p>Tick the serials to print. Type or scan a serial and press Enter to tick it.</p></div>
                    </div>
                    <div class="bcp-strip" id="bcpSerStrip"></div>
                    <div class="bcp-tools">
                        <input type="text" class="bcp-search" id="bcpSSearch" placeholder="Search / scan serial no..." autocomplete="off" />
                        <div class="bcp-right">Range <input type="text" class="bcp-rng" id="bcpRFrom" placeholder="From serial" autocomplete="off" /> to <input type="text" class="bcp-rng" id="bcpRTo" placeholder="To serial" autocomplete="off" /> <button type="button" class="bcp-sbtn" id="bcpRBtn">Select range</button></div>
                    </div>
                    <div class="bcp-gridwrap">
                        <table class="bcp-g">
                            <thead><tr><th style="width: 42px"><input type="checkbox" id="bcpSAll" title="Select / unselect all listed serials" /></th><th>Serial No</th><th>Stock Point</th><th>Receipt Ref</th><th>Status</th><th style="width: 110px">#Stickers</th></tr></thead>
                            <tbody id="bcpSBody"></tbody>
                        </table>
                    </div>
                    <div class="bcp-foot">
                        <div class="bcp-tot">Selected <b id="bcpSCnt">0</b> of <span id="bcpSTotal">0</span> &middot; Stickers <b id="bcpSSt">0</b></div>
                        <div class="bcp-right" style="margin-left: 6px">Stickers per serial <input type="text" class="bcp-qty" id="bcpPerSer" value="1" style="width: 50px" autocomplete="off" /> <button type="button" class="bcp-sbtn" id="bcpApply">Apply to selected</button></div>
                        <div class="bcp-btns"><button type="button" class="bcp-btng" id="bcpSerCancel">Cancel</button><button type="button" class="bcp-btnp" id="bcpSerOk">&#10003; OK</button></div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div class="bcp-overlay" id="bcpPrev" style="z-index: 1050">
        <div class="bcp-pop bcp-sm">
            <div class="bcp-pophd"><span>Print Preview</span><button type="button" class="bcp-x" data-bcp-close="bcpPrev" title="Close">&#10005;</button></div>
            <div class="bcp-popbody">
                <div class="bcp-card">
                    <div class="bcp-cardhd">
                        <div class="bcp-ic">&#128424;</div>
                        <div><h4 id="bcpPvTitle">Labels</h4><p id="bcpPvSub"></p></div>
                        <div class="bcp-right"><div class="bcp-seg" id="bcpPvSeg"><button type="button" class="on" data-v="lbl">Labels</button><button type="button" data-v="epl">EPL commands</button></div></div>
                    </div>
                    <div style="padding: 0 16px 16px"><div id="bcpPvLabels" class="bcp-labels"></div><pre id="bcpPvEpl" class="bcp-epl" style="display: none"></pre></div>
                    <div class="bcp-foot"><div class="bcp-tot" id="bcpPvNote"></div><div class="bcp-btns"><button type="button" class="bcp-btng" data-bcp-close="bcpPrev">Close</button><button type="button" class="bcp-btnp" id="bcpPvSend">&#128424; Send to printer</button></div></div>
                </div>
            </div>
        </div>
    </div>
    <div class="bcp-toast" id="bcpToast"></div>
</asp:Content>
