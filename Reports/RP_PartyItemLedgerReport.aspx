<%@ Page Title="Party Item Ledger Report" Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="RP_PartyItemLedgerReport.aspx.vb" Inherits="Reports_RP_PartyItemLedgerReport" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Header" Src="~/Usr_Ctrl/UsrCtrk_ItemSearchQuery_Stock_Property.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='JavaScript' src="../js/RP_PartyItemLedgerReport.js?v=1" type='text/javascript'></script>

    <script language='JavaScript' src="../js/UsrCtrl.js" type='text/javascript'></script>

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/UsrCtrlReport.js" type="text/javascript"></script>

    <!-- Redesign: qsx header, Filter card laid out like the old page (with the item search panel and
         the Order By box), Report card shown only while a report is loaded.
         Original markup: RP_PartyItemLedgerReport.aspx.bak_predesign. All control IDs unchanged. -->    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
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
        /* Filter laid out like the old page:
             Date From [..] To [..]   Branch [....]   Stock Point [....]
             Status [..]    SerialNo Type [..]   [x] Each Ledger in New Page   For [..]
                                                        Name [..........]
           Filter grid and item-search box share one centred block, so Date From/Status start at the
           box's left edge. */
        .qtn-app .srg-wrap { width: fit-content; margin: 0 auto; }
        .qtn-app .srg-grid.qrg-fgrid { grid-template-columns: max-content 140px max-content 140px max-content 175px max-content 195px; justify-content: start; }
        .qtn-app .srg-grid > .qs-label:first-child { padding-left: 12px; }
        .qtn-app .srg-grid > .srg-to { padding-left: 0; }
        .qtn-app .srg-wrap .qrg-property table.bor_table { width: 100% !important; }
        /* Report card only while a report is shown: once loaded, the viewer renders child
           elements whose IDs start with "...ItemLedger_" (toolbar, pages). */
        .qtn-app .qrg-rptcard:not(:has([id*="ItemLedger_"])) { display: none; }
        .qtn-app .srg-grid .srg-chk { grid-column: span 2; padding-left: 14px; }
        .qtn-app .srg-grid .srg-chk span.lbl_chk label { white-space: nowrap; }
        /* Name (shown by the page only when For is Customer / Supplier) under For. */
        .qtn-app .srg-grid > .pil-name { grid-column: 5; text-align: right; white-space: nowrap; padding-left: 14px; }
        .qtn-app .srg-grid > .pil-data { grid-column: 6 / span 3; min-width: 0; }
        .qtn-app .qrg-cust select[id$="lstitems"] { width: 100% !important; min-width: 290px; box-sizing: border-box; background: #fff; }    </style>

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
                <div class="qsx-header__icon">&#129309;</div>
                <div>
                    <div class="qs-title"><asp:Label ID="lblTitle" runat="Server"></asp:Label></div>
                    <div class="qs-subtitle">Stock / Reports</div>
                </div>
            </div>
        </div>
        <div style="display: none;">
            <asp:HiddenField ID="Hid_postback" runat="server"></asp:HiddenField>
            <asp:HiddenField ID="hidButtunStatus" runat="server"></asp:HiddenField>
            <asp:HiddenField ID="hid_usrctrlProperty" runat="server"></asp:HiddenField>
            <asp:HiddenField ID="hidLedgerType" runat="server" />
            <asp:HiddenField ID="hidSupplier" runat="server" />
            <asp:HiddenField ID="hidSupplierID" runat="server" />
        </div>

        <div class="qrg-err">
            <asp:Label ID="lblerrmsg" runat="server" CssClass="error_msg"></asp:Label>
        </div>

        <!--Filter-->
        <div class="qs-card qs-gap qsx-filtercard">
            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filter</div>
            <div class="qs-card__body">
                <div class="srg-wrap">
                <div class="qrg-fgrid srg-grid">                    <span class="qs-label">Date From</span>
                    <div class="qrg-date">
                        <input id="txtDtFrom" class="txtbox_date" type="text" runat="server" readonly="readOnly" width="90px" tabindex="1" />
                        <button id="btnDtFrom" class="btn" type="reset" causesvalidation="false" tabindex="2" title="Pick date">&#128197;</button>
                    </div>
                    <span class="qs-label srg-to">To</span>
                    <div class="qrg-date">
                        <input id="txtDtTo" class="txtbox_date" type="text" runat="server" readonly="readOnly" width="90px" tabindex="3" />
                        <button id="btnDtTo" class="btn" type="reset" causesvalidation="false" tabindex="4" title="Pick date">&#128197;</button>
                    </div>
                    <span class="qs-label">Branch</span>
                    <div>
                        <asp:DropDownList ID="cboBranch" runat="server" CssClass="txtbox" TabIndex="5" onchange="fnbranch();"></asp:DropDownList>
                    </div>
                    <span class="qs-label">Stock Point</span>
                    <div>
                        <asp:DropDownList ID="cboStockPoint" runat="server" CssClass="txtbox" onchange="fnstockpoint();" TabIndex="6"></asp:DropDownList>
                    </div>
                    <span class="qs-label">Status</span>
                    <div>
                        <asp:DropDownList ID="cboStatus" TabIndex="7" runat="server" CssClass="txtbox">
                            <asp:ListItem Value="-1">All</asp:ListItem>
                            <asp:ListItem Selected="True" Value="1">Active</asp:ListItem>
                            <asp:ListItem Value="0">InActive</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <span class="qs-label">SerialNo Type</span>
                    <div>
                        <asp:DropDownList ID="cboSerialNoType" TabIndex="8" runat="server" CssClass="txtbox">
                            <asp:ListItem Selected="True" Value="-1">All</asp:ListItem>
                            <asp:ListItem Value="0">No SerialNo</asp:ListItem>
                            <asp:ListItem Value="1">Single Item</asp:ListItem>
                            <asp:ListItem Value="2">Pack Item</asp:ListItem>
                            <asp:ListItem Value="3">Batch Item</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="srg-chk">
                        <asp:CheckBox ID="chkOnNewPage" runat="server" Text="Each Ledger in New Page" CssClass="lbl_chk" TabIndex="9"></asp:CheckBox>
                    </div>
                    <span class="qs-label">For</span>
                    <div>
                        <asp:DropDownList ID="cboLedgerType" TabIndex="10" runat="server" CssClass="txtbox" onchange="fnLedgerType();">
                            <asp:ListItem Selected="True" Value="0">All</asp:ListItem>
                            <asp:ListItem Value="1">Customer</asp:ListItem>
                            <asp:ListItem Value="2">Supplier</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <asp:Panel ID="Pnlname" runat="server" CssClass="qs-label pil-name">Name</asp:Panel>
                    <asp:Panel ID="PnlData" runat="server" CssClass="qrg-cust pil-data">
                        <usrctrl:SearchList ID="usrctrlSupplier" TabIndex="11" runat="server" MaxLength="50"
                            UsrCtrlWidth="400" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnSupplierselected();"
                            WebServiceName="SearchList" WebFunctionName="GetData" ValidateJsFn="fnDataValidate();"></usrctrl:SearchList>
                    </asp:Panel>                </div>
                <div class="qrg-property">
                    <table border="0" cellpadding="0" cellspacing="0" class="bor_table" align="center">
                        <tr>
                            <td align="center">
                                <usrctrl:Header ID="GRID" runat="server"></usrctrl:Header>
                            </td>
                        </tr>
                    </table>
                </div>                </div>

                <div class="stk-opts">
                    <div class="stk-opts__box">
                        <div>
                            <span class="qs-label">Order By</span>
                            <asp:RadioButton ID="optPartNumber" runat="server" CssClass="lbl_chk" Text="Part Number" GroupName="optOrderBy" TabIndex="12"></asp:RadioButton>
                            <asp:RadioButton ID="optName" runat="server" CssClass="lbl_chk" Text="Name" GroupName="optOrderBy" TabIndex="13"></asp:RadioButton>
                        </div>
                    </div>
                </div>

                <div class="qrg-actions">
                    <asp:Button ID="btnSearch" OnClientClick="return btnSearch_Click();" runat="server" CssClass="btn" Text="Search" TabIndex="14"></asp:Button>
                    <asp:Button ID="btnClear" OnClientClick="buttonStatus(2);" runat="server" CssClass="btn" Text="Clear" TabIndex="15"></asp:Button>
                </div>
            </div>
        </div>

        <!--Report-->
        <div class="qs-card qs-gap qrg-rptcard">
            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Report</div>
            <div class="qs-card__body qrg-crystal">
                <CR:CrystalReportViewer ID="ItemLedger" runat="server" HyperlinkTarget="_blank" AutoDataBind="true"
                    EnableDrillDown="False" HasDrillUpButton="False" HasSearchButton="False" HasToggleGroupTreeButton="False" ToolPanelView="None"></CR:CrystalReportViewer>
            </div>
        </div>
    </div>
    </div>
</asp:Content>