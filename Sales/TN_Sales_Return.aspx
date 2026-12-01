<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="TN_Sales_Return.aspx.vb" Inherits="Sales_Sales_Return" Title="Sales Return" %>

<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Sales.ascx" %>
<%@ Register TagPrefix="usrctrlOther" TagName="OTHERGRID" Src="~/Usr_Ctrl/IdeaGRID_OtherCharges.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SeraialNOGRID" Src="~/Usr_Ctrl/IdeaSerialNo.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />

    <script type="text/javascript" language='javascript' src="../js/ideavalidation.js?v=1"></script>

    <script type="text/javascript" language='javascript' src="../js/calendar.js?v=1"></script>

    <script type="text/javascript" language='javascript' src="../js/calendar-en.js?v=1"></script>

    <script type="text/javascript" language='javascript' src="../js/calendar-setup.js?v=1"></script>

    <script type="text/javascript" language='javascript' src="../js/SalesReturn.js?ver=2.5"></script>

    <script type="text/javascript" language='javascript' src="../js/usrctrl.js?v=1"></script>

    <script language="JavaScript" type="text/javascript">
        window.onunload = function () {
            postBackHiddenField(pageCtrlBaseStr + 'hidpageUnload');
        }
    </script>

    <!-- Redesign (matches TN_InvoiceV1.aspx; header alignment as on the Purchase
         pages). Global redesign CSS is css/psi-redesign.css, loaded by the master
         because this page is listed in App_Code/PSIRedesign.vb. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <style type="text/css">
        /* Neutralize the legacy frame of the main layout table only (the E-Invoice
           box keeps its own frame, as on Invoice). */
        .qtn-app table.qsx-maintable {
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

        /* Item grid (with its title and Add / Clear buttons) centred in its card. */
        .qtn-app #qsxLineBody [id$="THIRDLEVEL_UpdatePanelSecond"] > table {
            margin-left: auto;
            margin-right: auto;
        }

        /* Header controls never overflow their cell. */
        .qtn-app .qsx-headcard .qs-form-row__ctrl input,
        .qtn-app .qsx-headcard .qs-form-row__ctrl select,
        .qtn-app .qsx-headcard .qs-form-row__ctrl textarea { max-width: 100%; box-sizing: border-box; }
        .qtn-app .qsx-headcard .qsx-col,
        .qtn-app .qsx-headcard .qs-form-row__ctrl,
        .qtn-app .qsx-headcard .qsx-igrp { min-width: 0; }

        /* Input groups (Date + calendar, Customer + …) stay on one line. */
        .qtn-app .qsx-igrp { display: flex; align-items: center; gap: 6px; flex-wrap: nowrap; }
        .qtn-app .qsx-igrp .btn, .qtn-app .qsx-igrp > div[id*="div" i] { flex: 0 0 auto; }

        /* Customer: fixed 450px group; the search box stretches to fill what the
           … button leaves (and the full 450px when it is hidden on a loaded
           voucher). */
        .qtn-app .qsx-headcard .qsx-igrp:has(input[id$="btnSearch"]) { max-width: 450px; }
        .qtn-app .qsx-headcard .qsx-sl { flex: 1 1 auto; min-width: 0; }
        .qtn-app .qsx-headcard .qsx-sl table { width: 100% !important; }
        .qtn-app .qsx-headcard .qsx-sl input[id*="txtsearch"] { width: 100% !important; box-sizing: border-box; }
        .qtn-app .qsx-headcard .qsx-igrp input[id$="btnSearch"] { width: 36px; padding: 0; }

        /* V.NO / Date row capped at the same 450px. */
        .qtn-app .qsx-headcard .qsx-col:first-child .qsx-topgrid {
            max-width: calc(var(--qs-col-label) + 8px + 450px);
        }

        /* Date check message: takes no space while empty (otherwise it pushed the
           Date box ~10px left of the Customer … button); when it has text it
           wraps onto its own line under the date. */
        .qtn-app .qsx-headcard [id$="lblDateValidation"]:empty {
            display: none;
        }

        .qtn-app .qsx-headcard [id$="lblDateValidation"] {
            flex: 1 0 100%;
            text-align: right;
            padding: 0;
        }

        /* Right column: Reference box ends 510px after the label column. */
        .qtn-app .qsx-headcard .qs-form-row__ctrl > input[id$="txtReference"] {
            width: 100% !important;
            max-width: 510px;
        }

        /* Inline groups: Invoice No + Type, GST / Vat / Tax. */
        .qtn-app .qsx-headcard .qsx-inline { display: flex; align-items: center; flex-wrap: wrap; gap: 6px 14px; }
        .qtn-app .qsx-headcard .qsx-inline > div { flex: 0 0 auto; }
        .qtn-app .qsx-headcard .qsx-hint { font-size: 11px; color: var(--qs-text-3); }

        /* Row alignment across the two columns: same row height and divider. */
        .qtn-app .qsx-headcard .qsx-head-grid .qs-form-row:not(.qs-form-row--top) {
            min-height: 42px;
            align-items: center;
        }

        .qtn-app .qsx-headcard .qsx-head-grid .qsx-topgrid {
            padding-bottom: 0;
            margin-bottom: 0;
            border-bottom: none;
        }

        .qtn-app .qsx-headcard .qsx-topgrid + .qs-form-row {
            border-top: 1px solid var(--qs-border-soft);
        }

        /* Date box: fixed 150px and 26px high (txtbox_disable has no height of
           its own); label + box + calendar at the right end of the row. */
        .qtn-app .qsx-headcard .qsx-igrp > input[id$="txtDate"] {
            flex: 0 0 150px;
            width: 150px !important;
            height: 26px;
            padding: 0 8px;
            box-sizing: border-box;
        }

        .qtn-app .qsx-headcard .qsx-topgrid > .qs-form-row + .qs-form-row {
            justify-self: end;
            grid-template-columns: auto auto;
        }

            .qtn-app .qsx-headcard .qsx-topgrid > .qs-form-row + .qs-form-row .qsx-igrp {
                width: auto;
            }

        /* Radio buttons / checkboxes: one character of space before the label,
           label vertically centred, gap between options. */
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

        /* No image/PDF media column: two equal columns. */
        @media (min-width: 600px) {
            .qtn-app .qsx-headcard .qsx-head-grid { grid-template-columns: minmax(0, 1fr) minmax(0, 1fr); }
        }

        /* Customer name in bold (new and loaded vouchers). Applied to everything
           inside the Customer search box wrapper, so it holds whichever element the
           locked (loaded-voucher) search control renders the name with. */
        .qtn-app .qsx-headcard .qsx-igrp:has(input[id$="btnSearch"]) .qsx-sl,
        .qtn-app .qsx-headcard .qsx-igrp:has(input[id$="btnSearch"]) .qsx-sl *,
        .qtn-app .qsx-headcard [id*="usrctrlCustomer"] {
            font-weight: 700 !important;
        }

        /* Flat solid grid headers. */
        .qtn-app .grd_head, .qtn-app td.grd_head, .qtn-app th.grd_head {
            background: #2563eb !important;
            background-image: none !important;
        }

        /* Tax Summary grid fills its card (case-insensitive: grid is "gvTax"); the
           inner legacy "TAX" heading is dropped — the card header says it. */
        .qtn-app .qsx-subcard .qs-card__body table[id*="gvtax" i] { width: 100% !important; }
        .qtn-app .qsx-subcard [id*="gvtax" i] { border-radius: 8px !important; overflow: hidden !important; }
        .qtn-app .qsx-subcard [id*="gvtax" i] td:not(.grd_head) { padding-top: 6px !important; padding-bottom: 6px !important; line-height: 1.3 !important; }
        .qtn-app .qsx-subcard [id$="lblTax"] { display: none !important; }

        /* Serial No popup -> modal card */
        .qtn-app .serialno {
            position: fixed !important;
            left: 50% !important;
            top: 50% !important;
            right: auto !important;
            bottom: auto !important;
            transform: translate(-50%, -50%);
            z-index: 10000 !important;
            max-width: 94vw;
        }

            .qtn-app .serialno::before {
                content: "";
                position: fixed;
                inset: 0;
                background: rgba(15, 23, 42, .45);
                z-index: -1;
            }

            .qtn-app .serialno > table.bor_table {
                background: #ffffff !important;
                border: none !important;
                border-radius: 14px !important;
                box-shadow: 0 24px 60px rgba(2, 20, 60, .35) !important;
            }

            .qtn-app .serialno td.head {
                background: linear-gradient(135deg, #2563eb 0%, #3b82f6 100%) !important;
                color: #fff !important;
                font-weight: 600;
                font-size: 15px;
                padding: 13px 20px !important;
                border: none !important;
                border-radius: 14px 14px 0 0;
            }

        /* Audited status next to the Last number in the header. */
        .qtn-app .qsx-lastno .status_lbl:not(:empty) {
            margin-left: 18px; padding-left: 14px; border-left: 1px solid rgba(255,255,255,.4);
            color: #ff5b5b !important; font-weight: 700;
        }
    </style>

    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="../webservice/SalesReturnService.asmx" />
                <asp:ServiceReference Path="../webservice/SearchList.asmx" />
            </Services>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="False">
            <ContentTemplate>
                <div id="qsxFitRoot">
                    <div class="qsx-page qtn-app">
                        <%-- Blue page-header card (matches Invoice). The action bar (AMDVC),
                             Last number and Audited status were moved up here from the old
                             bottom bar / top-left / right column. --%>
                        <div class="qsx-header">
                            <div class="qsx-header__left">
                                <div class="qsx-header__icon">&#8617;</div>
                                <div>
                                    <div class="qs-title">Sales Return</div>
                                    <div class="qs-subtitle">Sales / Transaction Entry</div>
                                </div>
                            </div>
                            <div class="qsx-header__right">
                                <asp:Panel ID="pnlAMDVC" runat="server">
                                    <div class="qsx-header__actions">
                                        <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                </asp:Panel>
                                <span class="qsx-lastno" title="Last Sales Return number">Last:&nbsp;
                                    <asp:UpdatePanel ID="pnlLastSRNO" runat="server" UpdateMode="Conditional" RenderMode="Inline">
                                        <ContentTemplate>
                                            <asp:Label ID="lblLastSRNO" runat="server" Text="12" CssClass="lbl_invoice"></asp:Label>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                    <asp:Label ID="lblStatus" runat="server" CssClass="status_lbl"></asp:Label>
                                </span>
                            </div>
                        </div>
                <table class="bor_table qsx-maintable" cellspacing="0" cellpadding="0" width="900" align="center"
                    border="0">
                    <tbody>
                        <tr style="display: none;">
                            <td class="head">Sales Return</td>
                        </tr>
                        <tr>
                            <td height="20">
                                <asp:HiddenField ID="hidreateoverride" runat="server" Value="0"></asp:HiddenField>
                                <asp:HiddenField ID="hidyear" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidCustomerID" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidStockPoint" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hid_chageDate" runat="Server"></asp:HiddenField>
                                <asp:HiddenField ID="hid_SessClear" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidsr" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hiddelflg" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidOtherDelete" runat="server"></asp:HiddenField>
                                <input id="hidDate" type="hidden" runat="server" />
                                <input id="hidqtyoverridable" type="hidden" runat="server" />
                                <asp:HiddenField ID="hidGridFormat" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hiduomscale" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidGridFill" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hid_InvLoaddropdown" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hid_ctrldisplay" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidInvno" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidfinyear" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidCboInvoiceTypChange" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidDateStatus" runat="Server" Value=""></asp:HiddenField>
                                <asp:HiddenField ID="hidIsSuperVisor" runat="Server" Value=""></asp:HiddenField>
                                <asp:HiddenField ID="HidSNoSessionClear" runat="Server"></asp:HiddenField>
                                <asp:UpdatePanel ID="pnlHidden" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:HiddenField ID="HidSerialType" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="HidPackCount" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="HidSerialFlag" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="HidInvPack" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="HidInvQty" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="HidItemID" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="HidSIDetailID" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="HidSNoSessionAdd" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="hid_RowEdit" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidGSTApplicable" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="taxpercent" runat="server" Value="0"></asp:HiddenField>
                                        <asp:HiddenField ID="hidCustomerGST" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidGSTChanged" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidCustomerStateID" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hid_GSTBillType" runat="Server"></asp:HiddenField>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                                <asp:HiddenField ID="HidSerialNo" runat="Server"></asp:HiddenField>
                                <asp:HiddenField ID="hidpageUnload" runat="Server"></asp:HiddenField>
                                <asp:HiddenField ID="HidPartNumber" runat="Server"></asp:HiddenField>
                                <asp:HiddenField ID="FormReset" runat="Server"></asp:HiddenField>
                                <asp:HiddenField ID="GSTBillTypeClear" runat="server" />
                                 <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>
                                <asp:HiddenField ID="hidCustomerGSTNo" runat="server" />
                                <asp:HiddenField ID="HiddenField2" runat="server" />
                                <asp:HiddenField ID="hidIRN" runat="server" />
                                <asp:HiddenField ID="hidEInvoice" runat="server" />
                                <asp:HiddenField ID="hidEinvoiceApplicable" runat="server" />
                                <asp:HiddenField ID="HidUpv" runat="server" />
                            </td>
                        </tr>
                        <!--top-->
                        <tr>
                            <td>
                                <div class="qs-card qs-gap qsx-headcard">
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
                                                            <asp:TextBox ID="txtVNO" TabIndex="1" runat="server" Width="95" CssClass="txtbox_no"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="qs-form-row">
                                                        <div class="qs-form-row__label"><span class="qs-label">Date</span></div>
                                                        <div class="qs-form-row__ctrl">
                                                            <asp:UpdatePanel ID="UpdatePaneldate" runat="server" ChildrenAsTriggers="False" UpdateMode="Conditional">
                                                                <ContentTemplate>
                                                                    <div class="qsx-igrp">
                                                                        <asp:TextBox ID="txtDate" TabIndex="2" runat="server" Width="90" CssClass="txtbox_disable"
                                                                            MaxLength="50" BorderWidth="1px" Enabled="false">
                                                                        </asp:TextBox>
                                                                        <div style="position: relative; display: inline-block;" id="divdt" runat="server">
                                                                            <button id="btnreqdt" class="btn" tabindex="3" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                                                                        </div>
                                                                    </div>
                                                                </ContentTemplate>
                                                            </asp:UpdatePanel>
                                                            <asp:Label ID="lblDateValidation" runat="server" CssClass="lbl"></asp:Label>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">Customer</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <div class="qsx-igrp">
                                                            <div class="qsx-sl">
                                                                <usrctrl:SearchList ID="usrctrlCustomer" TabIndex="5" runat="server" UsrCtrlWidth="306"
                                                                    MaxLength="50" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fncustomerselected();"
                                                                    WebServiceName="SearchList" WebFunctionName="fnCustomers"></usrctrl:SearchList>
                                                            </div>
                                                            <input id="btnSearch" class="btn" tabindex="0" onclick="fnCustomerSearch(1);" type="button"
                                                                value="..." runat="server" />
                                                            <input id="btnnew" class="hiddencol" tabindex="0" onclick="fnCustomerSearch(2);"
                                                                type="button" value="New" runat="server" />
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">Stock Point</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:UpdatePanel ID="pnlStockpoint" runat="server" UpdateMode="Conditional">
                                                            <ContentTemplate>
                                                                <asp:DropDownList ID="cboStockPoint" TabIndex="8" runat="server" CssClass="txtbox" Width="290" OnChange="fnStockPointChanged();">
                                                                    <asp:ListItem Value="-1">Select</asp:ListItem>
                                                                </asp:DropDownList>
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                    </div>
                                                </div>
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">GSTBillType</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:UpdatePanel ID="upGstBillType" runat="server" UpdateMode="Conditional">
                                                            <ContentTemplate>
                                                                <asp:DropDownList ID="cboGSTBillType" runat="server" CssClass="txtbox" onchange="GSTBillTypeChange();" TabIndex="18"
                                                                    Width="200">
                                                                    <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                                                                    <asp:ListItem Text="Regular" Value="1"></asp:ListItem>
                                                                     <asp:ListItem Text="SEZ WO Payment" Value="2"></asp:ListItem>
                                                                    <asp:ListItem Text="SEZ With Payment" Value="3"></asp:ListItem>
                                                                    <asp:ListItem Text="WO Tax" Value="4"></asp:ListItem>
                                                                    <asp:ListItem Text="With Tax" Value="5"></asp:ListItem>
                                                                </asp:DropDownList>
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
                                                        <asp:TextBox ID="txtReference" TabIndex="4" runat="server" Width="290" CssClass="txtbox_big"
                                                            MaxLength="50"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">Invoice No</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:UpdatePanel ID="pnlInvoice" runat="server" UpdateMode="Conditional">
                                                            <ContentTemplate>
                                                                <div class="qsx-inline">
                                                                    <asp:UpdatePanel ID="pnlInvNo" runat="server" UpdateMode="Conditional">
                                                                        <ContentTemplate>
                                                                            <%--<asp:DropDownList id="cboInvoiceNO" tabindex=6 runat="server" CssClass="txtbox" Width="100"></asp:DropDownList> --%>
                                                                            <asp:TextBox ID="txtInvoiceNo" TabIndex="6" runat="server" onblur="fnInvoiceChange();"
                                                                                onkeypress="return PrecessKeyOperatorsNumeric(this,event)" CssClass="txtbox"
                                                                                Width="120" ToolTip="Ex: 23/2011"></asp:TextBox>
                                                                            <asp:HiddenField ID="hidinvid" runat="server"></asp:HiddenField>
                                                                        </ContentTemplate>
                                                                    </asp:UpdatePanel>
                                                                    <span class="qsx-hint">Ex:23/2011</span>
                                                                    <span class="qs-label">Type</span>
                                                                    <asp:DropDownList ID="cboInvoiceType" TabIndex="7" runat="server" CssClass="txtbox"
                                                                        Width="141">
                                                                        <asp:ListItem Value="1">Cash</asp:ListItem>
                                                                        <asp:ListItem Value="2">Credit</asp:ListItem>
                                                                        <%--<asp:ListItem Value="3">Card</asp:ListItem>--%>
                                                                    </asp:DropDownList>
                                                                </div>
                                                                <%-- Kept from the old page: these controls sit inside HTML comments
                                                                     (so they never render) but ASP.NET still declares them and the
                                                                     code-behind references cboDebitAcct / cboCreditAcct. --%>
                                                                <!--<tr>
<td class="lbl">Debit Acct</td>
<td colspan="3"><asp:DropDownList id="cboDebitAcct" tabindex=14 runat="server" CssClass="txtbox"></asp:DropDownList>
</td>
</tr>-->
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                    </div>
                                                </div>
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <div class="qsx-inline">
                                                            <asp:UpdatePanel ID="pnlISGST" runat="server" UpdateMode="Conditional">
                                                                <ContentTemplate>
                                                                    <asp:CheckBox ID="chkIsGST" TabIndex="11" onclick="cboGSTED()" runat="server" CssClass="lbl_chk"
                                                                        Text="Is GST?" Checked="True"></asp:CheckBox>
                                                                </ContentTemplate>
                                                            </asp:UpdatePanel>
                                                            <asp:UpdatePanel ID="pnlVat" runat="server" UpdateMode="Conditional">
                                                                <ContentTemplate>
                                                                    <div class="qsx-inline">
                                                                        <asp:CheckBox ID="chkVat" TabIndex="9" onclick="fn_ChkVat();" runat="server" CssClass="lbl_chk"
                                                                            Text="Is Vat?"></asp:CheckBox>
                                                                        <span class="qs-label">Tax</span>
                                                                        <asp:DropDownList ID="cboTax" TabIndex="10" runat="server" Width="142" CssClass="txtbox"
                                                                            onchange="fn_ChkVat();">
                                                                        </asp:DropDownList>
                                                                        <asp:HiddenField ID="Hid_ChangeIndex" runat="server" Value="0" OnValueChanged="HidChangeIndex_ValueChanged"></asp:HiddenField>
                                                                        <asp:HiddenField ID="Hidvat_tax" runat="server"></asp:HiddenField>
                                                                        <asp:HiddenField ID="Hid_InvoiceChanged" runat="server" Value="0"></asp:HiddenField>
                                                                    </div>
                                                                    <!--<tr>
<td class="lbl">Credit Acct</td>
<td colspan="3"><asp:DropDownList id="cboCreditAcct" tabindex=15 runat="server" CssClass="txtbox"></asp:DropDownList></td>
</tr>-->
                                                                </ContentTemplate>
                                                            </asp:UpdatePanel>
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
                                                    Line Items</div>
                                                <div class="qs-card__body" id="qsxLineBody" style="padding: 10px 12px; overflow-x: auto; max-width: 100%;">
                                                    <usrctrl:GRID ID="THIRDLEVEL" runat="server"></usrctrl:GRID>
                                                </div>
                                            </div>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <!--end middle-->
                        <!--middle1-->
                        <tr>
                            <td>
                                <div class="qsx-totals-grid">
                                    <!--Tax Summary-->
                                    <div class="qs-card qsx-subcard">
                                        <div class="qs-section-hd">
                                            <div class="qs-section-hd__dot"></div>
                                            Tax Summary</div>
                                        <div class="qs-card__body" style="padding: 8px; overflow-x: auto;">
                                            <asp:UpdatePanel ID="upnlTax" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <asp:Label ID="lblTax" runat="server" Text="TAX" CssClass="lbl_gridHeading" Style="display: none">
                                                    </asp:Label>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                            <asp:UpdatePanel ID="pnltax" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <asp:GridView ID="gvTax" runat="server" AutoGenerateColumns="False">
                                                        <Columns>
                                                            <asp:BoundField DataField="TaxType" HeaderText="TaxType"></asp:BoundField>
                                                            <asp:BoundField DataField="%" HeaderText="%"></asp:BoundField>
                                                            <asp:BoundField DataField="Ass.Value" HeaderText="Ass.Value"></asp:BoundField>
                                                            <asp:BoundField DataField="Amount" HeaderText="Amount"></asp:BoundField>
                                                        </Columns>
                                                        <RowStyle CssClass="grd_content"></RowStyle>
                                                        <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                                        <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                                    </asp:GridView>
                                                </ContentTemplate>
                                                <Triggers>
                                                    <asp:AsyncPostBackTrigger ControlID="chkVat" EventName="CheckedChanged"></asp:AsyncPostBackTrigger>
                                                    <asp:AsyncPostBackTrigger ControlID="cboTax" EventName="SelectedIndexChanged"></asp:AsyncPostBackTrigger>
                                                    <%--<asp:AsyncPostBackTrigger ControlID="cboInvoiceNO" EventName="SelectedIndexChanged"></asp:AsyncPostBackTrigger>--%>
                                                </Triggers>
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
                                                    <asp:Label ID="lblOtherError" CssClass="alert_msg" runat="server"></asp:Label>
                                                    <usrctrlOther:OTHERGRID ID="FIFTHLEVEL" runat="server"></usrctrlOther:OTHERGRID>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </div>
                                    </div>
                                    <!--Return Summary-->
                                    <div class="qs-card qsx-subcard qsx-ordercard">
                                        <div class="qs-section-hd">
                                            <div class="qs-section-hd__dot"></div>
                                            Return Summary</div>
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
                        <!--end middle1-->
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
                                                        <asp:TextBox ID="txtRemarks" TabIndex="59" runat="server" Width="312" CssClass="txtbox"
                                                            TextMode="MultiLine" Height="40"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="qsx-col"></div>
                                        </div>
                                    </div>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:UpdatePanel ID="upnlSerialNo" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:HiddenField ID="HidAllowedInvQty" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="HiddenField1" runat="Server"></asp:HiddenField>
                                        <asp:Panel ID="pnlSerialNo" runat="server" CssClass="serialno">
                                            <table class="bor_table" cellspacing="0" cellpadding="0" width="250" border="0" align="right">
                                                <tbody>
                                                    <tr>
                                                        <td class="head">Serial No</td>
                                                    </tr>
                                                    <tr align="center">
                                                        <td height="20">
                                                            <asp:Panel ID="pnlShowAllItems" Style="display: none" runat="server">
                                                                <table cellspacing="0" cellpadding="0" width="150" border="0">
                                                                    <tr align="center">
                                                                        <asp:CheckBox ID="chkShowAllBatch" Text="Show All Batch Items" runat="server" CssClass="lbl_red"></asp:CheckBox>
                                                                    </tr>
                                                                </table>
                                                            </asp:Panel>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:GridView ID="grdSerialNo" runat="server" AutoGenerateColumns="False">
                                                                <RowStyle CssClass="grd_content"></RowStyle>
                                                                <Columns>
                                                                    <asp:BoundField DataField="VoucherSerialID" HeaderText="SalesReturnSerialID" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:BoundField DataField="VoucherDetailID" HeaderText="InvoiceDetailID" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol">
                                                                        <%--<ItemStyle cssclass="pad_width"></ItemStyle>--%>
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="VoucherID" HeaderText="VoucherID" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:BoundField DataField="VoucherLineID" HeaderText="VoucherLineID" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:BoundField DataField="ItemID" HeaderText="ItemID" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:TemplateField HeaderText="SerialListNo">
                                                                        <ItemTemplate>
                                                                            <usrctrl:SearchList ID="UsrCtrlSerialNo" ValidateJsFn="fnSeSNoItemValidation();"
                                                                                runat="server" WebFunctionName="GetInvoiceSerialNoItems" WebServiceName="SalesReturnService"
                                                                                ItemSelectedJsFn="fnSerialNoselected();" TextOnChangeJSFn="fnSerialNochange();"
                                                                                DelayTime="250" ListHeight="170" MaxLength="50" UsrCtrlWidth="210"></usrctrl:SearchList>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="SerialNo" HeaderStyle-CssClass="hiddencol" ItemStyle-CssClass="hiddencol">
                                                                        <ItemTemplate>
                                                                            <asp:TextBox ID="txtSerialNo" runat="server" CssClass="txtbox" Width="75" MaxLength="50"></asp:TextBox>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Quantity">
                                                                        <ItemTemplate>
                                                                            <asp:TextBox ID="txtQuantity" runat="server" CssClass="txtbox" Width="75" onkeypress="return PrecessKeyDecimal(this,event)"
                                                                                MaxLength="9"></asp:TextBox>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="EHSerialID" HeaderStyle-CssClass="hiddencol" ItemStyle-CssClass="hiddencol">
                                                                        <ItemTemplate>
                                                                            <asp:TextBox ID="txtEHSerialID" runat="server" CssClass="txtbox" Width="75" MaxLength="9"></asp:TextBox>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:BoundField DataField="HSerialID" HeaderText="HSerialID" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:BoundField DataField="AllowDeletion" HeaderText="AllowDeletion" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:BoundField DataField="ICURRENT_AMD" HeaderText="ICURRENT_AMD" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:BoundField DataField="PartNumber" HeaderText="PartNumber" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:TemplateField HeaderText="New">
                                                                        <ItemTemplate>
                                                                            <asp:Button ID="btnNew" CssClass="btn" CommandName="ADD" OnClientClick="return fnBatch();"
                                                                                runat="server" Text="New" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:CommandField ShowDeleteButton="True" HeaderText="Delete"></asp:CommandField>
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
                                                            <table cellspacing="0" cellpadding="0" width="100" align="center" border="0">
                                                                <tbody>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:Button ID="btnSave" runat="server" Text="Add" align="right" CssClass="btn" Width="50"
                                                                                OnClientClick="fnSnoAdd();"></asp:Button>
                                                                        </td>
                                                                        <td>
                                                                            <input id="btnClear" class="btn" onclick="fnSnoAddClear();" type="button" value="Clear"
                                                                                runat="server" /></td>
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
                                                    <%--<tr><td height="10"></td></tr>--%>
                                                </tbody>
                                            </table>
                                        </asp:Panel>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td align="center" style="padding-left:600px;padding-right:600px">
                                <asp:UpdatePanel ID="upnlSNOSummary" runat="server" UpdateMode="Conditional" >
                                    <ContentTemplate>
                                        <asp:GridView ID="grdSNOSummary" runat="server" AutoGenerateColumns="False">
                                            <RowStyle CssClass="grd_content"></RowStyle>
                                            <Columns>
                                                <asp:BoundField DataField="VoucherSerialID" HeaderStyle-CssClass="hiddencol" HeaderText="SalesReturnSerialID">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="VoucherDetailID" HeaderStyle-CssClass="hiddencol" HeaderText="InvoiceDetailID">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="VoucherID" HeaderStyle-CssClass="hiddencol" HeaderText="VoucherID">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="VoucherLineID" HeaderStyle-CssClass="hiddencol" HeaderText="VoucherLineID">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="ItemID" HeaderStyle-CssClass="hiddencol" HeaderText="ItemID">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="PartNumber" HeaderText="PartNumber">
                                                    <ItemStyle CssClass="pad_width"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="SerialNo" HeaderText="SerialNo">
                                                    <ItemStyle CssClass="pad_width"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="Quantity" HeaderText="Quantity">
                                                    <ItemStyle CssClass="pad_width"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="EHSerialID" HeaderStyle-CssClass="hiddencol" HeaderText="EHSerialID">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="HSerialID" HeaderStyle-CssClass="hiddencol" HeaderText="HSerialID">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="AllowDeletion" HeaderText="AllowDeletion">
                                                    <ItemStyle CssClass="pad_width"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="ICURRENT_AMD" HeaderStyle-CssClass="hiddencol" HeaderText="ICURRENT_AMD">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                            </Columns>
                                            <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                            <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                        </asp:GridView>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                       <tr>
                            <td height="20"></td>
                        </tr>
                        <tr>
                            <td align="center">
                                <%-- E-Invoice section kept in the legacy layout, as on Invoice. --%>
                                <asp:UpdatePanel ID="upnlEinvoice" runat="server" ChildrenAsTriggers="false"
                                    UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:Panel ID="pnlEinvoice" runat="server">
                                            <table border="0" cellpadding="0" cellspacing="0" class="bor_table" width="900">
                                                <tr>
                                                    <td class="head">E-Invoice
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="15"></td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Panel ID="PnlEinvDet" runat="server">
                                                            <table align="center" border="0" cellpadding="0" cellspacing="0" width="900">
                                                                <tr>
                                                                    <td class="lbl">IRN
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtIRN" runat="server" CssClass="txtbox" Height="40"
                                                                            MaxLength="100" TabIndex="105" TextMode="MultiLine" Width="290"></asp:TextBox>
                                                                    </td>
                                                                    <td width="10"></td>
                                                                    <td class="lbl">Ack No
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtAckno" runat="server" CssClass="txtbox_no" MaxLength="50"
                                                                            onkeypress="return PrecessKeyDecimal(this,event)" TabIndex="106" Width="250"></asp:TextBox>
                                                                    </td>
                                                                    <td width="10"></td>
                                                                    <td class="lbl" width="182">Ack Date
                                                                    </td>
                                                                    <td colspan="2" width="283" style="padding-right: 50px">
                                                                        <asp:UpdatePanel ID="upnlAckDate" runat="server" ChildrenAsTriggers="False"
                                                                            RenderMode="Inline" UpdateMode="Conditional">
                                                                            <ContentTemplate>
                                                                                <table>
                                                                                    <tr>
                                                                                        <td>
                                                                                            <asp:TextBox ID="txtAckDate" runat="server" BorderWidth="1px"
                                                                                                CssClass="txtbox_disable" Enabled="false" MaxLength="50" ReadOnly="True"
                                                                                                TabIndex="107"></asp:TextBox>
                                                                                        </td>
                                                                                        <td style="padding-bottom: 20px">
                                                                                            <div id="div4" runat="server" style="position: absolute">
                                                                                                <button id="btnAckDate" causesvalidation="false" class="btn" onblur=""
                                                                                                    tabindex="108" type="reset">
                                                                                                    ...
                                                                                                </button>
                                                                                            </div>
                                                                                        </td>
                                                                                    </tr>
                                                                                </table>


                                                                            </ContentTemplate>
                                                                        </asp:UpdatePanel>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td height="5"></td>
                                                                </tr>
                                                                <tr>
                                                                    <td class="lbl">Signed QR Code
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtQRCode" runat="server" CssClass="txtbox" Height="40"
                                                                            MaxLength="5000" TabIndex="109" TextMode="MultiLine" Width="290"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td width="20"></td>
                                                                </tr>
                                                            </table>
                                                        </asp:Panel>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="20"></td>
                                                </tr>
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
                              <input type="button" id="btnGenerateJson" runat="server" class="btn" value="Generate JSON"
                                    onclick="fnExporttoJSON();" />
                            </td>
                        </tr>
                        <tr>
                            <td height="20"></td>
                        </tr>
                        <tr>
                            <td align="center" >

                                <usrctrl:SeraialNOGRID ID="IDSerialNoGrid" runat="server" />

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
    </div>
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
                                <%--<usrctrl:SeraialNOGRID ID="IDSerialNoGrid" runat="server"/>--%>

    <br />
</asp:Content>
