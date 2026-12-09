<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="TN_DC_PurReturn.aspx.vb" Inherits="Purchase_System_DC_PurReturn" Title="DC Purchase Return" %>

<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Purchase.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SeraialNOGRID" Src="~/Usr_Ctrl/IdeaSerialNo.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceholder1" runat="Server">

    <script language="javascript" src="../js/Grid_DCPurchaseReturn.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/UsrCtrl.js" type="text/javascript"></script>

 <script language="JavaScript" type="text/javascript">
      window.onunload = function () {
        postBackHiddenField(pageCtrlStr+'hidpageUnload');
      }
    </script>

    <!-- Redesign (matches TN_DC_Purchase.aspx). Global redesign CSS is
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

            .qtn-app .qsx-headcard .qsx-igrp > .btn,
            .qtn-app .qsx-headcard .qsx-igrp .btn,
            .qtn-app .qsx-headcard .qsx-igrp > div[id*="divdt"] {
                flex: 0 0 auto;
            }

        /* Left column widths are all fixed so the Supplier row and the V.NO / Date
           row end at exactly the same point:
             V.NO / Date row = 95 (V.NO) + 12 (gap) + 40 (Date label) + 8
                               + 150 (Date box) + 6 + 36 (calendar) = 347px
             Supplier row    = box (flex) + 6 + 36 (…)             = 347px */
        .qtn-app .qsx-headcard .qsx-igrp:has(input[id$="btnSearch"]) {
            max-width: 347px;
        }

        .qtn-app .qsx-headcard .qsx-sl {
            flex: 1 1 auto;
            width: auto;
        }

        .qtn-app .qsx-headcard .qsx-igrp input[id$="btnSearch"],
        .qtn-app .qsx-headcard .qsx-igrp button[id="btnreqdt"] {
            width: 36px;
            padding: 0;
        }

        .qtn-app .qsx-headcard .qsx-col:first-child .qsx-topgrid {
            grid-template-columns: auto minmax(0, 1fr);
            column-gap: 12px;
            max-width: calc(var(--qs-col-label) + 8px + 347px);
            border-bottom: none;
        }

        /* Reference box ends short of the column edge. */
        .qtn-app .qsx-headcard .qs-form-row__ctrl > input[id$="txtReference"] {
            width: 470px !important;
        }

        /* Date box (txtbox_disable has no height of its own) matches the 26px
           height of the V.NO / Supplier / Reference boxes. */
        .qtn-app .qsx-headcard input.txtbox_disable {
            height: 26px;
            padding: 0 8px;
            box-sizing: border-box;
        }

        /* Date box: same fixed width as on DC Purchase. */
        .qtn-app .qsx-headcard .qsx-igrp > input[id$="txtreqdt"] {
            flex: 0 0 150px;
            width: 150px !important;
        }
        /* Date label + box + calendar pushed to the right end of the row; the free
           space goes between V.NO and Date. */
        .qtn-app .qsx-headcard .qsx-col:first-child .qsx-topgrid > .qs-form-row + .qs-form-row {
            justify-self: end;
            grid-template-columns: 40px auto;
        }

            .qtn-app .qsx-headcard .qsx-col:first-child .qsx-topgrid > .qs-form-row + .qs-form-row .qsx-igrp {
                width: auto;
            }
        /* The divider under the V.NO / Date row sits on the Supplier row so it
           still spans the full column width. */
        .qtn-app .qsx-headcard .qsx-col:first-child .qsx-topgrid + .qs-form-row {
            border-top: 1px solid var(--qs-border-soft);
        }

        /* No image/PDF media column: two equal columns. */
        @media (min-width: 600px) {
            .qtn-app .qsx-headcard .qsx-head-grid {
                grid-template-columns: minmax(0, 1fr) minmax(0, 1fr);
            }
        }
        /* Supplier suggestion list (same fix as DC Purchase): cards clip their content
           (psi-redesign.css), which cut the list off at the bottom of Header Details.
           Let it hang out over the Line Items card below. z-index 40 because
           psi-redesign.css lifts the Line Items card to 30. Only Header Details is
           raised; Remarks must stay under Line Items so the item-search list isn't hidden. */
        .qtn-app .qsx-headcard { overflow: visible !important; }
        .qtn-app .qsx-headcard .qs-card__body { overflow: visible !important; }
        .qtn-app .qsx-headcard > .qs-section-hd { border-radius: var(--qs-r, 14px) var(--qs-r, 14px) 0 0; }
        .qtn-app .qsx-headcard.qsx-suppcard { position: relative; z-index: 40 !important; }
    </style>

    <br />
    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="../Webservice/DcPurReturnService.asmx"></asp:ServiceReference>
                <asp:ServiceReference Path="../Webservice/SearchList.asmx"></asp:ServiceReference>
                <asp:ServiceReference Path="../Webservice/TN_PurchaseReceipt_Service.asmx"></asp:ServiceReference>
            </Services>
            <Scripts>
                <asp:ScriptReference Path="~/js/DCPurchaseReturn.js?v=1"></asp:ScriptReference>
                <asp:ScriptReference Path="~/js/ideavalidation.js"></asp:ScriptReference>
            </Scripts>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <div id="qsxFitRoot">
                    <div class="qsx-page qtn-app">
                        <%-- Blue page-header card (matches DC Purchase). The action bar
                             (AMDVC) and Last V.No were moved up here from the old bottom
                             bar / top-left. --%>
                        <div class="qsx-header">
                            <div class="qsx-header__left">
                                <div class="qsx-header__icon">&#8617;</div>
                                <div>
                                    <div class="qs-title">DC Purchase Return</div>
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
                                <span class="qsx-lastno" title="Last DC Purchase Return number">Last:&nbsp;
                                    <asp:UpdatePanel ID="pnlDCPurRetNo" runat="server" UpdateMode="conditional" RenderMode="Inline">
                                        <ContentTemplate>
                                            <asp:Label ID="lblLastDCPurRetNO" runat="server" Text="12" CssClass="lbl_invoice"></asp:Label>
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
                                DC Purchase Return</td>
                        </tr>
                        <tr>
                            <td height="15">
                                <input id="hidyear" type="hidden" runat="server" />
                                <input id="hidid" type="hidden" runat="server" />
                                <input id="hidSid" type="hidden" runat="server" />
                                <input id="HidDatemode" type="hidden" runat="server" />
                                <asp:HiddenField ID="hidqtyoverridable" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidGridFormat" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidStockPoint" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hid_SessionClear" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidUomScale" runat="server"></asp:HiddenField>
                                <input id="hidDate" type="hidden" runat="server" />
                                <asp:HiddenField ID="hidGridFill" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidreateoverride" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidMultiUomController" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidSupplierselect" runat="server"></asp:HiddenField>
                                <%-- Shajudheen 17.Feb.2014 SNo Enhancements--%>
                                <asp:HiddenField ID="hidpageUnload" runat="Server"></asp:HiddenField>
                                <asp:HiddenField ID="hidSupplierID" runat="server"></asp:HiddenField>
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
                                <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>
                                <asp:UpdatePanel ID="pnlHidden" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:HiddenField ID="HidSerialFlag" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="HidSerialType" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="hid_RowEdit" runat="Server"></asp:HiddenField>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                                <%-- Shajudheen 17.Feb.2014 SNo Enhancements--%>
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
                                                            <asp:TextBox ID="txtVNO" TabIndex="1" runat="server" Enabled="False" Width="95" CssClass="txtbox_no"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="qs-form-row">
                                                        <div class="qs-form-row__label"><span class="qs-label">Date</span></div>
                                                        <div class="qs-form-row__ctrl">
                                                            <asp:UpdatePanel ID="UpdatePaneldate" runat="server" UpdateMode="Conditional">
                                                                <ContentTemplate>
                                                                    <div class="qsx-igrp">
                                                                        <asp:TextBox ID="txtreqdt" TabIndex="2" runat="server" CssClass="txtbox_disable"
                                                                            MaxLength="50" Enabled="false" BorderWidth="1px"></asp:TextBox>
                                                                        <div style="position: relative; display: inline-block;" id="divdt" runat="server">
                                                                            <button id="btnreqdt" class="btn" tabindex="3" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                                                                        </div>
                                                                    </div>
                                                                </ContentTemplate>
                                                            </asp:UpdatePanel>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">Supplier</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <div class="qsx-igrp">
                                                            <div class="qsx-sl">
                                                                <usrctrl:SearchList ID="usrctrlSupplier" TabIndex="5" runat="server" WebFunctionName="GetSuppData"
                                                                    WebServiceName="SearchList" ItemSelectedJsFn="fnSupplierselected();" DelayTime="250"
                                                                    ListHeight="170" UsrCtrlWidth="277" MaxLength="50"></usrctrl:SearchList>
                                                            </div>
                                                            <input id="btnSearch" class="btn" onclick="fnSupplierSearch(1);" type="button" value="..."
                                                                runat="server" />
                                                            <!-- <INPUT id="btnnew" class="btn" onclick="fnSupplierSearch(2);" type=button value="New" runat="server" /> -->
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                            <!--End Left-->
                                            <!--Right-->
                                            <div class="qsx-col">
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">Reference</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:TextBox ID="txtReference" TabIndex="4" runat="server" Width="277" CssClass="txtbox_big"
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
                                <table class="qsx-gridwrap" cellspacing="0" cellpadding="0" width="853" border="0">
                                    <tbody>
                                        <tr>
                                            <td>
                                                <div class="qs-card qs-gap">
                                                    <div class="qs-section-hd">
                                                        <div class="qs-section-hd__dot"></div>
                                                        Line Items</div>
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
                                        <asp:HiddenField ID="hid_RowStatus" runat="Server"></asp:HiddenField>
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
                                                                                runat="server" WebFunctionName="GetDCPurchaseSerialNoItems" WebServiceName="DcPurReturnService"
                                                                                ItemSelectedJsFn="fnSerialNoselected();" TextOnChangeJSFn="fnSerialNochange();"
                                                                                DelayTime="250" ListHeight="170" MaxLength="50" UsrCtrlWidth="220"></usrctrl:SearchList>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="SerialNo" HeaderStyle-CssClass="hiddencol" ItemStyle-CssClass="hiddencol">
                                                                        <ItemTemplate>
                                                                            <asp:TextBox ID="txtSerialNo" runat="server" CssClass="txtbox" Width="220" MaxLength="50"></asp:TextBox>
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
                                                                     <asp:BoundField DataField="PartNumber" HeaderText="Part Number" HeaderStyle-CssClass="hiddencol"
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
                        <%--<tr><td height="20"></td></tr>--%>
                        <tr>
                            <td align="center" >
                                <asp:UpdatePanel ID="upnlSNOSummary" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:GridView ID="grdSNOSummary" runat="server" AutoGenerateColumns="False">
                                            <RowStyle CssClass="grd_content"></RowStyle>
                                            <Columns>
                                             <asp:BoundField DataField="PartNumber" HeaderText="Part Number" >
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
                                                <asp:BoundField  DataField="ItemID" HeaderText="ItemID" HeaderStyle-CssClass="hiddencol">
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
        <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
        <usrctrl:SeraialNOGRID ID="IDSerialNoGrid" runat="server" />
    </div>
    <br />
</asp:Content>
