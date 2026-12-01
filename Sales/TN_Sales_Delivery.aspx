<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="TN_Sales_Delivery.aspx.vb" Inherits="Sales_Sales_Delivery" Title="Sales Delivery" %>

<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Sales.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SeraialNOGRID" Src="~/Usr_Ctrl/IdeaSerialNo.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='javascript' src="../js/SalesDelivery.js?v=2.4" type="text/javascript"></script>

    <script language='javascript' src="../js/UsrCtrl.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language="JavaScript" type="text/javascript">
        window.onunload = function () {
            postBackHiddenField(pageCtrlBaseStr + 'hidpageUnload');
        }
    </script>

    <!-- Redesign (matches TN_Sales_Return.aspx). Global redesign CSS is
         css/psi-redesign.css, loaded by the master because this page is listed in
         App_Code/PSIRedesign.vb. -->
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

        /* SearchList boxes fill their wrapper. The control renders
           <div><table><input id=…txtsearch>. */
        .qtn-app .qsx-headcard .qsx-sl { flex: 1 1 auto; min-width: 0; }
        .qtn-app .qsx-headcard .qsx-sl table { width: 100% !important; }
        .qtn-app .qsx-headcard .qsx-sl input[id*="txtsearch"] { width: 100% !important; box-sizing: border-box; }

        /* Customer: fixed 450px group; the search box stretches to fill what the
           … / New buttons leave (and the full 450px when the server hides them on
           a loaded voucher). 450 = box + 6 + 36 (…) + 6 + 52 (New). */
        .qtn-app .qsx-headcard .qsx-igrp:has(input[id$="btnSearch"]) { max-width: 450px; }
        .qtn-app .qsx-headcard .qsx-igrp input[id$="btnSearch"] { width: 36px; padding: 0; }
        .qtn-app .qsx-headcard .qsx-igrp input[id$="btnnew"] { width: 52px; padding: 0; }

        /* Left column: SD No / Date row and the Address box end at the same 450px. */
        .qtn-app .qsx-headcard .qsx-col:first-child .qsx-topgrid {
            max-width: calc(var(--qs-col-label) + 8px + 450px);
        }

        .qtn-app .qsx-headcard .qs-form-row__ctrl > textarea[id$="txtAddress"] {
            width: 100% !important;
            max-width: 450px;
        }

        /* Right column: Reference, Kind Attention, Phone and Email end 510px after
           the label column. */
        .qtn-app .qsx-headcard .qs-form-row__ctrl > input[id$="txtReference"],
        .qtn-app .qsx-headcard .qs-form-row__ctrl input[id$="txtNumber"],
        .qtn-app .qsx-headcard .qs-form-row__ctrl input[id$="txtEmail"] {
            width: 100% !important;
            max-width: 510px;
        }

        .qtn-app .qsx-headcard .qsx-sl--wide { max-width: 510px; width: 100%; }

        /* Other Details: Prepared By search box matches the Purpose box width. */
        .qtn-app .qsx-headcard .qsx-sl--fixed { flex: 0 1 290px; width: 290px; max-width: 100%; }

        /* Inline group: No of Packs + Against. */
        .qtn-app .qsx-headcard .qsx-inline { display: flex; align-items: center; flex-wrap: wrap; gap: 6px 14px; }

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
        .qtn-app .qsx-headcard .lbl_chk,
        .qtn-app .qsx-headcard span:has(> input[type="checkbox"]) {
            display: inline-flex;
            align-items: center;
            margin-right: 14px;
            vertical-align: middle;
        }

            .qtn-app .qsx-headcard .lbl_chk > input[type="checkbox"],
            .qtn-app .qsx-headcard span > input[type="checkbox"] {
                margin: 0 0.4em 0 0;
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
            padding-right: 0 !important;
        }

            .qtn-app .serialno::before, .qtn-app .ANewPartNo::before {
                content: "";
                position: fixed;
                inset: 0;
                background: rgba(15, 23, 42, .45);
                z-index: -1;
            }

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
    </style>

    <br />
    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="../Webservice/SalseDeliveryService.asmx"></asp:ServiceReference>
                <asp:ServiceReference Path="../WebService/SearchList.asmx"></asp:ServiceReference>
            </Services>
            <Scripts>
                <asp:ScriptReference Path="~/js/SalesDelivery.js?ver=1.2"></asp:ScriptReference>
                <asp:ScriptReference Path="~/js/Grid_DCSales.js?ver=1.3"></asp:ScriptReference>
                <asp:ScriptReference Path="~/js/UsrCtrl.js"></asp:ScriptReference>
            </Scripts>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <div id="qsxFitRoot">
                    <div class="qsx-page qtn-app">
                        <%-- Blue page-header card (matches Sales Return). The action bar
                             (AMDVC + PrintWithValue) and Last number were moved up here from
                             the old bottom bar / top-left. --%>
                        <div class="qsx-header">
                            <div class="qsx-header__left">
                                <div class="qsx-header__icon">&#128666;</div>
                                <div>
                                    <div class="qs-title">Sales Delivery</div>
                                    <div class="qs-subtitle">Sales / Transaction Entry</div>
                                </div>
                            </div>
                            <div class="qsx-header__right">
                                <asp:Panel ID="pnlAMDVC" runat="server">
                                    <div class="qsx-header__actions">
                                        <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                                <input id="btnPrintWithValue" class="btn" tabindex="79" type="button" onclick="fnPrintNew();"
                                                    value="PrintWithValue" runat="server" />
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                </asp:Panel>
                                <span class="qsx-lastno" title="Last Sales Delivery number">Last:&nbsp;
                                    <asp:UpdatePanel ID="pnlLastVoucherNo" runat="server" UpdateMode="conditional" RenderMode="Inline">
                                        <ContentTemplate>
                                            <asp:Label ID="lblLastVoucherNo" runat="server" Text="12" CssClass="lbl_invoice"></asp:Label>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </span>
                            </div>
                        </div>
                <table class="bor_table qsx-maintable" cellspacing="0" cellpadding="0" width="853" align="center"
                    border="0">
                    <tr style="display: none;">
                        <td class="head">Sales Delivery
                        </td>
                    </tr>
                    <tr>
                        <td height="20">
                            <asp:HiddenField ID="hidStockPoint" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hid_SessionClear" runat="server"></asp:HiddenField>
                            <input id="hidyear" type="hidden" runat="server" />
                            <input id="hidcid" type="hidden" runat="server" />
                            <input id="hidid" type="hidden" runat="server" />
                            <input id="hiddate" type="hidden" runat="server" />
                            <asp:HiddenField ID="hidqtyoverridable" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidDiscountreq" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="Hid_against" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidGridFormat" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidUomScale" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidreateoverride" runat="server" OnValueChanged="hidreateoverride_ValueChanged"></asp:HiddenField>
                            <asp:HiddenField ID="hidGridFill" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidpageUnload" runat="Server"></asp:HiddenField>
                            <asp:HiddenField ID="HidItemID" runat="Server"></asp:HiddenField>
                            <asp:HiddenField ID="HidSODetailID" runat="Server"></asp:HiddenField>
                            <asp:HiddenField ID="HidSoScale" runat="Server"></asp:HiddenField>
                            <asp:HiddenField ID="hidShowAllItems" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="HidSNoSessionAdd" runat="Server"></asp:HiddenField>
                            <asp:HiddenField ID="HidSNoType" runat="Server"></asp:HiddenField>
                            <asp:HiddenField ID="HidSerialNo" runat="Server"></asp:HiddenField>
                            <asp:HiddenField ID="hidSerialSessClear" runat="server" />
                            <asp:HiddenField ID="HidSoQty" runat="Server"></asp:HiddenField>
                            <asp:HiddenField ID="hidOtherDelete" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidDateStatus" runat="Server" Value=""></asp:HiddenField>
                            <asp:HiddenField ID="hidIsSuperVisor" runat="Server" Value=""></asp:HiddenField>
                            <asp:HiddenField ID="HidSNoSessionClear" runat="Server"></asp:HiddenField>
                            <asp:HiddenField ID="HidPartNumber" runat="Server"></asp:HiddenField>
                            <asp:UpdatePanel ID="pnlHidden" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:HiddenField ID="hid_RowStatus" runat="Server"></asp:HiddenField>
                                    <asp:HiddenField ID="HidSerialFlag" runat="Server"></asp:HiddenField>
                                    <asp:HiddenField ID="HidSerialType" runat="Server"></asp:HiddenField>
                                    <asp:HiddenField ID="hid_RowEdit" runat="Server"></asp:HiddenField>
                                </ContentTemplate>
                            </asp:UpdatePanel>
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
                                                    <div class="qs-form-row__label"><span class="qs-label">SD No</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:TextBox ID="txtDCNO" TabIndex="0" runat="server" Width="110" CssClass="txtbox_no"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="qs-form-row">
                                                    <div class="qs-form-row__label"><span class="qs-label">Date</span></div>
                                                    <div class="qs-form-row__ctrl">
                                                        <asp:UpdatePanel ID="UpdatePaneldate" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="False">
                                                            <ContentTemplate>
                                                                <div class="qsx-igrp">
                                                                    <asp:TextBox ID="txtDate" TabIndex="0" runat="server" CssClass="txtbox_disable" MaxLength="50"
                                                                        Enabled="false" BorderWidth="1px"></asp:TextBox>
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
                                                            <usrctrl:SearchList ID="usrctrlCustomer" TabIndex="4" runat="server" UsrCtrlWidth="325"
                                                                UsrCtrlListWidth="325" MaxLength="50" ListHeight="170" DelayTime="250" ValidateJsFn="fnCustomerValidate();"
                                                                ItemSelectedJsFn="fncustomerselected();" WebServiceName="SearchList" WebFunctionName="fnCustomers"></usrctrl:SearchList>
                                                        </div>
                                                        <input id="btnSearch" class="btn" onclick="fnCustomerSearch(1);" type="button" value="..."
                                                            runat="server" />
                                                        <input id="btnnew" class="btn" onclick="fnCustomerSearch(2);" type="button" value="New"
                                                            runat="server" />
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="qs-form-row qs-form-row--top">
                                                <div class="qs-form-row__label"><span class="qs-label">Address</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:TextBox ID="txtAddress" runat="server" Enabled="false" ReadOnly="True" TextMode="multiline"
                                                        Height="80" Width="325" CssClass="txtbox_bold" TabIndex="6"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Stock Point</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:UpdatePanel ID="pnlstockpoint" runat="server" UpdateMode="conditional">
                                                        <ContentTemplate>
                                                            <%--<asp:DropDownList ID="cboStockPoint" TabIndex="7" runat="server" CssClass="txtbox" OnChange="fnStockPointChanged();">--%>
                                                            <asp:DropDownList ID="cboStockPoint" TabIndex="8" runat="server" CssClass="txtbox"
                                                                Width="290">
                                                            </asp:DropDownList>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">No of Packs</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <div class="qsx-inline">
                                                        <asp:TextBox ID="TxtNoofBox" TabIndex="9" runat="server" onkeypress="return PrecessKeyDecimal(this,event)"
                                                            Width="110" CssClass="txtbox_big" MaxLength="5"></asp:TextBox>
                                                        <span class="qs-label">Against</span>
                                                        <asp:DropDownList ID="cboAgainst" TabIndex="9" runat="server" CssClass="txtbox" Width="130">
                                                            <asp:ListItem Value="1">Direct</asp:ListItem>
                                                            <asp:ListItem Value="2">SaleOrder</asp:ListItem>
                                                        </asp:DropDownList>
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
                                                    <asp:TextBox ID="txtReference" TabIndex="5" runat="server" Width="320" CssClass="txtbox_big"
                                                        MaxLength="50"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Kind Attention</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:UpdatePanel ID="UplNameExe" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <div class="qsx-sl qsx-sl--wide">
                                                                <usrctrl:SearchList ID="usrctrlNameExe" UsrCtrlListWidth="320" TabIndex="6" runat="server"
                                                                    UsrCtrlWidth="320" MaxLength="50" ListHeight="170" DelayTime="250" ValidateJsFn="fnValidateNameExe();"
                                                                    ItemSelectedJsFn="fnNameExeSelected();" WebServiceName="SearchList" WebFunctionName="GetCustExeCnct"></usrctrl:SearchList>
                                                            </div>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Phone</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:UpdatePanel ID="UplNumber" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <asp:TextBox ID="txtNumber" TabIndex="7" runat="server" CssClass="txtbox" MaxLength="10"
                                                                Width="320"></asp:TextBox>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Email</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:UpdatePanel ID="UplEmail" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <asp:TextBox ID="txtEmail" TabIndex="9" runat="server" CssClass="txtbox" MaxLength="50"
                                                                Width="320"></asp:TextBox>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Incharge</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:UpdatePanel ID="UpnlIncharge" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <asp:DropDownList ID="cboIncharge" TabIndex="8" runat="server" CssClass="txtbox"
                                                                Width="290">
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
                    <!--End Top-->
                    <!--Middle-->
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
                    <!--End Middle-->
                    <!--Bottom-->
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
                                                <div class="qs-form-row__label"><span class="qs-label">Purpose</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:TextBox ID="txtPurpose" runat="server" CssClass="txtbox_big" MaxLength="50"
                                                        TabIndex="48" Width="325"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Prepared By</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <div class="qsx-sl qsx-sl--fixed">
                                                        <usrctrl:SearchList ID="usrctrlPreparedby" runat="server" DelayTime="250" ItemSelectedJsFn=""
                                                            ListHeight="200" TabIndex="49" UsrCtrlMaxLength="50" UsrCtrlWidth="226" WebFunctionName="fnExecutives"
                                                            WebServiceName="SalseDeliveryService" />
                                                    </div>
                                                    <asp:CheckBox ID="chkCompleted" runat="server" Visible="False" Text="Completed"></asp:CheckBox>
                                                    <asp:CheckBox ID="chkCancel" runat="server" Visible="False" Text="Cancel"></asp:CheckBox>
                                                </div>
                                            </div>
                                        </div>
                                        <!--End Left-->
                                        <!--Right-->
                                        <div class="qsx-col">
                                            <div class="qs-form-row qs-form-row--top">
                                                <div class="qs-form-row__label"><span class="qs-label">Remarks</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:TextBox ID="txtRemarks" TabIndex="50" runat="server" Width="325" CssClass="txtbox_big"
                                                        Height="60px" TextMode="MultiLine" MaxLength="1000"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                        <!--End Right-->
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
                                    <asp:Panel ID="pnlSerialNo" runat="server" CssClass="serialno" Style="padding-right: 60px;">
                                        <table class="bor_table" cellspacing="0" cellpadding="0" width="250" border="0" align="right">
                                            <tbody>
                                                <tr>
                                                    <td class="head">Serial No
                                                    </td>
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
                                                                <asp:BoundField DataField="VoucherSerialID" HeaderText="SaleSerialID" HeaderStyle-CssClass="hiddencol"
                                                                    ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                <asp:BoundField DataField="VoucherDetailID" HeaderText="SaleOrderDetailID" HeaderStyle-CssClass="hiddencol"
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
                                                                            runat="server" WebFunctionName="GetSerialNoDatawithRights" WebServiceName="SearchList"
                                                                            ItemSelectedJsFn="fnSerialNoselected();" TextOnChangeJSFn="fnSerialNochange();"
                                                                            DelayTime="250" ListHeight="170" MaxLength="50" UsrCtrlWidth="150"></usrctrl:SearchList>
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
                                                                <asp:TemplateField HeaderText="HidQuantity" HeaderStyle-CssClass="hiddencol" ItemStyle-CssClass="hiddencol">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="HidQuantity" runat="server" CssClass="txtbox" Width="75" MaxLength="50"></asp:TextBox>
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
                                                                            runat="server" />
                                                                    </td>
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
                                                <tr>
                                                    <td height="10"></td>
                                                </tr>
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
                                    <asp:GridView ID="grdSNOSummary" runat="server" AutoGenerateColumns="False" Width="325" BorderColor="Transparent" >
                                        <RowStyle CssClass="grd_content"></RowStyle>
                                        <Columns>
                                            <asp:BoundField DataField="VoucherSerialID" HeaderStyle-CssClass="hiddencol" HeaderText="SaleSerialID">
                                                <ItemStyle CssClass="hiddencol"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="VoucherDetailID" HeaderStyle-CssClass="hiddencol" HeaderText="SaleOrderDetailID">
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
                                                <ItemStyle CssClass="pad_width" Height="20"></ItemStyle>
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
                                            <asp:BoundField DataField="HidQuantity" HeaderStyle-CssClass="hiddencol" HeaderText="HidQuantity">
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
                                                    <asp:HiddenField ID="hidStockFlag" runat="Server" Value="1"></asp:HiddenField>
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
                        <td height="10"></td>
                    </tr>
                    <!--End Bottom-->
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
