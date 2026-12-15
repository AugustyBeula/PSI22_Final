<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_Quotation_FollowUp_InHand.aspx.vb" Inherits="Reports_RP_Quotation_FollowUp_InHand" Title="Quotation Followup" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxtc" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxw" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>

    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>
    <script language='javascript' src="../js/RP_QuotationFollowupInhand.js?v=1.2" type="text/javascript"></script>

    <script type="text/javascript">
        function RequestHandlerload() {

        }
        function fnGeneral() {

        }


        function OnMoreInfoClick(contentUrl) {
            CNPopUpCtrl.SetContentUrl(contentUrl);
            CNPopUpCtrl.Show();
        }
        function fnHidepopupEscalate() {
            CNPopUpCtrl.Hide();
            window.open("../Reports/RP_Quotation_FollowUp_InHand.aspx", "_self")
        }

        function OnMoreInfoClickFeed(FeedBackUrl) {
            CNPOPCtrlFeedBack.SetContentUrl(FeedBackUrl);
            CNPOPCtrlFeedBack.Show();
        }
        function fnHidepopup() {

            CNPOPCtrlFeedBack.Hide();
            window.open("../Reports/RP_Quotation_FollowUp_InHand.aspx","_self")
            
        }


        function OnMoreInfoClickcomp(CompletionUrl) {
            CNPOPCtrlComp.SetContentUrl(CompletionUrl);
            CNPOPCtrlComp.Show();
        }
        function fnHidepopupcomp() {

            CNPOPCtrlComp.Hide();
            window.open("../Reports/RP_Quotation_FollowUp_InHand.aspx", "_self")
        }
        function setPopupWidth() {
            
            // Get the ASPxPopupControl client instance
         //   var popup = document.getElementById('IdeatecTransaction_ContentPlaceHolder1_ASPxPopupControl2');

            if (CNPOPCtrlFeedBack) {
                // Set the width of the popup
                CNPOPCtrlFeedBack.SetWidth(window.innerWidth - 150);
                var height ="40vh";
                CNPOPCtrlFeedBack.SetHeight(window.innerHeight - 150);
            }
        }


        // Size the grid so it fills the visible window: rows scroll inside the grid
        // (header/filter row stay frozen, horizontal bar always on screen) instead of the page.
        var qfuResizeBound = false;
        function qfuFitGrid(s, e) {
            var g = (s && s.GetMainElement) ? s : (typeof grdv_QuotationFollowUp !== 'undefined' ? grdv_QuotationFollowUp : null);
            if (!g || !g.GetMainElement) return;
            var el = g.GetMainElement();
            if (!el) return;
            var top = el.getBoundingClientRect().top + (window.pageYOffset || document.documentElement.scrollTop || 0);
            var h = Math.max(360, window.innerHeight - top - 8);
            if (g.SetHeight) g.SetHeight(h);
            if (!qfuResizeBound) {
                qfuResizeBound = true;
                var t;
                window.addEventListener('resize', function () {
                    clearTimeout(t);
                    t = setTimeout(function () { qfuFitGrid(grdv_QuotationFollowUp); }, 150);
                });
            }
        }

        //function OnGrigColumnResizing(s, e) {
        //    if (e.column.fieldName == 'ColorFlag')
        //        e.cancel = true;
        //}

    </script>

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/WebService/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>

    <asp:HiddenField ID="hidCurDate" runat="server" />
    <asp:HiddenField ID="hidApproved" runat="server" />
    <asp:HiddenField ID="hidSupervisor" runat="server" />
    <asp:HiddenField ID="hidModuleApproved" runat="server" />
    <asp:HiddenField ID="hidFeedBackRights" runat="server" />
    <asp:HiddenField ID="HidEscalateRights" runat="server" />
    <asp:HiddenField ID="hidCompletionRights" runat="server" />

    <asp:HiddenField ID="HidView" runat="server" />


    <asp:HiddenField ID="hidCurrDt" runat="server" />
    <asp:HiddenField ID="hidFinStartDate" runat="server" />
    <asp:HiddenField ID="hidDefaultEndDate" runat="server" />
    <asp:HiddenField ID="hidFinEndDate" runat="server" />
    <asp:HiddenField ID="HiddenField2" runat="server" />
    <asp:HiddenField ID="hidFromDte" runat="server" />
    <asp:HiddenField ID="hidToDte" runat="server" />

    <asp:HiddenField ID="HidFinYear" runat="server" />
    <asp:HiddenField ID="HiddenField1" runat="server" />

    <style type="text/css">
        /* ===== Quotation Follow-up report: page-scoped modern layout ===== */
        .qfu-page { box-sizing: border-box; width: 100%; max-width: 100%; padding: 14px 16px 10px; font-family: "Segoe UI", Tahoma, Arial, sans-serif; }
        .qfu-page *, .qfu-page *:before, .qfu-page *:after { box-sizing: border-box; }
        .qfu-card { background: #fff; border-radius: 12px; box-shadow: 0 2px 10px rgba(20, 50, 90, .10); overflow: hidden; min-width: 0; }
        .qfu-head { display: flex; flex-wrap: wrap; align-items: center; justify-content: space-between; gap: 10px;
                    padding: 12px 18px; background: linear-gradient(90deg, #1d4e7e 0%, #2f74b0 60%, #3c8fd0 100%); color: #fff; }
        .qfu-title { display: flex; align-items: center; gap: 10px; font-size: 17px; font-weight: 600; letter-spacing: .2px; }
        .qfu-title-icon { display: inline-flex; align-items: center; justify-content: center; width: 32px; height: 32px; border-radius: 8px; background: rgba(255,255,255,.18); }
        .qfu-sub { font-size: 12px; font-weight: 400; opacity: .85; margin-top: 1px; }
        .qfu-tools { display: flex; flex-wrap: wrap; align-items: center; gap: 8px; }
        .qfu-tools .lbl, .qfu-tools span.lbl { color: #e6f0fa !important; font-size: 12px !important; font-weight: 500; background: none !important; }
        .qfu-tools select { height: 30px; min-width: 120px; padding: 0 8px; border: 0 !important; border-radius: 6px; background: #fff; color: #1d3b5a; font-size: 13px; }
        .qfu-tools .qfu-btn { height: 30px; padding: 0 16px; border: 0 !important; border-radius: 15px; background: #ffb547 !important; color: #2a1a00 !important;
                              font-weight: 600; font-size: 13px; cursor: pointer; background-image: none !important; box-shadow: 0 1px 3px rgba(0,0,0,.2); }
        .qfu-tools .qfu-btn:hover { background: #ffc66e !important; }
        .qfu-body { padding: 10px 12px 12px; min-width: 0; }
        .qfu-hint { font-size: 12px; color: #5a6f86; padding: 0 4px 8px; }
        .qfu-err { text-align: center; padding: 4px 0; }

        /* ===== Compact mode: more rows in the grid ===== */
        .qfu-page { padding: 6px 10px 0 !important; }
        .qfu-head { padding: 6px 14px !important; }
        .qfu-title { font-size: 15px !important; }
        .qfu-title-icon { width: 26px !important; height: 26px !important; }
        .qfu-sub { font-size: 11px !important; }
        .qfu-tools select, .qfu-tools .qfu-btn { height: 26px !important; }
        .qfu-body { padding: 4px 6px 6px !important; }
        .qfu-err { padding: 0 !important; line-height: 0; }       /* empty error label → no strip */
        .qfu-err span { display: block; line-height: normal; }
        .qfu-grid td[class*="dxgvHeader"] { padding: 5px 6px !important; }
        .qfu-grid [class*="dxgvGroupPanel"] { padding: 4px 10px !important; font-size: 12px; }
        .qfu-grid tr[class*="dxgvFilterRow"] > td { padding: 2px 4px !important; }
        .qfu-grid tr[class*="dxgvFilterRow"] input { height: 22px !important; }
        .qfu-grid tr[class*="dxgvDataRow"] > td { padding: 3px 8px !important; line-height: 18px; }
        .qfu-grid tr[class*="dxgvDataRow"] a[class*="dxeHyperlink"] { padding: 0 9px !important; line-height: 18px; }
        .qfu-grid tr[class*="dxgvFooter"] > td { padding: 4px 8px !important; }
        .qfu-grid [class*="dxgvPagerBottomPanel"] { padding: 2px 8px !important; }

        /* --- grid skin (scoped) --- */
        .qfu-grid { border: 1px solid #d6e2ee !important; border-radius: 8px; overflow: hidden; font-size: 13px; }
        /* NOTE: Web.config sets DevExpress theme "PlasticBlue", so the real class names carry a
           suffix (dxgvHeader_PlasticBlue, dxgvDataRowAlt_PlasticBlue …). Use [class*=] selectors. */
        .qfu-grid td[class*="dxgvHeader"] { background: #24598c !important; background-image: none !important; color: #fff !important;
                                   font-weight: 600; border-color: #3a6d9e !important; padding: 8px 6px !important; white-space: nowrap; }
        .qfu-grid td[class*="dxgvHeader"] a, .qfu-grid td[class*="dxgvHeader"] td { color: #fff !important; }
        .qfu-grid tr[class*="dxgvDataRow"] > td { padding: 6px 8px !important; border-color: #e3ebf3 !important; vertical-align: middle; }
        /* zebra: white / light blue */
        .qfu-grid tr[class*="dxgvDataRow"], .qfu-grid tr[class*="dxgvDataRow"] > td { background-color: #ffffff !important; }
        .qfu-grid tr[class*="dxgvDataRowAlt"], .qfu-grid tr[class*="dxgvDataRowAlt"] > td { background-color: #e8f1fb !important; }
        /* focused (clicked) row + hover */
        .qfu-grid tr[class*="dxgvFocusedRow"], .qfu-grid tr[class*="dxgvFocusedRow"] > td { background-color: #d3e5f8 !important; color: #10324f !important; }
        .qfu-grid tr[class*="dxgvDataRow"]:hover > td, .qfu-grid tr[class*="dxgvDataRowHover"] > td { background-color: #fff2d6 !important; }
        .qfu-grid tr[class*="dxgvFilterRow"] > td { background: #eef4fa !important; padding: 4px !important; }
        .qfu-grid tr[class*="dxgvFilterRow"] input { border: 1px solid #c9d7e5 !important; border-radius: 4px; height: 24px; }
        .qfu-grid [class*="dxgvGroupPanel"] { background: #f7fafd !important; color: #6b819a !important; font-style: italic; padding: 8px 10px !important; border-bottom: 1px solid #e1eaf3 !important; }
        .qfu-grid tr[class*="dxgvFooter"], .qfu-grid tr[class*="dxgvFooter"] > td { background: #1d4e7e !important; background-image: none !important; color: #fff !important;
                                   font-weight: 700; padding: 8px !important; white-space: nowrap; }
        .qfu-grid [class*="dxgvPagerBottomPanel"], .qfu-grid [class*="dxgvPagerTopPanel"] { background: #f7fafd !important; border-top: 1px solid #e1eaf3 !important; padding: 6px 8px !important; }
        .qfu-grid [class*="dxgvFilterBar"] { background: #f7fafd !important; border-top: 1px solid #e1eaf3 !important; }
        .qfu-grid td[class*="dxgvDetailCell"] { background: #f9fbfe !important; padding: 10px !important; }
        /* action links as pills */
        .qfu-grid tr[class*="dxgvDataRow"] a[class*="dxeHyperlink"] { display: inline-block; padding: 2px 10px; border-radius: 11px;
                    background: #dbe9f8; color: #1d5fa0 !important; text-decoration: none !important; font-size: 12px; font-weight: 500; }
        .qfu-grid tr[class*="dxgvDataRow"] a[class*="dxeHyperlink"]:hover { background: #2f74b0; color: #fff !important; }
        .qfu-grid tr[class*="dxgvDataRow"] [class*="dxeDisabled"] { background: #eef0f2 !important; color: #a0a8b0 !important; }
        /* scrollbars inside the grid */
        .qfu-grid ::-webkit-scrollbar { width: 11px; height: 11px; }
        .qfu-grid ::-webkit-scrollbar-thumb { background: #9bb7d3; border-radius: 6px; border: 2px solid #f2f6fa; }
        .qfu-grid ::-webkit-scrollbar-thumb:hover { background: #6f97bf; }
        .qfu-grid ::-webkit-scrollbar-track { background: #f2f6fa; }

        /* ===== Redesign: standard blue page header (psi-redesign .qsx-header) ===== */
        /* Reports get a horizontally scrolling content region, which pushes the sticky header
           down by the app-bar offset (empty band above it); same fix as report-redesign.css. */
        html.qsx-report body #qsxContent { overflow: visible !important; }
        .qfu-page .qsx-page { padding: 0 !important; }
        .qfu-page .qsx-header__right { flex-wrap: wrap; }
        .qfu-page .qsx-header .qfu-tools select { height: 26px !important; width: auto !important; }
        .qfu-page .qfu-card.qs-gap { margin-top: 10px; }

        /* ===== Detail-row tabs (Item Details / Other Details / Contacts / FollowUp History) =====
           Restyled to the grid's look: inactive tabs light blue with steel-blue text, the active
           tab the grid-header blue (#24598c) with white text, thin header-blue line under the
           strip. Covers both DevExpress renders (lightweight li.dxtc-* and classic td.dxtc*). */
        .qfu-grid [class*="dxtc"] li.dxtc-tab,
        .qfu-grid [class*="dxtc"] td[class*="dxtcTab"]:not([class*="dxtcTabs"]) {
            background: #eef4fa !important; background-image: none !important;
            border: 1px solid #c9d7e5 !important; border-bottom: 0 !important;
            border-radius: 6px 6px 0 0 !important; margin-right: 3px !important;
        }
        .qfu-grid [class*="dxtc"] li.dxtc-tab a, .qfu-grid [class*="dxtc"] li.dxtc-tab span,
        .qfu-grid [class*="dxtc"] td[class*="dxtcTab"]:not([class*="dxtcTabs"]),
        .qfu-grid [class*="dxtc"] td[class*="dxtcTab"]:not([class*="dxtcTabs"]) a,
        .qfu-grid [class*="dxtc"] td[class*="dxtcTab"]:not([class*="dxtcTabs"]) span {
            color: #24598c !important; font-weight: 600; font-size: 12px; text-decoration: none !important;
        }
        .qfu-grid [class*="dxtc"] li.dxtc-tab:hover,
        .qfu-grid [class*="dxtc"] td[class*="dxtcTabHover"] { background: #dbe9f8 !important; }
        .qfu-grid [class*="dxtc"] li.dxtc-activeTab,
        .qfu-grid [class*="dxtc"] td[class*="dxtcActiveTab"] {
            background: #24598c !important; background-image: none !important;
            border: 1px solid #24598c !important; border-bottom: 0 !important;
            border-radius: 6px 6px 0 0 !important; margin-right: 3px !important;
        }
        .qfu-grid [class*="dxtc"] li.dxtc-activeTab a, .qfu-grid [class*="dxtc"] li.dxtc-activeTab span,
        .qfu-grid [class*="dxtc"] td[class*="dxtcActiveTab"],
        .qfu-grid [class*="dxtc"] td[class*="dxtcActiveTab"] a,
        .qfu-grid [class*="dxtc"] td[class*="dxtcActiveTab"] span {
            color: #fff !important; font-weight: 600; font-size: 12px; text-decoration: none !important;
        }
        /* the dark band under the strip -> thin grid-header-blue line; content box light border */
        .qfu-grid [class*="dxtc"] .dxtc-content,
        .qfu-grid [class*="dxtc"] td[class*="dxtcPageContent"],
        .qfu-grid [class*="dxtc"] td[class*="dxtcContent"] {
            border: 1px solid #c9d7e5 !important; border-top: 2px solid #24598c !important;
            border-radius: 0 6px 6px 6px; background: #fff !important;
        }
        .qfu-grid [class*="dxtc"] .dxtc-strip, .qfu-grid [class*="dxtc"] .dxtc-stripContainer,
        .qfu-grid [class*="dxtc"] td[class*="dxtcTabsCell"], .qfu-grid [class*="dxtc"] [class*="dxtcLeftAlignCell"],
        .qfu-grid [class*="dxtc"] td[class*="dxtcSpacer"], .qfu-grid [class*="dxtc"] td[class*="dxtcTabSpacer"] {
            background: transparent !important; background-image: none !important; border-color: transparent !important;
        }

        /* ===== Pager "Page size" drop-down button =====
           The theme's dark-blue square with a white arrow -> light box with a steel-blue chevron,
           matching the grid's filter inputs. */
        .qfu-grid [class*="dxgvPagerBottomPanel"] table[class*="dxeButtonEdit"],
        .qfu-grid [class*="dxgvPagerTopPanel"] table[class*="dxeButtonEdit"] {
            border: 1px solid #c9d7e5 !important; border-radius: 4px; background: #fff !important; overflow: hidden;
        }
        .qfu-grid [class*="dxgvPagerBottomPanel"] td[class*="dxeButtonEditButton"],
        .qfu-grid [class*="dxgvPagerTopPanel"] td[class*="dxeButtonEditButton"] {
            width: 20px !important; padding: 0 !important; border: 0 !important; border-left: 1px solid #c9d7e5 !important;
            background: #eef4fa url("data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' width='10' height='6' viewBox='0 0 10 6'%3E%3Cpath d='M1 1l4 4 4-4' fill='none' stroke='%2324598c' stroke-width='1.8' stroke-linecap='round' stroke-linejoin='round'/%3E%3C/svg%3E") no-repeat center !important;
        }
        .qfu-grid [class*="dxgvPagerBottomPanel"] td[class*="dxeButtonEditButton"]:hover,
        .qfu-grid [class*="dxgvPagerTopPanel"] td[class*="dxeButtonEditButton"]:hover { background-color: #dbe9f8 !important; }
        .qfu-grid [class*="dxgvPagerBottomPanel"] td[class*="dxeButtonEditButton"] img,
        .qfu-grid [class*="dxgvPagerTopPanel"] td[class*="dxeButtonEditButton"] img { opacity: 0 !important; }
        .qfu-grid [class*="dxgvPagerBottomPanel"] input[class*="dxeEditArea"],
        .qfu-grid [class*="dxgvPagerTopPanel"] input[class*="dxeEditArea"] { color: #1d3b5a !important; background: #fff !important; }
    </style>

    <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
        <ContentTemplate>
            <asp:Panel runat="server" ID="pnl1" CssClass="qfu-page">
            <%-- Redesign: standard blue page header (same as the other redesigned reports), with the
                 Export controls on its right. The card and grid below are unchanged.
                 Original markup: RP_Quotation_FollowUp_InHand.aspx.bak_predesign. --%>
            <div class="qsx-page qtn-app">
                <div class="qsx-header">
                    <div class="qsx-header__left">
                        <div class="qsx-header__icon">&#9989;</div>
                        <div>
                            <div class="qs-title">Quotation Followup</div>
                            <div class="qs-subtitle">Quotations in hand &middot; feedback, escalation &amp; completion</div>
                        </div>
                    </div>
                    <div class="qsx-header__right">
                        <div class="qfu-tools">
                            <asp:Label ID="lblExport" runat="server" Text="Export Mode" CssClass="lbl"></asp:Label>
                            <asp:DropDownList ID="ddlMode" runat="server" TabIndex="8">
                                <asp:ListItem Value="1">Master</asp:ListItem>
                                <asp:ListItem Value="2">Master &amp; Detail</asp:ListItem>
                            </asp:DropDownList>
                            <asp:Label ID="lblEType" runat="server" Text="Export Type" CssClass="lbl"></asp:Label>
                            <asp:DropDownList ID="ddlType" runat="server" TabIndex="9">
                                <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                                <asp:ListItem Value="1">Pdf</asp:ListItem>
                                <asp:ListItem Value="2">Xls</asp:ListItem>
                            </asp:DropDownList>
                            <asp:Button ID="btnExport" runat="server" Text="Export" TabIndex="10" CssClass="qfu-btn" OnClientClick="return fnexporttype()" />
                        </div>
                    </div>
                </div>
              <div class="qfu-card qs-gap">
                <div class="qfu-body">
                    <div class="qfu-err">
                        <dx:ASPxLabel ID="lblErrMsg" runat="server" Style="color: Red;" CssClass="lbl" Font-Size="Medium">
                        </dx:ASPxLabel>
                    </div>
                            <asp:UpdatePanel ID="UpnlgrdMaster" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:Panel ID="PnlMaster" runat="server" ScrollBars="None">
                                        <dxwgv:ASPxGridView ID="grdv_QuotationFollowUp" runat="server" KeyFieldName="QuotationID" AutoGenerateColumns="true"
                                            Width="100%" CssClass="qfu-grid" ClientInstanceName="grdv_QuotationFollowUp" Settings-ShowHeaderFilterButton="true">
                                            <ClientSideEvents Init="qfuFitGrid" EndCallback="qfuFitGrid" />
                                            <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True"
                                                HorizontalScrollBarMode="Auto" VerticalScrollBarMode="Auto" VerticalScrollableHeight="420"
                                                ShowGroupPanel="True" ShowHeaderFilterButton="True" />
                                            <SettingsBehavior ColumnResizeMode="Control" EnableRowHotTrack="true" />
                                            <SettingsPager AllButton-Visible="true" PrevPageButton-Visible="true" PageSize="20"
                                                NextPageButton-Visible="true">
                                                <PageSizeItemSettings Visible="true" Items="10, 20, 50, 100" ShowAllItem="true" />
                                            </SettingsPager>

                                            <SettingsDetail AllowOnlyOneMasterRowExpanded="true" ExportMode="All" ShowDetailRow="true" />
                                            <Columns>
                                             
                                        
                                                <dxwgv:GridViewDataColumn FixedStyle="Left" FieldName="ColorFlag" VisibleIndex="0" Caption="Color Flag"
                                                    Width="0">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Left">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn FixedStyle="Left" FieldName="FollowupIncharge" Settings-AllowAutoFilter="True" Caption="FollowUp Incharge"
                                                    VisibleIndex="1" Width="135">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Left">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataDateColumn FixedStyle="Left" FieldName="FollowUpDate" Caption="FollowUp Date" VisibleIndex="2"
                                                    Width="120" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy">
                                                    <Settings AllowAutoFilter="False" SortMode="Custom" />
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Center">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataDateColumn>
                                                <dxwgv:GridViewDataColumn FixedStyle="Left" FieldName="MarketingExecutive" Caption="Sales Executive" Settings-AllowAutoFilter="True" VisibleIndex="3" Width="130">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Left">
                                                    </CellStyle>

                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn FixedStyle="Left" FieldName="Customer" Caption="Customer" VisibleIndex="4"
                                                    Width="300">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Left">
                                                    </CellStyle>

                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn FixedStyle="Left" FieldName="BillReference" VisibleIndex="5" Caption="Quotation No"
                                                    Width="120">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="center">
                                                    </CellStyle>

                                                 <DataItemTemplate>
                                                         <a href='../Sales/TN_Quotation.aspx?ID=<%# Eval("QuotationID")%>   &amp;FA_VFlag=1'  target="_blank"> <%#Eval("BillReference")%>
                                                         </a>
                                                             </DataItemTemplate>
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataDateColumn FixedStyle="Left" FieldName="QDate" VisibleIndex="6" Settings-AllowAutoFilter="False" Caption="Quotation Date"
                                                    Width="130" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Center">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataDateColumn>
                                                <dxwgv:GridViewDataColumn FieldName="Reference" Settings-AllowEllipsisInText="True" VisibleIndex="7" Settings-AllowAutoFilter="True" Caption="Quotation Reference"
                                                    Width="200">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Left">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn FieldName="CustomerIncharge" Settings-AllowEllipsisInText="True" VisibleIndex="8" Settings-AllowAutoFilter="True" Caption="Customer Incharge"
                                                    Width="200">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="left">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn FieldName="TotalAmount" VisibleIndex="9" Settings-AllowAutoFilter="True" Caption="Total Amount"
                                                    Width="150">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Right">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn FieldName="Competition" VisibleIndex="10" Settings-AllowAutoFilter="True" Caption="Competitors"
                                                    Width="100">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Left">
                                                    </CellStyle>

                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn VisibleIndex="11" Caption="Feedback"
                                                    Width="100">
                                                    <Settings SortMode="Custom" />
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Center">
                                                    </CellStyle>
                                                    <DataItemTemplate>

                                                        <dx:ASPxHyperLink ID="LinkFeedBack" runat="server" Text="FeedBack" Target="_parent">
                                                        </dx:ASPxHyperLink>
                                                    </DataItemTemplate>
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn VisibleIndex="12" Caption="Escalate"
                                                    Width="100">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Center">
                                                    </CellStyle>
                                                    <DataItemTemplate>
                                                        <dx:ASPxHyperLink ID="lnkUrl" runat="server" Text="Escalate" Target="_parent">
                                                        </dx:ASPxHyperLink>
                                                    </DataItemTemplate>
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn VisibleIndex="13" Caption="Completion" Settings-AllowAutoFilter="True" Width="100">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Center">
                                                    </CellStyle>
                                                    <DataItemTemplate>
                                                        <dx:ASPxHyperLink ID="lnkCompletion" runat="server" Text="Completion" Target="_parent">
                                                        </dx:ASPxHyperLink>
                                                    </DataItemTemplate>

                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn Caption="View" Width="70" Settings-AllowAutoFilter="False" VisibleIndex="14">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Center">
                                                    </CellStyle>
                                                    <DataItemTemplate>
                                                        <dx:ASPxHyperLink ID="lnkPdf" runat="server" Text="PDF" Target="_blank">
                                                        </dx:ASPxHyperLink>                                                        
                                                    </DataItemTemplate>
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn Caption="Last Feedback Date" FieldName="LastFeedBackDate" Settings-AllowAutoFilter="False" Width="160" VisibleIndex="15">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Center">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn Caption="Last Followup Status" FieldName="LastFollowupStatus" Width="160" VisibleIndex="16">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Left">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn Caption="Last FollowUp Incharge" FieldName="LastFollowupInc" Width="175" VisibleIndex="17">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="left">
                                                    </CellStyle>

                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn FieldName="FollowupRemarks" Settings-AllowEllipsisInText="True" VisibleIndex="18" Caption="Last FollowUp Remarks"
                                                    Width="170">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Left">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn FieldName="CustStatus" VisibleIndex="19" Caption="Last Customer Status"
                                                    Width="165">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Left">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataColumn>
                                                <dxwgv:GridViewDataColumn FieldName="CustomerRemarks" Settings-AllowEllipsisInText="True" VisibleIndex="20" Caption="Last Customer FeedBack"
                                                    Width="180">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Left">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataColumn>

                                                <dxwgv:GridViewDataDateColumn FieldName="OrderExpectedDate" VisibleIndex="21" Settings-AllowAutoFilter="False" Caption="Order Expected Date"
                                                    Width="155" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy">
                                                    <Settings AllowAutoFilter="False" SortMode="Custom" />
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <CellStyle HorizontalAlign="Center">
                                                    </CellStyle>
                                                </dxwgv:GridViewDataDateColumn>
                                            </Columns>
                                            <StylesEditors Style-Font-Bold="true" ReadOnly-Font-Bold="True" Label-Font-Bold="True">
                                            </StylesEditors>
                                            <SettingsEditing Mode="PopupEditForm" PopupEditFormModal="true" PopupEditFormHorizontalAlign="WindowCenter"
                                                PopupEditFormVerticalAlign="TopSides" EditFormColumnCount="7" />
                                            <Styles>
                                                <Header Font-Bold="True" ForeColor="White" Wrap="False">
                                                </Header>
                                                <AlternatingRow Enabled="True">
                                                </AlternatingRow>
                                                <Footer ForeColor="White" HorizontalAlign="Right" Font-Bold="true">
                                                </Footer>
                                            </Styles>

                                            <TotalSummary>
                                                <dxwgv:ASPxSummaryItem DisplayFormat="Grand Total" ShowInColumn="Customer Incharge" FieldName="CustomerIncharge" ShowInGroupFooterColumn="True" SummaryType="Count" />
                                                <dxwgv:ASPxSummaryItem FieldName="TotalAmount" ShowInColumn="Total Amount" SummaryType="Sum" />
                                            </TotalSummary>

                                            <Templates>
                                                <DetailRow>
                                                    <dxwgv:ASPxPageControl ID="PR_Detail" runat="server" EnableCallBacks="false">
                                                        <TabPages>
                                                            <dxwgv:TabPage Text="Item Details" Visible="true">
                                                                <ContentCollection>
                                                                    <dxwgv:ContentControl>
                                                                        <dxwgv:ASPxGridView ID="grdv_ItemDet" runat="server" KeyFieldName="QuotationID"
                                                                            Width="800px" DataSourceID="SqlItem" OnBeforePerformDataSelect="grdv_ItemDet"
                                                                            SettingsBehavior-AllowSort="false" Settings-ShowHeaderFilterButton="false">
                                                                            <SettingsPager Mode="ShowAllRecords">
                                                                            </SettingsPager>
                                                                            <Columns>
                                                                                <dxwgv:GridViewDataColumn Width="80" FieldName="PartNumber" VisibleIndex="0" Caption="Part No">
                                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                                    <CellStyle HorizontalAlign="Left">
                                                                                    </CellStyle>
                                                                                </dxwgv:GridViewDataColumn>
                                                                                <dxwgv:GridViewDataColumn Width="150" FieldName="ItemName" VisibleIndex="1" Caption="Item">
                                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                                    <CellStyle HorizontalAlign="Left">
                                                                                    </CellStyle>
                                                                                </dxwgv:GridViewDataColumn>
                                                                                <dxwgv:GridViewDataColumn Width="180" FieldName="ItemDes" VisibleIndex="2" Caption="Item Description">
                                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                                    <CellStyle HorizontalAlign="Left">
                                                                                    </CellStyle>
                                                                                </dxwgv:GridViewDataColumn>
                                                                                <dxwgv:GridViewDataColumn Width="80" FieldName="UOM" VisibleIndex="3" Caption="UOM">
                                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                                    <CellStyle HorizontalAlign="Left">
                                                                                    </CellStyle>
                                                                                </dxwgv:GridViewDataColumn>
                                                                                <dxwgv:GridViewDataColumn Width="80" FieldName="Tax" VisibleIndex="4" Caption="Tax">
                                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                                    <CellStyle HorizontalAlign="Right">
                                                                                    </CellStyle>
                                                                                </dxwgv:GridViewDataColumn>
                                                                                <dxwgv:GridViewDataColumn Width="80" FieldName="Rate" VisibleIndex="5" Caption="Rate">
                                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                                    <CellStyle HorizontalAlign="Right">
                                                                                    </CellStyle>
                                                                                </dxwgv:GridViewDataColumn>
                                                                                <dxwgv:GridViewDataColumn Width="80" FieldName="Quantity" VisibleIndex="6" Caption="Qty">
                                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                                    <CellStyle HorizontalAlign="Right">
                                                                                    </CellStyle>
                                                                                </dxwgv:GridViewDataColumn>
                                                                                <dxwgv:GridViewDataColumn Width="100" FieldName="Amount" VisibleIndex="7" Caption="Amount">
                                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                                    <CellStyle HorizontalAlign="Right">
                                                                                    </CellStyle>
                                                                                </dxwgv:GridViewDataColumn>
                                                                            </Columns>
                                                                            <SettingsBehavior ColumnResizeMode="Control" />
                                                                            <Styles>
                                                                                <Header BackColor="#3C7FAF" Font-Bold="True" ForeColor="White">
                                                                                </Header>
                                                                                <AlternatingRow BackColor="#B1D6FA">
                                                                                </AlternatingRow>
                                                                            </Styles>
                                                                        </dxwgv:ASPxGridView>
                                                                    </dxwgv:ContentControl>
                                                                </ContentCollection>
                                                            </dxwgv:TabPage>
                                                        </TabPages>
                                                        <TabPages>
                                                            <dxwgv:TabPage Text="Other Details" Visible="true">
                                                                <ContentCollection>
                                                                    <dxwgv:ContentControl>
                                                                        <dxwgv:ASPxGridView ID="grdv_OtherDet" runat="server" KeyFieldName="QuotationID"
                                                                            Width="990Px" DataSourceID="SqlOther" OnBeforePerformDataSelect="grdv_OtherDet"
                                                                            SettingsBehavior-AllowSort="false" Settings-ShowHeaderFilterButton="false">
                                                                            <SettingsPager Mode="ShowAllRecords">
                                                                            </SettingsPager>
                                                                            <Columns>
                                                                                <dxwgv:GridViewDataColumn Width="120" FieldName="CustomerReference" VisibleIndex="0" Caption="Cust Ref">
                                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                                    <CellStyle HorizontalAlign="Left">
                                                                                    </CellStyle>
                                                                                </dxwgv:GridViewDataColumn>

                                                                                <dxwgv:GridViewDataColumn Width="120" FieldName="PaymentTerms" VisibleIndex="1" Caption="Payment Terms">
                                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                                    <CellStyle HorizontalAlign="Left">
                                                                                    </CellStyle>
                                                                                </dxwgv:GridViewDataColumn>

                                                                                <dxwgv:GridViewDataDateColumn Width="150" FieldName="ExpiryDate" Settings-AllowAutoFilter="False" VisibleIndex="2"
                                                                                    Caption="Expiry Date" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy">
                                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                                    <CellStyle HorizontalAlign="Center">
                                                                                    </CellStyle>
                                                                                </dxwgv:GridViewDataDateColumn>
                                                                                <dxwgv:GridViewDataColumn Width="120" FieldName="Validity" VisibleIndex="3" Caption="Validity">
                                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                                    <CellStyle HorizontalAlign="Left">
                                                                                    </CellStyle>
                                                                                </dxwgv:GridViewDataColumn>
                                                                                <dxwgv:GridViewDataColumn Width="120" FieldName="Remarks" VisibleIndex="4" Caption="Remarks">
                                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                                    <CellStyle HorizontalAlign="Left">
                                                                                    </CellStyle>
                                                                                </dxwgv:GridViewDataColumn>
                                                                                <dxwgv:GridViewDataColumn Width="120" FieldName="PreparedBy" VisibleIndex="5" Caption="Prepared By">
                                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                                    <CellStyle HorizontalAlign="Left">
                                                                                    </CellStyle>
                                                                                </dxwgv:GridViewDataColumn>
                                                                                <dxwgv:GridViewDataColumn Width="120" FieldName="DeliveryPeriod" VisibleIndex="6" Caption="Delivery Periods">
                                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                                    <CellStyle HorizontalAlign="Left">
                                                                                    </CellStyle>
                                                                                </dxwgv:GridViewDataColumn>
                                                                                <dxwgv:GridViewDataColumn Width="120" FieldName="DeliveryTerms" VisibleIndex="7" Caption="Delivery Terms">
                                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                                    <CellStyle HorizontalAlign="Left">
                                                                                    </CellStyle>
                                                                                </dxwgv:GridViewDataColumn>
                                                                            </Columns>
                                                                            <SettingsBehavior ColumnResizeMode="Control" />
                                                                            <Styles>
                                                                                <Header BackColor="#3C7FAF" Font-Bold="True" ForeColor="White">
                                                                                </Header>
                                                                                <AlternatingRow BackColor="#B1D6FA">
                                                                                </AlternatingRow>
                                                                            </Styles>
                                                                        </dxwgv:ASPxGridView>
                                                                    </dxwgv:ContentControl>
                                                                </ContentCollection>
                                                            </dxwgv:TabPage>
                                                        </TabPages>
                                                        <TabPages>
                                                            <dxwgv:TabPage Text="Contacts" Visible="true">
                                                                <ContentCollection>
                                                                    <dxwgv:ContentControl>
                                                                        <dxwgv:ASPxGridView ID="grdv_Contacts" runat="server" KeyFieldName="QuotationID"
                                                                            Width="400Px" DataSourceID="SqlContacts" OnBeforePerformDataSelect="grdv_Contacts"
                                                                            SettingsBehavior-AllowSort="false" Settings-ShowHeaderFilterButton="false">
                                                                            <SettingsPager Mode="ShowAllRecords">
                                                                            </SettingsPager>
                                                                            <Columns>
                                                                                <dxwgv:GridViewDataColumn Width="150" FieldName="Contact" VisibleIndex="0"
                                                                                    Caption="Contact">
                                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                                    <CellStyle HorizontalAlign="Left">
                                                                                    </CellStyle>
                                                                                </dxwgv:GridViewDataColumn>
                                                                                <dxwgv:GridViewDataColumn Width="120" FieldName="Mobile" VisibleIndex="1" Caption="Mobile">
                                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                                    <CellStyle HorizontalAlign="Left">
                                                                                    </CellStyle>
                                                                                </dxwgv:GridViewDataColumn>


                                                                                <dxwgv:GridViewDataColumn Width="120" FieldName="Designation" VisibleIndex="2" Caption="Designation">
                                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                                    <CellStyle HorizontalAlign="Left">
                                                                                    </CellStyle>
                                                                                </dxwgv:GridViewDataColumn>

                                                                            </Columns>
                                                                            <SettingsBehavior ColumnResizeMode="Control" />
                                                                            <Styles>
                                                                                <Header BackColor="#3C7FAF" Font-Bold="True" ForeColor="White">
                                                                                </Header>
                                                                                <AlternatingRow BackColor="#B1D6FA">
                                                                                </AlternatingRow>
                                                                            </Styles>
                                                                        </dxwgv:ASPxGridView>
                                                                    </dxwgv:ContentControl>
                                                                </ContentCollection>
                                                            </dxwgv:TabPage>
                                                        </TabPages>
                                                        <TabPages>
                                                            <dxwgv:TabPage Text="FollowUp History" Visible="true">
                                                                <ContentCollection>
                                                                    <dxwgv:ContentControl>
                                                                        <dxwgv:ASPxGridView ID="grdv_QuotationFollowupHistory" runat="server" KeyFieldName="QuotationID"
                                                                            Width="1500Px" DataSourceID="SqlHistory" OnBeforePerformDataSelect="grdv_QuotationFollowupHistory"
                                                                            SettingsBehavior-AllowSort="false" Settings-ShowHeaderFilterButton="false">
                                                                            <SettingsPager Mode="ShowAllRecords">
                                                                            </SettingsPager>
                                                                            <Columns>
                                                                                <dxwgv:GridViewDataColumn Width="130" FieldName="FollowupIncharge" VisibleIndex="0"
                                                                                    Caption="FollowUp Incharge">
                                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                                    <CellStyle HorizontalAlign="Left">
                                                                                    </CellStyle>
                                                                                </dxwgv:GridViewDataColumn>
                                                                                <dxwgv:GridViewDataDateColumn Width="100" FieldName="FollowupDate" Settings-AllowAutoFilter="False" VisibleIndex="1" Caption="FollowUp Date">
                                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                                    <CellStyle HorizontalAlign="Center">
                                                                                    </CellStyle>
                                                                                </dxwgv:GridViewDataDateColumn>
                                                                                <dxwgv:GridViewDataColumn Width="130" FieldName="FollowUpStatus" VisibleIndex="2" Caption="FollowUp Status">
                                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                                    <CellStyle HorizontalAlign="Center">
                                                                                    </CellStyle>
                                                                                </dxwgv:GridViewDataColumn>
                                                                                <dxwgv:GridViewDataColumn Width="110" FieldName="CustomerStatus" VisibleIndex="3"
                                                                                    Caption="Customer Status">
                                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                                    <CellStyle HorizontalAlign="Center">
                                                                                    </CellStyle>
                                                                                </dxwgv:GridViewDataColumn>
                                                                                <dxwgv:GridViewDataColumn Width="120" FieldName="ContactPerson" VisibleIndex="4"
                                                                                    Caption="Contact Person">
                                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                                    <CellStyle HorizontalAlign="Left">
                                                                                    </CellStyle>
                                                                                </dxwgv:GridViewDataColumn>
                                                                                <dxwgv:GridViewDataColumn Width="120" FieldName="ContactPhone" VisibleIndex="5" Caption="Contact Phone">
                                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                                    <CellStyle HorizontalAlign="Left">
                                                                                    </CellStyle>
                                                                                </dxwgv:GridViewDataColumn>
                                                                                <dxwgv:GridViewDataColumn Width="120" FieldName="NextFollow-upOn" VisibleIndex="6"
                                                                                    Caption="Next Follow-UpOn">
                                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                                    <CellStyle HorizontalAlign="Left">
                                                                                    </CellStyle>
                                                                                </dxwgv:GridViewDataColumn>

                                                                                <dxwgv:GridViewDataColumn Width="140" FieldName="CustomerRemarks" Settings-AllowEllipsisInText="True" VisibleIndex="7"
                                                                                    Caption="Customer Feedback">
                                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                                    <CellStyle HorizontalAlign="Left">
                                                                                    </CellStyle>
                                                                                </dxwgv:GridViewDataColumn>

                                                                                <dxwgv:GridViewDataDateColumn Width="150" FieldName="OrderExpectedDate" Settings-AllowAutoFilter="False" VisibleIndex="8"
                                                                                    Caption="Order Expected Date" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy">
                                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                                    <CellStyle HorizontalAlign="Center">
                                                                                    </CellStyle>
                                                                                </dxwgv:GridViewDataDateColumn>
                                                                                <dxwgv:GridViewDataColumn Width="120" FieldName="EscalatedReason" VisibleIndex="9"
                                                                                    Caption="Escalated Reason">
                                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                                    <CellStyle HorizontalAlign="Left">
                                                                                    </CellStyle>
                                                                                </dxwgv:GridViewDataColumn>
                                                                                <dxwgv:GridViewDataDateColumn Width="120" FieldName="EscalatedDate" Settings-AllowAutoFilter="False" VisibleIndex="10"
                                                                                    Caption="Escalated Date" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy">
                                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                                    <CellStyle HorizontalAlign="Center">
                                                                                    </CellStyle>
                                                                                </dxwgv:GridViewDataDateColumn>
                                                                                <dxwgv:GridViewDataColumn Width="120" FieldName="EscalatedTo" VisibleIndex="11" Caption="Escalated To">
                                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                                    <CellStyle HorizontalAlign="Left">
                                                                                    </CellStyle>
                                                                                </dxwgv:GridViewDataColumn>
                                                                            </Columns>
                                                                            <Styles>
                                                                                <Header BackColor="#3C7FAF" Font-Bold="True" ForeColor="White">
                                                                                </Header>
                                                                                <AlternatingRow BackColor="#B1D6FA">
                                                                                </AlternatingRow>
                                                                            </Styles>
                                                                            <SettingsBehavior ColumnResizeMode="Control" />
                                                                        </dxwgv:ASPxGridView>
                                                                    </dxwgv:ContentControl>
                                                                </ContentCollection>
                                                            </dxwgv:TabPage>
                                                        </TabPages>

                                                    </dxwgv:ASPxPageControl>
                                                </DetailRow>
                                            </Templates>
                                        </dxwgv:ASPxGridView>
                                    </asp:Panel>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                </div>
              </div>
            </div><%-- /qsx-page --%>
            </asp:Panel>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnExport" />
        </Triggers>
    </asp:UpdatePanel>
    <dx:ASPxPopupControl ID="ASPxPopupControl1" runat="server" ClientInstanceName="CNPopUpCtrl" HeaderStyle-VerticalAlign="Middle"
        HeaderText="Escalate" CloseAction="CloseButton" Width="800" Height="400px" PopupVerticalAlign="WindowCenter"
        PopupHorizontalAlign="WindowCenter" AllowDragging="true" Modal="true" HeaderStyle-HorizontalAlign="Center">

        <HeaderTemplate>
            <div style="vertical-align: middle;">
                <b>
                    <dx:ASPxLabel ID="lblquote" Text="Escalate" runat="server" Font-Bold="true" Font-Size="Medium">
                    </dx:ASPxLabel>
                    <div style="float: right">
                        <dx:ASPxImage ID="img" runat="server" ImageUrl="~/Images/close_button.gif" Cursor="pointer">
                            <ClientSideEvents Click="function(s, e){fnHidepopupEscalate();}" />
                        </dx:ASPxImage>
                    </div>
                </b>
            </div>
        </HeaderTemplate>
        <ContentCollection>
            <dx:PopupControlContentControl ID="PopupControlContentControl1" runat="server">
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
    <dx:ASPxPopupControl ID="ASPxPopupControl2" runat="server" ClientInstanceName="CNPOPCtrlFeedBack"
        CloseAction="CloseButton"  PopupVerticalAlign="WindowCenter" HeaderStyle-HorizontalAlign="Center"
        PopupHorizontalAlign="WindowCenter" AllowDragging="true" Modal="true">
        <HeaderTemplate>
            <div style="vertical-align: middle;">
                <b>
                    <dx:ASPxLabel ID="lblquote" Text="FeedBack" Font-Size="Medium" runat="server" Font-Bold="true">
                    </dx:ASPxLabel>
                    <div style="float: right">
                        <dx:ASPxImage ID="img" runat="server" ImageUrl="~/Images/close_button.gif" Cursor="pointer">
                            <ClientSideEvents Click="function(s, e){fnHidepopup(s,e);}" />
                        </dx:ASPxImage>
                    </div>
                </b>
            </div>
        </HeaderTemplate>
        <ContentCollection>
            <dx:PopupControlContentControl ID="PopupControlContentControl2" runat="server">
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>

    <dx:ASPxPopupControl ID="ASPxPopupControl3" runat="server" ClientInstanceName="CNPOPCtrlComp"
        CloseAction="CloseButton" Width="950px" Height="400px" PopupVerticalAlign="WindowCenter" HeaderStyle-HorizontalAlign="Center"
        PopupHorizontalAlign="WindowCenter" AllowDragging="true" Modal="true">
        <HeaderTemplate>
            <div style="vertical-align: middle;">
                <b>
                    <dx:ASPxLabel ID="lblquote" Text="Completion" Font-Size="Medium" runat="server" Font-Bold="true">
                    </dx:ASPxLabel>
                    <div style="float: right">
                        <dx:ASPxImage ID="img" runat="server" ImageUrl="~/Images/close_button.gif" Cursor="pointer">
                            <ClientSideEvents Click="function(s, e){fnHidepopupcomp(s,e);}" />
                        </dx:ASPxImage>
                    </div>
                </b>
            </div>
        </HeaderTemplate>
        <ContentCollection>
            <dx:PopupControlContentControl ID="PopupControlContentControl3" runat="server">
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>




    <%--   <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$appSettings:ConnectionInfo %>"
        ProviderName="System.Data.OleDb" SelectCommand="USP_00074_S_QuotationFollowUpHistory"
        SelectCommandType="storedProcedure" DataSourceMode="dataset">
        <SelectParameters>
             <asp:Parameter Name="FollowUpDateFrom" DbType="DateTime" />
            <asp:Parameter Name="FollowUpDateTo" DbType="DateTime" />
        </SelectParameters>
    </asp:SqlDataSource>--%>
    <asp:SqlDataSource ID="SqlContacts" runat="server" ConnectionString="<%$appSettings:ConnectionInfo %>"
        ProviderName="System.Data.OleDb" SelectCommand="USP_00079_S_QuotationFollowupContactDetails"
        SelectCommandType="StoredProcedure" DataSourceMode="DataSet">
        <SelectParameters>
            <asp:Parameter Name="QuotationID" DbType="Int32" />

        </SelectParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlHistory" runat="server"
        ConnectionString="<%$appSettings:ConnectionInfo %>" ProviderName="System.Data.OleDb"
        SelectCommand="USP_00080_S_QuotationFollowUpandEscalateHistory" SelectCommandType="StoredProcedure"
        DataSourceMode="DataSet">
        <SelectParameters>
            <asp:Parameter Name="QuotationID" DbType="Int64" />

        </SelectParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlItem" runat="server"
        ConnectionString="<%$appSettings:ConnectionInfo %>" ProviderName="System.Data.OleDb"
        SelectCommand="USP_00082_S_txQuotationsItemDetails" SelectCommandType="StoredProcedure"
        DataSourceMode="DataSet">
        <SelectParameters>
            <asp:Parameter Name="QuotationID" DbType="Int64" />

        </SelectParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SqlOther" runat="server"
        ConnectionString="<%$appSettings:ConnectionInfo %>" ProviderName="System.Data.OleDb"
        SelectCommand="USP_00083_S_txQuotationsOtherDetails" SelectCommandType="StoredProcedure"
        DataSourceMode="DataSet">
        <SelectParameters>
            <asp:Parameter Name="QuotationID" DbType="Int64" />

        </SelectParameters>
    </asp:SqlDataSource>

    <dxwgv:ASPxGridViewExporter ID="GridExport" MaxColumnWidth="200" TopMargin="19" LeftMargin="19"
        RightMargin="19" BottomMargin="19" runat="server">
        <PageHeader>
            <Font Size="Smaller"></Font>
        </PageHeader>
        <PageFooter>
            <Font Size="Smaller"></Font>
        </PageFooter>
    </dxwgv:ASPxGridViewExporter>


</asp:Content>

