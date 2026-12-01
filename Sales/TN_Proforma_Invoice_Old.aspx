<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="TN_Proforma_Invoice_Old.aspx.vb" Inherits="Sales_Proforma_Invoice_OLD" Title="Proforma Invoice" %>

<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Sales.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register Src="~/Usr_Ctrl/IdeaGRID_OtherCharges.ascx" TagName="UsrCtrlOtherCharges" TagPrefix="uc3" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' src="../js/ideavalidation.js"></script>
    <script language='javascript' src="../js/calendar.js"></script>
    <script language='javascript' src="../js/calendar-en.js"></script>
    <script language='javascript' src="../js/calendar-setup.js"></script>

    <!-- Redesign (matches TN_InvoiceV1.aspx / TN_Sales_Return.aspx). Global redesign CSS is
         css/psi-redesign.css, loaded by the master because this page is listed in
         App_Code/PSIRedesign.vb. Original markup: TN_Proforma_Invoice_Old.aspx.bak_predesign -->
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

        /* Input groups (Date + calendar, Customer + … / New) stay on one line. */
        .qtn-app .qsx-igrp { display: flex; align-items: center; gap: 6px; flex-wrap: nowrap; }
        .qtn-app .qsx-igrp .btn, .qtn-app .qsx-igrp > div[id*="div" i] { flex: 0 0 auto; }

        /* Customer: fixed 450px group; the search box stretches to fill what the
           … / New buttons leave (and the full 450px when they are hidden on a
           loaded voucher). */
        .qtn-app .qsx-headcard .qsx-igrp:has(input[id$="btnSearch"]) { max-width: 450px; }
        .qtn-app .qsx-headcard .qsx-sl { flex: 1 1 auto; min-width: 0; }
        .qtn-app .qsx-headcard .qsx-sl table { width: 100% !important; }
        .qtn-app .qsx-headcard .qsx-sl input[id*="txtsearch"] { width: 100% !important; box-sizing: border-box; }
        .qtn-app .qsx-headcard .qsx-igrp input[id$="btnSearch"] { width: 36px; padding: 0; }
        .qtn-app .qsx-headcard .qsx-igrp input[id$="btnnew"] { width: 52px; padding: 0; }

        /* Customer name in bold (new and loaded vouchers). */
        .qtn-app .qsx-headcard .qsx-igrp:has(input[id$="btnSearch"]) .qsx-sl,
        .qtn-app .qsx-headcard .qsx-igrp:has(input[id$="btnSearch"]) .qsx-sl *,
        .qtn-app .qsx-headcard [id*="usrctrlCustomer"] {
            font-weight: 700 !important;
        }

        /* P.Inv.No / Date row capped at the same 450px. */
        .qtn-app .qsx-headcard .qsx-col:first-child .qsx-topgrid {
            max-width: calc(var(--qs-col-label) + 8px + 450px);
        }

        /* Right column: Reference box ends 510px after the label column. */
        .qtn-app .qsx-headcard .qs-form-row__ctrl > input[id$="txtReference"] {
            width: 100% !important;
            max-width: 510px;
        }

        /* Bottom card: Cust Ref / Validity / Remarks the same 450px wide. */
        .qtn-app .qsx-headcard input[id$="txtCustRef"],
        .qtn-app .qsx-headcard input[id$="txtValidity"],
        .qtn-app .qsx-headcard textarea[id$="txtRemarks"] {
            width: 100% !important;
            max-width: 450px;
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

        .qtn-app .qsx-headcard .qsx-topgrid + .qs-form-row {
            border-top: 1px solid var(--qs-border-soft);
        }

        /* Right column's first row is blank so Reference sits level with Customer
           (as in the old form). */
        .qtn-app .qsx-headcard .qsx-row-blank { border-bottom: 1px solid var(--qs-border-soft); }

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

        /* No image/PDF media column: two equal columns. */
        @media (min-width: 600px) {
            .qtn-app .qsx-headcard .qsx-head-grid { grid-template-columns: minmax(0, 1fr) minmax(0, 1fr); }
        }

        /* Only two totals cards (Other Charges + Summary): two columns. */
        @media (min-width: 900px) {
            .qtn-app .qsx-totals-grid { grid-template-columns: minmax(0, 1fr) minmax(0, 1fr); }
        }

        /* Flat solid grid headers. */
        .qtn-app .grd_head, .qtn-app td.grd_head, .qtn-app th.grd_head {
            background: #2563eb !important;
            background-image: none !important;
        }
    </style>

    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="../WebService/ProformaInvoiceService_Old.asmx"></asp:ServiceReference>
                <asp:ServiceReference Path="../WebService/SearchList.asmx"></asp:ServiceReference>
            </Services>
            <Scripts>
                <asp:ScriptReference Path="~/js/Grid_SaleProformaInvoice_Old.js?ver=1.4"></asp:ScriptReference>
                <asp:ScriptReference Path="~/js/ProformaInvoice_Old.js?ver=1.3"></asp:ScriptReference>
                <asp:ScriptReference Path="~/js/UsrCtrl.js"></asp:ScriptReference>
            </Scripts>

        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <div id="qsxFitRoot">
                    <div class="qsx-page qtn-app">
                        <%-- Blue page-header card (matches Invoice). The action bar (AMDVC)
                             and Last number were moved up here from the old bottom bar /
                             top-left. --%>
                        <div class="qsx-header">
                            <div class="qsx-header__left">
                                <div class="qsx-header__icon">&#129534;</div>
                                <div>
                                    <div class="qs-title">Proforma Invoice OLD</div>
                                    <div class="qs-subtitle">Sales / Transaction Entry</div>
                                </div>
                            </div>
                            <div class="qsx-header__right">
                                <div class="qsx-header__actions">
                                    <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                                <span class="qsx-lastno" title="Last Proforma Invoice number">Last:&nbsp;
                                    <asp:UpdatePanel ID="pnlLastVoucherNo" runat="server" UpdateMode="conditional" RenderMode="Inline">
                                        <ContentTemplate>
                                            <asp:Label ID="lblLastVoucherNo" runat="server" Text="12" CssClass="lbl_invoice"></asp:Label>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </span>
                            </div>
                        </div>
                <table border="0" cellspacing="0" cellpadding="0" width="853" class="bor_table qsx-maintable" align="center">
                    <tbody>
                    <tr style="display: none;">
                        <td class="head">Proforma Invoice OLD</td>
                    </tr>
                    <tr>
                        <td>
                            <asp:HiddenField ID="hidbranch" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidDate" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hid_GridFormat" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidpyear" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidpb" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidcustomerid" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidOtherDelete" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidreateoverride" runat="server" Value="0"></asp:HiddenField>
                            <asp:HiddenField ID="hidMaxUomScale" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidGridFormat" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidGridFill" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hid_SessionClear" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidGridFormatOC" runat="server"></asp:HiddenField>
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
                                            <div class="qsx-topgrid">
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">P.Inv.No</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:TextBox ID="txtPINVNO" runat="server" Enabled="false" ReadOnly="True" CssClass="txtbox_no" TabIndex="1" Width="95"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">Date</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:UpdatePanel ID="UpdatePaneldate" runat="server" UpdateMode="Conditional">
                                                            <ContentTemplate>
                                                                <div class="qsx-igrp">
                                                                    <asp:TextBox ID="txtDate" runat="server" ReadOnly="True" CssClass="txtbox_disable" MaxLength="50" Enabled="false" BorderWidth="1px" TabIndex="2"></asp:TextBox>
                                                                    <div style="position: relative; display: inline-block;" id="divdt" runat="server">
                                                                        <button id="btndt" class="btn" type="reset" causesvalidation="false" tabindex="3" title="Pick date">&#128197;</button>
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
                                                            <usrctrl:SearchList ID="usrctrlCustomer" UsrCtrlListWidth="450" TabIndex="5" runat="server" WebFunctionName="fnCustomers" WebServiceName="SearchList" ItemSelectedJsFn="fncustomerselected();fnclearCtrl();" DelayTime="250" ListHeight="170" MaxLength="50" UsrCtrlWidth="277"></usrctrl:SearchList>
                                                        </div>
                                                        <input id="btnSearch" class="btn" tabindex="0" onclick="fnCustomerSearch(1);" type="button" value="..." runat="server" />
                                                        <input id="btnnew" class="btn" tabindex="0" onclick="fnCustomerSearch(2);" type="button" value="New" runat="server" />
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <!--End Left-->
                                        <!--Right-->
                                        <div class="qsx-col">
                                            <div class="qs-form-row qsx-row-blank"></div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Reference</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:TextBox ID="txtReference" runat="server" CssClass="txtbox_big" MaxLength="50" TabIndex="4" Width="277"></asp:TextBox>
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
                                <!--Invoice Summary-->
                                <div class="qs-card qsx-subcard qsx-ordercard">
                                    <div class="qs-section-hd">
                                        <div class="qs-section-hd__dot"></div>
                                        Invoice Summary</div>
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
                    <!--End middle1-->
                    <!--Bottom-->
                    <tr>
                        <td>
                            <div class="qs-card qs-gap qsx-headcard">
                                <div class="qs-section-hd">
                                    <div class="qs-section-hd__dot"></div>
                                    Other Details</div>
                                <div class="qs-card__body">
                                    <div class="qsx-head-grid">
                                        <div class="qsx-col">
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Cust Ref</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:TextBox ID="txtCustRef" runat="server" CssClass="txtbox_big" MaxLength="50" TabIndex="43" Width="277"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Validity</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:UpdatePanel ID="upValidity" runat="server" UpdateMode="conditional">
                                                        <ContentTemplate>
                                                            <asp:TextBox ID="txtValidity" runat="server" CssClass="txtbox_big" MaxLength="50" TabIndex="44" Width="277"></asp:TextBox>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                            </div>
                                            <div class="qs-form-row qs-form-row--top">
                                                <div class="qs-form-row__label"><span class="qs-label">Remarks</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:UpdatePanel ID="UPRemarks" runat="server" UpdateMode="conditional">
                                                        <ContentTemplate>
                                                            <asp:TextBox ID="txtRemarks" runat="server" CssClass="txtbox" MaxLength="1000" Height="40px" TextMode="MultiLine" TabIndex="45" Width="277"></asp:TextBox>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="qsx-col"></div>
                                    </div>
                                </div>
                            </div>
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
    </div>
    <br />
</asp:Content>
