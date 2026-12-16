<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_PriceList.aspx.vb" Inherits="Reports_RP_PriceList" title="Untitled Page" %>
<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx"  %>    
<%@ Register TagPrefix="usrctrl" TagName="AMDVC"	Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Header"	Src="~/Usr_Ctrl/UsrCtrk_ItemSearchQuery_Stock_Property.ascx"  %> 
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar-setup.js" type="text/javascript" ></script>
<script language='javascript' src="../js/calendar1.js" type="text/javascript" ></script>
<script language='javascript' src="../js/RP_DateCompare_Job.js" type="text/javascript" ></script>
<script language='javascript' src="../js/ideavalidation.js" type="text/javascript" ></script>
<script language='javascript' src="../js/RP_PriceList.js" type="text/javascript" ></script>
<script language='javascript' src="../js/UsrCtrlReport.js" type="text/javascript" ></script>

    <!-- Redesign: qsx header, Filter card (Date + Branch, item search panel), Report card shown once a report
         is rendered. Original markup: RP_PriceList.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* report-redesign.css hides a filter card that has no PnlDateFilter panel; keep it visible. */
        .qtn-app .qsx-filtercard { display: block !important; position: relative; z-index: 20; overflow: visible !important; }
        .qtn-app .qsx-filtercard .qs-card__body { overflow: visible !important; }
        .qtn-app .prl-grid.qrg-fgrid { grid-template-columns: max-content 160px max-content 220px; justify-content: center; column-gap: 14px; }
        .qtn-app .prl-grid > .prl-right { padding-left: 40px; }
        .qtn-app .prl-grid select.txtbox { width: 100% !important; }        /* Item search panel (Part Number / Item Name / Property Group and the property rows):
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

        /* Crystal report: centred in its card, scrolls sideways if wider than the card. */
        .qtn-app .qrg-crystal { display: flex; flex-direction: column; align-items: safe center; overflow-x: auto; }
        /* Report card only while a report is shown (viewer child IDs start with "...CRVPriceList_"). */
        .qtn-app .qrg-rptcard:not(:has([id*="CRVPriceList_"])) { display: none; }
    </style>

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="../WebService/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>

    <div style="display: none;">
        <asp:HiddenField ID="hidCurrDt" runat="server" />
        <asp:HiddenField ID="hidMechanic" runat="server" />
        <asp:HiddenField ID="Hid_postback" runat="server"></asp:HiddenField>
    </div>

    <div id="qsxFitRoot">
    <div class="qsx-page qtn-app">
        <div class="qsx-header">
            <div class="qsx-header__left">
                <div class="qsx-header__icon">&#128176;</div>
                <div>
                    <div class="qs-title">Price List</div>
                    <div class="qs-subtitle">Reports</div>
                </div>
            </div>
        </div>

        <div class="qrg-err">
            <asp:Label runat="server" ID="lblErrMsg" CssClass="error_msg"></asp:Label>
        </div>

        <!--Filter-->
        <div class="qs-card qs-gap qsx-filtercard">
            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filter</div>
            <div class="qs-card__body">
                <div class="qrg-fgrid prl-grid">
                    <span class="qs-label">Date</span>
                    <div class="qrg-date">
                        <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" maxlength="50" type="text" readonly="readOnly" />
                        <button id="btnDate" type="reset" causesvalidation="false" class="btn" title="Pick date">&#128197;</button>
                    </div>
                    <span class="qs-label prl-right">Branch</span>
                    <div>
                        <asp:DropDownList runat="server" ID="cboBranch" CssClass="txtbox" TabIndex="3"></asp:DropDownList>
                    </div>
                </div>
                <div class="qrg-property">
                    <table border="0" cellpadding="0" cellspacing="0" class="bor_table">
                        <tr>
                            <td><usrctrl:header id="GRID" runat="server"></usrctrl:header></td>
                        </tr>
                    </table>
                </div>
                <div class="qrg-actions">
                    <asp:Button runat="server" ID="btnSearch" CssClass="btn" Text="Search" TabIndex="9" OnClientClick="return fnDtValidate();"></asp:Button>
                    <asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear" TabIndex="10"></asp:Button>
                </div>
            </div>
        </div>

        <!--Report-->
        <div class="qs-card qs-gap qrg-rptcard">
            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Report</div>
            <div class="qs-card__body qrg-crystal">
                <CR:CrystalReportViewer id="CRVPriceList" HyperlinkTarget="_new" runat="server" AutoDataBind="true" HasSearchButton="False" HasToggleGroupTreeButton="False" ToolPanelView="None"></CR:CrystalReportViewer>
            </div>
        </div>
    </div>
    </div>
</asp:Content>