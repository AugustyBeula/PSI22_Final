<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="TN_Payment_Voucher.aspx.vb" Inherits="Payment_voucher" Title="Payment" %>

<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Purchase.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='javascript' src="../js/calendar.js?v=2" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js?v=2" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js?v=2" type="text/javascript"></script>

    <script language='javascript' src="../js/UsrCtrl.js?v=2" type="text/javascript"></script>

    <script language='javascript' src="../js/Payment.js?v=2.6" type="text/javascript"></script>

    <script language="javascript" src="../js/ChequePrePrint.js?v=2" type="text/javascript"></script>

    <!-- Redesign (matches TN_Purchase_bill.aspx). Global redesign CSS is
         css/psi-redesign.css, loaded by the master because this page is listed in
         App_Code/PSIRedesign.vb; this page-scoped sheet adds the .qtn-app parity. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <style type="text/css">
        /* Neutralize the legacy .bor_table frame so only the qs-cards show. */
        .qtn-app table.bor_table[width="900"] {
            table-layout: fixed;
            width: 100% !important;
            background: transparent !important;
            border: none !important;
            box-shadow: none !important;
            -webkit-backdrop-filter: none !important;
            backdrop-filter: none !important;
        }
        /* The wide payment grid scrolls inside its own card (never the page). */
        .qtn-app table.qsx-gridwrap { table-layout: fixed; width: 100% !important; }
        .qtn-app table.qsx-gridwrap > tbody > tr > td { max-width: 100%; }
        #qsxLineBody { overflow-x: auto; overflow-y: hidden; max-width: 100%; width: 100%; }
        .qtn-app .qsx-gridcard { overflow-x: auto; max-width: 100%; }

        /* Header controls never overflow their cell. */
        .qtn-app .qsx-headcard .qs-form-row__ctrl input,
        .qtn-app .qsx-headcard .qs-form-row__ctrl select,
        .qtn-app .qsx-headcard .qs-form-row__ctrl textarea { max-width: 100%; box-sizing: border-box; }
        .qtn-app .qsx-headcard .qsx-col,
        .qtn-app .qsx-headcard .qs-form-row__ctrl,
        .qtn-app .qsx-headcard .qsx-igrp { min-width: 0; }

        /* Input groups (Date + calendar, Supplier + …) stay on one line. */
        .qtn-app .qsx-igrp { display: flex; align-items: center; gap: 6px; flex-wrap: nowrap; }
        .qtn-app .qsx-igrp .btn, .qtn-app .qsx-igrp > div[id*="div" i] { flex: 0 0 auto; }

        /* Supplier SearchList fills its group. The control renders
           <div><table><input id=…txtsearch>. */
        .qtn-app .qsx-headcard .qsx-sl { flex: 1 1 auto; min-width: 0; }
        .qtn-app .qsx-headcard .qsx-sl table { width: 100% !important; }
        .qtn-app .qsx-headcard .qsx-sl input[id*="txtsearch"] { width: 100% !important; box-sizing: border-box; }

        /* Inline groups: Type + Adj Type, Against + payment mode. */
        .qtn-app .qsx-headcard .qsx-inline { display: flex; align-items: center; flex-wrap: wrap; gap: 6px 14px; }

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

        .qtn-app .qsx-headcard [id$="pnlCheck"] {
            display: inline-flex;
            align-items: center;
            flex-wrap: wrap;
        }

        /* Left column: Voucher No / Date row (and Chq No / Date row) capped at
           450px after the label column. */
        .qtn-app .qsx-headcard .qsx-col:first-child .qsx-topgrid {
            max-width: calc(var(--qs-col-label) + 8px + 450px);
        }

        /* Right column: Reference box and Supplier group end 510px after the
           label column. */
        .qtn-app .qsx-headcard .qs-form-row__ctrl > input[id$="txtReference"] {
            width: 100% !important;
            max-width: 510px;
        }

        .qtn-app .qsx-headcard .qsx-igrp:has(input[id$="btnSearch"]) {
            max-width: 510px;
        }

        /* Row alignment across the two columns: every header row has the same
           height and the same 1px divider, so Type|Reference, Voucher No|Supplier
           and Against|Amount sit on the same lines. */
        .qtn-app .qsx-headcard .qsx-head-grid .qs-form-row:not(.qs-form-row--top) {
            min-height: 42px;
            align-items: center;
        }

        .qtn-app .qsx-headcard .qsx-head-grid .qsx-topgrid {
            padding-bottom: 0;
            margin-bottom: 0;
            border-bottom: none;
        }
        /* Topgrids are not .qs-form-row, so give them (and the row after them)
           the same divider the other rows get. */
        .qtn-app .qsx-headcard .qs-form-row + .qsx-topgrid,
        .qtn-app .qsx-headcard .qsx-topgrid + .qs-form-row {
            border-top: 1px solid var(--qs-border-soft);
        }

        /* Date boxes: fixed 150px and 26px high (txtbox_disable / txtbox_date
           have no height of their own); label + box + calendar sit at the right
           end of the row, label hugging the box. */
        .qtn-app .qsx-headcard .qsx-igrp > input[id$="txtDate"],
        .qtn-app .qsx-headcard .qsx-igrp > input[id$="txtChqDate"] {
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

        /* Cheque details sit in their own grid inside the Header card, separated
           by the same divider. Payment.js shows the panel with display:table-cell,
           which would shrink it to its content — keep it a full-width block. */
        .qtn-app .qsx-headcard [id$="pnlCheque"] {
            border-top: 1px solid var(--qs-border-soft);
        }

            .qtn-app .qsx-headcard [id$="pnlCheque"]:not([style*="none"]) {
                display: block !important;
                width: 100%;
            }

        /* Other Details: Incharge search box matches the 290px textboxes. */
        .qtn-app .qsx-headcard .qsx-sl--fixed { flex: 0 1 290px; width: 290px; max-width: 100%; }

        /* No image/PDF media column: two equal columns. */
        @media (min-width: 600px) {
            .qtn-app .qsx-headcard .qsx-head-grid { grid-template-columns: minmax(0, 1fr) minmax(0, 1fr); }
        }

        /* Payment Details grid (with its title and Add / Clear buttons) centred in
           its card, as on the old page; the error message above it too. */
        .qtn-app #qsxLineBody [id$="THIRDLEVEL_UpdatePanelSecond"] > table {
            margin-left: auto;
            margin-right: auto;
        }

        .qtn-app #qsxLineBody [id$="pnlLblError"] {
            text-align: center;
        }

        /* Flat solid grid headers. */
        .qtn-app .grd_head, .qtn-app td.grd_head, .qtn-app th.grd_head {
            background: #2563eb !important;
            background-image: none !important;
        }

        /* Audited status next to the Last number in the header. */
        .qtn-app .qsx-lastno .status_lbl:not(:empty) {
            margin-left: 18px; padding-left: 14px; border-left: 1px solid rgba(255,255,255,.4);
            color: #ff5b5b !important; font-weight: 700;
        }
    </style>

    <br />
    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="~/WebService/PaymentService.asmx"></asp:ServiceReference>
                <asp:ServiceReference Path="~/WebService/SearchList.asmx"></asp:ServiceReference>
            </Services>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="pnlSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <div id="qsxFitRoot">
                    <div class="qsx-page qtn-app">
                        <%-- Blue page-header card (matches Purchase Bill). The action bar
                             (AMDVC + Cheque Print), Last number and Audited status were moved
                             up here from the old bottom bar / top-left / right column. --%>
                        <div class="qsx-header">
                            <div class="qsx-header__left">
                                <div class="qsx-header__icon">&#128176;</div>
                                <div>
                                    <div class="qs-title">Payment Voucher</div>
                                    <div class="qs-subtitle">Purchase / Transaction Entry</div>
                                </div>
                            </div>
                            <div class="qsx-header__right">
                                <asp:Panel ID="pnlAMDVC" runat="server">
                                    <div class="qsx-header__actions">
                                        <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server">
                                            <ContentTemplate>
                                                <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                        <input id="btnCheqPrint" class="btn" onclick="fnCheqPrint();" type="button" value="Cheque Print"
                                            runat="server" />
                                    </div>
                                </asp:Panel>
                                <span class="qsx-lastno" title="Last Payment Voucher number">Last:&nbsp;
                                    <asp:UpdatePanel ID="pnlLastPayNO" runat="server" UpdateMode="Conditional" RenderMode="Inline">
                                        <ContentTemplate>
                                            <asp:Label ID="lblLastPayNO" runat="server" Text="12" CssClass="lbl_invoice"></asp:Label>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                    <asp:Label ID="lblStatus" runat="server" CssClass="status_lbl"></asp:Label>
                                </span>
                            </div>
                        </div>
                <table class="bor_table" cellspacing="0" cellpadding="0" width="900" align="center"
                    border="0">
                    <tbody>
                        <tr style="display: none;">
                            <td class="head">
                                Payment Voucher
                            </td>
                        </tr>
                        <tr>
                            <td height="20">
                                <asp:HiddenField ID="hid_ChkAgainst" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hid_id" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hid_Date" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hid_Year" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="Hidtesting" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hid_GridFormat" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hid_total" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidGridFill" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hid_SupplierID" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hid_against" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hid_SupplierChange" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidflag" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hid_PrevMode" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hid_BankBook" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hid_LastVoNo" runat="Server"></asp:HiddenField>
                                <asp:HiddenField ID="hid_AODate" runat="Server"></asp:HiddenField>
                                <asp:HiddenField ID="hid_SetFocus" runat="Server"></asp:HiddenField>
                                <asp:HiddenField ID="hid_Sessclr" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hid_BankBook1" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hid_branch" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>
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
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">Type</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <div class="qsx-inline">
                                                            <asp:DropDownList ID="cboType" TabIndex="1" runat="server" CssClass="txtbox" onchange="fntype();"
                                                                Width="130">
                                                                <asp:ListItem Value="1">Payment</asp:ListItem>
                                                                <asp:ListItem Value="2">Adjustments</asp:ListItem>
                                                            </asp:DropDownList>
                                                            <asp:Label ID="lblAdjtype" runat="server" Text="Adj Type" CssClass="qs-label"></asp:Label>
                                                            <asp:DropDownList ID="cboAdjustmentType" TabIndex="2" runat="server" onchange="fnAdjtype();"
                                                                CssClass="txtbox" Width="130">
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="qsx-topgrid">
                                                    <div class="qs-form-row">
                                                        <div class="qs-form-row__label"><span class="qs-label">Voucher No</span></div>
                                                        <div class="qs-form-row__ctrl">
                                                            <asp:TextBox ID="txtVoucherNo" TabIndex="4" runat="server" CssClass="txtbox_no" Width="100"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="qs-form-row">
                                                        <div class="qs-form-row__label"><span class="qs-label">Date</span></div>
                                                        <div class="qs-form-row__ctrl">
                                                            <asp:UpdatePanel ID="UpdatePaneldate" runat="server" UpdateMode="Conditional">
                                                                <ContentTemplate>
                                                                    <div class="qsx-igrp">
                                                                        <asp:TextBox ID="txtDate" TabIndex="5" runat="server" CssClass="txtbox_disable" MaxLength="50"
                                                                            BorderWidth="1px" Enabled="false"></asp:TextBox>
                                                                        <div style="position: relative; display: inline-block;" id="divdt" runat="server">
                                                                            <button id="btnDate" class="btn" tabindex="6" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                                                                        </div>
                                                                    </div>
                                                                </ContentTemplate>
                                                            </asp:UpdatePanel>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">Against</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <div class="qsx-inline">
                                                            <asp:DropDownList ID="cboAgainst" TabIndex="8" runat="server" CssClass="txtbox" onchange="fnagainstgrid();"
                                                                Width="130">
                                                                <asp:ListItem Value="1">Purchase</asp:ListItem>
                                                                <asp:ListItem Value="2">Advance</asp:ListItem>
                                                            </asp:DropDownList>
                                                            <asp:Panel ID="pnlCheck" runat="server">
                                                                <asp:RadioButton ID="chkCash" onclick="fnchequedel();" runat="server" CssClass="lbl_chk"
                                                                    Text="Cash" GroupName="PayMode" TabIndex="9"></asp:RadioButton>
                                                                <asp:RadioButton ID="chkCheque" onclick="fnchequedel();" runat="server" CssClass="lbl_chk"
                                                                    Text="Cheque" GroupName="PayMode" TabIndex="10"></asp:RadioButton>
                                                                <asp:RadioButton ID="chkDD" onclick="fnchequedel();" runat="server" CssClass="lbl_chk"
                                                                    Text="DD" GroupName="PayMode" TabIndex="11"></asp:RadioButton>
                                                                <asp:RadioButton ID="chkBankTr" onclick="fnchequedel();" runat="server" CssClass="lbl_chk"
                                                                    Text="Bank Transfer" GroupName="PayMode" TabIndex="12"></asp:RadioButton>
                                                            </asp:Panel>
                                                        </div>
                                                        <asp:Label ID="lblagainst" runat="server" CssClass="lbl_red"></asp:Label>
                                                    </div>
                                                </div>
                                            </div>
                                            <!--End Left-->
                                            <!--Right-->
                                            <div class="qsx-col">
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">Reference</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:TextBox ID="txtReference" TabIndex="3" runat="server" CssClass="txtbox" Width="258"
                                                            MaxLength="50"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">Supplier</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <div class="qsx-igrp">
                                                            <div class="qsx-sl">
                                                                <usrctrl:SearchList ID="usrctrlSupplier" TabIndex="7" runat="server" MaxLength="50"
                                                                    WebServiceName="SearchList" WebFunctionName="GetSuppData" ItemSelectedJsFn="fnSupplierselected();"
                                                                    DelayTime="250" ListHeight="170" UsrCtrlWidth="258"></usrctrl:SearchList>
                                                            </div>
                                                            <input id="btnSearch" class="btn" onclick="fnSupplierSearch(1);" type="button" value="..."
                                                                runat="server" />
                                                            <%--<INPUT id="btnnew" class="btn" onclick="fnSupplierSearch(2);" type=button value="New" runat="server" />--%>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">Amount</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:UpdatePanel ID="pnlautofill" runat="server" UpdateMode="Conditional">
                                                            <ContentTemplate>
                                                                <div class="qsx-igrp">
                                                                    <asp:TextBox ID="txtAmount" TabIndex="12" onkeypress="return PrecessKeyDecimal(this,event)"
                                                                        runat="server" CssClass="txtbox" onchange="fnAmount();" MaxLength="12" Width="200"></asp:TextBox>
                                                                    <asp:Button ID="btnAutofill" TabIndex="13" runat="server" CssClass="hiddencol" Text="AutoFill"
                                                                        OnClientClick="fnAutoFill();"></asp:Button>
                                                                </div>
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                    </div>
                                                </div>
                                            </div>
                                            <!--End Right-->
                                        </div>
                                        <%-- /qsx-head-grid --%>
                                        <!--chequedetails-->
                                        <asp:Panel ID="pnlCheque" runat="server">
                                            <div class="qsx-head-grid">
                                                <!--Left-->
                                                <div class="qsx-col">
                                                    <div class="qsx-topgrid">
                                                        <div class="qs-form-row">
                                                            <div class="qs-form-row__label"><span class="qs-label">Chq No/UTR No</span></div>
                                                            <div class="qs-form-row__ctrl">
                                                                <asp:TextBox ID="txtNo" TabIndex="14" runat="server" CssClass="txtbox_no" Width="160"
                                                                    MaxLength="25"></asp:TextBox>
                                                            </div>
                                                        </div>
                                                        <div class="qs-form-row">
                                                            <div class="qs-form-row__label"><span class="qs-label">Date</span></div>
                                                            <div class="qs-form-row__ctrl">
                                                                <asp:UpdatePanel ID="UpdatePanelChqdate" runat="server" UpdateMode="Conditional">
                                                                    <ContentTemplate>
                                                                        <div class="qsx-igrp">
                                                                            <asp:TextBox ID="txtChqDate" TabIndex="15" runat="server" CssClass="txtbox_date"
                                                                                MaxLength="50" BorderWidth="1px" Enabled="false"></asp:TextBox>
                                                                            <div style="position: relative; display: inline-block;" id="divChqdt" runat="server">
                                                                                <button id="btnChqDate" class="btn" tabindex="16" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                                                                            </div>
                                                                        </div>
                                                                    </ContentTemplate>
                                                                </asp:UpdatePanel>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <!--End Left-->
                                                <!--Right-->
                                                <div class="qsx-col">
                                                    <div class="qs-form-row">
                                                        <div class="qs-form-row__label"><span class="qs-label">Bank Name</span></div>
                                                        <div class="qs-form-row__ctrl">
                                                            <asp:DropDownList ID="cboBankBook" TabIndex="17" CssClass="txtbox" Width="290" runat="server">
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>
                                                </div>
                                                <!--End Right-->
                                            </div>
                                        </asp:Panel>
                                        <!--end cheque details-->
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
                                                    Payment Details</div>
                                                <div class="qs-card__body" id="qsxLineBody" style="padding: 10px 12px; overflow-x: auto; max-width: 100%;">
                                                    <asp:UpdatePanel ID="pnlLblError" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <asp:Label runat="server" ID="lblError" CssClass="error_msg"></asp:Label>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                    <asp:UpdatePanel ID="pnlGrid" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <usrctrl:GRID ID="THIRDLEVEL" runat="server"></usrctrl:GRID>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                            </div>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <!--endmiddele-->
                        <!--bottom-->
                        <tr>
                            <td>
                                <div class="qs-card qs-gap qsx-headcard">
                                    <div class="qs-section-hd">
                                        <div class="qs-section-hd__dot"></div>
                                        Other Details</div>
                                    <div class="qs-card__body">
                                        <div class="qsx-head-grid">
                                            <!--Left-->
                                            <div class="qsx-col">
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">Paid Through</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:TextBox ID="txtPaidThourgh" TabIndex="38" runat="server" CssClass="txtbox" Width="290"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">Incharge</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <div class="qsx-sl qsx-sl--fixed">
                                                            <usrctrl:SearchList ID="ExecutiveSearch" TabIndex="39" runat="server" WebServiceName="PaymentService"
                                                                WebFunctionName="fnExecutives" DelayTime="250" ListHeight="200" UsrCtrlWidth="200"
                                                                UsrCtrlMaxLength="50"></usrctrl:SearchList>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">Opening Amount</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:UpdatePanel ID="udpOpAmount" runat="server" UpdateMode="Conditional">
                                                            <ContentTemplate>
                                                                <asp:TextBox ID="txtOpeningAmount" runat="server" onkeypress="return PrecessKeyDecimal(this,event)"
                                                                    onchange="fnOpeningAmount();" CssClass="txtbox" TabIndex="40" Width="290"></asp:TextBox>
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                    </div>
                                                </div>
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">Un Adjust Amt</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:UpdatePanel ID="pnlUnadjAmount" runat="server" UpdateMode="Conditional">
                                                            <ContentTemplate>
                                                                <asp:TextBox ID="txtUnAdjAmt" runat="server" CssClass="txtbox" TabIndex="40" Width="290"></asp:TextBox>
                                                                <asp:HiddenField ID="hid_Gridtotal" runat="server"></asp:HiddenField>
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                    </div>
                                                </div>
                                            </div>
                                            <!--End Left-->
                                            <!--Right-->
                                            <div class="qsx-col">
                                                <div class="qs-form-row qs-form-row--top">
                                                    <div class="qs-form-row__label"><span class="qs-label">Narration</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:TextBox ID="txtNarration" TabIndex="41" runat="server" CssClass="txtbox" Width="400"
                                                            TextMode="MultiLine" Height="60"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <asp:Label ID="lblReconsileDate" runat="server" Text="" CssClass="error_msg"></asp:Label>
                                            </div>
                                            <!--End Right-->
                                        </div>
                                    </div>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td height="15">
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
    <br />
</asp:Content>
