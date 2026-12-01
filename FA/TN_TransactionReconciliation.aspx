<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="TN_TransactionReconciliation.aspx.vb" Inherits="FA_TN_TransactionReconciliation"
    Title="Transaction Reconciliation" %>

<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='javascript' src="../js/TransactionReconciliation.js?V=1.7" type="text/javascript"></script>

    <script language='javascript' src="../js/UsrCtrl.js" type="text/javascript"></script>

    <!-- Redesign (matches TN_BankReconciliation.aspx). Global redesign CSS is
         css/psi-redesign.css, loaded by the master because this page is listed in
         App_Code/PSIRedesign.vb. Original markup: TN_TransactionReconciliation.aspx.bak_predesign -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <style type="text/css">
        /* Neutralize the legacy frame of the main layout table. */
        .qtn-app table.qsx-maintable {
            table-layout: fixed;
            width: 100% !important;
            background: transparent !important;
            border: none !important;
            box-shadow: none !important;
            -webkit-backdrop-filter: none !important;
            backdrop-filter: none !important;
        }

        /* Filter strip: Type, Ledger and Against on one line, as on the original
           form; wraps on narrow screens. */
        .qtn-app .qsx-filterbar {
            display: flex;
            flex-wrap: wrap;
            align-items: center;
            justify-content: center;
            gap: 10px 28px;
            padding: 6px 0;
        }

            .qtn-app .qsx-filterbar .qsx-filter {
                display: inline-flex;
                align-items: center;
                gap: 8px;
            }

            .qtn-app .qsx-filterbar select.txtbox {
                height: 28px;
            }

        /* Action buttons (pnlBtns, shown by the script once a ledger is picked):
           the script sets display:table-cell, which would shrink it in the header. */
        .qtn-app .qsx-header [id$="pnlBtns"] { width: auto !important; }
        .qtn-app .qsx-header [id$="pnlBtns"]:not([style*="none"]) { display: block !important; }
        .qtn-app .qsx-header [id$="pnlBtns"] table { width: auto !important; }

        /* Bills card: hidden until the script shows pnlBills (table-cell → block). */
        .qtn-app .qsx-billscard:not(:has([id$="pnlBills"]:not([style*="none"]))) { display: none; }
        .qtn-app [id$="pnlBills"]:not([style*="none"]) { display: block !important; width: 100% !important; }

        /* Pending Bills and Unadjusted Amount side by side, wrapping when narrow. */
        .qtn-app .qsx-billsgrid {
            display: flex;
            flex-wrap: wrap;
            justify-content: center;
            align-items: flex-start;
            gap: 16px;
        }

            .qtn-app .qsx-billsgrid > .qs-card {
                margin: 0;
                flex: 0 1 auto;
                max-width: 100%;
            }

            .qtn-app .qsx-billsgrid .qs-card__body {
                padding: 10px 12px;
                overflow-x: auto;
            }

        /* ── Grid colour theme → match the redesign (same as Bank Reconciliation;
           replaces the PlasticBlue look and the inline header / alternate-row
           colours set on these two grids). DevExpress adds a theme suffix to its
           classes, hence [class*=…]. ── */
        .qtn-app .qsx-billsgrid [id$="gvwPendingBills"],
        .qtn-app .qsx-billsgrid [id$="gvwUnAdjustmentAmount"] {
            border: 1px solid rgba(37, 99, 235, .18) !important;
            border-radius: 10px !important;
            overflow: hidden;
            background: #ffffff !important;
            font-family: var(--qs-font) !important;
        }

            .qtn-app .qsx-billsgrid [id$="gvwPendingBills"] td,
            .qtn-app .qsx-billsgrid [id$="gvwUnAdjustmentAmount"] td {
                border-color: rgba(37, 99, 235, .12) !important;
                white-space: nowrap;
            }

            /* Column header row: solid blue, white captions */
            .qtn-app .qsx-billsgrid [id$="gvwPendingBills"] [class*="dxgvHeader"],
            .qtn-app .qsx-billsgrid [id$="gvwUnAdjustmentAmount"] [class*="dxgvHeader"] {
                background: #2563eb !important;
                background-image: none !important;
                color: #ffffff !important;
                border-color: rgba(255, 255, 255, .25) !important;
                font-weight: 600 !important;
            }

                .qtn-app .qsx-billsgrid [id$="gvwPendingBills"] [class*="dxgvHeader"] td,
                .qtn-app .qsx-billsgrid [id$="gvwPendingBills"] [class*="dxgvHeader"] a,
                .qtn-app .qsx-billsgrid [id$="gvwUnAdjustmentAmount"] [class*="dxgvHeader"] td,
                .qtn-app .qsx-billsgrid [id$="gvwUnAdjustmentAmount"] [class*="dxgvHeader"] a {
                    color: #ffffff !important;
                    border-color: transparent !important;
                }

            /* Data rows: white; alternate rows a faint tint */
            .qtn-app .qsx-billsgrid [id$="gvwPendingBills"] [class*="dxgvDataRow"],
            .qtn-app .qsx-billsgrid [id$="gvwPendingBills"] [class*="dxgvDataRow"] td,
            .qtn-app .qsx-billsgrid [id$="gvwPendingBills"] [class*="dxgvEmptyDataRow"],
            .qtn-app .qsx-billsgrid [id$="gvwUnAdjustmentAmount"] [class*="dxgvDataRow"],
            .qtn-app .qsx-billsgrid [id$="gvwUnAdjustmentAmount"] [class*="dxgvDataRow"] td,
            .qtn-app .qsx-billsgrid [id$="gvwUnAdjustmentAmount"] [class*="dxgvEmptyDataRow"] {
                background: #ffffff !important;
                background-image: none !important;
                color: var(--qs-text) !important;
            }

            .qtn-app .qsx-billsgrid [id$="gvwPendingBills"] [class*="dxgvDataRowAlt"],
            .qtn-app .qsx-billsgrid [id$="gvwPendingBills"] [class*="dxgvDataRowAlt"] td,
            .qtn-app .qsx-billsgrid [id$="gvwUnAdjustmentAmount"] [class*="dxgvDataRowAlt"],
            .qtn-app .qsx-billsgrid [id$="gvwUnAdjustmentAmount"] [class*="dxgvDataRowAlt"] td {
                background: #f8fafc !important;
            }

            .qtn-app .qsx-billsgrid [id$="gvwPendingBills"] [class*="dxgvDataRowHover"],
            .qtn-app .qsx-billsgrid [id$="gvwPendingBills"] [class*="dxgvDataRowHover"] td,
            .qtn-app .qsx-billsgrid [id$="gvwUnAdjustmentAmount"] [class*="dxgvDataRowHover"],
            .qtn-app .qsx-billsgrid [id$="gvwUnAdjustmentAmount"] [class*="dxgvDataRowHover"] td {
                background: #eff6ff !important;
            }

            /* Ticked (selected) / focused rows: light blue, dark-blue text and links */
            .qtn-app .qsx-billsgrid [id$="gvwPendingBills"] [class*="dxgvSelectedRow"],
            .qtn-app .qsx-billsgrid [id$="gvwPendingBills"] [class*="dxgvSelectedRow"] td,
            .qtn-app .qsx-billsgrid [id$="gvwPendingBills"] [class*="dxgvFocusedRow"],
            .qtn-app .qsx-billsgrid [id$="gvwPendingBills"] [class*="dxgvFocusedRow"] td,
            .qtn-app .qsx-billsgrid [id$="gvwUnAdjustmentAmount"] [class*="dxgvSelectedRow"],
            .qtn-app .qsx-billsgrid [id$="gvwUnAdjustmentAmount"] [class*="dxgvSelectedRow"] td,
            .qtn-app .qsx-billsgrid [id$="gvwUnAdjustmentAmount"] [class*="dxgvFocusedRow"],
            .qtn-app .qsx-billsgrid [id$="gvwUnAdjustmentAmount"] [class*="dxgvFocusedRow"] td {
                background: #dbeafe !important;
                background-image: none !important;
                color: #1e3a8a !important;
            }

                .qtn-app .qsx-billsgrid [class*="dxgvSelectedRow"] a,
                .qtn-app .qsx-billsgrid [class*="dxgvFocusedRow"] a {
                    color: #1e3a8a !important;
                }

            /* Footer strip: solid blue like the header (as on Bank Reconciliation) */
            .qtn-app .qsx-billsgrid [id$="gvwPendingBills"] [class*="dxgvFooter"],
            .qtn-app .qsx-billsgrid [id$="gvwPendingBills"] [class*="dxgvFooter"] td,
            .qtn-app .qsx-billsgrid [id$="gvwUnAdjustmentAmount"] [class*="dxgvFooter"],
            .qtn-app .qsx-billsgrid [id$="gvwUnAdjustmentAmount"] [class*="dxgvFooter"] td {
                background: #2563eb !important;
                background-image: none !important;
                color: #ffffff !important;
            }
    </style>

    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="~/WebService/TransactionReconciliation.asmx" />
            </Services>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <div id="qsxFitRoot">
                    <div class="qsx-page qtn-app">
                        <%-- Blue page-header card (matches Bank Reconciliation). The action
                             bar (pnlBtns: Reload + AMDVC, shown by the script once a ledger
                             is picked) was moved up here from below the grids. --%>
                        <div class="qsx-header">
                            <div class="qsx-header__left">
                                <div class="qsx-header__icon">&#9878;</div>
                                <div>
                                    <div class="qs-title">Transaction Reconciliation</div>
                                    <div class="qs-subtitle">Finance / Transaction Reconciliation</div>
                                </div>
                            </div>
                            <div class="qsx-header__right">
                                <div class="qsx-header__actions">
                                    <asp:Panel ID="pnlBtns" runat="server" Style="display: none">
                                        <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server">
                                            <ContentTemplate>
                                                <table border="0" cellpadding="0" cellspacing="0">
                                                    <tr>
                                                        <td valign="middle">
                                                            <asp:Button ID="btnReload" OnClientClick="return fnReload();" runat="server" Text="Reload"
                                                                CssClass="btn" Width="55" TabIndex="10" Style="display: none;" />
                                                        </td>
                                                        <td valign="middle">
                                                            <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </asp:Panel>
                                </div>
                            </div>
                        </div>
                <table border="0" cellpadding="0" cellspacing="0" width="1500" class="bor_table qsx-maintable"
                    align="center">
                    <tbody>
                    <tr style="display: none;">
                        <td class="head">Transaction Reconciliation</td>
                    </tr>
                    <tr>
                        <td>
                            <input id="hidid" type="hidden" runat="server" />
                            <input id="hidyear" type="hidden" runat="server" />
                            <asp:HiddenField ID="hidChk" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="HidChangeIndex" runat="server" Value="0"></asp:HiddenField>
                            <asp:HiddenField ID="hidSessclr" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidLedger" runat="server" />
                            <asp:HiddenField ID="hidLedgerID" runat="server" />
                            <asp:HiddenField ID="hidRefresh" runat="server" />
                            <asp:HiddenField ID="hidReloadOption" runat="server" />
                        </td>
                    </tr>
                    <!--filter-->
                    <tr>
                        <td>
                            <div class="qs-card qs-gap qsx-headcard">
                                <div class="qs-section-hd">
                                    <div class="qs-section-hd__dot"></div>
                                    Filter</div>
                                <div class="qs-card__body">
                                    <div class="qsx-filterbar">
                                        <div class="qsx-filter">
                                            <span class="qs-label">Type</span>
                                            <asp:DropDownList ID="cboType" runat="server" CssClass="txtbox" Width="154" TabIndex="4"
                                                Enabled="false">
                                                <asp:ListItem Text="Receivable" Value="1" Selected="True"></asp:ListItem>
                                                <asp:ListItem Text="Payable" Value="2"></asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                        <div class="qsx-filter">
                                            <span class="qs-label">Ledger</span>
                                            <asp:UpdatePanel ID="UpnlLedger" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <usrctrl:SearchList ID="usrctrlLedger" TabIndex="7" runat="server" MaxLength="50"
                                                        UsrCtrlWidth="281" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnLedgerSelected();"
                                                        WebServiceName="TransactionReconciliation" WebFunctionName="GetLedgerList" ValidateJsFn="fnValidateLedger();"
                                                        TextOnChangeJSFn="fnLedgerChanged();" UsrCtrlListWidth="400"></usrctrl:SearchList>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </div>
                                        <div class="qsx-filter">
                                            <span class="qs-label">Against</span>
                                            <asp:DropDownList ID="cboAgainst" runat="server" CssClass="txtbox" Width="154" TabIndex="4"
                                                onchange="fnReload()">
                                                <asp:ListItem Text="For Sales Bill" Value="1"></asp:ListItem>
                                                <asp:ListItem Text="For Other Debits" Value="2"></asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </td>
                    </tr>
                    <!--end filter-->
                    <!--bills-->
                    <tr>
                        <td>
                            <div class="qs-card qs-gap qsx-billscard">
                                <div class="qs-section-hd">
                                    <div class="qs-section-hd__dot"></div>
                                    Bills</div>
                                <div class="qs-card__body">
                                    <asp:Panel ID="pnlBills" runat="server" Style="display: none">
                                        <div class="qsx-billsgrid">
                                            <!--Pending Bills-->
                                            <div class="qs-card qsx-subcard">
                                                <div class="qs-section-hd">
                                                    <div class="qs-section-hd__dot"></div>
                                                    Pending Bills</div>
                                                <div class="qs-card__body">
                                                    <asp:UpdatePanel ID="UpdatePanelChklstPBHid" runat="server" ChildrenAsTriggers="false"
                                                        UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <asp:HiddenField ID="hid_PBID" runat="server"></asp:HiddenField>
                                                            <asp:HiddenField ID="hid_PBFAVoucherid" runat="server"></asp:HiddenField>
                                                            <asp:HiddenField ID="hid_PBExtVoucherid" runat="server"></asp:HiddenField>
                                                            <asp:HiddenField ID="hid_PBParticulars" runat="server"></asp:HiddenField>
                                                            <asp:HiddenField ID="hid_PBAmount" runat="server"></asp:HiddenField>
                                                            <asp:HiddenField ID="hid_PBExtVoucherTypeid" runat="server"></asp:HiddenField>
                                                            <asp:HiddenField ID="hid_PBLedgerid" runat="server"></asp:HiddenField>
                                                            <asp:HiddenField ID="hid_PBBRID" runat="server"></asp:HiddenField>
                                                            <asp:HiddenField ID="hid_PBVouchertypeid" runat="server"></asp:HiddenField>
                                                            <asp:HiddenField ID="hid_ChkCount" runat="server"></asp:HiddenField>
                                                            <asp:HiddenField ID="hid_GridFormat" runat="server"></asp:HiddenField>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                    <asp:UpdatePanel ID="UdpgvwPendingBills" runat="server" UpdateMode="conditional">
                                                        <ContentTemplate>
                                                            <dxwgv:ASPxGridView ID="gvwPendingBills" ClientInstanceName="gvwPendingBills" runat="server"
                                                                align="center" AutoGenerateColumns="false" Width="700Px" KeyFieldName="FA_VoucherBRID">
                                                                <Settings ShowHeaderFilterButton="true" ShowVerticalScrollBar="true" VerticalScrollableHeight="200"
                                                                    ShowFooter="true" />
                                                                <Columns>
                                                                    <dxwgv:GridViewCommandColumn ShowSelectCheckbox="true" VisibleIndex="0" Caption=" "
                                                                        Width="20px" />
                                                                    <dxwgv:GridViewDataColumn FieldName="VType" VisibleIndex="0" Caption="V.Type" Width="50Px">
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Center">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn FieldName="VNo" VisibleIndex="1" Visible="True" Caption="V.No"
                                                                        Width="25Px">
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Center">
                                                                        </CellStyle>
                                                                        <DataItemTemplate>
                                                                            <a href='../General/GN_BooksnLedgersPopup.aspx?id=<%# Eval("FA_VoucherID")%>' target="_blank">
                                                                                <%#Eval("VNO")%>
                                                                            </a>
                                                                        </DataItemTemplate>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn FieldName="VoucherDate" VisibleIndex="2" Visible="False" Width="50Px"
                                                                        Caption="V.Date">
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataDateColumn FieldName="VDate" VisibleIndex="2" Visible="True" Width="55Px"
                                                                        Caption="V.Date">
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataDateColumn>
                                                                    <dxwgv:GridViewDataColumn FieldName="Particulars" VisibleIndex="3" Visible="true"
                                                                        Width="120Px" Caption="Bill Ref">
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn FieldName="AgainstLedger" VisibleIndex="4" Width="120Px" Visible="false"
                                                                        Caption="Against">
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn FieldName="ActualAmount" VisibleIndex="5" Visible="true" Width="55Px"
                                                                        Caption="V.Amt">
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Right">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn FieldName="AdjustAmount" VisibleIndex="6" Visible="true" Width="55Px"
                                                                        Caption="Adj.Amt">
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Right">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn FieldName="Amount" VisibleIndex="7" Visible="true" Width="55Px"
                                                                        Caption="Bal.Amt">
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Right">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn FieldName="Ext_VoucherID" VisibleIndex="8" Visible="false"
                                                                        Width="70Px" Caption="Ext_VoucherID">
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn FieldName="FA_VoucherID" VisibleIndex="9" Visible="false"
                                                                        Width="70Px" Caption="FA_VoucherID">
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn FieldName="Ext_VoucherTypeID" VisibleIndex="10" Visible="false"
                                                                        Width="70Px" Caption="Ext_VoucherTypeID">
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn FieldName="FA_VoucherBRID" VisibleIndex="11" Visible="false"
                                                                        Width="70Px" Caption="FA_VoucherBRID">
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn FieldName="Parti" VisibleIndex="12" Visible="false" Width="70Px"
                                                                        Caption="Parti">
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                </Columns>
                                                                <ClientSideEvents SelectionChanged="grid_PBSelectionChanged" />
                                                                <Settings ShowFooter="false" ShowFilterBar="Hidden" ShowFilterRowMenu="false" ShowFilterRow="false"
                                                                    ShowGroupPanel="false" ShowHeaderFilterButton="false" />
                                                                <SettingsPager Mode="ShowAllRecords">
                                                                </SettingsPager>
                                                                <Styles AlternatingRow-BackColor="#BED9F7" SelectedRow-BackColor="Beige" Header-BackColor="#A3CAF6"
                                                                    SelectedRow-ForeColor="Black" Header-Font-Bold="true">
                                                                </Styles>
                                                            </dxwgv:ASPxGridView>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                            </div>
                                            <!--Unadjusted Amount-->
                                            <div class="qs-card qsx-subcard">
                                                <div class="qs-section-hd">
                                                    <div class="qs-section-hd__dot"></div>
                                                    Unadjusted Amount</div>
                                                <div class="qs-card__body">
                                                    <asp:UpdatePanel ID="UpdatePanelChklstUAHid" runat="server" ChildrenAsTriggers="false"
                                                        UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <asp:HiddenField ID="hid_UAID" runat="server"></asp:HiddenField>
                                                            <asp:HiddenField ID="hid_UAFAVoucherid" runat="server"></asp:HiddenField>
                                                            <asp:HiddenField ID="hid_UAExtVoucherid" runat="server"></asp:HiddenField>
                                                            <asp:HiddenField ID="hid_UAParticulars" runat="server"></asp:HiddenField>
                                                            <asp:HiddenField ID="hid_UAAmount" runat="server"></asp:HiddenField>
                                                            <asp:HiddenField ID="hid_UAExtVoucherTypeid" runat="server"></asp:HiddenField>
                                                            <asp:HiddenField ID="hid_UABRID" runat="server"></asp:HiddenField>
                                                            <asp:HiddenField ID="hid_UAVoucherTypeid" runat="server"></asp:HiddenField>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                    <asp:UpdatePanel ID="UdpgvwUnAdjustmentAmount" runat="server" UpdateMode="conditional">
                                                        <ContentTemplate>
                                                            <dxwgv:ASPxGridView ID="gvwUnAdjustmentAmount" ClientInstanceName="gvwUnAdjustmentAmount"
                                                                runat="server" align="center" AutoGenerateColumns="false" Width="700Px" KeyFieldName="FA_VoucherBRID">
                                                                <Settings ShowHeaderFilterButton="true" ShowVerticalScrollBar="true" VerticalScrollableHeight="200"
                                                                    ShowFooter="true" />
                                                                <Columns>
                                                                    <dxwgv:GridViewCommandColumn ShowSelectCheckbox="true" VisibleIndex="0" Caption=" "
                                                                        Width="20" />
                                                                    <dxwgv:GridViewDataColumn FieldName="VType" VisibleIndex="0" Visible="true" Caption="V.Type"
                                                                        Width="50Px">
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataDateColumn FieldName="VNo" VisibleIndex="1" Visible="True" Caption="V.No"
                                                                        Width="25Px">
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Center">
                                                                        </CellStyle>
                                                                        <DataItemTemplate>
                                                                            <a href='../General/GN_BooksnLedgersPopup.aspx?id=<%# Eval("FA_VoucherID")%>' target="_blank">
                                                                                <%#Eval("VNO")%>
                                                                            </a>
                                                                        </DataItemTemplate>
                                                                    </dxwgv:GridViewDataDateColumn>
                                                                    <dxwgv:GridViewDataColumn FieldName="VoucherDate" VisibleIndex="2" Visible="False" Width="50Px"
                                                                        Caption="V.Date">
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataDateColumn FieldName="VDate" VisibleIndex="2" Visible="true" Width="55Px"
                                                                        Caption="V.Date">
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataDateColumn>
                                                                    <dxwgv:GridViewDataColumn FieldName="Particulars" VisibleIndex="3" Visible="true"
                                                                        Width="120Px" Caption="Bill Ref">
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn FieldName="AgainstLedger" VisibleIndex="4" Width="120Px" Visible="false"
                                                                        Caption="Against">
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn FieldName="ActualAmount" VisibleIndex="5" Visible="true" Width="55Px"
                                                                        Caption="V.Amt">
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Right">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn FieldName="AdjustAmount" VisibleIndex="6" Visible="true" Width="55Px"
                                                                        Caption="Adj.Amt">
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Right">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn FieldName="Amount" VisibleIndex="7" Visible="true" Width="55Px"
                                                                        Caption="Bal.Amt">
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Right">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn FieldName="Ext_VoucherID" VisibleIndex="8" Visible="false"
                                                                        Width="0Px" Caption="Ext_VoucherID">
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn FieldName="FA_VoucherID" VisibleIndex="9" Visible="false"
                                                                        Width="0Px" Caption="FA_VoucherID">
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn FieldName="Ext_VoucherTypeID" VisibleIndex="10" Visible="false"
                                                                        Width="70Px" Caption="Ext_VoucherTypeID">
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn FieldName="FA_VoucherBRID" VisibleIndex="11" Visible="false"
                                                                        Width="70Px" Caption="FA_VoucherBRID">
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn FieldName="Parti" VisibleIndex="12" Visible="false" Width="70Px"
                                                                        Caption="Parti">
                                                                        <HeaderStyle HorizontalAlign="center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                </Columns>
                                                                <ClientSideEvents SelectionChanged="grid_UASelectionChanged" />
                                                                <Settings ShowFooter="false" ShowFilterBar="Hidden" ShowFilterRowMenu="false" ShowFilterRow="false"
                                                                    ShowGroupPanel="false" ShowHeaderFilterButton="false" />
                                                                <SettingsPager Mode="ShowAllRecords">
                                                                </SettingsPager>
                                                                <Styles AlternatingRow-BackColor="#BED9F7" SelectedRow-BackColor="Bisque" Header-BackColor="#A3CAF6"
                                                                    SelectedRow-ForeColor="Black" Header-Font-Bold="true" Header-HorizontalAlign="Center">
                                                                </Styles>
                                                            </dxwgv:ASPxGridView>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                            </div>
                                        </div>
                                    </asp:Panel>
                                </div>
                            </div>
                        </td>
                    </tr>
                    <!--end bills-->
                    </tbody>
                </table>
                    </div>
                </div>
                <%-- /qsx-page /qsxFitRoot --%>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
