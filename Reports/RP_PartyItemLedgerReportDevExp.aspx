<%@ Page Title="" Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="RP_PartyItemLedgerReportDevExp.aspx.vb" Inherits="Reports_RP_PartyItemLedgerReportDevExp" %>

<%@ Register TagPrefix="usrctrl" TagName="Header" Src="~/Usr_Ctrl/UsrCtrk_ItemSearchQuery_Stock_Property.ascx" %>
<%@ Register Assembly="DevExpress.Web.v19.2" Namespace="DevExpress.Web"
    TagPrefix="dxe" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxtc" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxw" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>

    <script language='JavaScript' src="../js/RP_PartyItemLedgerDevExp.js?v=3" type='text/javascript'></script>


    <!-- Redesign: qsx header (Filter tick on the right), Filter card laid out like the old page (its
         panels still shown / hidden by the Filter tick), Result card with Export in its heading and the
         grid in the shared qfu-grid skin.
         Original markup: RP_PartyItemLedgerReportDevExp.aspx.bak_predesign. All control IDs unchanged. -->    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* Filter card above the result.
           Search lists drop down over the Report card instead of being clipped. */
        .qtn-app .qsx-filtercard { position: relative; z-index: 20; overflow: visible !important; }
        /* The Filter tick shows / hides the four filter panels (display table-cell / none, from the
           page script and code-behind). Shown ones render as full-width blocks; the card itself hides
           with them through report-redesign.css (no visible PnlDateFilter). */
        .qtn-app div[id$="PnlDateFilter"]:not([style*="none"]),
        .qtn-app div[id$="PanelDateFilter2"]:not([style*="none"]),
        .qtn-app div[id$="PanelDateFilter3"]:not([style*="none"]),
        .qtn-app div[id$="PanelDateFilter4"]:not([style*="none"]) { display: block !important; }
        .qtn-app div[id$="PanelDateFilter2"] .srg-grid { margin-top: 10px; }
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
        /* Name (shown by the page only when For is Customer / Supplier) under For. */
        .qtn-app .srg-grid > .pil-name { grid-column: 5; text-align: right; white-space: nowrap; padding-left: 14px; }
        .qtn-app .srg-grid > .pil-data { grid-column: 6 / span 3; min-width: 0; }
        .qtn-app .qrg-cust select[id$="lstitems"] { width: 100% !important; min-width: 290px; box-sizing: border-box; background: #fff; }        /* Filter tick in the header: a light pill. */
        .qtn-app .pil-ftoggle { display: inline-flex; align-items: center; gap: 6px; padding: 4px 12px; border-radius: 999px;
            background: rgba(255,255,255,.18); border: 1px solid rgba(255,255,255,.45); color: #fff; font-weight: 600; font-size: 12px; }
        .qtn-app .pil-ftoggle label { color: #fff; cursor: pointer; }
        .qtn-app .pil-ftoggle input { margin: 0 4px 0 0; cursor: pointer; }
        /* Result card: Export tools on the right of the card heading; grid scrolls sideways. */
        .qtn-app .pil-rescard .qs-section-hd { display: flex; align-items: center; }
        .qtn-app .pil-export { margin-left: auto; display: flex; align-items: center; gap: 8px; font-weight: 600; text-transform: none; letter-spacing: 0; }
        .qtn-app .pil-export span { color: #fff; width: auto !important; }
        .qtn-app .pil-export select { height: 24px !important; width: auto !important; min-width: 90px; border-radius: 4px; border: 1px solid #c9d7e5; color: #1d3b5a; }
        .qtn-app .pil-export input.btn { height: 24px; padding: 0 14px; width: auto !important; border-radius: 6px;
            background: #fff !important; color: #2563eb !important; border: 1.5px solid #bfd3f6 !important; font-weight: 600; cursor: pointer; }
        .qtn-app .pil-body { overflow-x: auto; }
        .qtn-app .pil-tools { margin-bottom: 8px; }    </style>

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>

    <div id="qsxFitRoot">
    <div class="qsx-page qtn-app">
    <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
        <ContentTemplate>
        <div class="qsx-header">
            <div class="qsx-header__left">
                <div class="qsx-header__icon">&#129309;</div>
                <div>
                    <div id="name" runat="server" class="qs-title">Party Item Ledger Report - Dev Exp</div>
                    <div class="qs-subtitle">Stock / Reports</div>
                </div>
            </div>
            <div class="qsx-header__right">
                <asp:UpdatePanel ID="uplFilter" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <span class="pil-ftoggle" title="Show / hide the filter">
                            <asp:CheckBox ID="chkFilters" onclick="fnGetIfFilters()" runat="server" Text="Filter" TabIndex="0"></asp:CheckBox>
                        </span>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
            <div style="display: none;">
                <asp:HiddenField ID="HiddenField1" runat="server" />
                <asp:HiddenField ID="hidFinStartDate" runat="server" />
                <asp:HiddenField ID="hidDefaultEndDate" runat="server" />
                <asp:HiddenField ID="hidFinEndDate" runat="server" />
                <asp:HiddenField ID="hidCurrDt" runat="server" />
                <asp:HiddenField ID="hidFromDte" runat="server" />
                <asp:HiddenField ID="hidToDte" runat="server" />
                <asp:HiddenField ID="hidctrlclear" runat="server"></asp:HiddenField>
                <asp:HiddenField ID="hdnScreenwid" runat="server" />
                <asp:HiddenField ID="hdnScreeheight" runat="server" />
                <asp:HiddenField ID="hidcustomerid" runat="server"></asp:HiddenField>
                <asp:HiddenField ID="hidagainst" runat="server"></asp:HiddenField>
                <asp:HiddenField ID="hidLedgerType" runat="server" />
                <asp:HiddenField ID="hidSupplier" runat="server" />
                <asp:HiddenField ID="hidSupplierID" runat="server" />
                <asp:HiddenField ID="Hid_postback" runat="server" />
            </div>

            <div class="qrg-err">
                <asp:Label ID="lblerrmsg" runat="server" CssClass="error_msg"></asp:Label>
            </div>

            <!--Filter-->
            <div class="qs-card qs-gap qsx-filtercard">
                <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filter</div>
                <div class="qs-card__body">
                    <div class="srg-wrap">
                    <asp:Panel ID="PnlDateFilter" runat="server">
                        <div class="qrg-fgrid srg-grid">
                    <span class="qs-label">Date From</span>
                    <div class="qrg-date">
                        <asp:TextBox ID="txtDtFrom" TabIndex="1" runat="server" CssClass="txtbox_date" MaxLength="50" Enabled="false"></asp:TextBox>
                        <button id="btndtfrm" class="btn" type="reset" causesvalidation="false" tabindex="2" title="Pick date">&#128197;</button>
                    </div>
                    <span class="qs-label srg-to">To</span>
                    <div class="qrg-date">
                        <asp:TextBox ID="txtDtTo" TabIndex="3" runat="server" CssClass="txtbox_date" MaxLength="50" Enabled="false"></asp:TextBox>
                        <button id="btndtto" class="btn" type="reset" causesvalidation="false" tabindex="4" title="Pick date">&#128197;</button>
                    </div>
                    <span class="qs-label">Branch</span>
                    <div>
                        <asp:UpdatePanel ID="uplBranch" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:DropDownList ID="cboBranch" runat="server" CssClass="txtbox" onchange="fnbranch();" TabIndex="5"></asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                    <span class="qs-label">Stock Point</span>
                    <div>
                        <asp:UpdatePanel ID="UplStockPoint" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:DropDownList ID="cboStockPoint" runat="server" CssClass="txtbox" onchange="fnstockpoint();" TabIndex="6"></asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>                        </div>
                    </asp:Panel>
                    <asp:Panel ID="PanelDateFilter2" runat="server">
                        <div class="qrg-fgrid srg-grid">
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
                    <span></span><div></div>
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
                    </asp:Panel>                        </div>
                    </asp:Panel>
                    <asp:Panel ID="PanelDateFilter3" runat="server">                <div class="qrg-property">
                    <table border="0" cellpadding="0" cellspacing="0" class="bor_table" align="center">
                        <tr>
                            <td align="center">
                                <usrctrl:Header ID="GRID" runat="server"></usrctrl:Header>
                            </td>
                        </tr>
                    </table>
                </div>                    </asp:Panel>
                    </div>
                    <asp:Panel ID="PanelDateFilter4" runat="server">
                        <div class="qrg-actions">
                            <asp:Button ID="btnSearch" OnClientClick="return btnSearch_Click();" runat="server" CssClass="btn" Text="Search" TabIndex="14"></asp:Button>
                            <asp:Button ID="btnClear" OnClientClick="return fnClear();" runat="server" CssClass="btn" Text="Clear" TabIndex="15"></asp:Button>
                        </div>
                    </asp:Panel>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>

    <!--Result: outside UpdatePanelSecond so Export stays a full postback (file download). The grid's
        own UpdatePanel is refreshed by the code-behind after Search. -->
    <div class="qs-card qs-gap pil-rescard">
        <div class="qs-section-hd">
            <div class="qs-section-hd__dot"></div>Result
            <div class="pil-export">
                <asp:Label ID="lblEType" runat="server" Text="Export Type"></asp:Label>
                <asp:DropDownList ID="cboExport" runat="server" CssClass="txtbox" TabIndex="16">
                    <asp:ListItem Text="Pdf" Value="1"></asp:ListItem>
                    <%-- <asp:ListItem Text="Csv" Value="1"></asp:ListItem>--%>
                    <asp:ListItem Text="Xls" Value="2"></asp:ListItem>
                    <%--<asp:ListItem Text="Rtf" Value="4"></asp:ListItem>--%>
                </asp:DropDownList>
                <asp:Button ID="btn_export" TabIndex="17" runat="server" CssClass="btn" Text="Export"></asp:Button>
            </div>
        </div>
        <div class="qs-card__body pil-body">
            <div class="pil-tools">
                <dxe:ASPxButton ID="btShowCustomizationWindow" AutoPostBack="false" runat="server"
                    TabIndex="10" Text="Show Customization Window" ClientInstanceName="btShowColumnChooser">
                    <ClientSideEvents Click="function (s, e) {onShowChooserClick(s,e);}" />
                </dxe:ASPxButton>
            </div>
            <asp:UpdatePanel ID="udppnlgrdPopendingctrl" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:Panel ID="pnlPendingPoDetails" runat="server">
                        <dxwgv:ASPxGridView ID="gv_POPendingDetails" AutoGenerateColumns="false" ClientInstanceName="gv_POPendingDetails"
                            runat="server" KeyFieldName="ItemID" Width="100%" CssClass="qfu-grid">
                            <SettingsCustomizationWindow Enabled="true" />
                            <Styles Cell-Wrap="True" Cell-CssClass="wrapASPxGrid" Row-Wrap="True" PreviewRow-Wrap="True">
                            </Styles>
                            <SettingsPager AlwaysShowPager="true" AllButton-Visible="true" PageSize="10" />                                                    <Columns>
                                                        <dxwgv:GridViewDataColumn Caption="Transaction Type" FieldName="Transaction" Width="130Px"
                                                            VisibleIndex="1">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataColumn Caption="Branch" FieldName="Branch" Width="100Px" VisibleIndex="2">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataTextColumn FieldName="Reference" Caption="V.No" VisibleIndex="3"
                                                            Width="65px">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Center">
                                                            </CellStyle>
                                                            <DataItemTemplate>
                                                                <a href='<%#Eval("PageUrl")%><%# Eval("TransactionID")%>&FA_VFlag=1' target="bor_blank">
                                                                    <%#Eval("Reference")%>
                                                                </a>
                                                            </DataItemTemplate>
                                                        </dxwgv:GridViewDataTextColumn>
                                                        <dxwgv:GridViewDataDateColumn Caption="Date" FieldName="Date" Width="90" VisibleIndex="4">
                                                            <Settings AllowAutoFilter="False" />
                                                            <PropertiesDateEdit DisplayFormatString="dd-MMM-yyyy" EditFormatString="dd-MMM-yyyy"
                                                                EditFormat="Custom" />
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Center">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataDateColumn>
                                                        <dxwgv:GridViewDataColumn Caption="Part Number" FieldName="PartNumber" Width="100Px"
                                                            VisibleIndex="5">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                            <DataItemTemplate>
                                                                <a href='../Masters/Item.aspx?Row=<%# Eval("PartNumber")%>&flag=1&SngMltid=1&popup=1&id=<%# Eval("ItemID")%>'
                                                                    target="bor_blank">
                                                                    <%#Eval("PartNumber")%>
                                                                </a>
                                                            </DataItemTemplate>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataColumn Caption="Item" FieldName="Item" Width="200Px" VisibleIndex="6">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                            <DataItemTemplate>
                                                               <a href='../Masters/Item.aspx?Row=<%# Eval("Item")%>&flag=1&SngMltid=1&popup=1&id=<%# Eval("ItemID")%>'
                                                                    target="bor_blank">
                                                                    <%#Eval("Item")%>
                                                                </a>
                                                            </DataItemTemplate>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataColumn Caption="Uom" FieldName="UOM" Width="50Px" VisibleIndex="7">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataColumn Caption="Quantity" FieldName="Quantity" Width="100Px" VisibleIndex="8">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataColumn Caption="Rate" FieldName="Rate" Width="100Px" VisibleIndex="9">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataColumn Caption="Value" FieldName="Amount" Width="100Px" VisibleIndex="10">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                    </Columns>
                            <Settings ShowFilterRow="true" ShowGroupPanel="true" ShowFilterRowMenu="true" ShowFooter="true"
                                ShowFilterBar="Visible" ShowHeaderFilterButton="true"/>
                            <Settings ShowGroupPanel="true" ShowHeaderFilterButton="true" />
                            <SettingsBehavior ColumnResizeMode="Control" />
                            <%--<SettingsDetail ShowDetailRow="True" AllowOnlyOneMasterRowExpanded="True" ExportMode="All"  ExportIndex="0123"/>--%>
                            <ClientSideEvents CustomizationWindowCloseUp="gv_POPendingDetails_CustomizationWindowCloseUp" />
                        </dxwgv:ASPxGridView>
                    </asp:Panel>
                </ContentTemplate>
            </asp:UpdatePanel>
            <dxwgv:ASPxGridViewExporter ID="gvexp_PendingPo" GridViewID="gv_POPendingDetails"
                TopMargin="19" LeftMargin="19" RightMargin="19" BottomMargin="19" runat="server">
                <PageHeader>
                    <Font Size="Smaller"></Font>
                </PageHeader>
                <PageFooter>
                    <Font Size="Smaller"></Font>
                </PageFooter>
            </dxwgv:ASPxGridViewExporter>
        </div>
    </div>
    </div>
    </div>

    <%-- Unused data source, kept from the original page:                                <tr>
                    <td height="20">
                        <asp:SqlDataSource ID="SqlDS_PendingPo" runat="server" SelectCommand="USP_10068_S_PartyItemLedger_DevExp"
                            SelectCommandType="StoredProcedure" ProviderName="System.Data.OleDb" ConnectionString="<%$ appSettings:ConnectionInfo %>"
                            CancelSelectOnNullParameter="false">
                            <SelectParameters>
                                <asp:Parameter Name="FromDate" DbType="DateTime" />
                                <asp:Parameter Name="ToDate" DbType="DateTime" />
                                <asp:SessionParameter Name="BranchID" DbType="Int16" />
                                <asp:Parameter Name="StockPointID" DbType="Int32" />
                                <asp:Parameter Name="PropertyGroup" DbType="String" />
                                <asp:Parameter Name="ItemName" DbType="String" />
                                <asp:Parameter Name="ItemCode" DbType="String" />
                                <asp:Parameter Name="strWHProp" DbType="String" />
                                <asp:Parameter Name="ItemID" DbType="Int32" />
                                <asp:Parameter Name="IsActive" DbType="Int32" />
                                <asp:Parameter Name="LedgerType" DbType="Int32" />
                                <asp:Parameter Name="LedgerID" DbType="Int32" />
                            </SelectParameters>
                        </asp:SqlDataSource>
                    </td>
                </tr>    --%>
    <center>
        <table>
            <tr>
                <td>
                    <asp:UpdateProgress ID="udpMsg" runat="server" AssociatedUpdatePanelID="UpdatePanelSecond">
                        <ProgressTemplate>
                            <div id="progressBackgroundFilter">
                            </div>
                            <div id="processMessage">
                                Loading&#8230;<br />
                                <br />
                                <img src="../images/Progress.gif" alt="" id="Progress" /></div>
                            &nbsp;
                        </ProgressTemplate>
                    </asp:UpdateProgress>
                    &nbsp;
                </td>
            </tr>
        </table>
    </center>
</asp:Content>