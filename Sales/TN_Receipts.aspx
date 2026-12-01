<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="TN_Receipts.aspx.vb" Inherits="TN_Receipts" Title="Receipts" %>

<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Sales.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="GRIDOTHER" Src="~/Usr_Ctrl/IdeaGRID_OtherCharges.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />

    <script language='javascript' src="../js/ideavalidation.js?v=2"></script>

    <script language='javascript' src="../js/calendar.js?v=2"></script>

    <script language='javascript' src="../js/calendar-en.js?v=2"></script>

    <script language='javascript' src="../js/calendar-setup.js?v=2"></script>

    <script language='javascript' src="../js/Receipts.js?v=3.2"></script>

    <script language='javascript' src="../js/UsrCtrl.js?v=2"></script>

    <!-- Redesign (matches TN_Delivery_Return.aspx / TN_Payment_Voucher.aspx).
         Global redesign CSS is css/psi-redesign.css, loaded by the master because
         this page is listed in App_Code/PSIRedesign.vb. -->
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
        /* The wide grid scrolls inside its own card (never the page). */
        .qtn-app table.qsx-gridwrap { table-layout: fixed; width: 100% !important; }
        .qtn-app table.qsx-gridwrap > tbody > tr > td { max-width: 100%; }
        #qsxLineBody { overflow-x: auto; overflow-y: hidden; max-width: 100%; width: 100%; }
        .qtn-app .qsx-gridcard { overflow-x: auto; max-width: 100%; }

        /* Receipt grid (with its title and Add / Clear buttons) centred in its
           card; the error message above it too. The server shows PnlThirdLevel
           with display:table-cell, which would shrink it — keep it a full-width
           block so the grid can centre. */
        .qtn-app #qsxLineBody [id$="THIRDLEVEL_UpdatePanelSecond"] > table {
            margin-left: auto;
            margin-right: auto;
        }

        .qtn-app #qsxLineBody [id$="PnlThirdLevel"]:not([style*="none"]) {
            display: block !important;
            width: 100%;
        }

        .qtn-app #qsxLineBody [id$="pnlLblError"] { text-align: center; }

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

        /* SearchList boxes fill their wrapper. The control renders
           <div><table><input id=…txtsearch>. */
        .qtn-app .qsx-headcard .qsx-sl { flex: 1 1 auto; min-width: 0; }
        .qtn-app .qsx-headcard .qsx-sl table { width: 100% !important; }
        .qtn-app .qsx-headcard .qsx-sl input[id*="txtsearch"] { width: 100% !important; box-sizing: border-box; }
        .qtn-app .qsx-headcard .qsx-sl--left { flex: 0 1 450px; width: 450px; max-width: 100%; }
        .qtn-app .qsx-headcard .qsx-sl--fixed { flex: 0 1 290px; width: 290px; max-width: 100%; }

        /* Customer (right column): fixed 510px group; the search box stretches to
           fill what the … button leaves (and the full 510px when it is hidden on a
           loaded voucher). */
        .qtn-app .qsx-headcard .qsx-igrp:has(input[id$="btnSearch"]) { max-width: 510px; }
        .qtn-app .qsx-headcard .qsx-igrp input[id$="btnSearch"] { width: 36px; padding: 0; }

        /* Customer name in bold (new and loaded vouchers). Applied to everything
           inside the Customer search box wrapper, so it holds whichever element the
           locked (loaded-voucher) search control renders the name with. */
        .qtn-app .qsx-headcard .qsx-igrp:has(input[id$="btnSearch"]) .qsx-sl,
        .qtn-app .qsx-headcard .qsx-igrp:has(input[id$="btnSearch"]) .qsx-sl *,
        .qtn-app .qsx-headcard [id*="usrctrlCustomer"] {
            font-weight: 700 !important;
        }

        /* Left column: V.No / Date row (and Chq No / Date row) capped at 450px. */
        .qtn-app .qsx-headcard .qsx-col:first-child .qsx-topgrid {
            max-width: calc(var(--qs-col-label) + 8px + 450px);
        }

        /* Right column text boxes (Rcvd Through, Bank) end 510px after the label. */
        .qtn-app .qsx-headcard .qs-form-row__ctrl > input[id$="txtReceivedThourgh"],
        .qtn-app .qsx-headcard .qs-form-row__ctrl > input[id$="txtBankDeatails"] {
            width: 100% !important;
            max-width: 510px;
        }

        /* Inline groups: Type + Adj Type, Against + payment mode. */
        .qtn-app .qsx-headcard .qsx-inline { display: flex; align-items: center; flex-wrap: wrap; gap: 6px 14px; }

        .qtn-app .qsx-headcard [id$="pnlCheck"] {
            display: inline-flex;
            align-items: center;
            flex-wrap: wrap;
        }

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
        /* Topgrids are not .qs-form-row, so give them (and the row after them)
           the same divider the other rows get. */
        .qtn-app .qsx-headcard .qs-form-row + .qsx-topgrid,
        .qtn-app .qsx-headcard .qsx-topgrid + .qs-form-row {
            border-top: 1px solid var(--qs-border-soft);
        }

        /* Date boxes: fixed 150px and 26px high (txtbox_disable / txtbox_date
           have no height of their own); label + box + calendar at the right end
           of the row, label hugging the box. */
        .qtn-app .qsx-headcard .qsx-igrp > input[id$="txtreqdt"],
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

        /* Cheque details sit in their own grid inside the Header card. The server
           shows the panel with display:table-cell, which would shrink it to its
           content — keep it a full-width block. Same for the From Branch info. */
        .qtn-app .qsx-headcard [id$="pnlCheque"] {
            border-top: 1px solid var(--qs-border-soft);
        }

            .qtn-app .qsx-headcard [id$="pnlCheque"]:not([style*="none"]),
            .qtn-app .qsx-headcard [id$="pnlOtherBranchInfo"]:not([style*="none"]) {
                display: block !important;
                width: 100%;
            }

        /* Incharge / Rcvd Through / Bank Name block below the cheque row: same
           divider above it as the other rows. */
        .qtn-app .qsx-headcard .qsx-grid-sep {
            border-top: 1px solid var(--qs-border-soft);
        }

        /* Radio buttons: one character of space before the label, label
           vertically centred, gap between options. */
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

    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="~/webservice/ReceiptService.asmx"></asp:ServiceReference>
                <asp:ServiceReference Path="~/WebService/SearchList.asmx"></asp:ServiceReference>
            </Services>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="pnlSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <div id="qsxFitRoot">
                    <div class="qsx-page qtn-app">
                        <%-- Blue page-header card (matches Delivery Return). The action bar
                             (AMDVC), Last number and Audited status were moved up here from
                             the old bottom bar / top-left / right column. --%>
                        <div class="qsx-header">
                            <div class="qsx-header__left">
                                <div class="qsx-header__icon">&#128176;</div>
                                <div>
                                    <div class="qs-title">Receipt Voucher</div>
                                    <div class="qs-subtitle">Sales / Transaction Entry</div>
                                </div>
                            </div>
                            <div class="qsx-header__right">
                                <div class="qsx-header__actions">
                                    <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server">
                                        <ContentTemplate>
                                            <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                                <span class="qsx-lastno" title="Last Receipt Voucher number">Last:&nbsp;
                                    <asp:UpdatePanel ID="pnlLastRectNO" runat="server" UpdateMode="Conditional" RenderMode="Inline">
                                        <ContentTemplate>
                                            <asp:Label ID="lblLastRectNO" runat="server" CssClass="lbl_invoice"></asp:Label>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                    <asp:Label ID="lblStatus" runat="server" CssClass="status_lbl"></asp:Label>
                                </span>
                            </div>
                        </div>
                <table border="0" cellpadding="0" cellspacing="0" width="900" align="center" class="bor_table qsx-maintable">
                    <tr style="display: none;">
                        <td class="head">Receipt Voucher</td>
                    </tr>
                    <tr>
                        <td height="20">
                            <asp:HiddenField ID="hid_ChkAgainst" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hiddate" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidOnBeHalfGridFill" runat="Server"></asp:HiddenField>
                            <asp:HiddenField ID="hid_Amount" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hid_LastVoNo" runat="Server"></asp:HiddenField>
                            <asp:HiddenField ID="hidyear" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidgridfill" runat="server"></asp:HiddenField>
                            <input id="hidReceiptid" type="hidden" runat="server" />
                            <asp:HiddenField ID="hidGridFormat" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidOnBeHalfFormat" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidtype" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidagainst" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidchkdetails" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidCustomerid" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="Hidtesting" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidcustomerchage" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hid_Sessclr" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hid_total" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hid_SetFocus" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hid_AODate" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hid_OnBeHalf" runat="Server"></asp:HiddenField>
                            <asp:HiddenField ID="hid_BankBook1" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hid_branch" runat="server"></asp:HiddenField>
                            <input id="hidSaleReturnID" type="hidden" runat="server" />
                            <asp:HiddenField ID="hidAmountChange" runat="server" />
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
                                                        <asp:DropDownList ID="cboType" TabIndex="1" runat="server" Width="130" CssClass="txtbox"
                                                            onchange="fntype();">
                                                            <asp:ListItem Value="1">Receipts</asp:ListItem>
                                                            <asp:ListItem Value="2">Adjustments</asp:ListItem>
                                                            <asp:ListItem Value="3">Journal</asp:ListItem>
                                                            <asp:ListItem Value="4">Return Credit</asp:ListItem>
                                                        </asp:DropDownList>
                                                        <asp:Label ID="lblAdjtype" runat="server" Text="Adj Type" CssClass="qs-label"></asp:Label>
                                                        <asp:DropDownList ID="cboAdjustmentType" TabIndex="2" runat="server" onchange="fnAdjtype();"
                                                            Width="130" CssClass="txtbox">
                                                        </asp:DropDownList>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="qsx-topgrid">
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">V.No</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:TextBox ID="txtVoucherNo" TabIndex="3" runat="server" Width="100" CssClass="txtbox_no"
                                                            Enabled="False"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">Date</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:UpdatePanel ID="UpdatePaneldate" runat="server" UpdateMode="Conditional">
                                                            <ContentTemplate>
                                                                <div class="qsx-igrp">
                                                                    <asp:TextBox ID="txtreqdt" TabIndex="4" runat="server" CssClass="txtbox_disable"
                                                                        MaxLength="50" Enabled="false" BorderWidth="1px" Width="97"></asp:TextBox>
                                                                    <div style="position: relative; display: inline-block;" id="divdt" runat="server">
                                                                        <button id="btnreqdt" class="btn" tabindex="0" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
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
                                                        <asp:DropDownList ID="cboAgainst" TabIndex="8" runat="server" Width="130" CssClass="txtbox"
                                                            onchange="fnagainstgrid();">
                                                            <asp:ListItem Value="1">Sales</asp:ListItem>
                                                            <asp:ListItem Value="2">Advance</asp:ListItem>
                                                        </asp:DropDownList>
                                                        <asp:Panel ID="pnlCheck" runat="server">
                                                            <asp:RadioButton ID="chkCash" runat="server" CssClass="lbl_chk" Text="Cash" GroupName="optpaymode"
                                                                value="1" onclick="fnchequedel();" TabIndex="9"></asp:RadioButton>
                                                            <asp:RadioButton ID="chkCheque" runat="server" CssClass="lbl_chk" Text="Cheque/DD"
                                                                GroupName="optpaymode" value="2" onclick="fnchequedel();" TabIndex="10"></asp:RadioButton>
                                                            <asp:RadioButton ID="chkBankTr" runat="server" CssClass="lbl_chk" Text="Bank Transfer"
                                                                GroupName="optpaymode" value="3" onclick="fnchequedel();" TabIndex="11"></asp:RadioButton>

                                                            <!--<asp:RadioButton ID="chkDD" runat="server" CssClass="lbl_chk" Text="DD" groupname="optpaymode"  value="3" onclick="fnchequedel();" TabIndex="11"></asp:RadioButton>-->
                                                            <%--<asp:RadioButton ID="chkJournal" runat="server" CssClass="lbl_chk" Text="Journal" groupname="optpaymode" value="3" onclick="fnchequedel();" TabIndex="11">
</asp:RadioButton>--%>
                                                        </asp:Panel>
                                                    </div>
                                                    <asp:Label ID="lblagainst" runat="server" CssClass="lbl_red"></asp:Label>
                                                </div>
                                            </div>
                                        </div>
                                        <!--End Left-->
                                        <!--Right-->
                                        <div class="qsx-col">
                                            <%-- Kept from the old page: this control sits inside an HTML comment
                                                 (so it never renders) but ASP.NET still declares it and the
                                                 code-behind sets txtReference.Text. --%>
                                            <!--<tr>
<td class="lbl" width="100">Reference</td>
<td><asp:Textbox id="txtReference" runat="server" CssClass="txtbox" Width="300"></asp:Textbox></td>
</tr>-->
                                            <%-- Empty first row so Customer sits level with V.No / Date and
                                                 Amount with Against, as on the original form. --%>
                                            <div class="qs-form-row qsx-row-blank"></div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Customer</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <div class="qsx-igrp">
                                                        <div class="qsx-sl">
                                                            <usrctrl:SearchList ID="usrctrlCustomer" TabIndex="6" runat="server" UsrCtrlWidth="275"
                                                                UsrCtrlListWidth="275" MaxLength="50" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fncustomerselected();"
                                                                WebServiceName="SearchList" WebFunctionName="GetCustData"></usrctrl:SearchList>
                                                        </div>
                                                        <input id="btnSearch" class="btn" onclick="fnCustomerSearch(1);" type="button" value="..."
                                                            runat="server" />
                                                        <%--<INPUT id="btnnew" class="btn" onclick="fnCustomerSearch(2);" type=button value="New" runat="server" />--%>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Amount</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:UpdatePanel ID="pnlautofill" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <div class="qsx-igrp">
                                                                <asp:TextBox ID="txtAmount" MaxLength="12" onkeypress="return PrecessKeyDecimal(this,event)"
                                                                    onchange="fnAmount();" runat="server" CssClass="txtbox" align="right" Width="200"
                                                                    TabIndex="14"></asp:TextBox>
                                                                <button id="btnfill" class="hiddencol" onclick="fnAutoFill();" runat="server" type="button"
                                                                    causesvalidation="false" tabindex="15">
                                                                    AutoFill</button>
                                                            </div>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                            </div>
                                        </div>
                                        <!--End Right-->
                                    </div>
                                    <%-- /qsx-head-grid --%>
                                    <!--Chequemode-->
                                    <asp:Panel ID="pnlCheque" runat="server">
                                        <div class="qsx-head-grid">
                                            <!--Left-->
                                            <div class="qsx-col">
                                                <div class="qsx-topgrid">
                                                    <div class="qs-form-row">
                                                        <div class="qs-form-row__label"><span class="qs-label">Chq No/UTR No</span></div>
                                                        <div class="qs-form-row__ctrl">
                                                            <asp:TextBox ID="txtNo" TabIndex="16" MaxLength="25" runat="server" Width="160" CssClass="txtbox_no"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="qs-form-row">
                                                        <div class="qs-form-row__label"><span class="qs-label">Date</span></div>
                                                        <div class="qs-form-row__ctrl">
                                                            <asp:UpdatePanel ID="UpdatePanelChqdate" runat="server" UpdateMode="Conditional">
                                                                <ContentTemplate>
                                                                    <div class="qsx-igrp">
                                                                        <asp:TextBox ID="txtChqDate" TabIndex="17" runat="server" CssClass="txtbox_date"
                                                                            MaxLength="50" Enabled="false" BorderWidth="1px"></asp:TextBox>
                                                                        <div style="position: relative; display: inline-block;" id="divChqdt" runat="server">
                                                                            <button id="btnChqDate" class="btn" tabindex="18" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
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
                                                    <div class="qs-form-row__label"><span class="qs-label">Bank</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:TextBox ID="txtBankDeatails" TabIndex="19" runat="server" Width="275" CssClass="txtbox"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                            <!--End Right-->
                                        </div>
                                    </asp:Panel>
                                    <!--end Chequemode-->
                                    <%-- Incharge | Rcvd Through, then Bank Name — below the cheque row,
                                         as on the original form. --%>
                                    <div class="qsx-head-grid qsx-grid-sep">
                                        <!--Left-->
                                        <div class="qsx-col">
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Incharge</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <div class="qsx-sl qsx-sl--left">
                                                        <usrctrl:SearchList ID="ExecutiveSearch" TabIndex="21" runat="server" UsrCtrlWidth="292"
                                                            ListHeight="200" DelayTime="250" WebServiceName="ReceiptService" WebFunctionName="fnExecutives"
                                                            UsrCtrlMaxLength="50"></usrctrl:SearchList>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <!--End Left-->
                                        <!--Right-->
                                        <div class="qsx-col">
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Rcvd Through</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:TextBox ID="txtReceivedThourgh" TabIndex="22" runat="server" CssClass="txtbox"
                                                        Width="275"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Bank Name</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:DropDownList ID="cboBankBook" TabIndex="20" CssClass="txtbox" Width="290" runat="server">
                                                    </asp:DropDownList>
                                                    <%--<asp:DropDownList ID="cboBankBook" tabindex="20" cssclass="txtbox" width="105" runat="server"></asp:DropDownList>--%>
                                                </div>
                                            </div>
                                        </div>
                                        <!--End Right-->
                                    </div>
                                </div>
                            </div>
                            <%-- /qs-card Header Details --%>
                        </td>
                    </tr>
                    <!--end top-->
                    <!--grid-->
                    <tr>
                        <td>
                            <table class="qsx-gridwrap" cellspacing="0" cellpadding="0" border="0">
                                <tr>
                                    <td>
                                        <div class="qs-card qs-gap qsx-gridcard">
                                            <div class="qs-section-hd">
                                                <div class="qs-section-hd__dot"></div>
                                                Receipt Voucher Details</div>
                                            <div class="qs-card__body" id="qsxLineBody" style="padding: 10px 12px; overflow-x: auto; max-width: 100%;">
                                                <asp:UpdatePanel ID="pnlLblError" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <asp:Label ID="lblErr" runat="server" CssClass="error_msg"></asp:Label>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                                <asp:Panel ID="PnlThirdLevel" runat="server">
                                                    <asp:UpdatePanel ID="pnlgrid" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <usrctrl:GRID ID="THIRDLEVEL" runat="server"></usrctrl:GRID>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </asp:Panel>
                                            </div>
                                        </div>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <!--end grid-->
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
                                            <div class="qs-form-row qs-form-row--top">
                                                <div class="qs-form-row__label"><span class="qs-label">Narration</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:TextBox ID="txtNarration" TabIndex="39" runat="server" Width="292" CssClass="txtbox"
                                                        Height="40" TextMode="MultiLine"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Opening Amt</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:UpdatePanel ID="udpOpAmount" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <asp:TextBox ID="txtOpeningAmount" runat="server" onkeypress="return PrecessKeyDecimal(this,event)" onchange="fnOpeningAmount();" CssClass="txtbox" TabIndex="40" Width="150"></asp:TextBox>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Un Adj Amt</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:UpdatePanel ID="pnlUnAdjAmount" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <asp:TextBox ID="txtUnAdjAmt" runat="server" CssClass="txtbox" Enabled="False" TabIndex="40"
                                                                Width="150"></asp:TextBox>
                                                            <asp:HiddenField ID="hidtotal" runat="server"></asp:HiddenField>
                                                            <asp:HiddenField ID="hid_Gridtotal" runat="server"></asp:HiddenField>
                                                            <asp:HiddenField ID="hid_OnBeGridtot" runat="server"></asp:HiddenField>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Prepared by</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <div class="qsx-sl qsx-sl--fixed">
                                                        <usrctrl:SearchList ID="Preparedby" TabIndex="41" runat="server" UsrCtrlWidth="292"
                                                            ListHeight="200" DelayTime="250" WebServiceName="ReceiptService" WebFunctionName="fnExecutives"
                                                            UsrCtrlMaxLength="50"></usrctrl:SearchList>
                                                    </div>
                                                    <asp:Label ID="lblReconsileDate" runat="server" Text="" CssClass="error_msg"></asp:Label>
                                                </div>
                                            </div>
                                        </div>
                                        <!--End Left-->
                                        <!--Right-->
                                        <div class="qsx-col">
                                            <asp:UpdatePanel ID="pnlgridother" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <usrctrl:GRIDOTHER ID="FIFTHLEVEL" runat="server"></usrctrl:GRIDOTHER>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                            <asp:UpdatePanel ID="pnlOnbehalfInfo" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <asp:Panel ID="pnlOtherBranchInfo" runat="server">
                                                        <div class="qs-form-row">
                                                            <div class="qs-form-row__label"><span class="qs-label">From Branch</span></div>
                                                            <div class="qs-form-row__ctrl">
                                                                <asp:TextBox ID="txtFromBranch" Enabled="False" runat="server" CssClass="txtbox"
                                                                    Width="290" TabIndex="52"></asp:TextBox>
                                                            </div>
                                                        </div>
                                                        <div class="qs-form-row">
                                                            <div class="qs-form-row__label"><span class="qs-label">Receipt No</span></div>
                                                            <div class="qs-form-row__ctrl">
                                                                <div class="qsx-inline">
                                                                    <asp:TextBox ID="txtFromReceiptNo" runat="server" Enabled="False" CssClass="txtbox"
                                                                        Width="110" TabIndex="53"></asp:TextBox><asp:HiddenField ID="hidFromReceiptID" runat="Server"></asp:HiddenField>
                                                                    <span class="qs-label">Date</span>
                                                                    <asp:TextBox ID="txtFromReceiptDate" Enabled="False" runat="server" CssClass="txtbox"
                                                                        Width="110" TabIndex="54"></asp:TextBox>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </asp:Panel>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </div>
                                        <!--End Right-->
                                    </div>
                                </div>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td height="5"></td>
                    </tr>
                    <!--end bottom-->
                    <!--popup-->
                    <tr>
                        <td>
                            <asp:UpdatePanel ID="pnlOnBeJournal" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:Panel ID="pnlOnBeHalf" runat="server" CssClass="receipt_popup">
                                        <table class="bor_table" cellspacing="0" cellpadding="0" width="500" align="center"
                                            border="0">
                                            <tr>
                                                <td class="head">Pending Journal Against Receipts</td>
                                            </tr>
                                            <tr>
                                                <td height="20" align="center">
                                                    <asp:UpdatePanel ID="pnlErrorLbl" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <asp:Label ID="lblPndReceipt" runat="Server"></asp:Label>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </td>

                                            </tr>
                                            <tr>
                                                <td align="center">
                                                    <asp:UpdatePanel ID="pnlJournal" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <asp:GridView ID="gvwJournal" runat="server" Width="450px" AutoGenerateColumns="False"
                                                                TabIndex="12">
                                                                <Columns>
                                                                    <asp:BoundField DataField="SNO" HeaderText="S.No">
                                                                        <ItemStyle CssClass="pad_grid_tax"></ItemStyle>
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="FromReceiptID" Visible="False" HeaderText="FromReceiptID">
                                                                        <ItemStyle CssClass="pad_grid_tax"></ItemStyle>
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="FromBranch" HeaderText="Receiving Branch">
                                                                        <ItemStyle CssClass="pad_grid_tax"></ItemStyle>
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="FromBranchID" Visible="False" HeaderText="FromBranchID">
                                                                        <ItemStyle CssClass="pad_grid_tax"></ItemStyle>
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="Amount" HeaderText="Amount">
                                                                        <ItemStyle CssClass="pad_grid_tax"></ItemStyle>
                                                                    </asp:BoundField>
                                                                    <asp:TemplateField HeaderText="Rept No">
                                                                        <ItemTemplate>
                                                                            <asp:LinkButton ID="FReceiptNo" TabIndex="13" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "FromReceiptNo") %>'
                                                                                CommandName="Select" CommandArgument='<%# DataBinder.Eval(Container.DataItem, "FromReceiptID") %>'></asp:LinkButton>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:BoundField DataField="Date" HeaderText="Date">
                                                                        <ItemStyle CssClass="pad_grid_tax"></ItemStyle>
                                                                    </asp:BoundField>
                                                                    <asp:BoundField DataField="Type" HeaderText="Type">
                                                                        <ItemStyle CssClass="pad_grid_tax"></ItemStyle>
                                                                    </asp:BoundField>
                                                                </Columns>
                                                                <RowStyle CssClass="grd_content"></RowStyle>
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
                                        </table>
                                    </asp:Panel>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <!--endopoup-->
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
