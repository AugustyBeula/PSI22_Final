<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="TN_Purchase_Return.aspx.vb" Inherits="Purchase_System_Purchase_Return"
    Title="Purchase Return" %>

<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Purchase.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register Src="~/Usr_Ctrl/IdeaGRID_OtherCharges.ascx" TagName="UsrCtrlOtherCharges"
    TagPrefix="uc3" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SeraialNOGRID" Src="~/Usr_Ctrl/IdeaSerialNo.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />

    <script language='javascript' src="../js/ideavalidation.js"></script>

    <script language='javascript' src="../js/calendar.js"></script>

    <script language='javascript' src="../js/calendar-en.js"></script>

    <script language='javascript' src="../js/calendar-setup.js"></script>

    <script language='javascript' src="../js/PurchaseReturn.js?ver=1.7"></script>

    <script language='javascript' src="../js/Grid_PurchaseReturn.js"></script>

    <script language='javascript' src="../js/UsrCtrl.js"></script>

    <script language="JavaScript" type="text/javascript">
      window.onunload = function () {
        postBackHiddenField(pageCtrlBaseStr+'hidpageUnload');
      }
    </script>

    <!-- Redesign (matches TN_Purchase_bill.aspx). Global redesign CSS is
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
        .qtn-app .qsx-headcard .qs-form-row__ctrl > input.txtbox { width: 100% !important; }
        .qtn-app .qsx-headcard .qsx-col,
        .qtn-app .qsx-headcard .qs-form-row__ctrl,
        .qtn-app .qsx-headcard .qsx-igrp { min-width: 0; }

        /* Input groups (Date + calendar, Supplier + …) stay on one line. */
        .qtn-app .qsx-igrp { display: flex; align-items: center; gap: 6px; flex-wrap: nowrap; }
        .qtn-app .qsx-igrp > input.txtbox_disable { flex: 1 1 auto; min-width: 0; }
        .qtn-app .qsx-igrp .btn, .qtn-app .qsx-igrp > div[id*="div" i] { flex: 0 0 auto; }

        /* Supplier SearchList fills its group. The control renders
           <div><table><input id=…txtsearch>. */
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

        /* Right column: Reference box ends short of the card edge. */
        .qtn-app .qsx-headcard .qsx-col:last-child .qs-form-row__ctrl > input[id$="txtReference"] {
            max-width: 510px;
        }

        /* Row alignment across the two columns: every header row has the same
           height and the same 1px divider, so V.NO|Reference, Supplier|Stock Point,
           GST|Against and GST Scheme|Type sit on the same lines. */
        .qtn-app .qsx-headcard .qsx-head-grid .qs-form-row:not(.qs-form-row--top) {
            min-height: 42px;
            align-items: center;
        }

        .qtn-app .qsx-headcard .qsx-head-grid .qsx-topgrid {
            padding-bottom: 0;
            margin-bottom: 0;
        }

        /* V.NO Date box: fixed 150px (same as Purchase Bill); label + box +
           calendar sit at the right end of the row, label hugging the box. */
        .qtn-app .qsx-headcard .qsx-igrp > input[id$="txtDate"] {
            flex: 0 0 150px;
            width: 150px !important;
        }

        .qtn-app .qsx-headcard .qsx-topgrid > .qs-form-row + .qs-form-row {
            justify-self: end;
            grid-template-columns: auto auto;
        }

            .qtn-app .qsx-headcard .qsx-topgrid > .qs-form-row + .qs-form-row .qsx-igrp {
                width: auto;
            }

        /* Date box (txtbox_disable has no height of its own) matches the 26px
           height of the other textboxes. */
        .qtn-app .qsx-headcard input.txtbox_disable {
            height: 26px;
            padding: 0 8px;
            box-sizing: border-box;
        }

        /* GST / VAT / Tax inline group. */
        .qtn-app .qsx-headcard .qsx-inline { display: flex; align-items: center; flex-wrap: wrap; gap: 6px 14px; }
        .qtn-app .qsx-headcard .qsx-inline > div { flex: 0 0 auto; }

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
           because the global rule targets "gvtax"). */
        .qtn-app .qsx-subcard .qs-card__body table[id*="gvtax" i] { width: 100% !important; }
        .qtn-app .qsx-subcard [id*="gvtax" i] { border-radius: 8px !important; overflow: hidden !important; }
        .qtn-app .qsx-subcard [id*="gvtax" i] td:not(.grd_head) { padding-top: 6px !important; padding-bottom: 6px !important; line-height: 1.3 !important; }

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

            /* Long serial lists: keep the popup inside the window and scroll it.
               The code-behind shows it with display:table-cell (or block), and
               table-cell ignores max-height, so turn that into block while showing. */
            .qtn-app .serialno[style*="table-cell"] { display: block !important; }
            .qtn-app .serialno {
                max-height: 90vh;
                overflow-y: auto;
                overflow-x: hidden;
                border-radius: 14px;
                background: #ffffff;
            }
            /* "Serial No" title stays visible while scrolling. Square corners: the
               popup itself rounds them, and a rounded title let the scrolled rows show
               through its corner. */
            .qtn-app .serialno td.head { position: sticky; top: 0; z-index: 3; border-radius: 0 !important; }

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

    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <services>
                <asp:ServiceReference Path="~/webservice/PurchaseReturnService.asmx" />
                <asp:ServiceReference Path="../WebService/SearchList.asmx"></asp:ServiceReference>
            </services>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <contenttemplate>
                <div id="qsxFitRoot">
                    <div class="qsx-page qtn-app">
                        <%-- Blue page-header card (matches Purchase Bill). The action bar
                             (AMDVC), Last number and Audited status were moved up here from
                             the old bottom bar / top-left / right column. --%>
                        <div class="qsx-header">
                            <div class="qsx-header__left">
                                <div class="qsx-header__icon">&#8617;</div>
                                <div>
                                    <div class="qs-title">Purchase Return</div>
                                    <div class="qs-subtitle">Purchase / Transaction Entry</div>
                                </div>
                            </div>
                            <div class="qsx-header__right">
                                <asp:Panel ID="pnlAMDVC" runat="server">
                                    <div class="qsx-header__actions">
                                        <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server" UpdateMode="conditional">
                                            <ContentTemplate>
                                                <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                </asp:Panel>
                                <span class="qsx-lastno" title="Last Purchase Return number">Last:&nbsp;
                                    <asp:UpdatePanel ID="pnlPurRetNo" runat="server" UpdateMode="conditional" RenderMode="Inline">
                                        <ContentTemplate>
                                            <asp:Label ID="lblLastPurRetNo" runat="server" Text="12" CssClass="lbl_invoice"></asp:Label>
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
                                Purchase Return</td>
                        </tr>
                        <tr>
                            <td height="20">
                                <asp:HiddenField ID="hidStockPoint" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidGridFormat" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="HidGridChangeIndex" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidGridFormatOC" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidpr" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidGridFill" runat="server"></asp:HiddenField>
                                <input id="hidDate" type="hidden" runat="server" />
                                <input id="hidSupplierID" type="hidden" runat="server" />
                                <input id="hidpyear" type="hidden" runat="server" />
                                <asp:HiddenField ID="hid_SessionClear" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidMultiUomController" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidSupplierselect" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidpageUnload" runat="Server"></asp:HiddenField>
                                <asp:HiddenField ID="HidItemID" runat="Server"></asp:HiddenField>
                                <asp:HiddenField ID="HidSODetailID" runat="Server"></asp:HiddenField>
                                <asp:HiddenField ID="HidSoScale" runat="Server"></asp:HiddenField>
                                <asp:HiddenField ID="hidShowAllItems" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="HidSNoSessionAdd" runat="Server"></asp:HiddenField>
                                <asp:HiddenField ID="HidSNoSessionClear" runat="Server"></asp:HiddenField>
                                <asp:HiddenField ID="HidSNoType" runat="Server"></asp:HiddenField>
                                <asp:HiddenField ID="HidSerialNo" runat="Server"></asp:HiddenField>
                                <asp:HiddenField ID="hidSerialSessClear" runat="server" />
                                <asp:HiddenField ID="HidSoQty" runat="Server"></asp:HiddenField>
                                <asp:HiddenField ID="hidOtherDelete" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidDateStatus" runat="Server" Value=""></asp:HiddenField>
                                <asp:HiddenField ID="hidIsSuperVisor" runat="Server" Value=""></asp:HiddenField>
                                <asp:HiddenField ID="HidPartNumber" runat="Server"></asp:HiddenField>
                                <asp:HiddenField ID="hidSupplierStateID" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="taxpercent" runat="server" Value="0"></asp:HiddenField>
                                <asp:HiddenField ID="hidSupplierGST" runat="server" />
                                 <asp:HiddenField ID="HidSTkClear" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>
                                <asp:UpdatePanel ID="pnlHidden" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:HiddenField ID="HidSerialFlag" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="HidSerialType" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="hid_RowEdit" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidGSTApplicableDate" runat="server" />
                                    </ContentTemplate>
                                </asp:UpdatePanel>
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
                                                            <asp:TextBox ID="txtVNO" TabIndex="1" runat="server" CssClass="txtbox_no" Width="95"
                                                                Enabled="False"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="qs-form-row">
                                                        <div class="qs-form-row__label"><span class="qs-label">Date</span></div>
                                                        <div class="qs-form-row__ctrl">
                                                            <div class="qsx-igrp">
                                                                <asp:TextBox ID="txtDate" TabIndex="2" runat="server" CssClass="txtbox_disable" Enabled="False"></asp:TextBox>
                                                                <div style="position: relative; display: inline-block;" id="divdt" runat="server">
                                                                    <button id="btnreqdt" class="btn" tabindex="3" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">Supplier</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <div class="qsx-igrp">
                                                            <div class="qsx-sl">
                                                                <usrctrl:SearchList ID="usrctrlSupplier" TabIndex="5" runat="server" MaxLength="50"
                                                                    UsrCtrlWidth="287" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnSupplierselected();"
                                                                    WebServiceName="SearchList" WebFunctionName="GetSuppData"></usrctrl:SearchList>
                                                            </div>
                                                            <input id="btnSearch" class="btn" onclick="fnSupplierSearch(1);" type="button" value="..."
                                                                runat="server" />
                                                            <!--<INPUT id="btnnew" class="btn" onclick="fnSupplierSearch(2);" type=button value="New" runat="server" /> -->
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <div class="qsx-inline">
                                                            <asp:CheckBox ID="chkGST" TabIndex="14" onclick="fn_ChkGST()" runat="server" CssClass="lbl_chk"
                                                                Text="Is GST"></asp:CheckBox>
                                                            <asp:CheckBox ID="chkVat" TabIndex="8" onclick="fn_ChkVat();" runat="server" CssClass="lbl_chk"
                                                                Text="Is VAT"></asp:CheckBox>
                                                            <span class="qs-label">Tax</span>
                                                            <asp:UpdatePanel ID="pnlcbotax" runat="server" UpdateMode="conditional">
                                                                <ContentTemplate>
                                                                    <asp:DropDownList ID="cboTax" TabIndex="9" runat="server" Width="130" CssClass="txtbox"
                                                                        Onchange="fn_ChkVat();">
                                                                    </asp:DropDownList>
                                                                </ContentTemplate>
                                                            </asp:UpdatePanel>
                                                        </div>
                                                        <asp:HiddenField ID="hidtax" runat="server"></asp:HiddenField>
                                                        <asp:HiddenField ID="Hid_ChangeIndex" runat="server" Value="0" OnValueChanged="HidChangeIndex_ValueChanged">
                                                        </asp:HiddenField>
                                                        <asp:HiddenField ID="Hidvat_tax" runat="server"></asp:HiddenField>
                                                        <asp:HiddenField ID="Hid_against" runat="server"></asp:HiddenField>
                                                    </div>
                                                </div>
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">GST Scheme</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:DropDownList ID="cboGSTScheme" runat="server" CssClass="txtbox" onchange="fnGSTScheme()" Width="150" TabIndex="30">
                                                            <asp:ListItem Text="Select" Value="0" Selected="True"></asp:ListItem>
                                                            <asp:ListItem Text="Regular" Value="1"></asp:ListItem>
                                                            <asp:ListItem Text="Composition" Value="2"></asp:ListItem>
                                                            <asp:ListItem Text="UnRegistered" Value="3"></asp:ListItem>
                                                            <asp:ListItem Text="Overseas" Value="4"></asp:ListItem>
                                                            <asp:ListItem Text="SEZ" Value="5"></asp:ListItem>
                                                        </asp:DropDownList>
                                                    </div>
                                                </div>
                                            </div>
                                            <!--End Left-->
                                            <!--Right-->
                                            <div class="qsx-col">
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">Reference</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:TextBox ID="txtReference" TabIndex="4" runat="server" CssClass="txtbox" Width="280"
                                                            MaxLength="50"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">Stock Point</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:UpdatePanel ID="pnlstockpoint" runat="server" UpdateMode="conditional">
                                                            <ContentTemplate>
                                                                <asp:DropDownList ID="cboStockPoint" TabIndex="7" runat="server" CssClass="txtbox" Width="290" OnChange="fnStockPointChanged();">
                                                                </asp:DropDownList>
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                    </div>
                                                </div>
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">Against</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                                            <ContentTemplate>
                                                                <asp:DropDownList ID="cboAgainst" runat="server" CssClass="txtbox" TabIndex="10" Width="160">
                                                                    <asp:ListItem Value="2">Purchase Receipt</asp:ListItem>
                                                                    <asp:ListItem Value="1">Purchase Bill</asp:ListItem>
                                                                </asp:DropDownList>
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                    </div>
                                                </div>
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">Type</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:DropDownList id="cboType" tabindex="11" runat="server" cssclass="txtbox" Width="160">
                                                            <asp:ListItem Value="-1">Select</asp:ListItem>
                                                            <asp:ListItem Value="1">Cash</asp:ListItem>
                                                            <asp:ListItem Value="2">Credit</asp:ListItem>
                                                        </asp:DropDownList>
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
                        <!--end Top-->
                        <!--Middle1-->
                        <tr>
                            <td>
                                <table class="qsx-gridwrap" cellspacing="0" cellpadding="0" border="0">
                                    <tr>
                                        <td>
                                            <div class="qs-card qs-gap qsx-gridcard">
                                                <div class="qs-section-hd">
                                                    <div class="qs-section-hd__dot"></div>
                                                    Purchase Return Item Details</div>
                                                <div class="qs-card__body" id="qsxLineBody" style="padding: 10px 12px; overflow-x: auto; max-width: 100%;">
                                                    <usrctrl:GRID ID="THIRDLEVEL" runat="server"></usrctrl:GRID>
                                                </div>
                                            </div>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <!--end middle1-->
                        <!--middle-->
                        <tr>
                            <td>
                                <div class="qsx-totals-grid">
                                    <!--Tax Summary-->
                                    <div class="qs-card qsx-subcard">
                                        <div class="qs-section-hd">
                                            <div class="qs-section-hd__dot"></div>
                                            Tax Summary</div>
                                        <div class="qs-card__body" style="padding: 8px; overflow-x: auto;">
                                            <asp:UpdatePanel ID="pnltax" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <asp:GridView ID="gvTax" runat="server" AutoGenerateColumns="False">
                                                        <Columns>
                                                            <asp:BoundField DataField="Taxtype" HeaderText="Tax Type">
                                                                <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="%" HeaderText="%">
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
                                                <Triggers>
                                                    <asp:AsyncPostBackTrigger ControlID="chkVat" EventName="CheckedChanged"></asp:AsyncPostBackTrigger>
                                                    <asp:AsyncPostBackTrigger ControlID="cboTax" EventName="SelectedIndexChanged"></asp:AsyncPostBackTrigger>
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
                                                    <uc3:UsrCtrlOtherCharges ID="FIFTHLEVEL" runat="server"></uc3:UsrCtrlOtherCharges>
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
                        <!--end middle-->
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
                                                        <asp:TextBox ID="txtRemarks" TabIndex="68" runat="server" CssClass="txtbox" Width="282"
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
                                        <asp:HiddenField ID="HidAllowedSoQty" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="HidSoPack" runat="Server"></asp:HiddenField>
                                        <asp:Panel ID="pnlSerialNo" runat="server" CssClass="serialno">
                                            <table class="bor_table" cellspacing="0" cellpadding="0" width="250" border="0" align="right">
                                                <tbody>
                                                    <tr>
                                                        <td class="head">
                                                            Serial No</td>
                                                    </tr>
                                                    <tr align="center">
                                                        <td height="20">
                                                            <asp:Panel ID="pnlShowAllItems" Style="display: none" runat="server">
                                                                <table cellspacing="0" cellpadding="0" width="150" border="0">
                                                                    <tr align="center">
                                                                        <asp:CheckBox ID="chkShowAllBatch" Text="Show All Batch Items" runat="server" CssClass="lbl_red">
                                                                        </asp:CheckBox>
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
                                                                    <asp:BoundField DataField="VoucherSerialID" HeaderText="SaleSerialID" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:BoundField DataField="VoucherDetailID" HeaderText="PRBDetailID" HeaderStyle-CssClass="hiddencol"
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
                                                                                runat="server" WebFunctionName="GetPurchaseSerialNoItems" WebServiceName="PurchaseReturnService"
                                                                                ItemSelectedJsFn="fnSerialNoselected();" TextOnChangeJSFn="fnSerialNochange();"
                                                                                DelayTime="250" ListHeight="170" MaxLength="50" UsrCtrlWidth="205"></usrctrl:SearchList>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="SerialNo" HeaderStyle-CssClass="hiddencol" ItemStyle-CssClass="hiddencol">
                                                                        <ItemTemplate>
                                                                            <asp:TextBox ID="txtSerialNo" runat="server" CssClass="txtbox" Width="205" MaxLength="50"></asp:TextBox>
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
                                                                   <asp:TemplateField HeaderText="HidQuantity" HeaderStyle-CssClass="hiddencol" ItemStyle-CssClass="hiddencol" ><ItemTemplate>
                                                                          <asp:TextBox ID="HidQuantity" runat="server" cssclass="txtbox" width="75" Maxlength="50" ></asp:TextBox>
                                                                             </ItemTemplate>
                                                                    </asp:TemplateField>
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
                                                        <td height="15">
                                                        </td>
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
                            <td align="center">
                                <asp:UpdatePanel ID="upnlSNOSummary" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:GridView ID="grdSNOSummary" runat="server" AutoGenerateColumns="False" BorderColor="Transparent">
                                            <RowStyle CssClass="grd_content"></RowStyle>
                                            <Columns>
                                                 <asp:BoundField DataField="PartNumber" HeaderText="Part Number">
                                                    <ItemStyle CssClass="pad_width"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="VoucherSerialID" HeaderText="SaleSerialID" HeaderStyle-CssClass="hiddencol">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="VoucherDetailID" HeaderText="PRBDetailID" HeaderStyle-CssClass="hiddencol">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="VoucherID" HeaderText="VoucherID" HeaderStyle-CssClass="hiddencol">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="VoucherLineID" HeaderText="VoucherLineID" HeaderStyle-CssClass="hiddencol">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="ItemID" HeaderText="ItemID" HeaderStyle-CssClass="hiddencol">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="SerialNo" HeaderText="SerialNo">
                                                    <ItemStyle CssClass="pad_width"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="Quantity" HeaderText="Quantity">
                                                    <ItemStyle CssClass="pad_width"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="EHSerialID" HeaderText="EHSerialID" HeaderStyle-CssClass="hiddencol">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="HSerialID" HeaderText="HSerialID" HeaderStyle-CssClass="hiddencol">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="AllowDeletion" HeaderText="AllowDeletion">
                                                    <ItemStyle CssClass="pad_width"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="ICURRENT_AMD" HeaderText="ICURRENT_AMD" HeaderStyle-CssClass="hiddencol">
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
                            <td height="20">
                            </td>
                        </tr>
                        <!--end bottom-->
                    </tbody>
                </table>
                    </div>
                </div>
                <%-- /qsx-page /qsxFitRoot --%>
            </contenttemplate>
        </asp:UpdatePanel>
        <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
        <usrctrl:SeraialNOGRID ID="IDSerialNoGrid" runat="server" />
    </div>
    <br />
</asp:Content>
