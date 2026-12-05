<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" EnableEventValidation="false"
    CodeFile="Customer.aspx.vb" Inherits="Masters_Customer" Title="Customer" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register TagPrefix="usrctrl" TagName="communicationdetails" Src="~/Usr_Ctrl/communicationdetails.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Master.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register Assembly="System.Web, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a" Namespace="System.Web.UI" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='JavaScript' src="../js/Customer.js?v=6.9.1" type='text/javascript'></script>

    <script language='JavaScript' src="../js/ideavalidation.js" type='text/javascript'></script>

    <script language='JavaScript' src="../js/UsrCtrl.js" type='text/javascript'></script>

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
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

    <!-- Redesign: same look as Masters/Company.aspx (qsx header + cards).
         Original markup: Customer.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <style type="text/css">
        .qtn-app .qsx-cust-card { max-width: 1480px; margin-left: auto; margin-right: auto; }
        /* tabs fill the card so the Customer Property Details table stays inside it */
        .qtn-app .qsx-cust-card .ajax__tab_xp { width: 100% !important; box-sizing: border-box; }
        .qtn-app .qsx-cust-card .ajax__tab_body { overflow-x: auto; box-sizing: border-box; }
        /* left column (Name + Communication Details): drop the 35px indent so the
           boxes line up under Name; gap before Customer Match */
        .qtn-app .qsx-cust-card td[style*="padding-left: 35px"] { padding-left: 0 !important; }
        .qtn-app .qsx-cust-card td[width="400"][valign="top"] { padding-left: 48px !important; }
        .qtn-app .qsx-cust-card > .qs-card__body { padding: 12px 18px 18px; }
        .qtn-app table.qsx-cust-main { width: 100% !important; border-collapse: collapse; }
        .qtn-app table.qsx-cust-main table[width="900"] { margin-left: auto; margin-right: auto; }

        /* labels: same as .qs-label */
        .qtn-app .qsx-cust-card td.lbl, .qtn-app .qsx-cust-card span.lbl, .qtn-app .qsx-cust-card td.lbl span,
        .qtn-app .qsx-cust-card td.lbl_chk, .qtn-app .qsx-cust-card .lbl_property {
            font-family: var(--qs-font); font-size: var(--qs-fs-sm); font-weight: 600; color: var(--qs-text-label);
        }
        .qtn-app .qsx-cust-card td.lbl { text-align: right; padding-right: var(--qs-gap-sm) !important; white-space: nowrap; }
        .qtn-app .qsx-cust-card .lblchkbox label, .qtn-app .qsx-cust-card .lbl_chk label {
            font-family: var(--qs-font); font-size: var(--qs-fs-sm); font-weight: 600; color: var(--qs-text-label); margin-left: 4px;
        }
        .qtn-app .qsx-cust-card input[type="checkbox"] { accent-color: #24598c; vertical-align: middle; }
        .qtn-app .qsx-cust-card table[width="500"] > tbody > tr > td,
        .qtn-app .qsx-cust-card table[width="400"] > tbody > tr > td { padding-top: 3px; padding-bottom: 3px; }

        /* section titles (Registration / Approval Details): same as Company */
        .qtn-app .qsx-cust-card td.subhead_communication, .qtn-app .qsx-cust-card td.subhead_item {
            font-family: var(--qs-font); font-size: 12px !important; font-weight: 700; letter-spacing: .04em;
            text-transform: uppercase; color: #24598c !important; background: none !important;
            border-bottom: 1px solid #d6e2ee; padding-top: 14px !important; padding-bottom: 6px !important; text-align: left;
        }

        /* Communication Details user control: label | control rows, like Company */
        .qtn-app .qsx-cust-comm { --qs-col-label: 100px; }
        .qtn-app .qsx-cust-comm > table, .qtn-app .qsx-cust-comm > table > tbody { display: block; width: 100% !important; }
        .qtn-app .qsx-cust-comm tr:not(:has(> td.lbl)):not(:has(td.subhead_communication)) { display: none; }
        .qtn-app .qsx-cust-comm tr:has(> td.lbl) {
            display: grid; grid-template-columns: var(--qsx-cust-cols); width: max-content;
            column-gap: 8px; align-items: center; min-height: 34px;
        }
        .qtn-app .qsx-cust-comm td { display: block; padding: 0 !important; width: auto !important; min-width: 0; }
        .qtn-app .qsx-cust-comm td[colspan="3"] { grid-column: 2 / -1; }
        .qtn-app .qsx-cust-comm td.lbl { padding-right: 0 !important; background: none !important; }
        .qtn-app .qsx-cust-comm td.lbl[align="right"] { padding-left: 12px !important; }
        .qtn-app .qsx-cust-comm input[type="text"] { width: 100% !important; height: 26px; box-sizing: border-box; }
        /* Communication Details title on its own line above Address1 */
        .qtn-app .qsx-cust-comm tr:has(td.subhead_communication) { display: block; margin: 0 0 6px; }
        .qtn-app .qsx-cust-comm td.subhead_communication { display: block; padding: 4px 0 6px !important; }
        /* no spacer row between Name and the Communication Details title */
        .qtn-app .qsx-cust-card tr:has(> td[height="10"]:only-child):has(+ tr .qsx-cust-comm) { display: none; }
        .qtn-app .qsx-cust-comm input.txtbox_name {
            font-family: var(--qs-font); font-size: var(--qs-fs-sm); color: var(--qs-text);
            background: var(--qs-surface-raised); border: 1.5px solid var(--qs-border); border-radius: var(--qs-r-sm);
            box-shadow: var(--qs-shadow-inset); outline: none; padding: 0 8px; height: 26px; box-sizing: border-box;
        }
        .qtn-app .qsx-cust-comm input.txtbox_name:focus { border-color: var(--qs-accent); box-shadow: var(--qs-focus-ring), var(--qs-shadow-inset); }

        /* Customer Match / GST No Match lists */
        .qtn-app .qsx-cust-card select[id$="CustListBox"], .qtn-app .qsx-cust-card select[id$="GSTINListBox"] {
            border: 1.5px solid var(--qs-border); border-radius: var(--qs-r-sm); background: #f7fafd;
            font-family: var(--qs-font); font-size: 12px; color: var(--qs-text); padding: 4px; box-sizing: border-box;
        }
        .qtn-app .qsx-cust-card div[id$="Panel4"], .qtn-app .qsx-cust-card div[id$="pnlGSTNo"] { border-radius: var(--qs-r-sm); }

        /* Contact Details grid: steel-blue header like the other grids */
        .qtn-app .qsx-cust-card .lbl_gridHeading { font-family: var(--qs-font); font-size: 12px; font-weight: 700; letter-spacing: .04em; color: #24598c; text-transform: uppercase; }
        .qtn-app .qsx-cust-card .grd_head, .qtn-app .qsx-cust-card .grd_head td, .qtn-app .qsx-cust-card .grd_head th {
            background: #24598c !important; background-image: none !important; color: #fff !important; border-color: #3a6d9e !important;
            font-family: var(--qs-font); font-size: 12px; font-weight: 600;
        }
        .qtn-app .qsx-cust-card .grd_content > td { background: #fff; }
        .qtn-app .qsx-cust-card .grd_altcolrs > td { background: #e8f1fb; }
        /* Registration / Approval Details grid */
        .qtn-app .qsx-cust-card { --qsx-cust-cols: 100px 160px 66px 160px; }
        .qtn-app .qsx-cust-reg { display: grid; grid-template-columns: minmax(0, 1.35fr) minmax(0, 1fr); gap: 0 48px; align-items: start; padding: 0; }
        @media (max-width: 1100px) { .qtn-app .qsx-cust-reg { grid-template-columns: minmax(0, 1fr); } }
        .qtn-app .qsx-cust-sub {
            display: flex; align-items: center; gap: 8px; margin: 10px 0 8px;
            font-family: var(--qs-font); font-size: 12px; font-weight: 700; letter-spacing: .04em; text-transform: uppercase; color: #24598c;
        }
        .qtn-app .qsx-cust-sub::after { content: ""; flex: 1 1 auto; height: 1px; background: #d6e2ee; }
        .qtn-app .qsx-cr-grid {
            display: grid; grid-template-columns: var(--qsx-cust-cols);
            column-gap: 10px; row-gap: 8px; align-items: center;
        }
        .qtn-app .qsx-cr-grid.qsx-cr-grid2 { grid-template-columns: 120px minmax(0, 1fr); margin-bottom: 8px; }
        /* Is Approved? sits in the label column on one line */
        .qtn-app .qsx-cr-chkl { display: flex; justify-content: flex-end; white-space: nowrap; }
        .qtn-app .qsx-cust-card .lblchkbox, .qtn-app .qsx-cust-card .lbl_chk { white-space: nowrap; }
        .qtn-app .qsx-cr-row { display: contents; }
        .qtn-app .qsx-cr-span3 { grid-column: 2 / -1; }
        .qtn-app .qsx-cr-l, .qtn-app .qsx-cr-l span, .qtn-app .qsx-cr-inl {
            font-family: var(--qs-font); font-size: var(--qs-fs-sm); font-weight: 600; color: var(--qs-text-label);
        }
        .qtn-app .qsx-cr-l { text-align: right; line-height: 1.25; }
        .qtn-app .qsx-cr-ltop { align-self: start; padding-top: 4px; }
        .qtn-app .qsx-cr-c { min-width: 0; display: flex; align-items: center; gap: 8px; min-height: 28px; }
        .qtn-app .qsx-cr-c input[type="text"], .qtn-app .qsx-cr-c select { width: 100% !important; max-width: 240px; height: 26px; box-sizing: border-box; }
        .qtn-app .qsx-cr-c div[id$="UpGstBill"], .qtn-app .qsx-cr-c div[id$="upLedgerGroup"] { width: 100%; }
        .qtn-app .qsx-cr-pair input[type="text"] { max-width: 220px; flex: 1 1 0; }
        .qtn-app .qsx-cr-pair > span, .qtn-app .qsx-cr-unit > span { color: #64748b; }
        .qtn-app .qsx-cr-unit > span.qsx-cr-inl { color: var(--qs-text-label); }  /* "Date" is a label, not a unit mark */
        .qtn-app .qsx-cr-unit input[type="text"] { flex: 1 1 auto; max-width: 160px; }
        .qtn-app .qsx-cr-unit input[type="submit"], .qtn-app .qsx-cr-unit .btn { flex: 0 0 auto; }
        .qtn-app .qsx-cr-c div[id$="divdt"] { display: inline-flex; }
        .qtn-app .qsx-cr-checks { gap: 18px; flex-wrap: wrap; }
        .qtn-app .qsx-cr-inl { margin-left: 10px; }
        .qtn-app .qsx-cust-apcol div[id$="PanelApproval"] { display: block !important; }
        .qtn-app .qsx-cust-apcol div[id$="PanelApproval"][style*="none"] { display: none !important; }
        .qtn-app .qsx-cust-apcol div[id$="pnlGSTNo"] { width: 100% !important; max-width: 400px; }
        .qtn-app .qsx-cust-apcol select[id$="GSTINListBox"] { width: 100% !important; }
        .qtn-app .qsx-cr-c input[type="text"], .qtn-app .qsx-cr-c select { max-width: none !important; }
        /* GST No: box uses the full column, Validate sits after it at the same height */
        .qtn-app .qsx-cr-c:has([id$="btnGSTValid"]) { overflow: visible; }
        .qtn-app .qsx-cr-c input[id$="txt_GSTNo"] { flex: 0 0 auto; width: 160px !important; }
        .qtn-app .qsx-cr-c input[id$="btnGSTValid"] { height: 26px !important; padding: 0 12px !important; line-height: 24px; box-sizing: border-box; flex: 0 0 auto; margin: 0 !important; }
        /* GST Bill Type / Ledger Group: inline Height="20" -> same height as Branch / Country */
        .qtn-app .qsx-cr-c select[id$="DDLGSTBillType"], .qtn-app .qsx-cr-c select[id$="DDLLedgerGroup"], .qtn-app .qsx-cr-c select[id$="DDLKindAttention"] { height: 26px !important; }
        .qtn-app .qsx-cr-c select[id$="DDLKindAttention"] { width: 140px !important; }
        /* a little space between Kind Attention (last row) and the bottom of the form */
        .qtn-app .qsx-cr-c:has(select[id$="DDLKindAttention"]),
        .qtn-app .qsx-cr-c:has(select[id$="DDLKindAttention"]) ~ * { margin-bottom: 16px; }
        .qtn-app .qsx-cr-l:has(+ .qsx-cr-c select[id$="DDLKindAttention"]) { margin-bottom: 16px; }
        .qtn-app .qsx-cr-checks { flex-wrap: nowrap !important; white-space: nowrap; }
        /* wider last column (State / PAN No / GST No / Ledger Group reach the marked line);
           Discount, App From and TIN / CST keep their own widths */
        .qtn-app .qsx-cr-grid:not(.qsx-cr-grid2) { grid-template-columns: 100px 160px 66px 195px; }
        .qtn-app .qsx-cr-pair { max-width: 406px; }
        .qtn-app .qsx-cr-c input[id$="txtDiscount"] { flex: 0 0 auto; width: 85px !important; max-width: 85px !important; }
        .qtn-app .qsx-cr-c input[id$="txtAppliedFromDate"] { flex: 0 0 auto; width: 160px !important; }
        .qtn-app .qsx-cr-c input[id$="txt_GSTNo"] { flex: 1 1 auto !important; width: auto !important; min-width: 0; }
        /* Approval Details closer to Registration (registration column sized to its fields) */
        .qtn-app .qsx-cust-reg { grid-template-columns: max-content minmax(0, 1fr); gap: 0 48px; }
        .qtn-app .qsx-cust-apcol .qsx-cr-l { text-align: right; justify-content: flex-end; }
        .qtn-app .qsx-cust-apcol .qsx-cr-c input[type="text"] { flex: 0 0 auto; width: 180px !important; max-width: 180px !important; }
        .qtn-app .qsx-cust-apcol .qsx-cr-c input[id$="txtApprovedDate"] { width: 138px !important; max-width: 138px !important; }
        .qtn-app .qsx-cust-apcol .qsx-cr-inl { margin-left: 0; }
        /* less space between the card title and the tabs: the first row only holds hidden fields */
        .qtn-app table.qsx-cust-main > tbody > tr:first-child > td { height: 0 !important; padding: 0 !important; line-height: 0; }
        .qtn-app .qsx-cust-card > .qs-card__body { padding-top: 8px; }
        /* gap between the tab strip and the tab body */
        .qtn-app .qsx-cust-card .ajax__tab_xp .ajax__tab_header { margin-bottom: 8px !important; }
        /* Communication Details title styled like Registration Details (line after the text) */
        .qtn-app .qsx-cust-comm td.subhead_communication {
            display: flex !important; align-items: center; gap: 8px; border-bottom: 0 !important;
            margin: 10px 0 8px; padding: 0 !important;
        }
        .qtn-app .qsx-cust-comm td.subhead_communication::after { content: ""; flex: 1 1 auto; height: 1px; background: #d6e2ee; }
        .qtn-app .qsx-cust-comm tr:has(td.subhead_communication) { margin: 0; }
        .qtn-app .qsx-cust-comm tr:has(> td.lbl) { min-height: 26px; margin-bottom: 8px; }
        /* smaller GST No Match box */
        .qtn-app .qsx-cust-apcol div[id$="pnlGSTNo"] { width: 265px !important; max-width: 265px; height: 195px !important; }
        /* like Customer Match: list 20px wider than its box, so the box shows its scroll bars */
        .qtn-app .qsx-cust-apcol div[id$="pnlGSTNo"] { overflow: auto !important; }
        .qtn-app .qsx-cust-apcol select[id$="GSTINListBox"] { width: 285px !important; max-width: none !important; height: 195px !important; }
        /* -- Customer Property Details: Properties block like Item's Attributes block --
           The script shows each row with display:table-cell; with no <br/> between them the rows
           sat side by side. Force them to stack, one row per property. */
        .qtn-app .qsx-cust-card div[id*="_pnlProperty"][style*="table-cell"],
        .qtn-app .qsx-cust-card div[id*="_pnlProperty"][style*="block"] { display: block !important; width: 100% !important; }
        .qtn-app .qsx-cust-card div[id*="_pnlspace"][style*="table-cell"],
        .qtn-app .qsx-cust-card div[id*="_pnlspace"][style*="block"] { display: block !important; height: 6px; overflow: hidden; }
        .qtn-app .qsx-cust-card div[id*="_pnlspace"] td { height: 6px !important; }

        /* the box: 440px, centred, steel-blue title bar, rounded white panel */
        .qtn-app .qsx-cust-card table:has(> tbody > tr > td.subhead_item) {
            width: 516px !important; margin: 18px 0 0 15px !important; border-collapse: separate; border-spacing: 0;  /* left edge unchanged, right edge extended */
        }
        .qtn-app .qsx-cust-card td.subhead_item {
            background: #24598c !important; background-image: none !important; color: #fff !important;
            font-family: var(--qs-font); font-size: 12px !important; font-weight: 700; letter-spacing: .05em; text-transform: uppercase;
            padding: 8px 14px !important; border: 0 !important; border-radius: 10px 10px 0 0; height: auto !important;
        }
        .qtn-app .qsx-cust-card table#TABLE1 {
            width: 100% !important; border: 1px solid #d6e2ee !important; border-top: 0 !important; border-radius: 0 0 10px 10px;
            background: #fff; min-height: 220px; box-shadow: 0 1px 2px rgba(15, 23, 42, .04);
        }
        .qtn-app .qsx-cust-card table#TABLE1 > tbody > tr > td { padding: 14px 10px !important; vertical-align: top; }

        /* each row: indent | label (right) | field | [hint] */
        .qtn-app .qsx-cust-card div[id*="_pnlProperty"] > table { table-layout: fixed; width: 100% !important; }
        .qtn-app .qsx-cust-card div[id*="_pnlProperty"] > table td { padding: 0 !important; vertical-align: middle; height: 34px; }
        .qtn-app .qsx-cust-card div[id*="_pnlProperty"] > table td:nth-child(1) { width: 4px !important; }
        .qtn-app .qsx-cust-card div[id*="_pnlProperty"] > table td:nth-child(2) {
            width: 120px !important; text-align: right !important; padding-right: 16px !important; white-space: normal; line-height: 1.25;
        }
        .qtn-app .qsx-cust-card div[id*="_pnlProperty"] > table td:nth-child(3) { width: 212px !important; }
        .qtn-app .qsx-cust-card div[id*="_pnlProperty"] > table td:nth-child(4) { padding-left: 8px !important; font-size: 11px; line-height: 1.2; }
        .qtn-app .qsx-cust-card div[id*="_pnlProperty"] > table td:nth-child(n+5) { width: 0 !important; }
        .qtn-app .qsx-cust-card div[id*="_pnlProperty"] select.txtbox,
        .qtn-app .qsx-cust-card div[id*="_pnlProperty"] input.txtbox { width: 200px !important; max-width: 200px !important; height: 26px; box-sizing: border-box; margin: 0; }
        .qtn-app .qsx-cust-card div[id*="_pnlProperty"] .lbl_property { font-family: var(--qs-font); font-size: var(--qs-fs-sm); font-weight: 700; color: var(--qs-text); text-transform: uppercase; }
        .qtn-app .qsx-cust-card div[id*="_pnlProperty"] .lbl_property1 { font-family: var(--qs-font); color: var(--qs-text-label); }
    </style>

    <br />
    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/CustomerService.asmx" />
        </Services>
        <Scripts>
            <%-- <asp:ScriptReference Path="~/js/Customer.js?v=1.1"></asp:ScriptReference>
            <asp:ScriptReference Path="~/js/ideavalidation.js"></asp:ScriptReference>--%>
        </Scripts>
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" UpdateMode="Conditional" ChildrenAsTriggers="false"
        runat="server">
        <ContentTemplate>
            <div id="qsxFitRoot">
            <div class="qsx-page qtn-app">
                <div class="qsx-header">
                    <div class="qsx-header__left">
                        <div class="qsx-header__icon">&#128101;</div>
                        <div>
                            <div class="qs-title">Customer</div>
                            <div class="qs-subtitle">Masters</div>
                        </div>
                    </div>
                    <div class="qsx-header__right">
                        <div class="qsx-header__actions">
                            <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                            <asp:Button ID="BtnManageimg" class="btn" runat="server" Text="Manage Image" OnClientClick="return fnManageImage();"></asp:Button>
                        </div>
                    </div>
                </div>

                <div class="qs-card qs-gap qsx-cust-card">
                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Customer Details</div>
                    <div class="qs-card__body">
            <table class="qsx-cust-main" cellspacing="0" cellpadding="0" border="0">
                <tbody>
                    <tr>
                        <td height="20">
                            <asp:UpdatePanel ID="pnlHidden" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:HiddenField ID="hidImage" runat="server" />
                                    <input id="hid_id" type="hidden" runat="server" />
                                    <input id="hidpopup" type="hidden" runat="server" />
                                    <input id="hid_CurrentBranch" type="hidden" runat="server" />
                                    <input id="HidOnlineBranch" type="hidden" runat="server" />
                                    <asp:HiddenField ID="HiddenSecondLevel" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidSessclr" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidIndexValue" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidValueChange" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hid_DefaultValue" runat="Server"></asp:HiddenField>
                                    <input id="hid_propertyData" type="hidden" runat="server" />
                                    <input id="Hidden1" type="hidden" name="hidden" runat="server" />
                                    <input id="hid_attributeData" type="hidden" runat="server" />
                                    <input id="h_PropIds" type="hidden" runat="server" />
                                    <input id="h_PropIds2" type="hidden" runat="server" />
                                    <%--New Customer Approval Shajudheen 11-Dec-2013--%>
                                    <asp:HiddenField ID="hid_ExeName" runat="server" />
                                    <asp:HiddenField ID="hid_ExeID" runat="server" />
                                    <asp:HiddenField ID="hidAppUser" runat="server" />
                                    <asp:HiddenField ID="hidDate" runat="server" />
                                    <asp:HiddenField ID="hidApprovalFlag" runat="server" />
                                    <asp:HiddenField ID="hidBtnEvtFlag" runat="server" />
                                    <asp:HiddenField ID="hidUserApproval" runat="server" />
                                    <%--New Customer Approval Shajudheen 11-Dec-2013--%>
                                    <asp:HiddenField ID="hid_Imght" runat="server" />
                                    <asp:HiddenField ID="hid_ImgWidth" runat="server" />
                                    <input id="hid_ModID" type="hidden" runat="server" />
                                    <input id="hid_PImgURL" type="hidden" runat="server" />
                                    <asp:HiddenField ID="hidIsValidGST" runat="Server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidStateCode" runat="Server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidGSTValidationError" runat="Server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidcountryChange" runat="server" />
                                    <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table cellspacing="0" cellpadding="0" width="900" border="0">
                                <tbody>
                                    <tr>
                                        <td>
                                            <div>
                                                <ajaxToolkit:TabContainer ID="Tabs" runat="server" OnClientActiveTabChanged="SaveActiveTabIndex" ScrollBars="Vertical">
                                                    <ajaxToolkit:TabPanel runat="Server" CssClass="bor_table" Height="100%" ID="Panel1"
                                                        OnClientClick="PanelClick" ScrollBars="Vertical" HeaderText="Customer Details">
                                                        <ContentTemplate>
                                                            <table border="0" cellpadding="0" cssclass="bor_table" cellspacing="0" width="900">
                                                                <tr>
                                                                    <td>
                                                                        <table border="0" cellpadding="0" cellspacing="0" width="900">
                                                                            <tr>
                                                                                <td width="500" valign="top">
                                                                                    <table border="0" cellpadding="0" cellspacing="0" width="500">
                                                                                        <tr>
                                                                                            <td height="20"></td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td class="lbl" width="100">Name
                                                                                            </td>
                                                                                            <td width="255">
                                                                                                <asp:TextBox ID="txtName" runat="server" MaxLength="90" onkeyup="CustomerOnchange()"
                                                                                                    CssClass="txtbox" Width="250" TabIndex="1"></asp:TextBox>
                                                                                            </td>
                                                                                            <td width="75">
                                                                                                <asp:TextBox ID="txtCustomerId" runat="server" CssClass="txtbox_bold" Width="73"
                                                                                                    Enabled="false"></asp:TextBox>
                                                                                            </td>
                                                                                            <td width="70">
                                                                                                <div id="divActive" runat="server">
                                                                                                    <asp:CheckBox ID="chkActive" runat="server" CssClass="lblchkbox" Text="Active?" Enabled="false"
                                                                                                        Visible="false" TabIndex="2"></asp:CheckBox>
                                                                                                </div>
                                                                                            </td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td height="10"></td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td style="padding-left: 35px;" colspan="4">
<div class="qsx-cust-comm"><usrctrl:communicationdetails ID="ctrlcommunicationdetails" runat="server"></usrctrl:communicationdetails></div>
                                                                                            </td>
                                                                                        </tr>
                                                                                    </table>
                                                                                </td>
                                                                                <td width="400" valign="top">
                                                                                    <table border="0" cellpadding="0" cellspacing="0" width="400">
                                                                                        <tr>
                                                                                            <td height="20"></td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td class="lbl_chk">Customer Match
                                                                                            </td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td height="2"></td>
                                                                                        </tr>
                                                                                        <tr>
                                                                                            <td>
                                                                                                <asp:Panel ID="Panel4" runat="server" Height="215" Width="400" ScrollBars="Auto">
                                                                                                    <asp:ListBox ID="CustListBox" runat="server" Width="420" Height="215"></asp:ListBox>
                                                                                                </asp:Panel>
                                                                                            </td>
                                                                                        </tr>
                                                                                    </table>
                                                                                </td>
                                                                                <td width="100" align="right" colspan="5">
                                                                                    <table border="0" cellpadding="0" cellspacing="0" width="100">
                                                                                        <tr>
                                                                                            <td height="20"></td>
                                                                                            <td align="center" valign="top" style="padding-top: 35px;">
                                                                                                <table>
                                                                                                    <tr>
                                                                                                        <td>
                                                                                                            <asp:UpdatePanel ID="UplImage" runat="server" UpdateMode="Conditional">
                                                                                                                <ContentTemplate>
                                                                                                                    <asp:ImageButton ID="ImgBtnItem" runat="server" CssClass="hiddencol" Visible="False" OnClientClick="fnEnlargeView();"
                                                                                                                        ToolTip="Click to Zoom Image"></asp:ImageButton>
                                                                                                                    <div class="show-image" id="DivIMG" runat="server" visible="false" style="width: 70px">
                                                                                                                        <img id="Hvrimg" runat="server" style="width: 100%; height: 100%">
                                                                                                                            <asp:ImageButton ID="btnhvrimgdownload" runat="server" CssClass="download" ImageUrl="~/images/downloaded.png" OnClientClick="fnEnlargeSave();" ToolTip="Click here to Download the image" />

                                                                                                                            <asp:ImageButton ID="btnhvrimgview" runat="server" CssClass="preview" ImageUrl="~/images/view.png" OnClientClick="fnEnlargeView();" ToolTip="Click here to view the image" />
                                                                                                                        </img>
                                                                                                                    </div>
                                                                                                                </ContentTemplate>
                                                                                                            </asp:UpdatePanel>
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                </table>
                                                                                            </td>
                                                                                        </tr>
                                                                                    </table>
                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td height="10"></td>
                                                                </tr>
                                                                <tr>
                                                                    <td align="center" colspan="3">
                                                                        <usrctrl:GRID ID="THIRDLEVEL" runat="server"></usrctrl:GRID>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td height="20"></td>
                                                                </tr>
                                                                <tr>
                                                                    <td>
                                                                        <!-- Registration / Approval Details: label | control grid (redesign) -->
                                                                        <div class="qsx-cust-reg">
                                                                            <div class="qsx-cust-regcol">
                                                                                <div class="qsx-cust-sub">Registration Details</div>
                                                                                <div class="qsx-cr-grid">
                                                                                    <div class="qsx-cr-l">TIN No / CST</div>
                                                                                    <div class="qsx-cr-c qsx-cr-span3 qsx-cr-pair">
                                                                                        <asp:TextBox ID="txtTinNO" runat="server" MaxLength="50" CssClass="txtbox_no" Width="155"
                                                                                            TabIndex="35"></asp:TextBox><span>/</span><asp:TextBox ID="txtCST" runat="server"
                                                                                                MaxLength="50" CssClass="txtbox_no" Width="156" TabIndex="36"></asp:TextBox>
                                                                                    </div>

                                                                                    <div class="qsx-cr-l">Branch</div>
                                                                                    <div class="qsx-cr-c">
                                                                                        <asp:DropDownList ID="comboBranch" runat="server" CssClass="txtbox" Width="138" TabIndex="39">
                                                                                        </asp:DropDownList>
                                                                                    </div>
                                                                                    <div class="qsx-cr-l">Discount</div>
                                                                                    <div class="qsx-cr-c qsx-cr-unit">
                                                                                        <asp:TextBox ID="txtDiscount" onkeypress="return PrecessKeyDecimal(this,event)" runat="server"
                                                                                            MaxLength="5" CssClass="txtbox_no" Width="97" TabIndex="40"></asp:TextBox><span>%</span>
                                                                                    </div>

                                                                                    <div id="divForm17" runat="server" class="qsx-cr-row">
                                                                                        <div class="qsx-cr-l"></div>
                                                                                        <div class="qsx-cr-c">
                                                                                            <asp:CheckBox ID="chkForm17" Text="Form17" onclick="fnform17Applied();" runat="server"
                                                                                                CssClass="lbl_chk" TabIndex="42"></asp:CheckBox>
                                                                                        </div>
                                                                                        <div class="qsx-cr-l">App From</div>
                                                                                        <div class="qsx-cr-c qsx-cr-unit">
                                                                                            <asp:TextBox ID="txtAppliedFromDate" TabIndex="43" runat="server" CssClass="txtbox_disable"
                                                                                                Enabled="false" MaxLength="50" BorderWidth="1px" Width="95"></asp:TextBox>
                                                                                            <div id="divdt" runat="server">
                                                                                                <button id="btnreqdt" class="btn" type="button" tabindex="44" causesvalidation="false">
                                                                                                    ...</button>
                                                                                            </div>
                                                                                        </div>
                                                                                    </div>

                                                                                    <div class="qsx-cr-l"><asp:Label ID="lblCountry" runat="server" Text="Country"></asp:Label></div>
                                                                                    <div class="qsx-cr-c">
                                                                                        <asp:DropDownList ID="ddl_Country" runat="server" CssClass="txtbox" onchange="CountryChanged()" Width="150" TabIndex="42">
                                                                                            <asp:ListItem Text="India" Value="1"></asp:ListItem>
                                                                                            <asp:ListItem Text="Overseas" Value="2"></asp:ListItem>
                                                                                        </asp:DropDownList>
                                                                                    </div>
                                                                                    <div class="qsx-cr-l"><asp:Label ID="lbl_states" runat="server" Text="State"></asp:Label></div>
                                                                                    <div class="qsx-cr-c">
                                                                                        <asp:DropDownList ID="cboStates" runat="server" CssClass="txtbox" Width="161" TabIndex="43" onchange="fnStateChange();">
                                                                                        </asp:DropDownList>
                                                                                    </div>

                                                                                    <div class="qsx-cr-l"></div>
                                                                                    <div class="qsx-cr-c">
                                                                                        <asp:CheckBox ID="chkGST" runat="server" CssClass="lblchkbox" Text="GST Exempted"
                                                                                            TabIndex="44" onclick="FnChkGSTChanged();"></asp:CheckBox>
                                                                                    </div>
                                                                                    <div class="qsx-cr-l"><asp:Label ID="lbl_PanNo" runat="server" Text="PAN No"></asp:Label></div>
                                                                                    <div class="qsx-cr-c">
                                                                                        <asp:TextBox ID="txtPanNo" runat="server" onkeypress="return ProcessKeyAlfaNumericNew(this,event)"
                                                                                            MaxLength="10" CssClass="txtbox_no" Width="159" TabIndex="45"></asp:TextBox>
                                                                                    </div>

                                                                                    <div class="qsx-cr-l"><asp:Label ID="lblARN" runat="server" Text="ARN No"></asp:Label></div>
                                                                                    <div class="qsx-cr-c">
                                                                                        <asp:TextBox ID="txt_ARNNo" TabIndex="46" onkeypress="return ProcessKeyAlfaNumericNew(this,event)"
                                                                                            runat="server" MaxLength="15" CssClass="txtbox " Width="159"></asp:TextBox>
                                                                                    </div>
                                                                                    <div class="qsx-cr-l"><asp:Label ID="lbl_GST" runat="server" Text="GST No"></asp:Label></div>
                                                                                    <div class="qsx-cr-c qsx-cr-unit">
                                                                                        <asp:TextBox ID="txt_GSTNo" TabIndex="47" onkeypress="return ProcessKeyAlfaNumericNew(this,event)"
                                                                                            runat="server" MaxLength="15" CssClass="txtbox " Width="159" onkeyup="GSTNoOnchange();"></asp:TextBox>
                                                                                        <asp:Button ID="btnGSTValid" runat="server" Text="Validate" CssClass="btn" TabIndex="48" OnClientClick="fnGSTPopUp();" />
                                                                                        <div id="divProgress" style="position: absolute" runat="server">
                                                                                            <asp:UpdatePanel ID="pnlProgressImage" runat="server" UpdateMode="Conditional">
                                                                                                <ContentTemplate>
                                                                                                    <asp:UpdateProgress ID="UpdateProgress1" runat="server">
                                                                                                        <ProgressTemplate>
                                                                                                            <div id="processMessage">
                                                                                                                Validating...<br />
                                                                                                                <br />
                                                                                                                <img src="../images/Progress.gif" alt="" />
                                                                                                                &nbsp;
                                                                                                            </div>
                                                                                                        </ProgressTemplate>
                                                                                                    </asp:UpdateProgress>
                                                                                                </ContentTemplate>
                                                                                                <Triggers>
                                                                                                    <asp:AsyncPostBackTrigger ControlID="btnGSTValid" EventName="Click"></asp:AsyncPostBackTrigger>
                                                                                                </Triggers>
                                                                                            </asp:UpdatePanel>
                                                                                        </div>
                                                                                    </div>

                                                                                    <div class="qsx-cr-l"><asp:Label ID="lbl_ProvisionalID" runat="server" Text="GST Provisional ID"></asp:Label></div>
                                                                                    <div class="qsx-cr-c">
                                                                                        <asp:TextBox ID="txt_ProvisionalID" TabIndex="49" onkeypress="return ProcessKeyAlfaNumericNew(this,event)"
                                                                                            runat="server" MaxLength="15" CssClass="txtbox" Width="159"></asp:TextBox>
                                                                                    </div>
                                                                                    <div class="qsx-cr-l"></div>
                                                                                    <div class="qsx-cr-c qsx-cr-checks" id="div2">
                                                                                        <asp:CheckBox ID="ChkProspect" TabIndex="50" runat="server" CssClass="lblchkbox"
                                                                                            Enabled="True" Checked="true" Text="IsProspect?" Visible="true"></asp:CheckBox>
                                                                                        <asp:CheckBox ID="chkDeemedExp" TabIndex="51" runat="server" CssClass="lblchkbox"
                                                                                            Enabled="True" Text="Deemed Export" Visible="true"></asp:CheckBox>
                                                                                    </div>

                                                                                    <div class="qsx-cr-l"><asp:Label ID="lblSchme" runat="server" Text="GST Bill Type"></asp:Label></div>
                                                                                    <div class="qsx-cr-c">
                                                                                        <asp:UpdatePanel ID="UpGstBill" runat="server" UpdateMode="Conditional">
                                                                                            <ContentTemplate>
                                                                                                <asp:DropDownList ID="DDLGSTBillType" runat="server" CssClass="txtbox" Width="250" onchange="GSTBillTypeChanged()"
                                                                                                    Height="20" TabIndex="52">
                                                                                                    <asp:ListItem Text="Select" Value="-1" Selected="True"></asp:ListItem>
                                                                                                    <asp:ListItem Text="Regular" Value="1"></asp:ListItem>
                                                                                                    <asp:ListItem Text="SEZ WO Payment" Value="2"></asp:ListItem>
                                                                                                    <asp:ListItem Text="SEZ With Payment" Value="3"></asp:ListItem>
                                                                                                    <asp:ListItem Text="WO Tax" Value="4"></asp:ListItem>
                                                                                                    <asp:ListItem Text="With Tax" Value="5"></asp:ListItem>
                                                                                                </asp:DropDownList>
                                                                                            </ContentTemplate>
                                                                                        </asp:UpdatePanel>
                                                                                    </div>
                                                                                    <div class="qsx-cr-l"><asp:Label ID="lblledgergroup" runat="server" Text="Ledger Group"></asp:Label></div>
                                                                                    <div class="qsx-cr-c">
                                                                                        <asp:UpdatePanel ID="upLedgerGroup" runat="server" UpdateMode="Conditional">
                                                                                            <ContentTemplate>
                                                                                                <asp:DropDownList ID="DDLLedgerGroup" runat="server" CssClass="txtbox" Width="250"
                                                                                                    Height="20" TabIndex="53">
                                                                                                </asp:DropDownList>
                                                                                            </ContentTemplate>
                                                                                        </asp:UpdatePanel>
                                                                                    </div>
                                                                                    <div class="qsx-cr-l">Kind Attention</div>
                                                                                    <div class="qsx-cr-c">
                                                                                        <div id="div3" runat="server">
                                                                                            <asp:DropDownList ID="DDLKindAttention" runat="server" CssClass="txtbox" Width="150"
                                                                                                Height="20">
                                                                                                <asp:ListItem Text="Name" Value="1" Selected="True"></asp:ListItem>
                                                                                                <asp:ListItem Text="Designation" Value="2"></asp:ListItem>
                                                                                            </asp:DropDownList>
                                                                                        </div>
                                                                                    </div>
                                                                                </div>
                                                                                <div class="hiddencol">
                                                                                    <asp:DropDownList ID="comboCategory" runat="server" CssClass="txtbox" Width="161"
                                                                                        TabIndex="32">
                                                                                    </asp:DropDownList>
                                                                                    <asp:TextBox ID="txtCode" runat="server" CssClass="txtbox_no" Enabled="False" Width="78"
                                                                                        TabIndex="33"></asp:TextBox>
                                                                                </div>
                                                                            </div>

                                                                            <div class="qsx-cust-regcol qsx-cust-apcol">
                                                                                <asp:Panel ID="PanelApproval" runat="server">
                                                                                    <div class="qsx-cust-sub">Approval Details</div>
                                                                                    <asp:Panel ID="Panel3" runat="server">
                                                                                        <div class="qsx-cr-grid qsx-cr-grid2">
                                                                                            <div class="qsx-cr-l qsx-cr-chkl" id="div1">
                                                                                                <asp:CheckBox ID="chkApproval" TabIndex="37" runat="server" CssClass="lblchkbox"
                                                                                                    OnClick="fnchkApprovalChanged();" Enabled="false" Text="Is Approved?" Visible="true"></asp:CheckBox>
                                                                                            </div>
                                                                                            <div class="qsx-cr-c qsx-cr-unit">
                                                                                                <span class="qsx-cr-inl">Date</span>
                                                                                                <asp:TextBox ID="txtApprovedDate" runat="server" MaxLength="12" CssClass="txtbox_date"
                                                                                                    Enabled="false" BorderWidth="1px" TabIndex="38"></asp:TextBox>
                                                                                            </div>
                                                                                            <div class="qsx-cr-l">Approved By</div>
                                                                                            <div class="qsx-cr-c">
                                                                                                <asp:TextBox ID="txtApprovedExe" runat="server" MaxLength="50" CssClass="txtbox"
                                                                                                    Enabled="false" BorderWidth="1px" TabIndex="40" Width="252"></asp:TextBox>
                                                                                            </div>
                                                                                        </div>
                                                                                    </asp:Panel>
                                                                                </asp:Panel>
                                                                                <div class="qsx-cr-grid qsx-cr-grid2">
                                                                                    <div class="qsx-cr-l">Ideatec Incharge</div>
                                                                                    <div class="qsx-cr-c">
                                                                                        <usrctrl:SearchList ID="usrctrlIdeatecIncharge" TabIndex="54" runat="server" DelayTime="250" ListHeight="200" UsrCtrlWidth="253" UsrCtrlMaxLength="50" WebFunctionName="GetExeData"
                                                                                            WebServiceName="CustomerService"></usrctrl:SearchList>
                                                                                    </div>
                                                                                </div>
                                                                                <asp:Panel ID="Panel5" runat="server">
                                                                                    <div class="qsx-cr-grid qsx-cr-grid2">
                                                                                        <div class="qsx-cr-l qsx-cr-ltop">GST No Match</div>
                                                                                        <div class="qsx-cr-c">
                                                                                            <asp:Panel ID="pnlGSTNo" runat="server" Height="215" Width="400" ScrollBars="Auto">
                                                                                                <asp:ListBox ID="GSTINListBox" runat="server" Width="420" Height="215"></asp:ListBox>
                                                                                            </asp:Panel>
                                                                                        </div>
                                                                                    </div>
                                                                                </asp:Panel>
                                                                            </div>
                                                                        </div>
                                                            </td>
                                                            </tr>
                                                            </table>                                                       
                                                        </ContentTemplate>
                                                    </ajaxToolkit:TabPanel>
                                                    <ajaxToolkit:TabPanel runat="Server" ID="Panel2" CssClass="bor_table" HeaderText="Customer Property Details"
                                                        OnClientClick="PanelClick">
                                                        <ContentTemplate>
                                                            <table cellspacing="0" cellpadding="0" cssclass="bor_table" width="500" border="0">
                                                                <tbody>
                                                                    <tr>
                                                                        <td width="30"></td>
                                                                        <td>
                                                                            <table cellspacing="0" cellpadding="0" cssclass="bor_table" width="470" border="0">
                                                                                <tbody>
                                                                                    <tr>
                                                                                        <td height="10" colspan="2"></td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td class="lbl">Customer Property Group
                                                                                        </td>
                                                                                        <td>
                                                                                            <asp:DropDownList ID="cboPropertyGroup" TabIndex="5" runat="server" onChange="LoadProperties()"
                                                                                                CssClass="txtbox" Width="180">
                                                                                            </asp:DropDownList>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td height="10" colspan="2"></td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td colspan="2">
                                                                                            <table cellspacing="0" cellpadding="0" cssclass="bor_table" width="420" align="center"
                                                                                                border="0">
                                                                                                <tbody>
                                                                                                    <tr>
                                                                                                        <td style="height: 20px" class="subhead_item">Properties
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                    <tr>
                                                                                                        <td colspan="2">
                                                                                                            <table id="TABLE1" class="bor_table" cellspacing="0" cellpadding="0" width="420"
                                                                                                                align="center" border="0">
                                                                                                                <tbody>
                                                                                                                    <tr>
                                                                                                                        <td>
                                                                                                                            <asp:Panel Style="display: none" ID="pnlspace1" runat="server">
                                                                                                                                <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                                                                                    <tr>
                                                                                                                                        <td height="15"></td>
                                                                                                                                    </tr>
                                                                                                                                </table>
                                                                                                                            </asp:Panel>
                                                                                                                            <asp:Panel Style="display: none" ID="pnlProperty1" runat="server">
                                                                                                                                <table cellspacing="0" cellpadding="0" width="100%" border="0">
                                                                                                                                    <tbody>
                                                                                                                                        <tr>
                                                                                                                                            <td id="TD88"></td>
                                                                                                                                            <td id="TD25" class="lbl_property" width="150">
                                                                                                                                                <asp:Label ID="lblName1" runat="server" CssClass="lbl_property"></asp:Label>
                                                                                                                                            </td>
                                                                                                                                            <td align="left" width="150">
                                                                                                                                                <asp:Panel ID="divdd1" runat="server">
                                                                                                                                                    <select style="visibility: hidden; width: 305px" id="cboDropdowm1" class="txtbox"
                                                                                                                                                        tabindex="6" contenteditable="true" onchange="PropertiesOnChange(1)" name="select"
                                                                                                                                                        runat="server">
                                                                                                                                                    </select>
                                                                                                                                                </asp:Panel>
                                                                                                                                                <asp:Panel ID="divnum1" runat="server">
                                                                                                                                                    <input style="visibility: hidden; width: 300px" id="txtNumber1" class="txtbox" tabindex="6"
                                                                                                                                                        onkeypress="return PrecessKeyDecimal(this,event)" type="text" onchange="PropertiesOnChange(1)"
                                                                                                                                                        size="40" name="text2" runat="server" />
                                                                                                                                                </asp:Panel>
                                                                                                                                                <asp:Panel ID="divtxt1" runat="server">
                                                                                                                                                    <input style="visibility: hidden; width: 300px" id="txtText1" class="txtbox" tabindex="6"
                                                                                                                                                        onkeypress="return KeyValidateDelimiters(this,event)" type="text" onchange="PropertiesOnChange(1)"
                                                                                                                                                        size="40" name="text2" runat="server" />
                                                                                                                                                </asp:Panel>
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <asp:Label ID="lblDetail1" runat="server" CssClass="lbl_property1"></asp:Label>
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <input id="txtData1" type="hidden" name="hidden" runat="server" />
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <input id="hid_Pmode1" type="hidden" name="hidden" runat="server" />
                                                                                                                                            </td>
                                                                                                                                        </tr>
                                                                                                                                    </tbody>
                                                                                                                                </table>
                                                                                                                            </asp:Panel>
                                                                                                                            <asp:Panel Style="display: none" ID="pnlspace2" runat="server">
                                                                                                                                <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                                                                                    <tr>
                                                                                                                                        <td height="10"></td>
                                                                                                                                    </tr>
                                                                                                                                </table>
                                                                                                                            </asp:Panel>
                                                                                                                            <asp:Panel Style="display: none" ID="pnlProperty2" runat="server">
                                                                                                                                <table cellspacing="0" cellpadding="0" width="100%" border="0">
                                                                                                                                    <tbody>
                                                                                                                                        <tr>
                                                                                                                                            <td id="TD79"></td>
                                                                                                                                            <td id="TD33" class="lbl_property" width="150">
                                                                                                                                                <asp:Label ID="lblName2" runat="server" CssClass="lbl_property"></asp:Label>
                                                                                                                                            </td>
                                                                                                                                            <td id="TD32" align="left" width="150" runat="server">
                                                                                                                                                <asp:Panel ID="divdd2" runat="server">
                                                                                                                                                    <select style="visibility: hidden; width: 305px" id="cboDropdowm2" class="txtbox"
                                                                                                                                                        tabindex="7" onchange="PropertiesOnChange(2)" name="select" runat="server">
                                                                                                                                                    </select>
                                                                                                                                                </asp:Panel>
                                                                                                                                                <asp:Panel ID="divnum2" runat="server">
                                                                                                                                                    <input style="visibility: hidden; width: 300px" id="txtNumber2" class="txtbox" tabindex="7"
                                                                                                                                                        onkeypress="return PrecessKeyDecimal(this,event)" type="text" onchange="PropertiesOnChange(2)"
                                                                                                                                                        size="40" name="text2" runat="server" />
                                                                                                                                                </asp:Panel>
                                                                                                                                                <asp:Panel ID="divtxt2" runat="server">
                                                                                                                                                    <input style="visibility: hidden; width: 300px" id="txtText2" class="txtbox" tabindex="7"
                                                                                                                                                        onkeypress="return KeyValidateDelimiters(this,event)" type="text" onchange="PropertiesOnChange(2)"
                                                                                                                                                        size="40" name="text2" runat="server" />
                                                                                                                                                </asp:Panel>
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <asp:Label ID="lblDetail2" runat="server" CssClass="lbl_property1"></asp:Label>
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <input id="txtData2" type="hidden" name="hidden" runat="server" />
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <input id="hid_Pmode2" type="hidden" name="hidden" runat="server" />
                                                                                                                                            </td>
                                                                                                                                        </tr>
                                                                                                                                    </tbody>
                                                                                                                                </table>
                                                                                                                            </asp:Panel>
                                                                                                                            <asp:Panel Style="display: none" ID="pnlspace3" runat="server">
                                                                                                                                <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                                                                                    <tr>
                                                                                                                                        <td height="10"></td>
                                                                                                                                    </tr>
                                                                                                                                </table>
                                                                                                                            </asp:Panel>
                                                                                                                            <asp:Panel Style="display: none" ID="pnlProperty3" runat="server">
                                                                                                                                <table cellspacing="0" cellpadding="0" width="100%" border="0">
                                                                                                                                    <tbody>
                                                                                                                                        <tr>
                                                                                                                                            <td id="TD81"></td>
                                                                                                                                            <td id="TD48" class="lbl_property" width="150">
                                                                                                                                                <asp:Label ID="lblName3" runat="server" CssClass="lbl_property"></asp:Label>
                                                                                                                                            </td>
                                                                                                                                            <td id="TD41" align="left" width="150" runat="server">
                                                                                                                                                <asp:Panel ID="divdd3" runat="server">
                                                                                                                                                    <select style="visibility: hidden; width: 305px" id="cboDropdowm3" class="txtbox"
                                                                                                                                                        tabindex="8" onchange="PropertiesOnChange(3)" name="select" runat="server">
                                                                                                                                                    </select>
                                                                                                                                                </asp:Panel>
                                                                                                                                                <asp:Panel ID="divnum3" runat="server">
                                                                                                                                                    <input style="visibility: hidden; width: 300px" id="txtNumber3" class="txtbox" tabindex="8"
                                                                                                                                                        onkeypress="return PrecessKeyDecimal(this,event)" type="text" onchange="PropertiesOnChange(3)"
                                                                                                                                                        size="40" name="text2" runat="server" />
                                                                                                                                                </asp:Panel>
                                                                                                                                                <asp:Panel ID="divtxt3" runat="server">
                                                                                                                                                    <input style="visibility: hidden; width: 300px" id="txtText3" class="txtbox" tabindex="8"
                                                                                                                                                        onkeypress="return KeyValidateDelimiters(this,event)" type="text" onchange="PropertiesOnChange(3)"
                                                                                                                                                        size="40" name="text2" runat="server" />
                                                                                                                                                </asp:Panel>
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <asp:Label ID="lblDetail3" runat="server" CssClass="lbl_property1"></asp:Label>
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <input id="txtData3" type="hidden" name="hidden" runat="server" />
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <input id="hid_Pmode3" type="hidden" name="hidden" runat="server" />
                                                                                                                                            </td>
                                                                                                                                        </tr>
                                                                                                                                    </tbody>
                                                                                                                                </table>
                                                                                                                            </asp:Panel>
                                                                                                                            <asp:Panel Style="display: none" ID="pnlspace4" runat="server">
                                                                                                                                <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                                                                                    <tr>
                                                                                                                                        <td height="10"></td>
                                                                                                                                    </tr>
                                                                                                                                </table>
                                                                                                                            </asp:Panel>
                                                                                                                            <asp:Panel Style="display: none" ID="pnlProperty4" runat="server">
                                                                                                                                <table cellspacing="0" cellpadding="0" width="100%" border="0">
                                                                                                                                    <tbody>
                                                                                                                                        <tr>
                                                                                                                                            <td id="TD86"></td>
                                                                                                                                            <td id="TD2" class="lbl_property" width="150">
                                                                                                                                                <asp:Label ID="lblName4" runat="server" CssClass="lbl_property"></asp:Label>
                                                                                                                                            </td>
                                                                                                                                            <td id="TD10" align="left" width="150" runat="server">
                                                                                                                                                <asp:Panel ID="divdd4" runat="server">
                                                                                                                                                    <select style="visibility: hidden; width: 305px" id="cboDropdowm4" class="txtbox"
                                                                                                                                                        tabindex="9" onchange="PropertiesOnChange(4)" name="select" runat="server">
                                                                                                                                                    </select>
                                                                                                                                                </asp:Panel>
                                                                                                                                                <asp:Panel ID="divnum4" runat="server">
                                                                                                                                                    <input style="visibility: hidden; width: 300px" id="txtNumber4" class="txtbox" tabindex="9"
                                                                                                                                                        onkeypress="return PrecessKeyDecimal(this,event)" type="text" onchange="PropertiesOnChange(4)"
                                                                                                                                                        size="40" name="text2" runat="server" />
                                                                                                                                                </asp:Panel>
                                                                                                                                                <asp:Panel ID="divtxt4" runat="server">
                                                                                                                                                    <input style="visibility: hidden; width: 300px" id="txtText4" class="txtbox" tabindex="9"
                                                                                                                                                        onkeypress="return KeyValidateDelimiters(this,event)" type="text" onchange="PropertiesOnChange(4)"
                                                                                                                                                        size="40" name="text2" runat="server" />
                                                                                                                                                </asp:Panel>
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <asp:Label ID="lblDetail4" runat="server" CssClass="lbl_property1"></asp:Label>
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <input id="txtData4" type="hidden" name="hidden" runat="server" />
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <input id="hid_Pmode4" type="hidden" name="hidden" runat="server" />
                                                                                                                                            </td>
                                                                                                                                        </tr>
                                                                                                                                    </tbody>
                                                                                                                                </table>
                                                                                                                            </asp:Panel>
                                                                                                                            <asp:Panel Style="display: none" ID="pnlspace5" runat="server">
                                                                                                                                <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                                                                                    <tr>
                                                                                                                                        <td height="10"></td>
                                                                                                                                    </tr>
                                                                                                                                </table>
                                                                                                                            </asp:Panel>
                                                                                                                            <asp:Panel Style="display: none" ID="pnlProperty5" runat="server">
                                                                                                                                <table cellspacing="0" cellpadding="0" width="100%" border="0">
                                                                                                                                    <tbody>
                                                                                                                                        <tr>
                                                                                                                                            <td id="TD84"></td>
                                                                                                                                            <td id="TD24" class="lbl_property" width="150">
                                                                                                                                                <asp:Label ID="lblName5" runat="server" CssClass="lbl_property"></asp:Label>
                                                                                                                                            </td>
                                                                                                                                            <td id="TD22" align="left" width="150" runat="server">
                                                                                                                                                <asp:Panel ID="divdd5" runat="server">
                                                                                                                                                    <select style="visibility: hidden; width: 305px" id="cboDropdowm5" class="txtbox"
                                                                                                                                                        tabindex="10" onchange="PropertiesOnChange(5)" name="select" runat="server">
                                                                                                                                                    </select>
                                                                                                                                                </asp:Panel>
                                                                                                                                                <asp:Panel ID="divnum5" runat="server">
                                                                                                                                                    <input style="visibility: hidden; width: 300px" id="txtNumber5" class="txtbox" tabindex="10"
                                                                                                                                                        onkeypress="return PrecessKeyDecimal(this,event)" type="text" onchange="PropertiesOnChange(5)"
                                                                                                                                                        size="40" name="text2" runat="server" />
                                                                                                                                                </asp:Panel>
                                                                                                                                                <asp:Panel ID="divtxt5" runat="server">
                                                                                                                                                    <input style="visibility: hidden; width: 300px" id="txtText5" class="txtbox" tabindex="10"
                                                                                                                                                        onkeypress="return KeyValidateDelimiters(this,event)" type="text" onchange="PropertiesOnChange(5)"
                                                                                                                                                        size="40" name="text2" runat="server" />
                                                                                                                                                </asp:Panel>
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <asp:Label ID="lblDetail5" runat="server" CssClass="lbl_property1"></asp:Label>
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <input id="txtData5" type="hidden" name="hidden" runat="server" />
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <input id="hid_Pmode5" type="hidden" name="hidden" runat="server" />
                                                                                                                                            </td>
                                                                                                                                        </tr>
                                                                                                                                    </tbody>
                                                                                                                                </table>
                                                                                                                            </asp:Panel>
                                                                                                                            <asp:Panel Style="display: none" ID="pnlspace6" runat="server">
                                                                                                                                <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                                                                                    <tr>
                                                                                                                                        <td height="10"></td>
                                                                                                                                    </tr>
                                                                                                                                </table>
                                                                                                                            </asp:Panel>
                                                                                                                            <asp:Panel Style="display: none" ID="pnlProperty6" runat="server">
                                                                                                                                <table cellspacing="0" cellpadding="0" width="100%" border="0">
                                                                                                                                    <tbody>
                                                                                                                                        <tr>
                                                                                                                                            <td id="TD80"></td>
                                                                                                                                            <td id="TD26" class="lbl_property" width="150">
                                                                                                                                                <asp:Label ID="lblName6" runat="server" CssClass="lbl_property"></asp:Label>
                                                                                                                                            </td>
                                                                                                                                            <td id="TD35" align="left" width="150" runat="server">
                                                                                                                                                <asp:Panel ID="divdd6" runat="server">
                                                                                                                                                    <select style="visibility: hidden; width: 305px" id="cboDropdowm6" class="txtbox"
                                                                                                                                                        tabindex="11" onchange="PropertiesOnChange(6)" name="select" runat="server">
                                                                                                                                                    </select>
                                                                                                                                                </asp:Panel>
                                                                                                                                                <asp:Panel ID="divnum6" runat="server">
                                                                                                                                                    <input style="visibility: hidden; width: 300px" id="txtNumber6" class="txtbox" tabindex="11"
                                                                                                                                                        onkeypress="return PrecessKeyDecimal(this,event)" type="text" onchange="PropertiesOnChange(6)"
                                                                                                                                                        size="40" name="text2" runat="server" />
                                                                                                                                                </asp:Panel>
                                                                                                                                                <asp:Panel ID="divtxt6" runat="server">
                                                                                                                                                    <input style="visibility: hidden; width: 300px" id="txtText6" class="txtbox" tabindex="11"
                                                                                                                                                        onkeypress="return KeyValidateDelimiters(this,event)" type="text" onchange="PropertiesOnChange(6)"
                                                                                                                                                        size="40" name="text2" runat="server" />
                                                                                                                                                </asp:Panel>
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <asp:Label ID="lblDetail6" runat="server" CssClass="lbl_property1"></asp:Label>
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <input id="txtData6" type="hidden" name="hidden" runat="server" />
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <input id="hid_Pmode6" type="hidden" name="hidden" runat="server" />
                                                                                                                                            </td>
                                                                                                                                        </tr>
                                                                                                                                    </tbody>
                                                                                                                                </table>
                                                                                                                            </asp:Panel>
                                                                                                                            <asp:Panel Style="display: none" ID="pnlspace7" runat="server">
                                                                                                                                <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                                                                                    <tr>
                                                                                                                                        <td height="10"></td>
                                                                                                                                    </tr>
                                                                                                                                </table>
                                                                                                                            </asp:Panel>
                                                                                                                            <asp:Panel Style="display: none" ID="pnlProperty7" runat="server">
                                                                                                                                <table cellspacing="0" cellpadding="0" width="100%" border="0">
                                                                                                                                    <tbody>
                                                                                                                                        <tr>
                                                                                                                                            <td id="TD85"></td>
                                                                                                                                            <td id="TD47" class="lbl_property" width="150">
                                                                                                                                                <asp:Label ID="lblName7" runat="server" CssClass="lbl_property"></asp:Label>
                                                                                                                                            </td>
                                                                                                                                            <td id="TD7" align="left" width="150" runat="server">
                                                                                                                                                <asp:Panel ID="divdd7" runat="server">
                                                                                                                                                    <select style="visibility: hidden; width: 305px" id="cboDropdowm7" class="txtbox"
                                                                                                                                                        tabindex="12" onchange="PropertiesOnChange(7)" name="select" runat="server">
                                                                                                                                                    </select>
                                                                                                                                                </asp:Panel>
                                                                                                                                                <asp:Panel ID="divnum7" runat="server">
                                                                                                                                                    <input style="visibility: hidden; width: 300px" id="txtNumber7" class="txtbox" tabindex="12"
                                                                                                                                                        onkeypress="return PrecessKeyDecimal(this,event)" type="text" onchange="PropertiesOnChange(7)"
                                                                                                                                                        size="40" name="text2" runat="server" />
                                                                                                                                                </asp:Panel>
                                                                                                                                                <asp:Panel ID="divtxt7" runat="server">
                                                                                                                                                    <input style="visibility: hidden; width: 300px" id="txtText7" class="txtbox" tabindex="12"
                                                                                                                                                        onkeypress="return KeyValidateDelimiters(this,event)" type="text" onchange="PropertiesOnChange(7)"
                                                                                                                                                        size="40" name="text2" runat="server" />
                                                                                                                                                </asp:Panel>
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <asp:Label ID="lblDetail7" runat="server" CssClass="lbl_property1"></asp:Label>
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <input id="txtData7" type="hidden" name="hidden" runat="server" />
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <input id="hid_Pmode7" type="hidden" name="hidden" runat="server" />
                                                                                                                                            </td>
                                                                                                                                        </tr>
                                                                                                                                    </tbody>
                                                                                                                                </table>
                                                                                                                            </asp:Panel>
                                                                                                                            <asp:Panel Style="display: none" ID="pnlspace8" runat="server">
                                                                                                                                <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                                                                                    <tr>
                                                                                                                                        <td height="10"></td>
                                                                                                                                    </tr>
                                                                                                                                </table>
                                                                                                                            </asp:Panel>
                                                                                                                            <asp:Panel Style="display: none" ID="pnlProperty8" runat="server">
                                                                                                                                <table cellspacing="0" cellpadding="0" width="100%" border="0">
                                                                                                                                    <tbody>
                                                                                                                                        <tr>
                                                                                                                                            <td></td>
                                                                                                                                            <td class="lbl_property" width="150">
                                                                                                                                                <asp:Label ID="lblName8" runat="server" CssClass="lbl_property"></asp:Label>
                                                                                                                                            </td>
                                                                                                                                            <td id="TD4" align="left" width="150" runat="server">
                                                                                                                                                <asp:Panel ID="divdd8" runat="server">
                                                                                                                                                    <select style="visibility: hidden; width: 305px" id="cboDropdowm8" class="txtbox"
                                                                                                                                                        tabindex="13" onchange="PropertiesOnChange(8)" name="select" runat="server">
                                                                                                                                                    </select>
                                                                                                                                                </asp:Panel>
                                                                                                                                                <asp:Panel ID="divnum8" runat="server">
                                                                                                                                                    <input style="visibility: hidden; width: 300px" id="txtNumber8" class="txtbox" tabindex="13"
                                                                                                                                                        onkeypress="return PrecessKeyDecimal(this,event)" type="text" onchange="PropertiesOnChange(8)"
                                                                                                                                                        size="40" name="text2" runat="server" />
                                                                                                                                                </asp:Panel>
                                                                                                                                                <asp:Panel ID="divtxt8" runat="server">
                                                                                                                                                    <input style="visibility: hidden; width: 300px" id="txtText8" class="txtbox" tabindex="13"
                                                                                                                                                        onkeypress="return KeyValidateDelimiters(this,event)" type="text" onchange="PropertiesOnChange(8)"
                                                                                                                                                        size="40" name="text2" runat="server" />
                                                                                                                                                </asp:Panel>
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <asp:Label ID="lblDetail8" runat="server" CssClass="lbl_property1"></asp:Label>
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <input id="txtData8" type="hidden" name="hidden" runat="server" />
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <input id="hid_Pmode8" type="hidden" name="hidden" runat="server" />
                                                                                                                                            </td>
                                                                                                                                        </tr>
                                                                                                                                    </tbody>
                                                                                                                                </table>
                                                                                                                            </asp:Panel>
                                                                                                                            <asp:Panel Style="display: none" ID="pnlspace9" runat="server">
                                                                                                                                <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                                                                                    <tr>
                                                                                                                                        <td height="10"></td>
                                                                                                                                    </tr>
                                                                                                                                </table>
                                                                                                                            </asp:Panel>
                                                                                                                            <asp:Panel Style="display: none" ID="pnlProperty9" runat="server">
                                                                                                                                <table cellspacing="0" cellpadding="0" width="100%" border="0">
                                                                                                                                    <tbody>
                                                                                                                                        <tr>
                                                                                                                                            <td></td>
                                                                                                                                            <td width="160">
                                                                                                                                                <asp:Label ID="lblName9" runat="server" CssClass="lbl_property2"></asp:Label>
                                                                                                                                            </td>
                                                                                                                                            <td id="TD23" align="left" width="150" runat="server">
                                                                                                                                                <asp:Panel ID="divdd9" runat="server">
                                                                                                                                                    <select style="visibility: hidden; width: 305px" id="cboDropdowm9" class="txtbox"
                                                                                                                                                        tabindex="14" onchange="PropertiesOnChange(9)" name="select" runat="server">
                                                                                                                                                    </select>
                                                                                                                                                </asp:Panel>
                                                                                                                                                <asp:Panel ID="divnum9" runat="server">
                                                                                                                                                    <input style="visibility: hidden; width: 300px" id="txtNumber9" class="txtbox" tabindex="14"
                                                                                                                                                        onkeypress="return PrecessKeyDecimal(this,event)" type="text" onchange="PropertiesOnChange(9)"
                                                                                                                                                        size="40" name="text2" runat="server" />
                                                                                                                                                </asp:Panel>
                                                                                                                                                <asp:Panel ID="divtxt9" runat="server">
                                                                                                                                                    <input style="visibility: hidden; width: 300px" id="txtText9" class="txtbox" tabindex="14"
                                                                                                                                                        onkeypress="return KeyValidateDelimiters(this,event)" type="text" onchange="PropertiesOnChange(9)"
                                                                                                                                                        size="40" name="text2" runat="server" />
                                                                                                                                                </asp:Panel>
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <asp:Label ID="lblDetail9" runat="server" CssClass="lbl_property1"></asp:Label>
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <input id="txtData9" type="hidden" name="hidden" runat="server" />
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <input id="hid_Pmode9" type="hidden" name="hidden" runat="server" />
                                                                                                                                            </td>
                                                                                                                                        </tr>
                                                                                                                                    </tbody>
                                                                                                                                </table>
                                                                                                                            </asp:Panel>
                                                                                                                            <asp:Panel Style="display: none" ID="pnlspace10" runat="server">
                                                                                                                                <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                                                                                    <tr>
                                                                                                                                        <td height="10"></td>
                                                                                                                                    </tr>
                                                                                                                                </table>
                                                                                                                            </asp:Panel>
                                                                                                                            <asp:Panel Style="display: none" ID="pnlProperty10" runat="server">
                                                                                                                                <table cellspacing="0" cellpadding="0" width="100%" border="0">
                                                                                                                                    <tbody>
                                                                                                                                        <tr>
                                                                                                                                            <td></td>
                                                                                                                                            <td width="160">
                                                                                                                                                <asp:Label ID="lblName10" runat="server" CssClass="lbl_property2"></asp:Label>
                                                                                                                                            </td>
                                                                                                                                            <td id="TD28" align="left" width="150" runat="server">
                                                                                                                                                <asp:Panel ID="divdd10" runat="server">
                                                                                                                                                    <select style="visibility: hidden; width: 305px" id="cboDropdowm10" class="txtbox"
                                                                                                                                                        tabindex="15" onchange="PropertiesOnChange(10)" name="select" runat="server">
                                                                                                                                                    </select>
                                                                                                                                                </asp:Panel>
                                                                                                                                                <asp:Panel ID="divnum10" runat="server">
                                                                                                                                                    <input style="visibility: hidden; width: 300px" id="txtNumber10" class="txtbox" tabindex="15"
                                                                                                                                                        onkeypress="return PrecessKeyDecimal(this,event)" type="text" onchange="PropertiesOnChange(10)"
                                                                                                                                                        size="40" name="text2" runat="server" />
                                                                                                                                                </asp:Panel>
                                                                                                                                                <asp:Panel ID="divtxt10" runat="server">
                                                                                                                                                    <input style="visibility: hidden; width: 300px" id="txtText10" class="txtbox" tabindex="15"
                                                                                                                                                        onkeypress="return KeyValidateDelimiters(this,event)" type="text" onchange="PropertiesOnChange(10)"
                                                                                                                                                        size="40" name="text2" runat="server" />
                                                                                                                                                </asp:Panel>
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <asp:Label ID="lblDetail10" runat="server" CssClass="lbl_property1"></asp:Label>
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <input id="txtData10" type="hidden" name="hidden" runat="server" />
                                                                                                                                            </td>
                                                                                                                                            <td>
                                                                                                                                                <input id="hid_Pmode10" type="hidden" name="hidden" runat="server" />
                                                                                                                                            </td>
                                                                                                                                        </tr>
                                                                                                                                    </tbody>
                                                                                                                                </table>
                                                                                                                            </asp:Panel>
                                                                                                                            <asp:Panel Style="display: table-cell" ID="pnlspace11" runat="server">
                                                                                                                                <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                                                                                    <tr>
                                                                                                                                        <td height="10"></td>
                                                                                                                                    </tr>
                                                                                                                                </table>
                                                                                                                            </asp:Panel>
                                                                                                                        </td>
                                                                                                                    </tr>
                                                                                                                </tbody>
                                                                                                            </table>
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                </tbody>
                                                                                            </table>
                                                                                        </td>
                                                                                    </tr>
                                                                                </tbody>
                                                                            </table>
                                                                        </td>
                                                                    </tr>
                                                                </tbody>
                                                            </table>
                                                            </td>
                                                            </tr>
                                                            </table>
                                                        </ContentTemplate>
                                                    </ajaxToolkit:TabPanel>
                                                </ajaxToolkit:TabContainer>
                                            </div>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td height="20"></td>
                    </tr>

                    <!-- Pop UP -->

                    <tr>
                        <td>

                            <asp:UpdatePanel ID="upnlGSTVerification" runat="server" ChildrenAsTriggers="false"
                                UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:Panel ID="pnlGSTVerification" runat="server" CssClass="CollectionPlan">
                                        <table border="0" cellpadding="0" cellspacing="0" width="700" class="bor_table">
                                            <tr>
                                                <td class="head">GST Number Verification
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <table border="0" cellpadding="0" cellspacing="0" align="center">
                                                        <tr>
                                                            <td>
                                                                <asp:UpdatePanel ID="UpnlgvGST" runat="server" ChildrenAsTriggers="false"
                                                                    UpdateMode="Conditional">
                                                                    <ContentTemplate>
                                                                        <div id="PnlGrid" runat="server">
                                                                            <dx:ASPxGridView ID="gv_GST" runat="server" AutoGenerateColumns="false" ClientInstanceName="gv_GST"
                                                                                EnableCallBacks="true" Settings-ShowStatusBar="Visible"
                                                                                Settings-ShowFooter="true" SettingsBehavior-AllowSort="false" Width="700">
                                                                                <Styles AlternatingRow-CssClass="grd_altcolrs" Row-CssClass="grd_content" Header-CssClass="grd_head"
                                                                                    Footer-CssClass="grd_head">
                                                                                </Styles>
                                                                                <SettingsPager Mode="ShowAllRecords">
                                                                                </SettingsPager>

                                                                                <Columns>
                                                                                    <dx:GridViewDataColumn Caption="Description" FieldName="Name">
                                                                                    </dx:GridViewDataColumn>
                                                                                    <dx:GridViewDataColumn Caption="Data" FieldName="Value">
                                                                                    </dx:GridViewDataColumn>
                                                                                </Columns>

                                                                            </dx:ASPxGridView>
                                                                        </div>
                                                                    </ContentTemplate>
                                                                </asp:UpdatePanel>
                                                            </td>
                                                        </tr>
                                                    </table>

                                                </td>

                                            </tr>

                                            <tr>
                                                <td height="20"></td>
                                            </tr>
                                            <tr>
                                                <td align="center">
                                                    <asp:Label ID="lblGSTVerification" runat="server" Text="GST number not found" Font-Bold="true"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="20">
                                                    <asp:HiddenField ID="hidPostBack" runat="Server"></asp:HiddenField>
                                                    <asp:HiddenField ID="hidColseGrid" runat="Server"></asp:HiddenField>
                                                </td>
                                            </tr>


                                            <tr>
                                                <td>
                                                    <table align="center" border="0" cellpadding="0" cellspacing="0">
                                                        <tr>
                                                            <td>
                                                                <input id="btnAccept" class="btn" onclick="fnAccept();" type="button" value="Accept"
                                                                    runat="Server" tabindex="94" />
                                                            </td>
                                                            <td width="20px"></td>

                                                            <td>
                                                                <input id="btnCancel" class="btn" onclick="fnCancel();" type="button" value="Cancel"
                                                                    runat="Server" tabindex="94" />
                                                            </td>

                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="20" colspan="3"></td>
                                            </tr>

                                        </table>

                                    </asp:Panel>
                                </ContentTemplate>

                            </asp:UpdatePanel>

                        </td>
                    </tr>

                    <!--End PopUp--->

                    <tr>
                        <td align="center">
                            <asp:Button ID="BtnSaveCredit" runat="server" Text="Save & Credit Approval" CssClass="hiddencol"
                                Width="160" OnClientClick="fnSave_CreditApproval()" ondblclick="fndblsave();" />
                        </td>
                    </tr>
                    <tr>
                        <td height="20"></td>
                    </tr>
                </tbody>
            </table>
                    </div>
                </div>
            </div></div><%-- /qsx-page /qsxFitRoot --%>
        </ContentTemplate>
    </asp:UpdatePanel>
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    <br />
</asp:Content>
