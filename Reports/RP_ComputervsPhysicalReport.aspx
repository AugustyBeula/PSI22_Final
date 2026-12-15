<%@ Page Title="Computer vs Physical Stock Report" Language="VB" MasterPageFile="~/General/Transaction.master" EnableEventValidation="false" AutoEventWireup="false" CodeFile="RP_ComputervsPhysicalReport.aspx.vb" Inherits="Reports_RP_ComputervsPhysicalReport" %>

<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Header" Src="~/Usr_Ctrl/UsrCtrk_ItemSearchQuery_Stock_Property.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar.js?v=1.1" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>

    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_ComputervsPhysicalReport.js?v=1.4" type="text/javascript"></script>

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>

    <!-- Redesign: qsx header (Filter tick on the right), Filter card (its PnlDateFilter panel still
         shown / hidden by the Filter tick), Result card with Export in its heading and the grid in the
         shared qfu-grid skin. Original markup: RP_ComputervsPhysicalReport.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* The Filter tick shows / hides PnlDateFilter (display table-cell / none). Shown, it renders as a
           full-width block; the card hides with it through report-redesign.css. */
        .qtn-app .qsx-filtercard { position: relative; z-index: 20; overflow: visible !important; }
        .qtn-app div[id$="PnlDateFilter"]:not([style*="none"]) { display: block !important; }
        .qtn-app .cvp-grid.qrg-fgrid { grid-template-columns: max-content 190px max-content 210px max-content 130px; }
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
        /* Filter tick in the header: a light pill. */
        .qtn-app .cvp-ftoggle { display: inline-flex; align-items: center; gap: 6px; padding: 4px 12px; border-radius: 999px;
            background: rgba(255,255,255,.18); border: 1px solid rgba(255,255,255,.45); color: #fff; font-weight: 600; font-size: 12px; }
        .qtn-app .cvp-ftoggle label { color: #fff; cursor: pointer; }
        .qtn-app .cvp-ftoggle input { margin: 0 4px 0 0; cursor: pointer; }
        /* Result card: Export tools on the right of the card heading; grid scrolls sideways. */
        .qtn-app .cvp-rescard .qs-section-hd { display: flex; align-items: center; }
        .qtn-app .cvp-export { margin-left: auto; display: flex; align-items: center; gap: 8px; font-weight: 600; text-transform: none; letter-spacing: 0; }
        .qtn-app .cvp-export span { color: #fff; width: auto !important; height: auto !important; }
        .qtn-app .cvp-export select { height: 24px !important; width: auto !important; min-width: 90px; border-radius: 4px; border: 1px solid #c9d7e5; color: #1d3b5a; }
        .qtn-app .cvp-export input.btn { height: 24px; padding: 0 14px; width: auto !important; border-radius: 6px;
            background: #fff !important; color: #2563eb !important; border: 1.5px solid #bfd3f6 !important; font-weight: 600; cursor: pointer; }
        .qtn-app .cvp-body { overflow-x: auto; }
        /* Grid as wide as its columns (they add up to 1210px), centred in the card: no empty band on the right. */
        .qtn-app .cvp-body [id$="gv_CompPhysical"] { margin-left: auto !important; margin-right: auto !important; max-width: 100%; }
        .qtn-app .cvp-tools { margin-bottom: 8px; }
    </style>

    <div id="qsxFitRoot">
    <div class="qsx-page qtn-app">
    <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
        <ContentTemplate>
            <div class="qsx-header">
                <div class="qsx-header__left">
                    <div class="qsx-header__icon">&#9878;</div>
                    <div>
                        <div class="qs-title">Computer vs Physical Stock Report</div>
                        <div class="qs-subtitle">Stock / Reports</div>
                    </div>
                </div>
                <div class="qsx-header__right">
                    <asp:UpdatePanel ID="uplFilter" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <span class="cvp-ftoggle" title="Show / hide the filter">
                                <asp:CheckBox ID="chkFilters" onclick="fnGetIfFilters()" runat="server" Text="Filter" TabIndex="1"></asp:CheckBox>
                            </span>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>

            <div style="display: none;">
                <asp:HiddenField ID="hidCurrDt" runat="server" />
                <asp:UpdatePanel ID="upnlyear" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
                    <ContentTemplate>
                        <asp:HiddenField ID="HidFinYear" runat="server" />
                        <asp:HiddenField ID="hidFinStartDate" runat="server" />
                    </ContentTemplate>
                </asp:UpdatePanel>
                <asp:HiddenField ID="hidBranchID" runat="server" />
                <asp:HiddenField ID="Hid_postback" runat="server" />
                <asp:HiddenField ID="HidDatepostback" runat="server" />
                <asp:HiddenField ID="hidStockPointID" runat="server" />
                <asp:HiddenField ID="hidStockPointChange" runat="server" />
            </div>

            <!--Filter-->
            <div class="qs-card qs-gap qsx-filtercard">
                <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filter</div>
                <div class="qs-card__body">
                    <asp:Panel ID="PnlDateFilter" runat="server">
                        <div class="qrg-err">
                            <asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg"></asp:Label>
                        </div>
                        <div class="qrg-fgrid cvp-grid">
                            <span class="qs-label">Branch</span>
                            <div>
                                <asp:UpdatePanel ID="upnlBranch" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="cboBranch" runat="server" CssClass="txtbox" onchange="fnbranch();" TabIndex="2"></asp:DropDownList>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                            <span class="qs-label">Stock Point</span>
                            <div>
                                <asp:UpdatePanel ID="uplnstockpoint" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="cboStockPoint" runat="server" CssClass="txtbox" onchange="fnstockpoint();" TabIndex="3"></asp:DropDownList>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                            <span class="qs-label">Physical Stock Date</span>
                            <div>
                                <asp:UpdatePanel ID="UpnlDate" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlDate" CssClass="txtbox" TabIndex="4" runat="server" onchange="fnDateChange();"></asp:DropDownList>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                        <asp:UpdatePanel ID="upnlproperty" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:Panel ID="ItemGridPanel" runat="server" CssClass="qrg-property">
                                    <table border="0" cellpadding="0" cellspacing="0" class="bor_table" align="center">
                                        <tr>
                                            <td align="center">
                                                <usrctrl:Header ID="GRID" runat="server"></usrctrl:Header>
                                            </td>
                                        </tr>
                                    </table>
                                </asp:Panel>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                        <div class="qrg-actions">
                            <asp:Button ID="btnSearch" OnClientClick="return fnvnovalidate();" runat="server" CssClass="btn" Text="Search" TabIndex="15"></asp:Button>
                            <asp:Button ID="btnClear" OnClientClick="fnctrlclear();" runat="server" CssClass="btn" Text="Clear" TabIndex="16"></asp:Button>
                        </div>
                    </asp:Panel>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>

    <!--Result: outside UpdatePanelSecond so Export stays a full postback (file download). The grid's
        own UpdatePanel is refreshed by the code-behind after Search. -->
    <div class="qs-card qs-gap cvp-rescard">
        <div class="qs-section-hd">
            <div class="qs-section-hd__dot"></div>Result
            <div class="cvp-export">
                <asp:Label ID="lblEType" runat="server" Text="Export"></asp:Label>
                <asp:DropDownList ID="cboExport" runat="server" CssClass="txtbox" TabIndex="21">
                    <asp:ListItem Text="Pdf" Value="1"></asp:ListItem>
                    <asp:ListItem Text="Xls" Value="2"></asp:ListItem>
                </asp:DropDownList>
                <asp:Button ID="btn_Export" TabIndex="22" runat="server" CssClass="btn" Text="Export"></asp:Button>
            </div>
        </div>
        <div class="qs-card__body cvp-body">
            <div class="cvp-tools">
                <dx:ASPxButton ID="buttonToggleCustomWindow" runat="server" Text="Show Customization Window"
                    AutoPostBack="false" TabIndex="20" ClientInstanceName="btnToggleCustomWindow">
                    <ClientSideEvents Click="function(s, e) {OnBtnToggleCustomWindowClick(s,e);}" />
                </dx:ASPxButton>
            </div>
            <asp:UpdatePanel ID="UpnlgrdCompPhysical" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:Panel ID="pnlCompPhysical" runat="server" Width="100%">
                        <dx:ASPxGridView ID="gv_CompPhysical" ClientInstanceName="gv_CompPhysical" KeyFieldName="ItemPhysicalStockID" runat="server" AutoGenerateColumns="false" Width="1212px" CssClass="qfu-grid">                                                    <Columns>
                                                        <dx:GridViewDataColumn runat="Server" Caption="S.No" Settings-AllowAutoFilter="False" VisibleIndex="1" Settings-AllowSort="False" Settings-AllowGroup="False" Settings-AllowHeaderFilter="False" Width="50px">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Center">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn runat="Server" Caption="Item Code" Width="90px" FieldName="ItemCode" VisibleIndex="2">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                            <DataItemTemplate>
                                                                <a runat="server" id="hypLinkItemcode" href="" target="_blank" oninit="OnLinkInit"></a>
                                                            </DataItemTemplate>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn runat="Server" Caption="Item Name" Width="350px" FieldName="ItemName" VisibleIndex="3">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn runat="Server" Caption="Name" Width="120px" FieldName="Name" VisibleIndex="4">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn runat="Server" Caption="Group" Width="120px" FieldName="Group" VisibleIndex="5">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn runat="Server" Caption="Brand" Width="120px" FieldName="Brand" VisibleIndex="6">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn runat="Server" Caption="Computer Stock" Width="130px" FieldName="ComputerStock" VisibleIndex="7">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn runat="Server" Caption="Physical Stock" Width="130px" FieldName="PhysicalStock" VisibleIndex="8">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn runat="Server" Caption="Diff Stock" Width="100px" FieldName="MinusStock" VisibleIndex="9">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                    </Columns>
                                                    <TotalSummary>
                                                        <dx:ASPxSummaryItem DisplayFormat="Total : " FieldName="Brand" ShowInColumn="Brand"
                                                            ShowInGroupFooterColumn="true" SummaryType="Count" />
                                                        <dx:ASPxSummaryItem DisplayFormat="{0}" FieldName="ComputerStock" ShowInColumn="Computer Stock"
                                                            ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                        <dx:ASPxSummaryItem DisplayFormat="{0}" FieldName="PhysicalStock" ShowInColumn="Physical Stock"
                                                            ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                        <dx:ASPxSummaryItem DisplayFormat="{0}" FieldName="MinusStock" ShowInColumn="Diff Stock"
                                                            ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                    </TotalSummary>
                                                    <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True" HorizontalScrollBarMode="Visible"
                                                        ShowGroupPanel="True" ShowHeaderFilterButton="True" />
                                                    <SettingsPager AllButton-Visible="true" PrevPageButton-Visible="true" PageSize="10"
                                                        NextPageButton-Visible="true">
                                                    </SettingsPager>
                            <Styles>
                                <Footer HorizontalAlign="right" Font-Bold="true"></Footer>
                            </Styles>
                            <settingscustomizationwindow enabled="true" />
                            <Settings ShowFilterRow="true" ShowGroupPanel="true" ShowFilterRowMenu="true" ShowFooter="true"
                                ShowFilterBar="Visible" ShowHeaderFilterButton="true" />
                            <Settings ShowGroupPanel="true" ShowHeaderFilterButton="true" />
                            <SettingsBehavior ColumnResizeMode="Control" />
                        </dx:ASPxGridView>
                    </asp:Panel>
                </ContentTemplate>
            </asp:UpdatePanel>
            <dx:ASPxGridViewExporter ID="gvExport_DCPurReturnDev" TopMargin="19" LeftMargin="19"
                RightMargin="19" BottomMargin="19" runat="server">
                <PageHeader>
                    <Font Size="Smaller"></Font>
                </PageHeader>
                <PageFooter>
                    <Font Size="Smaller"></Font>
                </PageFooter>
            </dx:ASPxGridViewExporter>
        </div>
    </div>
    </div>
    </div>
    <%--<center>
        <table>
            <tr>
                <td>
                    <asp:UpdateProgress ID="udpMsg" runat="server" AssociatedUpdatePanelID="UpdatePanelSecond">
                        <ProgressTemplate>
                            <div id="progressBackgroundFilter">
                            </div>
                            <div id="processMessage">
                                Loading…<br />
                                <br />
                                <img src="../images/Progress.gif" alt="" id="Progress" /></div>
                            &nbsp;
                        </ProgressTemplate>
                    </asp:UpdateProgress>
                    &nbsp;
                </td>
            </tr>
        </table>
    </center>--%>
</asp:Content>
