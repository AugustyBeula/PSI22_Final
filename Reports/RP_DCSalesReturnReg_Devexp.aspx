<%@ Page Title="Sales Delivery Return Register New" Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_DCSalesReturnReg_Devexp.aspx.vb" Inherits="Reports_RP_DCSalesReturnReg_Devexp" %>

<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Header" Src="~/Usr_Ctrl/UsrCtrk_ItemSearchQuery_Stock_Property.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <script language='javascript' src="../js/calendar.js?v=1" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>

    <%--<script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>--%>

    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>

    <%--<script language='javascript' src="../js/RP_PurchaseOrderReg_Devexp.js?v=5.3" type="text/javascript"></script>--%>

    <script language='javascript' src="../js/RP_DCSalesReturnReg_Devexp.js?v=1.4" type="text/javascript"></script>

    <!-- Redesign: same look as Reports/RP_SalesDeliveryReg_DevEx.aspx (qsx header +
         cards, Quotation Followup grid skin).
         Original markup: RP_DCSalesReturnReg_Devexp.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* The code-behind shows the detailed grid with display:table-cell, which
           shrinks it to its content. report-redesign.css only widens "pnlDetailed";
           this page's panel is PnlgrdDetailed, so widen it here. */
        .qtn-app [id$="PnlgrdDetailed"]:not([style*="none"]) { display: block !important; width: 100% !important; }

        /* Header Filter toggle: one-character gap between the box and "Filter",
           and the whole toggle moved 15px in from the Export controls. */
        .qtn-app .qrg-filtertoggle { margin-right: 15px; }
        .qtn-app .qrg-filtertoggle input[type="checkbox"] { margin: 0 .4em 0 0 !important; }

        /* Item property panel: the top row (Part Number / Item Name / Property Group)
           and the property DataList rows are separate tables. Give both the same
           label | field widths so the columns line up, and collapse the empty
           cells the DataList puts before each label. */
        .qtn-app .qrg-property table { width: auto !important; margin-left: auto; margin-right: auto; }
        .qtn-app .qrg-property td.lbl {
            width: 110px; min-width: 110px; text-align: right; white-space: nowrap;
            padding: 4px 8px 4px 0 !important;
        }
        .qtn-app .qrg-property td.lbl + td { width: 204px; min-width: 204px; padding: 4px 4px 4px 0 !important; }
        /* Per-column label widths, just wide enough for the longest label in each
           column, so there is no big empty gap before the next column's label.
           Top row cells: lbl,fld,lbl,fld,lbl,fld. DataList cells: (empty),lbl,fld x3. */
        .qtn-app .qrg-property table:not([id$="GVProperties"]) > tbody > tr > td.lbl:nth-child(1),
        .qtn-app .qrg-property table[id$="GVProperties"] > tbody > tr > td.lbl:nth-child(2) { width: 92px; min-width: 92px; }
        .qtn-app .qrg-property table:not([id$="GVProperties"]) > tbody > tr > td.lbl:nth-child(3),
        .qtn-app .qrg-property table[id$="GVProperties"] > tbody > tr > td.lbl:nth-child(5) { width: 66px; min-width: 66px; }
        .qtn-app .qrg-property table:not([id$="GVProperties"]) > tbody > tr > td.lbl:nth-child(5),
        .qtn-app .qrg-property table[id$="GVProperties"] > tbody > tr > td.lbl:nth-child(8) { width: 92px; min-width: 92px; }
        .qtn-app .qrg-property td:not(.lbl):not(:has(*)) { width: 0 !important; padding: 0 !important; }
        .qtn-app .qrg-property td.lbl + td select { width: 200px !important; height: 26px; box-sizing: border-box; }

        /* Filter grid column widths (same as Sales Delivery Register New): V.No From /
           Order By and V.No To / Sort By are short, V.Date and Stock Point stay 200px,
           Customer is wider. */
        .qtn-app .qrg-fgrid {
            grid-template-columns: max-content 120px max-content 120px max-content 200px max-content 200px max-content 300px;
        }
        /* Customer suggestion list: as wide as the Customer box, and drawn above the
           results card below. */
        .qtn-app .qsx-filtercard { position: relative; z-index: 20; overflow: visible !important; }
        .qtn-app .qsx-filtercard .qs-card__body { overflow: visible !important; }
        .qtn-app .qrg-cust select[id$="lstitems"] { width: 300px !important; box-sizing: border-box; }
    </style>
    <br />
    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>

    <div id="qsxFitRoot">
    <div class="qsx-page qtn-app">
        <%-- Blue page header. The Filter checkbox (was in the old title bar) and
             the Export controls (were at the bottom) live here. Kept outside
             UpdatePanelSecond so Export still does a full postback (file download). --%>
        <div class="qsx-header">
            <div class="qsx-header__left">
                <div class="qsx-header__icon">&#8617;</div>
                <div>
                    <div class="qs-title">Sales Delivery Return Register</div>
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
                    <asp:DropDownList ID="cboExport" runat="server" Width="125" CssClass="txtbox" TabIndex="25">
                        <asp:ListItem Text="Pdf" Value="1"></asp:ListItem>
                        <asp:ListItem Text="Xls" Value="2"></asp:ListItem>
                    </asp:DropDownList>
                    <asp:Button ID="btn_Export" TabIndex="26" runat="server" CssClass="btn" Text="Export"></asp:Button>
                </div>
            </div>
        </div>

    <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
        <ContentTemplate>
            <table border="0" cellpadding="0" cellspacing="0" width="1500px" class="bor_table qsx-maintable" align="center">
                <tr style="display: none;">
                    <td class="head">Sales Delivery Return Register New</td>
                </tr>
                <tr>
                    <td>
                        <asp:HiddenField ID="hidFinStartDate" runat="server" />
                        <asp:HiddenField ID="hidDefaultEndDate" runat="server" />
                        <asp:HiddenField ID="hidFinEndDate" runat="server" />
                        <asp:HiddenField ID="hidFromDte" runat="server" />
                        <asp:HiddenField ID="hidToDte" runat="server" />
                        <%--<asp:HiddenField ID="hidSupplier" runat="server" />
                        <asp:HiddenField ID="hidSupplierID" runat="server" />--%>
                        <asp:HiddenField ID="HidFinYear" runat="server" />
                        <asp:HiddenField ID="hidCurDate" runat="server" />
                        <asp:HiddenField ID="hidScreenwidth" runat="server" />
                        <asp:HiddenField ID="hidCustCheck" runat="server" />
                        <asp:HiddenField ID="hidCustCheckChanged" runat="server" />
                        <%--<asp:HiddenField ID="hidSuppRefNoID" runat="server" />--%>
                        <asp:HiddenField ID="hiddetail" runat="server" />
                        <%--<asp:HiddenField ID="hidrights" runat="server" />--%>
                    </td>
                </tr>
                <!--Filter-->
                <tr>
                    <td>
                        <div class="qrg-err">
                            <asp:Label ID="lblerrmsg" runat="server" CssClass="error_msg"></asp:Label>
                        </div>
                        <div class="qs-card qs-gap qsx-filtercard">
                            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filter</div>
                            <div class="qs-card__body">
                        <asp:Panel ID="PnlDateFilter" runat="server">
                            <div class="qrg-fgrid" style="--qrg-cols:5; --qrg-fw:200px;">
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
                                <span class="qs-label">V.Date From</span>
                                <div class="qrg-date">
                                    <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" width="81"
                                        maxlength="50" borderwidth="1px" type="text" readonly="readOnly" />
                                    <button id="btndtfrm" type="reset" causesvalidation="false"
                                        tabindex="4" class="btn" title="Pick date">&#128197;</button>
                                </div>
                                <span class="qs-label">V.Date To</span>
                                <div class="qrg-date">
                                    <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50" width="81px"
                                        enabled="false" class="txtbox_date" type="text" readonly="readOnly" />
                                    <button id="btnreqdt" type="reset" causesvalidation="false"
                                        tabindex="5" class="btn" title="Pick date">&#128197;</button>
                                </div>
                                <span class="qs-label">Customer</span>
                                <div class="qrg-cust">
                                    <usrctrl:SearchList ID="usrctrlCustomer" runat="server" ValidateJsFn="fnCustomerValidate();"
                                        WebServiceName="SearchList" WebFunctionName="fnCustomers" ItemSelectedJsFn="fnCustSelected();"
                                        DelayTime="100" ListHeight="170" MaxLength="50" UsrCtrlWidth="300" TabIndex="6"></usrctrl:SearchList>
                                    <asp:HiddenField ID="hidCustomer" runat="server" />
                                    <asp:HiddenField ID="hidCustomerID" runat="server" />
                                </div>
                                <%-- Row 2 --%>
                                <span class="qs-label">Order By</span>
                                <div>
                                    <asp:DropDownList ID="cboOrder" runat="server" CssClass="txtbox" TabIndex="8">
                                        <asp:ListItem Value="1" Text="V.No"></asp:ListItem>
                                        <asp:ListItem Value="2" Text="V.Date"></asp:ListItem>
                                        <asp:ListItem Value="3" Text="Customer"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <span class="qs-label">Sort By</span>
                                <div>
                                    <asp:DropDownList ID="cboAss" runat="server" CssClass="txtbox" TabIndex="9">
                                        <asp:ListItem Value="1" Text="Desc"></asp:ListItem>
                                        <asp:ListItem Value="2" Text="Asc"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <span class="qs-label">Stock Point</span>
                                <div>
                                    <asp:DropDownList ID="cboStockPoint" runat="server" CssClass="txtbox" TabIndex="7">
                                    </asp:DropDownList>
                                </div>
                                <span></span>
                                <div>
                                    <asp:CheckBox ID="Chkdetailed" runat="server" AutoPostBack="true" CssClass="lbl_chk"
                                        TabIndex="10" Text="Detailed" OnClick="fnchkchange();" />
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
                                <asp:Button ID="btnSearch" runat="server" CssClass="btn" TabIndex="22" Text="Search" Width="50px" />
                                <asp:Button ID="btnClear" runat="server" CssClass="btn" TabIndex="23" Text="Clear"
                                    OnClientClick="return fnctrlclear();" Width="50px" />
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
                            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Sales Delivery Returns</div>
                            <div class="qs-card__body" id="qsxRepBody">
                                <div class="qrg-gridtools">
                                    <dx:ASPxButton ID="buttonToggleCustomWindow" runat="server" Text="Show Customization Window"
                                        AutoPostBack="false" TabIndex="24" ClientInstanceName="btnToggleCustomWindow">
                                        <ClientSideEvents Click="function(s, e) {OnBtnToggleCustomWindowClick(s,e);}" />
                                    </dx:ASPxButton>
                                </div>

                                <!--Master Report-->
                                <asp:UpdatePanel ID="UpnlgrdMaster" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:Panel ID="PnlMaster" runat="server" Wrap="False">
                                            <dx:ASPxGridView ID="gv_DCSalRetRegMaster" runat="server" KeyFieldName="DCSaleReturnID"
                                                ClientInstanceName="gv_DCSalRetRegMaster" AutoGenerateColumns="false" Width="100%" CssClass="qfu-grid">
                                                <ClientSideEvents CustomizationWindowCloseUp="OnCustomizationWindowCloseUp" />
                                                <SettingsCustomizationWindow Enabled="True" />
                                                <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True"
                                                    ShowGroupPanel="True" ShowHeaderFilterButton="True" HorizontalScrollBarMode="Auto" />
                                                <Columns>
                                                    <dx:GridViewDataColumn Caption="S.No" VisibleIndex="1" Width="70px" Settings-AllowSort="False">
                                                        <Settings AllowSort="False" AllowAutoFilter="False" AllowGroup="False" AllowFilterBySearchPanel="False" ShowInFilterControl="False" AllowHeaderFilter="False" />
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Center">
                                                        </CellStyle>
                                                    </dx:GridViewDataColumn>
                                                    <dx:GridViewDataColumn Caption="V.No" FieldName="No" Width="100px" VisibleIndex="2">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Center">
                                                        </CellStyle>
                                                        <DataItemTemplate>
                                                            <a href='../Sales/TN_Delivery_Return.aspx?id=<%# Eval("DCSaleReturnID")%> &amp;FA_VFlag=1'
                                                                target="_blank">
                                                                <%#Eval("No")%>
                                                            </a>
                                                        </DataItemTemplate>
                                                    </dx:GridViewDataColumn>
                                                    <dx:GridViewDataDateColumn Caption="Date" FieldName="Date" Width="100px" VisibleIndex="3" >
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Center">
                                                        </CellStyle>
                                                        <Settings AllowAutoFilter="False" />
                                                        <PropertiesDateEdit DisplayFormatString="dd-MMM-yyyy" EditFormat="Date"  EditFormatString="dd-MMM-yyyy"></PropertiesDateEdit>
                                                    </dx:GridViewDataDateColumn>
                                                    <dx:GridViewDataColumn Caption="Customer" FieldName="Customer" VisibleIndex="4"
                                                        Width="250px">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left">
                                                        </CellStyle>
                                                    </dx:GridViewDataColumn>
                                                    <dx:GridViewDataColumn Caption="Reference" FieldName="Reference" Width="300px"
                                                        VisibleIndex="5">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left">
                                                        </CellStyle>
                                                    </dx:GridViewDataColumn>
                                                    <dx:GridViewDataColumn Caption="Customer Address" FieldName="Address" VisibleIndex="6"
                                                        Width="300px">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left">
                                                        </CellStyle>
                                                    </dx:GridViewDataColumn>
                                                    <dx:GridViewDataColumn Caption="Stock Point" FieldName="StockPoint" VisibleIndex="7"
                                                        Width="100px">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left">
                                                        </CellStyle>
                                                    </dx:GridViewDataColumn>
                                                    <dx:GridViewDataColumn Caption="Tot Qty" FieldName="TotalQuantity" VisibleIndex="8"
                                                        Width="130px">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Right">
                                                        </CellStyle>
                                                    </dx:GridViewDataColumn>
                                                    <dx:GridViewDataColumn Caption="Tot Amt" FieldName="TotalAmount" VisibleIndex="9"
                                                        Width="150px">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Right">
                                                        </CellStyle>
                                                    </dx:GridViewDataColumn>
                                                    <dx:GridViewDataColumn Caption="Remarks" FieldName="Remarks" VisibleIndex="10"
                                                        Width="300px">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="left">
                                                        </CellStyle>
                                                    </dx:GridViewDataColumn>
                                                </Columns>
                                                <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True"
                                                    ShowGroupPanel="True" ShowHeaderFilterButton="True" />
                                                <SettingsBehavior ColumnResizeMode="Control" EnableRowHotTrack="true" />
                                                <Settings ShowHeaderFilterButton="true" />
                                                <SettingsCustomizationWindow Enabled="True" />
                                                <SettingsPager AllButton-Visible="true" PrevPageButton-Visible="true" PageSize="10"
                                                    NextPageButton-Visible="true">
                                                </SettingsPager>
                                                <TotalSummary>
                                                    <dx:ASPxSummaryItem DisplayFormat="Grand Total : " FieldName="StockPoint" ShowInColumn="Stock Point"
                                                        ShowInGroupFooterColumn="true" SummaryType="Count" />
                                                    <dx:ASPxSummaryItem DisplayFormat="{0}" FieldName="TotalQuantity" ShowInColumn="Tot Qty"
                                                        ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                    <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="TotalAmount" ShowInColumn="Tot Amt"
                                                        ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                </TotalSummary>
                                                <Styles>
                                                    <Header Font-Bold="True" ForeColor="White" Wrap="False"></Header>
                                                    <AlternatingRow Enabled="True"></AlternatingRow>
                                                    <Cell Wrap="True"></Cell>
                                                    <Footer HorizontalAlign="Right" ForeColor="White" Font-Bold="true"></Footer>
                                                </Styles>
                                            </dx:ASPxGridView>
                                        </asp:Panel>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                                <!--/Master Report-->

                                <!--Detailed Report-->
                                <asp:UpdatePanel ID="UpnlgrdDetailed" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:Panel ID="PnlgrdDetailed" runat="server" Wrap="true">
                                            <dx:ASPxGridView ID="gv_DCSalRetRegDetailed" runat="server" KeyFieldName="PurchaseOrderID"
                                                ClientInstanceName="gv_DCSalRetRegDetailed" AutoGenerateColumns="false" Width="100%" CssClass="qfu-grid">
                                                <ClientSideEvents CustomizationWindowCloseUp="OnCustomizationWindowCloseUp" />
                                                <SettingsCustomizationWindow Enabled="True" />
                                                <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True"
                                                    ShowGroupPanel="True" ShowHeaderFilterButton="True" HorizontalScrollBarMode="Auto" />
                                                <SettingsPager AllButton-Visible="true" PrevPageButton-Visible="true" PageSize="10"
                                                    NextPageButton-Visible="true" >
                                                </SettingsPager>
                                                <Columns>
                                                    <dx:GridViewDataColumn Caption="S.No" VisibleIndex="1" Width="70px" Settings-AllowSort="False">
                                                        <Settings AllowSort="False"  AllowAutoFilter="False" AllowGroup="False" AllowFilterBySearchPanel="False" ShowInFilterControl="False" AllowHeaderFilter="False"  />
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Center">
                                                        </CellStyle>
                                                    </dx:GridViewDataColumn>
                                                    <dx:GridViewDataColumn Caption="V.No" FieldName="VNo" Width="100px" VisibleIndex="2">
                                                        <HeaderStyle HorizontalAlign="Center"/>
                                                        <CellStyle HorizontalAlign="Center">
                                                        </CellStyle>
                                                        <DataItemTemplate>
                                                            <a href='../Sales/TN_Delivery_Return.aspx?id=<%# Eval("DCSaleReturnID")%> &amp;FA_VFlag=1'
                                                                target="_blank">
                                                                <%#Eval("VNo")%>
                                                            </a>
                                                        </DataItemTemplate>
                                                    </dx:GridViewDataColumn>
                                                    <dx:GridViewDataDateColumn Caption="Date" FieldName="Date" Width="100px" VisibleIndex="3" >
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Center">
                                                        </CellStyle>
                                                        <Settings AllowAutoFilter="False" />
                                                        <PropertiesDateEdit DisplayFormatString="dd-MMM-yyyy" EditFormat="Custom" EditFormatString="dd-MMM-yyyy"></PropertiesDateEdit>
                                                    </dx:GridViewDataDateColumn>
                                                    <dx:GridViewDataColumn Caption="Customer" FieldName="Customer" VisibleIndex="4"
                                                        Width="250px">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left">
                                                        </CellStyle>
                                                    </dx:GridViewDataColumn>
                                                    <dx:GridViewDataColumn Caption="Customer Address" FieldName="Address" VisibleIndex="5"
                                                        Width="300px">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left">
                                                        </CellStyle>
                                                    </dx:GridViewDataColumn>
                                                    <dx:GridViewDataColumn Caption="Reference" FieldName="Reference" Width="300px"
                                                        VisibleIndex="6">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left">
                                                        </CellStyle>
                                                    </dx:GridViewDataColumn>
                                                    <dx:GridViewDataColumn Caption="Stock Point" FieldName="Stockpoint" VisibleIndex="7"
                                                        Width="130px">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left">
                                                        </CellStyle>
                                                    </dx:GridViewDataColumn>
                                                    <dx:GridViewDataColumn Caption="DC No" FieldName="DCNo" Width="110px"
                                                        VisibleIndex="8">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left">
                                                        </CellStyle>
                                                        <DataItemTemplate>
                                                            <a href='../Sales/TN_Sales_Delivery.aspx?id=<%# Eval("DCSaleID")%> &amp;FA_VFlag=1'
                                                                target="_blank">
                                                                <%#Eval("DCNo")%>
                                                            </a>
                                                        </DataItemTemplate>
                                                    </dx:GridViewDataColumn>
                                                    <dx:GridViewDataColumn Caption="SO Ref No" FieldName="SaleRefNo" Width="150px"
                                                        VisibleIndex="9">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Center">
                                                        </CellStyle>
                                                        <DataItemTemplate>
                                                            <a href='../Sales/TN_Sales_Order.aspx?id=<%# Eval("SaleOrderID")%> &amp;FA_VFlag=1'
                                                                target="_blank">
                                                                <%#Eval("SaleRefNo")%>
                                                            </a>
                                                        </DataItemTemplate>
                                                    </dx:GridViewDataColumn>
                                                    <dx:GridViewDataColumn Caption="Part No" FieldName="PartNo" VisibleIndex="10"
                                                        Width="100px">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left">
                                                        </CellStyle>
                                                    </dx:GridViewDataColumn>
                                                    <dx:GridViewDataColumn Caption="Item" FieldName="ItemName" VisibleIndex="11"
                                                        Width="100px">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left">
                                                        </CellStyle>
                                                    </dx:GridViewDataColumn>
                                                    <dx:GridViewDataColumn Caption="UOM" FieldName="UOM" VisibleIndex="12"
                                                        Width="100px">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Center">
                                                        </CellStyle>
                                                    </dx:GridViewDataColumn>
                                                    <dx:GridViewDataColumn Caption="Qty" FieldName="Quantity" VisibleIndex="13"
                                                        Width="100px">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Right">
                                                        </CellStyle>
                                                    </dx:GridViewDataColumn>
                                                    <dx:GridViewDataColumn Caption="Rate" FieldName="Rate" VisibleIndex="14"
                                                        Width="100px">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Right">
                                                        </CellStyle>
                                                    </dx:GridViewDataColumn>
                                                    <dx:GridViewDataColumn Caption="Item Amount" FieldName="Amount" VisibleIndex="15"
                                                        Width="150px">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Right">
                                                        </CellStyle>
                                                    </dx:GridViewDataColumn>
                                                    <dx:GridViewDataColumn Caption="Tot Qty" FieldName="TotalQuantity" VisibleIndex="8"
                                                        Width="130px">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Right">
                                                        </CellStyle>
                                                    </dx:GridViewDataColumn>
                                                    <dx:GridViewDataColumn Caption="Tot Amt" FieldName="TotalAmount" VisibleIndex="9"
                                                        Width="150px">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Right">
                                                        </CellStyle>
                                                    </dx:GridViewDataColumn>
                                                    <dx:GridViewDataColumn Caption="Remarks" FieldName="Remarks" VisibleIndex="16"
                                                        Width="320px">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="left">
                                                        </CellStyle>
                                                    </dx:GridViewDataColumn>
                                                </Columns>
                                                <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True"
                                                    ShowGroupPanel="True" ShowHeaderFilterButton="True" />
                                                <SettingsBehavior ColumnResizeMode="Control" EnableRowHotTrack="true" />
                                                <Settings ShowHeaderFilterButton="true" />
                                                <SettingsCustomizationWindow Enabled="True" />
                                                <SettingsPager AllButton-Visible="true" PrevPageButton-Visible="true" PageSize="10"
                                                    NextPageButton-Visible="true">
                                                </SettingsPager>
                                                <TotalSummary>
                                                    <dx:ASPxSummaryItem DisplayFormat="Grand Total :" FieldName="UOM" ShowInColumn="UOM"
                                                        ShowInGroupFooterColumn="true" SummaryType="Count" />
                                                    <dx:ASPxSummaryItem DisplayFormat="{0}" FieldName="Quantity" ShowInColumn="Qty"
                                                        ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                    <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="Amount" ShowInColumn="Item Amount"
                                                        ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                    <dx:ASPxSummaryItem DisplayFormat="{0}" FieldName="TotalQuantity" ShowInColumn="Tot Qty"
                                                        ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                    <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="TotalAmount" ShowInColumn="Tot Amt"
                                                        ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                </TotalSummary>
                                                <Styles>
                                                    <Header Font-Bold="True" ForeColor="White" Wrap="False"></Header>
                                                    <AlternatingRow Enabled="True"></AlternatingRow>
                                                    <Cell Wrap="True"></Cell>
                                                    <Footer HorizontalAlign="Right" ForeColor="White" Font-Bold="true"></Footer>
                                                </Styles>
                                            </dx:ASPxGridView>
                                        </asp:Panel>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                                <!--/Detailed Report-->
                            </div>
                        </div>
                    </td>
                </tr>
                <!--End Grid-->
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
    <dx:ASPxGridViewExporter ID="gvExport_DCSalRetReg" TopMargin="19" LeftMargin="19"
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
