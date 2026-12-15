<%@ Page Title="" Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="RP_CollectionFollowup.aspx.vb" Inherits="FA_Reports_RP_CollectionFollowup" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxtc" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxw" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <script src="../js/RP_CollectionFollowUp.js?v=1.4" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>

    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>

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
        }

        function OnMoreInfoClickFeed(FeedBackUrl) {
            CNPOPCtrlFeedBack.SetContentUrl(FeedBackUrl);
            CNPOPCtrlFeedBack.Show();
        }
        function fnHidepopup() {

            CNPOPCtrlFeedBack.Hide();
        }

        function OnGrigColumnResizing(s, e) {
            if (e.column.fieldName == 'ColorFlag')
                e.cancel = true;
        }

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

    <!-- Redesign: qsx header, Filter card and a Result card holding the DevExpress grid with the
         shared qfu-grid skin (same as Sales Delivery Return Register); Export at the card's top right.
         Original markup: RP_CollectionFollowup.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* report-redesign.css hides a filter card that has no PnlDateFilter panel; keep it visible. */
        .qtn-app .qsx-filtercard { display: block !important; }
        .qtn-app .cfu-grid.qrg-fgrid { grid-template-columns: max-content 120px max-content 120px max-content 150px; }
        .qtn-app .cfu-grid .qs-label { padding-left: 0; text-align: right; white-space: nowrap; }
        .qtn-app .cfu-grid input.txtbox { width: 100% !important; height: 26px; box-sizing: border-box; }
        /* Search button: the shared primary style matches IDs ending "btnSearch"; this one is btn_Search. */
        .qtn-app .qrg-actions input[id$="btn_Search"] {
            height: 26px; min-width: 64px; width: auto !important; padding: 0 14px;
            font-weight: 600; color: #fff !important; border: none !important; border-radius: var(--qs-r-sm, 6px);
            background: var(--qs-grad-primary, #2563eb) !important; cursor: pointer;
        }
        /* Result card: Export tools on the right of the card heading. */
        .qtn-app .cfu-rescard .qs-section-hd { display: flex; align-items: center; }
        .qtn-app .cfu-export { margin-left: auto; display: flex; align-items: center; gap: 8px; font-weight: 600; text-transform: none; letter-spacing: 0; }
        .qtn-app .cfu-export span { color: #fff; width: auto !important; }
        .qtn-app .cfu-export select { height: 24px; width: auto !important; min-width: 90px; border-radius: 4px; border: 1px solid #c9d7e5; color: #1d3b5a; }
        .qtn-app .cfu-export input.btn { height: 24px; padding: 0 14px; width: auto !important; border-radius: 6px;
            background: #fff !important; color: #2563eb !important; border: 1.5px solid #bfd3f6 !important; font-weight: 600; cursor: pointer; }
        .qtn-app .cfu-rescard [id$="Panel1"] { width: 100%; }

        /* ===== Detail-row tabs (Collection Plan / Followup History / Contacts): same as Quotation Followup.
           Inactive tabs light blue with steel-blue text, active tab grid-header blue with white text.
           Covers both DevExpress renders (lightweight li.dxtc-* and classic td.dxtc*). */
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
    </style>

    <div id="qsxFitRoot">
    <div class="qsx-page qtn-app">
        <div class="qsx-header">
            <div class="qsx-header__left">
                <div class="qsx-header__icon">&#128176;</div>
                <div>
                    <div class="qs-title">Collection Followup In Hand Report</div>
                    <div class="qs-subtitle">Finance / Reports</div>
                </div>
            </div>
        </div>

        <div class="qrg-err">
            <dx:ASPxLabel ID="lblStrErr" runat="server" Style="color: Red;" CssClass="lbl" Font-Size="Medium">
            </dx:ASPxLabel>
        </div>

        <!--Filter-->
        <div class="qs-card qs-gap qsx-filtercard">
            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filter</div>
            <div class="qs-card__body">
                <div class="qrg-fgrid cfu-grid">
                    <asp:Label ID="lblAgerangeFrom" runat="server" Text="Age Range From" CssClass="qs-label"></asp:Label>
                    <div>
                        <asp:TextBox runat="server" ID="txtAgeRangeFrom" onkeypress="return PrecessKeyNumeric(this,event)" CssClass="txtbox" TabIndex="1"></asp:TextBox>
                    </div>
                    <asp:Label ID="lblAgerangeTo" runat="server" Text="To" CssClass="qs-label"></asp:Label>
                    <div>
                        <asp:TextBox runat="server" ID="txtAgeRangeTo" onkeypress="return PrecessKeyNumeric(this,event)" CssClass="txtbox" TabIndex="2"></asp:TextBox>
                    </div>
                    <asp:Label ID="lblApprovalStatus" runat="server" Text="Approved Status" CssClass="qs-label"></asp:Label>
                    <div>
                        <asp:DropDownList ID="cboApprovalStatus" runat="server" CssClass="txtbox" TabIndex="3">
                            <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                            <asp:ListItem Text="Approved" Value="1"></asp:ListItem>
                            <asp:ListItem Text="Not Approved" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="qrg-actions">
                    <asp:Button runat="server" ID="btn_Search" CssClass="btn" Text="Search" OnClientClick="return fnValidate();" TabIndex="4"></asp:Button>
                    <asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear" OnClientClick="return fnctrlclear();" TabIndex="5"></asp:Button>
                </div>
            </div>
        </div>

        <!--Result-->
        <div class="qs-card qs-gap cfu-rescard">
            <div class="qs-section-hd">
                <div class="qs-section-hd__dot"></div>Collection Followup
                <div class="cfu-export">
                    <asp:Label ID="lblExport" runat="server" Text="Export Mode"></asp:Label>
                    <asp:DropDownList ID="ddlMode" runat="server" CssClass="txtbox">
                        <asp:ListItem Value="0">Master</asp:ListItem>
                        <asp:ListItem Value="1">Master &amp; Detail</asp:ListItem>
                    </asp:DropDownList>
                    <asp:Label ID="lblExportType" runat="server" Text="Export Type"></asp:Label>
                    <asp:DropDownList ID="ddlType" runat="server" CssClass="txtbox">
                        <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                        <asp:ListItem Value="0">Pdf</asp:ListItem>
                        <asp:ListItem Value="1">Xls</asp:ListItem>
                    </asp:DropDownList>
                    <asp:Button ID="btnExport" runat="server" Text="Export" CssClass="btn" OnClientClick="return fnexporttype()" />
                </div>
            </div>
            <div class="qs-card__body">
                <div class="qrg-gridtools">
                    <dxe:ASPxButton ID="buttonToggleCustomWindow" runat="server" ClientInstanceName="btnToggleCustomWindow"
                        Text="Show Customization Window" AutoPostBack="false">
                        <ClientSideEvents Click="function(s,e) {OnBtnToggleCustomWindowClick(s,e);}" />
                    </dxe:ASPxButton>
                </div>
                <asp:Panel ID="Panel1" runat="server" ScrollBars="Horizontal">
                    <dxwgv:ASPxGridView ID="grdv_CollectionFollowUp" runat="server" KeyFieldName="SaleID" DataSourceID="SQL_CollectionFollowUp"
                        Width="2650px" ClientInstanceName="grdv_CollectionFollowUp" CssClass="qfu-grid" Settings-ShowHeaderFilterButton="true">
                        <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True"
                            ShowGroupPanel="true" />
                        <SettingsResizing ColumnResizeMode="Control" />
                        <SettingsPager AllButton-Visible="true" Mode="ShowPager">
                        </SettingsPager>
                        <ClientSideEvents ColumnResizing="OnGrigColumnResizing" />
                        <ClientSideEvents CustomizationWindowCloseUp="function(s,e) {OnCustomizationWindowCloseUp(s,e);}" />
                        <settingscustomizationwindow enabled="true" />
                        <SettingsDetail AllowOnlyOneMasterRowExpanded="true" ExportMode="All" ShowDetailRow="true" />
                        <Columns>
                            <dxwgv:GridViewDataColumn FieldName="ColorFlag" VisibleIndex="0" Caption="Color Flag"
                                Width="0">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Left">
                                </CellStyle>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataColumn Caption="S.No" FieldName="S.No" Width="55" VisibleIndex="1" Settings-AllowAutoFilter="false">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Center">
                                </CellStyle>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataColumn FieldName="FollowupIncharge" Caption="Followup Incharge"
                                VisibleIndex="2" Width="145">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Left">
                                </CellStyle>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataDateColumn FieldName="FollowupDate" Caption="Followup Date" VisibleIndex="3"
                                Width="120" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy">
                                <Settings AllowAutoFilter="False" SortMode="Custom" />
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Center">
                                </CellStyle>
                            </dxwgv:GridViewDataDateColumn>
                            <dxwgv:GridViewDataColumn FieldName="Ledger" Caption="Ledger" VisibleIndex="4" Width="400">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Left">
                                </CellStyle>
                                <DataItemTemplate>
                                    <a href='../FA_Reports/Rp_ReferenceWiseOutstanding.aspx?FA_LedgerID=<%# Eval("FA_LedgerID")%>&FA_LedgerName=<%# Eval("Ledger")%>&FA_VFlag=1' target="bor_blank">
                                        <%#Eval("Ledger")%>
                                    </a>
                                </DataItemTemplate>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataColumn FieldName="BillReference" Caption="Bill Reference" VisibleIndex="5"
                                Width="110">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Left">
                                </CellStyle>
                                <DataItemTemplate>
                                    <a href='../Sales/TN_InvoiceV1.aspx?id=<%# Eval("SaleID")%> &FA_VFlag=1' target="bor_blank">
                                        <%#Eval("BillReference")%>
                                    </a>
                                </DataItemTemplate>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataColumn FieldName="AgeDays" VisibleIndex="6" Caption="Age in Days"
                                Width="100">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Center">
                                </CellStyle>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataColumn FieldName="BillAmount" VisibleIndex="7" Caption="Bill Amount"
                                Width="120">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataColumn FieldName="CollectedAmount" VisibleIndex="8" Caption="Collected Amount"
                                Width="135">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataColumn FieldName="BillBalance" VisibleIndex="9" Caption="Bill Balance"
                                Width="120">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataColumn FieldName="UnAjAmount" VisibleIndex="10" Caption="UnAdjusted"
                                Width="120">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                                <DataItemTemplate>
                                    <a href='../FA/TN_TransactionReconciliation.aspx?FA_LedgerID=<%# Eval("FA_LedgerID")%>&FA_LedgerName=<%# Eval("Ledger")%>&FA_VFlag=1' target="bor_blank">
                                        <%#Eval("UnAjAmount")%>
                                    </a>
                                </DataItemTemplate>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataDateColumn FieldName="BillDueDate" VisibleIndex="11" Caption="Bill Due Date"
                                Width="120" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy">
                                <Settings AllowAutoFilter="False" SortMode="Custom" />
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Center">
                                </CellStyle>
                            </dxwgv:GridViewDataDateColumn>
                            <dxwgv:GridViewDataColumn FieldName="BalanceDueDays" VisibleIndex="12" Caption="Over Due Days"
                                Width="115">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Center">
                                </CellStyle>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataColumn VisibleIndex="13" Caption="View Ledger" Width="100">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Center">
                                </CellStyle>
                                <DataItemTemplate>
                                    <a href='../FA_Reports/RP_FinYearWiseBooksAndLedgers.aspx?pathflag=2&FA_LedgerID=<%# Eval("FA_LedgerID") %>&LedgerName=<%# Eval("Ledger") %>&CollMgmt=1&AOpathflag=3'
                                        target="bor_blank">Ledger Report</a>
                                </DataItemTemplate>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataColumn Caption="Feedback" Width="70" VisibleIndex="14">
                                <DataItemTemplate>
                                    <dx:ASPxHyperLink ID="LinkFeedBack" runat="server" Text="Feedback" Target="_parent">
                                    </dx:ASPxHyperLink>
                                </DataItemTemplate>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataColumn Caption="Escalate" Width="70" VisibleIndex="15">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Center">
                                </CellStyle>
                                <DataItemTemplate>
                                    <dx:ASPxHyperLink ID="lnkUrl" runat="server" Text="Escalate" Target="_parent">
                                    </dx:ASPxHyperLink>
                                </DataItemTemplate>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataColumn Caption="Replan" Width="65" VisibleIndex="16">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Center">
                                </CellStyle>
                                <DataItemTemplate>
                                    <a href='../Sales/TN_InvoiceV1.aspx?id=<%# Eval("SaleID")%> &invflag=1' target="bor_blank">Replan</a>
                                </DataItemTemplate>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataDateColumn FieldName="LastFeedbackDate" VisibleIndex="17" Caption="Last Feedback Date"
                                Width="145" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy">
                                <Settings AllowAutoFilter="False" SortMode="Custom" />
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Center">
                                </CellStyle>
                            </dxwgv:GridViewDataDateColumn>
                            <dxwgv:GridViewDataColumn FieldName="LastFeebackStatus" VisibleIndex="18" Caption="Last Feedback Status"
                                Width="165">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Left">
                                </CellStyle>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataColumn FieldName="LastFollowupIncharge" VisibleIndex="19" Caption="Last Followup Incharge"
                                Width="165">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Left">
                                </CellStyle>
                            </dxwgv:GridViewDataColumn>
                            <dxwgv:GridViewDataColumn FieldName="LastFollowupRemarks" VisibleIndex="20" Caption="Last Followup Remarks"
                                Width="170">
                                <HeaderStyle HorizontalAlign="Center" />
                                <CellStyle HorizontalAlign="Left">
                                </CellStyle>
                            </dxwgv:GridViewDataColumn>

                        </Columns>
                        <StylesEditors Style-Font-Bold="true" ReadOnly-Font-Bold="True" Label-Font-Bold="True">
                        </StylesEditors>
                        <SettingsEditing Mode="PopupEditForm" PopupEditFormModal="true" PopupEditFormHorizontalAlign="WindowCenter"
                            PopupEditFormVerticalAlign="TopSides" EditFormColumnCount="7" />
                        <Styles>
                            <Header Font-Bold="True">
                            </Header>
                            <AlternatingRow>
                            </AlternatingRow>
                            <Footer HorizontalAlign="Right">
                            </Footer>
                        </Styles>
                        <Templates>
                            <DetailRow>
                                <dxwgv:ASPxPageControl ID="PR_Detail" runat="server" EnableCallBacks="false">
                                    <TabPages>
                                        <dxwgv:TabPage Text="Collection Plan" Visible="true">
                                            <ContentCollection>
                                                <dxwgv:ContentControl>
                                                    <dxwgv:ASPxGridView ID="grdv_CollectionPlan" runat="server" KeyFieldName="SaleID"
                                                        Width="600Px" CssClass="qfu-grid" DataSourceID="SQL_grdv_CollectionFollowUpCollectionPlan" OnBeforePerformDataSelect="grdv_CollectionFollowUpCollectionPlan"
                                                        SettingsBehavior-AllowSort="false" Settings-ShowHeaderFilterButton="false">
                                                        <SettingsPager Mode="ShowAllRecords">
                                                        </SettingsPager>
                                                        <Columns>
                                                            <dxwgv:GridViewDataColumn Width="150" FieldName="CollectionPlan" VisibleIndex="0"
                                                                Caption="Collection Plan">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Width="120" FieldName="Type" VisibleIndex="1" Caption="Type">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataDateColumn Width="90" FieldName="DueDate" VisibleIndex="2" Caption="Due Date"
                                                                PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy" Settings-AllowAutoFilter="False"
                                                                Settings-AllowHeaderFilter="False">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataDateColumn>
                                                            <dxwgv:GridViewDataColumn Width="90" FieldName="Percent" VisibleIndex="3" Caption="Percent">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Width="120" FieldName="Amount" VisibleIndex="4" Caption="Amount">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Right">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Width="120" FieldName="CumulativeAmount" VisibleIndex="5"
                                                                Caption="Cumulative Amount">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Right">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                        </Columns>
                                                        <SettingsBehavior ColumnResizeMode="Control" />
                                                        <Styles>
                                                            <Header Font-Bold="True">
                                                            </Header>
                                                            <AlternatingRow>
                                                            </AlternatingRow>
                                                        </Styles>
                                                    </dxwgv:ASPxGridView>
                                                </dxwgv:ContentControl>
                                            </ContentCollection>
                                        </dxwgv:TabPage>
                                    </TabPages>
                                    <TabPages>
                                        <dxwgv:TabPage Text="Followup History" Visible="true">
                                            <ContentCollection>
                                                <dxwgv:ContentControl>
                                                    <dxwgv:ASPxGridView ID="grdv_CollectionPlanFollowupHistory" runat="server" KeyFieldName="SaleID"
                                                        Width="600Px" CssClass="qfu-grid" DataSourceID="SQL_grdv_CollectionPlanFollowupHistory" OnBeforePerformDataSelect="grdv_CollectionPlanFollowupHistory"
                                                        SettingsBehavior-AllowSort="false" Settings-ShowHeaderFilterButton="false">
                                                        <SettingsPager Mode="ShowAllRecords">
                                                        </SettingsPager>
                                                        <Columns>
                                                            <dxwgv:GridViewDataColumn Width="120" FieldName="FollowupIncharge" VisibleIndex="0"
                                                                Caption="Followup Incharge">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Width="100" FieldName="FollowupDate" VisibleIndex="1" Caption="Followup Date">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Width="90" FieldName="Status" VisibleIndex="2" Caption="Status">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Width="110" FieldName="NextFollow-upOn" VisibleIndex="3"
                                                                Caption="Next Followup On">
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
                                                            <dxwgv:GridViewDataColumn Width="120" FieldName="FollowupRemarks" VisibleIndex="6"
                                                                Caption="Followup Remarks">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Width="120" FieldName="EscalatedDate" VisibleIndex="7"
                                                                Caption="Escalated Date">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Width="120" FieldName="EscalatedReason" VisibleIndex="8"
                                                                Caption="Escalated Reason">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Width="120" FieldName="EscalatedTo" VisibleIndex="9" Caption="Escalated To">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                        </Columns>
                                                        <Styles>
                                                            <Header Font-Bold="True">
                                                            </Header>
                                                            <AlternatingRow>
                                                            </AlternatingRow>
                                                        </Styles>
                                                        <SettingsBehavior ColumnResizeMode="Control" />
                                                    </dxwgv:ASPxGridView>
                                                </dxwgv:ContentControl>
                                            </ContentCollection>
                                        </dxwgv:TabPage>
                                    </TabPages>
                                    <TabPages>
                                        <dxwgv:TabPage Text="Contacts" Visible="true">
                                            <ContentCollection>
                                                <dxwgv:ContentControl>
                                                    <dxwgv:ASPxGridView ID="grdv_CollectionFollowUpContacts" runat="server" KeyFieldName="SaleID"
                                                        Width="600Px" CssClass="qfu-grid" DataSourceID="SQL_grdv_CollectionFollowUpContacts" OnBeforePerformDataSelect="grdv_CollectionFollowUpContacts"
                                                        SettingsBehavior-AllowSort="false" Settings-ShowHeaderFilterButton="false">
                                                        <SettingsPager Mode="ShowAllRecords">
                                                        </SettingsPager>
                                                        <Columns>
                                                            <dxwgv:GridViewDataColumn Width="150px" FieldName="Contact" VisibleIndex="0" Caption="Contact">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Width="175px" FieldName="Mobile" VisibleIndex="1" Caption="Mobile">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Width="300px" FieldName="Designation" VisibleIndex="2"
                                                                Caption="Designation">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                        </Columns>
                                                        <SettingsBehavior ColumnResizeMode="Control" />
                                                        <Styles>
                                                            <Header Font-Bold="True">
                                                            </Header>
                                                            <AlternatingRow>
                                                            </AlternatingRow>
                                                        </Styles>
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
            </div>
        </div>
    </div>
    </div>
    <dx:ASPxPopupControl ID="PopupCtrl" runat="server" ClientInstanceName="CNPopUpCtrl" HeaderStyle-VerticalAlign="Middle"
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
            <dx:PopupControlContentControl ID="PopUpWQWDtls" runat="server">
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
    <dx:ASPxPopupControl ID="POPCtrlFeedBack" runat="server" ClientInstanceName="CNPOPCtrlFeedBack"
        CloseAction="CloseButton" Width="950px" Height="400px" PopupVerticalAlign="WindowCenter" HeaderStyle-HorizontalAlign="Center"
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
            <dx:PopupControlContentControl ID="POPCtrlFeedBackDtls" runat="server">
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
    <asp:SqlDataSource ID="SQL_CollectionFollowUp" runat="server" ConnectionString="<%$appSettings:ConnectionInfo %>"
        ProviderName="System.Data.OleDb" SelectCommand="RP_10068_S_CollectionFollowUp"
        SelectCommandType="storedProcedure" DataSourceMode="dataset">
        <SelectParameters>
            <asp:Parameter Name="InchargeID" DbType="int32" />
            <asp:Parameter Name="BranchID" DbType="int64" />
            <asp:Parameter Name="AgeRangeFrom" DbType="int32" />
            <asp:Parameter Name="AgeRangeTo" DbType="int32" />
            <asp:Parameter Name="ApprovedStatus" DbType="int32" />
        </SelectParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SQL_grdv_CollectionFollowUpContacts" runat="server" ConnectionString="<%$appSettings:ConnectionInfo %>"
        ProviderName="System.Data.OleDb" SelectCommand="RP_10069_S_CollectionFollowUpContacts"
        SelectCommandType="StoredProcedure" DataSourceMode="DataSet">
        <SelectParameters>
            <asp:Parameter Name="SaleID" DbType="int64" />

        </SelectParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SQL_grdv_CollectionFollowUpCollectionPlan" runat="server"
        ConnectionString="<%$appSettings:ConnectionInfo %>" ProviderName="System.Data.OleDb"
        SelectCommand="RP_10069_S_FollowUpCollectionPlan" SelectCommandType="StoredProcedure"
        DataSourceMode="DataSet">
        <SelectParameters>
            <asp:Parameter Name="SaleID" DbType="int64" />
        </SelectParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="SQL_grdv_CollectionPlanFollowupHistory" runat="server" ConnectionString="<%$appSettings:ConnectionInfo %>"
        ProviderName="System.Data.OleDb" SelectCommand="RP_10070_S_FollowUpHistory" SelectCommandType="StoredProcedure"
        DataSourceMode="DataSet">
        <SelectParameters>
            <asp:Parameter Name="SaleID" DbType="int64" />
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