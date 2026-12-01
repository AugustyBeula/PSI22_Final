<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="TN_Purchase_Order.aspx.vb" Inherits="Purchase_System_Purchase_Order"
    Title="Purchase Order" %>

<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Purchase.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register Src="~/Usr_Ctrl/IdeaGRID_OtherCharges.ascx" TagName="UsrCtrlOtherCharges"
    TagPrefix="uc3" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />

    <script lang='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>

    <script lang='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script lang='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script lang='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script lang='javascript' src="../js/PurchaseorderVer8.js?v=3.3" type="text/javascript"></script>

    <script lang='javascript' src="../js/UsrCtrl.js" type="text/javascript"></script>

    <script lang='javascript' src="../js/POOtherChargesGridVer1.js?v=1" type="text/javascript"></script>

    <!-- Page-scoped sheet: makes Purchase Order match the Sales Order redesign. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <style type="text/css">
        /* Legacy layout tables stretch to full width; drop the bor_table frame. */
        .qtn-app table.bor_table[width="95%"] {
            width: 100% !important; background: transparent !important; border: none !important;
            box-shadow: none !important; -webkit-backdrop-filter: none !important; backdrop-filter: none !important;
        }
        .qtn-app table[width="80%"], .qtn-app table[width="900"] { width: 100% !important; }
        /* The wide item grid scrolls inside its own card (never the page). The
           qsx-gridwrap table (table-layout:fixed) pins the grid cell to 100% so
           the grid can't expand it — it scrolls in #qsxLineBody instead, incl.
           when zoomed. Scoped to the grid so the header/footer cards stay full. */
        .qtn-app table.qsx-gridwrap { table-layout: fixed; width: 100% !important; }
        .qtn-app table.qsx-gridwrap > tbody > tr > td { max-width: 100%; }
        #qsxLineBody { overflow-x: auto; overflow-y: hidden; max-width: 100%; width: 100%; }
        /* Line-items / tax / totals grids keep the app-wide (Sales Order) styling;
           the card just gives them a white container that scrolls when wide. */
        .qtn-app .qsx-gridcard { overflow-x: auto; max-width: 100%; }
        .qtn-app .qsx-headcard .qs-form-row__ctrl input,
        .qtn-app .qsx-headcard .qs-form-row__ctrl select,
        .qtn-app .qsx-headcard .qs-form-row__ctrl textarea { max-width: 100%; box-sizing: border-box; }
        .qtn-app .qsx-headcard .qs-form-row__ctrl > input.txtbox_big,
        .qtn-app .qsx-headcard .qs-form-row__ctrl > input.txtbox_bold,
        .qtn-app .qsx-headcard .qs-form-row__ctrl > textarea { width: 100% !important; }
        .qtn-app .qsx-igrp { display: flex; align-items: center; gap: 6px; flex-wrap: nowrap; }
        .qtn-app .qsx-igrp > input.txtbox_disable { flex: 1 1 auto; min-width: 0; }
        .qtn-app .qsx-igrp .btn, .qtn-app .qsx-igrp > div[id*="div"] { flex: 0 0 auto; }
        .qtn-app #divdt, .qtn-app #divDueDate { position: static !important; display: inline-block; }
        /* Tax / Other Charges / Totals sit as three subcards in one row. */
        .qtn-app .qsx-charge-row { display: flex; flex-wrap: wrap; gap: 16px; align-items: flex-start; justify-content: center; }
        .qtn-app .qsx-charge-row > .qsx-subcard { flex: 1 1 240px; max-width: 340px; }
        /* Available-New-Part-Number popup → modern modal card. */
        .qtn-app .ANewPartNo {
            position: fixed !important; left: 50% !important; top: 50% !important; right: auto !important; bottom: auto !important;
            transform: translate(-50%, -50%); z-index: 10000 !important; max-width: 94vw;
        }
        .qtn-app .ANewPartNo::before { content: ""; position: fixed; inset: 0; background: rgba(15, 23, 42, .45); z-index: -1; }
        .qtn-app .ANewPartNo > table.bor_table {
            background: #ffffff !important; border: none !important; border-radius: 14px !important;
            box-shadow: 0 24px 60px rgba(2, 20, 60, .35) !important;
        }
        .qtn-app .ANewPartNo td.head {
            background: linear-gradient(135deg, #2563eb 0%, #3b82f6 100%) !important; color: #fff !important;
            font-weight: 600; font-size: 15px; padding: 13px 20px !important; border: none !important; border-radius: 14px 14px 0 0;
        }
        /* SearchList boxes (Supplier / Supplier Incharge / Executive) fill their
           column like the plain textboxes, instead of a fixed 275px box. The
           control renders <div><table align=left><input id=…txtsearch>. */
        .qtn-app .qsx-headcard .qs-form-row__ctrl > div,
        .qtn-app .qsx-headcard .qsx-igrp > div { flex: 1 1 auto; min-width: 0; }
        .qtn-app .qsx-headcard .qsx-igrp > div[id*="div"] { flex: 0 0 auto; }
        .qtn-app .qsx-headcard .qs-form-row__ctrl table { width: 100% !important; }
        .qtn-app .qsx-headcard .qs-form-row__ctrl input[id*="txtsearch"] { width: 100% !important; box-sizing: border-box; }
        /* PO's tax grid is id "gvTax" (capital T); the global gvtax styling is
           case-sensitive so re-apply it case-insensitively — fills the card,
           rounds the corners and matches the Quotation Tax Summary grid. */
        .qtn-app .qsx-subcard .qs-card__body table[id*="gvtax" i] { width: 100% !important; }
        .qtn-app .qsx-subcard [id*="gvtax" i] { border-radius: 8px !important; overflow: hidden !important; }
        .qtn-app .qsx-subcard [id*="gvtax" i] td:not(.grd_head) { padding-top: 6px !important; padding-bottom: 6px !important; line-height: 1.3 !important; }
        /* Terms card: the global .qsx-termscard rule only stretches .txtbox; PO's
           footer uses .txtbox_big textareas too, so stretch those to fill as well. */
        .qtn-app .qsx-termscard textarea.txtbox_big,
        .qtn-app .qsx-termscard input.txtbox_big { width: 100% !important; box-sizing: border-box; }
        /* Due Date is a short date field (matches the header Date box), not full-width. */
        .qtn-app .qsx-termscard .qsx-igrp > input[id*="txtDueDate"] { flex: 0 0 auto !important; width: 150px !important; }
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
            <Services>
                <asp:ServiceReference Path="~/webservice/PurchaseOrderService.asmx" />
                <asp:ServiceReference Path="~/webservice/SearchList.asmx" />
            </Services>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <div id="qsxFitRoot"><div class="qsx-page qtn-app">
                <div class="qsx-header">
                    <div class="qsx-header__left">
                        <div class="qsx-header__icon">&#128722;</div>
                        <div>
                            <div class="qs-title">Purchase Order</div>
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
                        <asp:UpdatePanel ID="pnlLastPONO" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <span class="qsx-lastno" title="Last P.O. number">Last:&nbsp;<asp:Label ID="lblLastPONO" runat="server" Text="12" CssClass="lbl_invoice"></asp:Label><asp:Label ID="lblStatus" runat="server" CssClass="status_lbl" Style="margin-left: 18px; padding-left: 14px; border-left: 1px solid rgba(255,255,255,.4); color: #ff5b5b !important; font-weight: 700;"></asp:Label></span>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
                <table class="bor_table" cellspacing="0" cellpadding="0" width="95%" align="center"
                    border="0">
                    <tbody>
                        <tr style="display: none;">
                            <td class="head">Purchase Order
                            </td>
                        </tr>
                        <tr>
                            <td height="15">
                                <asp:HiddenField ID="hidDate" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidGridFormat" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidSupplierSessClear" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hiduomscale" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidpyear" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidpo" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="HidPopUp" runat="server" Value="0"></asp:HiddenField>
                                <asp:HiddenField ID="hidGridFill" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hid_SessClear" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidreateoverride" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidSupplierID" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidSupplierName" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidStatusComplete" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidMultiUomController" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidGridFormatOC" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidsetfocus" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidChkStatus" runat="server" />
                                <asp:HiddenField ID="Hidvat_tax" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidGSTApplicable" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidSupplierStateID" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidGST" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidSupplierGST" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>
                                <asp:HiddenField ID="HidGSTScheme" runat="Server"></asp:HiddenField>
                            </td>
                        </tr>
                        <!--top-->
                        <tr>
                            <td>
                                <div class="qs-card qs-gap qsx-headcard">
                                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Header Details</div>
                                    <div class="qs-card__body">
                                    <div class="qsx-head-grid">
                                        <!--Left-->
                                        <div class="qsx-col">
                                            <div class="qsx-topgrid">
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">P.O.NO</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:TextBox ID="txtPONO" TabIndex="1" runat="server" Enabled="False" CssClass="txtbox_no" Width="75"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">Date</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <div class="qsx-igrp">
                                                            <asp:TextBox ID="txtDate" TabIndex="2" runat="server" CssClass="txtbox_disable" Enabled="false" MaxLength="50" BorderWidth="1px"></asp:TextBox>
                                                            <div style="position: relative; display: inline-block;" id="divdt" runat="server">
                                                                <button id="btnreqdt" class="btn" type="button" causesvalidation="false" title="Pick date">&#128197;</button>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Supplier</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <div class="qsx-igrp">
                                                        <usrctrl:SearchList ID="usrctrlSupplier" TabIndex="4" runat="server" MaxLength="50" UsrCtrlListWidth="275" WebFunctionName="GetSuppData" WebServiceName="SearchList" ValidateJsFn="fnSupplierValidate();" ItemSelectedJsFn="fnSupplierselected();" DelayTime="250" ListHeight="170" UsrCtrlWidth="275"></usrctrl:SearchList>
                                                        <input id="btnSearch" class="btn" tabindex="5" onclick="fnSupplierSearch(1);" type="button" value="..." runat="server" />
                                                        <input id="btnnew" class="btn" tabindex="6" onclick="fnSupplierSearch(2);" type="button" value="New" runat="server" />
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Supplier Incharge</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <usrctrl:SearchList ID="UsrCtrlSupIncharge" runat="server" MaxLength="50" UsrCtrlListWidth="275" DelayTime="250" ListHeight="170" UsrCtrlWidth="275" TabIndex="7" WebServiceName="PurchaseOrderService" WebFunctionName="GetSupplierContact" ValidateJsFn="fnIncchargeValidate();" ItemSelectedJsFn="fnInchargeSelected();" />
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Incharge Mobile</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:TextBox ID="txtInchargeMobile" runat="server" CssClass="txtbox_bold" Enabled="false" ReadOnly="True" TabIndex="8" Width="275" MaxLength="10"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Incharge Email</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:TextBox ID="txtInchargeEmail" runat="server" CssClass="txtbox_bold" Enabled="false" ReadOnly="True" TabIndex="9" Width="275" MaxLength="50"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Incharge Designation</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:TextBox ID="txtInchargeDesignation" runat="server" CssClass="txtbox_bold" Enabled="false" ReadOnly="True" TabIndex="10" Width="275" MaxLength="50"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                        <!--End Left-->
                                        <!--Right-->
                                        <div class="qsx-col">
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Reference</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:TextBox ID="txtReference" runat="server" CssClass="txtbox_big" MaxLength="50" Width="275" TabIndex="11"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">&nbsp;</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <div class="qsx-igrp" style="gap: 24px;">
                                                        <asp:CheckBox ID="chkExcTax" onclick="chkStatus();" AutoPostBack="false" runat="server" CssClass="lbl_chk" Text="TaxExtra" TabIndex="12"></asp:CheckBox>
                                                        <asp:UpdatePanel ID="uplGST" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
                                                            <ContentTemplate>
                                                                <asp:Panel ID="pnlGST" runat="server">
                                                                    <asp:CheckBox ID="chkGST" TabIndex="13" onclick="fn_ChkGST()" runat="server" CssClass="lbl_chk" Text="Is GST"></asp:CheckBox>
                                                                </asp:Panel>
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">&nbsp;</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:UpdatePanel ID="pnlVAT" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <div class="qsx-igrp" style="gap: 12px;">
                                                                <asp:CheckBox ID="chkVat" TabIndex="14" onclick="fn_ChkVat();" runat="server" CssClass="lbl_chk" Text="Is Vat"></asp:CheckBox>
                                                                <span class="qs-label">Tax</span>
                                                                <asp:HiddenField ID="Hid_ChangeIndex" runat="server" Value="0"></asp:HiddenField>
                                                                <asp:DropDownList ID="cboTax" TabIndex="15" runat="server" Width="105" CssClass="txtbox" Onchange="fn_ChkVat();"></asp:DropDownList>
                                                            </div>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Executive</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <div class="qsx-igrp">
                                                        <usrctrl:SearchList ID="OurExecutive" TabIndex="16" runat="server" DelayTime="250" ListHeight="200" UsrCtrlWidth="275" UsrCtrlMaxLength="50" WebFunctionName="GetExeData" WebServiceName="PurchaseOrderService" ValidateJsFn="fnExecutiveValidate();" ItemSelectedJsFn="fnExecutiveSelected();"></usrctrl:SearchList>
                                                        <input id="btnExeView" class="btn" tabindex="17" onclick="fnExecutiveSearch(1);" type="button" value="..." runat="server" />
                                                        <input id="btnExeNew" class="btn" tabindex="18" onclick="fnExecutiveSearch(2);" type="button" value="New" runat="server" />
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Internal Reference</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:TextBox ID="txtIntReference" runat="server" CssClass="txtbox_big" MaxLength="50" Width="275" TabIndex="19"> </asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                        <!--End Right-->
                                    </div><%-- /qsx-head-grid --%>
                                    </div><%-- /qs-card__body --%>
                                </div><%-- /qs-card Header Details --%>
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
                                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>PO Item Details</div>
                                    <div class="qs-card__body" id="qsxLineBody" style="padding: 10px 12px; overflow-x: auto; max-width: 100%;">
                                        <usrctrl:GRID ID="THIRDLEVEL" runat="server"></usrctrl:GRID>
                                    </div>
                                </div>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <!--endmiddle-->
                        <!--bottom-->
                        <tr>
                            <td>
                                <div class="qsx-totals-grid">
                                    <!--Tax Summary-->
                                    <div class="qs-card qsx-subcard">
                                        <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Tax Summary</div>
                                        <div class="qs-card__body" style="padding: 8px; overflow-x: auto;">
                                            <asp:UpdatePanel ID="pnltax" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <asp:GridView ID="gvTax" runat="server" AutoGenerateColumns="False">
                                                        <Columns>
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
                                        <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Other Charges</div>
                                        <div class="qs-card__body" style="padding: 8px; overflow-x: auto;">
                                            <asp:UpdatePanel ID="pnlOTherCharges" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <uc3:UsrCtrlOtherCharges ID="FIFTHLEVEL" runat="server"></uc3:UsrCtrlOtherCharges>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </div>
                                    </div>
                                    <!--Order Summary-->
                                    <div class="qs-card qsx-subcard qsx-ordercard">
                                        <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Order Summary</div>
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
                                </div><%-- /qsx-totals-grid --%>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="5" height="15"></td>
                        </tr>
                        <!--end middle1-->
                        <!--bottom-->
                        <tr>
                            <td>
                                <div class="qs-card qs-gap qsx-termscard">
                                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Terms &amp; Other Details</div>
                                    <div class="qs-card__body">
                                        <div class="qsx-terms-grid">
                                            <div class="qsx-terms-col">
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">Due Date</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <div class="qsx-igrp">
                                                            <asp:TextBox ID="txtDueDate" TabIndex="64" runat="server" Enabled="False" CssClass="txtbox_disable"></asp:TextBox>
                                                            <div style="position: relative; display: inline-block;" id="divDueDate">
                                                                <button id="btnduedate" class="btn" tabindex="65" type="button" causesvalidation="false" title="Pick date">&#128197;</button>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="qs-form-row qs-form-row--top">
                                                    <div class="qs-form-row__label"><span class="qs-label">Others</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:UpdatePanel ID="pnlOthers" runat="server" UpdateMode="Conditional">
                                                            <ContentTemplate>
                                                                <asp:TextBox ID="txtOthers" TabIndex="66" runat="server" CssClass="txtbox_big" MaxLength="200" TextMode="MultiLine" Height="40px"></asp:TextBox>
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                    </div>
                                                </div>
                                                <div class="qs-form-row qs-form-row--top">
                                                    <div class="qs-form-row__label"><span class="qs-label">Terms &amp; Conditions</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:UpdatePanel ID="pnlTermsAndConiditions" runat="server" UpdateMode="Conditional">
                                                            <ContentTemplate>
                                                                <asp:TextBox ID="txtTermsConiditions" TabIndex="67" runat="server" CssClass="txtbox" MaxLength="1000" Height="40" TextMode="MultiLine"></asp:TextBox>
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                    </div>
                                                </div>
                                                <div class="qs-form-row qs-form-row--top">
                                                    <div class="qs-form-row__label"><span class="qs-label">Remarks 2</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:TextBox ID="txtRemarks2" TabIndex="68" runat="server" CssClass="txtbox" MaxLength="1000" TextMode="MultiLine" Height="40"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="qsx-terms-col">
                                                <asp:UpdatePanel ID="pnlDefaultValues" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <div class="qs-form-row qs-form-row--top">
                                                            <div class="qs-form-row__label"><span class="qs-label">Payment Terms</span></div>
                                                            <div class="qs-form-row__ctrl">
                                                                <asp:TextBox ID="txtPaymentTerms" TabIndex="69" runat="server" CssClass="txtbox_big" MaxLength="200" TextMode="MultiLine" Height="40px"></asp:TextBox>
                                                            </div>
                                                        </div>
                                                        <div class="qs-form-row qs-form-row--top">
                                                            <div class="qs-form-row__label"><span class="qs-label">Delivery Terms</span></div>
                                                            <div class="qs-form-row__ctrl">
                                                                <asp:TextBox ID="txtDeliveryTerms" TabIndex="70" runat="server" CssClass="txtbox_big" MaxLength="200" TextMode="MultiLine" Height="40px"></asp:TextBox>
                                                            </div>
                                                        </div>
                                                        <div class="qs-form-row qs-form-row--top">
                                                            <div class="qs-form-row__label"><span class="qs-label">Remarks</span></div>
                                                            <div class="qs-form-row__ctrl">
                                                                <asp:TextBox ID="txtRemarks" TabIndex="71" runat="server" CssClass="txtbox" MaxLength="1000" TextMode="MultiLine" Height="40"></asp:TextBox>
                                                            </div>
                                                        </div>
                                                        <div class="qs-form-row">
                                                            <div class="qs-form-row__label"><span class="qs-label">Prepared By</span></div>
                                                            <div class="qs-form-row__ctrl">
                                                                <usrctrl:SearchList ID="Preaparedby" TabIndex="76" runat="server" ItemSelectedJsFn="" DelayTime="250" ListHeight="200" UsrCtrlWidth="275" UsrCtrlMaxLength="50" WebFunctionName="fnExecutives" WebServiceName="PurchaseOrderService"></usrctrl:SearchList>
                                                            </div>
                                                        </div>
                                                        <div class="qs-form-row" id="tr1" runat="server">
                                                            <div class="qs-form-row__label"><span class="qs-label">&nbsp;</span></div>
                                                            <div class="qs-form-row__ctrl" style="gap: 22px;">
                                                                <div id="divShortClose" runat="server">
                                                                    <asp:CheckBox ID="chkShortClose" TabIndex="72" runat="server" CssClass="lbl_chk" Text="Short Close"></asp:CheckBox>
                                                                </div>
                                                                <div id="divCancelled" runat="server">
                                                                    <asp:CheckBox ID="chkCancelled" TabIndex="73" runat="server" CssClass="lbl_chk" Text="Cancelled"></asp:CheckBox>
                                                                </div>
                                                                <div id="div1" class="hiddencol" runat="server">
                                                                    <asp:CheckBox ID="chkcompleted" TabIndex="74" runat="server" Width="132px" Text="Completed"></asp:CheckBox>
                                                                    <asp:CheckBox ID="Chkcancel" runat="server" TabIndex="75" Text="Cancel" Width="84px" Visible="false" />
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                    </div><%-- /qs-card__body --%>
                                </div><%-- /qs-card Terms --%>
                            </td>
                        </tr>
                        <tr>
                            <td height="20"></td>
                        </tr>
                        <!--Part Number Panel-->
                        <tr>
                            <td>
                                <asp:UpdatePanel ID="upnlPartNumber" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:Panel ID="pnlPartNumber" runat="server" CssClass="ANewPartNo">
                                            <table border="0" cellpadding="0" cellspacing="0" width="410" class="bor_table">
                                                <tr>
                                                    <td class="head">Available New Part Number
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="20">
                                                        <asp:HiddenField ID="hidNewItemID" runat="Server"></asp:HiddenField>
                                                        <asp:HiddenField ID="hidNewPartNumber" runat="Server"></asp:HiddenField>
                                                        <asp:HiddenField ID="hidOLDItemID" runat="Server"></asp:HiddenField>
                                                        <asp:HiddenField ID="hidOLDPartNumber" runat="Server"></asp:HiddenField>
                                                        <asp:HiddenField ID="hidStockFlag" runat="Server" Value="0"></asp:HiddenField>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <table border="0" cellpadding="0" cellspacing="0" width="400">
                                                            <tr>
                                                                <td width="395" align="center">
                                                                    <asp:Label ID="lblItems" runat="server" CssClass="error_msg"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td height="20">
                                                                    <asp:UpdateProgress ID="udpMsg" runat="server">
                                                                        <ProgressTemplate>
                                                                            <span class="error_msg">Inprogress...</span><img src="../images/Progress.gif" />&nbsp;
                                                                        </ProgressTemplate>
                                                                    </asp:UpdateProgress>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td width="395" align="center">
                                                                    <asp:Label ID="lblItemStock" runat="server" CssClass="msg_Green"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td height="20"></td>
                                                            </tr>
                                                            <tr>
                                                                <td align="center">
                                                                    <table border="0" cellpadding="0" cellspacing="0" width="170">
                                                                        <tr>
                                                                            <td>
                                                                                <input id="btnOk" class="btn" onclick="fnPartnoSelect(1);" type="button" value="OK"
                                                                                    runat="Server" style="width: 80px;" tabindex="32" />
                                                                            </td>
                                                                            <td>
                                                                                <input id="btnCancel" class="btn" onclick="fnPartnoSelect(0);" type="button" value="Cancel"
                                                                                    runat="Server" style="width: 80px;" tabindex="33" />
                                                                            </td>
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
                        <tr>
                            <td height="20"></td>
                        </tr>
                        <!--end bottom-->
                    </tbody>
                </table>
                </div></div><%-- /qsx-page /qsxFitRoot --%>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    <br />
</asp:Content>
