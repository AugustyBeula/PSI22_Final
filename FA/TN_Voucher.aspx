<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="TN_Voucher.aspx.vb" Inherits="FA_TN_Voucher" Title="Voucher" EnableEventValidation="false" %>

<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_FA.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SubIdeaGrid" Src="~/Usr_Ctrl/IdeaSubGrid.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="IdeaBillRefGrid" Src="~/Usr_Ctrl/IdeaBillReferenceGrid.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='javascript' src="../js/calendar.js?v=1" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js?v=1" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js?v=1" type="text/javascript"></script>

    <script language='javascript' src="../js/UsrCtrl.js?v=1" type="text/javascript"></script>

    <script language='javascript' src="../js/Voucher.js?v=4.9" type="text/javascript"></script>

    <script language='javascript' src="../js/ChequePrePrint.js?v=1" type="text/javascript"></script>

    <script src="https://ajax.googleapis.com/ajax/libs/jquery/2.1.1/jquery.min.js"></script>

    <script type="text/javascript">
        window.onbeforeunload = function () {
            var hidFromAuditFacility = document.getElementById("IdeatecTransaction_ContentPlaceHolder1_hidFromAuditFacility")
            if (hidFromAuditFacility.value == "1") {

                //window.opener.document.getElementById("IdeatecTransaction_ContentPlaceHolder1_hidfromvoucher").value = "1"
                //window.opener.location.reload(true);

                window.opener.FromVoucher();
                window.close();

            }
        }


    </script>
    <style>
        div.show-image {
            position: relative;
            float: left;
            margin: 5px;
        }

            div.show-image:hover img {
                opacity: 0.5;
            }

            div.show-image:hover input {
                display: table-cell;
            }

            div.show-image input {
                position: absolute;
                display: none;
            }

                div.show-image input.update {
                    bottom: 0;
                    left: 0;
                    font-family: Verdana, Arial, Helvetica, sans-serif;
                    font-size: 10px;
                    background-color: #3C7EAE;
                    color: #FFFFFF;
                }

                div.show-image input.delete {
                    bottom: 0;
                    right: 0;
                    font-family: Verdana, Arial, Helvetica, sans-serif;
                    font-size: 10px;
                    background-color: #3C7EAE;
                    color: #FFFFFF;
                }

                div.show-image input.download {
                    bottom: 0;
                    left: 0;
                    width: 20px;
                    height: 20px;
                }

                div.show-image input.preview {
                    bottom: 0;
                    right: 0;
                    width: 20px;
                    height: 20px;
                }
    </style>

    <!-- Global redesign CSS is in css/stylz.css (loaded by the master); this
         page-scoped sheet (scoped under .qtn-app) makes Voucher match the
         Sales Order / Purchase Receipt redesign. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <style type="text/css">
        /* Neutralize the legacy .bor_table frame; pin the 853-wide layout table. */
        .qtn-app table.bor_table[width="853"] {
            table-layout: fixed; width: 100% !important;
            background: transparent !important; border: none !important;
            box-shadow: none !important;
            -webkit-backdrop-filter: none !important; backdrop-filter: none !important;
        }
        /* Line Items grid scrolls inside its own card, not the page. */
        .qtn-app table.qsx-gridwrap { table-layout: fixed; width: 100% !important; }
        #qsxLineBody { overflow-x: auto; overflow-y: hidden; max-width: 100%; width: 100%; }
        /* Flat solid grid headers. */
        .qtn-app .grd_head, .qtn-app td.grd_head, .qtn-app th.grd_head {
            background: #2563eb !important; background-image: none !important;
        }
        /* Ledger grid header: drop the GridView cell gridlines that showed as
           stray white "underlines" beneath each column label, and keep every
           label centered on one baseline (incl. SNo). */
        .qtn-app #qsxLineBody td.grd_head,
        .qtn-app #qsxLineBody th.grd_head {
            border: none !important;
            vertical-align: middle !important;
            text-align: center !important;
        }
        .qtn-app #qsxLineBody .grd_head a { text-decoration: none !important; color: #fff !important; }

        /* ── Header controls: shrink to fit (no overflow at higher zoom), keep
           input-groups on one line (field flexes, button stays put). */
        .qtn-app .qsx-headcard .qsx-col,
        .qtn-app .qsx-headcard .qs-form-row__ctrl,
        .qtn-app .qsx-headcard .qsx-igrp,
        .qtn-app .qsx-headcard .qsx-sl { min-width: 0; }
        .qtn-app .qsx-headcard .qs-form-row__ctrl select,
        .qtn-app .qsx-headcard .qs-form-row__ctrl input,
        .qtn-app .qsx-headcard .qs-form-row__ctrl textarea { max-width: 100%; box-sizing: border-box; }
        .qtn-app .qsx-headcard .qs-form-row__ctrl > input.txtbox { width: 100% !important; }
        .qtn-app .qsx-headcard .qsx-igrp { flex-wrap: nowrap; }
        .qtn-app .qsx-headcard .qsx-igrp > input.txtbox_disable { flex: 1 1 auto; min-width: 0; }
        .qtn-app .qsx-headcard .qsx-igrp > .btn,
        .qtn-app .qsx-headcard .qsx-igrp .btn,
        .qtn-app .qsx-headcard .qsx-igrp > div[id*="divd"] { flex: 0 0 auto; }
        @media (min-width: 600px) {
            .qtn-app .qsx-headcard .qsx-head-grid { grid-template-columns: minmax(0, 1fr) minmax(0, 1fr); }
        }
        @media (min-width: 960px) {
            .qtn-app .qsx-headcard .qsx-head-grid { grid-template-columns: minmax(0, 1fr) minmax(0, 1fr) auto; }
        }

        /* ── Bill Reference / Cost Centre / Save As New popups → modern modal cards ── */
        .qtn-app .subgrid, .qtn-app .SaveAsNew {
            position: fixed !important;
            left: 50% !important; top: 50% !important; right: auto !important; bottom: auto !important;
            transform: translate(-50%, -50%);
            z-index: 10000 !important; max-width: 94vw;
        }
        .qtn-app .subgrid::before {
            content: ""; position: fixed; inset: 0;
            background: rgba(15, 23, 42, .45); z-index: -1;
        }
        .qtn-app .subgrid > table.bor_table, .qtn-app .SaveAsNew > table.bor_table {
            background: #ffffff !important; border: none !important;
            border-radius: 14px !important; box-shadow: 0 24px 60px rgba(2, 20, 60, .35) !important;
        }
        .qtn-app .subgrid td.head, .qtn-app .SaveAsNew td.head {
            background: linear-gradient(135deg, #2563eb 0%, #3b82f6 100%) !important;
            color: #fff !important; font-weight: 600; font-size: 15px;
            padding: 13px 20px !important; border: none !important; border-radius: 14px 14px 0 0;
        }

        /* ── Alignment (same rules as Purchase Bill) ───────────────────────── */
        /* Empty status label no longer pushes the right column down a line. */
        .qtn-app .qsx-headcard .qsx-col > .status_lbl:empty { display: none; }
        .qtn-app .qsx-headcard .qsx-col > .status_lbl:not(:empty) { display: block; padding: 4px 0; }

        /* Both columns start at the top of the card. */
        .qtn-app .qsx-headcard .qsx-head-grid { align-items: start; }

        /* Every row the same height with the same divider, so V.No|Ref,
           Voucher Type|BillVouching No (and Narration|GSTIN) sit level. */
        .qtn-app .qsx-headcard .qsx-head-grid .qs-form-row:not(.qs-form-row--top) {
            min-height: 42px;
            align-items: center;
        }
        .qtn-app .qsx-headcard .qsx-head-grid .qsx-topgrid { padding-bottom: 0; margin-bottom: 0; }

        /* All fields end at the same point: 450px after the label column. */
        .qtn-app .qsx-headcard .qsx-col .qsx-topgrid {
            max-width: calc(var(--qs-col-label) + 8px + 450px);
            border-bottom: none;
        }
        .qtn-app .qsx-headcard .qsx-col .qsx-topgrid + .qs-form-row,
        .qtn-app .qsx-headcard .qsx-col .qs-form-row + .qsx-topgrid {
            border-top: 1px solid var(--qs-border-soft);
        }
        .qtn-app .qsx-headcard .qs-form-row__ctrl > select,
        .qtn-app .qsx-headcard .qs-form-row__ctrl > input.txtbox,
        .qtn-app .qsx-headcard .qs-form-row__ctrl > textarea,
        .qtn-app .qsx-headcard .qs-form-row__ctrl > div > input.txtbox {
            width: 100% !important;
            max-width: 450px;
            box-sizing: border-box;
        }
        .qtn-app .qsx-headcard .qs-form-row__ctrl > select { height: 26px; }
        .qtn-app .qsx-headcard .qs-form-row__ctrl > textarea { min-height: 44px; resize: vertical; }

        /* V.No box fills its half; Date label + box + calendar sit at the right
           end of the row (label hugs the box). Same for Cheq.No / Dated. */
        .qtn-app .qsx-headcard .qsx-topgrid > .qs-form-row + .qs-form-row {
            justify-self: end;
            grid-template-columns: auto auto;
        }
        .qtn-app .qsx-headcard .qsx-topgrid > .qs-form-row + .qs-form-row .qsx-igrp { width: auto; }
        .qtn-app .qsx-headcard .qsx-igrp > input[id$="txtDate"],
        .qtn-app .qsx-headcard .qsx-igrp > input[id$="txtDated"] {
            flex: 0 0 150px;
            width: 150px !important;
        }
        .qtn-app .qsx-headcard input.txtbox_disable {
            height: 26px;
            padding: 0 8px;
            box-sizing: border-box;
        }
        .qtn-app .qsx-headcard .qsx-igrp .btn { height: 26px; min-width: 36px; }

        /* "Image Not Required": box and label centred, one space apart. */
        .qtn-app .qsx-headcard .lbl_chk { display: inline-flex; align-items: center; vertical-align: middle; }
        .qtn-app .qsx-headcard .lbl_chk > input[type="checkbox"] { margin: 0 0.4em 0 0; }
        .qtn-app .qsx-headcard .lbl_chk > label { display: inline-flex; align-items: center; line-height: 1; }

        /* Grid Add / Clear: same look as Sales Return (green Add, blue Clear,
           rounded, side by side). Styled by id so the legacy focus class the grid
           swaps in after Add / Reset doesn't change them. */
        .qtn-app #qsxLineBody input[id$="GridView_btnAdd"],
        .qtn-app #qsxLineBody input[id$="GridView_btnUpdate"],
        .qtn-app #qsxLineBody input[id$="SECONDLEVEL_btnClear"] {
            height: 22px !important;
            width: auto !important;
            min-width: 50px;
            padding: 0 12px !important;
            font-family: var(--qs-font) !important;
            font-size: var(--qs-fs-sm) !important;
            font-weight: 600 !important;
            color: #ffffff !important;
            border: none !important;
            border-radius: var(--qs-r-sm) !important;
            background: var(--qs-grad-primary) !important;
            box-shadow: 0 1px 2px rgba(15, 23, 42, .15) !important;
        }
        .qtn-app #qsxLineBody input[id$="GridView_btnAdd"],
        .qtn-app #qsxLineBody input[id$="GridView_btnUpdate"] {
            background: linear-gradient(135deg, #15803d 0%, #16a34a 100%) !important;
        }
        /* Keep the two buttons next to each other with a small gap. */
        .qtn-app #qsxLineBody td:has(> input[id$="GridView_btnAdd"]),
        .qtn-app #qsxLineBody td:has(> input[id$="GridView_btnUpdate"]) {
            text-align: right; padding-right: 3px !important;
        }
        .qtn-app #qsxLineBody td:has(> input[id$="SECONDLEVEL_btnClear"]) {
            text-align: left; padding-left: 3px !important;
        }

        /* Ledger Details grid (title, Add / Clear and the grid) centred in its card. */
        .qtn-app #qsxLineBody [id$="THIRDLEVEL_UpdatePanelSecond"] > table {
            margin-left: auto;
            margin-right: auto;
        }
    </style>

    <br />
    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="~/webservice/VoucherService.asmx"></asp:ServiceReference>
                <asp:ServiceReference Path="~/webservice/SearchList.asmx"></asp:ServiceReference>
            </Services>
        </asp:ScriptManager>


        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <div id="qsxFitRoot"><div class="qsx-page qtn-app">
                <%-- Blue page-header card (matches the Sales Order redesign). The
                     action bar (Save As New / AMDVC / Cheque Print / Manage Image)
                     was moved up here from the old bottom bar. --%>
                <div class="qsx-header">
                    <div class="qsx-header__left">
                        <div class="qsx-header__icon">&#128210;</div>
                        <div>
                            <div class="qs-title">Voucher</div>
                            <div class="qs-subtitle">Finance / Transaction Entry</div>
                        </div>
                    </div>
                    <div class="qsx-header__right">
                        <asp:Panel ID="pnlAMDVC" runat="server">
                            <div class="qsx-header__actions qsx-header__actions--stack">
                                <div class="qsx-header__actions-row">
                                    <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server">
                                        <ContentTemplate>
                                            <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                                <div class="qsx-header__actions-row">
                                    <input id="btnSaveAsNew" runat="server" class="btn" onclick="btnSaveNew();" type="button" value="Save AS New" />
                                    <input id="btnCheqPrint" class="btn" onclick="fnFACheqPrint();" type="button" value="Cheque Print" runat="server" />
                                    <asp:Button ID="BtnManageimg" class="btn" runat="server" Text="Manage Image" OnClientClick="fnManageImage();"></asp:Button>
                                </div>
                            </div>
                        </asp:Panel>
                    </div>
                </div>
                <table class="bor_table" cellspacing="0" cellpadding="0" width="853" align="center"
                    border="0">
                    <tbody>
                        <tr style="display:none;">
                            <td class="head">Voucher
                            </td>
                        </tr>
                        <tr>
                            <td height="20">
                                <asp:UpdatePanel ID="UpdatePanelHidden" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:HiddenField ID="HidBranchId" runat="server" />
                                        <asp:HiddenField ID="hidSessGridClr" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="HIdCostCentre" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidOtherDelete" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidOtherBillRefDelete" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="Hiddisabletxt" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="HidAllowedDbCr" runat="server" />
                                        <asp:HiddenField ID="HidSerialFlag" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="HidSNoSessionAdd" runat="server" />
                                        <asp:HiddenField ID="HidDBCRFlag" runat="server" />
                                        <asp:HiddenField ID="hid_Ref_FA_VoucherID" Value="0" runat="server" />
                                        <asp:HiddenField ID="Hidclearboxes" runat="server" />
                                        <input id="hidid" type="hidden" runat="server" />
                                        <input id="hidDebit" type="hidden" runat="server" />
                                        <input id="hidCredit" type="hidden" runat="server" />
                                        <asp:HiddenField ID="HidParticularSessAdd" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="HidParticular" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="HidclearBillRef" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="HidVoucherTypeID" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="HidFillRefPopUp" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidChequeType" runat="server"></asp:HiddenField>
                                        <asp:UpdatePanel ID="UpdHid" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <input id="hidClosing" type="hidden" runat="server" />
                                                <input id="hidUpDebit" type="hidden" runat="server" />
                                                <input id="hidUpCredit" type="hidden" runat="server" />
                                                <asp:HiddenField ID="hid_RowEdit" runat="server" />
                                                <asp:HiddenField ID="hid_RefRowEdit" runat="server" />
                                                <asp:HiddenField ID="HidCostDbCrAmt" runat="server" />
                                                <asp:HiddenField ID="HidBillRefDbCrAmt" runat="server" />
                                                <asp:HiddenField ID="HidLedgerID" runat="server" />
                                                <asp:HiddenField ID="hidGSTNoFlag" runat="server" />
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                        <input id="hidYear" type="hidden" runat="server" />
                                        <input id="hidDate" type="hidden" runat="server" />
                                        <input id="hiddiv" type="hidden" runat="server" />
                                        <asp:HiddenField ID="hidGridFill" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidSessclr" runat="server"></asp:HiddenField>
                                        <input id="FillGridRet" type="hidden" runat="server" />
                                        <asp:HiddenField ID="hid_GridFormat" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidAccType" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidImage" runat="server" />
                                        <asp:HiddenField ID="hid_ModID" runat="server" />
                                        <asp:HiddenField ID="hidVTypeID" runat="server" />
                                        <asp:HiddenField ID="hidFromAuditFacility" runat="server" />
                                        <%--<asp:HiddenField id="hidStartFin" runat="server"></asp:HiddenField>
<asp:HiddenField id="hidEndFin" runat="server"></asp:HiddenField>--%>
                                        <asp:HiddenField ID="hidupdated" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidRowDel" runat="server" />


                                        <asp:HiddenField ID="hidGUID" runat="Server"></asp:HiddenField>
                                        <%--For Session Handling - VIGNESHKANNAN - 05-Jul-2024--%>
                                        <asp:HiddenField ID="hidSaveNewVoucher" runat="server" />
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <div class="qs-card qs-gap qsx-headcard">
                                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Header Details</div>
                                    <div class="qs-card__body">
                                    <div class="qsx-head-grid">
                                        <!--Left-->
                                        <div class="qsx-col">
                                            <div class="qsx-topgrid">
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">V.No</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:TextBox ID="txtVoucherNo" TabIndex="1" runat="server" Width="100" CssClass="txtbox"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">Date</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:UpdatePanel ID="UpdatePaneldate" runat="server" UpdateMode="Conditional">
                                                            <ContentTemplate>
                                                                <div class="qsx-igrp">
                                                                    <asp:TextBox ID="txtDate" TabIndex="2" runat="server" CssClass="txtbox_disable" Enabled="false" BorderWidth="1px"></asp:TextBox>
                                                                    <div style="position: relative; display: inline-block;" id="divdt" runat="server">
                                                                        <button id="btnDate" class="btn" tabindex="3" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                                                                    </div>
                                                                </div>
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Voucher Type</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:DropDownList ID="cboVoucherType" TabIndex="5" runat="server" Width="261" CssClass="txtbox"></asp:DropDownList>
                                                </div>
                                            </div>
                                        </div>
                                        <!--End Left-->
                                        <!--Right-->
                                        <div class="qsx-col">
                                            <asp:Label ID="lblStatus" runat="server" CssClass="status_lbl"></asp:Label>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Ref</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:TextBox ID="txtRef" TabIndex="4" runat="server" MaxLength="50" Width="258" CssClass="txtbox"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">BillVouching No</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:TextBox ID="txtBillVouching" TabIndex="4" runat="server" MaxLength="50" Width="100" Enabled="false" CssClass="txtbox"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:CheckBox ID="chkImageNotRequired" TabIndex="6" runat="server" Text="Image Not Required" CssClass="lbl_chk" AutoPostBack="true" onclick="fnBtnManageImg();"></asp:CheckBox>
                                                </div>
                                            </div>
                                            <div class="qs-form-row qs-form-row--full" style="display:none;">
                                                <asp:GridView ID="grdCostSummary" runat="server" AutoGenerateColumns="False">
                                                    <RowStyle CssClass="grd_content" />
                                                    <Columns>
                                                        <asp:BoundField DataField="CCDetailID" HeaderText="CCDetailID"><ItemStyle CssClass="pad_width" /></asp:BoundField>
                                                        <asp:BoundField DataField="VoucherID" HeaderText="VoucherID"><ItemStyle CssClass="pad_width" /></asp:BoundField>
                                                        <asp:BoundField DataField="VoucherDetailID" HeaderText="VoucherDetailID"><ItemStyle CssClass="pad_width" /></asp:BoundField>
                                                        <asp:BoundField DataField="LedgerID" HeaderText="LedgerID"><ItemStyle CssClass="pad_width" /></asp:BoundField>
                                                        <asp:BoundField DataField="CostCentreID" HeaderText="CostCentreID"><ItemStyle CssClass="pad_width" /></asp:BoundField>
                                                        <asp:BoundField DataField="CostCentreName" HeaderText="CostCentreName"><ItemStyle CssClass="pad_width" /></asp:BoundField>
                                                        <asp:BoundField DataField="Amount" HeaderText="Amount"><ItemStyle CssClass="pad_width" /></asp:BoundField>
                                                        <asp:BoundField DataField="AllowDeletion" HeaderText="AllowDeletion"><ItemStyle CssClass="pad_width" /></asp:BoundField>
                                                        <asp:BoundField DataField="ICURRENT_AMD" HeaderText="ICURRENT_AMD"><ItemStyle CssClass="pad_width" /></asp:BoundField>
                                                    </Columns>
                                                    <HeaderStyle CssClass="grd_head" />
                                                    <AlternatingRowStyle CssClass="grd_altcolrs" />
                                                </asp:GridView>
                                                <asp:Label ID="lblReconsileDate" runat="server" Text="" CssClass="error_msg"></asp:Label>
                                            </div>
                                        </div>
                                        <!--End Right-->
                                        <!--Image / PDF media column-->
                                        <div class="qsx-head-media">
                                            <table>
                                                <tr>
                                                    <td>
                                                        <asp:UpdatePanel ID="UplImage" runat="server" UpdateMode="Conditional">
                                                            <ContentTemplate>
                                                                <asp:HiddenField ID="hid_Imght" runat="server" />
                                                                <asp:HiddenField ID="hid_ImgWidth" runat="server" />
                                                                <input id="hid_PImgURL" type="hidden" runat="server" />
                                                                <asp:ImageButton ID="ImgBtnItem" CssClass="hiddencol" runat="server" Visible="False" OnClientClick="fnEnlargeView();" ToolTip="Click to Zoom Image"></asp:ImageButton>
                                                                <div class="show-image" id="DivIMG" runat="server" visible="false" style="width: 70px">
                                                                    <img id="Hvrimg" runat="server" style="width: 100%; height: 100%">
                                                                        <asp:ImageButton ID="btnhvrimgdownload" runat="server" CssClass="download" ImageUrl="~/images/downloaded.png" OnClientClick="fnEnlargeSave();" ToolTip="Click here to Download the image" />
                                                                        <asp:ImageButton ID="btnhvrimgview" runat="server" CssClass="preview" ImageUrl="~/images/view.png" OnClientClick="fnEnlargeView();" ToolTip="Click here to view the image" />
                                                                    </img>
                                                                </div>
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                    </td>
                                                    <td>
                                                        <asp:UpdatePanel ID="UpnlPdf" runat="server" UpdateMode="Conditional">
                                                            <ContentTemplate>
                                                                <div class="show-image" id="DivPDF" runat="server" visible="false" style="width: 70px">
                                                                    <img src="../images/download.png" style="width: 100%">
                                                                        <asp:ImageButton ID="btnhvrpdfdownload" runat="server" CssClass="download" ImageUrl="~/images/downloaded.png" OnClientClick="fnpdfdownload();" ToolTip="Click here to Download the pdf" />
                                                                        <asp:ImageButton ID="btnhvrpdfview" runat="server" CssClass="preview" ImageUrl="~/images/view.png" OnClientClick="fnpdfview();" ToolTip="Click here to view the pdf" />
                                                                    </img>
                                                                </div>
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                    </td>
                                                </tr>
                                            </table>
                                        </div>
                                        <!--End media-->
                                    </div><%-- /qsx-head-grid --%>
                                    </div><%-- /qs-card__body --%>
                                </div><%-- /qs-card Header Details --%>
                            </td>
                        </tr>
                        <!--end top-->

                        <!--middle-->
                        <tr>
                            <td>
                                <table class="qsx-gridwrap" cellspacing="0" cellpadding="0" width="853" border="0">
                                    <tbody>
                                        <tr>
                                            <td>
                                                <div class="qs-card qs-gap">
                                                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Line Items</div>
                                                    <div class="qs-card__body" id="qsxLineBody" style="padding: 8px; overflow-x: auto; max-width: 100%;">
                                                        <usrctrl:GRID ID="THIRDLEVEL" runat="server"></usrctrl:GRID>
                                                    </div>
                                                </div>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                        <!--end middle-->
                        <!--bottom-->
                        <tr>
                            <td>
                                <div class="qs-card qs-gap qsx-headcard">
                                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Payment &amp; Narration</div>
                                    <div class="qs-card__body">
                                    <div class="qsx-head-grid">
                                        <!--Left-->
                                        <div class="qsx-col">
                                            <div class="qs-form-row qs-form-row--top">
                                                <div class="qs-form-row__label"><span class="qs-label">Narration</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:TextBox ID="txtNarration" TabIndex="23" runat="server" Width="377" CssClass="txtbox" MaxLength="1000" Height="40" TextMode="MultiLine"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:Button ID="btnOtherInfo" TabIndex="25" runat="server" Width="90" CssClass="btn" Text="Other Info"></asp:Button>
                                                </div>
                                            </div>
                                        </div>
                                        <!--End Left-->
                                        <!--Right-->
                                        <div class="qsx-col">
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><asp:Label ID="lblGSTNo" runat="server" CssClass="qs-label" Text="GSTIN"></asp:Label></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:TextBox ID="txtGSTNo" TabIndex="30" runat="server" MaxLength="15" CssClass="txtbox" Width="257"></asp:TextBox>
                                                </div>
                                            </div>
                                            <asp:Label ID="lblhead" runat="server" CssClass="subhead_voucher1" Text=""></asp:Label>
                                            <asp:Panel ID="divPaid" runat="server">
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><asp:Label ID="lblPaidToCash" runat="server" CssClass="qs-label" Text=""></asp:Label></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:TextBox ID="txtPaidToCash" TabIndex="30" runat="server" CssClass="txtbox" Width="257"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </asp:Panel>
                                            <asp:Panel ID="divPayInfo" runat="server">
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">Cheq Type</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:DropDownList ID="cboChequeType" TabIndex="26" runat="server" Width="261" CssClass="txtbox"></asp:DropDownList>
                                                    </div>
                                                </div>
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><asp:Label ID="lblPaidTo" runat="server" CssClass="qs-label" Text=""></asp:Label></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:UpdatePanel ID="uplPadito" runat="server" UpdateMode="Conditional">
                                                            <ContentTemplate>
                                                                <asp:TextBox ID="txtPaidTo" TabIndex="27" runat="server" Width="257" CssClass="txtbox"></asp:TextBox>
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                    </div>
                                                </div>
                                                <div class="qsx-topgrid">
                                                    <div class="qs-form-row">
                                                        <div class="qs-form-row__label"><span class="qs-label">Cheq.No</span></div>
                                                        <div class="qs-form-row__ctrl">
                                                            <asp:TextBox ID="txtCheqNo" TabIndex="28" runat="server" Width="100" CssClass="txtbox"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="qs-form-row">
                                                        <div class="qs-form-row__label"><span class="qs-label">Dated</span></div>
                                                        <div class="qs-form-row__ctrl">
                                                            <asp:UpdatePanel ID="UpdatePanelDated" runat="server" UpdateMode="Conditional">
                                                                <ContentTemplate>
                                                                    <div class="qsx-igrp">
                                                                        <asp:TextBox ID="txtDated" runat="server" MaxLength="50" CssClass="txtbox_disable" Enabled="false" BorderWidth="1px"></asp:TextBox>
                                                                        <div style="position: relative; display: inline-block;" id="divdate" runat="server">
                                                                            <button id="btnDated" class="btn" tabindex="29" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                                                                        </div>
                                                                    </div>
                                                                </ContentTemplate>
                                                            </asp:UpdatePanel>
                                                        </div>
                                                    </div>
                                                </div>
                                            </asp:Panel>
                                        </div>
                                        <!--End Right-->
                                    </div><%-- /qsx-head-grid --%>
                                    </div><%-- /qs-card__body --%>
                                </div><%-- /qs-card Payment --%>
                            </td>
                        </tr>
                        <!--end bottom-->
                        <!--Otherinfo-->
                        <tr>
                            <td>
                                <table cellspacing="0" cellpadding="0" width="853" border="0">
                                    <tbody>
                                        <tr>
                                            <!--left-->
                                            <td valign="top" width="427"></td>
                                            <!--end left-->
                                            <!--right-->
                                            <td valign="top" width="426"></td>
                                            <!--end right-->
                                        </tr>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                        <!--end otherinfo-->

                        <tr>
                            <td>
                                <asp:UpdatePanel ID="UpnlBillReference" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:Panel ID="pnlBillReference" runat="server" CssClass="subgrid">
                                            <table class="bor_table" cellspacing="0" cellpadding="0" width="400" border="0">
                                                <tbody>
                                                    <tr>
                                                        <td height="10"></td>
                                                    </tr>
                                                    <tr>
                                                        <td class="head">Bill Reference
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:GridView ID="grdBillReference" runat="server" AutoGenerateColumns="False">
                                                                <RowStyle CssClass="grd_content"></RowStyle>
                                                                <Columns>
                                                                    <asp:BoundField DataField="FA_VoucherBRID" HeaderText="FA_VoucherBRID" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:BoundField DataField="VoucherID" HeaderText="VoucherID" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:BoundField DataField="VoucherDetailID" HeaderText="VoucherDetailID" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:TemplateField HeaderText="Ext_VoucherTypeID" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol">
                                                                        <ItemTemplate>
                                                                            <asp:TextBox ID="txtExtVoucherTypeID" runat="server" CssClass="txtbox" Enabled="false"
                                                                                Width="75" TabIndex="0" MaxLength="9"></asp:TextBox>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Ext_VoucherID" HeaderStyle-CssClass="hiddencol" ItemStyle-CssClass="hiddencol">
                                                                        <ItemTemplate>
                                                                            <asp:TextBox ID="txtExtVoucherID" runat="server" CssClass="txtbox" Enabled="false"
                                                                                Width="75" TabIndex="0" MaxLength="9"></asp:TextBox>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:BoundField DataField="LedgerID" HeaderText="LedgerID" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:TemplateField HeaderText="RefAgainst">
                                                                        <ItemTemplate>
                                                                            <asp:DropDownList ID="ddlRefAgainst" runat="server" Width="75" TabIndex="0" OnSelectedIndexChanged="grdBillReference_SelectedIndexChanged"
                                                                                AutoPostBack="true" MaxLength="9">
                                                                                <asp:ListItem Value="1" Text="New"></asp:ListItem>
                                                                                <asp:ListItem Value="2" Text="Exist"></asp:ListItem>
                                                                                <asp:ListItem Value="3" Text="Openings"></asp:ListItem>
                                                                                <asp:ListItem Value="4" Text="Advance"></asp:ListItem>
                                                                            </asp:DropDownList>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="BillReferenceList">
                                                                        <ItemTemplate>
                                                                            <usrctrl:SearchList ID="UsrCtrlBillReference" ValidateJsFn="fnBillReferenceValidation();"
                                                                                runat="server" WebFunctionName="GetParticularsList" WebServiceName="VoucherService"
                                                                                ItemSelectedJsFn="fnBillRefSelected();" TextOnChangeJSFn="fnBillRefchange();"
                                                                                DelayTime="250" ListHeight="0" MaxLength="50" UsrCtrlWidth="150"></usrctrl:SearchList>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="ParticularsID" HeaderStyle-CssClass="hiddencol" ItemStyle-CssClass="hiddencol">
                                                                        <ItemTemplate>
                                                                            <asp:TextBox ID="txtParticularsID" runat="server" CssClass="txtbox" Enabled="false"
                                                                                Width="75" TabIndex="0" MaxLength="9"></asp:TextBox>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="ParticularsName" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol">
                                                                        <ItemTemplate>
                                                                            <asp:TextBox ID="txtParticularsName" runat="server" CssClass="txtbox" Width="150"
                                                                                Enabled="false" TabIndex="0" MaxLength="50"></asp:TextBox>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Amount">
                                                                        <ItemTemplate>
                                                                            <asp:TextBox ID="txtAmount" runat="server" CssClass="txtbox" Width="75" onkeypress="return PrecessKeyDecimal(this,event)"
                                                                                TabIndex="0" MaxLength="9"></asp:TextBox>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:BoundField DataField="AllowDeletion" HeaderText="AllowDeletion" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:BoundField DataField="ICURRENT_AMD" HeaderText="ICURRENT_AMD" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:TemplateField HeaderText="New">
                                                                        <ItemTemplate>
                                                                            <asp:Button ID="btnNew" CssClass="btn" CommandName="ADD" OnClientClick="return fnBillRefAddValidation();"
                                                                                runat="server" Text="New" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:CommandField ShowDeleteButton="true" HeaderText="Delete"></asp:CommandField>
                                                                </Columns>
                                                                <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                                                <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                                            </asp:GridView>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td height="15"></td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <table cellspacing="0" cellpadding="0" width="120" align="center" border="0">
                                                                <tbody>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:Button ID="btnAddBill" runat="server" Text="Add" CssClass="btn" Width="55" OnClientClick="fnBillRefGridAdd();"></asp:Button>
                                                                        </td>
                                                                        <td>
                                                                            <input id="btnClearBill" class="btn" onclick="fnBillRefGridClear();" type="button"
                                                                                value="Clear" runat="server" width="55" />
                                                                        </td>
                                                                    </tr>
                                                                </tbody>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td align="center">
                                                            <asp:Label ID="lblRefErrMsg" class="error_msg" runat="server"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td height="10"></td>
                                                    </tr>
                                                </tbody>
                                            </table>
                                        </asp:Panel>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>

                        <tr>
                            <td>
                                <asp:UpdatePanel ID="UpnlCostCentre" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:Panel ID="pnlCostCentre" runat="server" CssClass="subgrid">
                                            <table class="bor_table" cellspacing="0" cellpadding="0" width="400" border="0">
                                                <tbody>
                                                    <tr>
                                                        <td height="10"></td>
                                                    </tr>
                                                    <tr>
                                                        <td class="head">Cost Centre
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:GridView ID="grdCostCentre" runat="server" AutoGenerateColumns="False">
                                                                <RowStyle CssClass="grd_content"></RowStyle>
                                                                <Columns>
                                                                    <asp:BoundField DataField="CCDetailID" HeaderText="CCDetailID" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:BoundField DataField="VoucherID" HeaderText="VoucherID" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:BoundField DataField="VoucherDetailID" HeaderText="VoucherDetailID" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:BoundField DataField="LedgerID" HeaderText="LedgerID" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:TemplateField HeaderText="CostCentreID" HeaderStyle-CssClass="hiddencol" ItemStyle-CssClass="hiddencol">
                                                                        <ItemTemplate>
                                                                            <asp:TextBox ID="txtCostCentreID" runat="server" CssClass="txtbox" Enabled="false"
                                                                                Width="75" TabIndex="0" MaxLength="9" HeaderStyle-CssClass="hiddencol" ItemStyle-CssClass="hiddencol"></asp:TextBox>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="CostCentreList">
                                                                        <ItemTemplate>
                                                                            <usrctrl:SearchList ID="UsrCtrlCostCentre" ValidateJsFn="fnCostCentreValidation();"
                                                                                runat="server" WebFunctionName="GetCostCentreSearchWOGroup" WebServiceName="SearchList"
                                                                                ItemSelectedJsFn="fnCostCentreselected();" TextOnChangeJSFn="fnCostCentrechange();"
                                                                                DelayTime="250" ListHeight="170" MaxLength="50" UsrCtrlWidth="150"></usrctrl:SearchList>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="CostCentreName">
                                                                        <ItemTemplate>
                                                                            <asp:TextBox ID="txtCostCentre" runat="server" CssClass="txtbox" Width="150" Enabled="false"
                                                                                TabIndex="0" MaxLength="50"></asp:TextBox>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Amount">
                                                                        <ItemTemplate>
                                                                            <asp:TextBox ID="txtAmount" runat="server" CssClass="txtbox" Width="75" onkeypress="return PrecessKeyDecimal(this,event)"
                                                                                TabIndex="0" MaxLength="9"></asp:TextBox>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:BoundField DataField="AllowDeletion" HeaderText="AllowDeletion" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:BoundField DataField="ICURRENT_AMD" HeaderText="ICURRENT_AMD" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:TemplateField HeaderText="New">
                                                                        <ItemTemplate>
                                                                            <asp:Button ID="btnNew" CssClass="btn" CommandName="ADD" OnClientClick="return fnSubGridAddValidation();"
                                                                                runat="server" Text="New" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:CommandField ShowDeleteButton="true" HeaderText="Delete"></asp:CommandField>
                                                                </Columns>
                                                                <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                                                <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                                            </asp:GridView>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td height="15"></td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <table cellspacing="0" cellpadding="0" width="120" align="center" border="0">
                                                                <tbody>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:Button ID="btnSave" runat="server" Text="Add" CssClass="btn" Width="55" OnClientClick="fnSubGridAdd();"></asp:Button>
                                                                        </td>
                                                                        <td>
                                                                            <input id="btnClear" class="btn" onclick="fnSubGridClear();" type="button" value="Clear"
                                                                                runat="server" width="55" />
                                                                        </td>
                                                                    </tr>
                                                                </tbody>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td align="center">
                                                            <asp:Label ID="lblQtyErrMsg" class="error_msg" runat="server"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td height="10"></td>
                                                    </tr>
                                                </tbody>
                                            </table>
                                        </asp:Panel>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td height="10"></td>
                        </tr>
                        <tr>
                            <td align="center">
                                <asp:UpdatePanel ID="UpnlBillRefSummary" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:Panel ID="pnlBillRefSummary" runat="server">
                                            <asp:GridView ID="grdBillRefSummary" runat="server" AutoGenerateColumns="False">
                                                <RowStyle CssClass="grd_content"></RowStyle>
                                                <Columns>
                                                    <asp:BoundField DataField="FA_VoucherBRID" HeaderText="FA_VoucherBRID" HeaderStyle-CssClass="hiddencol">
                                                        <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="VoucherID" HeaderText="VoucherID" HeaderStyle-CssClass="hiddencol">
                                                        <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="VoucherDetailID" HeaderText="VoucherDetailID" HeaderStyle-CssClass="hiddencol">
                                                        <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="Ext_VoucherTypeID" HeaderText="Ext_VoucherTypeID" HeaderStyle-CssClass="hiddencol">
                                                        <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="Ext_VoucherID" HeaderText="Ext_VoucherID" HeaderStyle-CssClass="hiddencol">
                                                        <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="LedgerID" HeaderText="LedgerID" HeaderStyle-CssClass="hiddencol">
                                                        <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="FA_RefAgainst" HeaderText="RefAgainst" HeaderStyle-CssClass="hiddencol">
                                                        <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="ParticularsID" HeaderText="ParticularsID" HeaderStyle-CssClass="hiddencol">
                                                        <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="ParticularsName" HeaderText="Particulars Name">
                                                        <ItemStyle CssClass="pad_width"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="Amount" HeaderText="Amount">
                                                        <ItemStyle CssClass="pad_width"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="AllowDeletion" HeaderText="AllowDeletion" HeaderStyle-CssClass="hiddencol">
                                                        <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="ICURRENT_AMD" HeaderText="ICURRENT_AMD" HeaderStyle-CssClass="hiddencol">
                                                        <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                    </asp:BoundField>
                                                </Columns>
                                                <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                                <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                            </asp:GridView>
                                        </asp:Panel>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td height="10"></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:UpdatePanel ID="UpnlCstCentSummary" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:Panel ID="pnlCstCentSummary" runat="server" CssClass="hiddencol">
                                        </asp:Panel>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td height="5"></td>
                        </tr>
                        <tr>
                            <td>
                                <div class="fullscreenfadeSaveAsNew" style="display: none; overflow-y: scroll;">
                                    <div id="SaveAsNew">
                                        <asp:Panel ID="pnlSaveAsNew" runat="server" CssClass="SaveAsNew">
                                            <table border="0" class="bor_table" align="center" width="250px" cellpadding="0" cellspacing="0">
                                                <tbody>
                                                    <tr align="center">
                                                        <td class="head">Save As New
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td height="20"></td>
                                                    </tr>
                                                    <tr align="center">
                                                        <td>
                                                            <table border="0" align="center" cellpadding="0" cellspacing="0">
                                                                <tr>
                                                                    <td>
                                                                        <table>
                                                                            <tr>
                                                                                <%--<td>
                                                                                    <asp:TextBox ID="txtSaveAsNewDate" TabIndex="2" runat="server" MaxLength="50" CssClass="txtbox_disable"
                                                                                        Enabled="false" BorderWidth="1px"></asp:TextBox>&nbsp;
                                                                                </td>
                                                                                <td style="padding-bottom: 20px;">
                                                                                    <div style="position: absolute" id="div1" runat="server">
                                                                                        <button id="btnSaveAsNewDate" class="btn" tabindex="3" type="reset" causesvalidation="false">
                                                                                            ...</button>
                                                                                    </div>
                                                                                </td>--%>
                                                                                <td class="lbl" width="50">Date
                                                                                </td>
                                                                                <td>
                                                                                    <dx:ASPxDateEdit ID="txtSaveAsNewDate" runat="server" Width="100px" ClientInstanceName="txtSaveAsNewDate"
                                                                                        AllowUserInput="false" EditFormatString="dd-MMM-yyyy" EditFormat="Custom">
                                                                                    </dx:ASPxDateEdit>
                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td height="15"></td>
                                                    </tr>
                                                    <tr align="center">
                                                        <td>
                                                            <table border="0" align="center" cellpadding="0" cellspacing="0">
                                                                <tr>
                                                                    <td>
                                                                        <input id="btnOkSaveAsNew" class="btn" onclick="fnSaveAsNew();" type="button" value="OK"
                                                                            runat="server" />
                                                                        <input id="btnCancelSaveAsNew" class="btn" onclick="fnCancel();" type="button" value="Cancel"
                                                                            runat="server" />
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td height="15"></td>
                                                    </tr>
                                                </tbody>
                                            </table>
                                        </asp:Panel>
                                    </div>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td height="5"></td>
                        </tr>
                    </tbody>
                </table>
                </div></div><%-- /qsx-page /qsxFitRoot --%>
            </ContentTemplate>
        </asp:UpdatePanel>


    </div>
    <br />
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    <usrctrl:SubIdeaGrid ID="IdeaCostCentre" runat="server" />
    <usrctrl:IdeaBillRefGrid ID="BillReferenceGrid" runat="server" />
</asp:Content>
