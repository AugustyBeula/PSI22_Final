<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="ItemPricing_Bulk.aspx.vb" Inherits="Maintenance_ItemPricing_Bulk" Title="ItemPricing Bulk" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>
<%@ Register TagPrefix="usrctrl" TagName="Header" Src="~/Usr_Ctrl/UsrCtrk_ItemSearchQuery_Stock_Property.ascx" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='JavaScript' src="../js/UsrCtrl.js" type='text/javascript'></script>
    <script language='javascript' src="../js/UsrCtrlReport.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar.js"></script>
    <script language='javascript' src="../js/calendar-en.js"></script>
    <script language='javascript' src="../js/calendar-setup.js"></script>

    <!-- Redesign (same header/card layout as Physical Stock). Markup-only change: every server
         control ID, UpdatePanel and JS hook is the same as before (backup: .aspx.bak_predesign_20261208). -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <style type="text/css">
        .qtn-app .ipb-center { display:flex; justify-content:center; overflow-x:auto; }
        .qtn-app .ipb-center > table { margin:0 auto; }
        /* Part Number / Item Name search lists must drop over the Items card, not be clipped */
        html body .qtn-app .qs-card.ipb-filter, html body .qtn-app .ipb-filter .qs-card__body, html body .qtn-app .ipb-filter .ipb-center { overflow:visible !important; }
        html body .qtn-app .qs-card.ipb-filter { position:relative; z-index:20; }
        html body .qtn-app .ipb-filter select[id$="lstitems"] { min-width:260px; height:170px !important; padding:4px 0 !important; margin-top:2px;
            border:1.5px solid #93c5fd !important; border-radius:8px !important; background:#fff !important; color:#0f172a !important; font-size:13px !important;
            box-shadow:0 12px 28px rgba(2,6,23,.18) !important; box-sizing:border-box; overflow-y:auto; text-align:left; }
        html body .qtn-app .ipb-filter select[id$="lstitems"] option { padding:4px 10px; }
        /* Search control's own blue strip (bgcolor table): soft panel, fields centred vertically instead of stuck at the top */
        html body .qtn-app .ipb-filter table[bgcolor] { background:#f1f6fe !important; border:1px solid #dbeafe !important; border-radius:10px; border-collapse:separate !important; }
        html body .qtn-app .ipb-filter table[bgcolor] > tbody > tr > td { vertical-align:middle !important; padding:8px 12px !important; }
        html body .qtn-app .ipb-filter table[bgcolor] > tbody > tr > td:empty { padding:0 !important; }
        html body .qtn-app .ipb-filter table[bgcolor] td { vertical-align:middle !important; }
        html body .qtn-app .ipb-filter input[id$="txtsearch"], html body .qtn-app .ipb-filter input.txtbox[type="text"] { height:30px !important; border-radius:7px !important; box-sizing:border-box; }
        html body .qtn-app .ipb-filter select:not([id$="lstitems"]) { height:30px !important; border-radius:7px !important; }
        .qtn-app .ipb-filter table.bor_table { background:transparent !important; border:0 !important; box-shadow:none !important; width:100% !important; }
        /* Search / Clear and Save / Reset */
        .qtn-app .ipb-btns { display:flex; justify-content:center; padding-top:12px; }
        .qtn-app .ipb-btns table { width:auto !important; margin:0 auto; }
        .qtn-app .ipb-btns td { padding:0 4px !important; height:auto !important; }
        html body .qtn-app .ipb-btns input.btn { width:auto !important; min-width:96px; height:34px !important; padding:0 18px !important; border-radius:8px !important;
            font-size:13px !important; font-weight:600; cursor:pointer; line-height:normal !important; }
        html body .qtn-app .ipb-btns input[id$="btnSearch"], html body .qtn-app .ipb-btns input[id$="btnAdd"] { background:linear-gradient(135deg,#15803d 0%,#16a34a 100%) !important; color:#fff !important; border:none !important; }
        html body .qtn-app .ipb-btns input[id$="btnSearch"] { background:linear-gradient(135deg,#1d4ed8 0%,#2563eb 100%) !important; }
        html body .qtn-app .ipb-btns input[id$="btnClear"], html body .qtn-app .ipb-btns input[id$="btnReset"] { background:#fff !important; color:#1d4ed8 !important; border:1.5px solid #93c5fd !important; }
        /* Items grid */
        .qtn-app .ipb-items { overflow-x:auto; }
        .qtn-app .ipb-items > div > table { width:auto !important; }
        .qtn-app .ipb-items table[id*="gvwItems"] { margin:0 auto; }
        html body .qtn-app .ipb-items .dxgvHeader { background:#eff6ff !important; color:#1e3a8a !important; font-weight:700; }
        /* Update rates row */
        .qtn-app .ipb-rate { display:flex; justify-content:center; }
        .qtn-app .ipb-rate > table { width:auto !important; }
        .qtn-app .ipb-rate td { padding:4px 6px !important; vertical-align:middle !important; white-space:nowrap; }
        .qtn-app .ipb-rate div[id$="divdt"] { position:static !important; }
        .qtn-app .ipb-rate td[style*="padding-bottom"] { padding-bottom:4px !important; }
        .qtn-app .ipb-rate button#btnreqdt { height:28px; min-width:38px; padding:0 10px; }
        .qtn-app .ipb-rate .lbl_dis { color:#64748b; font-size:12px; }
        .qtn-app .ipb-msg { text-align:center; }
        .qtn-app .ipb-msg > div > table { width:auto !important; margin:0 auto; }
        .error_msg:empty { display:none !important; }
    </style>

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/ItemPricingBulkService.asmx"></asp:ServiceReference>
            <asp:ServiceReference Path="../webservice/SearchList.asmx"></asp:ServiceReference>
        </Services>
        <Scripts>
            <asp:ScriptReference Path="../js/ItemPricing_Bulk.js"></asp:ScriptReference>
        </Scripts>
    </asp:ScriptManager>

    <br />
    <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
        <ContentTemplate>
            <div class="qsx-page qtn-app">
                <div class="qsx-header">
                    <div class="qsx-header__left">
                        <div class="qsx-header__icon">&#128178;</div>
                        <div>
                            <div class="qs-title">Item Pricing</div>
                            <div class="qs-subtitle">Maintenance / Bulk rate update by percentage</div>
                        </div>
                    </div>
                </div>

                <div class="qs-card qs-gap ipb-filter">
                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Search Items</div>
                    <div class="qs-card__body">
                        <div class="ipb-center">
                            <table class="bor_table" cellspacing="0" cellpadding="0" width="800" align="center" border="0">
                                <tbody>
                                    <tr>
                                        <td align="center">
                                            <usrctrl:Header ID="GRID" runat="server"></usrctrl:Header>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </div>
                        <div class="ipb-btns">
                            <table cellspacing="0" cellpadding="0" border="0">
                                <tbody>
                                    <tr>
                                        <td>
                                            <asp:Button ID="btnSearch" OnClick="btnSearch_Click" runat="server" TabIndex="10" Width="60" CssClass="btn" Text="Search"></asp:Button></td>
                                        <td>
                                            <asp:Button ID="btnClear" runat="server" Width="60" CssClass="btn" TabIndex="11" Text="Clear"></asp:Button></td>
                                    </tr>
                                </tbody>
                            </table>
                        </div>
                    </div>
                </div>

                <div class="qs-card qs-gap">
                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Items</div>
                    <div class="qs-card__body ipb-items">
                        <asp:UpdatePanel ID="UplSelectoptions" runat="server" UpdateMode="conditional">
                            <ContentTemplate>

                                <table cellspacing="0" cellpadding="0" width="800" border="0">
                                    <tr>
                                        <td>
                                            <asp:HiddenField ID="hidPropertyGroup" runat="server"></asp:HiddenField>
                                            <asp:HiddenField ID="hidFillGrid" runat="server"></asp:HiddenField>
                                            <asp:HiddenField ID="hidCurrDate" runat="server"></asp:HiddenField>
                                            <asp:HiddenField ID="hid_SessClear" runat="server"></asp:HiddenField>
                                            <asp:HiddenField ID="hid_MaxDate" runat="server"></asp:HiddenField>
                                        </td>
                                    </tr>
                                </table>

                                <table cellspacing="0" cellpadding="0" width="870" border="0">
                                    <tbody>
                                        <tr>
                                            <td align="left" style="height: 35px">
                                                <table cellspacing="0" cellpadding="0" width="200" border="0">
                                                    <tbody>
                                                        <tr>

                                                            <td align="right">
                                                                <dxe:ASPxButton ID="btnselect" ClientInstanceName="btnsel" runat="server" Text="SelectAll" AutoPostBack="false" CssPostfix="css" CssFilePath="~/css/stylz.css" CssClass="btndxe" Width="70px" ForeColor="Black" HoverStyle-ForeColor="Black" >
                                                                </dxe:ASPxButton>
                                                            </td>

                                                            <td align="right">
                                                                <dxe:ASPxButton ID="btnUnselectAll" runat="server" Text="UnselectAll" UseSubmitBehavior="false" AutoPostBack="false" CssPostfix="css" CssFilePath="~/css/stylz.css" CssClass="btndxe" Width="70" ForeColor="Black" HoverStyle-ForeColor="Black">
                                                                    <ClientSideEvents Click="function() { gvwItems.UnselectAllRowsOnPage() }" />
                                                                </dxe:ASPxButton>
                                                            </td>
                                                            <asp:UpdatePanel ID="uplInvert" UpdateMode="conditional" runat="server">
                                                                <ContentTemplate>
                                                                    <td align="right">
                                                                        <dxe:ASPxButton ID="btnInvert" runat="server" Text="Invert" UseSubmitBehavior="false" AutoPostBack="false" CssPostfix="css" CssFilePath="~/css/stylz.css" CssClass="btndxe" Width="70px" ForeColor="Black" HoverStyle-ForeColor="Black">
                                                                        </dxe:ASPxButton>
                                                                    </td>
                                                                </ContentTemplate>
                                                            </asp:UpdatePanel>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <dxwgv:ASPxGridView ID="gvwItems" runat="server" AutoGenerateColumns="false" KeyFieldName="ItemID" SettingsPager-PageSize="10" ClientInstanceName="gvwItems" Width="800">
                                    <Columns>
                                        <dxwgv:GridViewCommandColumn ShowSelectCheckbox="True" VisibleIndex="0" Width="40">
                                            <HeaderTemplate>
                                                <input type="checkbox" onclick="gvwItems.SelectAllRowsOnPage(this.checked);" title="Select/Unselect all rows on the page" />
                                            </HeaderTemplate>
                                        </dxwgv:GridViewCommandColumn>

                                        <dxwgv:GridViewDataColumn FieldName="ItemID" Caption="ItemID" VisibleIndex="1" Visible="false">
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn FieldName="PartNumber" Caption="PartNumber" VisibleIndex="2" Width="110" HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Left">
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn FieldName="ItemName" Caption="ItemName" VisibleIndex="3" Width="305" HeaderStyle-HorizontalAlign="Center" CellStyle-HorizontalAlign="Left">
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn FieldName="PurchaseRate" Caption="Purchase Rate" VisibleIndex="4" Width="90">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Right"></CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataDateColumn FieldName="PurchaseDate" Caption="Purchase Date" VisibleIndex="5" Width="90" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy">
                                            <HeaderStyle HorizontalAlign="center" />
                                            <CellStyle HorizontalAlign="Right"></CellStyle>
                                        </dxwgv:GridViewDataDateColumn>
                                        <dxwgv:GridViewDataColumn FieldName="SaleRate" Caption="Sale Rate" VisibleIndex="6" Width="80">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Right"></CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataDateColumn FieldName="SaleDate" Caption="Sale Date" VisibleIndex="7" Width="80" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy">
                                            <HeaderStyle HorizontalAlign="center" />
                                            <CellStyle HorizontalAlign="Right"></CellStyle>
                                        </dxwgv:GridViewDataDateColumn>
                                    </Columns>
                                    <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True" ShowGroupPanel="True" ShowHeaderFilterButton="True" />
                                    <SettingsBehavior ColumnResizeMode="control" />
                                </dxwgv:ASPxGridView>

                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>

                <div class="qs-card qs-gap">
                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Update Rates</div>
                    <div class="qs-card__body">
                        <div class="ipb-rate">
                            <table cellspacing="0" cellpadding="0" border="0">
                                <tbody>
                                    <tr>
                                        <td class="lbl" align="right">Select Date</td>
                                        <td align="left">
                                            <asp:UpdatePanel ID="UpdatePanelDate" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <table>
                                                        <tr>
                                                            <td>
                                                                <asp:TextBox ID="txtreqdt" TabIndex="7" runat="server" Width="81px" MaxLength="50" CssClass="txtbox_disable" BorderWidth="1px"></asp:TextBox></td>
                                                            <td style="padding-bottom: 20px;">
                                                                <div style="position: absolute" id="divdt" runat="server">
                                                                    <button id="btnreqdt" class="btn" onblur="PaymentNOofdaysChange()" tabindex="8" type="reset" causesvalidation="false">...</button></div>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                        <td class="lbl" width="75">Rate %</td>
                                        <td class="lbl_dis">
                                            <asp:TextBox ID="txtRate" TabIndex="9" onkeypress="return PrecessKeyNumericDecimal(this,event)" runat="server" Width="50" MaxLength="5" CssClass="txtbox"></asp:TextBox></td>
                                        <td class="lbl_dis">(+) To Increase</td>
                                        <td class="lbl_dis">(-) To Decrease</td>
                                    </tr>
                                </tbody>
                            </table>
                        </div>

                        <div class="ipb-btns">
                            <asp:UpdatePanel ID="uplButtons" UpdateMode="Conditional" runat="server">
                                <ContentTemplate>
                                    <table border="0" cellpadding="0" cellspacing="0">
                                        <tr>
                                            <td>
                                                <asp:Button ID="btnAdd" OnClientClick="return fnvalidate();" runat="server" Text="Save" CssClass="btn" TabIndex="6" Width="55" /></td>
                                            <td>
                                                <asp:Button ID="btnReset" OnClientClick="fnClearAll();" runat="server" Text="Reset" CssClass="btn" TabIndex="8" Width="55" /></td>
                                        </tr>
                                    </table>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>

                        <div class="ipb-msg">
                            <asp:UpdatePanel ID="uplErrormsg" UpdateMode="Conditional" runat="server">
                                <ContentTemplate>
                                    <table cellspacing="0" cellpadding="0" border="0">
                                        <tr>
                                            <td align="center">
                                                <span class="error_msg" id="lblMsg" runat="server"></span>
                                            </td>
                                        </tr>
                                    </table>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                            <asp:Label ID="lblErrMsg" runat="server" CssClass="lbl_dis"></asp:Label>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
</asp:Content>
