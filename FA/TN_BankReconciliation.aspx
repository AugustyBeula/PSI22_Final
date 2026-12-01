<%@ Page Title="" Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="TN_BankReconciliation.aspx.vb" Inherits="FA_TN_BankReconciliation" %>

<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dxe" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <br />
    <script language='javascript' src="../js/ideavalidation.js?v=2" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar.js?v=2" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js?v=2" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js?v=2" type="text/javascript"></script>
    <script language="javascript" src="../js/ReceivedChequeClearingStatus.js?v=2.1" type="text/javascript"></script>
    <script language='javascript' src="../js/UsrCtrl.js?v=2"></script>

    <!-- Redesign (matches TN_Receipts.aspx). Global redesign CSS is
         css/psi-redesign.css, loaded by the master because this page is listed in
         App_Code/PSIRedesign.vb. -->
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

        /* Filter strip: Branch, Bank Book, Status and Date on one line, as on the
           original form; wraps on narrow screens. */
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

        /* Date: 150px box, 26px high (txtbox_date has no height of its own), with
           the calendar button right after it. */
        .qtn-app .qsx-igrp { display: flex; align-items: center; gap: 6px; flex-wrap: nowrap; }
        .qtn-app .qsx-igrp .btn, .qtn-app .qsx-igrp > div[id*="div" i] { flex: 0 0 auto; }

        .qtn-app .qsx-filterbar input[id$="txtreqdt"] {
            width: 150px !important;
            height: 26px;
            padding: 0 8px;
            box-sizing: border-box;
        }

        /* Cheque grid: centred in its card; scrolls inside the card when wider. */
        .qtn-app .qsx-gridcard { overflow-x: auto; max-width: 100%; }

        .qtn-app #qsxRecoBody { overflow-x: auto; max-width: 100%; }

            /* The grid declares Width="150Px"; on the old page its table cell
               stretched it, but inside the card it shrank to 150px and every
               column caption wrapped one letter per line. Fill the card instead,
               and keep each caption on one line. */
            /* Size the grid to its content, as on the old form: each column keeps
               its natural width (captions on one line) instead of the spare width
               all going to the last column. Centred; scrolls inside the card if
               ever wider than it. */
            .qtn-app #qsxRecoBody [id$="gvwReceivedChequeClearingStatus1"] {
                width: max-content !important;
                max-width: none !important;
                margin-left: auto !important;
                margin-right: auto !important;
            }

                .qtn-app #qsxRecoBody [id$="gvwReceivedChequeClearingStatus1"] [id$="DXMainTable"] {
                    width: 100% !important;
                }

                /* The redesign's global table-cell rules let text break anywhere
                   (Create Filter / captions went one letter per line). Inside this
                   grid, text stays on one line like the original. */
                .qtn-app #qsxRecoBody [id$="gvwReceivedChequeClearingStatus1"] td,
                .qtn-app #qsxRecoBody [id$="gvwReceivedChequeClearingStatus1"] th,
                .qtn-app #qsxRecoBody [id$="gvwReceivedChequeClearingStatus1"] a,
                .qtn-app #qsxRecoBody [id$="gvwReceivedChequeClearingStatus1"] span {
                    white-space: nowrap !important;
                    word-break: normal !important;
                    overflow-wrap: normal !important;
                }

        /* ── Grid colour theme → match the redesign (replaces the DevExpress
           "PlasticBlue" look on this grid only). DevExpress adds a theme suffix
           to its classes (dxgvHeader_PlasticBlue …), hence [class*=…]. ── */
        .qtn-app #qsxRecoBody [id$="gvwReceivedChequeClearingStatus1"] {
            border: 1px solid rgba(37, 99, 235, .18) !important;
            border-radius: 10px !important;
            overflow: hidden;
            background: #ffffff !important;
            font-family: var(--qs-font) !important;
        }

            .qtn-app #qsxRecoBody [id$="gvwReceivedChequeClearingStatus1"] td {
                border-color: rgba(37, 99, 235, .12) !important;
            }

            /* "Drag a column header here…" panel */
            .qtn-app #qsxRecoBody [id$="gvwReceivedChequeClearingStatus1"] [class*="dxgvGroupPanel"] {
                background: #eff6ff !important;
                background-image: none !important;
                color: #1e40af !important;
                border-color: rgba(37, 99, 235, .18) !important;
            }

            /* Column header row: solid blue, white captions */
            .qtn-app #qsxRecoBody [id$="gvwReceivedChequeClearingStatus1"] [class*="dxgvHeader"] {
                background: #2563eb !important;
                background-image: none !important;
                color: #ffffff !important;
                border-color: rgba(255, 255, 255, .25) !important;
                font-weight: 600 !important;
            }

                .qtn-app #qsxRecoBody [id$="gvwReceivedChequeClearingStatus1"] [class*="dxgvHeader"] td,
                .qtn-app #qsxRecoBody [id$="gvwReceivedChequeClearingStatus1"] [class*="dxgvHeader"] a {
                    color: #ffffff !important;
                    border-color: transparent !important;
                }

            /* Filter row (search boxes under the headers) and data rows: white */
            .qtn-app #qsxRecoBody [id$="gvwReceivedChequeClearingStatus1"] [class*="dxgvFilterRow"],
            .qtn-app #qsxRecoBody [id$="gvwReceivedChequeClearingStatus1"] [class*="dxgvDataRow"],
            .qtn-app #qsxRecoBody [id$="gvwReceivedChequeClearingStatus1"] [class*="dxgvEmptyDataRow"] {
                background: #ffffff !important;
                background-image: none !important;
                color: var(--qs-text) !important;
            }

            .qtn-app #qsxRecoBody [id$="gvwReceivedChequeClearingStatus1"] [class*="dxgvEmptyDataRow"] td {
                color: #64748b !important;
            }

            /* Alternate / hover / focused / selected rows: light blue tints */
            .qtn-app #qsxRecoBody [id$="gvwReceivedChequeClearingStatus1"] [class*="dxgvDataRowAlt"] {
                background: #f8fafc !important;
            }

            .qtn-app #qsxRecoBody [id$="gvwReceivedChequeClearingStatus1"] [class*="dxgvDataRowHover"] {
                background: #eff6ff !important;
            }

            .qtn-app #qsxRecoBody [id$="gvwReceivedChequeClearingStatus1"] [class*="dxgvFocusedRow"],
            .qtn-app #qsxRecoBody [id$="gvwReceivedChequeClearingStatus1"] [class*="dxgvSelectedRow"] {
                background: #dbeafe !important;
                background-image: none !important;
                color: #1e3a8a !important;
            }

                .qtn-app #qsxRecoBody [id$="gvwReceivedChequeClearingStatus1"] [class*="dxgvFocusedRow"] td,
                .qtn-app #qsxRecoBody [id$="gvwReceivedChequeClearingStatus1"] [class*="dxgvSelectedRow"] td {
                    color: #1e3a8a !important;
                }

                /* Reconcile / Bounce links: PlasticBlue paints them white on the focused row,
                   which vanishes on our light-blue highlight. Use the row's text colour. */
                .qtn-app #qsxRecoBody [id$="gvwReceivedChequeClearingStatus1"] [class*="dxgvFocusedRow"] a,
                .qtn-app #qsxRecoBody [id$="gvwReceivedChequeClearingStatus1"] [class*="dxgvSelectedRow"] a,
                .qtn-app #qsxRecoBody [id$="gvwReceivedChequeClearingStatus1"] [class*="dxgvFocusedRow"] a *,
                .qtn-app #qsxRecoBody [id$="gvwReceivedChequeClearingStatus1"] [class*="dxgvSelectedRow"] a * {
                    color: #1e3a8a !important;
                }

            /* Group By: the grouped column's chip in the group panel */
            .qtn-app #qsxRecoBody [id$="gvwReceivedChequeClearingStatus1"] [class*="dxgvGroupPanel"] [class*="dxgvHeader"] {
                border-radius: 6px !important;
                box-shadow: 0 1px 3px rgba(37, 99, 235, .25);
            }

            /* Group rows ("Voucher Date: …"): light blue band, dark-blue bold caption */
            .qtn-app #qsxRecoBody [id$="gvwReceivedChequeClearingStatus1"] [class*="dxgvGroupRow"] {
                background: #eff6ff !important;
                background-image: none !important;
                color: #1e40af !important;
            }

                .qtn-app #qsxRecoBody [id$="gvwReceivedChequeClearingStatus1"] [class*="dxgvGroupRow"] td {
                    background: #eff6ff !important;
                    background-image: none !important;
                    color: #1e40af !important;
                    font-weight: 600 !important;
                    border-color: rgba(37, 99, 235, .15) !important;
                }

            /* Focused group row: same highlight as a focused data row (was PlasticBlue navy) */
            .qtn-app #qsxRecoBody [id$="gvwReceivedChequeClearingStatus1"] [class*="dxgvFocusedGroupRow"],
            .qtn-app #qsxRecoBody [id$="gvwReceivedChequeClearingStatus1"] [class*="dxgvFocusedGroupRow"] td {
                background: #dbeafe !important;
                background-image: none !important;
                color: #1e3a8a !important;
                font-weight: 600 !important;
            }

            /* Indent cells to the left of grouped data rows */
            .qtn-app #qsxRecoBody [id$="gvwReceivedChequeClearingStatus1"] [class*="dxgvIndentCell"] {
                background: #ffffff !important;
                background-image: none !important;
            }

            /* Footer (summary strip under the rows): same solid blue as the header, as in the old form */
            .qtn-app #qsxRecoBody [id$="gvwReceivedChequeClearingStatus1"] [class*="dxgvFooter"],
            .qtn-app #qsxRecoBody [id$="gvwReceivedChequeClearingStatus1"] [class*="dxgvFooter"] td {
                background: #2563eb !important;
                background-image: none !important;
                color: #ffffff !important;
                border-color: rgba(255, 255, 255, .25) !important;
            }

            /* Filter bar ("Create Filter") */
            .qtn-app #qsxRecoBody [id$="gvwReceivedChequeClearingStatus1"] [class*="dxgvFilterBar"] {
                background: #eff6ff !important;
                background-image: none !important;
                color: #1e40af !important;
                border-color: rgba(37, 99, 235, .18) !important;
            }

                .qtn-app #qsxRecoBody [id$="gvwReceivedChequeClearingStatus1"] [class*="dxgvFilterBar"] a {
                    color: #2563eb !important;
                }

            /* Filter row text boxes: same rounded, light-bordered boxes as the form */
            .qtn-app #qsxRecoBody [id$="gvwReceivedChequeClearingStatus1"] [class*="dxgvFilterRow"] input[type="text"] {
                border: 1.5px solid var(--qs-border) !important;
                border-radius: 6px !important;
                height: 24px;
                box-sizing: border-box;
            }

        .qtn-app .qsx-progress { text-align: center; }
    </style>

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server" AsyncPostBackTimeout="360000">
        <Services>
            <asp:ServiceReference Path="~/webservice/Reconciledservice.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanelRS" runat="server" UpdateMode="conditional" ChildrenAsTriggers="false">
        <ContentTemplate>
            <div id="qsxFitRoot">
                <div class="qsx-page qtn-app">
                    <%-- Blue page-header card (matches Receipt Voucher). The action bar
                         (AMDVC: Update / Reset) was moved up here from the old bottom bar. --%>
                    <div class="qsx-header">
                        <div class="qsx-header__left">
                            <div class="qsx-header__icon">&#127974;</div>
                            <div>
                                <div class="qs-title">Received Cheque Clearing Status</div>
                                <div class="qs-subtitle">Finance / Bank Reconciliation</div>
                            </div>
                        </div>
                        <div class="qsx-header__right">
                            <div class="qsx-header__actions">
                                <asp:UpdatePanel ID="UpdatePanelUc" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <usrctrl:AMDVC ID="AMDVC" runat="server" />
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                    </div>
            <table border="0" cellpadding="0" cellspacing="0" width="850" align="center" class="bor_table qsx-maintable">
                <tr style="display: none;">
                    <td class="head">Received Cheque Clearing Status</td>
                </tr>
                <tr>
                    <td height="15">
                        <asp:HiddenField ID="hid_Reconciled" runat="server" />
                        <asp:HiddenField ID="hid_Clear" runat="server" />
                        <asp:HiddenField ID="hid_Grid" runat="server" />
                        <asp:HiddenField ID="hidFinStartDate" runat="server" />
                        <asp:HiddenField ID="hidFinEndDate" runat="server" />
                        <asp:HiddenField ID="hidCurrDt" runat="server" />
                        <asp:HiddenField ID="hidVoucherDate" runat="server" />
                        <asp:HiddenField ID="hidEffDate" runat="server" />
                          <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>
                        <asp:UpdatePanel ID="upnlhidSelCnt" runat="server" UpdateMode="conditional">
                            <ContentTemplate>
                                <asp:HiddenField ID="hidSelectCount" runat="server" EnableViewState="False" />
                                <asp:HiddenField ID="hidChkBounce" runat="server" />
                                <asp:HiddenField ID="hidChkBounceCount" runat="server" />
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <!--filters-->
                <tr>
                    <td>
                        <div class="qs-card qs-gap qsx-headcard">
                            <div class="qs-section-hd">
                                <div class="qs-section-hd__dot"></div>
                                Filter</div>
                            <div class="qs-card__body">
                                <div class="qsx-filterbar">
                                    <div class="qsx-filter">
                                        <asp:Label ID="lblBranchs" runat="server" Text="Branch" CssClass="qs-label"></asp:Label>
                                        <asp:UpdatePanel ID="UpdatePanelBranch" runat="server" UpdateMode="conditional">
                                            <ContentTemplate>
                                                <asp:DropDownList ID="ddlBranch" runat="server" Width="130" CssClass="txtbox" AutoPostBack="true" TabIndex="1">
                                                </asp:DropDownList>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                    <div class="qsx-filter">
                                        <asp:Label ID="lblBankBook" runat="server" Text="Bank Book" CssClass="qs-label"></asp:Label>
                                        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="conditional">
                                            <ContentTemplate>
                                                <asp:DropDownList ID="ddBankbook" runat="server" Width="220" CssClass="txtbox" AutoPostBack="true" TabIndex="2">
                                                </asp:DropDownList>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                    <div class="qsx-filter">
                                        <asp:Label ID="lblStatus" runat="server" Text="Status" CssClass="qs-label"></asp:Label>
                                        <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="conditional">
                                            <ContentTemplate>
                                                <asp:DropDownList ID="ddStatus" runat="server" Width="160" AutoPostBack="true" CssClass="txtbox" TabIndex="3">
                                                    <asp:ListItem Text="Bounced" Value="2"></asp:ListItem>
                                                    <asp:ListItem Text="Reconciled" Value="1"></asp:ListItem>
                                                    <asp:ListItem Text="Not Reconciled" Value="0"></asp:ListItem>
                                                    <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                                                </asp:DropDownList>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                    <div class="qsx-filter">
                                        <asp:Label ID="lblDate" runat="server" Text="Date" CssClass="qs-label"></asp:Label>
                                        <asp:UpdatePanel ID="UpdatePanelDate" runat="server" UpdateMode="conditional">
                                            <ContentTemplate>
                                                <div class="qsx-igrp">
                                                    <asp:TextBox ID="txtreqdt" runat="server" Width="90" MaxLength="50" CssClass="txtbox_date" BorderWidth="1px" Enabled="false" TabIndex="4"></asp:TextBox>
                                                    <div style="position: relative; display: inline-block;" id="divdt">
                                                        <button id="btnreqdt" class="btn" type="reset" causesvalidation="false" tabindex="5" title="Pick date">&#128197;</button>
                                                    </div>
                                                </div>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </td>
                </tr>
                <!--end filters-->
                <tr>
                    <td class="qsx-progress">
                        <asp:UpdatePanel ID="pnlProgressImage" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:UpdateProgress ID="udpMsg" runat="server">
                                    <ProgressTemplate>
                                        <img src="../images/Progress.gif" /><br /><span class="error_msg">Inprogress...</span>
                                    </ProgressTemplate>
                                </asp:UpdateProgress>
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="ddlBranch" EventName="SelectedIndexChanged"></asp:AsyncPostBackTrigger>
                                <asp:AsyncPostBackTrigger ControlID="ddBankbook"
                                    EventName="SelectedIndexChanged" />
                                <asp:AsyncPostBackTrigger ControlID="ddStatus"
                                    EventName="SelectedIndexChanged" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <!--grid-->
                <tr>
                    <td>
                        <div class="qs-card qs-gap qsx-gridcard">
                            <div class="qs-section-hd">
                                <div class="qs-section-hd__dot"></div>
                                Cheque Details</div>
                            <%-- id is NOT qsxLineBody on purpose: psi-redesign.css styles
                                 #qsxLineBody for the transaction item grids (break-anywhere
                                 text, tight padding), which mangled this DevExpress grid. --%>
                            <div class="qs-card__body" id="qsxRecoBody" style="padding: 10px 12px;">
                        <asp:UpdatePanel ID="Udpgvw" runat="server" UpdateMode="conditional">
                            <ContentTemplate>
                                <dxwgv:ASPxGridView ID="gvwReceivedChequeClearingStatus1" SettingsPager-Mode="ShowAllRecords" ClientInstanceName="gvwReceivedChequeClearingStatus1" runat="server" align="center" AutoGenerateColumns="false" Width="150Px" KeyFieldName="FA_VoucherID">
                                    <Columns>
                                        <dxwgv:GridViewDataColumn FieldName="VoucherNo" VisibleIndex="0" Visible="true" Caption="Voucher No" Width="100Px">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataDateColumn FieldName="VoucherDate" VisibleIndex="1" Visible="true" Caption="Voucher Date" Width="100Px" Settings-AllowAutoFilter="False">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataDateColumn>
                                        <dxwgv:GridViewDataColumn FieldName="FA_VoucherID" VisibleIndex="2" Visible="false" Width="40Px" Caption="FA_VoucherID">
                                            <HeaderStyle HorizontalAlign="center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn FieldName="FA_LedgerID" VisibleIndex="3" Visible="false" Width="70Px" Caption="FA_LedgerID">
                                            <HeaderStyle HorizontalAlign="center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn FieldName="Ref" VisibleIndex="4" Visible="true" Width="40Px" Caption="Ref">
                                            <HeaderStyle HorizontalAlign="center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn FieldName="Against" VisibleIndex="5" Visible="true" Width="90Px" Caption="Against">
                                            <HeaderStyle HorizontalAlign="center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn FieldName="FA_VoucherTypeID" VisibleIndex="6" Visible="false" Width="80Px" Caption="FA_VoucherTypeID">
                                            <HeaderStyle HorizontalAlign="center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn FieldName="VoucherType" VisibleIndex="7" Visible="true" Width="80Px" Caption="Voucher Type">
                                            <HeaderStyle HorizontalAlign="center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn FieldName="ChequeBank" VisibleIndex="8" Visible="true" Width="60Px" Caption="ChequeBank">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Center">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn FieldName="ChequeNo" VisibleIndex="9" Visible="true" Width="80Px" Caption="Cheque No">
                                            <HeaderStyle HorizontalAlign="center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataDateColumn FieldName="ChequeDate" VisibleIndex="10" Visible="true" Width="80Px" Caption="Cheque Date" Settings-AllowAutoFilter="False">
                                            <HeaderStyle HorizontalAlign="center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataDateColumn>
                                        <dxwgv:GridViewDataDateColumn FieldName="EffectiveDate" VisibleIndex="11" Visible="true" Width="80Px" Caption="Effective Date" Settings-AllowAutoFilter="False">
                                            <HeaderStyle HorizontalAlign="center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataDateColumn>
                                        <dxwgv:GridViewDataColumn FieldName="Amount" VisibleIndex="12" Visible="true" Width="80Px" Caption="Amount">
                                            <HeaderStyle HorizontalAlign="center" />
                                            <CellStyle HorizontalAlign="Right">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn FieldName="Status" VisibleIndex="13" Visible="true" Width="80Px" Caption="Status">
                                            <HeaderStyle HorizontalAlign="center" />
                                            <CellStyle HorizontalAlign="Right">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewCommandColumn Caption="Reconcile" ShowSelectButton="true" VisibleIndex="14">
                                        </dxwgv:GridViewCommandColumn>
                                        <dxwgv:GridViewDataColumn FieldName="Reconsiled" VisibleIndex="15" Visible="false" Width="80Px" Caption="Reconsiled">
                                            <HeaderStyle HorizontalAlign="center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewCommandColumn ShowDeleteButton="true" Caption="Bounce" VisibleIndex="16">
                                        </dxwgv:GridViewCommandColumn>
                                        <dxwgv:GridViewDataColumn FieldName="ChequeBounce" VisibleIndex="17" Visible="false" Width="80Px" Caption="ChequeBounce">
                                            <HeaderStyle HorizontalAlign="center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn FieldName="ICURRENT_AMD" VisibleIndex="18" Visible="false" Width="80Px" Caption="ICURRENT_AMD">
                                            <HeaderStyle HorizontalAlign="center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                    </Columns>
                                    <Settings ShowFooter="true" ShowFilterBar="Visible" ShowFilterRowMenu="true" ShowFilterRow="true" ShowGroupPanel="true" ShowHeaderFilterButton="true"/>
                                    <SettingsBehavior ConfirmDelete="true" AllowFocusedRow="true" />
                                    <SettingsText ConfirmDelete="Confirm Bounce?" CommandSelect="Reconcile" CommandDelete="Bounce" />
                                    <SettingsCommandButton>
                                    </SettingsCommandButton>

                                    <ClientSideEvents SelectionChanged="valueChange" />
                                </dxwgv:ASPxGridView>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                                <asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg"></asp:Label>
                            </div>
                        </div>
                    </td>
                </tr>
                <!--end grid-->
                <tr>
                    <td height="15"></td>
                </tr>
            </table>
                </div>
            </div>
            <%-- /qsx-page /qsxFitRoot --%>
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />


</asp:Content>
