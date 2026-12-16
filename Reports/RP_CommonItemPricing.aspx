<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_CommonItemPricing.aspx.vb" Inherits="Reports_RP_CommonItemPricing" Title="Common Item Pricing" %>

<%@ Register TagPrefix="usrctrl" TagName="GridExporter" Src="~/Usr_Ctrl/GRIDExport.ascx" %>
<%@ Register Assembly="DevExpress.Web.v19.2" Namespace="DevExpress.Web"
    TagPrefix="dxe" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>


<%--<%@ Register Assembly ="DevExpress.XtraRichEdit.v8.3,Version=8.3.4.0, Culture=neutral, PublicKeyToken=5377c8e3b72b4073"
    Namespace ="DevExpress.XtraRichEdit" TagPrefix ="dxre" %>--%>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Header" Src="~/Usr_Ctrl/UsrCtrk_ItemSearchQuery_Stock_Property.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>
    <script language='javascript' src="../js/RP_DateCompare_Job.js" type="text/javascript"></script>
    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>
    <script language='javascript' src="../js/RP_CommonItemPricing.js" type="text/javascript"></script>
    <script language='javascript' src="../js/UsrCtrlReport.js" type="text/javascript"></script>

    <!-- Redesign: qsx header, Filter card (Date + item search panel), Result card with the grid and the
         export tools in its heading. Original markup: RP_CommonItemPricing.aspx.bak_predesign. IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* report-redesign.css hides a filter card that has no PnlDateFilter panel; keep it visible. */
        .qtn-app .qsx-filtercard { display: block !important; position: relative; z-index: 20; overflow: visible !important; }
        .qtn-app .qsx-filtercard .qs-card__body { overflow: visible !important; }
        .qtn-app .cip-grid.qrg-fgrid { grid-template-columns: max-content 160px; justify-content: center; column-gap: 14px; }        /* Item search panel (Part Number / Item Name / Property Group and the property rows):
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

        /* Result card: export tools (GRIDExport control renders table rows) on the right of the heading */
        .qtn-app .cip-rescard .qs-section-hd { display: flex; align-items: center; gap: 10px; }
        .qtn-app .cip-export { margin-left: auto; border-collapse: collapse; }
        .qtn-app .cip-export td { padding: 0; vertical-align: middle; white-space: nowrap; }
        .qtn-app .cip-export br { display: none; }
        .qtn-app .cip-export .error_msg:empty { display: none; }
        .qtn-app .cip-export select { height: 26px; width: 90px !important; margin-right: 6px; border-radius: var(--qs-r-sm); border: 1px solid rgba(255,255,255,.6); font-family: var(--qs-font); font-size: var(--qs-fs-sm); text-transform: none; letter-spacing: 0; }
        .qtn-app .cip-export .btn { background: #fff !important; color: #24598c !important; border: 1px solid #fff !important; box-shadow: none; height: 26px; }
        .qtn-app .cip-body { overflow-x: auto; }
        .qtn-app .cip-body [id$="gvwCommonItemPricing"] { margin-left: auto !important; margin-right: auto !important; }
    </style>

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="../WebService/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>

    <div style="display: none;">
        <asp:HiddenField ID="hidCurrDt" runat="server" />
    </div>

    <div id="qsxFitRoot">
    <div class="qsx-page qtn-app">
        <div class="qsx-header">
            <div class="qsx-header__left">
                <div class="qsx-header__icon">&#127991;</div>
                <div>
                    <div class="qs-title">Common Item Pricing</div>
                    <div class="qs-subtitle">Reports</div>
                </div>
            </div>
        </div>

        <div class="qrg-err">
            <asp:Label runat="server" ID="lblerrmsg" CssClass="error_msg"></asp:Label>
        </div>

        <!--Filter-->
        <div class="qs-card qs-gap qsx-filtercard">
            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filter</div>
            <div class="qs-card__body">
                <div class="qrg-fgrid cip-grid">
                    <asp:Label ID="lblDate" runat="server" Text="Date" CssClass="qs-label"></asp:Label>
                    <div class="qrg-date">
                        <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" maxlength="50" type="text" readonly="readOnly" />
                        <button id="btnDate" type="reset" causesvalidation="false" class="btn" title="Pick date">&#128197;</button>
                    </div>
                </div>
                <div class="qrg-property">
                    <table border="0" cellpadding="0" cellspacing="0" class="bor_table">
                        <tr>
                            <td><usrctrl:Header ID="GRID" runat="server"></usrctrl:Header></td>
                        </tr>
                    </table>
                </div>
                <div class="qrg-actions">
                    <asp:Button runat="server" ID="btnSearch" CssClass="btn" Text="Search" TabIndex="9" OnClientClick="return fnDtValidate();"></asp:Button>
                    <asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear" TabIndex="10"></asp:Button>
                </div>
            </div>
        </div>

        <!--Result-->
        <div class="qs-card qs-gap cip-rescard">
            <div class="qs-section-hd">
                <div class="qs-section-hd__dot"></div>Result
                <table class="cip-export">
                    <usrctrl:GridExporter ID="gvwExporter" runat="server"></usrctrl:GridExporter>
                </table>
            </div>
            <div class="qs-card__body cip-body">
                <dxwgv:ASPxGridView ID="gvwCommonItemPricing" runat="server" AutoGenerateColumns="False"
                    Width="772px" ClientInstanceName="gvwCommonItemPricing" CssClass="qfu-grid">
                    <Columns>
                        <%--        <dxwgv:GridViewDataColumn FieldName ="" Caption ="" Visible ="true" VisibleIndex ="0" Width="100">
        <HeaderStyle HorizontalAlign ="Center" />
        <CellStyle HorizontalAlign ="Left" >
        </CellStyle>
        </dxwgv:GridViewDataColumn>--%>
                        <dxwgv:GridViewDataColumn FieldName="PartNumber" Caption="Part Number" Visible="true"
                            VisibleIndex="0" Width="150">
                            <HeaderStyle HorizontalAlign="Center" />
                            <CellStyle HorizontalAlign="Left">
                            </CellStyle>
                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewDataColumn FieldName="ItemName" Caption="Item Name" Visible="true"
                            VisibleIndex="1" Width="400">
                            <HeaderStyle HorizontalAlign="Center" />
                            <CellStyle HorizontalAlign="Left">
                            </CellStyle>
                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewDataColumn FieldName="ItemID" Caption="ItemID" Visible="false" VisibleIndex="2"
                            Width="100">
                            <HeaderStyle HorizontalAlign="Center" />
                            <CellStyle HorizontalAlign="Left">
                            </CellStyle>
                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewDataColumn FieldName="SaleRate" Caption="Sale Rate" Visible="true"
                            VisibleIndex="4" Width="100">
                            <HeaderStyle HorizontalAlign="Center" />
                            <CellStyle HorizontalAlign="Right">
                            </CellStyle>
                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewDataColumn FieldName="PurchaseRate" Caption="Purchase Rate" Visible="true"
                            VisibleIndex="3" Width="100">
                            <HeaderStyle HorizontalAlign="Center" />
                            <CellStyle HorizontalAlign="Right">
                            </CellStyle>
                        </dxwgv:GridViewDataColumn>
                    </Columns>
                    <Settings ShowFooter="True" ShowFilterBar="Visible" ShowFilterRowMenu="True" ShowFilterRow="True"
                        ShowGroupPanel="True" ShowHeaderFilterButton="True" />
                </dxwgv:ASPxGridView>
            </div>
        </div>
    </div>
    </div>
</asp:Content>