<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="RP_Quotation_Register.aspx.vb" Inherits="Reports_RP_Quotation_Register"
    Title="Quotation Register Report" %>

<%@ Register Assembly="DevExpress.Web.v19.2" Namespace="DevExpress.Web"
    TagPrefix="dxe" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxtc" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxw" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />
    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>

    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>

    <script language='javascript' src="../js/Rp_Quotation.js" type="text/javascript"></script>

    <!-- Redesign: page chrome as the other redesigned forms (qsx header + cards),
         grid skin as Reports/RP_Quotation_FollowUp_InHand.aspx.
         Original markup: Rp_Quotation_Register.aspx.bak_predesign -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <style type="text/css">
        .wraptext{
            width:50px;
                word-break:break-all;
        }

        /* Reports get a horizontally scrolling content region (html.qsx-report
           #qsxContent). That makes #qsxContent the sticky header's scroll box, so
           the header was pushed down by the app-bar height (the big gap above it).
           This grid scrolls inside its own card, so the region can stay visible
           and the header freezes under the menu exactly as on Quotation. */
        html.qsx-report body #qsxContent { overflow: visible !important; }
        .qtn-app #qsxRepBody .qfu-grid { max-width: 100%; }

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

        /* ── Header: Export Option / Export Type / Export (as on Quotation Followup) ── */
        .qtn-app .qsx-header__right { flex-wrap: wrap; }
        .qtn-app .qrg-tools { display: flex; flex-wrap: wrap; align-items: center; gap: 8px; }
        .qtn-app .qrg-tools .lbl, .qtn-app .qrg-tools span {
            color: #e6f0fa !important; font-size: 12px !important; font-weight: 500;
            background: none !important; padding: 0 !important;
        }
        .qtn-app .qrg-tools select {
            height: 26px !important; min-width: 120px; padding: 0 8px; border: 0 !important;
            border-radius: 6px; background: #fff; color: #1d3b5a; font-size: 13px; width: auto !important;
        }
        .qtn-app .qrg-tools input[id$="btn_export"] {
            height: 26px; padding: 0 16px; border: 0 !important; border-radius: 13px;
            background: #ffb547 !important; background-image: none !important; color: #2a1a00 !important;
            font-weight: 600; font-size: 13px; cursor: pointer; box-shadow: 0 1px 3px rgba(0,0,0,.2); width: auto !important;
        }
        .qtn-app .qrg-tools input[id$="btn_export"]:hover { background: #ffc66e !important; }

        /* ── Filter strip: Date From / To, Customer, Search / Clear on one line ── */
        .qtn-app .qrg-filter {
            display: flex; flex-wrap: wrap; align-items: center; justify-content: center;
            gap: 10px 22px; padding: 4px 0;
        }
        .qtn-app .qrg-f { display: inline-flex; align-items: center; gap: 8px; }
        .qtn-app .qrg-f .qs-label { white-space: nowrap; }
        .qtn-app .qrg-filter input.txtbox_date {
            width: 130px !important; height: 26px; padding: 0 8px; box-sizing: border-box;
        }
        .qtn-app .qrg-filter button.btn { height: 26px; min-width: 36px; padding: 0 8px; }
        .qtn-app .qrg-filter .qrg-cust { width: 320px; max-width: 100%; }
        .qtn-app .qrg-filter .qrg-cust table { width: 100% !important; }
        .qtn-app .qrg-filter .qrg-cust input[id*="txtsearch"] { width: 100% !important; box-sizing: border-box; height: 26px; }
        .qtn-app .qrg-filter input[id$="btnSearch"],
        .qtn-app .qrg-filter input[id$="btnClear"] {
            height: 26px; min-width: 64px; width: auto !important; padding: 0 14px;
            font-weight: 600; color: #fff !important; border: none !important; border-radius: var(--qs-r-sm, 6px);
            background: var(--qs-grad-primary, #2563eb) !important;
        }
        .qtn-app .qrg-filter input[id$="btnClear"] {
            background: #fff !important; color: #2563eb !important; border: 1.5px solid #bfd3f6 !important;
        }
        .qtn-app .qrg-err { text-align: center; }
        .qtn-app .qrg-err span:empty { display: none; }

        /* ── Grid card: grid fills the card and scrolls sideways inside it ── */
        .qtn-app #qsxRepBody { padding: 8px 10px 10px; min-width: 0; overflow: hidden; }

        /* ===== Grid skin: same as Quotation Followup (qfu-grid) ===== */
        .qfu-grid { border: 1px solid #d6e2ee !important; border-radius: 8px; overflow: hidden; font-size: 13px; }
        /* Web.config sets DevExpress theme "PlasticBlue", so class names carry a
           suffix (dxgvHeader_PlasticBlue …). Use [class*=] selectors. */
        .qfu-grid td[class*="dxgvHeader"] { background: #24598c !important; background-image: none !important; color: #fff !important;
                                   font-weight: 600; border-color: #3a6d9e !important; padding: 5px 6px !important; white-space: nowrap; }
        .qfu-grid td[class*="dxgvHeader"] a, .qfu-grid td[class*="dxgvHeader"] td { color: #fff !important; }
        .qfu-grid tr[class*="dxgvDataRow"] > td { padding: 3px 8px !important; line-height: 18px; border-color: #e3ebf3 !important; vertical-align: middle; }
        .qfu-grid tr[class*="dxgvDataRow"], .qfu-grid tr[class*="dxgvDataRow"] > td { background-color: #ffffff !important; }
        .qfu-grid tr[class*="dxgvDataRowAlt"], .qfu-grid tr[class*="dxgvDataRowAlt"] > td { background-color: #e8f1fb !important; }
        .qfu-grid tr[class*="dxgvFocusedRow"], .qfu-grid tr[class*="dxgvFocusedRow"] > td { background-color: #d3e5f8 !important; color: #10324f !important; }
        .qfu-grid tr[class*="dxgvDataRow"]:hover > td, .qfu-grid tr[class*="dxgvDataRowHover"] > td { background-color: #fff2d6 !important; }
        .qfu-grid tr[class*="dxgvFilterRow"] > td { background: #eef4fa !important; padding: 2px 4px !important; }
        .qfu-grid tr[class*="dxgvFilterRow"] input { border: 1px solid #c9d7e5 !important; border-radius: 4px; height: 22px !important; }
        .qfu-grid [class*="dxgvGroupPanel"] { background: #f7fafd !important; color: #6b819a !important; font-style: italic; font-size: 12px;
                                   padding: 4px 10px !important; border-bottom: 1px solid #e1eaf3 !important; }
        .qfu-grid tr[class*="dxgvFooter"], .qfu-grid tr[class*="dxgvFooter"] > td { background: #1d4e7e !important; background-image: none !important; color: #fff !important;
                                   font-weight: 700; padding: 4px 8px !important; white-space: nowrap; }
        .qfu-grid [class*="dxgvPagerBottomPanel"], .qfu-grid [class*="dxgvPagerTopPanel"] { background: #f7fafd !important; border-top: 1px solid #e1eaf3 !important; padding: 2px 8px !important; }
        .qfu-grid [class*="dxgvFilterBar"] { background: #f7fafd !important; border-top: 1px solid #e1eaf3 !important; }
        .qfu-grid td[class*="dxgvDetailCell"] { background: #f9fbfe !important; padding: 10px !important; }
        /* Detail-row tabs (Item Details / Tax / Other Charges): same blues as the
           grid — inactive light blue pill, active dark blue, no dark strip line. */
        .qfu-grid [class*="dxtc-strip"],
        .qfu-grid [class*="dxtc-strip"] > li { background: transparent !important; border: none !important; }
        .qfu-grid [class*="dxtc-tab"]:not([class*="dxtc-tabs"]),
        .qfu-grid [class*="dxtcTab"] {
            background: #e8f1fb !important; background-image: none !important;
            border: 1px solid #c9dcf0 !important; border-bottom: none !important;
            border-radius: 6px 6px 0 0 !important;
            margin-right: 4px !important;
        }
        .qfu-grid [class*="dxtc-tab"]:not([class*="dxtc-tabs"]) a,
        .qfu-grid [class*="dxtc-tab"]:not([class*="dxtc-tabs"]) span,
        .qfu-grid [class*="dxtcTab"] a, .qfu-grid [class*="dxtcTab"] span {
            color: #1d4e7e !important; font-weight: 600; text-decoration: none !important;
        }
        .qfu-grid [class*="dxtc-tabHover"], .qfu-grid [class*="dxtcTabHover"] {
            background: #d3e5f8 !important;
        }
        .qfu-grid [class*="dxtc-activeTab"][class][class], .qfu-grid [class*="dxtcActiveTab"][class][class] {
            background: #24598c !important; background-image: none !important;
            border-color: #24598c !important;
        }
        .qfu-grid [class*="dxtc-activeTab"][class][class] a, .qfu-grid [class*="dxtc-activeTab"][class][class] span,
        .qfu-grid [class*="dxtcActiveTab"][class][class] a, .qfu-grid [class*="dxtcActiveTab"][class][class] span { color: #fff !important; }
        .qfu-grid [class*="dxtc-content"], .qfu-grid [class*="dxtcContent"] {
            background: #fff !important; background-image: none !important;
            border: 1px solid #d6e2ee !important; border-top: 2px solid #24598c !important;
            border-radius: 0 8px 8px 8px !important;
        }
        .qfu-grid [class*="dxtc-leftIndent"], .qfu-grid [class*="dxtc-rightIndent"],
        .qfu-grid [class*="dxtc-spacer"] { background: transparent !important; border: none !important; }

        .qfu-grid ::-webkit-scrollbar { width: 11px; height: 11px; }
        .qfu-grid ::-webkit-scrollbar-thumb { background: #9bb7d3; border-radius: 6px; border: 2px solid #f2f6fa; }
        .qfu-grid ::-webkit-scrollbar-thumb:hover { background: #6f97bf; }
        .qfu-grid ::-webkit-scrollbar-track { background: #f2f6fa; }
    </style>
    <asp:ScriptManager runat="server">
        <Services>
            <asp:ServiceReference Path="../WebService/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>

    <div id="qsxFitRoot">
    <div class="qsx-page qtn-app">
        <div class="qsx-header">
            <div class="qsx-header__left">
                <div class="qsx-header__icon">&#128203;</div>
                <div>
                    <div class="qs-title">Quotation Register</div>
                    <div class="qs-subtitle">Sales / Reports</div>
                </div>
            </div>
            <div class="qsx-header__right">
                <div class="qrg-tools">
                    <asp:Label ID="lblEMode" runat="server" Text="Export Option"></asp:Label>
                    <asp:DropDownList ID="cboEMode" runat="server" Width="120" CssClass="txtbox" TabIndex="8">
                        <asp:ListItem Value="0">Master</asp:ListItem>
                        <asp:ListItem Value="1">Master &amp; Detail</asp:ListItem>
                    </asp:DropDownList>
                    <asp:Label ID="lblEType" runat="server" Text="Export Type"></asp:Label>
                    <asp:DropDownList ID="cboExport" runat="server" CssClass="txtbox" Width="85" TabIndex="9">
                        <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                        <asp:ListItem Text="Csv" Value="1"></asp:ListItem>
                        <asp:ListItem Text="Pdf" Value="2"></asp:ListItem>
                        <asp:ListItem Text="Xls" Value="3"></asp:ListItem>
                        <asp:ListItem Text="Rtf" Value="4"></asp:ListItem>
                    </asp:DropDownList>
                    <asp:Button ID="btn_export" runat="server" Text="Export" CssClass="btn" TabIndex="10"
                        OnClientClick="return fnExport();" />
                </div>
            </div>
        </div>

    <table border="0" cellpadding="0" cellspacing="0" width="900" align="center" class="bor_table qsx-maintable">
        <tr style="display: none;">
            <td class="head">Quotation Report</td>
        </tr>
        <tr>
            <td>
                <asp:HiddenField ID="hidFinStartDate" runat="server" />
                <asp:HiddenField ID="hidDefaultEndDate" runat="server" />
                <asp:HiddenField ID="hidFinEndDate" runat="server" />
                <asp:HiddenField ID="hidCurrDt" runat="server" />
                <asp:HiddenField ID="hidFromDte" runat="server" />
                <asp:HiddenField ID="hidToDte" runat="server" />
                <asp:HiddenField ID="hidcustomerid" runat="server"></asp:HiddenField>
                <asp:HiddenField ID="hidcustomer" runat="server"></asp:HiddenField>
            </td>
        </tr>
        <!--Top-->
        <tr>
            <td>
                <div class="qs-card qs-gap">
                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filter</div>
                    <div class="qs-card__body">
                        <div class="qrg-filter">
                            <div class="qrg-f">
                                <span class="qs-label">Date From</span>
                                <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" width="81px"
                                    maxlength="50" borderwidth="1px" type="text" readonly="readOnly" tabindex="1" />
                                <button id="btndtfrm" value="..." type="reset" causesvalidation="false" class="btn"
                                    tabindex="2" title="Pick date">&#128197;</button>
                            </div>
                            <div class="qrg-f">
                                <span class="qs-label">To</span>
                                <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50" width="81px"
                                    enabled="false" class="txtbox_date" type="text" readonly="readOnly" tabindex="3" />
                                <button class="btn" id="btnreqdt" type="reset" value="..." causesvalidation="false"
                                    tabindex="4" title="Pick date">&#128197;</button>
                            </div>
                            <div class="qrg-f">
                                <span class="qs-label">Customer</span>
                                <div class="qrg-cust">
                                    <usrctrl:SearchList ID="usrctrlCustomer" runat="server" MaxLength="50" UsrCtrlWidth="264"
                                        ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnCustomerSelected();" ValidateJsFn="ValidateCustomer();" WebServiceName="SearchList"
                                        WebFunctionName="GetCustNewData" UsrCtrlListWidth="450" TabIndex="5"></usrctrl:SearchList>
                                </div>
                            </div>
                            <div class="qrg-f">
                                <asp:Button runat="server" ID="btnSearch" CssClass="btn" Text="Search" Width="55"
                                    TabIndex="6" OnClientClick="return fnDatevalidate();"></asp:Button>
                                <asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear" Width="55" TabIndex="7" OnClick="btnClear_Click" OnClientClick="clearAll();"></asp:Button>
                            </div>
                        </div>
                        <div class="qrg-err">
                            <asp:Label ID="lblErrMsg" runat="server"></asp:Label>
                        </div>
                    </div>
                </div>
            </td>
        </tr>
        <!--End Top-->
        <!--Report-->
        <tr>
            <td>
                <div class="qs-card qs-gap">
                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Quotations</div>
                    <div class="qs-card__body" id="qsxRepBody">
                            <dxwgv:ASPxGridView ID="gv_Quotation" AutoGenerateColumns="false" runat="server"
                                KeyFieldName="QuotationID" DataSourceID="SqlDS_Quotation" Width="100%" CssClass="qfu-grid">
                                <Columns>
                                    <dxwgv:GridViewDataColumn Caption="S.No" Width="35Px" VisibleIndex="1">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="V.No" FieldName="VNo" Width="50Px" VisibleIndex="2">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataDateColumn Caption="Date" FieldName="Date" Width="100Px" VisibleIndex="3"
                                        PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy" Settings-AllowAutoFilter="False">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataDateColumn>
                                    <dxwgv:GridViewDataColumn Caption="Customer Name" FieldName="CustomerName" Width="300Px"
                                        VisibleIndex="4">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Reference" FieldName="Reference" Width="220Px"
                                        VisibleIndex="5">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left" CssClass="wraptext">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Cust Reference" FieldName="CustomerReference"
                                        Width="300Px" VisibleIndex="6">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Validity" FieldName="Validity" Width="100Px" VisibleIndex="7">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Remarks" FieldName="Remarks" Width="310Px" VisibleIndex="8">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Total Qty" FieldName="TotalQuantity"
                                        Width="100Px" VisibleIndex="9">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Right">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Total Amt" FieldName="TotalAmount"
                                        Width="150Px" VisibleIndex="10">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Right">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Total Tax Amt" FieldName="TotalTaxAmount"
                                        Width="150Px" VisibleIndex="11">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Right">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Total Other Amt" FieldName="TotalOtherAmount"
                                        Width="150Px" VisibleIndex="12">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Right">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Grand Total Amt" FieldName="GrandTotalAmount"
                                        Width="150Px" VisibleIndex="13">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Right">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                </Columns>
                                <Templates>
                                    <DetailRow>
                                        <dxtc:ASPxPageControl ID="pclJobCardDet" runat="server">
                                            <TabPages>
                                                <dxtc:TabPage Text="Item Details">
                                                    <ContentCollection>
                                                        <dxw:ContentControl runat="server">
                                                            <dxwgv:ASPxGridView ID="gv_QuotationItem" AutoGenerateColumns="false" runat="server"
                                                                DataSourceID="SqlDS_QuotationItem" OnBeforePerformDataSelect="sb_QuotationItem"
                                                                Width="750px" OnCustomColumnDisplayText="gv_Quotation_CustomColumnDisplayTextDetailedItem">
                                                                <Columns>
                                                                    <dxwgv:GridViewDataColumn Caption="Part Number" FieldName="PartNumber" Width="120Px"
                                                                        VisibleIndex="1">
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn Caption="Item Name" FieldName="ItemName" Width="500Px"
                                                                        VisibleIndex="2">
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn Caption="UOM" FieldName="UOM" Width="50Px" VisibleIndex="3">
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn Caption="Tax" FieldName="Tax" Width="50Px" VisibleIndex="3">
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn Caption="Rate" FieldName="Rate" Width="80Px" VisibleIndex="4">
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Right">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn Caption="Qty" FieldName="Quantity" Width="80Px" VisibleIndex="5">
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Right">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn Caption="Amount" FieldName="Amount" Width="150Px" VisibleIndex="6">

                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Right">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                </Columns>
                                                                <SettingsBehavior ColumnResizeMode="Control" />
                                                            </dxwgv:ASPxGridView>
                                                        </dxw:ContentControl>
                                                    </ContentCollection>
                                                </dxtc:TabPage>
                                                <dxtc:TabPage Text="Tax">
                                                    <ContentCollection>
                                                        <dxw:ContentControl runat="server">
                                                            <dxwgv:ASPxGridView ID="gv_QuotationTax" AutoGenerateColumns="false" runat="server"
                                                                DataSourceID="SqlDS_QuotationTax" OnBeforePerformDataSelect="sb_QuotationTax"
                                                                OnCustomColumnDisplayText="gv_Quotation_CustomColumnDisplayTextTax" Width="400px">
                                                                <Columns>
                                                                    <dxwgv:GridViewDataColumn Caption="TaxType" FieldName="TaxType" Width="50Px"
                                                                        VisibleIndex="1">
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn Caption="Ass.Value" FieldName="Ass.Value" Width="100Px" VisibleIndex="2">
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Right">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn Caption="Tax" FieldName="Tax" Width="50Px" VisibleIndex="2">
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Right">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn Caption="Amount" FieldName="Amount" Width="100Px" VisibleIndex="2">
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Right">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                </Columns>
                                                                <SettingsBehavior ColumnResizeMode="Control" />
                                                            </dxwgv:ASPxGridView>
                                                        </dxw:ContentControl>
                                                    </ContentCollection>
                                                </dxtc:TabPage>
                                                <dxtc:TabPage Text="Other Charges">
                                                    <ContentCollection>
                                                        <dxw:ContentControl runat="server">
                                                            <dxwgv:ASPxGridView ID="gv_QuotationOtherCharge" AutoGenerateColumns="false" runat="server"
                                                                DataSourceID="SqlDS_QuotationOC" OnBeforePerformDataSelect="sb_QuotationOtherCharge"
                                                                OnCustomColumnDisplayText="gv_Quotation_CustomColumnDisplayTextOther" Width="400px">
                                                                <Columns>
                                                                    <dxwgv:GridViewDataColumn Caption="Other Charge Name" FieldName="OtherCharges" Width="300Px"
                                                                        VisibleIndex="1">
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn Caption="Tax" FieldName="Tax" Width="50Px" VisibleIndex="3">
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn Caption="Amount" FieldName="OtherAmount" Width="150Px" VisibleIndex="2">
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Right">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn Caption="Tax Amount" FieldName="TaxAmount" Width="150Px" VisibleIndex="2">
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Right">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                </Columns>
                                                                <SettingsBehavior ColumnResizeMode="Control" />
                                                            </dxwgv:ASPxGridView>
                                                        </dxw:ContentControl>
                                                    </ContentCollection>
                                                </dxtc:TabPage>
                                            </TabPages>
                                        </dxtc:ASPxPageControl>
                                    </DetailRow>
                                </Templates>
                                <Settings ShowFilterRow="true" ShowGroupPanel="true" ShowFilterRowMenu="true" ShowFooter="true"
                                    ShowFilterBar="Visible" ShowHeaderFilterButton="true" HorizontalScrollBarMode="Auto" />
                                <SettingsBehavior ColumnResizeMode="Control" EnableRowHotTrack="true" />
                                <SettingsPager AllButton-Visible="true" PrevPageButton-Visible="true" PageSize="20" NextPageButton-Visible="true">
                                    <PageSizeItemSettings Visible="true" Items="10, 20, 50, 100" ShowAllItem="true" />
                                </SettingsPager>
                                <Styles>
                                    <Header Font-Bold="True" ForeColor="White" Wrap="False"></Header>
                                    <AlternatingRow Enabled="True"></AlternatingRow>
                                    <Footer ForeColor="White" HorizontalAlign="Right" Font-Bold="true"></Footer>
                                </Styles>
                                <SettingsDetail ShowDetailRow="True" AllowOnlyOneMasterRowExpanded="True" ExportMode="All" />
                            </dxwgv:ASPxGridView>
                    </div>
                </div>
            </td>
        </tr>
        <!--End Report-->
        <!--Bottom-->
        <tr>
            <td>
                <dxwgv:ASPxGridViewExporter ID="gvExp_Quotation" GridViewID="gv_Quotation" runat="server">
                </dxwgv:ASPxGridViewExporter>
                <asp:SqlDataSource ID="SqlDS_Quotation" runat="server" SelectCommand="RP_10499_S_Quotation"
                    SelectCommandType="StoredProcedure" ProviderName="System.Data.OleDb" ConnectionString="<%$ appSettings:ConnectionInfo %>"
                    CancelSelectOnNullParameter="false">
                    <SelectParameters>
                        <asp:Parameter Name="FromDate" DbType="DateTime" />
                        <asp:Parameter Name="ToDate" DbType="DateTime" />
                        <asp:Parameter Name="CustomerId" DbType="int64" />
                        <asp:SessionParameter Name="BranchId" DbType="int64" />
                    </SelectParameters>
                </asp:SqlDataSource>
                <asp:SqlDataSource ID="SqlDS_QuotationItem" runat="server" SelectCommand="RP_10500_S_QuotationItem"
                    SelectCommandType="StoredProcedure" ProviderName="System.Data.OleDb" ConnectionString="<%$ appSettings:ConnectionInfo %>"
                    CancelSelectOnNullParameter="false">
                    <SelectParameters>
                        <asp:Parameter Name="QuotationID" DbType="int64" />
                    </SelectParameters>
                </asp:SqlDataSource>
                <asp:SqlDataSource ID="SqlDS_QuotationOC" runat="server" SelectCommand="RP_10501_S_QuotationOtherCharge"
                    SelectCommandType="StoredProcedure" ProviderName="System.Data.OleDb" ConnectionString="<%$ appSettings:ConnectionInfo %>"
                    CancelSelectOnNullParameter="false">
                    <SelectParameters>
                        <asp:Parameter Name="QuotationID" DbType="int64" />
                    </SelectParameters>
                </asp:SqlDataSource>
                <asp:SqlDataSource ID="SqlDS_QuotationTax" runat="server" SelectCommand="RP_10502_S_QuotationTax"
                    SelectCommandType="StoredProcedure" ProviderName="System.Data.OleDb" ConnectionString="<%$ appSettings:ConnectionInfo %>"
                    CancelSelectOnNullParameter="false">
                    <SelectParameters>                        
                        <asp:Parameter Name="QuotationID" DbType="int64"   />                        
                    </SelectParameters>
                </asp:SqlDataSource>
            </td>
        </tr>
        <!--End Bottom-->
    </table>
    </div></div><%-- /qsx-page /qsxFitRoot --%>
    <br />
</asp:Content>
