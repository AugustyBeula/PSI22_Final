<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="TN_Machine_Delivery.aspx.vb" Inherits="Service_TN_Machine_Delivery" Title="Machine Delivery" %>

<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Service.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' src="../js/ideavalidation.js"></script>
    <script language='javascript' src="../js/calendar.js"></script>
    <script language='javascript' src="../js/calendar-en.js"></script>
    <script language='javascript' src="../js/calendar-setup.js"></script>
    <script language='javascript' src="../js/MachineDelivery.js?v=1.2"></script>
    <script language='javascript' src="../js/UsrCtrl.js"></script>

    <!-- Redesign: same look as Service/TN_Spares_Return.aspx (blue header with the action
         bar + Last no., Header Details / Machine Delivery Details / Other Details cards).
         Original markup: TN_Machine_Delivery.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <style type="text/css">
        /* Same 1100px centred width as the other Service forms. */
        #qsxFitRoot > .qsx-page.qtn-app { max-width: 1100px !important; margin-left: auto !important; margin-right: auto !important; }

        .qtn-app table.bor_table[width="853"] {
            table-layout: fixed; width: 100% !important;
            background: transparent !important; border: none !important;
            box-shadow: none !important;
            -webkit-backdrop-filter: none !important; backdrop-filter: none !important;
        }
        .qtn-app table.qsx-gridwrap { table-layout: fixed; width: 100% !important; }
        #qsxLineBody { overflow-x: auto; overflow-y: hidden; max-width: 100%; width: 100%; }
        .qtn-app #qsxLineBody { display: flex !important; flex-direction: column; align-items: center; }
        .qtn-app #qsxLineBody > * { max-width: 100%; }
        .qtn-app .grd_head, .qtn-app td.grd_head, .qtn-app th.grd_head {
            background: #2563eb !important; background-image: none !important;
        }

        /* Customer suggestion list hangs out over the Line Items card
           (psi-redesign.css lifts that card to z-index 30). */
        .qtn-app .qsx-headcard { overflow: visible !important; }
        .qtn-app .qsx-headcard.qsx-suppcard { position: relative; z-index: 40 !important; }
        .qtn-app .qsx-headcard .qs-card__body { overflow: visible !important; }
        .qtn-app .qsx-headcard > .qs-section-hd { border-radius: var(--qs-r, 14px) var(--qs-r, 14px) 0 0; }

        /* Overflow guard at higher browser zoom. */
        .qtn-app .qsx-headcard .qsx-col,
        .qtn-app .qsx-headcard .qs-form-row__ctrl,
        .qtn-app .qsx-headcard .qsx-igrp,
        .qtn-app .qsx-headcard .qsx-sl { min-width: 0; }
        .qtn-app .qsx-headcard .qs-form-row__ctrl select,
        .qtn-app .qsx-headcard .qs-form-row__ctrl input,
        .qtn-app .qsx-headcard .qs-form-row__ctrl textarea { max-width: 100%; box-sizing: border-box; }
        .qtn-app .qsx-headcard .qsx-igrp { flex-wrap: nowrap; }
        .qtn-app .qsx-headcard .qsx-igrp > .btn,
        .qtn-app .qsx-headcard .qsx-igrp .btn,
        .qtn-app .qsx-headcard .qsx-igrp > div[id*="divdt"] { flex: 0 0 auto; }
        .qtn-app .qsx-headcard .qsx-sl { flex: 1 1 auto; width: auto; max-width: 340px; }
        .qtn-app .qsx-headcard .qsx-igrp:has(input[id$="btnSearch"]) .qsx-sl,
        .qtn-app .qsx-headcard .qsx-igrp:has(input[id$="btnSearch"]) .qsx-sl *,
        .qtn-app .qsx-headcard [id*="usrctrlCustomer"] { font-weight: 700 !important; }

        @media (min-width: 600px) {
            .qtn-app .qsx-headcard .qsx-head-grid { grid-template-columns: minmax(0, 1fr) minmax(0, 1fr); }
        }

        /* Outpass No / Date row ends where the Customer box ends. */
        .qtn-app .qsx-headcard .qsx-col:first-child .qsx-topgrid {
            grid-template-columns: auto minmax(0, 1fr);
            max-width: calc(var(--qs-col-label) + 8px + 380px);
            border-bottom: none;
        }
        .qtn-app .qsx-headcard .qsx-topgrid > .qs-form-row + .qs-form-row { justify-self: end; grid-template-columns: auto auto; }
        .qtn-app .qsx-headcard .qsx-topgrid > .qs-form-row + .qs-form-row .qsx-igrp { width: auto; }
        .qtn-app .qsx-headcard .qsx-col:first-child .qsx-topgrid + .qs-form-row { border-top: 1px solid var(--qs-border-soft); }
        .qtn-app .qsx-headcard input[id$="txtOupassNo"] { width: 90px !important; }
        /* Date box: 150px, 26px high like the other textboxes. */
        .qtn-app .qsx-headcard input.txtbox_disable { height: 26px; padding: 0 8px; box-sizing: border-box; }
        .qtn-app .qsx-headcard .qsx-igrp > input[id$="txtreqdt"] { flex: 0 0 150px; width: 150px !important; }

        /* Right column boxes. */
        .qtn-app .qsx-headcard .qs-form-row__ctrl > input[id$="txtReference"] { width: 100% !important; max-width: 400px; }
        .qtn-app .qsx-headcard select[id$="cboDelvType"] { width: 220px !important; }

        /* Rows in both columns line up. */
        .qtn-app .qsx-headcard .qsx-head-grid .qs-form-row:not(.qs-form-row--top) { min-height: 42px; align-items: center; }
        .qtn-app .qsx-headcard .qsx-head-grid .qsx-topgrid { padding-bottom: 0; margin-bottom: 0; }

        /* Entry row: when a saved row is opened for editing the Job No box is
           disabled - keep it readable (light box, dark text) instead of grey on blue. */
        .qtn-app #qsxLineBody input[type="text"]:disabled,
        .qtn-app #qsxLineBody input[type="text"][disabled],
        .qtn-app #qsxLineBody input[type="text"][readonly] {
            background: #e8f0fb !important; color: #1d3b5a !important;
            -webkit-text-fill-color: #1d3b5a !important; opacity: 1 !important;
            font-weight: 700 !important; border: 1px solid #c7d6ea !important;
        }

        /* Job No box + ".." button in the grid entry row: same line, same height. */
        .qtn-app #qsxLineBody .grd_head table td { vertical-align: middle !important; padding-top: 0 !important; padding-bottom: 0 !important; }
        .qtn-app #qsxLineBody .grd_head input[type="text"],
        .qtn-app #qsxLineBody .grd_head input.btn,
        .qtn-app #qsxLineBody .grd_head input[type="button"],
        .qtn-app #qsxLineBody .grd_head input[type="submit"]:not(.btnusrctrl) {
            vertical-align: middle !important; margin-top: 0 !important; margin-bottom: 0 !important;
        }

        /* Other Details */
        .qtn-app .qsx-othercard input[id$="txtVehicleNo"] { width: 220px !important; }
        .qtn-app .qsx-othercard textarea[id$="txtRemarks"] { width: 100% !important; max-width: 450px; }
    </style>

    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="~/webservice/MachineDeliveryService.asmx" />
                <asp:ServiceReference Path="../WebService/SearchList.asmx"></asp:ServiceReference>
            </Services>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <div id="qsxFitRoot"><div class="qsx-page qtn-app">
                <%-- Blue page header. The action bar and Last number (were at the bottom /
                     top-left) live here. --%>
                <div class="qsx-header">
                    <div class="qsx-header__left">
                        <div class="qsx-header__icon">&#128666;</div>
                        <div>
                            <div class="qs-title">Machine Delivery</div>
                            <div class="qs-subtitle">Services / Transaction Entry</div>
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
                        <span class="qsx-lastno" title="Last outpass number">
                            Last:&nbsp;
                            <asp:UpdatePanel ID="pnlLastVoucherNo" runat="server" UpdateMode="conditional">
                                <ContentTemplate>
                                    <asp:Label ID="lblLastVoucherNo" runat="server" Text="12" CssClass="lbl_invoice"></asp:Label>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </span>
                    </div>
                </div>
                <table class="bor_table" cellspacing="0" cellpadding="0" width="853" align="center" border="0">
                    <tbody>
                        <tr style="display:none;">
                            <td class="head">Machine Delivery</td>
                        </tr>
                        <tr>
                            <td>
                                <asp:HiddenField ID="hidyear" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidGridFill" runat="server"></asp:HiddenField>
                                <input id="hidCustomerid" type="hidden" runat="server" />
                                <asp:HiddenField ID="hidGridFormat" runat="server"></asp:HiddenField>
                                <input id="hidmdid" type="hidden" runat="server" />
                                <asp:HiddenField ID="Hid_Deltype" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="Hid_Deltypechange" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidDate" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidSessclr" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>
                            </td>
                        </tr>
                        <!--top-->
                        <tr>
                            <td>
                                <div class="qs-card qs-gap qsx-headcard qsx-suppcard">
                                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Header Details</div>
                                    <div class="qs-card__body">
                                    <div class="qsx-head-grid">
                                        <!--left-->
                                        <div class="qsx-col">
                                            <div class="qsx-topgrid">
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">Outpass No</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:TextBox ID="txtOupassNo" TabIndex="1" runat="server" Enabled="False" CssClass="txtbox_no"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">Date</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:UpdatePanel ID="UpdatePaneldate" runat="server" UpdateMode="Conditional">
                                                            <ContentTemplate>
                                                                <div class="qsx-igrp">
                                                                    <asp:TextBox ID="txtreqdt" TabIndex="2" runat="server" MaxLength="50" CssClass="txtbox_disable" Enabled="false" BorderWidth="1px"></asp:TextBox>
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
                                                <div class="qs-form-row__label"><span class="qs-label">Customer</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <div class="qsx-igrp">
                                                        <div class="qsx-sl">
                                                            <usrctrl:SearchList ID="usrctrlCustomer" UsrCtrlListWidth="450" TabIndex="5" runat="server" UsrCtrlEnabled="true" WebFunctionName="fnCustomers" WebServiceName="SearchList" ItemSelectedJsFn="fncustomerselected();" DelayTime="250" ListHeight="170" UsrCtrlWidth="275" MaxLength="50"></usrctrl:SearchList>
                                                        </div>
                                                        <input id="btnSearch" class="btn" onclick="fnCustomerSearch(1);" type="button" value="..." runat="server" />
                                                        <!--  <INPUT id="btnnew" class="btn" onclick="fnCustomerSearch(2);" type=button value="New" runat="server" /> -->
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <!--end Left-->
                                        <!--Right-->
                                        <div class="qsx-col">
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Reference</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:TextBox ID="txtReference" TabIndex="4" runat="server" CssClass="txtbox" MaxLength="50" Width="275"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Delv Type</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:DropDownList ID="cboDelvType" TabIndex="6" runat="server" CssClass="txtbox">
                                                        <asp:ListItem Value="1">Completed</asp:ListItem>
                                                        <asp:ListItem Value="2">Return</asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                        </div>
                                        <!--end Right-->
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
                                                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Machine Delivery Details</div>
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
                        <tr>
                            <td>
                                <div class="qs-card qs-gap qsx-headcard qsx-othercard">
                                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Other Details</div>
                                    <div class="qs-card__body">
                                    <div class="qsx-head-grid">
                                        <div class="qsx-col">
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Vehicle No</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:TextBox ID="txtVehicleNo" TabIndex="27" runat="server" CssClass="txtbox" MaxLength="100"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="qs-form-row qs-form-row--top">
                                                <div class="qs-form-row__label"><span class="qs-label">Remarks</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:TextBox ID="txtRemarks" TabIndex="28" runat="server" CssClass="txtbox" Width="275" Height="40" TextMode="MultiLine"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="qsx-col"></div>
                                    </div>
                                    </div>
                                </div>
                            </td>
                        </tr>
                    </tbody>
                </table>
                </div></div><%-- /qsx-page /qsxFitRoot --%>
            </ContentTemplate>
        </asp:UpdatePanel>
        <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    </div>
</asp:Content>
