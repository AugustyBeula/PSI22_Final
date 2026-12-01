<%@ Page Title="Sales Order Register New" Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_SalesOrderReg_DevEx.aspx.vb" Inherits="Reports_RP_SalesOrderReg_DevEx" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>

<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Header" Src="~/Usr_Ctrl/UsrCtrk_ItemSearchQuery_Stock_Property.ascx" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>

    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_SalesOrderReg_DevEx.js?v=1.7" type="text/javascript"></script>

    <!-- Redesign: same look as Reports/Rp_Quotation_Register.aspx (qsx header +
         cards, Quotation Followup grid skin).
         Original markup: RP_SalesOrderReg_DevEx.aspx.bak_predesign -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <style type="text/css">
        /* Reports get a horizontally scrolling content region, which pushes the
           sticky header down; the grids scroll inside their own card instead. */
        html.qsx-report #qsxContent { overflow: visible; }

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

        /* ── Header: Filter toggle + Export (as Quotation Register) ── */
        .qtn-app .qsx-header__right { flex-wrap: wrap; }
        .qtn-app .qrg-tools { display: flex; flex-wrap: wrap; align-items: center; gap: 8px; }
        .qtn-app .qrg-tools .lbl, .qtn-app .qrg-tools span {
            color: #e6f0fa !important; font-size: 12px !important; font-weight: 500;
            background: none !important; padding: 0 !important;
            width: auto !important; height: auto !important;
        }
        .qtn-app .qrg-tools select {
            height: 26px !important; min-width: 100px; padding: 0 8px; border: 0 !important;
            border-radius: 6px; background: #fff; color: #1d3b5a; font-size: 13px; width: auto !important;
        }
        .qtn-app .qrg-tools input[id$="btn_Export"] {
            height: 26px; padding: 0 16px; border: 0 !important; border-radius: 13px;
            background: #ffb547 !important; background-image: none !important; color: #2a1a00 !important;
            font-weight: 600; font-size: 13px; cursor: pointer; box-shadow: 0 1px 3px rgba(0,0,0,.2); width: auto !important;
        }
        .qtn-app .qrg-tools input[id$="btn_Export"]:hover { background: #ffc66e !important; }
        /* Filter on/off: plain checkbox + label */
        .qtn-app .qrg-filtertoggle {
            display: inline-flex; align-items: center; height: 26px;
            border: none !important; background: none !important; box-shadow: none !important;
            margin-right: 14px;
        }
        .qtn-app .qrg-filtertoggle span { display: inline-flex; align-items: center; gap: .4em; }
        .qtn-app .qrg-filtertoggle input[type="checkbox"] { margin: 0; accent-color: #ffb547; }
        .qtn-app .qrg-filtertoggle label { color: #fff !important; font-weight: 600; font-size: 12px; cursor: pointer; }

        /* ── Filter card. The script toggles these panels with display:table-cell,
           which would shrink them; show them as full-width blocks instead. ── */
        .qtn-app [id$="PnlDateFilter"]:not([style*="none"]),
        .qtn-app [id$="ItemGridPanel"]:not([style*="none"]),
        .qtn-app [id$="PnlMaster"]:not([style*="none"]),
        .qtn-app [id$="pnlDetailed"]:not([style*="none"]) { display: block !important; width: 100% !important; }
        .qtn-app .qsx-filtercard:not(:has([id$="PnlDateFilter"]:not([style*="none"]))) { display: none; }

        .qtn-app .qrg-fgrid {
            display: grid;
            grid-template-columns: repeat(4, max-content minmax(0, 220px));
            justify-content: center;
            align-items: center;
            gap: 10px 10px;
            padding: 4px 0;
        }
        .qtn-app .qrg-fgrid > .qs-label { text-align: right; padding-left: 14px; white-space: nowrap; }
        .qtn-app .qrg-fgrid table { border-collapse: collapse; }
        .qtn-app .qrg-fgrid table td { padding: 0; }
        .qtn-app .qrg-fgrid input.txtbox,
        .qtn-app .qrg-fgrid select { width: 100% !important; height: 26px; box-sizing: border-box; }
        .qtn-app .qrg-fgrid [id$="UpdatePanel"],
        .qtn-app .qrg-fgrid div[id*="Upl_lbl_Prefix"] { width: 100%; }
        .qtn-app .qrg-fgrid div[id*="Upl_lbl_Prefix"] table { width: 100%; }
        .qtn-app .qrg-date { display: flex; align-items: center; gap: 6px; }
        .qtn-app .qrg-date input.txtbox_date { flex: 1 1 auto; min-width: 0; width: 100% !important; height: 26px; padding: 0 8px; box-sizing: border-box; }
        .qtn-app .qrg-date button.btn { flex: 0 0 auto; width: 36px !important; height: 26px !important; padding: 0; }
        .qtn-app .qrg-cust table { width: 100% !important; }
        .qtn-app .qrg-cust input[id*="txtsearch"] { width: 100% !important; box-sizing: border-box; height: 26px; }
        .qtn-app .qrg-fgrid .lbl_chk { display: inline-flex; align-items: center; width: auto !important; }
        .qtn-app .qrg-fgrid .lbl_chk input { margin: 0 .4em 0 0; }
        .qtn-app .qrg-property { margin-top: 10px; }
        .qtn-app .qrg-property table.bor_table { max-width: 100%; }
        .qtn-app .qrg-actions { display: flex; justify-content: center; gap: 10px; margin-top: 12px; }
        .qtn-app .qrg-actions input[id$="btnSearch"],
        .qtn-app .qrg-actions input[id$="btnClear"] {
            height: 26px; min-width: 64px; width: auto !important; padding: 0 14px;
            font-weight: 600; color: #fff !important; border: none !important; border-radius: var(--qs-r-sm, 6px);
            background: var(--qs-grad-primary, #2563eb) !important;
        }
        .qtn-app .qrg-actions input[id$="btnClear"] {
            background: #fff !important; color: #2563eb !important; border: 1.5px solid #bfd3f6 !important;
        }
        .qtn-app .qrg-err { text-align: center; }
        .qtn-app .qrg-err span:empty { display: none; }

        /* ── Grid card ── */
        .qtn-app #qsxRepBody { padding: 8px 10px 10px; min-width: 0; overflow: hidden; }
        .qtn-app #qsxRepBody .qfu-grid { max-width: 100%; }
        .qtn-app .qrg-gridtools { margin-bottom: 8px; }
        .qtn-app .qrg-gridtools [class*="dxbButton"] {
            border: 1.5px solid #bfd3f6 !important; border-radius: 6px !important;
            background: #fff !important; background-image: none !important; color: #2563eb !important;
            font-weight: 600; font-size: 12px;
        }
        .qtn-app .qrg-gridtools [class*="dxbButton"] * { color: #2563eb !important; }

        /* ===== Grid skin: same as Quotation Followup / Quotation Register ===== */
        .qfu-grid { border: 1px solid #d6e2ee !important; border-radius: 8px; overflow: hidden; font-size: 13px; }
        .qfu-grid td[class*="dxgvHeader"] { background: #24598c !important; background-image: none !important; color: #fff !important;
                                   font-weight: 600; border-color: #3a6d9e !important; padding: 5px 6px !important; white-space: nowrap; }
        .qfu-grid td[class*="dxgvHeader"] a, .qfu-grid td[class*="dxgvHeader"] td { color: #fff !important; }
        .qfu-grid tr[class*="dxgvDataRow"] > td { padding: 3px 8px !important; line-height: 18px; border-color: #e3ebf3 !important; vertical-align: middle; }
        .qfu-grid tr[class*="dxgvDataRow"], .qfu-grid tr[class*="dxgvDataRow"] > td { background-color: #ffffff !important; }
        .qfu-grid tr[class*="dxgvDataRowAlt"], .qfu-grid tr[class*="dxgvDataRowAlt"] > td { background-color: #e8f1fb !important; }
        .qfu-grid tr[class*="dxgvFocusedRow"], .qfu-grid tr[class*="dxgvFocusedRow"] > td { background-color: #d3e5f8 !important; color: #10324f !important; }
        .qfu-grid tr[class*="dxgvDataRow"]:hover > td, .qfu-grid tr[class*="dxgvDataRowHover"] > td { background-color: #fff2d6 !important; }
        .qfu-grid tr[class*="dxgvDataRow"] a { color: #1d5fa0 !important; font-weight: 600; }
        .qfu-grid tr[class*="dxgvFilterRow"] > td { background: #eef4fa !important; padding: 2px 4px !important; }
        .qfu-grid tr[class*="dxgvFilterRow"] input { border: 1px solid #c9d7e5 !important; border-radius: 4px; height: 22px !important; }
        .qfu-grid [class*="dxgvGroupPanel"] { background: #f7fafd !important; color: #6b819a !important; font-style: italic; font-size: 12px;
                                   padding: 4px 10px !important; border-bottom: 1px solid #e1eaf3 !important; }
        .qfu-grid tr[class*="dxgvFooter"], .qfu-grid tr[class*="dxgvFooter"] > td { background: #1d4e7e !important; background-image: none !important; color: #fff !important;
                                   font-weight: 700; padding: 4px 8px !important; white-space: nowrap; }
        .qfu-grid [class*="dxgvPagerBottomPanel"], .qfu-grid [class*="dxgvPagerTopPanel"] { background: #f7fafd !important; border-top: 1px solid #e1eaf3 !important; padding: 2px 8px !important; }
        .qfu-grid [class*="dxgvFilterBar"] { background: #f7fafd !important; border-top: 1px solid #e1eaf3 !important; }
        .qfu-grid [class*="dxgvEmptyDataRow"] > td { background: #fff !important; color: #6b819a !important; }
        .qfu-grid ::-webkit-scrollbar { width: 11px; height: 11px; }
        .qfu-grid ::-webkit-scrollbar-thumb { background: #9bb7d3; border-radius: 6px; border: 2px solid #f2f6fa; }
        .qfu-grid ::-webkit-scrollbar-thumb:hover { background: #6f97bf; }
        .qfu-grid ::-webkit-scrollbar-track { background: #f2f6fa; }
    </style>
    <br />


    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/WebService/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>

    <div id="qsxFitRoot">
    <div class="qsx-page qtn-app">
        <%-- Blue page header. The Filter checkbox (was in the old title bar) and
             the Export controls (were at the bottom) live here. Kept outside
             UpdatePanelSecond so Export still does a full postback (file download). --%>
        <div class="qsx-header">
            <div class="qsx-header__left">
                <div class="qsx-header__icon">&#128203;</div>
                <div>
                    <div class="qs-title">Sales Order Register</div>
                    <div class="qs-subtitle">Sales / Reports</div>
                </div>
            </div>
            <div class="qsx-header__right">
                <div class="qrg-tools">
                    <asp:UpdatePanel ID="uplFilter" runat="server" UpdateMode="Conditional" RenderMode="Inline">
                        <ContentTemplate>
                            <span class="qrg-filtertoggle">
                                <asp:CheckBox ID="chkFilters" onclick="fnGetIfFilters()" runat="server" Text="Filter"
                                    TabIndex="1"></asp:CheckBox>
                            </span>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                    <asp:Label ID="lblEType" runat="server" Text="Export"></asp:Label>
                    <asp:DropDownList ID="cboExport" runat="server" Width="125" CssClass="txtbox" TabIndex="21">
                        <asp:ListItem Text="Pdf" Value="1"></asp:ListItem>
                        <asp:ListItem Text="Xls" Value="2"></asp:ListItem>
                    </asp:DropDownList>
                    <asp:Button ID="btn_Export" TabIndex="22" runat="server" CssClass="btn" Text="Export"></asp:Button>
                </div>
            </div>
        </div>

    <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
        <ContentTemplate>
            <table class="bor_table qsx-maintable" cellspacing="0" cellpadding="0" align="center" border="0" width="1500">
                <tbody>
                    <tr style="display: none;">
                        <td class="head">Sales Order Register New</td>
                    </tr>
                    <tr>
                        <td>
                            <asp:HiddenField ID="hidFinStartDate" runat="server" />
                            <asp:HiddenField ID="hidDefaultEndDate" runat="server" />
                            <asp:HiddenField ID="hidFinEndDate" runat="server" />
                            <asp:HiddenField ID="hidFromDte" runat="server" />
                            <asp:HiddenField ID="hidToDte" runat="server" />
                            <asp:HiddenField ID="hidCustomer" runat="server" />
                            <asp:HiddenField ID="hidCustomerID" runat="server" />
                            <asp:HiddenField ID="hidAgainstRefNo" runat="server" />
                            <asp:HiddenField ID="hidSuppRefNo" runat="server" />
                            <asp:HiddenField ID="hidSupplier" runat="server" />
                            <asp:HiddenField ID="hidSupplierID" runat="server" />
                            <asp:HiddenField ID="HidFinYear" runat="server" />
                            <asp:HiddenField ID="hidCurDate" runat="server" />
                            <asp:HiddenField ID="hidScreenwidth" runat="server" />
                            <asp:HiddenField ID="hidCustCheck" runat="server" />
                            <asp:HiddenField ID="hidCustCheckChanged" runat="server" />
                            <asp:HiddenField ID="hidSuppRefNoID" runat="server" />
                            <asp:HiddenField ID="hidTransactionType" runat="server" Value="-1" />
                            <asp:HiddenField ID="hiddetail" runat="server" />
                           <%-- <asp:HiddenField ID="hidrights" runat="server" />--%>
                        </td>
                    </tr>
                    <!--Filter-->
                    <tr>
                        <td>
                            <div class="qrg-err">
                                <asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg"></asp:Label>
                            </div>
                            <div class="qs-card qs-gap qsx-filtercard">
                                <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filter</div>
                                <div class="qs-card__body">
                            <asp:Panel ID="PnlDateFilter" runat="server">
                                <div class="qrg-fgrid">
                                    <%-- Row 1 --%>
                                    <span class="qs-label">V.No From</span>
                                    <div>
                                        <asp:UpdatePanel ID="Upl_lbl_PrefixFrom" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:TextBox Width="80" runat="server" ID="txtVoucherFrom" TabIndex="2" CssClass="txtbox"
                                                    MaxLength="50" onkeypress="return PrecessKeyNumeric(this,event)"></asp:TextBox>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                    <span class="qs-label">V.No To</span>
                                    <div>
                                        <asp:UpdatePanel ID="Upl_lbl_PrefixTo" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:TextBox runat="server" Width="80" ID="txtVoucherTo" TabIndex="3" CssClass="txtbox"
                                                    MaxLength="50" onkeypress="return PrecessKeyNumeric(this,event)"></asp:TextBox>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                    <span class="qs-label">Date From</span>
                                    <div class="qrg-date">
                                        <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" width="81"
                                            tabindex="4" maxlength="50" borderwidth="1px" type="text" readonly="readOnly" />
                                        <button id="btndtfrm" type="reset" causesvalidation="false" tabindex="5" class="btn" title="Pick date">&#128197;</button>
                                    </div>
                                    <span class="qs-label">Date To</span>
                                    <div class="qrg-date">
                                        <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50" width="81px"
                                            tabindex="6" enabled="false" class="txtbox_date" type="text" readonly="readOnly" />
                                        <button id="btnreqdt" type="reset" causesvalidation="false" tabindex="7" class="btn" title="Pick date">&#128197;</button>
                                    </div>
                                    <%-- Row 2 --%>
                                    <span class="qs-label">Due Date From</span>
                                    <div class="qrg-date">
                                        <input id="txtDueDateFrom" runat="server" class="txtbox_date" enabled="false" width="81"
                                            tabindex="8" maxlength="50" borderwidth="1px" type="text" readonly="readOnly" />
                                        <button id="btnDueDate" type="reset" causesvalidation="false" tabindex="9" class="btn" title="Pick date">&#128197;</button>
                                    </div>
                                    <span class="qs-label">Due Date To</span>
                                    <div class="qrg-date">
                                        <input id="txtDueDateTo" runat="server" borderwidth="1px" maxlength="50" width="81px"
                                            tabindex="10" enabled="false" class="txtbox_date" type="text" readonly="readOnly" />
                                        <button id="btnDueDateTo" type="reset" causesvalidation="false" tabindex="11" class="btn" title="Pick date">&#128197;</button>
                                    </div>
                                    <span class="qs-label">Customer</span>
                                    <div class="qrg-cust">
                                        <usrctrl:SearchList ID="usrctrlCustomer" runat="server" ValidateJsFn="fnCustomerValidate();"
                                            WebServiceName="SearchList" WebFunctionName="fnCustomers" ItemSelectedJsFn="fnCustomerSelected();"
                                            DelayTime="250" ListHeight="170" MaxLength="50" UsrCtrlWidth="275" TabIndex="12"></usrctrl:SearchList>
                                        <%-- <asp:HiddenField ID="hidCustomer" runat="server" />--%>
                                        <%-- <asp:TextBox ID="txtCustomer" runat="server" CssClass="txtbox"></asp:TextBox>--%>
                                    </div>
                                    <span class="qs-label">Against</span>
                                    <div>
                                        <asp:DropDownList ID="cboAgainst" runat="server" CssClass="txtbox" TabIndex="13">
                                            <asp:ListItem Value="-1">All</asp:ListItem>
                                            <asp:ListItem Value="1" Text="Direct"></asp:ListItem>
                                            <asp:ListItem Value="2" Text="Quotation"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <%-- Row 3 --%>
                                    <span class="qs-label">Status</span>
                                    <div>
                                        <asp:DropDownList runat="server" ID="cboStatus" CssClass="txtbox" TabIndex="14">
                                            <asp:ListItem Value="0">All</asp:ListItem>
                                            <asp:ListItem Value="1">Open</asp:ListItem>
                                            <asp:ListItem Value="2">Completed</asp:ListItem>
                                            <asp:ListItem Value="3">Short Closed</asp:ListItem>
                                            <asp:ListItem Value="4">Cancelled</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <span class="qs-label">Order By</span>
                                    <div>
                                        <asp:DropDownList ID="cboOrderBy" runat="server" CssClass="txtbox" TabIndex="15">
                                            <asp:ListItem Text="V.No" Value="-1"></asp:ListItem>
                                            <asp:ListItem Text="V.Date" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="Customer" Value="2"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <span class="qs-label">Sort By</span>
                                    <div>
                                        <asp:DropDownList ID="cboSortBy" runat="server" CssClass="txtbox" TabIndex="16">
                                            <asp:ListItem Text="Desc" Value="-1"></asp:ListItem>
                                            <asp:ListItem Text="Asc" Value="1"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <span></span>
                                    <div>
                                        <asp:CheckBox ID="Chkdetailed" runat="server" AutoPostBack="true" CssClass="lbl_chk"
                                            TabIndex="17" Text="Detailed" OnClick="fnchkchange();" />
                                    </div>
                                </div>
                                <div class="qrg-property">
                                            <asp:UpdatePanel ID="upnlproperty" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <asp:Panel ID="ItemGridPanel" runat="server">
                                                        <table border="0" cellpadding="0" cellspacing="0" width="800" class="bor_table" align="center">
                                                            <tr>
                                                                <td bgcolor="#9dc7f6" height="10"></td>
                                                            </tr>
                                                            <tr>
                                                                <td align="center">
                                                                    <usrctrl:Header ID="GRID" runat="server"></usrctrl:Header>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </asp:Panel>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                </div>
                                <div class="qrg-actions">
                                    <asp:Button runat="server" ID="btnSearch" CssClass="btn" Text="Search" Width="55"
                                        TabIndex="18"></asp:Button>
                                    <asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear" Width="55" TabIndex="19"
                                        OnClientClick="return fnctrlclear();"></asp:Button>
                                </div>
                            </asp:Panel>
                                </div>
                            </div>
                        </td>
                    </tr>
                    <!--End Filter-->
                    <!--Grid-->
                    <tr>
                        <td>
                            <div class="qs-card qs-gap">
                                <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Sales Orders</div>
                                <div class="qs-card__body" id="qsxRepBody">
                                    <div class="qrg-gridtools">
                            <dx:ASPxButton ID="buttonToggleCustomWindow" runat="server" Text="Show Customization Window"
                                AutoPostBack="false" TabIndex="20" ClientInstanceName="btnToggleCustomWindow">
                                <ClientSideEvents Click="function(s, e) {OnBtnToggleCustomWindowClick(s,e);}" />
                            </dx:ASPxButton>
                                    </div>
                                        <asp:UpdatePanel ID="upnlGridMast" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
                                            <ContentTemplate>
                                                <asp:Panel ID="PnlMaster" runat="server">

                                                    <dxwgv:ASPxGridView ID="Grd_SalesOrderMast" KeyFieldName="SaleOrderID" runat="server"
                                                        Width="100%" CssClass="qfu-grid" ClientInstanceName="Grd_SalesOrderMast">
                                                        <Settings ShowFilterBar="Visible" ShowFilterRow="True" ShowFilterRowMenu="True" ShowFooter="True" HorizontalScrollBarMode="Auto"
                                                            ShowHeaderFilterButton="True" ShowGroupPanel="True" />
                                                        <SettingsBehavior ColumnResizeMode="Control" EnableRowHotTrack="true" />
                                                        <Columns>
                                                            <dxwgv:GridViewDataColumn Caption="S.No" VisibleIndex="1" Width="40px" Settings-AllowSort="False" Settings-AllowAutoFilter="False" Settings-AllowHeaderFilter="False">
                                                                <Settings AllowSort="False" />
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="V.No" FieldName="No" Width="60" VisibleIndex="2">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                                <DataItemTemplate>
                                                                    <a href='../Sales/TN_Sales_Order.aspx?id=<%# Eval("SaleOrderID")%> &amp;FA_VFlag=1'
                                                                        target="_blank">
                                                                        <%#Eval("No")%>
                                                                    </a>
                                                                </DataItemTemplate>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataDateColumn Caption="V.Date" FieldName="Date" Width="100" Settings-AllowAutoFilter="False" Settings-AllowHeaderFilter="True" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy" VisibleIndex="3">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataDateColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Customer" FieldName="Customer" Width="280" VisibleIndex="4">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Cust Address" FieldName="Address" Width="280" VisibleIndex="5">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Cust City" FieldName="City" Width="150" VisibleIndex="6">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Cust Pincode" FieldName="Pincode" Width="150" VisibleIndex="7">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Against" FieldName="Against" Width="100" VisibleIndex="8">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataTextColumn Caption="Reference" FieldName="Reference" Width="150" VisibleIndex="9">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataTextColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Executive" FieldName="Executive" Width="150" VisibleIndex="10">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Delivery Address" FieldName="DeliveryAddress" Width="280" VisibleIndex="11">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Process Executive" FieldName="ProcessExecutive" Width="150" VisibleIndex="12">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Ideatec Incharge" FieldName="IdeatecIncharge" Width="150" VisibleIndex="13">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataDateColumn Caption="Due Date" FieldName="DueDate" Width="100" Settings-AllowAutoFilter="False" Settings-AllowHeaderFilter="True" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy" VisibleIndex="14">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataDateColumn>
                                                            <dxwgv:GridViewDataDateColumn Caption="FollowUp Date" FieldName="FollowupDate" Width="130" Settings-AllowAutoFilter="False" Settings-AllowHeaderFilter="True" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy" VisibleIndex="15">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataDateColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Payment Terms" FieldName="PaymentTerms" Width="125" VisibleIndex="16">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Is Approved" FieldName="IsApproved" Width="100" VisibleIndex="17">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataDateColumn Caption="Approved Date" FieldName="ApprovedDate" Width="130" Settings-AllowAutoFilter="False" Settings-AllowHeaderFilter="True" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy" VisibleIndex="18">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataDateColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Approved By" FieldName="ApprovedBy" Width="200" VisibleIndex="19">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Total Qty" FieldName="TotalQuantity" Width="100" VisibleIndex="20">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Right">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Total Amount" FieldName="TotalAmount" Width="120" VisibleIndex="21">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Right">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Total Tax Amount" FieldName="TotalTaxAmount" Width="135" VisibleIndex="22">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Right">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Total Other Amount" FieldName="TotalOtherAmount" Width="145" VisibleIndex="23">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Right">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Grand Total Amount" FieldName="GrandTotalAmount" Width="155" VisibleIndex="24">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Right">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Remarks" FieldName="Remarks" Width="310" VisibleIndex="25">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Status" FieldName="Status" Width="130" VisibleIndex="26">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                        </Columns>
                                                        <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True"
                                                            ShowGroupPanel="True" ShowHeaderFilterButton="True" />
                                                        <SettingsBehavior ColumnResizeMode="Control" EnableRowHotTrack="true" />
                                                        <ClientSideEvents CustomizationWindowCloseUp="OnCustomizationWindowCloseUp" />
                                                        <Settings ShowHeaderFilterButton="true" />
                                                        <settingscustomizationwindow enabled="True" />
                                                        <SettingsPager AllButton-Visible="true" PrevPageButton-Visible="true" PageSize="20" NextPageButton-Visible="true">
                                                            <PageSizeItemSettings Visible="true" Items="10, 20, 50, 100" ShowAllItem="true" />
                                                        </SettingsPager>
                                                        <TotalSummary>
                                                            <dxwgv:ASPxSummaryItem DisplayFormat="Grand Total : " FieldName="ApprovedBy" ShowInColumn="Approved By"
                                                                ShowInGroupFooterColumn="true" SummaryType="Count" />
                                                            <dxwgv:ASPxSummaryItem DisplayFormat="{0}" FieldName="TotalQuantity" ShowInColumn="Total Qty"
                                                                ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                            <dxwgv:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="TotalAmount" ShowInColumn="Total Amount"
                                                                ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                            <dxwgv:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="TotalTaxAmount" ShowInColumn="Total Tax Amount"
                                                                ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                            <dxwgv:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="TotalOtherAmount" ShowInColumn="Total Other Amount"
                                                                ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                            <dxwgv:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="GrandTotalAmount" ShowInColumn="Grand Total Amount"
                                                                ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                        </TotalSummary>
                                                        <Styles>
                                                            <Header Font-Bold="True" ForeColor="White" Wrap="False"></Header>
                                                            <AlternatingRow Enabled="True"></AlternatingRow>
                                                            <Cell Wrap="True"></Cell>
                                                            <Footer Font-Bold="true" ForeColor="White" HorizontalAlign="Right"></Footer>
                                                        </Styles>
                                                    </dxwgv:ASPxGridView>
                                                </asp:Panel>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                        <asp:UpdatePanel ID="upnlGridDet" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">

                                            <ContentTemplate>
                                                <asp:Panel ID="pnlDetailed" runat="server">
                                                    <dxwgv:ASPxGridView ID="Grd_SalesOrderDet" KeyFieldName="SaleOrderID" runat="server"
                                                        Width="100%" CssClass="qfu-grid" ClientInstanceName="Grd_SalesOrderDet">
                                                        <Settings ShowFilterBar="Visible" ShowFilterRow="True" ShowFilterRowMenu="True" ShowFooter="True" HorizontalScrollBarMode="Auto"
                                                            ShowHeaderFilterButton="True" ShowGroupPanel="True" />
                                                        <SettingsBehavior ColumnResizeMode="Control" EnableRowHotTrack="true" />

                                                        <Columns>

                                                            <dxwgv:GridViewDataColumn Caption="S.No" VisibleIndex="1" Width="40px" Settings-AllowSort="False" Settings-AllowAutoFilter="False" Settings-AllowHeaderFilter="False">
                                                                <Settings AllowSort="False" />
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="V.No" FieldName="VNo" Width="60" VisibleIndex="2">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                                <DataItemTemplate>
                                                                    <a href='../Sales/TN_Sales_Order.aspx?id=<%# Eval("SaleOrderID")%> &amp;FA_VFlag=1'
                                                                        target="_blank">
                                                                        <%#Eval("VNo")%>
                                                                    </a>
                                                                </DataItemTemplate>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataDateColumn Caption="V.Date" FieldName="Date" Width="100" Settings-AllowAutoFilter="False" Settings-AllowHeaderFilter="True" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy" VisibleIndex="3">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataDateColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Customer" FieldName="Customer" Width="280" VisibleIndex="4">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Cust Address" FieldName="Address" Width="280" VisibleIndex="5">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Cust City" FieldName="City" Width="150" VisibleIndex="6">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Cust Pincode" FieldName="Pincode" Width="150" VisibleIndex="7">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Against" FieldName="Against" Width="100" VisibleIndex="8">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataTextColumn Caption="Reference" FieldName="Reference" Width="150" VisibleIndex="9">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataTextColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Executive" FieldName="Executive" Width="150" VisibleIndex="10">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Delivery Address" FieldName="DeliveryAddress" Width="280" VisibleIndex="11">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Process Executive" FieldName="ProcessExecutive" Width="150" VisibleIndex="12">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Ideatec Incharge" FieldName="IdeatecIncharge" Width="150" VisibleIndex="13">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataDateColumn Caption="Due Date" FieldName="DueDate" Width="100" Settings-AllowAutoFilter="False" Settings-AllowHeaderFilter="True" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy" VisibleIndex="14">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataDateColumn>
                                                            <dxwgv:GridViewDataDateColumn Caption="FollowUp Date" FieldName="FollowupDate" Width="130" Settings-AllowAutoFilter="False" Settings-AllowHeaderFilter="True" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy" VisibleIndex="15">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataDateColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Payment Terms" FieldName="PaymentTerms" Width="125" VisibleIndex="16">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Is Approved" FieldName="IsApproved" Width="100" VisibleIndex="17">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataDateColumn Caption="Approved Date" FieldName="ApprovedDate" Width="130" Settings-AllowAutoFilter="False" Settings-AllowHeaderFilter="True" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy" VisibleIndex="18">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataDateColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Approved By" FieldName="ApprovedBy" Width="200" VisibleIndex="19">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>

                                                            <dxwgv:GridViewDataColumn Caption="Q No" FieldName="QuotationNo" Width="100" VisibleIndex="20">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                                <DataItemTemplate>
                                                                    <a href='../Sales/TN_Quotation.aspx?id=<%# Eval("QuotationID")%> &amp;FA_VFlag=1'
                                                                        target="_blank">
                                                                        <%#Eval("QuotationNo")%>
                                                                    </a>
                                                                </DataItemTemplate>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Part No" FieldName="ItemCode" Width="100" VisibleIndex="21">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Item" FieldName="ItemName" Width="180" VisibleIndex="22">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Item Description" FieldName="ItemDescription" Width="140" VisibleIndex="23">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="UOM" FieldName="UOM" Width="80" VisibleIndex="24">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Tax" FieldName="Tax" Width="80" VisibleIndex="25">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Dis %" FieldName="Dis%" Width="80" VisibleIndex="26">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Qty" FieldName="Quantity" Width="80" VisibleIndex="27">
                                                                <HeaderStyle HorizontalAlign="Center" />

                                                                <CellStyle HorizontalAlign="Right">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Rate" FieldName="Rate" Width="100" VisibleIndex="28">
                                                                <HeaderStyle HorizontalAlign="Center" />

                                                                <CellStyle HorizontalAlign="Right">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Item Amount" FieldName="Amount" Width="120" VisibleIndex="29">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Right">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Tax Amount" FieldName="TaxAmount" Width="120" VisibleIndex="30">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Right">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Other Amount" FieldName="OtherAmount" Width="120" VisibleIndex="31">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Right">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Total Qty" FieldName="TotalQuantity" Width="120" VisibleIndex="32">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Right">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Total Amount" FieldName="TotalAmount" Width="135" VisibleIndex="33">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Right">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                             <dxwgv:GridViewDataColumn Caption="Total Tax Amount" FieldName="TotalTaxAmount" Width="145" VisibleIndex="34">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Right">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                             <dxwgv:GridViewDataColumn Caption="Total Other Amount" FieldName="TotalOtherAmount" Width="155" VisibleIndex="35">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Right">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                             <dxwgv:GridViewDataColumn Caption="Grand Total Amount" FieldName="GrandTotalAmount" Width="155" VisibleIndex="36">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Right">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Remarks" FieldName="Remarks" Width="310" VisibleIndex="37">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Status" FieldName="Status" Width="140" VisibleIndex="38">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                        </Columns>
                                                        <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True"
                                                            ShowGroupPanel="True" ShowHeaderFilterButton="True" />
                                                        <SettingsBehavior ColumnResizeMode="Control" EnableRowHotTrack="true" />
                                                        <ClientSideEvents CustomizationWindowCloseUp="OnCustomizationWindowCloseUp" />
                                                        <Settings ShowHeaderFilterButton="true" />
                                                        <settingscustomizationwindow enabled="True" />
                                                        <SettingsPager AllButton-Visible="true" PrevPageButton-Visible="true" PageSize="20" NextPageButton-Visible="true">
                                                            <PageSizeItemSettings Visible="true" Items="10, 20, 50, 100" ShowAllItem="true" />
                                                        </SettingsPager>
                                                        <TotalSummary>
                                                            <dxwgv:ASPxSummaryItem DisplayFormat="Grand Total : " FieldName="ItemDescription" ShowInColumn="Item Description"
                                                                ShowInGroupFooterColumn="true" SummaryType="Count" />
                                                            <dxwgv:ASPxSummaryItem DisplayFormat="{0}" FieldName="Quantity" ShowInColumn="Qty"
                                                                ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                            <dxwgv:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="Amount" ShowInColumn="Item Amount"
                                                                ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                            <dxwgv:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="TaxAmount" ShowInColumn="Tax Amount"
                                                                ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                            <dxwgv:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="OtherAmount" ShowInColumn="Other Amount"
                                                                ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                            <dxwgv:ASPxSummaryItem DisplayFormat="{0}" FieldName="TotalQuantity" ShowInColumn="Total Qty"
                                                                ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                            <dxwgv:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="TotalAmount" ShowInColumn="Total Amount"
                                                                ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                            <dxwgv:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="TotalTaxAmount" ShowInColumn="Total Tax Amount"
                                                                ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                            <dxwgv:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="TotalOtherAmount" ShowInColumn="Total Other Amount"
                                                                ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                            <dxwgv:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="GrandTotalAmount" ShowInColumn="Grand Total Amount"
                                                                ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                        </TotalSummary>
                                                        <Styles>
                                                            <Header Font-Bold="True" ForeColor="White" Wrap="False"></Header>
                                                            <AlternatingRow Enabled="True"></AlternatingRow>
                                                            <Cell Wrap="True"></Cell>
                                                            <Footer Font-Bold="true" ForeColor="White" HorizontalAlign="Right"></Footer>
                                                        </Styles>
                                                    </dxwgv:ASPxGridView>
                                                </asp:Panel>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                </div>
                            </div>
                        </td>
                    </tr>
                    <!--End Grid-->
                </tbody>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
    <center>
        <table>
            <tr>
                <td>
                    <asp:UpdateProgress ID="udpMsg" runat="server" AssociatedUpdatePanelID="UpdatePanelSecond">
                        <ProgressTemplate>
                            <div id="progressBackgroundFilter">
                            </div>
                            <div id="processMessage">
                                Loading&#8230;<br />
                                <br />
                                <img src="../images/Progress.gif" alt="" id="Progress" /></div>
                            &nbsp;
                        </ProgressTemplate>
                    </asp:UpdateProgress>
                </td>
            </tr>
        </table>
    </center>
    <dx:ASPxGridViewExporter ID="gvExport_SalesOrder" TopMargin="19" LeftMargin="19"
        RightMargin="19" BottomMargin="19" runat="server">
        <PageHeader>
            <Font Size="Smaller"></Font>
        </PageHeader>
        <PageFooter>
            <Font Size="Smaller"></Font>
        </PageFooter>
    </dx:ASPxGridViewExporter>
    </div></div><%-- /qsx-page /qsxFitRoot --%>


</asp:Content>
