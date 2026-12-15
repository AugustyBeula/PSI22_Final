<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="RP_StockRequest_Register.aspx.vb" Inherits="Reports_RP_StockRequest_Register"
    Title="Stock Request Register Report" %>

<%@ Register Assembly="DevExpress.Web.v19.2" Namespace="DevExpress.Web"
    TagPrefix="dxe" %>
<%@ Register TagPrefix="usrctrl" TagName="Header" Src="~/Usr_Ctrl/UsrCtrk_ItemSearchQuery_Stock_Property.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>
    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>
    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>
    <script language='javascript' src="../js/Rp_StockRequest.js" type="text/javascript"></script>

    <!-- Redesign: qsx header, Filter card (dates + the item search panel), Result card with the
         Export controls in its heading and the grids in the shared qfu-grid skin (same as
         Sales Delivery Return Register).
         Original markup: RP_StockRequest_Register.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        .wraptext {
            inline-size: 150px;
            word-break: break-all;
        }
        /* report-redesign.css hides a filter card that has no PnlDateFilter panel; keep it visible.
           Search lists drop down over the Result card instead of being clipped. */
        .qtn-app .qsx-filtercard { display: block !important; position: relative; z-index: 20; overflow: visible !important; }
        .qtn-app .qsx-filtercard .qs-card__body { overflow: visible !important; }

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

        /* Result card: Export tools on the right of the card heading; grid scrolls sideways. */
        .qtn-app .srq-rescard .qs-section-hd { display: flex; align-items: center; }
        .qtn-app .srq-export { margin-left: auto; display: flex; align-items: center; gap: 8px; font-weight: 600; text-transform: none; letter-spacing: 0; }
        .qtn-app .srq-export span { color: #fff; width: auto !important; }
        .qtn-app .srq-export select { height: 24px !important; width: auto !important; min-width: 90px; border-radius: 4px; border: 1px solid #c9d7e5; color: #1d3b5a; }
        .qtn-app .srq-export input.btn { height: 24px; padding: 0 14px; width: auto !important; border-radius: 6px;
            background: #fff !important; color: #2563eb !important; border: 1.5px solid #bfd3f6 !important; font-weight: 600; cursor: pointer; }
        .qtn-app .srq-body div[id$="pnlGrid"] { width: 100% !important; padding: 0 !important; }
    </style>

    <asp:ScriptManager runat="server">
        <services>
<asp:ServiceReference Path="../WebService/SearchList.asmx" />
</services>
    </asp:ScriptManager>

    <div id="qsxFitRoot">
    <div class="qsx-page qtn-app">
        <div class="qsx-header">
            <div class="qsx-header__left">
                <div class="qsx-header__icon">&#128230;</div>
                <div>
                    <div class="qs-title">Stock Request Report</div>
                    <div class="qs-subtitle">Stock / Reports</div>
                </div>
            </div>
        </div>

        <div style="display: none;">
            <asp:HiddenField ID="hidFinStartDate" runat="server" />
            <asp:HiddenField ID="hidDefaultEndDate" runat="server" />
            <asp:HiddenField ID="hidFinEndDate" runat="server" />
            <asp:HiddenField ID="hidCurrDt" runat="server" />
            <asp:HiddenField ID="hidFromDte" runat="server" />
            <asp:HiddenField ID="hidToDte" runat="server" />
        </div>

        <div class="qrg-err">
            <asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg"></asp:Label>
        </div>

        <!--Filter-->
        <div class="qs-card qs-gap qsx-filtercard">
            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filter</div>
            <div class="qs-card__body">
                <div class="qrg-fgrid" style="--qrg-cols:2; --qrg-fw:200px;">
                    <span class="qs-label">Date From</span>
                    <div class="qrg-date">
                        <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" width="81px"
                            maxlength="50" borderwidth="1px" type="text" readonly="readOnly" tabindex="1" />
                        <button id="btndtfrm" type="reset" causesvalidation="false" class="btn" tabindex="2" title="Pick date">&#128197;</button>
                    </div>
                    <span class="qs-label">To</span>
                    <div class="qrg-date">
                        <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50" width="81px"
                            enabled="false" class="txtbox_date" type="text" readonly="readOnly" tabindex="3" />
                        <button class="btn" id="btnreqdt" type="reset" causesvalidation="false" tabindex="4" title="Pick date">&#128197;</button>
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
                <div class="qrg-actions">
                    <asp:Button runat="server" ID="btnSearch" CssClass="btn" Text="Search"
                        TabIndex="7" OnClientClick="return fnDatevalidate();"></asp:Button>
                    <asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear" TabIndex="8"
                        OnClientClick="clearAll();"></asp:Button>
                </div>
            </div>
        </div>

        <!--Result-->
        <div class="qs-card qs-gap srq-rescard">
            <div class="qs-section-hd">
                <div class="qs-section-hd__dot"></div>Stock Requests
                <div class="srq-export">
                    <asp:Label ID="lblEMode" runat="server" Text="Export Option"></asp:Label>
                    <asp:DropDownList ID="cboEMode" runat="server" CssClass="txtbox" TabIndex="8">
                        <asp:ListItem Value="0">Master</asp:ListItem>
                        <asp:ListItem Value="1">Master &amp; Detail</asp:ListItem>
                    </asp:DropDownList>
                    <asp:Label ID="lblEType" runat="server" Text="Export Type"></asp:Label>
                    <asp:DropDownList ID="cboExport" runat="server" CssClass="txtbox" TabIndex="9">
                        <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                        <asp:ListItem Text="Csv" Value="1"></asp:ListItem>
                        <asp:ListItem Text="Pdf" Value="2"></asp:ListItem>
                        <asp:ListItem Text="Xls" Value="3"></asp:ListItem>
                        <asp:ListItem Text="Rtf" Value="4"></asp:ListItem>
                    </asp:DropDownList>
                    <asp:Button ID="btn_export" runat="server" Text="Export" CssClass="btn" TabIndex="10"
                        OnClientClick="return fnExport();" />
                </div>
            </div>
            <div class="qs-card__body srq-body">
                <asp:Panel ID="pnlGrid" runat="server" ScrollBars="Horizontal" Width="100%">
                    <dxwgv:ASPxGridView ID="gv_Stockrequest" AutoGenerateColumns="false" runat="server"
                        KeyFieldName="StockRequestID" Width="100%" DataSourceID="SqlDS_StockRequest" CssClass="qfu-grid">
                        <Columns>
                            <dxwgv:GridViewDataColumn Caption="S.No" Width="100px" VisibleIndex="1">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Left">
                                </CellStyle>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataColumn Caption="V.No" FieldName="VNo" Width="100px" VisibleIndex="2">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Left">
                                </CellStyle>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataDateColumn FieldName="Date" Caption="Date" VisibleIndex="3" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy"
                                Visible="true" Width="100px" Settings-AllowAutoFilter="false">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Left">
                                </CellStyle>
                            </dxwgv:GridViewDataDateColumn>
                            <dxwgv:GridViewDataColumn Caption="Request To" FieldName="RequestTo" Width="150Px"
                                VisibleIndex="4">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Left">
                                </CellStyle>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataColumn Caption="Request By" FieldName="RequestBy" Width="150Px"
                                VisibleIndex="5">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Left">
                                </CellStyle>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataColumn Caption="Purpose" FieldName="Purpose" Width="150Px" VisibleIndex="6">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Left">
                                </CellStyle>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataDateColumn FieldName="DueDate" Caption="Due Date" VisibleIndex="7" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy"
                                Visible="true" Width="100px" Settings-AllowAutoFilter="False">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Left">
                                </CellStyle>
                            </dxwgv:GridViewDataDateColumn>
                            <dxwgv:GridViewDataColumn Caption="Remarks" FieldName="Remarks" Width="153Px" VisibleIndex="8">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Left" Wrap="True" CssClass="wraptext">
                                </CellStyle>
                            </dxwgv:GridViewDataColumn>
                        </Columns>
                        <Templates>
                            <DetailRow>
                                <dxwgv:ASPxGridView ID="gv_StockRequestItem" AutoGenerateColumns="false" runat="server"
                                    Width="920px" OnBeforePerformDataSelect="Sb_StockRequestItem" DataSourceID="SqlDS_StockReqItem" CssClass="qfu-grid">
                                    <Columns>
                                        <dxwgv:GridViewDataColumn Caption="Part Number" FieldName="PartNumber" Width="150Px" VisibleIndex="1">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Caption="Item Name" FieldName="ItemName" Width="530Px"
                                            VisibleIndex="2">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Caption="UOM" FieldName="UOM" Width="40Px" VisibleIndex="2">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Caption="Qty" FieldName="Quantity" Width="75Px" VisibleIndex="2">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Right">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                    </Columns>
                                    <SettingsBehavior ColumnResizeMode="Control" />
                                </dxwgv:ASPxGridView>
                            </DetailRow>
                        </Templates>
                        <Settings ShowFilterRow="true" ShowGroupPanel="true" ShowFilterRowMenu="true" ShowFooter="true"
                            ShowFilterBar="Visible" ShowHeaderFilterButton="true" />
                        <SettingsBehavior ColumnResizeMode="Control" />
                        <SettingsDetail ShowDetailRow="True" AllowOnlyOneMasterRowExpanded="True" ExportMode="All" />
                    </dxwgv:ASPxGridView>
                </asp:Panel>
                <dxwgv:ASPxGridViewExporter runat="server" ID="gvExp_StockRequest" GridViewID="gv_Stockrequest">
                </dxwgv:ASPxGridViewExporter>
            </div>
        </div>
    </div>
    </div>

    <asp:SqlDataSource ID="SqlDS_StockRequest" runat="server" SelectCommand="RP_10511_S_StockRequest"
        SelectCommandType="StoredProcedure" ProviderName="System.Data.OleDb" ConnectionString="<%$ appSettings:ConnectionInfo %>"
        CancelSelectOnNullParameter="false">
        <SelectParameters>
            <asp:Parameter Name="DateFrom" DbType="datetime" />
            <asp:Parameter Name="DateTo" DbType="datetime" />
            <asp:Parameter Name="ItemName" DbType="String" />
            <asp:Parameter Name="ItemCode" DbType="String" />
            <asp:Parameter Name="PropertyGroup" DbType="String" />
            <asp:Parameter Name="strWHProp" DbType="String" />
            <asp:SessionParameter Name="BranchId" DbType="int64" />
        </SelectParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlDS_StockReqItem" runat="server" SelectCommand="RP_10512_S_StockRequestitem"
        SelectCommandType="StoredProcedure" ProviderName="System.Data.OleDb" ConnectionString="<%$ appSettings:ConnectionInfo %>"
        CancelSelectOnNullParameter="false">
        <SelectParameters>
            <asp:Parameter Name="StockRequestID" DbType="Int64" />
        </SelectParameters>
    </asp:SqlDataSource>
</asp:Content>
