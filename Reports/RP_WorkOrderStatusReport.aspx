<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_WorkOrderStatusReport.aspx.vb" Inherits="Reports_RP_WorkOrderStatusReport" Title="WorkOrderStatusReport" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>

<%@ Register TagPrefix="usrctrl" TagName="Header" Src="~/Usr_Ctrl/UsrCtrk_ItemSearchQuery_Stock_Property.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language="javascript" type="text/javascript" src="../js/calendar.js"></script>
    <script language="javascript" type="text/javascript" src="../js/calendar-en.js"></script>
    <script language="javascript" type="text/javascript" src="../js/calendar-setup.js"></script>
    <script language="javascript" type="text/javascript" src="../js/calendar1.js"></script>
    <script language="javascript" type="text/javascript" src="../js/RP_WorkOrderStatusReport.js?v=1.1"></script>

    

    <!-- Redesign: qsx header, Filter card (old two-column layout + item search panel), Result card shown
         once the code-behind makes the grid visible. Original markup: RP_WorkOrderStatusReport.aspx.bak_predesign.
         All control IDs unchanged. -->    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* report-redesign.css hides a filter card that has no PnlDateFilter panel; keep it visible. */
        .qtn-app .qsx-filtercard { display: block !important; position: relative; z-index: 20; overflow: visible !important; }
        .qtn-app .qsx-filtercard .qs-card__body { overflow: visible !important; }
        .qtn-app .qrg-date input.txtbox_disable { height: 30px; box-sizing: border-box; width: 120px; }
        .qtn-app .xps-body { overflow-x: auto; }
        .qtn-app .xps-body .qfu-grid { margin-left: auto !important; margin-right: auto !important; }
        .qtn-app .wos-grid.qrg-fgrid { grid-template-columns: max-content 200px max-content 200px; justify-content: center; column-gap: 14px; }
        .qtn-app .wos-grid > .wos-right { padding-left: 40px; }
        .qtn-app .wos-grid select.txtbox { width: 100% !important; }        /* Item search panel (Part Number / Item Name / Property Group and the property rows):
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

        /* Result card only while the grid is shown (the code-behind sets ClientVisible on it). */
        .qtn-app .wos-rescard:not(:has(table[id$="gvwWorkOrderReg"]:not([style*="none"]))) { display: none; }
        .qtn-app .wos-tools { display: flex; justify-content: flex-end; margin-bottom: 8px; }
    </style>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
        <Services>
            <asp:ServiceReference Path="../WebService/SearchList.asmx" />
        </Services>
    </asp:ScriptManager>

    <div id="qsxFitRoot">
    <div class="qsx-page qtn-app">
    <asp:UpdatePanel ID="UplWorkOrReg" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
        <ContentTemplate>            <div class="qsx-header">
                <div class="qsx-header__left">
                    <div class="qsx-header__icon">&#128202;</div>
                    <div>
                        <div class="qs-title">Work Order Status</div>
                        <div class="qs-subtitle">Manufacture / Reports</div>
                    </div>
                </div>
            </div>
            <div style="display: none;">
                <asp:HiddenField ID="hidSuppName" runat="server"></asp:HiddenField>
                <asp:HiddenField ID="hidSuppID" runat="server"></asp:HiddenField>
                <asp:HiddenField ID="hidCurrDt" runat="server"></asp:HiddenField>
                <asp:HiddenField ID="hidFinStartDate" runat="server"></asp:HiddenField>
                <asp:HiddenField ID="hidFinEndDate" runat="server"></asp:HiddenField>
                <asp:HiddenField ID="hidDefaultEndDate" runat="server"></asp:HiddenField>
                <asp:HiddenField ID="hidClear" runat="server"></asp:HiddenField>
            </div>

            <div class="qrg-err">
                <asp:Label ID="lblerrmsg" runat="server" CssClass="error_msg" Text=""></asp:Label>
            </div>

            <!--Filter-->
            <div class="qs-card qs-gap qsx-filtercard">
                <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filter</div>
                <div class="qs-card__body">
                    <div class="qrg-fgrid wos-grid">
                        <span class="qs-label">Branch</span>
                        <div>
                            <asp:UpdatePanel ID="uplBranch" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:DropDownList ID="cboBranch" TabIndex="2" runat="server" CssClass="txtbox"></asp:DropDownList>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                        <span class="qs-label wos-right">WOStatus</span>
                        <div>
                            <asp:DropDownList ID="cboWoStatus" TabIndex="12" runat="server" CssClass="txtbox">
                                <asp:ListItem Value="-1">All</asp:ListItem>
                                <asp:ListItem Value="0" Text="Open"></asp:ListItem>
                                <asp:ListItem Value="1" Text="Completed"></asp:ListItem>
                            </asp:DropDownList>
                        </div>                        <span class="qs-label">Date From</span>
                        <div class="qrg-date">
                            <asp:TextBox ID="txtDtFrom" TabIndex="3" runat="server" Enabled="false" MaxLength="50" CssClass="txtbox_disable"></asp:TextBox>
                            <button id="btnDtFrom" class="btn" tabindex="4" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                        </div>
                        <span class="qs-label wos-right">Date To</span>
                        <div class="qrg-date">
                            <asp:TextBox ID="txtDtTo" TabIndex="5" runat="server" Enabled="false" MaxLength="50" CssClass="txtbox_disable"></asp:TextBox>
                            <button id="btnDtTo" class="btn" tabindex="6" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                        </div>                    </div>
                    <div class="qrg-property">
                        <table border="0" cellpadding="0" cellspacing="0" class="bor_table">
                            <tr>
                                <td><usrctrl:Header ID="GRID" runat="server"></usrctrl:Header></td>
                            </tr>
                        </table>
                    </div>
                    <asp:UpdatePanel ID="UplCtrl" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <div class="qrg-actions">
                                <asp:Button ID="btnSearch" runat="server" CssClass="btn" Text="Search" TabIndex="11" OnClientClick="return fnvalidate();"></asp:Button>
                                <asp:Button ID="btnClear" runat="server" CssClass="btn" Text="Clear" TabIndex="12" OnClientClick="return fnWkClear();"></asp:Button>
                            </div>
                            <div style="display: none;">
                                <dxe:ASPxButton ID="btnSCW" ClientInstanceName="btnSCW" runat="server" Text="Show Customization Window" UseSubmitBehavior="false" AutoPostBack="false">
                                    <ClientSideEvents Click="btnSCW_Click" />
                                </dxe:ASPxButton>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>

    <!--Result: refreshed by the btnSearch / btnClear triggers of UplPurOrder. -->
    <div class="qs-card qs-gap wos-rescard">
        <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Result</div>
        <div class="qs-card__body xps-body">
            <div class="wos-tools">
                <button type="button" class="btn" onclick="btnSCW_Click(null, null); if (window.btnSCW && btnSCW.GetText) this.innerHTML = btnSCW.GetText(); return false;">Show Customization Window</button>
            </div>
            <asp:UpdatePanel ID="UplPurOrder" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <dxwgv:ASPxGridView ID="gvwWorkOrderReg" ClientInstanceName="gvwWorkOrderReg" AutoGenerateColumns="false" KeyFieldName="(None)" Width="1235px" runat="server" CssClass="qfu-grid">
                                                    <Columns>

                                                        <dxwgv:GridViewDataTextColumn Caption="S.NO" Visible="true" VisibleIndex="0" Width="40px">
                                                        </dxwgv:GridViewDataTextColumn>

                                                        <dxwgv:GridViewDataColumn FieldName="Branch" Caption="Branch" Visible="true" VisibleIndex="1" Width="190px">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left"></CellStyle>
                                                        </dxwgv:GridViewDataColumn>

                                                        <dxwgv:GridViewDataColumn FieldName="WoNo" Caption="WO.No" Visible="true" VisibleIndex="2" Width="53px">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left"></CellStyle>
                                                        </dxwgv:GridViewDataColumn>

                                                        <dxwgv:GridViewDataColumn FieldName="WoYear" Caption="Year" Visible="true" VisibleIndex="3" Width="50px">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left"></CellStyle>
                                                        </dxwgv:GridViewDataColumn>

                                                        <dxwgv:GridViewDataDateColumn FieldName="WoDate" Caption="Date" Visible="true" VisibleIndex="4" Width="90px" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy" Settings-AllowAutoFilter="False">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left"></CellStyle>
                                                        </dxwgv:GridViewDataDateColumn>

                                                        <dxwgv:GridViewDataColumn FieldName="ItemCode" Caption="Part Number" Visible="true" VisibleIndex="5" Width="80px">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left"></CellStyle>
                                                        </dxwgv:GridViewDataColumn>

                                                        <dxwgv:GridViewDataColumn FieldName="Item" Caption="Item" Visible="true" VisibleIndex="6" Width="310px">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left"></CellStyle>
                                                        </dxwgv:GridViewDataColumn>

                                                        <dxwgv:GridViewDataColumn FieldName="Quantity" Caption="Qty" Visible="true" VisibleIndex="7" Width="90px">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right"></CellStyle>
                                                        </dxwgv:GridViewDataColumn>

                                                        <dxwgv:GridViewDataColumn FieldName="UOM" Caption="UOM" Visible="true" VisibleIndex="8" Width="90px">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left"></CellStyle>
                                                        </dxwgv:GridViewDataColumn>

                                                        <dxwgv:GridViewDataColumn FieldName="JobQty" Caption="JobQty" Visible="true" VisibleIndex="9" Width="90px">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right"></CellStyle>
                                                        </dxwgv:GridViewDataColumn>

                                                        <dxwgv:GridViewDataColumn FieldName="BalQty" Caption="BalQty" Visible="true" VisibleIndex="10" Width="90px">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right"></CellStyle>
                                                        </dxwgv:GridViewDataColumn>

                                                        <dxwgv:GridViewDataColumn FieldName="WoStatus" Caption="Status" Visible="true" VisibleIndex="11" Width="100px">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left"></CellStyle>
                                                        </dxwgv:GridViewDataColumn>

                                                    </Columns>
                                                    <Settings ShowFooter="true" ShowFilterBar="Visible" ShowFilterRowMenu="true" ShowFilterRow="true" ShowGroupPanel="true" ShowHeaderFilterButton="true" />
                                                    <SettingsBehavior ColumnResizeMode="Control" />
                                                    <settingscustomizationwindow enabled="True" />
                                                    <ClientSideEvents CustomizationWindowCloseUp="grid_CustomizationWindowCloseUp" />
                                                </dxwgv:ASPxGridView>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click" />
                    <asp:AsyncPostBackTrigger ControlID="btnClear" EventName="Click" />
                </Triggers>
            </asp:UpdatePanel>
        </div>
    </div>
    </div>
    </div>
</asp:Content>