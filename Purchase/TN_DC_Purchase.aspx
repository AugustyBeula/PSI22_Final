<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" EnableSessionState="true"
    AutoEventWireup="false" CodeFile="TN_DC_Purchase.aspx.vb" Inherits="Purchase_System_DC_Purchase"
    Title="DC Purchase" %>

<%@ Register Src="../Usr_Ctrl/FocusColoring.ascx" TagName="FocusColoring" TagPrefix="uc1" %>
<%@ Register Src="../Usr_Ctrl/IdeaGrid_Purchase.ascx" TagName="Usr_Ctrl_IdeaGrid_Purchase"
    TagPrefix="uc2" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SeraialNOGRID" Src="~/Usr_Ctrl/IdeaSerialNo.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='javascript' src="../js/ideavalidation.js"></script>

    <script language='javascript' src="../js/calendar.js"></script>

    <script language='javascript' src="../js/calendar-en.js"></script>

    <script language='javascript' src="../js/calendar-setup.js"></script>

    <script language='javascript' src="../js/UsrCtrl.js"></script>

    <script language='javascript' src="../js/DCPurchase.js?v=1.5"></script>

    <script language='javascript' src="../js/Grid_DCPurchase.js?v=2.2"></script>

 <script language="JavaScript" type="text/javascript">
      window.onunload = function () {
        postBackHiddenField(PagectrlBasestr+'hidpageUnload');
      }
    </script>

    <!-- Redesign (matches TN_Purchase_Receipt.aspx). Global redesign CSS is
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
        /* The Line Items grid scrolls inside its own card. */
        .qtn-app table.qsx-gridwrap {
            table-layout: fixed;
            width: 100% !important;
        }

        #qsxLineBody {
            overflow-x: auto;
            overflow-y: hidden;
            max-width: 100%;
            width: 100%;
        }
        /* Line Items grid (with its title and Add / Clear buttons) centred in its
           card. */
        .qtn-app #qsxLineBody [id$="THIRDLEVEL_UpdatePanelSecond"] > table {
            margin-left: auto;
            margin-right: auto;
        }

        /* Flat solid grid headers. */
        .qtn-app .grd_head, .qtn-app td.grd_head, .qtn-app th.grd_head {
            background: #2563eb !important;
            background-image: none !important;
        }

        /* Serial No / Available-New-Part-Number popups -> modal cards */
        .qtn-app .serialno, .qtn-app .ANewPartNo {
            position: fixed !important;
            left: 50% !important;
            top: 50% !important;
            right: auto !important;
            bottom: auto !important;
            transform: translate(-50%, -50%);
            z-index: 10000 !important;
            max-width: 94vw;
        }

            .qtn-app .serialno::before, .qtn-app .ANewPartNo::before {
                content: "";
                position: fixed;
                inset: 0;
                background: rgba(15, 23, 42, .45);
                z-index: -1;
            }

            /* Long serial lists: keep the popup inside the window and scroll it.
               The code-behind shows it with display:table-cell, which ignores
               max-height, so turn that into block while it's showing. */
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

            .qtn-app .serialno > table.bor_table, .qtn-app .ANewPartNo > table.bor_table {
                background: #ffffff !important;
                border: none !important;
                border-radius: 14px !important;
                box-shadow: 0 24px 60px rgba(2, 20, 60, .35) !important;
            }

            .qtn-app .serialno td.head, .qtn-app .ANewPartNo td.head {
                background: linear-gradient(135deg, #2563eb 0%, #3b82f6 100%) !important;
                color: #fff !important;
                font-weight: 600;
                font-size: 15px;
                padding: 13px 20px !important;
                border: none !important;
                border-radius: 14px 14px 0 0;
            }

        /* Supplier suggestion list: cards clip their content (psi-redesign.css), which
           cut the list off at the bottom of Header Details. Let it hang out over the
           Line Items card below. */
        /* z-index 40: psi-redesign.css lifts the Line Items card to 30, so 20 still lost. */
        .qtn-app .qsx-headcard { overflow: visible !important; }
        .qtn-app .qsx-headcard.qsx-suppcard { position: relative; z-index: 40 !important; }
        .qtn-app .qsx-headcard .qs-card__body { overflow: visible !important; }
        .qtn-app .qsx-headcard > .qs-section-hd { border-radius: var(--qs-r, 14px) var(--qs-r, 14px) 0 0; }

        /* Reference field fills its column. */
        .qtn-app .qsx-headcard .qs-form-row__ctrl > input.txtbox_big {
            width: 100% !important;
            box-sizing: border-box;
        }

        /* Overflow guard at higher browser zoom. */
        .qtn-app .qsx-headcard .qsx-col,
        .qtn-app .qsx-headcard .qs-form-row__ctrl,
        .qtn-app .qsx-headcard .qsx-igrp,
        .qtn-app .qsx-headcard .qsx-sl {
            min-width: 0;
        }

            .qtn-app .qsx-headcard .qs-form-row__ctrl select,
            .qtn-app .qsx-headcard .qs-form-row__ctrl input,
            .qtn-app .qsx-headcard .qs-form-row__ctrl textarea {
                max-width: 100%;
                box-sizing: border-box;
            }
        /* Keep Date / Supplier input-groups on one line. */
        .qtn-app .qsx-headcard .qsx-igrp {
            flex-wrap: nowrap;
        }

            .qtn-app .qsx-headcard .qsx-igrp > input.txtbox_disable {
                flex: 1 1 auto;
                min-width: 0;
            }

            .qtn-app .qsx-headcard .qsx-igrp > .btn,
            .qtn-app .qsx-headcard .qsx-igrp .btn,
            .qtn-app .qsx-headcard .qsx-igrp > div[id*="divdt"],
            .qtn-app .qsx-headcard .qsx-igrp > div[id*="divsupdt"] {
                flex: 0 0 auto;
            }

        /* Supplier group is a fixed 450px; the search box stretches to fill
           whatever the … / New buttons leave. New voucher: 350 (box) + 6 + 36 (…)
           + 6 + 52 (New) = 450px. Loaded voucher (buttons hidden by the server):
           the box takes the full 450px, like Purchase Order. */
        .qtn-app .qsx-headcard .qsx-igrp:has(input[id$="btnSearch"]) {
            max-width: 450px;
        }

        .qtn-app .qsx-headcard .qsx-sl {
            flex: 1 1 auto;
            width: auto;
        }

        /* Fixed-width … / New buttons (see the 450px sum above). */
        .qtn-app .qsx-headcard .qsx-igrp input[id$="btnSearch"] {
            width: 36px;
            padding: 0;
        }

        .qtn-app .qsx-headcard .qsx-igrp input[id$="btnnew"] {
            width: 52px;
            padding: 0;
        }

        /* V.NO / Date row (left column): V.NO takes only its natural width and the
           Date label follows right after it. The row is capped so the Date
           calendar button ends exactly where the Supplier "New" button ends. */
        .qtn-app .qsx-headcard .qsx-col:first-child .qsx-topgrid {
            grid-template-columns: auto minmax(0, 1fr);
            max-width: calc(var(--qs-col-label) + 8px + 450px);
            border-bottom: none;
        }
        /* Both Date boxes (V.NO Date and Supp Ref Date) share one fixed width. */
        .qtn-app .qsx-headcard .qsx-igrp > input[id$="txtDate"],
        .qtn-app .qsx-headcard .qsx-igrp > input[id$="txtSuppDate"] {
            flex: 0 0 150px;
            width: 150px !important;
        }
        /* V.NO Date: label + box + calendar pushed to the right end of the row
           (ends with the Supplier "New" button); the free space goes between
           V.NO and Date. */
        .qtn-app .qsx-headcard .qsx-col:first-child .qsx-topgrid > .qs-form-row + .qs-form-row {
            justify-self: end;
            grid-template-columns: auto auto;
        }

            .qtn-app .qsx-headcard .qsx-col:first-child .qsx-topgrid > .qs-form-row + .qs-form-row .qsx-igrp {
                width: auto;
            }
        /* Supp Ref Date: keep its calendar button flush with the column's right edge. */
        .qtn-app .qsx-headcard .qsx-igrp:has(> input[id$="txtSuppDate"]) {
            justify-content: flex-end;
        }
        /* The divider under the V.NO / Date row now sits on the Supplier row so it
           still spans the full column width. */
        .qtn-app .qsx-headcard .qsx-col:first-child .qsx-topgrid + .qs-form-row {
            border-top: 1px solid var(--qs-border-soft);
        }

            .qtn-app .qsx-headcard .qsx-col:first-child .qsx-topgrid > .qs-form-row + .qs-form-row {
                grid-template-columns: auto minmax(0, 1fr);
            }

        /* Date boxes (txtbox_disable has no height of its own) match the 26px
           height of the other textboxes. */
        .qtn-app .qsx-headcard input.txtbox_disable {
            height: 26px;
            padding: 0 8px;
            box-sizing: border-box;
        }

        /* Row alignment across the two columns: every header row has the same
           height and the same 1px divider, so V.NO|Reference, Supplier|Supp Ref No
           and Stock Point|Against sit on the same lines. */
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

        /* Right column: Reference box and the Supp Ref No / Date row both end at
           the same point, 510px after the label column (Date pulled inward). */
        .qtn-app .qsx-headcard .qsx-col:last-child .qs-form-row__ctrl > input[id$="txtReference"] {
            max-width: 510px;
        }

        .qtn-app .qsx-headcard .qsx-col:last-child .qsx-topgrid {
            max-width: calc(var(--qs-col-label) + 8px + 510px);
            border-bottom: none;
        }
        /* Divider under Supp Ref No / Date moved to the Against row so it still
           spans the full column width. */
        .qtn-app .qsx-headcard .qsx-col:last-child .qsx-topgrid + .qs-form-row {
            border-top: 1px solid var(--qs-border-soft);
        }
        /* Supp Ref Date: label hugs the box, group sits at the right end of the
           (capped) row — same as the V.NO Date on the left. */
        .qtn-app .qsx-headcard .qsx-col:last-child .qsx-topgrid > .qs-form-row + .qs-form-row {
            justify-self: end;
            grid-template-columns: auto auto;
        }

            .qtn-app .qsx-headcard .qsx-col:last-child .qsx-topgrid > .qs-form-row + .qs-form-row .qsx-igrp {
                width: auto;
            }

        /* DC Purchase has no image/PDF media column: two equal columns. */
        @media (min-width: 600px) {
            .qtn-app .qsx-headcard .qsx-head-grid {
                grid-template-columns: minmax(0, 1fr) minmax(0, 1fr);
            }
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
                <asp:ServiceReference Path="../WebService/DCPurchaseService.asmx" />
                <asp:ServiceReference Path="../WebService/SearchList.asmx" />
            </Services>
            <Scripts>
                <asp:ScriptReference Path="~/js/Grid_DCPurchase.js" />
            </Scripts>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <div id="qsxFitRoot">
                    <div class="qsx-page qtn-app">
                        <%-- Blue page-header card (matches Purchase Receipt). The action bar
                             (AMDVC + Barcode) and Last V.No were moved up here from the old
                             bottom bar / top-left. --%>
                        <div class="qsx-header">
                            <div class="qsx-header__left">
                                <div class="qsx-header__icon">&#128666;</div>
                                <div>
                                    <div class="qs-title">DC Purchase</div>
                                    <div class="qs-subtitle">Purchase / Transaction Entry</div>
                                </div>
                            </div>
                            <div class="qsx-header__right">
                                <asp:Panel ID="pnlAMDVC" runat="server">
                                    <div class="qsx-header__actions">
                                        <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server" UpdateMode="conditional">
                                            <ContentTemplate>
                                                <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                                <asp:Button ID="btnBarcode" Text="Barcode" CssClass="btn" OnClientClick="return btnBarcode_Click();"
                                                    runat="server" />
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                </asp:Panel>
                                <span class="qsx-lastno" title="Last DC Purchase number">Last:&nbsp;
                                    <asp:UpdatePanel ID="pnlLastVoucherNo" runat="server" ChildrenAsTriggers="False"
                                        UpdateMode="Conditional" RenderMode="Inline">
                                        <ContentTemplate>
                                            <asp:Label ID="lblLastVoucherNo" runat="server" CssClass="lbl_invoice" Text="12"></asp:Label>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </span>
                            </div>
                        </div>
                <table class="bor_table" cellspacing="0" cellpadding="0" width="853" align="center"
                    border="0">
                    <tbody>
                        <tr style="display: none;">
                            <td class="head">
                                DC Purchase</td>
                        </tr>
                        <tr>
                            <td height="20">
                <asp:HiddenField ID="hidDateStatus" runat="Server" Value=""></asp:HiddenField>
                <asp:HiddenField ID="hidIsSuperVisor" runat="Server" Value=""></asp:HiddenField>
                <asp:HiddenField ID="hidpageUnload" runat="Server"></asp:HiddenField>
                <asp:HiddenField ID="HidSerialNo" runat="Server"></asp:HiddenField>
                                <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>
                <asp:UpdatePanel ID="pnlSerialHidden" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <input id="hidOtherDelete" type="hidden" runat="server" />
                        <asp:HiddenField ID="HidSerialType" runat="Server"></asp:HiddenField>
                        <asp:HiddenField ID="HidPackCount" runat="Server"></asp:HiddenField>
                        <asp:HiddenField ID="HidSerialFlag" runat="Server"></asp:HiddenField>
                        <asp:HiddenField ID="HidPOPack" runat="Server"></asp:HiddenField>
                        <asp:HiddenField ID="HidPOQty" runat="Server"></asp:HiddenField>
                        <asp:HiddenField ID="HidItemID" runat="Server"></asp:HiddenField>
                        <asp:HiddenField ID="HidPODetailID" runat="Server"></asp:HiddenField>
                        <asp:HiddenField ID="HidSNoSessionAdd" runat="Server"></asp:HiddenField>
                        <asp:HiddenField ID="HidSNoSessionClear" runat="Server"></asp:HiddenField>
                        <asp:HiddenField Id="HidPartNumber" runat="server"></asp:HiddenField>
                    </ContentTemplate>
                </asp:UpdatePanel>

                                <asp:UpdatePanel ID="pnlHidden" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:HiddenField ID="hidStockPoint" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidDate" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidPODate" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hiddc" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidpyear" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidqtyoverridable" runat="server" Value="0"></asp:HiddenField>
                                        <asp:HiddenField ID="hidbranch" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidAChange" runat="server" OnValueChanged="hidAChange_ValueChanged">
                                        </asp:HiddenField>
                                        <asp:HiddenField ID="hidGridFill" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="HidPopUp" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidreateoverride" runat="server" Value="0"></asp:HiddenField>
                                        <asp:HiddenField ID="hidMaxUomScale" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidGridFormat" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidSupplierSelect" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidSupplierID" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidSupplierName" runat="server"></asp:HiddenField>
                                        <asp:HiddenField ID="supplierselected" runat="server" OnValueChanged="supplierselected_ValueChanged">
                                        </asp:HiddenField>
                                        <asp:HiddenField ID="formreset" runat="server" OnValueChanged="formreset_ValueChanged">
                                        </asp:HiddenField>
                                        <asp:HiddenField ID="hidMultiUomController" runat="server"></asp:HiddenField>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                                <uc1:FocusColoring ID="FocusColoring1" runat="server"></uc1:FocusColoring>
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
                                                            <asp:TextBox ID="txtVNO" TabIndex="1" runat="server" Width="95" ReadOnly="True" MaxLength="8"
                                                                CssClass="txtbox_no"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="qs-form-row">
                                                        <div class="qs-form-row__label"><span class="qs-label">Date</span></div>
                                                        <div class="qs-form-row__ctrl">
                                                            <div class="qsx-igrp">
                                                                <asp:TextBox ID="txtDate" TabIndex="2" runat="server" CssClass="txtbox_disable" Enabled="False"></asp:TextBox>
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
                                                                        <usrctrl:SearchList ID="usrctrlSupplier" TabIndex="4" runat="server" MaxLength="50"
                                                                            UsrCtrlListWidth="278" WebFunctionName="GetSuppData" WebServiceName="SearchList"
                                                                            ItemSelectedJsFn="fnSupplierselected();" ValidateJsFn="fnSupplierValidate();"
                                                                            DelayTime="250" ListHeight="170" UsrCtrlWidth="276"></usrctrl:SearchList>
                                                                    </div>
                                                                    <input id="btnSearch" class="btn" onclick="fnSupplierSearch(1);" type="button" value="..."
                                                                        runat="server" />
                                                                    <input id="btnnew" class="btn" onclick="fnSupplierSearch(2);" type="button" value="New"
                                                                        runat="server" />
                                                                </div>
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                    </div>
                                                </div>
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">Stock Point</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:UpdatePanel ID="pnlstp" runat="server" ChildrenAsTriggers="False" UpdateMode="Conditional"
                                                            RenderMode="Inline">
                                                            <ContentTemplate>
                                                                <asp:DropDownList ID="ddstockpoint" TabIndex="10" runat="server" CssClass="txtbox" Width="290">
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
                                                        <asp:TextBox ID="txtReference" TabIndex="6" runat="server" Width="286" MaxLength="50"
                                                            CssClass="txtbox_big"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="qsx-topgrid">
                                                    <div class="qs-form-row">
                                                        <div class="qs-form-row__label"><span class="qs-label">Supp Ref No</span></div>
                                                        <div class="qs-form-row__ctrl">
                                                            <asp:TextBox ID="txtSuppRefNo" TabIndex="7" runat="server" Width="120" MaxLength="50"
                                                                CssClass="txtbox_bold"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="qs-form-row">
                                                        <div class="qs-form-row__label"><span class="qs-label">Date</span></div>
                                                        <div class="qs-form-row__ctrl">
                                                            <div class="qsx-igrp">
                                                                <asp:TextBox ID="txtSuppDate" TabIndex="8" runat="server" CssClass="txtbox_disable"
                                                                    Enabled="False"></asp:TextBox>
                                                                <div style="position: relative; display: inline-block;" id="divsupdt">
                                                                    <button id="btnsupdate" class="btn" tabindex="9" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">Against</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:UpdatePanel ID="pnlagainst" runat="server" ChildrenAsTriggers="False" UpdateMode="Conditional"
                                                            RenderMode="Inline">
                                                            <ContentTemplate>
                                                                <asp:DropDownList ID="cboAgainst" runat="server" CssClass="txtbox" Width="125" TabIndex="11">
                                                                    <asp:ListItem Value="1">Direct</asp:ListItem>
                                                                    <asp:ListItem Value="2">Purchase Order</asp:ListItem>
                                                                </asp:DropDownList>
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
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
                        <!--End top-->
                        <!--Middle-->
                        <tr>
                            <td>
                                <table class="qsx-gridwrap" cellspacing="0" cellpadding="0" width="853" border="0">
                                    <tbody>
                                        <tr>
                                            <td>
                                                <div class="qs-card qs-gap">
                                                    <div class="qs-section-hd">
                                                        <div class="qs-section-hd__dot"></div>
                                                        Line Items</div>
                                                    <div class="qs-card__body" id="qsxLineBody" style="padding: 8px; overflow-x: auto; max-width: 100%;">
                                                        <uc2:Usr_Ctrl_IdeaGrid_Purchase ID="THIRDLEVEL" runat="server"></uc2:Usr_Ctrl_IdeaGrid_Purchase>
                                                    </div>
                                                </div>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                        <!--End middle-->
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
                                                        <asp:TextBox ID="txtRemarks" TabIndex="46" runat="server" Width="277" CssClass="txtbox"
                                                            Height="40" TextMode="MultiLine"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="qsx-col">
                                                <div class="lbl_chk">
                                                    <div style="display: none" id="compcan">
                                                        <asp:CheckBox ID="chkCompleted" runat="server"></asp:CheckBox>Completed&nbsp;
                                                        <asp:CheckBox ID="chkCancel" runat="server"></asp:CheckBox>Cancel</div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:UpdatePanel ID="upnlSerialNo" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:HiddenField ID="HidAllowedPOQty" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="hid_RowEdit" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="hid_RowStatus" runat="Server"></asp:HiddenField>
                                        <asp:Panel ID="pnlSerialNo" runat="server" CssClass="serialno">
                                            <table class="bor_table" cellspacing="0" cellpadding="0" width="245" border="0">
                                                <tbody>
                                                    <tr>
                                                        <td class="head">
                                                            Serial No</td>
                                                    </tr>
                                                    <tr>
                                                        <td height="20">
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:GridView ID="grdSerialNo" runat="server" AutoGenerateColumns="False">
                                                                <RowStyle CssClass="grd_content"></RowStyle>
                                                                <Columns>
                                                                    <asp:BoundField DataField="VoucherSerialID" HeaderText="DCPurchaseSerialID" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:BoundField DataField="VoucherDetailID" HeaderText="PurchaseOrderDetailID" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:BoundField DataField="VoucherID" HeaderText="VoucherID" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:BoundField DataField="VoucherLineID" HeaderText="VoucherLineID" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:BoundField DataField="ItemID" HeaderText="ItemID" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:TemplateField HeaderText="SerialNo">
                                                                        <ItemTemplate>
                                                                            <asp:TextBox ID="txtSerialNo" runat="server" CssClass="txtbox" Width="220" TabIndex="0"
                                                                                MaxLength="50"></asp:TextBox>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Quantity">
                                                                        <ItemTemplate>
                                                                            <asp:TextBox ID="txtQuantity" runat="server" CssClass="txtbox" Width="75" onkeypress="return PrecessKeyDecimal(this,event)"
                                                                                TabIndex="0" MaxLength="9"></asp:TextBox>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:BoundField DataField="HSerialID" HeaderText="HSerialID" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:BoundField DataField="AllowDeletion" HeaderText="AllowDeletion" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                    <asp:BoundField DataField="ICURRENT_AMD" HeaderText="ICURRENT_AMD" HeaderStyle-CssClass="hiddencol"
                                                                        ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                     <asp:BoundField DataField="PartNumber" HeaderText="Part Number" HeaderStyle-CssClass="hiddencol"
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
                                                        <td height="15">
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <table cellspacing="0" cellpadding="0" width="85" align="center" border="0">
                                                                <tbody>
                                                                    <tr>
                                                                        <td>
                                                                            <asp:Button ID="btnSave" runat="server" align="right" Width="45" CssClass="btn" Text="Add"
                                                                                OnClientClick="fnSnoAdd();"></asp:Button>
                                                                        </td>
                                                                        <td>
                                                                            <input id="btnClear" class="btn" onclick="fnSnoAddClear();" type="button" value="Clear"
                                                                                runat="server" width="55" /></td>
                                                                    </tr>
                                                                </tbody>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td align="center">
                                                            <asp:Label ID="lblQtyErrMsg" class="error_msg" runat="server"></asp:Label></td>
                                                    </tr>
                                                    <tr>
                                                        <td height="10">
                                                        </td>
                                                    </tr>
                                                </tbody>
                                            </table>
                                        </asp:Panel>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td height="20">
                            </td>
                        </tr>
                        <tr>
                            <td align="center" >
                                <asp:UpdatePanel ID="upnlSNOSummary" runat="server" Visible="true" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:GridView ID="grdSNOSummary" AutoGenerateColumns="False" runat="server">
                                            <RowStyle CssClass="grd_content"></RowStyle>
                                            <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                            <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                            <Columns>
                                               <asp:BoundField DataField="PartNumber" HeaderText="Part Number">
                                                    <ItemStyle CssClass="pad_width"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="VoucherSerialID" HeaderText="DCPurchaseSerialID" HeaderStyle-CssClass="hiddencol">
                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:BoundField DataField="VoucherDetailID" HeaderText="PurchaseOrderDetailID" HeaderStyle-CssClass="hiddencol">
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
                                        </asp:GridView>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <!--Part Number Panel-->
<tr>
<td>
<asp:UpdatePanel id="upnlPartNumber" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
<ContentTemplate>
<asp:Panel id="pnlPartNumber" runat="server" CssClass="ANewPartNo">
<table border="0" cellpadding="0" cellspacing="0" width="410" class="bor_table">
<tr>
<td class="head">Available New Part Number</td>
</tr>
<tr>
<td height="20">
<asp:HiddenField id="hidNewItemID" Runat="Server"></asp:HiddenField>
<asp:HiddenField id="hidNewPartNumber" Runat="Server"></asp:HiddenField>
<asp:HiddenField id="hidOLDItemID" Runat="Server"></asp:HiddenField>
<asp:HiddenField id="hidOLDPartNumber" Runat="Server"></asp:HiddenField>
<asp:HiddenField id="hidStockFlag" Runat="Server" value="1"></asp:HiddenField>
</td>
</tr>
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="400">
<tr>
<td width="395" align="center"><asp:Label ID="lblItems" runat="server" CssClass="error_msg"></asp:Label> </td>
</tr>
<tr>
<td height="20">
 <asp:UpdateProgress id="udpMsg" runat="server">
        <ProgressTemplate>
            <span class="error_msg">Inprogress...</span><IMG src="../images/Progress.gif" />&nbsp;
        </ProgressTemplate>
</asp:UpdateProgress>
</td>
</tr>
<tr>
<td width="395" align="center"><asp:Label ID="lblItemStock" runat="server" CssClass="msg_Green"></asp:Label> </td>
</tr>

<tr>
<td height="20"></td>
</tr>
<tr>
<td align="center">
<table border="0" cellpadding="0" cellspacing="0" width="170">
<tr>
<td><INPUT id="btnOk" class="btn" onclick="fnPartnoSelect(1);" type="button" value="OK" runat="Server" style="width:80px;" tabindex="32"/></td>
<td><INPUT id="btnCancel" class="btn" onclick="fnPartnoSelect(0);" type="button" value="Cancel" runat="Server" style="width:80px;" tabindex="33"/></td>
</tr>
</table>
</td>
</tr>
</table>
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
<!--Part Number Panel-->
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
        <usrctrl:SeraialNOGRID ID="IDSerialNoGrid" runat="server" />
    </div>
   <br />
</asp:Content>
