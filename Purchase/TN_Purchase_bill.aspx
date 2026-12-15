<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="TN_Purchase_bill.aspx.vb" Inherits="Purchase_System_Purchase_bill"
    Title="Purchase Bill" %>

<%@ Register Src="~/Usr_Ctrl/IdeaGRID_OtherCharges.ascx" TagName="UsrCtrlOtherCharges"
    TagPrefix="uc3" %>
<%@ Register Src="~/Usr_Ctrl/IdeaGRID_OtherExpenses.ascx" TagName="UsrCtrlOtherExpens"
    TagPrefix="uc4" %>
<%@ Register Src="../Usr_Ctrl/FocusColoring.ascx" TagName="FocusColoring" TagPrefix="uc2" %>
<%@ Register Src="../Usr_Ctrl/IdeaGrid_Purchase.ascx" TagName="IdeaGridPurchaseVer1"
    TagPrefix="uc1" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='javascript' src="../js/ideavalidation.js"></script>

    <script language='javascript' src="../js/calendar.js"></script>

    <script language='javascript' src="../js/calendar-en.js"></script>

    <script language='javascript' src="../js/calendar-setup.js"></script>

    <script language='JavaScript' src='../js/SalRetOtherCharges.js' type='text/javascript'></script>

    <!-- Redesign (matches TN_Purchase_Order.aspx). Global redesign CSS is
         css/psi-redesign.css, loaded by the master because this page is listed in
         App_Code/PSIRedesign.vb; this page-scoped sheet adds the .qtn-app parity. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <style type="text/css">
        /* Neutralize the legacy .bor_table frame so only the qs-cards show. */
        .qtn-app table.bor_table[width="853"] {
            table-layout: fixed;
            width: 100% !important;
            background: transparent !important;
            border: none !important;
            box-shadow: none !important;
            -webkit-backdrop-filter: none !important;
            backdrop-filter: none !important;
        }
        /* The wide item grid scrolls inside its own card (never the page). */
        .qtn-app table.qsx-gridwrap { table-layout: fixed; width: 100% !important; }
        .qtn-app table.qsx-gridwrap > tbody > tr > td { max-width: 100%; }
        #qsxLineBody { overflow-x: auto; overflow-y: hidden; max-width: 100%; width: 100%; }
        .qtn-app .qsx-gridcard { overflow-x: auto; max-width: 100%; }

        /* Header controls: plain text inputs fill their column; never overflow. */
        .qtn-app .qsx-headcard .qs-form-row__ctrl input,
        .qtn-app .qsx-headcard .qs-form-row__ctrl select,
        .qtn-app .qsx-headcard .qs-form-row__ctrl textarea { max-width: 100%; box-sizing: border-box; }
        .qtn-app .qsx-headcard .qs-form-row__ctrl > input.txtbox_big { width: 100% !important; }
        .qtn-app .qsx-headcard .qsx-col,
        .qtn-app .qsx-headcard .qs-form-row__ctrl,
        .qtn-app .qsx-headcard .qsx-igrp { min-width: 0; }

        /* Input groups (Date + calendar, Supplier + …) stay on one line. */
        .qtn-app .qsx-igrp { display: flex; align-items: center; gap: 6px; flex-wrap: nowrap; }
        .qtn-app .qsx-igrp > input.txtbox_disable { flex: 1 1 auto; min-width: 0; }
        .qtn-app .qsx-igrp .btn, .qtn-app .qsx-igrp > div[id*="div" i] { flex: 0 0 auto; }

        /* Supplier SearchList fills its column (like Purchase Order). The control
           renders <div><table><input id=…txtsearch>. */
        .qtn-app .qsx-headcard .qs-form-row__ctrl > div,
        .qtn-app .qsx-headcard .qsx-igrp > div { flex: 1 1 auto; min-width: 0; }
        .qtn-app .qsx-headcard .qsx-igrp > div[id*="div" i] { flex: 0 0 auto; }
        .qtn-app .qsx-headcard .qsx-sl table { width: 100% !important; }
        .qtn-app .qsx-headcard .qs-form-row__ctrl input[id*="txtsearch"] { width: 100% !important; box-sizing: border-box; }

        /* Left column: the Supplier box + … button and the V.NO / Date row both
           end at the same point, 450px after the label column. */
        .qtn-app .qsx-headcard .qsx-col:first-child .qsx-topgrid {
            max-width: calc(var(--qs-col-label) + 8px + 450px);
            border-bottom: none;
        }
        /* Divider under V.NO / Date moved to the Supplier row so it still spans
           the full column width. */
        .qtn-app .qsx-headcard .qsx-col:first-child .qsx-topgrid + .qs-form-row {
            border-top: 1px solid var(--qs-border-soft);
        }

        .qtn-app .qsx-headcard .qsx-col:first-child .qsx-igrp:has(input[id$="btnSearch"]) {
            max-width: 450px;
        }

        /* Right column: Reference box and the Supp Ref No / Date row both end at
           the same point, 510px after the label column (Date pulled inward). */
        .qtn-app .qsx-headcard .qsx-col:last-child .qs-form-row__ctrl > input[id$="txtReference"] {
            max-width: 510px;
        }

        .qtn-app .qsx-headcard .qsx-col:last-child .qsx-topgrid {
            max-width: calc(var(--qs-col-label) + 8px + 510px);
            border-bottom: none;
        }
        /* Divider under Supp Ref No / Date moved to the Type row so it still
           spans the full column width. */
        .qtn-app .qsx-headcard .qsx-col:last-child .qsx-topgrid + .qs-form-row {
            border-top: 1px solid var(--qs-border-soft);
        }

        /* Row alignment across the two columns: every header row has the same
           height and the same 1px divider, so V.NO|Reference, Supplier|Supp Ref No
           and GST|Type sit on the same lines. */
        .qtn-app .qsx-headcard .qsx-head-grid .qs-form-row:not(.qs-form-row--top) {
            min-height: 42px;
            align-items: center;
        }

        .qtn-app .qsx-headcard .qsx-head-grid .qsx-topgrid {
            padding-bottom: 0;
            margin-bottom: 0;
        }
        /* Divider between Reference and Supp Ref No (the left column has one
           between V.NO and Supplier). */
        .qtn-app .qsx-headcard .qsx-col:last-child .qs-form-row + .qsx-topgrid {
            border-top: 1px solid var(--qs-border-soft);
        }

        /* Both Date boxes (V.NO Date and Supp Ref Date) share one fixed width. */
        .qtn-app .qsx-headcard .qsx-igrp > input[id$="txtDate"],
        .qtn-app .qsx-headcard .qsx-igrp > input[id$="txtSuppDate"] {
            flex: 0 0 150px;
            width: 150px !important;
        }
        /* V.NO Date: label + box + calendar stay at the right end of the row
           (ending at the same point as the Supplier … button). */
        /* Same for the Supp Ref Date (right column): its label hugs the box. */
        .qtn-app .qsx-headcard .qsx-topgrid > .qs-form-row + .qs-form-row {
            justify-self: end;
            grid-template-columns: auto auto;
        }

            .qtn-app .qsx-headcard .qsx-topgrid > .qs-form-row + .qs-form-row .qsx-igrp {
                width: auto;
            }
        /* Supp Ref Date: calendar button stays flush with the column's right edge. */
        .qtn-app .qsx-headcard .qsx-igrp:has(> input[id$="txtSuppDate"]) {
            justify-content: flex-end;
        }

        /* Date boxes (txtbox_disable has no height of its own) match the 26px
           height of the Supplier / Reference / V.NO boxes. */
        .qtn-app .qsx-headcard input.txtbox_disable {
            height: 26px;
            padding: 0 8px;
            box-sizing: border-box;
        }

        /* GST / Vat / Tax and Type / TaxExtra / CapitalGoods inline groups. */
        .qtn-app .qsx-headcard .qsx-inline { display: flex; align-items: center; flex-wrap: wrap; gap: 6px 14px; }
        .qtn-app .qsx-headcard .qsx-inline table { width: auto !important; }

        /* Supplier suggestion list (same fix as DC Purchase): cards clip their content
           (psi-redesign.css), which cut the list off at the bottom of Header Details.
           Let it hang out over the Line Items card below. z-index 40 because
           psi-redesign.css lifts the Line Items card to 30. Only Header Details is
           raised; the lower qsx-headcard must stay under Line Items so the item-search
           list isn't hidden. */
        .qtn-app .qsx-headcard { overflow: visible !important; }
        .qtn-app .qsx-headcard .qs-card__body { overflow: visible !important; }
        .qtn-app .qsx-headcard > .qs-section-hd { border-radius: var(--qs-r, 14px) var(--qs-r, 14px) 0 0; }
        .qtn-app .qsx-headcard.qsx-suppcard { position: relative; z-index: 40 !important; }

        /* No image/PDF media column: two equal columns. */
        @media (min-width: 600px) {
            .qtn-app .qsx-headcard .qsx-head-grid { grid-template-columns: minmax(0, 1fr) minmax(0, 1fr); }
        }

        /* Item Details grid (with its title and Add / Clear buttons) centred in
           its card. */
        .qtn-app #qsxLineBody [id$="THIRDLEVEL_UpdatePanelSecond"] > table {
            margin-left: auto;
            margin-right: auto;
        }

        /* Flat solid grid headers. */
        .qtn-app .grd_head, .qtn-app td.grd_head, .qtn-app th.grd_head {
            background: #2563eb !important;
            background-image: none !important;
        }

        /* Tax Summary grid fills its card and gets rounded corners (case-insensitive
           because the global rule targets "gvtax"). The inner legacy "TAX" heading
           is dropped — the card header already says Tax Summary. */
        .qtn-app .qsx-subcard .qs-card__body table[id*="gvtax" i] { width: 100% !important; }
        .qtn-app .qsx-subcard [id*="gvtax" i] { border-radius: 8px !important; overflow: hidden !important; }
        .qtn-app .qsx-subcard [id*="gvtax" i] td:not(.grd_head) { padding-top: 6px !important; padding-bottom: 6px !important; line-height: 1.3 !important; }
        .qtn-app [id$="pnltaxsum"] { display: none !important; }

        /* Other Expenses grid (in the Remarks card): same hairline look as Other Charges. */
        .qtn-app [id*="SIXTHLEVEL"] table,
        .qtn-app [id*="SIXTHLEVEL"] td,
        .qtn-app [id*="SIXTHLEVEL"] th { border-color: rgba(37, 99, 235, .12) !important; }
        .qtn-app [id*="SIXTHLEVEL"] [id*="GV_IdeaGrid"] { border-radius: 8px !important; overflow: hidden !important; }

        /* Audited status next to the Last number in the header (as on Purchase Order). */
        .qtn-app .qsx-lastno .status_lbl:not(:empty) {
            margin-left: 18px; padding-left: 14px; border-left: 1px solid rgba(255,255,255,.4);
            color: #ff5b5b !important; font-weight: 700;
        }
        /* Radio buttons / checkboxes (ASP.NET renders <span class="lbl_chk">
           <input><label>): one character of space between the box and its label,
           label vertically centred on the box, and a gap between the options. */
        .qtn-app .qsx-headcard .lbl_chk {
            display: inline-flex;
            align-items: center;
            margin-right: 14px;
            vertical-align: middle;
        }

            .qtn-app .qsx-headcard .lbl_chk > input[type="radio"],
            .qtn-app .qsx-headcard .lbl_chk > input[type="checkbox"] {
                margin: 0 0.4em 0 0;
                vertical-align: middle;
            }

            .qtn-app .qsx-headcard .lbl_chk > label {
                display: inline-flex;
                align-items: center;
                line-height: 1;
                vertical-align: middle;
            }
    </style>

    <br />
    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="../WebService/PurchaseBillService.asmx"></asp:ServiceReference>
                <asp:ServiceReference Path="../WebService/SearchList.asmx" />
            </Services>
            <Scripts>
                <asp:ScriptReference Path="~/js/Grid_PurchaseBill.js?ver=1.2"></asp:ScriptReference>
                <asp:ScriptReference Path="~/js/PurchaseBill.js?v=1.6"></asp:ScriptReference>
                <asp:ScriptReference Path="~/js/UsrCtrl.js"></asp:ScriptReference>
            </Scripts>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <asp:SERVICEREFERENCE Path="../WebService/SearchList.asmx" />
                <div id="qsxFitRoot">
                    <div class="qsx-page qtn-app">
                        <%-- Blue page-header card (matches Purchase Order). The action bar
                             (AMDVC), Last number and Audited status were moved up here from
                             the old bottom bar / top-left / right column. --%>
                        <div class="qsx-header">
                            <div class="qsx-header__left">
                                <div class="qsx-header__icon">&#129534;</div>
                                <div>
                                    <div class="qs-title">Purchase Bill</div>
                                    <div class="qs-subtitle">Purchase / Transaction Entry</div>
                                </div>
                            </div>
                            <div class="qsx-header__right">
                                <div class="qsx-header__actions">
                                    <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server" UpdateMode="conditional">
                                        <ContentTemplate>
                                            <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                                <span class="qsx-lastno" title="Last Purchase Bill number">Last:&nbsp;
                                    <asp:UpdatePanel ID="pnlLastVoucherNo" runat="server" ChildrenAsTriggers="False"
                                        UpdateMode="Conditional" RenderMode="Inline">
                                        <ContentTemplate>
                                            <asp:Label ID="lblLastVoucherNo" runat="server" CssClass="lbl_invoice" Text="12"></asp:Label>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                    <asp:Label ID="lblStatus" runat="server" CssClass="status_lbl"></asp:Label>
                                </span>
                            </div>
                        </div>
                <table class="bor_table" cellspacing="0" cellpadding="0" width="853" align="center"
                    border="0">
                    <tbody>
                        <tr style="display: none;">
                            <td class="head">
                                Purchase Bill
                            </td>
                        </tr>
                        <tr>
                            <td height="20">
                                <asp:UpdatePanel ID="pnlhidden" runat="server" ChildrenAsTriggers="False" UpdateMode="Conditional"
                                    RenderMode="Inline">
                                    <ContentTemplate>
                                        <asp:HiddenField ID="hidbranch" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidpyear" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="Hid_ChangeIndex" runat="server" Value="0"></asp:HiddenField>
                                        <asp:HiddenField ID="Hidvat_tax" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hid_ExecTax" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidpb" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidqtyoverridable" runat="server" Value="0"></asp:HiddenField>
                                        <asp:HiddenField ID="hidOtherDelete" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidGridFill" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidreateoverride" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidMaxUomScale" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidGridFormat" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidDate" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidGridFormatOC" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidChkStatus" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidUomConvesion" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="supplierselected" runat="server" OnValueChanged="supplierselected_ValueChanged">
                                        </asp:HiddenField>
                                        <asp:HiddenField ID="formreset" runat="server" OnValueChanged="formreset_ValueChanged">
                                        </asp:HiddenField>
                                         <asp:HiddenField ID="hidGSTApplicable" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidSupplierStateID" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidSupplierGST" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="HidGSTScheme" runat="Server"></asp:HiddenField>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                                &nbsp;
                                <uc2:FocusColoring ID="FocusColoring1" runat="server"></uc2:FocusColoring>
                            </td>
                        </tr>
                        <!--top-->
                        <tr>
                            <td>
                                <div class="qs-card qs-gap qsx-headcard qsx-suppcard">
                                    <div class="qs-section-hd">
                                        <div class="qs-section-hd__dot"></div>
                                        Header Details</div>
                                    <div class="qs-card__body">
                                        <div class="qsx-head-grid">
                                            <!--Left-->
                                            <div class="qsx-col">
                                                <div class="qsx-topgrid">
                                                    <div class="qs-form-row">
                                                        <div class="qs-form-row__label"><span class="qs-label">V.NO</span></div>
                                                        <div class="qs-form-row__ctrl">
                                                            <asp:TextBox ID="txtVNO" TabIndex="1" runat="server" Enabled="false" Width="95" CssClass="txtbox_no"
                                                                ReadOnly="True"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="qs-form-row">
                                                        <div class="qs-form-row__label"><span class="qs-label">Date</span></div>
                                                        <div class="qs-form-row__ctrl">
                                                            <div class="qsx-igrp">
                                                                <asp:TextBox ID="txtDate" TabIndex="2" runat="server" Enabled="False" CssClass="txtbox_disable"></asp:TextBox>
                                                                <div style="position: relative; display: inline-block;" id="divdt" runat="server">
                                                                    <button id="btndt" class="btn" tabindex="3" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">Supplier</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:UpdatePanel ID="pnlsupplier" runat="server" ChildrenAsTriggers="False" UpdateMode="Conditional"
                                                            RenderMode="Block">
                                                            <ContentTemplate>
                                                                <asp:HiddenField ID="hidsupplier" runat="server"></asp:HiddenField>
                                                                <div class="qsx-igrp">
                                                                    <div class="qsx-sl">
                                                                        <usrctrl:SearchList ID="usrctrlSupplier" TabIndex="5" runat="server" UsrCtrlListWidth="275"
                                                                            WebFunctionName="GetSuppData" WebServiceName="SearchList" ItemSelectedJsFn="fnSupplierselected();"
                                                                            DelayTime="250" ListHeight="170" UsrCtrlWidth="273" MaxLength="50"></usrctrl:SearchList>
                                                                    </div>
                                                                    <input id="btnSearch" class="btn" onclick="fnSupplierSearch(1);" type="button" value="..."
                                                                        runat="server" />
                                                                    <!-- <INPUT id="btnnew" class="hiddencol" onclick="fnSupplierSearch(2);" type=button value="New" runat="server" /> -->
                                                                </div>
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                    </div>
                                                </div>
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:UpdatePanel ID="pnlIsVat" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
                                                            <ContentTemplate>
                                                                <div class="qsx-inline">
                                                                    <asp:Panel ID="pnlGST" runat="server">
                                                                        <asp:CheckBox ID="chkGST" TabIndex="10" onclick="fn_ChkGST()" runat="server" CssClass="lbl_chk"
                                                                            Text="Is GST"></asp:CheckBox>
                                                                    </asp:Panel>
                                                                    <asp:CheckBox ID="chkIsVat" onclick="cbovatED()" runat="server" CssClass="lbl_chk"
                                                                        Text="Is Vat" TabIndex="10"></asp:CheckBox>
                                                                    <span class="qs-label">Tax</span>
                                                                    <asp:DropDownList ID="cboTax" runat="server" CssClass="txtbox" onchange="cbovatED()"
                                                                        Width="130" TabIndex="11">
                                                                    </asp:DropDownList>
                                                                </div>
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                    </div>
                                                </div>
                                            </div>
                                            <!--End Left-->
                                            <!--Right-->
                                            <div class="qsx-col">
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">Reference</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:TextBox ID="txtReference" TabIndex="4" runat="server" Width="288" CssClass="txtbox_big"
                                                            MaxLength="50"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="qsx-topgrid">
                                                    <div class="qs-form-row">
                                                        <div class="qs-form-row__label"><span class="qs-label">Supp Ref No</span></div>
                                                        <div class="qs-form-row__ctrl">
                                                            <asp:TextBox ID="txtSuppRefNo" TabIndex="7" runat="server" Width="120" CssClass="txtbox_bold"
                                                                MaxLength="50"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="qs-form-row">
                                                        <div class="qs-form-row__label"><span class="qs-label">Date</span></div>
                                                        <div class="qs-form-row__ctrl">
                                                            <div class="qsx-igrp">
                                                                <asp:TextBox ID="txtSuppDate" TabIndex="8" runat="server" Enabled="False" CssClass="txtbox_disable"></asp:TextBox>
                                                                <div style="position: relative; display: inline-block;" id="Div1">
                                                                    <button id="btnsuppdt" class="btn" tabindex="9" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">Type</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <div class="qsx-inline">
                                                            <asp:DropDownList ID="cboType" TabIndex="12" runat="server" Width="130" CssClass="txtbox">
                                                                <asp:ListItem Value="1">Cash</asp:ListItem>
                                                                <asp:ListItem Value="2">Credit</asp:ListItem>
                                                            </asp:DropDownList>
                                                            <asp:CheckBox ID="chkExcTax" onclick="chkStatus()" runat="server" CssClass="lbl_chk"
                                                                Text="TaxExtra" TabIndex="13"></asp:CheckBox>
                                                            <asp:CheckBox ID="chkCapGoods" runat="server" CssClass="lbl_chk" Text="IsCapitalGoods"
                                                                TabIndex="13"></asp:CheckBox>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                            <!--End Right-->
                                        </div>
                                        <%-- /qsx-head-grid --%>
                                    </div>
                                </div>
                                <%-- /qs-card Header Details --%>
                            </td>
                        </tr>
                        <!--end top-->
                        <!--middle-->
                        <tr>
                            <td>
                                <table class="qsx-gridwrap" cellspacing="0" cellpadding="0" border="0">
                                    <tr>
                                        <td>
                                            <div class="qs-card qs-gap qsx-gridcard">
                                                <div class="qs-section-hd">
                                                    <div class="qs-section-hd__dot"></div>
                                                    Purchase Bill Item Details</div>
                                                <div class="qs-card__body" id="qsxLineBody" style="padding: 10px 12px; overflow-x: auto; max-width: 100%;">
                                                    <uc1:IdeaGridPurchaseVer1 ID="THIRDLEVEL" runat="server"></uc1:IdeaGridPurchaseVer1>
                                                </div>
                                            </div>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <!--end middle-->
                        <!---middle1-->
                        <tr>
                            <td>
                                <div class="qsx-totals-grid">
                                    <!--Tax Summary-->
                                    <div class="qs-card qsx-subcard">
                                        <div class="qs-section-hd">
                                            <div class="qs-section-hd__dot"></div>
                                            Tax Summary</div>
                                        <div class="qs-card__body" style="padding: 8px; overflow-x: auto;">
                                            <asp:UpdatePanel ID="upnltaxsum" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <asp:Panel Style="display: none" ID="pnltaxsum" runat="server" CssClass="lbl_gridHeading">
                                                        TAX</asp:Panel>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                            <asp:UpdatePanel ID="pnlTax" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <asp:GridView ID="gvtax" runat="server" AutoGenerateColumns="False">
                                                        <Columns>
                                                         <asp:BoundField DataField="TaxType" HeaderText="Tax Type">
                                                                <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="%" HeaderText="Tax %">
                                                                <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="Ass.Value" HeaderText="Ass.Value">
                                                                <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="Amount" HeaderText="Amount">
                                                                <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                            </asp:BoundField>
                                                        </Columns>
                                                        <RowStyle CssClass="grd_content"></RowStyle>
                                                        <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                                        <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                                    </asp:GridView>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </div>
                                    </div>
                                    <!--Other Charges-->
                                    <div class="qs-card qsx-subcard">
                                        <div class="qs-section-hd">
                                            <div class="qs-section-hd__dot"></div>
                                            Other Charges</div>
                                        <div class="qs-card__body" style="padding: 8px; overflow-x: auto;">
                                            <asp:UpdatePanel ID="pnlOTherCharges" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <uc3:UsrCtrlOtherCharges ID="FIFTHLEVEL" runat="server"></uc3:UsrCtrlOtherCharges>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </div>
                                    </div>
                                    <!--Bill Summary-->
                                    <div class="qs-card qsx-subcard qsx-ordercard">
                                        <div class="qs-section-hd">
                                            <div class="qs-section-hd__dot"></div>
                                            Bill Summary</div>
                                        <div class="qs-card__body" style="padding: 8px;">
                                            <asp:UpdatePanel ID="pnlGridTotal" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <asp:GridView ID="gvtotal" runat="server" AutoGenerateColumns="False" ShowHeader="False" CssClass="qsx-ordersummary">
                                                        <Columns>
                                                            <asp:BoundField DataField="Description" HeaderText="Description"></asp:BoundField>
                                                            <asp:BoundField DataField="Amount" HeaderText="Total Amount">
                                                                <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle"></ItemStyle>
                                                            </asp:BoundField>
                                                        </Columns>
                                                        <RowStyle CssClass="grd_content"></RowStyle>
                                                        <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                                        <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                                    </asp:GridView>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </div>
                                    </div>
                                </div>
                                <%-- /qsx-totals-grid --%>
                            </td>
                        </tr>
                        <!--endmiddle1-->
                        <!--bottom-->
                        <tr>
                            <td>
                                <div class="qs-card qs-gap qsx-headcard">
                                    <div class="qs-section-hd">
                                        <div class="qs-section-hd__dot"></div>
                                        Remarks</div>
                                    <div class="qs-card__body">
                                        <div class="qsx-head-grid">
                                            <div class="qsx-col">
                                                <div class="qs-form-row qs-form-row--top">
                                                    <div class="qs-form-row__label"><span class="qs-label">Remarks</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:TextBox ID="txtRemarks" TabIndex="80" runat="server" Width="273" CssClass="txtbox"
                                                            Height="40" TextMode="MultiLine"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="qsx-col">
                                                <uc4:UsrCtrlOtherExpens ID="SIXTHLEVEL" runat="server" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td height="10">
                            </td>
                        </tr>
                        <!--end bottom-->
                    </tbody>
                </table>
                    </div>
                </div>
                <%-- /qsx-page /qsxFitRoot --%>
            </ContentTemplate>
        </asp:UpdatePanel>
        <br />
    </div>
    <br />
</asp:Content>
