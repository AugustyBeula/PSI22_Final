<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="RP_DailyBalanceLedgerReport.aspx.vb" Inherits="FA_Reports_RP_DailyBalanceLedgerReport"
    Title="DailyBalanceLedger" %>

<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxtc" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxw" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='JavaScript' src="../js/UsrCtrl.js" type='text/javascript'></script>
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' src="../js/DailyBalanceLedger.js?v=1.2" type="text/javascript"></script>

    <!-- Redesign: qsx header (with the Filter show/hide checkbox on the right), Filter card inside
         pnlFilter (still shown/hidden by fnFilter / buttonStatus), Result card with Export in its heading
         and the grid in the shared qfu-grid skin.
         Original markup: RP_DailyBalanceLedgerReport.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* report-redesign.css hides a filter card that has no PnlDateFilter panel; this page hides it
           through pnlFilter instead, so keep the card itself visible. */
        .qtn-app .qsx-filtercard { display: block !important; }
        /* The JS shows pnlFilter with display:table-cell; render it as a full-width block. */
        .qtn-app div[id$="pnlFilter"]:not([style*="none"]) { display: block !important; }
        /* Filter toggle in the header: a light pill. */
        .qtn-app .dbl-ftoggle { display: inline-flex; align-items: center; gap: 6px; padding: 4px 12px; border-radius: 999px;
            background: rgba(255,255,255,.18); border: 1px solid rgba(255,255,255,.45); color: #fff; font-weight: 600; font-size: 12px; }
        .qtn-app .dbl-ftoggle label { color: #fff; cursor: pointer; }
        .qtn-app .dbl-ftoggle input { margin: 0 4px 0 0; cursor: pointer; }
        /* Result card: Export tools on the right of the card heading; grid scrolls sideways. */
        .qtn-app .dbl-rescard .qs-section-hd { display: flex; align-items: center; }
        .qtn-app .dbl-export { margin-left: auto; display: flex; align-items: center; gap: 8px; font-weight: 600; text-transform: none; letter-spacing: 0; }
        .qtn-app .dbl-export span { color: #fff; width: auto !important; }
        .qtn-app .dbl-export select { height: 24px !important; width: auto !important; min-width: 90px; border-radius: 4px; border: 1px solid #c9d7e5; color: #1d3b5a; }
        .qtn-app .dbl-export input.btn { height: 24px; padding: 0 14px; width: auto !important; border-radius: 6px;
            background: #fff !important; color: #2563eb !important; border: 1.5px solid #bfd3f6 !important; font-weight: 600; cursor: pointer; }
        /* Filter grid laid out like the old page (see the comment in the markup). Fixed column
           widths so the spanning Ledger Group field cannot stretch the "To" column. */
        .qtn-app .dbl-grid.qrg-fgrid { grid-template-columns: max-content 160px 26px 160px max-content 280px; }
        .qtn-app .dbl-grid > .dbl-to { padding-left: 0; }
        .qtn-app .dbl-grid > .dbl-right { padding-left: 40px; }
        .qtn-app .dbl-wide { grid-column: span 3; min-width: 0; }
        .qtn-app .dbl-wide select { width: 100% !important; }
        /* Ledger search list: drop-down as wide as the Ledger box, drawn over the cards below
           instead of being clipped by the Filter card. */
        .qtn-app .qsx-filtercard { position: relative; z-index: 20; overflow: visible !important; }
        .qtn-app .qsx-filtercard .qs-card__body { overflow: visible !important; }
        .qtn-app .qrg-cust select[id$="lstitems"] { width: 280px !important; min-width: 280px; box-sizing: border-box; background: #fff; }
        .qtn-app .dbl-body div[id$="pnlGrid"] { width: 100% !important; }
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
                    <div class="qs-title"><asp:Label ID="lblHeader" Text="Daily Balance Ledger" runat="server"></asp:Label></div>
                    <div class="qs-subtitle">Finance / Reports</div>
                </div>
            </div>
            <div class="qsx-header__right">
                <span class="dbl-ftoggle" title="Show / hide the filter">
                    <asp:CheckBox ID="chkfilter" Text="Filter" onclick="fnFilter()" runat="server" />
                </span>
            </div>
        </div>

        <div style="display: none;">
            <asp:HiddenField ID="hidButtunStatus" runat="server" />
            <asp:HiddenField ID="hidLedger" runat="server" />
            <asp:HiddenField ID="hidLedgerID" runat="server" />
            <asp:HiddenField ID="hidFromDate" runat="server"></asp:HiddenField>
            <asp:HiddenField ID="hidToDate" runat="server"></asp:HiddenField>
        </div>

        <div class="qrg-err">
            <asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg"></asp:Label>
        </div>

        <!--Filter-->
        <asp:Panel ID="pnlFilter" runat="server" Width="100%">
            <div class="qs-card qs-gap qsx-filtercard">
                <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filter</div>
                <div class="qs-card__body">
                    <!-- Same arrangement as the old page:
                         Date From [..]  To [..]      Branches [....]
                         Ledger Group [..........]    Ledger   [....] -->
                    <div class="qrg-fgrid dbl-grid">
                        <span class="qs-label">Date From</span>
                        <div class="qrg-date">
                            <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false"
                                maxlength="50" borderwidth="1px" type="text" readonly="readOnly" tabindex="1" />
                            <button id="btnDtFrom" type="reset" causesvalidation="false" class="btn" tabindex="2" title="Pick date">&#128197;</button>
                        </div>
                        <span class="qs-label dbl-to">To</span>
                        <div class="qrg-date">
                            <input id="txtDateTo" runat="server" class="txtbox_date" enabled="false"
                                maxlength="50" borderwidth="1px" type="text" readonly="readOnly" tabindex="3" />
                            <button id="btnDtTo" type="reset" causesvalidation="false" class="btn" tabindex="4" title="Pick date">&#128197;</button>
                        </div>
                        <span class="qs-label dbl-right">Branches</span>
                        <div>
                            <asp:DropDownList ID="cboBranch" runat="server" CssClass="txtbox" TabIndex="5">
                            </asp:DropDownList>
                        </div>

                        <span class="qs-label">Ledger Group</span>
                        <div class="dbl-wide">
                            <asp:DropDownList ID="cboLedgerGroup" onchange="cboLedgerGroup_Click();" runat="server"
                                CssClass="txtbox" TabIndex="8">
                            </asp:DropDownList>
                        </div>
                        <span class="qs-label dbl-right">Ledger</span>
                        <div class="qrg-cust">
                            <usrctrl:SearchList ID="usrctrlLedger" TabIndex="7" runat="server" MaxLength="50"
                                UsrCtrlWidth="276" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnLedgerSelected();"
                                WebServiceName="FARepSearchList" WebFunctionName="GetDailyLedgerList" ValidateJsFn="fnValidateLedger();"
                                TextOnChangeJSFn="fnLedgerChanged();" UsrCtrlListWidth="276"></usrctrl:SearchList>
                        </div>
                    </div>
                    <div class="qrg-actions">
                        <asp:Button ID="btnSearch" OnClientClick="return btnSearch_Click();" CssClass="btn"
                            runat="server" Text="Search" TabIndex="16"></asp:Button>
                        <asp:Button ID="btnClear" OnClientClick="buttonStatus(2);" CssClass="btn" runat="server"
                            Text="Clear" TabIndex="17"></asp:Button>
                    </div>
                </div>
            </div>
        </asp:Panel>

        <!--Result-->
        <div class="qs-card qs-gap dbl-rescard">
            <div class="qs-section-hd">
                <div class="qs-section-hd__dot"></div>Result
                <div class="dbl-export">
                    <asp:Label ID="lblEType" runat="server" Text="Export Type"></asp:Label>
                    <asp:DropDownList ID="cboExport" runat="server" CssClass="txtbox">
                        <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                        <asp:ListItem Text="Csv" Value="1"></asp:ListItem>
                        <asp:ListItem Text="Pdf" Value="2"></asp:ListItem>
                        <asp:ListItem Text="Xls" Value="3"></asp:ListItem>
                        <asp:ListItem Text="Rtf" Value="4"></asp:ListItem>
                    </asp:DropDownList>
                    <asp:Button runat="server" ID="btn_Export" CssClass="btn" Text="Export" TabIndex="8"></asp:Button>
                </div>
            </div>
            <div class="qs-card__body dbl-body">
                <asp:Panel ID="pnlGrid" ScrollBars="Horizontal" Width="100%" runat="server">
                    <asp:UpdatePanel ID="uplGrid" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <dxwgv:ASPxGridView ID="gvwDailyLedgerBalance" KeyFieldName="FA_LedgerID" ClientInstanceName="gvwDailyLedgerBalance" runat="server" SettingsPager-PageSize="10" AutoGenerateColumns="True" Width="100%" CssClass="qfu-grid">
                                <Columns>
                                    <dxwgv:GridViewDataTextColumn VisibleIndex="0" Visible="false" FieldName="FA_LedgerID" Caption="FA_LedgerID" Width="40px">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataTextColumn>
                                    <dxwgv:GridViewDataTextColumn FieldName="LedgerName" Caption="Ledger" VisibleIndex="4" Width="120">
                                        <HeaderStyle HorizontalAlign="center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataTextColumn>
                                    <dxwgv:GridViewDataDateColumn Caption="VoucherDate" FieldName="VDate" VisibleIndex="2" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy" Width="100" Settings-AllowAutoFilter="False">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                    </dxwgv:GridViewDataDateColumn>
                                    <dxwgv:GridViewDataTextColumn FieldName="Debit" Caption="Debit" VisibleIndex="6" Width="75px">
                                        <HeaderStyle HorizontalAlign="center" />
                                        <CellStyle HorizontalAlign="Right">
                                        </CellStyle>
                                    </dxwgv:GridViewDataTextColumn>
                                    <dxwgv:GridViewDataTextColumn FieldName="Credit" Caption="Credit" VisibleIndex="7" Width="35px">
                                        <HeaderStyle HorizontalAlign="center" />
                                        <CellStyle HorizontalAlign="Right">
                                        </CellStyle>
                                    </dxwgv:GridViewDataTextColumn>
                                </Columns>
                                <SettingsLoadingPanel Mode="ShowOnStatusBar" />
                                <settingscustomizationwindow enabled="True" />
                                <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True" ShowGroupPanel="True" ShowHeaderFilterButton="True" />
                                <SettingsBehavior ColumnResizeMode="Control" />
                            </dxwgv:ASPxGridView>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </asp:Panel>
                <dxwgv:ASPxGridViewExporter ID="gveDailyLedgerBalance" GridViewID="gvwDailyLedgerBalance"
                    runat="server">
                </dxwgv:ASPxGridViewExporter>
            </div>
        </div>
    </div>
    </div>

    <asp:SqlDataSource ID="DSrcDailyLedgerBalance" runat="server" ConnectionString="<%$ appSettings:Connectioninfo %>"
        ProviderName="System.Data.OleDb" SelectCommand="URP_FA_00002_LedgerDailyBalance"
        SelectCommandType="storedProcedure">
        <SelectParameters>
            <asp:Parameter Name="CompanyID" DbType="Int32" DefaultValue="-4" />
            <asp:SessionParameter Name="FA_BranchID" DbType="Int32" DefaultValue="-4" />
            <asp:SessionParameter Name="FinYear" DbType="Int32" DefaultValue="-4" />
            <asp:Parameter Name="FDate" DbType="date" DefaultValue="-4" />
            <asp:Parameter Name="TDate" DbType="date" DefaultValue="-4" />
            <asp:Parameter Name="FA_LedgerID" DbType="Int32" DefaultValue="-4" />
        </SelectParameters>
    </asp:SqlDataSource>
</asp:Content>
