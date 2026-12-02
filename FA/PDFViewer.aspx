<%@ Page Language="VB" AutoEventWireup="false" CodeFile="PDFViewer.aspx.vb" Inherits="FA_PDFViewer" EnableEventValidation="false" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>PDFViewer</title>



    <script src="https://ajax.googleapis.com/ajax/libs/jquery/2.1.1/jquery.min.js"></script>
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.css">


    <%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>


    <style>
        /* Dim background overlay */
        .overlay {
            display: none; /* Hidden by default */
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background-color: rgba(0,0,0,0.6);
            z-index: 1000;
        }

        /* Center popup panel */
        .popup-panel {
            position: absolute;
            top: 50%;
            left: 50%;
            transform: translate(-50%, -50%);
            background: white;
            border-radius: 10px;
            box-shadow: 0 0 15px rgba(0,0,0,0.4);
            z-index: 1001;
            padding: 10px;
        }

        /* Close button */
        .close-btn {
            position: absolute;
            top: 5px;
            right: 10px;
            font-size: 18px;
            color: #333;
            cursor: pointer;
        }

        iframe {
            border: none;
        }

        .close-btn i {
            color: #dc3545; /* red color */
            font-size: 24px;
            transition: transform 0.2s ease;
        }

            .close-btn i:hover {
                transform: scale(1.2);
            }

        .auto-style1 {
            width: 122px;
        }

        .hiddencol {
            display: none;
        }

        .viscol {
            display: table-cell;
        }

        #pdfContainer {
            width: 850px;
            height: 1100px;
            overflow: auto; /* 🔥 keeps content inside */
            border: 1px solid #ccc;
        }

        #pdfWrapper {
            transform-origin: top left; /* 🔥 prevents drifting */
        }
    </style>

    <%-- ═══ Redesign (current PSI theme, as Bill Vouching). Page-scoped under
         body.pdfv — this page has no master, so psi-redesign.css is not loaded.
         Original markup: PDFViewer.aspx.bak_predesign ═══ --%>
    <style>
        body.pdfv {
            margin: 0; background: #f1f5fb !important;
            font-family: 'Segoe UI', system-ui, Arial, Helvetica, sans-serif;
            color: #1e293b;
        }

        /* Page header (same blue bar as the redesigned forms) */
        .pdfv-header {
            position: sticky; top: 0; z-index: 50;
            display: flex; align-items: center; gap: 10px;
            margin: 12px 16px 12px; padding: 14px 20px 12px;
            background: linear-gradient(135deg, #1d4ed8 0%, #3b82f6 100%);
            border-radius: 14px; box-shadow: 0 6px 18px rgba(29, 78, 216, .22);
        }
        .pdfv-header__icon {
            width: 34px; height: 34px; border-radius: 8px; background: rgba(255,255,255,.18);
            display: flex; align-items: center; justify-content: center; font-size: 16px;
        }
        .pdfv-title { font-size: 18px; font-weight: 800; color: #fff; letter-spacing: -.02em; text-shadow: 0 2px 6px rgba(0,0,0,.18); }
        .pdfv-subtitle { font-size: 11px; color: rgba(255,255,255,.78); }

        /* Two-column layout: PDF card | form card */
        .pdfv table.pdfv-layout {
            border: none !important; background: transparent !important;
            border-collapse: separate; border-spacing: 16px 0; margin: 0 auto;
        }
        .pdfv table.pdfv-layout > tbody > tr > td { border: none !important; }

        /* PDF preview card */
        .pdfv .pdfv-pdfcell {
            background: #fff; border-radius: 14px; padding: 10px !important;
            box-shadow: 0 1px 2px rgba(15,23,42,.06), 0 8px 24px rgba(15,23,42,.08);
            border: 1px solid #e2e8f0 !important;
        }
        .pdfv .pdfv-zoom { display: flex; gap: 6px; margin-bottom: 8px; }
        .pdfv .pdfv-zoom button {
            width: 32px; height: 28px; border: 1.5px solid #bfd3f6; border-radius: 6px;
            background: #fff; color: #1d4ed8; font-size: 16px; font-weight: 700; cursor: pointer; line-height: 1;
        }
        .pdfv .pdfv-zoom button:hover { background: #eff6ff; border-color: #2563eb; }
        .pdfv #pdfContainer { border: 1px solid #e2e8f0 !important; border-radius: 10px; background: #f8fafc; }

        /* Form card */
        .pdfv .pdfv-formcell {
            vertical-align: top; background: #fff !important; border-radius: 14px !important;
            padding: 0 !important; overflow: hidden;
            box-shadow: 0 1px 2px rgba(15,23,42,.06), 0 8px 24px rgba(15,23,42,.08);
            border: 1px solid #e2e8f0 !important;
        }
        .pdfv .pdfv-sechd {
            display: flex; align-items: center; gap: 8px;
            padding: 9px 16px; color: #fff; font-size: 12px; font-weight: 700;
            letter-spacing: .06em; text-transform: uppercase;
            background: linear-gradient(90deg, #2563eb 0%, #60a5fa 100%);
        }
        .pdfv .pdfv-sechd__dot { width: 6px; height: 6px; border-radius: 50%; background: rgba(255,255,255,.85); }
        .pdfv .pdfv-formbody { padding: 18px 16px 16px; }
        .pdfv .pdfv-formbody > table { padding-left: 0 !important; }

        /* Labels */
        .pdfv .auto-style1, .pdfv .auto-style1 span {
            font-family: 'Segoe UI', system-ui, Arial, sans-serif !important;
            font-size: 12px !important; font-weight: 600 !important; color: #334155 !important;
            text-align: right; padding-right: 14px; white-space: nowrap; width: 150px;
            vertical-align: middle;
        }
        .pdfv .pdfv-formbody td { padding-top: 3px; padding-bottom: 3px; }

        /* Inputs / selects / textareas */
        .pdfv .pdfv-formbody select,
        .pdfv .pdfv-formbody input[type="text"],
        .pdfv .pdfv-formbody textarea {
            font-family: 'Segoe UI', system-ui, Arial, sans-serif !important; font-size: 12px !important;
            border: 1px solid #c7d7f2 !important; border-radius: 6px !important;
            background-color: #fff; color: #1e293b; box-sizing: border-box; outline: none;
        }
        .pdfv .pdfv-formbody select,
        .pdfv .pdfv-formbody input[type="text"] { height: 26px !important; padding: 0 8px !important; }
        .pdfv .pdfv-formbody textarea { padding: 6px 8px !important; min-height: 44px; }
        .pdfv .pdfv-formbody select:focus,
        .pdfv .pdfv-formbody input[type="text"]:focus,
        .pdfv .pdfv-formbody textarea:focus { border-color: #2563eb !important; box-shadow: 0 0 0 3px rgba(37,99,235,.15); }
        .pdfv .pdfv-formbody input[disabled], .pdfv .pdfv-formbody input[readonly],
        .pdfv .pdfv-formbody .txtbox_disable { background: #eef6ee !important; color: #334155; }
        .pdfv .pdfv-formbody input[id$="txtDate"] { width: 150px !important; font-weight: 700; }

        /* Buttons: blue by default (…, New, calendar) */
        .pdfv .pdfv-formbody .btn, .pdfv .pdfv-formbody input.btn, .pdfv .pdfv-formbody button.btn {
            height: 26px; min-width: 36px; padding: 0 12px !important;
            font-family: 'Segoe UI', system-ui, Arial, sans-serif !important; font-size: 12px !important; font-weight: 600 !important;
            color: #fff !important; border: none !important; border-radius: 6px !important;
            background: linear-gradient(135deg, #1d4ed8 0%, #3b82f6 100%) !important; cursor: pointer;
        }
        .pdfv .pdfv-formbody [id$="divdt"] { position: relative !important; display: inline-block; margin-left: 6px; }
        .pdfv .pdfv-formbody [id$="UpdatePaneldate"] td { padding: 0 !important; vertical-align: middle; }
        .pdfv .pdfv-formbody [id$="UpdatePaneldate"] td[style*="padding-bottom"] { padding-bottom: 0 !important; }

        /* Bottom actions: Add / Update green, Delete red, List / Reset / Report / Back outlined */
        .pdfv .pdfv-formbody input[id$="btnAdd"], .pdfv .pdfv-formbody input[id$="Btnupdate"] {
            background: linear-gradient(135deg, #15803d 0%, #16a34a 100%) !important; min-width: 64px;
        }
        .pdfv .pdfv-formbody input[id$="btnDelete"] { background: linear-gradient(135deg, #b91c1c 0%, #ef4444 100%) !important; min-width: 64px; }
        .pdfv .pdfv-formbody input[id$="btnList"], .pdfv .pdfv-formbody input[id$="btnreset"],
        .pdfv .pdfv-formbody input[id$="btnReport"], .pdfv .pdfv-formbody input[id$="btnback"] {
            background: #fff !important; color: #2563eb !important; border: 1.5px solid #bfd3f6 !important; min-width: 64px;
        }
        .pdfv .pdfv-formbody input[id$="btnList"]:hover, .pdfv .pdfv-formbody input[id$="btnreset"]:hover,
        .pdfv .pdfv-formbody input[id$="btnReport"]:hover, .pdfv .pdfv-formbody input[id$="btnback"]:hover { background: #eff6ff !important; border-color: #2563eb !important; }
        .pdfv .pdfv-actions { padding-left: 0 !important; padding-top: 10px !important; border-top: 1px solid #e2e8f0; }
        .pdfv .pdfv-actions input { margin-right: 6px; }

        /* Ledger grids (Credit / Debit, PV, TDS) */
        .pdfv .pdfv-formbody table[id*="gvw"], .pdfv .pdfv-formbody table[id*="gvPV"] {
            border-collapse: separate !important; border-spacing: 0; border: 1px solid #d6e2ee !important;
            border-radius: 8px; overflow: hidden; background: #fff;
        }
        /* Grid theme: same as the report grids (Quotation Followup / Sales Order
           Register): header #24598c, alternate rows #e8f1fb, hover #fff2d6,
           totals footer #1d4e7e. */
        .pdfv .pdfv-formbody .grd_head, .pdfv .pdfv-formbody .grd_head th, .pdfv .pdfv-formbody th {
            background: #24598c !important; background-image: none !important; color: #fff !important;
            font-family: 'Segoe UI', system-ui, Arial, sans-serif !important; font-size: 13px !important; font-weight: 600 !important;
            border: none !important; border-right: 1px solid #3a6d9e !important; padding: 5px 8px !important; white-space: nowrap;
        }
        .pdfv .pdfv-formbody .grd_head > th:last-child { border-right: none !important; }
        .pdfv .pdfv-formbody .grd_content > td, .pdfv .pdfv-formbody .grd_altcolrs > td {
            background: #fff !important; border: none !important; border-bottom: 1px solid #e3ebf3 !important;
            padding: 3px 8px !important; line-height: 18px; vertical-align: middle;
        }
        .pdfv .pdfv-formbody .grd_altcolrs > td { background: #e8f1fb !important; }
        .pdfv .pdfv-formbody .grd_content:hover > td, .pdfv .pdfv-formbody .grd_altcolrs:hover > td { background: #fff2d6 !important; }
        /* Totals footer (inline #3c4f8f blocks) → theme footer blue */
        .pdfv .pdfv-formbody [style*="#3c4f8f"], .pdfv .pdfv-formbody [style*="#3C4F8F"] {
            background-color: #1d4e7e !important; color: #fff !important;
        }
        .pdfv .pdfv-formbody tr:last-child > td[style*="3c4f8f" i] { border: none !important; }
        .pdfv .pdfv-formbody table[id*="gvw"] tr:last-child > td,
        .pdfv .pdfv-formbody table[id*="gvPV"] tr:last-child > td { padding: 0 !important; background: #1d4e7e !important; border: none !important; }
        /* New button inside the grids: same steel blue as the grid heading */
        .pdfv .pdfv-formbody table[id*="gv"] input.btn {
            background: #24598c !important; background-image: none !important; color: #fff !important;
            border: 1px solid #1d4e7e !important; border-radius: 6px !important;
            box-shadow: 0 1px 2px rgba(29,78,126,.25);
        }
        .pdfv .pdfv-formbody table[id*="gv"] input.btn:hover { background: #1d4e7e !important; }
        .pdfv .pdfv-formbody table[id*="gvw"] a, .pdfv .pdfv-formbody table[id*="gvPV"] a {
            color: #dc2626 !important; font-weight: 600; font-size: 12px; text-decoration: none;
        }
        .pdfv .pdfv-formbody table[id*="gvw"] a:hover, .pdfv .pdfv-formbody table[id*="gvPV"] a:hover { text-decoration: underline; }

        /* Section titles inside the form (Payment Voucher, TDS Payable) */
        .pdfv .pdfv-formbody b {
            display: inline-block; margin-top: 6px; padding: 5px 14px; border-radius: 999px;
            background: #eff6ff; color: #1d4ed8; font-size: 12px; letter-spacing: .04em; text-transform: uppercase;
        }
        /* ── One straight label column / control column from top to bottom ──
           The form is several nested tables (Supplier, Voucher Type…, Payment
           Voucher, TDS). Every label cell gets the same fixed width and no table
           adds its own spacing or indent, so all controls start at one x. */
        .pdfv .pdfv-formbody table:not([id*="gvw"]):not([id*="gvPV"]) { border-collapse: collapse; border-spacing: 0; }
        .pdfv .pdfv-formbody td { padding-left: 0 !important; padding-right: 0 !important; }
        .pdfv .pdfv-formbody td[style*="padding-left"] { padding-left: 0 !important; }
        /* Labels: right-aligned in a narrow column, wrapping when long
           (e.g. "Voucher Classification"); fields start right after. */
        .pdfv .pdfv-formbody td.auto-style1 {
            width: 120px !important; min-width: 120px !important; max-width: 120px !important;
            box-sizing: border-box; padding: 2px 12px 2px 8px !important;
            text-align: right !important; white-space: normal !important; line-height: 1.25;
        }
        .pdfv .pdfv-formbody td.auto-style1 .auto-style1 { width: auto !important; padding: 0 !important; }
        .pdfv .pdfv-formbody > table { width: 700px; margin: 0 auto; }
        .pdfv .pdfv-formbody table table:not([id*="gvw"]):not([id*="gvPV"]) { width: auto !important; }
        /* Same width for every field */
        .pdfv .pdfv-formbody select,
        .pdfv .pdfv-formbody input[id$="txtRef"],
        .pdfv .pdfv-formbody input[id$="txtGSTNO"],
        .pdfv .pdfv-formbody textarea { width: 320px !important; }
        .pdfv .pdfv-formbody [id*="usrctrlSupplier"] input[id*="txtsearch"] { width: 320px !important; }
        /* Read-only grids hide New / Delete only in the header and footer; the
           row cells stayed and left an empty strip on the right. Hide any grid
           cell whose only content is a hidden control. */
        .pdfv .pdfv-formbody table[id*="gv"] td:has(> .hiddencol):not(:has(> :not(.hiddencol))) { display: none !important; }
        .pdfv .pdfv-formbody [id$="pnlsupplier"] td { vertical-align: middle; }
        .pdfv .pdfv-formbody [id$="pnlsupplier"] input.btn { margin-left: 6px; }
        /* Grids start at the control column and line up with the fields */
        .pdfv .pdfv-formbody table[id*="gvw"], .pdfv .pdfv-formbody table[id*="gvPV"] { margin-left: 0 !important; }
        /* Approved + action buttons */
        .pdfv .pdfv-formbody td.pdfv-actions { text-align: center !important; padding-top: 12px !important; }
        .pdfv .pdfv-actions input { margin: 0 3px !important; }

        .pdfv .pdfv-formbody input[type="checkbox"] { accent-color: #2563eb; margin-right: .4em; vertical-align: middle; }
        .pdfv .pdfv-formbody label { font-size: 12px; font-weight: 600; color: #334155; }
    </style>
    
    <%--   <script type="text/javascript">
       function closeTemplatePopupReq() {
           

           // close the popup panel
           var panel = document.getElementById("<%= pnltemplate.ClientID %>");
        if (panel) panel.style.display = "none";

        // trigger hidden field postback
        var hidden = document.getElementById("<%= hidTemplate.ClientID %>");
        if (hidden) hidden.value = new Date().getTime();

        __doPostBack("<%= hidTemplate.ClientID %>", "");
    }
</script>--%>
</head>
<body class="pdfv">
    <script type="text/javascript" language="javascript" src="../js/datetimepicker.js"></script>
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <%--<script language='javascript' src="../js/calendar-setup.js?v=1" type="text/javascript"></script>--%>
    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>
    <script type="text/javascript" lang="javascript" src="../js/ideavalidation.js?v=1"></script>
    <script lang="javascript" src="../js/PDFViewer.js?v=1.62" type="text/javascript"></script>
    <script type="text/javascript" lang="javascript" src="../js/sweetalert2@11.js"></script>
     <script language='javascript' src="../js/sweetalert2@11.js"></script>


    <link href="../css/stylz.css" rel="stylesheet" type="text/css" />
    <link href="../css/GridStyle.css" rel="stylesheet" type="text/css" />
    <link href="../css/calendar-win2k-cold-1.css" rel="stylesheet" type="text/css" />
    <link href="../css/stylz_rept.css" rel="stylesheet" />
    <form id="form1" runat="server" autocomplete="off">

        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="~/webservice/SearchList.asmx"></asp:ServiceReference>
                <asp:ServiceReference Path="~/webservice/VoucherService.asmx"></asp:ServiceReference>

            </Services>
        </asp:ScriptManager>
        <asp:HiddenField runat="server" ID="hidTemplate" />
        <asp:HiddenField ID="hidGUID" runat="Server"></asp:HiddenField>
        <asp:HiddenField ID="HidFileId" runat="Server"></asp:HiddenField>
        <asp:HiddenField ID="Hidvoucher" runat="server" />
        <asp:HiddenField ID="hidCreditAmt" runat="server" />
        <asp:HiddenField ID="hiddebitAmt" runat="server" />
        <asp:HiddenField ID="hidcurdate" runat="server" />
        <asp:UpdatePanel ID="upnlhid" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
        <asp:HiddenField ID="hidSupplierID" runat="server"></asp:HiddenField>
        <asp:HiddenField ID="hidSupplierName" runat="server"></asp:HiddenField>

            </ContentTemplate>
        </asp:UpdatePanel>
        <asp:HiddenField ID="hidSupplierSelect" runat="server" />
        <asp:HiddenField ID="hidSupplierclear" runat="server" />


        <asp:HiddenField ID="hidFiledata" runat="server" />
        <asp:HiddenField ID="hidCreditLadgerName" runat="server" />
        <asp:HiddenField ID="hidCreditLadgerId" runat="server" />
        <asp:HiddenField ID="hidCredittotal" runat="server" />
        <asp:HiddenField ID="hidDebitLadgerName" runat="server" />
        <asp:HiddenField ID="hidDebitLadgerId" runat="server" />

        <%-- PV--%>
        <asp:HiddenField ID="hidPVCreditLadgerName" runat="server" />
        <asp:HiddenField ID="hidPVCreditLadgerId" runat="server" />
        <asp:HiddenField ID="hidPVDebitLadgerName" runat="server" />
        <asp:HiddenField ID="hidPVDebitLadgerId" runat="server" />
        <asp:HiddenField ID="hidPVCreditAmt" runat="server" />
        <asp:HiddenField ID="hidPVdebitAmt" runat="server" />
        <asp:HiddenField ID="hidvouchertype" runat="server" />
        <%-- PV--%>


        <%-- TDS--%>
        <asp:HiddenField ID="hidTDSCreditLadgerName" runat="server" />
        <asp:HiddenField ID="hidTDSCreditLadgerId" runat="server" />
        <asp:HiddenField ID="hidTDSDebitLadgerName" runat="server" />
        <asp:HiddenField ID="hidTDSDebitLadgerId" runat="server" />
        <asp:HiddenField ID="hidTDSCreditAmt" runat="server" />
        <asp:HiddenField ID="hidTDSdebitAmt" runat="server" />
        <asp:HiddenField ID="hidid" runat="server" />
        <asp:HiddenField ID="hidTotalamt" runat="server" />
        <asp:HiddenField ID="hidPvTotalamt" runat="server" />
        <asp:HiddenField ID="hidTdsTotalamt" runat="server" />

        <asp:HiddenField ID="hidPaymentvouchertypeid" runat="server" />
        <asp:HiddenField ID="hidtdspayabletypeid" runat="server" />
        <asp:HiddenField ID="HidTDSPayableLedgerid" runat="server" />
        <asp:HiddenField ID="hidPrevSupplierID" runat="server" />
        <asp:HiddenField ID="hidGID" runat="server" />
        <asp:HiddenField ID="hiddate" runat="server" />
        <asp:HiddenField ID="hidStartDt" runat="server" />
        <asp:HiddenField ID="hidEndDt" runat="server" />

        <asp:HiddenField ID="hidSupplieridPre" runat="server"></asp:HiddenField>
        <asp:HiddenField ID="hidSuppliernamePre" runat="server"></asp:HiddenField>
        <asp:HiddenField ID="HidSupplierBR" runat="server" />


        <asp:HiddenField ID="HidcreditBR" runat="server" />
        <asp:HiddenField ID="hiddebitBR" runat="server" />
        <asp:HiddenField ID="HidPVCreditBR" runat="server" />

        <asp:HiddenField ID="hidFA_LedgerType" runat="server" />
        <asp:HiddenField ID="HidErrorOccur" runat="server" />
        <asp:HiddenField ID="HidRights" runat="server" />
           <asp:HiddenField ID="HidclientConfirm" runat="server" />
        <asp:HiddenField ID="HidPostBack" runat="server" />


        <%-- TDS--%>
        <div class="pdfv-header">
            <div class="pdfv-header__icon">&#129534;</div>
            <div>
                <div class="pdfv-title">Digital Bill Voucher Data Entry</div>
                <div class="pdfv-subtitle">Finance / Bill Vouching</div>
            </div>
        </div>
        <div>
            <script type="text/javascript">

                Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function (sender, args) {
                    if (args.get_error()) {
                        alert(args.get_error().message); // ✅ shows real error
                        args.set_errorHandled(true);
                    }
                });
            </script>
            <asp:UpdatePanel ID="UpdatePanel2" runat="server" ChildrenAsTriggers="False"
                UpdateMode="Conditional">
                <ContentTemplate>
                    <table align="center" border="0" class="pdfv-layout">
                        <%-- <tr>
                <td>
                 <button type="button" id="btnct" runat="server" class="btn hiddencol" onclick="openTemplateWindow()">Choose templates</button>

                </td>

            </tr>--%>
                        <tr style="border-color: transparent">
                            <td></td>
                        </tr>
                        <tr>
                            <asp:Panel ID="pnlpdfprev" runat="server">
                                <td style="vertical-align: top;" class="pdfv-pdfcell">
                                    <div class="pdfv-zoom">
                                    <button onclick="zoomIn()" title="Zoom in">+</button>
                                    <button onclick="zoomOut()" title="Zoom out">&#8722;</button>
                                    </div>

                                    <div id="pdfContainer">
                                        <div id="pdfWrapper">
                                            <iframe id="pdfPreview" width="850" height="1100" runat="server" data-loaded="0"></iframe>
                                        </div>

                                    </div>


                                    <%-- <div id="imageContainer">
                                    <div id="imageWrapper">
                                        <iframe id="pdfPreview" width="800" height="1000" data-loaded="0"></iframe>
                                    </div>
                                </div>--%>
                                </td>
                            </asp:Panel>
                            <asp:Panel ID="pnlpdfprev1" runat="server">
                                <td>

                                    <iframe id="pdfPreview1" width="1500px" height="1000px"></iframe>

                                </td>
                            </asp:Panel>
                            <td class="pdfv-formcell">
                                <div class="pdfv-sechd"><div class="pdfv-sechd__dot"></div>Voucher Details</div>
                                <div class="pdfv-formbody">
                                <asp:UpdatePanel ID="UpdatePanel1" runat="server" ChildrenAsTriggers="False"
                                    UpdateMode="Conditional">
                                    <ContentTemplate>

                                        <table width="700" align="center" style="align-items: flex-start; padding-left: 50px;">


                                            <tr>

                                                <td class="auto-style1">Voucher Classification  </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlVochClass" TabIndex="1" OnSelectedIndexChanged="ddlVochClass_SelectedIndexChanged" onchange="fnclear_voucher()"
                                                        runat="server" CssClass="txtbox_big" Width="230" AutoPostBack="true">
                                                        <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                                                        <asp:ListItem Text="Purchase Receipt" Value="1"> </asp:ListItem>
                                                        <asp:ListItem Text="Asset Purchase" Value="2"> </asp:ListItem>
                                                        <asp:ListItem Text="Expenses" Value="3"> </asp:ListItem>

                                                    </asp:DropDownList>
                                                </td>

                                            </tr>
                                            <tr>

                                                <td class="auto-style1">GST  </td>
                                                <td>
                                                    <asp:DropDownList ID="DDlGST" TabIndex="2" OnSelectedIndexChanged="DDlGST_SelectedIndexChanged" AutoPostBack="true"
                                                        runat="server" CssClass="txtbox_big" Width="230">
                                                        <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                                                        <asp:ListItem Text="Yes" Value="1"> </asp:ListItem>
                                                        <asp:ListItem Text="No" Value="2"> </asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>

                                            </tr>
                                            <tr>

                                                <td class="auto-style1">TDS  </td>
                                                <td> 
                                                    <asp:DropDownList ID="DDlTds" TabIndex="3" OnSelectedIndexChanged="DDlTds_SelectedIndexChanged"  AutoPostBack="true"
                                                        runat="server" CssClass="txtbox_big" Width="230">
                                                        <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                                                        <asp:ListItem Text="Yes" Value="1"> </asp:ListItem>
                                                        <asp:ListItem Text="No" Value="2"> </asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>

                                            </tr>
                                            <tr>

                                                <td class="auto-style1">Payment Type  </td>
                                                <td>
                                                    <asp:DropDownList ID="DDlType" TabIndex="4" OnSelectedIndexChanged="DDlType_SelectedIndexChanged" AutoPostBack="true"
                                                        runat="server" CssClass="txtbox_big" Width="230">
                                                        <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                                                        <asp:ListItem Text="Credit" Value="1"> </asp:ListItem>
                                                        <asp:ListItem Text="Paid" Value="2"> </asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>

                                            </tr>
                                            <tr>
                                                <td colspan="4">
                                                    <asp:Panel ID="pnlsupplier" runat="server" CssClass="hiddencol">
                                                        <table cellspacing="0" cellpadding="0" width="350" border="0">
                                                            <tr>
                                                                <td class="auto-style1">Supplier</td>
                                                                <td width="350" colspan="3" style="padding-left: 70px">
                                                                    <table cellspacing="0" cellpadding="0" width="350" border="0">
                                                                        <tbody>
                                                                            <tr>
                                                                                <td width="285">
                                                                                    <usrctrl:SearchList ID="usrctrlSupplier" TabIndex="5" runat="server" MaxLength="50"
                                                                                        UsrCtrlListWidth="278" UsrCtrlWidth="276" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnSupplierselected();"
                                                                                        ValidateJsFn="fnSupplierValidate();" WebServiceName="SearchList" WebFunctionName="GetSuppData"></usrctrl:SearchList>
                                                                                </td>
                                                                                <td>
                                                                                    <input id="btnSearch" class="btn" tabindex="6" onclick="fnSupplierSearch(1);" type="button" visible="false"
                                                                                        value="..." runat="server" />
                                                                                </td>
                                                                                <td>
                                                                                    <input id="btnnew" class="btn" tabindex="7" onclick="fnSupplierSearch(2);" type="button"
                                                                                        value="New" runat="server" />
                                                                                </td>
                                                                            </tr>
                                                                        </tbody>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </asp:Panel>
                                                </td>
                                            </tr>


                                            <tr>
                                                <td height="5px"></td>
                                            </tr>
                                            <tr>
                                                <td colspan="3">
                                                    <asp:Panel ID="pnlfields" CssClass="hiddencol" runat="server">
                                                        <table>
                                                            <tr>
                                                                <td class="auto-style1">Voucher Type
                                                                </td>
                                                                <td>
                                                                    <asp:DropDownList ID="cboVoucherType" TabIndex="8" runat="server" Width="230" OnTextChanged="cboVoucherType_TextChanged" AutoPostBack="true" CssClass="txtbox">
                                                                    </asp:DropDownList>
                                                                </td>
                                                                <td></td>
                                                            </tr>

                                                            <tr>

                                                                <td class="auto-style1">Template  </td>
                                                                <td>
                                                                    <asp:UpdatePanel ID="upnlTemplate" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
                                                                        <ContentTemplate>
                                                                               <asp:DropDownList ID="cboTemplate" onchange="fnTemplateChange();" TabIndex="9"
       runat="server" CssClass="txtbox_big" Width="230">
   </asp:DropDownList>
                                                                        </contenttemplate>                                                                            
                                                                    </asp:UpdatePanel>
                                                                 
                                                                </td>

                                                            </tr>
                                                            <tr>
                                                                <td height="10px"></td>
                                                            </tr>
                                                            <tr>
                                                                <td class="auto-style1">Date  </td>
                                                                <td width="195">

                                                                    <asp:UpdatePanel ID="UpdatePaneldate" runat="server" RenderMode="Inline" ChildrenAsTriggers="False"
                                                                        UpdateMode="Conditional">
                                                                        <ContentTemplate>
                                                                            <table>
                                                                                <tr>
                                                                                    <td>
                                                                                        <%--<asp:TextBox ID="txtDate" TabIndex="10" runat="server" CssClass="txtbox_disable" ReadOnly="True"
                                                                                            MaxLength="50" BorderWidth="1px" Enabled="false"></asp:TextBox>&nbsp;--%>
                                                                                        <asp:TextBox ID="txtDate" runat="server" ReadOnly="True" CssClass="txtbox_disable"></asp:TextBox>
                                                                                    </td>
                                                                                    <td style="padding-bottom: 20px;">
                                                                                        <div style="position: absolute" id="divdt" runat="server">
                                                                                            <%--   <button id="btndt" class="btn" tabindex="11" type="button"  causesvalidation="false">
                                                                                                ...</button>--%>

                                                                                            <button id="btndt" runat="server" class="btn" tabindex="11" type="button">...</button>
                                                                                        </div>
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </ContentTemplate>
                                                                    </asp:UpdatePanel>
                                                                </td>
                                                            </tr>

                                                            <tr>
                                                                <td height="10px"></td>
                                                            </tr>
                                                            <tr>
                                                                <td class="auto-style1">Ref
                                                                </td>
                                                                <td width="326">
                                                                    <asp:TextBox ID="txtRef" TabIndex="12" runat="server" MaxLength="50" Width="258" CssClass="txtbox"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td height="10px"></td>
                                                            </tr>
                                                            <tr>

                                                                <asp:Panel ID="pnlCredit" runat="server" HorizontalAlign="left" CssClass="ScrollGrid_header">
                                                                    <td class="auto-style1">Credit</td>
                                                                    <td>
                                                                        <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                            <tr>
                                                                                <td align="left">

                                                                                    <asp:GridView ID="gvwCredit" runat="server" AutoGenerateColumns="False" 
                                                                                        ShowHeader="true" AllowSorting="True" ShowFooter="true" Width="300px" OnRowCommand="gvwCredit_RowCommand"
                                                                                        OnRowDeleting="gvwCredit_RowDeleting">
                                                                                        <RowStyle CssClass="grd_content"></RowStyle>
                                                                                        <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                                                                        <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                                                                        <Columns>
                                                                                            <asp:TemplateField HeaderText="LedgerId" HeaderStyle-Width="80" ControlStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol">
                                                                                                <ItemStyle CssClass="hiddencol" Width="70" HorizontalAlign="center"></ItemStyle>
                                                                                                <ItemTemplate>
                                                                                                    <asp:TextBox ID="txtLedgerId" runat="server" Style="text-align: right" CssClass="hiddencol" Width="90"
                                                                                                        MaxLength="5" TabIndex="14" Height="20" AutoPostBack="false">
                                                                                                    </asp:TextBox>
                                                                                                </ItemTemplate>

                                                                                            </asp:TemplateField>
                                                                                            <asp:TemplateField HeaderText="Ledgers" HeaderStyle-Width="150">

                                                                                                <ItemTemplate>
                                                                                                    <usrctrl:SearchList ID="usrctrlcreditledgers" TabIndex="0" runat="server" MaxLength="50"
                                                                                                        UsrCtrlListWidth="278" UsrCtrlWidth="276" ListHeight="170" DelayTime="250" ItemSelectedJsFn="creditledgerselected(this);"
                                                                                                        ValidateJsFn="fnledgerValidate(this);" WebServiceName="VoucherService" WebFunctionName="GetLedgervoucherSearch"></usrctrl:SearchList>

                                                                                                </ItemTemplate>
                                                                                                <ItemStyle CssClass="pad_width" Width="70" HorizontalAlign="center" />
                                                                                                <FooterTemplate>
                                                                                                    <div style="padding: 5px 5px 5px 10px; background-color: #3c4f8f; color: #FFFFFF">
                                                                                                        <asp:Label ID="lblFootertotal" runat="server" Text="Total" Height="15px" Font-Bold="true" />
                                                                                                    </div>
                                                                                                </FooterTemplate>
                                                                                            </asp:TemplateField>

                                                                                            <asp:TemplateField HeaderText="Amount" HeaderStyle-Width="80">
                                                                                                <ItemStyle CssClass="pad_width" Width="70" HorizontalAlign="center"></ItemStyle>
                                                                                                <ItemTemplate>
                                                                                                    <asp:TextBox ID="txtAmount" runat="server" Style="text-align: right" CssClass="txtbox" Width="90" onkeypress="return fn_AllowonlyNumeric(this,event);" AutoPostBack="true" OnTextChanged="txtAmount_TextChanged" onkeyup="fnAmountchange(this);"
                                                                                                        MaxLength="9" TabIndex="0" Height="20" onfocus="if(this.value=='0') this.value='';" onblur="if(this.value=='') this.value='0';">
                                                                                                    </asp:TextBox>

                                                                                                </ItemTemplate>
                                                                                                <FooterTemplate>
                                                                                                    <div style="padding: 5px 5px 5px 10px; background-color: #3c4f8f; color: #FFFFFF; text-align: right">
                                                                                                        <asp:Label ID="lblTotvalue" runat="server" Style="text-align: right" Height="15px" Font-Bold="true" />
                                                                                                    </div>
                                                                                                </FooterTemplate>
                                                                                            </asp:TemplateField>
                                                                                            <asp:TemplateField HeaderText="RequiresBR" HeaderStyle-Width="80" ControlStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol">
                                                                                                <ItemStyle CssClass="hiddencol" Width="70" HorizontalAlign="center"></ItemStyle>
                                                                                                <ItemTemplate>
                                                                                                    <asp:TextBox ID="txtRequiresBR" runat="server" Style="text-align: right" CssClass="hiddencol" Width="90"
                                                                                                        MaxLength="5" TabIndex="14" Height="20" AutoPostBack="false">
                                                                                                    </asp:TextBox>
                                                                                                </ItemTemplate>

                                                                                            </asp:TemplateField>
                                                                                            <asp:TemplateField HeaderText="New">
                                                                                                <ItemTemplate>
                                                                                                    <asp:Button ID="btnNew" CssClass="btn" CommandName="ADD" CausesValidation="false" TabIndex="0"
                                                                                                        UseSubmitBehavior="false"
                                                                                                        runat="server" Text="New" />
                                                                                                </ItemTemplate>
                                                                                                <FooterTemplate>
                                                                                                    <div style="padding: 5px 5px 5px 10px; background-color: #3c4f8f; color: #FFFFFF">
                                                                                                        <asp:Label ID="lblFootertotal1" runat="server" Text=" " Height="15px" Font-Bold="true" />
                                                                                                    </div>
                                                                                                </FooterTemplate>
                                                                                            </asp:TemplateField>
                                                                                            <asp:CommandField ShowDeleteButton="true" HeaderText="Delete" FooterStyle-BackColor="#3c4f8f"></asp:CommandField>

                                                                                        </Columns>
                                                                                    </asp:GridView>

                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </td>
                                                                </asp:Panel>
                                                            </tr>
                                                            <tr>
                                                                <td height="10px"></td>
                                                            </tr>
                                                            <tr>

                                                                <asp:Panel ID="pnlDebit" runat="server" HorizontalAlign="left" CssClass="ScrollGrid_header">
                                                                    <td class="auto-style1">Debit</td>
                                                                    <td>
                                                                        <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                            <tr>
                                                                                <td align="left">

                                                                                    <asp:GridView ID="gvwDebit" runat="server" AutoGenerateColumns="False" OnRowCommand="gvwDebit_RowCommand" OnRowDeleting="gvwDebit_RowDeleting" 
                                                                                        ShowHeader="true" AllowSorting="True" ShowFooter="true" Width="300px">
                                                                                        <RowStyle CssClass="grd_content"></RowStyle>
                                                                                        <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                                                                        <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                                                                        <Columns>
                                                                                            <asp:TemplateField HeaderText="LedgerId" HeaderStyle-Width="80" ControlStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol">
                                                                                                <ItemStyle CssClass="hiddencol" Width="70" HorizontalAlign="center"></ItemStyle>
                                                                                                <ItemTemplate>
                                                                                                    <asp:TextBox ID="txtLedgerId" runat="server" Style="text-align: right" CssClass="hiddencol" Width="90"
                                                                                                        MaxLength="5" TabIndex="20" Height="20" AutoPostBack="false">
                                                                                                    </asp:TextBox>
                                                                                                </ItemTemplate>

                                                                                            </asp:TemplateField>
                                                                                            <asp:TemplateField HeaderText="Ledgers" HeaderStyle-Width="150">

                                                                                                <ItemTemplate>
                                                                                                    <usrctrl:SearchList ID="usrctrldebitledgers" TabIndex="0" runat="server" MaxLength="50"
                                                                                                        UsrCtrlListWidth="278" UsrCtrlWidth="276" ListHeight="170" DelayTime="250" ItemSelectedJsFn="Debitledgerselected(this);"
                                                                                                        ValidateJsFn="fnDebitledgerValidate(this);" WebServiceName="VoucherService" WebFunctionName="GetLedgervoucherSearch"></usrctrl:SearchList>

                                                                                                </ItemTemplate>


                                                                                                <ItemStyle CssClass="pad_width" Width="70" HorizontalAlign="center" />
                                                                                                <FooterTemplate>
                                                                                                    <div style="padding: 5px 5px 5px 10px; background-color: #3c4f8f; color: #FFFFFF">
                                                                                                        <asp:Label ID="lblFootertotal" runat="server" Text="Total" Height="15px" Font-Bold="true" />
                                                                                                    </div>
                                                                                                </FooterTemplate>
                                                                                            </asp:TemplateField>

                                                                                            <asp:TemplateField HeaderText="Amount" HeaderStyle-Width="80">
                                                                                                <ItemStyle CssClass="pad_width" Width="70" HorizontalAlign="center"></ItemStyle>
                                                                                                <ItemTemplate>
                                                                                                    <asp:TextBox ID="txtdebitAmount" runat="server" Style="text-align: right" CssClass="txtbox" Width="90" onkeypress="return fn_AllowonlyNumeric(this,event);" OnTextChanged="txtAmount_TextChangeddebit"
                                                                                                        onkeyup="fnAmountDebitchange(this);" MaxLength="9" TabIndex="0" Height="20" AutoPostBack="true" onfocus="if(this.value=='0') this.value='';" onblur="if(this.value=='') this.value='0';">
                                                                                                    </asp:TextBox>
                                                                                                </ItemTemplate>
                                                                                                <FooterTemplate>
                                                                                                    <div style="padding: 5px 5px 5px 10px; background-color: #3c4f8f; color: #FFFFFF; text-align: right">
                                                                                                        <asp:Label ID="lblTotvalue" runat="server" Style="text-align: right" Height="15px" Font-Bold="true" />
                                                                                                    </div>
                                                                                                </FooterTemplate>
                                                                                            </asp:TemplateField>
                                                                                            <asp:TemplateField HeaderText="RequiresBR" HeaderStyle-Width="80" ControlStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol">
                                                                                                <ItemStyle CssClass="hiddencol" Width="70" HorizontalAlign="center"></ItemStyle>
                                                                                                <ItemTemplate>
                                                                                                    <asp:TextBox ID="txtdebitRequiresBR" runat="server" Style="text-align: right" CssClass="hiddencol" Width="90"
                                                                                                        MaxLength="5" TabIndex="0" Height="20" AutoPostBack="false">
                                                                                                    </asp:TextBox>
                                                                                                </ItemTemplate>

                                                                                            </asp:TemplateField>

                                                                                            <asp:TemplateField HeaderText="New">
                                                                                                <ItemTemplate>
                                                                                                    <asp:Button ID="btnNew" CssClass="btn" CommandName="ADD" CausesValidation="false" TabIndex="0"
                                                                                                        UseSubmitBehavior="false"
                                                                                                        runat="server" Text="New" />
                                                                                                </ItemTemplate>
                                                                                                <FooterTemplate>
                                                                                                    <div style="padding: 5px 5px 5px 10px; background-color: #3c4f8f; color: #FFFFFF">
                                                                                                        <asp:Label ID="lblFootertotal1" runat="server" Text=" " Height="15px" Font-Bold="true" />
                                                                                                    </div>
                                                                                                </FooterTemplate>
                                                                                            </asp:TemplateField>
                                                                                            <asp:CommandField ShowDeleteButton="true" HeaderText="Delete" FooterStyle-BackColor="#3c4f8f"></asp:CommandField>
                                                                                        </Columns>
                                                                                    </asp:GridView>

                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </td>
                                                                </asp:Panel>
                                                            </tr>
                                                            <tr>
                                                                <td height="10px"></td>
                                                            </tr>
                                                            <tr>
                                                                <td class="auto-style1">Narration</td>
                                                                <td>
                                                                    <asp:TextBox ID="txtnar" runat="server" TextMode="MultiLine" Width="260" TabIndex="25"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td height="10px"></td>
                                                            </tr>
                                                            <tr>
                                                                <%--  <asp:Panel ID="Pnlgstno" runat="server" >--%>
                                                                <td class="auto-style1">
                                                                    <asp:Label runat="server" ID="lblGSTno" Text="GST No" class="auto-style1"></asp:Label>
                                                                </td>
                                                                <td width="326">
                                                                    <asp:TextBox ID="txtGSTNO" TabIndex="26" runat="server" MaxLength="15" Width="258" Enabled="false" CssClass="txtbox"></asp:TextBox>
                                                                </td>
                                                                <%--   </asp:Panel>--%>
                                                            </tr>
                                                            <tr>
                                                                <td height="10px"></td>
                                                            </tr>
                                                            <tr>
                                                                <td colspan="4">
                                                                    <asp:Panel ID="PnlPVLinklbl" runat="server" HorizontalAlign="left" CssClass="hiddencol">
                                                                        <table>
                                                                            <tr>
                                                                                <td>

                                                                                    <td colspan="4" align="center">
                                                                                        <b>Payment Voucher</b>
                                                                                    </td>

                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td height="10px"></td>
                                                                            </tr>
                                                                            <tr>

                                                                                <asp:Panel ID="pnlPvlinkcredit" runat="server" HorizontalAlign="left" CssClass="ScrollGrid_header">
                                                                                    <td class="auto-style1">Credit</td>
                                                                                    <td>
                                                                                        <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                                            <tr>
                                                                                                <td align="left">

                                                                                                    <asp:GridView ID="gvPVCredit" runat="server" AutoGenerateColumns="False" 
                                                                                                        ShowHeader="true" AllowSorting="True" ShowFooter="true" Width="300px" OnRowCommand="gvPVCredit_RowCommand" OnRowDeleting="gvPVCredit_RowDeleting">
                                                                                                        <RowStyle CssClass="grd_content"></RowStyle>
                                                                                                        <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                                                                                        <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                                                                                        <Columns>
                                                                                                            <asp:TemplateField HeaderText="LedgerId" HeaderStyle-Width="80" ControlStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol">
                                                                                                                <ItemStyle CssClass="hiddencol" Width="70" HorizontalAlign="center"></ItemStyle>
                                                                                                                <ItemTemplate>
                                                                                                                    <asp:TextBox ID="txtLedgerId" runat="server" Style="text-align: right" CssClass="hiddencol" Width="90"
                                                                                                                        MaxLength="5" TabIndex="28" Height="20" AutoPostBack="false">
                                                                                                                    </asp:TextBox>
                                                                                                                </ItemTemplate>

                                                                                                            </asp:TemplateField>
                                                                                                            <asp:TemplateField HeaderText="Ledgers" HeaderStyle-Width="150">

                                                                                                                <ItemTemplate>
                                                                                                                    <usrctrl:SearchList ID="usrctrlPVcreditledgers" TabIndex="0" runat="server" MaxLength="50"
                                                                                                                        UsrCtrlListWidth="278" UsrCtrlWidth="276" ListHeight="170" DelayTime="250" ItemSelectedJsFn="PVcreditledgerselected(this);"
                                                                                                                        ValidateJsFn="fnPVledgerValidate(this);" WebServiceName="VoucherService" WebFunctionName="GetLedgervoucherSearch_JandP"></usrctrl:SearchList>

                                                                                                                </ItemTemplate>
                                                                                                                <ItemStyle CssClass="pad_width" Width="70" HorizontalAlign="center" />
                                                                                                                <FooterTemplate>
                                                                                                                    <div style="padding: 5px 5px 5px 10px; background-color: #3c4f8f; color: #FFFFFF">
                                                                                                                        <asp:Label ID="lblFootertotal" runat="server" Text="Total" Height="15px" Font-Bold="true" />
                                                                                                                    </div>
                                                                                                                </FooterTemplate>
                                                                                                            </asp:TemplateField>

                                                                                                            <asp:TemplateField HeaderText="Amount" HeaderStyle-Width="80">
                                                                                                                <ItemStyle CssClass="pad_width" Width="70" HorizontalAlign="center"></ItemStyle>
                                                                                                                <ItemTemplate>
                                                                                                                    <asp:TextBox ID="txtAmount" runat="server" Style="text-align: right" CssClass="txtbox" Width="90" onkeypress="fnPVAmountchange(this); return fn_AllowonlyNumeric(this,event);" AutoPostBack="true" OnTextChanged="txtPVAmount_TextChanged" Onkeyup="fnPVAmountchange(this);"
                                                                                                                        MaxLength="9" TabIndex="0" Height="20" onfocus="if(this.value=='0') this.value='';" onblur="if(this.value=='') this.value='0';">
                                                                                                                    </asp:TextBox>

                                                                                                                </ItemTemplate>
                                                                                                                <FooterTemplate>
                                                                                                                    <div style="padding: 5px 5px 5px 10px; background-color: #3c4f8f; color: #FFFFFF; text-align: right">
                                                                                                                        <asp:Label ID="lblTotvalue" runat="server" Style="text-align: right" Height="15px" Font-Bold="true" />
                                                                                                                    </div>
                                                                                                                </FooterTemplate>
                                                                                                            </asp:TemplateField>
                                                                                                            <asp:TemplateField HeaderText="RequiresBR" HeaderStyle-Width="80" ControlStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol">
                                                                                                                <ItemStyle CssClass="hiddencol" Width="70" HorizontalAlign="center"></ItemStyle>
                                                                                                                <ItemTemplate>
                                                                                                                    <asp:TextBox ID="txtPVcreditRequiresBR" runat="server" Style="text-align: right" CssClass="hiddencol" Width="90"
                                                                                                                        MaxLength="5" TabIndex="0" Height="20" AutoPostBack="false">
                                                                                                                    </asp:TextBox>
                                                                                                                </ItemTemplate>

                                                                                                            </asp:TemplateField>
                                                                                                            <asp:TemplateField HeaderText="New">
                                                                                                                <ItemTemplate>
                                                                                                                    <asp:Button ID="btnNew" CssClass="btn" CommandName="ADD" CausesValidation="false" TabIndex="0"
                                                                                                                        UseSubmitBehavior="false"
                                                                                                                        runat="server" Text="New" />
                                                                                                                </ItemTemplate>
                                                                                                                <FooterTemplate>
                                                                                                                    <div style="padding: 5px 5px 5px 10px; background-color: #3c4f8f; color: #FFFFFF">
                                                                                                                        <asp:Label ID="lblFootertotal1" runat="server" Text=" " Height="15px" Font-Bold="true" />
                                                                                                                    </div>
                                                                                                                </FooterTemplate>
                                                                                                            </asp:TemplateField>
                                                                                                            <asp:CommandField ShowDeleteButton="true" HeaderText="Delete" FooterStyle-BackColor="#3c4f8f"></asp:CommandField>

                                                                                                        </Columns>
                                                                                                    </asp:GridView>

                                                                                                </td>
                                                                                            </tr>
                                                                                        </table>
                                                                                    </td>
                                                                                </asp:Panel>
                                                                            </tr>
                                                                            <tr>
                                                                                <td height="10px"></td>
                                                                            </tr>
                                                                            <tr>

                                                                                <asp:Panel ID="pnlPvdebit" runat="server" HorizontalAlign="left" CssClass="ScrollGrid_header">
                                                                                    <td class="auto-style1">Debit</td>
                                                                                    <td>
                                                                                        <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                                            <tr>
                                                                                                <td align="left">

                                                                                                    <asp:GridView ID="gvPVdebit" runat="server" AutoGenerateColumns="False" OnRowCommand="gvPVdebit_RowCommand" OnRowDeleting="gvPVdebit_RowDeleting" 
                                                                                                        ShowHeader="true" AllowSorting="True" ShowFooter="true" Width="300px">
                                                                                                        <RowStyle CssClass="grd_content"></RowStyle>
                                                                                                        <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                                                                                        <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                                                                                        <Columns>
                                                                                                            <asp:TemplateField HeaderText="LedgerId" HeaderStyle-Width="80" ControlStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol">
                                                                                                                <ItemStyle CssClass="hiddencol" Width="70" HorizontalAlign="center"></ItemStyle>
                                                                                                                <ItemTemplate>
                                                                                                                    <asp:TextBox ID="txtLedgerId" runat="server" Style="text-align: right" CssClass="hiddencol" Width="90"
                                                                                                                        MaxLength="5" TabIndex="34" Height="20" AutoPostBack="false">
                                                                                                                    </asp:TextBox>
                                                                                                                </ItemTemplate>

                                                                                                            </asp:TemplateField>
                                                                                                            <asp:TemplateField HeaderText="Ledgers" HeaderStyle-Width="150">

                                                                                                                <ItemTemplate>
                                                                                                                    <usrctrl:SearchList ID="usrctrlPVdebitledgers" TabIndex="0" runat="server" MaxLength="50" UsrCtrlEnabled="false"
                                                                                                                        UsrCtrlListWidth="278" UsrCtrlWidth="276" ListHeight="170" DelayTime="250" ItemSelectedJsFn="PVDebitledgerselected(this);"
                                                                                                                        ValidateJsFn="fnPVDebitledgerValidate(this);" WebServiceName="VoucherService" WebFunctionName="GetLedgervoucherSearch"></usrctrl:SearchList>

                                                                                                                </ItemTemplate>


                                                                                                                <ItemStyle CssClass="pad_width" Width="70" HorizontalAlign="center" />
                                                                                                                <FooterTemplate>
                                                                                                                    <div style="padding: 5px 5px 5px 10px; background-color: #3c4f8f; color: #FFFFFF">
                                                                                                                        <asp:Label ID="lblFootertotal" runat="server" Text="Total" Height="15px" Font-Bold="true" />
                                                                                                                    </div>
                                                                                                                </FooterTemplate>
                                                                                                            </asp:TemplateField>

                                                                                                            <asp:TemplateField HeaderText="Amount" HeaderStyle-Width="80">
                                                                                                                <ItemStyle CssClass="pad_width" Width="70" HorizontalAlign="center"></ItemStyle>
                                                                                                                <ItemTemplate>
                                                                                                                    <asp:TextBox ID="txtdebitAmount" runat="server" Style="text-align: right" CssClass="txtbox" Width="90" onkeypress="return fn_AllowonlyNumeric(this,event);" OnTextChanged="txtPVdebitAmount_TextChanged"
                                                                                                                        onkeyup="fnPVAmountDebitchange(this);" MaxLength="9" TabIndex="0" Height="20" AutoPostBack="true" onfocus="if(this.value=='0') this.value='';" onblur="if(this.value=='') this.value='0';">
                                                                                                                    </asp:TextBox>
                                                                                                                </ItemTemplate>
                                                                                                                <FooterTemplate>
                                                                                                                    <div style="padding: 5px 5px 5px 10px; background-color: #3c4f8f; color: #FFFFFF; text-align: right">
                                                                                                                        <asp:Label ID="lblTotvalue" runat="server" Style="text-align: right" Height="15px" Font-Bold="true" />
                                                                                                                    </div>
                                                                                                                </FooterTemplate>
                                                                                                            </asp:TemplateField>

                                                                                                            <asp:TemplateField HeaderText="New" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol" ControlStyle-CssClass="hiddencol">
                                                                                                                <ItemTemplate>
                                                                                                                    <asp:Button ID="btnNew" CssClass="btn" CommandName="ADD" CausesValidation="false" TabIndex="37"
                                                                                                                        UseSubmitBehavior="false"
                                                                                                                        runat="server" Text="New" />
                                                                                                                </ItemTemplate>
                                                                                                                <FooterTemplate>
                                                                                                                    <div style="padding: 5px 5px 5px 10px; background-color: #3c4f8f; color: #FFFFFF">
                                                                                                                        <asp:Label ID="lblFootertotal1" runat="server" Text=" " Height="15px" Font-Bold="true" />
                                                                                                                    </div>
                                                                                                                </FooterTemplate>
                                                                                                            </asp:TemplateField>
                                                                                                            <asp:CommandField ShowDeleteButton="true" HeaderText="Delete" FooterStyle-BackColor="#3c4f8f" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol" ControlStyle-CssClass="hiddencol"></asp:CommandField>
                                                                                                        </Columns>
                                                                                                    </asp:GridView>

                                                                                                </td>
                                                                                            </tr>
                                                                                        </table>
                                                                                    </td>
                                                                                </asp:Panel>
                                                                            </tr>
                                                                            <tr>
                                                                                <td height="5"></td>
                                                                            </tr>

                                                                            <tr>
                                                                                <td class="auto-style1">Payment Narration</td>
                                                                                <td>
                                                                                    <asp:TextBox ID="txtPaynarr" runat="server" TextMode="MultiLine" Width="260" TabIndex="39"></asp:TextBox>
                                                                                </td>
                                                                            </tr>

                                                                        </table>
                                                                    </asp:Panel>
                                                                </td>

                                                            </tr>


                                                            <tr>
                                                                <td height="10px"></td>
                                                            </tr>
                                                            <tr>
                                                                <td colspan="4">
                                                                    <asp:Panel ID="pnltds" runat="server" CssClass="hiddencol">
                                                                        <table>
                                                                            <tr>
                                                                                <td colspan="4" align="center">
                                                                                    <b>TDS Payable</b>
                                                                                </td>
                                                                            </tr>

                                                                            <tr>
                                                                                <td height="10px"></td>
                                                                            </tr>
                                                                            <tr>


                                                                                <td class="auto-style1">Credit</td>
                                                                                <td>
                                                                                    <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                                        <tr>
                                                                                            <td align="left">

                                                                                                <asp:GridView ID="gvwTDSCredit" runat="server" AutoGenerateColumns="False" 
                                                                                                    ShowHeader="true" AllowSorting="True" ShowFooter="true" Width="300px" OnRowCommand="gvwTDSCredit_RowCommand"
                                                                                                    OnRowDeleting="gvwTDSCredit_RowDeleting">
                                                                                                    <RowStyle CssClass="grd_content"></RowStyle>
                                                                                                    <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                                                                                    <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                                                                                    <Columns>
                                                                                                        <asp:TemplateField HeaderText="LedgerId" HeaderStyle-Width="80" ControlStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol">
                                                                                                            <ItemStyle CssClass="hiddencol" Width="70" HorizontalAlign="center"></ItemStyle>
                                                                                                            <ItemTemplate>
                                                                                                                <asp:TextBox ID="txtLedgerId" runat="server" Style="text-align: right" CssClass="hiddencol" Width="90"
                                                                                                                    MaxLength="5" TabIndex="40" Height="20" AutoPostBack="false">
                                                                                                                </asp:TextBox>
                                                                                                            </ItemTemplate>

                                                                                                        </asp:TemplateField>
                                                                                                        <asp:TemplateField HeaderText="Ledgers" HeaderStyle-Width="150">

                                                                                                            <ItemTemplate>
                                                                                                                <usrctrl:SearchList ID="usrctrlTDScreditledgers" TabIndex="0" runat="server" MaxLength="50" UsrCtrlEnabled="false"
                                                                                                                    UsrCtrlListWidth="278" UsrCtrlWidth="276" ListHeight="170" DelayTime="250" ItemSelectedJsFn="TDScreditledgerselected(this);"
                                                                                                                    ValidateJsFn="fnTDSledgerValidate(this);" WebServiceName="VoucherService" WebFunctionName="GetLedgervoucherSearch"></usrctrl:SearchList>

                                                                                                            </ItemTemplate>
                                                                                                            <ItemStyle CssClass="pad_width" Width="70" HorizontalAlign="center" />
                                                                                                            <FooterTemplate>
                                                                                                                <div style="padding: 5px 5px 5px 10px; background-color: #3c4f8f; color: #FFFFFF">
                                                                                                                    <asp:Label ID="lblFootertotal" runat="server" Text="Total" Height="15px" Font-Bold="true" />
                                                                                                                </div>
                                                                                                            </FooterTemplate>
                                                                                                        </asp:TemplateField>

                                                                                                        <asp:TemplateField HeaderText="Amount" HeaderStyle-Width="80">
                                                                                                            <ItemStyle CssClass="pad_width" Width="70" HorizontalAlign="center"></ItemStyle>
                                                                                                            <ItemTemplate>
                                                                                                                <asp:TextBox ID="txtAmount" runat="server" Style="text-align: right" CssClass="txtbox" Width="90" onkeypress="return fn_AllowonlyNumeric(this,event);" AutoPostBack="true" OnTextChanged="txtAmount_TextChangedTDSCredit" onkeyup="fnTDSAmountchange(this);"
                                                                                                                    MaxLength="9" TabIndex="0" Height="20" onfocus="if(this.value=='0') this.value='';" onblur="if(this.value=='') this.value='0';">
                                                                                                                </asp:TextBox>

                                                                                                            </ItemTemplate>
                                                                                                            <FooterTemplate>
                                                                                                                <div style="padding: 5px 5px 5px 10px; background-color: #3c4f8f; color: #FFFFFF; text-align: right">
                                                                                                                    <asp:Label ID="lblTotvalue" runat="server" Style="text-align: right" Height="15px" Font-Bold="true" />
                                                                                                                </div>
                                                                                                            </FooterTemplate>
                                                                                                        </asp:TemplateField>
                                                                                                        <asp:TemplateField HeaderText="New" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol" ControlStyle-CssClass="hiddencol">
                                                                                                            <ItemTemplate>
                                                                                                                <asp:Button ID="btnNew" CssClass="btn" CommandName="ADD" CausesValidation="false" TabIndex="43"
                                                                                                                    UseSubmitBehavior="false"
                                                                                                                    runat="server" Text="New" />
                                                                                                            </ItemTemplate>
                                                                                                            <FooterTemplate>
                                                                                                                <div style="padding: 5px 5px 5px 10px; background-color: #3c4f8f; color: #FFFFFF">
                                                                                                                    <asp:Label ID="lblFootertotal1" runat="server" Text=" " Height="15px" Font-Bold="true" />
                                                                                                                </div>
                                                                                                            </FooterTemplate>
                                                                                                        </asp:TemplateField>
                                                                                                        <asp:CommandField ShowDeleteButton="true" HeaderText="Delete" FooterStyle-BackColor="#3c4f8f" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol" ControlStyle-CssClass="hiddencol"></asp:CommandField>

                                                                                                    </Columns>
                                                                                                </asp:GridView>

                                                                                            </td>
                                                                                        </tr>
                                                                                    </table>
                                                                                </td>

                                                                            </tr>
                                                                            <tr>
                                                                                <td height="10px"></td>
                                                                            </tr>
                                                                            <tr>


                                                                                <td class="auto-style1">Debit</td>
                                                                                <td>
                                                                                    <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                                        <tr>
                                                                                            <td align="left">

                                                                                                <asp:GridView ID="gvwTDSdebit" runat="server" AutoGenerateColumns="False" OnRowCommand="gvwTDSdebit_RowCommand" OnRowDeleting="gvwTDSdebit_RowDeleting" 
                                                                                                    ShowHeader="true" AllowSorting="True" ShowFooter="true" Width="300px">
                                                                                                    <RowStyle CssClass="grd_content"></RowStyle>
                                                                                                    <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                                                                                    <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                                                                                    <Columns>
                                                                                                        <asp:TemplateField HeaderText="LedgerId" HeaderStyle-Width="80" ControlStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol">
                                                                                                            <ItemStyle CssClass="hiddencol" Width="70" HorizontalAlign="center"></ItemStyle>
                                                                                                            <ItemTemplate>
                                                                                                                <asp:TextBox ID="txtLedgerId" runat="server" Style="text-align: right" CssClass="hiddencol" Width="90"
                                                                                                                    MaxLength="5" TabIndex="46" Height="20" AutoPostBack="false">
                                                                                                                </asp:TextBox>
                                                                                                            </ItemTemplate>

                                                                                                        </asp:TemplateField>
                                                                                                        <asp:TemplateField HeaderText="Ledgers" HeaderStyle-Width="150">

                                                                                                            <ItemTemplate>
                                                                                                                <usrctrl:SearchList ID="usrctrlTDSdebitledgers" TabIndex="47" runat="server" MaxLength="50" UsrCtrlEnabled="false"
                                                                                                                    UsrCtrlListWidth="278" UsrCtrlWidth="276" ListHeight="170" DelayTime="250" ItemSelectedJsFn="TDSDebitledgerselected(this);"
                                                                                                                    ValidateJsFn="fnTDSDebitledgerValidate(this);" WebServiceName="VoucherService" WebFunctionName="GetLedgervoucherSearch"></usrctrl:SearchList>

                                                                                                            </ItemTemplate>


                                                                                                            <ItemStyle CssClass="pad_width" Width="70" HorizontalAlign="center" />
                                                                                                            <FooterTemplate>
                                                                                                                <div style="padding: 5px 5px 5px 10px; background-color: #3c4f8f; color: #FFFFFF">
                                                                                                                    <asp:Label ID="lblFootertotal" runat="server" Text="Total" Height="15px" Font-Bold="true" />
                                                                                                                </div>
                                                                                                            </FooterTemplate>
                                                                                                        </asp:TemplateField>

                                                                                                        <asp:TemplateField HeaderText="Amount" HeaderStyle-Width="80">
                                                                                                            <ItemStyle CssClass="pad_width" Width="70" HorizontalAlign="center"></ItemStyle>
                                                                                                            <ItemTemplate>
                                                                                                                <asp:TextBox ID="txtdebitAmount" runat="server" Style="text-align: right" CssClass="txtbox" Width="90" onkeypress="return fn_AllowonlyNumeric(this,event);" OnTextChanged="txtAmount_TextChangedTDSDebit"
                                                                                                                    onkeyup="fnTDSAmountDebitchange(this);" MaxLength="9" TabIndex="0" Height="20" AutoPostBack="true" onfocus="if(this.value=='0') this.value='';" onblur="if(this.value=='') this.value='0';">
                                                                                                                </asp:TextBox>
                                                                                                            </ItemTemplate>
                                                                                                            <FooterTemplate>
                                                                                                                <div style="padding: 5px 5px 5px 10px; background-color: #3c4f8f; color: #FFFFFF; text-align: right">
                                                                                                                    <asp:Label ID="lblTotvalue" runat="server" Style="text-align: right" Height="15px" Font-Bold="true" />
                                                                                                                </div>
                                                                                                            </FooterTemplate>
                                                                                                        </asp:TemplateField>

                                                                                                        <asp:TemplateField HeaderText="New" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol" ControlStyle-CssClass="hiddencol">
                                                                                                            <ItemTemplate>
                                                                                                                <asp:Button ID="btnNew" CssClass="btn" CommandName="ADD" CausesValidation="false" TabIndex="49"
                                                                                                                    UseSubmitBehavior="false"
                                                                                                                    runat="server" Text="New" />
                                                                                                            </ItemTemplate>
                                                                                                            <FooterTemplate>
                                                                                                                <div style="padding: 5px 5px 5px 10px; background-color: #3c4f8f; color: #FFFFFF">
                                                                                                                    <asp:Label ID="lblFootertotal1" runat="server" Text=" " Height="15px" Font-Bold="true" />
                                                                                                                </div>
                                                                                                            </FooterTemplate>
                                                                                                        </asp:TemplateField>
                                                                                                        <asp:CommandField ShowDeleteButton="true" HeaderText="Delete" FooterStyle-BackColor="#3c4f8f" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol" ControlStyle-CssClass="hiddencol"></asp:CommandField>
                                                                                                    </Columns>
                                                                                                </asp:GridView>

                                                                                            </td>
                                                                                        </tr>
                                                                                    </table>
                                                                                </td>

                                                                            </tr>
                                                                            <tr>
                                                                                <td height="5"></td>
                                                                            </tr>

                                                                            <tr>
                                                                                <td class="auto-style1">TDS Narration</td>
                                                                                <td>
                                                                                    <asp:TextBox ID="txtTDSnarr" runat="server" TextMode="MultiLine" Width="260" TabIndex="50"></asp:TextBox>
                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </asp:Panel>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </asp:Panel>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td height="10"></td>
                                            </tr>
                                            <tr>
                                                <td class="auto-style1"></td>
                                                <td>
                                                    <asp:CheckBox ID="chkapproved" runat="server" Text="Approved" TabIndex="51" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="10"></td>
                                            </tr>

                                            <tr>
                                                <td colspan="4" align="center" class="pdfv-actions">
                                                    <asp:Button ID="btnAdd" Text="Add" CssClass="btn" BorderColor="Black" OnClientClick="return fnAddValidate();" ForeColor="White" runat="server" TabIndex="52" />
                                                    <asp:Button ID="Btnupdate" Text="Update" CssClass="btn" BorderColor="Black" OnClientClick="return fnAddValidate();" ForeColor="White" Visible="false" runat="server" TabIndex="53" />
                                                    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="btn" OnClientClick="return fndelete(this);" OnClick="btnDelete_Click" TabIndex="54" Visible="false" />
                                                    <asp:Button ID="btnList" Text="List" CssClass="btn" runat="server" ForeColor="White" BorderColor="Black" TabIndex="54" />
                                                    <asp:Button ID="btnreset" Text="Reset" CssClass="btn" runat="server" ForeColor="White" BorderColor="Black" OnClientClick="return fnReset(this); " TabIndex="55" />
                                                    <asp:Button ID="btnReport" Text="Report" CssClass="btn" runat="server" ForeColor="White" BorderColor="Black" TabIndex="56" />
                                                    <asp:Button ID="btnback" Text="Back" CssClass="btn" runat="server" ForeColor="White" BorderColor="Black" TabIndex="57" />

                                                </td>
                                            </tr>

                                            <tr>
                                                <td height="5"></td>
                                            </tr>
                                            <tr>
                                                <td colspan="4" align="center">
                                                    <asp:Label ID="lblmsg" ForeColor="Red" Font-Bold="true" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>

                                        </td>
                                                </tr>
                                            </table>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="gvwCredit" EventName="RowCommand" />
                                        <asp:AsyncPostBackTrigger ControlID="gvwDebit" EventName="RowCommand" />
                                    </Triggers>
                                </asp:UpdatePanel>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <%--  <td style="padding-left: 15px">
                    <asp:Panel ID="pnltemplate" runat="server" ScrollBars="None" align="center" CssClass="popup-panel" Style="display: none; width: 300px; height: 300px;">
                        <iframe src="~/Admin/ViewTemplates.aspx" runat="server" width="300" height="300" frameborder="0"></iframe>
                        <span class="close-btn" onclick="closeTemplatePopup()"><i class="bi bi-x-circle-fill"></i></span>
                    </asp:Panel>
                </td>--%>
                        </tr>
                    </table>

                </ContentTemplate>
            </asp:UpdatePanel>

        </div>
    </form>
    
    <script type="text/javascript">
        function fnSetTabOrder() {
            var tabIdx = 13;

            function applyTabsToGrid(gridClientId, ledgerSelector, amountSelector) {
                var grid = document.getElementById(gridClientId);
                if (!grid) return;

                // ✅ All rows except header
                var rows = grid.querySelectorAll('tr:not(.grd_head)');
                rows.forEach(function (row) {

                    // ✅ Only process rows that have btnNew (real data rows)
                    var newBtn = row.querySelector('input[id*="btnNew"]');
                    if (!newBtn) return;

                    // 1. Ledger
                    var ledger = row.querySelector('input[id*="' + ledgerSelector + '_txtsearch"]');
                    if (ledger) ledger.setAttribute('tabindex', tabIdx++);

                    // 2. Amount ✅ use exact passed selector
                    var amt = row.querySelector('input[id*="' + amountSelector + '"]');
                    if (amt) amt.setAttribute('tabindex', tabIdx++);

                    // 3. New Button ✅ no type filter
                    newBtn.setAttribute('tabindex', tabIdx++);

                    // 4. Delete link
                    var delLink = row.querySelector('a');
                    if (delLink) delLink.setAttribute('tabindex', tabIdx++);
                });
            }

            // 1. JOURNAL CREDIT GRID
            applyTabsToGrid(
                '<%= gvwCredit.ClientID %>',
            'usrctrlcreditledgers',
            'txtAmount'          // ✅ correct
        );

        // 2. JOURNAL DEBIT GRID
        applyTabsToGrid(
            '<%= gvwDebit.ClientID %>',
            'usrctrldebitledgers',
            'txtdebitAmount'     // ✅ correct
        );

        // Narration & GST
        var narr = document.getElementById('<%= txtnar.ClientID %>');
        if (narr) narr.setAttribute('tabindex', tabIdx++);
        var gst = document.getElementById('<%= txtGSTNO.ClientID %>');
        if (gst) gst.setAttribute('tabindex', tabIdx++);

        // 3. PV CREDIT GRID ✅ Fixed: txtAmount not txtdebitAmount
        applyTabsToGrid(
            '<%= gvPVCredit.ClientID %>',
            'usrctrlPVcreditledgers',
            'txtAmount'          // ✅ FIXED (was wrong before)
        );

        // 4. PV DEBIT GRID
        applyTabsToGrid(
            '<%= gvPVdebit.ClientID %>',
            'usrctrlPVdebitledgers',
            'txtdebitAmount'     // ✅ correct
        );

        // Payment Narration
        var paynarr = document.getElementById('<%= txtPaynarr.ClientID %>');
        if (paynarr) paynarr.setAttribute('tabindex', tabIdx++);

        // 5. TDS CREDIT GRID ✅ Fixed: txtAmount not txtdebitAmount
        applyTabsToGrid(
            '<%= gvwTDSCredit.ClientID %>',
            'usrctrlTDScreditledgers',
            'txtAmount'          // ✅ FIXED
        );

        // 6. TDS DEBIT GRID
        applyTabsToGrid(
            '<%= gvwTDSdebit.ClientID %>',
            'usrctrlTDSdebitledgers',
            'txtdebitAmount'     // ✅ correct
        );

        // TDS Narration
        var tdsnarr = document.getElementById('<%= txtTDSnarr.ClientID %>');
        if (tdsnarr) tdsnarr.setAttribute('tabindex', tabIdx++);

        // Approved Checkbox
        var chk = document.getElementById('<%= chkapproved.ClientID %>');
        if (chk) chk.setAttribute('tabindex', tabIdx++);
    }

    // ✅ Run on page load
    window.onload = fnSetTabOrder;

    // ✅ Re-run after every UpdatePanel postback
    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function () {
        fnSetTabOrder();
    });
</script>
</body>
</html>
