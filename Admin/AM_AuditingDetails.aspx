<%@ Page Language="VB"  MasterPageFile="~/General/MasterPage.master" AutoEventWireup="true" CodeFile="AM_AuditingDetails.aspx.vb" Inherits="AM_AuditingDetails" %>

<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxtc" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxw" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <%-- Pop-up opened from Audit (Cr.Name / Db.Name links). Redesign matches
         admin/AM_AuditingFacility.aspx; the page is listed in App_Code/PSIRedesign.vb.
         Original markup: AM_AuditingDetails.aspx.bak_predesign --%>
    <script language="javascript" type="text/javascript">
        window.onload = function () {
            if (window.opener) window.opener.document.body.disabled = true;
        }
        window.onunload = function () {
            if (window.opener) window.opener.document.body.disabled = false;
        }
    </script>

    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <style type="text/css">
        .qtn-app .qsx-header { margin-bottom: 14px; }

        /* Voucher summary: Date, V.No, V.Type, Branch, Amount as labelled tiles in
           one row (wraps on a narrow pop-up). */
        .qtn-app .qsx-vinfo {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(150px, 1fr));
            gap: 10px;
        }

            .qtn-app .qsx-vinfo .qsx-vitem {
                display: flex;
                flex-direction: column;
                gap: 4px;
                padding: 10px 14px;
                background: #f8fafc;
                border: 1px solid var(--qs-border-soft, rgba(37, 99, 235, .12));
                border-radius: 10px;
                min-width: 0;
            }

            .qtn-app .qsx-vinfo .qsx-vitem > span:first-child {
                font-size: 11px;
                font-weight: 600;
                letter-spacing: .04em;
                text-transform: uppercase;
                color: #64748b;
            }

            .qtn-app .qsx-vinfo .qsx-vitem > span:last-child {
                font-size: 15px;
                font-weight: 700;
                color: var(--qs-text, #0f172a);
                overflow-wrap: anywhere;
            }

            /* Amount tile: right-aligned blue figure */
            .qtn-app .qsx-vinfo .qsx-vitem--amt { text-align: right; }
            .qtn-app .qsx-vinfo .qsx-vitem--amt > span:last-child { color: #2563eb; }

        /* ── Ledger grid colour theme (same as Audit) ── */
        .qtn-app [id$="grdAuditingDetails"] {
            border: 1px solid rgba(37, 99, 235, .18) !important;
            border-radius: 10px !important;
            overflow: hidden;
            background: #ffffff !important;
            font-family: var(--qs-font) !important;
        }

            .qtn-app [id$="grdAuditingDetails"] td { border-color: rgba(37, 99, 235, .12) !important; }

            .qtn-app [id$="grdAuditingDetails"] [class*="dxgvHeader"] {
                background: #2563eb !important;
                background-image: none !important;
                color: #ffffff !important;
                border-color: rgba(255, 255, 255, .25) !important;
                font-weight: 600 !important;
            }

                .qtn-app [id$="grdAuditingDetails"] [class*="dxgvHeader"] td,
                .qtn-app [id$="grdAuditingDetails"] [class*="dxgvHeader"] a {
                    color: #ffffff !important;
                    border-color: transparent !important;
                }

            .qtn-app [id$="grdAuditingDetails"] [class*="dxgvDataRow"],
            .qtn-app [id$="grdAuditingDetails"] [class*="dxgvEmptyDataRow"] {
                background: #ffffff !important;
                background-image: none !important;
                color: var(--qs-text) !important;
            }

            .qtn-app [id$="grdAuditingDetails"] [class*="dxgvDataRowAlt"] { background: #f8fafc !important; }
            .qtn-app [id$="grdAuditingDetails"] [class*="dxgvDataRowHover"] { background: #eff6ff !important; }

            .qtn-app [id$="grdAuditingDetails"] [class*="dxgvFocusedRow"],
            .qtn-app [id$="grdAuditingDetails"] [class*="dxgvSelectedRow"],
            .qtn-app [id$="grdAuditingDetails"] [class*="dxgvFocusedRow"] td,
            .qtn-app [id$="grdAuditingDetails"] [class*="dxgvSelectedRow"] td {
                background: #dbeafe !important;
                background-image: none !important;
                color: #1e3a8a !important;
            }

            .qtn-app [id$="grdAuditingDetails"] [class*="dxgvFooter"],
            .qtn-app [id$="grdAuditingDetails"] [class*="dxgvFooter"] td {
                background: #2563eb !important;
                background-image: none !important;
                color: #ffffff !important;
            }
    </style>

    <div id="qsxFitRoot">
        <div class="qsx-page qtn-app">
            <div class="qsx-header">
                <div class="qsx-header__left">
                    <div class="qsx-header__icon">&#128269;</div>
                    <div>
                        <div class="qs-title">Audit Details</div>
                        <div class="qs-subtitle">Admin / Auditing Facility</div>
                    </div>
                </div>
                <div class="qsx-header__right"></div>
            </div>

            <!--voucher-->
            <div class="qs-card qs-gap">
                <div class="qs-section-hd">
                    <div class="qs-section-hd__dot"></div>
                    Voucher</div>
                <div class="qs-card__body">
                    <div class="qsx-vinfo">
                        <div class="qsx-vitem">
                            <asp:Label ID="lblDate" runat="server" Text="Date"></asp:Label>
                            <asp:Label ID="lblDateValue" runat="server" Font-Bold="true"></asp:Label>
                        </div>
                        <div class="qsx-vitem">
                            <asp:Label ID="lblVNo" runat="server" Text="V.No"></asp:Label>
                            <asp:Label ID="lblVNoValue" runat="server" Font-Bold="true"></asp:Label>
                        </div>
                        <div class="qsx-vitem">
                            <asp:Label ID="lblVtype" runat="server" Text="V.Type"></asp:Label>
                            <asp:Label ID="lblVtypeValue" runat="server" Font-Bold="true"></asp:Label>
                        </div>
                        <div class="qsx-vitem">
                            <asp:Label ID="lblBranch" runat="server" Text="Branch"></asp:Label>
                            <asp:Label ID="lblBranchValue" runat="server" Font-Bold="true"></asp:Label>
                        </div>
                        <div class="qsx-vitem qsx-vitem--amt">
                            <asp:Label ID="lblAmount" runat="server" Text="Amount"></asp:Label>
                            <asp:Label ID="lblAmountValue" runat="server" Font-Bold="true"></asp:Label>
                        </div>
                    </div>
                </div>
            </div>
            <!--end voucher-->

            <!--ledgers-->
            <div class="qs-card qs-gap">
                <div class="qs-section-hd">
                    <div class="qs-section-hd__dot"></div>
                    Ledger Details</div>
                <div class="qs-card__body" style="padding: 10px 12px;">
                    <dx:ASPxGridView ID="grdAuditingDetails" runat="server" AutoGenerateColumns="false"
                        DataSourceID="DS_AuditingDetails" KeyFieldName="FA_VoucherID" Width="100%">
                        <Columns>
                            <dx:GridViewDataColumn Caption="Ledger Name" FieldName="LedgerName" VisibleIndex="0" CellStyle-HorizontalAlign="Left">
                            </dx:GridViewDataColumn>
                            <dx:GridViewDataColumn Caption="Credit Amount" FieldName="CreditAmount" VisibleIndex="1">
                            </dx:GridViewDataColumn>
                            <dx:GridViewDataColumn Caption="Debit Amount" FieldName="DebitAmount" VisibleIndex="2">
                            </dx:GridViewDataColumn>
                        </Columns>
                    </dx:ASPxGridView>
                </div>
            </div>
            <!--end ledgers-->

            <asp:SqlDataSource ID="DS_AuditingDetails" runat="server" SelectCommand="RP_S_AuditingDetails"
                SelectCommandType="StoredProcedure" ConnectionString="<%$appSettings:ConnectionInfo %>"
                ProviderName="System.Data.OleDb">
                <SelectParameters>
                    <asp:Parameter Name="FA_VoucherID" DbType="Int64" />
                    <asp:Parameter Name="Mode" DbType="Int32" />
                </SelectParameters>
            </asp:SqlDataSource>
        </div>
    </div>
    <%-- /qsx-page /qsxFitRoot --%>

</asp:Content>
