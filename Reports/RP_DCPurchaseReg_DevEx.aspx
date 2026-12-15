<%@ Page Title="DC Purchase Register New" Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_DCPurchaseReg_DevEx.aspx.vb" Inherits="Reports_RP_DCPurchaseReg_DevEx" %>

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

    <script language='javascript' src="../js/RP_DCPurchaseReg_DevEx.js?v=1.6" type="text/javascript"></script>

    <!-- Redesign: same look as Reports/RP_PurchaseOrderReg_Devexp.aspx (qsx header +
         cards, Quotation Followup grid skin).
         Original markup: RP_DCPurchaseReg_DevEx.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* Header Filter toggle: one-character gap between the box and "Filter",
           and the whole toggle moved 15px in from the Export controls. */
        .qtn-app .qrg-filtertoggle { margin-right: 15px; }
        .qtn-app .qrg-filtertoggle input[type="checkbox"] { margin: 0 .4em 0 0 !important; }

        /* Loading popup: centre the "Loading&#8230;" text and the spinner. */
        #processMessage { text-align: center; }
        #processMessage img { display: block; margin: 0 auto; }

        /* Detailed grid panel: not covered by report-redesign.css (different ID). */
        .qtn-app [id$="PnlgrdDetailed"]:not([style*="none"]) { display: block !important; width: 100% !important; }

        /* Supplier suggestion list: as wide as the Supplier box, drawn above the
           results card below. */
        .qtn-app .qsx-filtercard { position: relative; z-index: 20; overflow: visible !important; }
        .qtn-app .qsx-filtercard .qs-card__body { overflow: visible !important; }
        .qtn-app .qrg-cust select[id$="lstitems"] { width: 275px !important; box-sizing: border-box; }

        /* Item property panel: same column alignment as Sales Order Register New. */
        .qtn-app .qrg-property table { width: auto !important; margin-left: auto; margin-right: auto; }
        .qtn-app .qrg-property td.lbl {
            width: 110px; min-width: 110px; text-align: right; white-space: nowrap;
            padding: 4px 8px 4px 0 !important;
        }
        .qtn-app .qrg-property td.lbl + td { width: 204px; min-width: 204px; padding: 4px 4px 4px 0 !important; }
        .qtn-app .qrg-property table:not([id$="GVProperties"]) > tbody > tr > td.lbl:nth-child(1),
        .qtn-app .qrg-property table[id$="GVProperties"] > tbody > tr > td.lbl:nth-child(2) { width: 92px; min-width: 92px; }
        .qtn-app .qrg-property table:not([id$="GVProperties"]) > tbody > tr > td.lbl:nth-child(3),
        .qtn-app .qrg-property table[id$="GVProperties"] > tbody > tr > td.lbl:nth-child(5) { width: 66px; min-width: 66px; }
        .qtn-app .qrg-property table:not([id$="GVProperties"]) > tbody > tr > td.lbl:nth-child(5),
        .qtn-app .qrg-property table[id$="GVProperties"] > tbody > tr > td.lbl:nth-child(8) { width: 92px; min-width: 92px; }
        .qtn-app .qrg-property td:not(.lbl):not(:has(*)) { width: 0 !important; padding: 0 !important; }
        .qtn-app .qrg-property td.lbl + td select { width: 200px !important; height: 26px; box-sizing: border-box; }
    </style>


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
                <div class="qsx-header__icon">&#128666;</div>
                <div>
                    <div class="qs-title">DC Purchase Register</div>
                    <div class="qs-subtitle">Purchase / Reports</div>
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
                    <asp:DropDownList ID="cboExport" runat="server" Width="125" CssClass="txtbox" TabIndex="18">
                        <asp:ListItem Text="Pdf" Value="1"></asp:ListItem>
                        <asp:ListItem Text="Xls" Value="2"></asp:ListItem>
                    </asp:DropDownList>
                    <asp:Button ID="btn_Export" TabIndex="19" runat="server" CssClass="btn" Text="Export"></asp:Button>
                </div>
            </div>
        </div>



    <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
        <ContentTemplate>
            <table class="bor_table qsx-maintable" cellspacing="0" cellpadding="0" align="center" border="0" width="1500">
                <tbody>
                    <tr style="display: none;">
                        <td class="head">DC Purchase Register New</td>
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
                            <%--<asp:HiddenField ID="hidrights" runat="server" />--%>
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
                                    <span class="qs-label">Stock Point</span>
                                    <div>
                                        <asp:DropDownList ID="cbostockpoint" runat="server" CssClass="txtbox" TabIndex="8">
                                        </asp:DropDownList>
                                    </div>
                                    <span class="qs-label">Against</span>
                                    <div>
                                        <asp:DropDownList ID="cboAgainst" runat="server" CssClass="txtbox" TabIndex="9">
                                            <asp:ListItem Value="-1">All</asp:ListItem>
                                            <asp:ListItem Value="1" Text="Direct"></asp:ListItem>
                                            <asp:ListItem Value="2" Text="Purchase Order"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <span class="qs-label">Supplier</span>
                                    <div class="qrg-cust">
                                        <usrctrl:SearchList ID="usrctrlSupplier" runat="server" MaxLength="50" UsrCtrlWidth="275"
                                            ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnSupplierSelected();" WebServiceName="SearchList"
                                            WebFunctionName="GetSuppData" UsrCtrlListWidth="275" TabIndex="10"></usrctrl:SearchList>
                                    </div>
                                    <span class="qs-label">Supp. Ref No</span>
                                    <div>
                                        <asp:TextBox ID="txtSuppRefNo" runat="server" MaxLength="50" CssClass="txtbox" TabIndex="11" onkeypress="return /[0-9a-zA-Z]/i.test(event.key)"></asp:TextBox>
                                    </div>
                                    <%-- Row 3 --%>
                                    <span class="qs-label">Order By</span>
                                    <div>
                                        <asp:DropDownList ID="cboOrderBy" runat="server" CssClass="txtbox" TabIndex="12">
                                            <asp:ListItem Text="V.No" Value="-1"></asp:ListItem>
                                            <asp:ListItem Text="V.Date" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="Supplier" Value="2"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <span class="qs-label">Sort By</span>
                                    <div>
                                        <asp:DropDownList ID="cboSortBy" runat="server" CssClass="txtbox" TabIndex="13">
                                            <asp:ListItem Text="Desc" Value="-1"></asp:ListItem>
                                            <asp:ListItem Text="Asc" Value="1"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <span></span>
                                    <div>
                                        <asp:CheckBox ID="Chkdetailed" runat="server" AutoPostBack="true" CssClass="lbl_chk"
                                            TabIndex="14" Text="Detailed" OnClick="fnchkchange();" />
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
                                        TabIndex="15"></asp:Button>
                                    <asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear" Width="55" TabIndex="16"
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
                                <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>DC Purchases</div>
                                <div class="qs-card__body" id="qsxRepBody">
                                    <div class="qrg-gridtools">
                            <dx:ASPxButton ID="buttonToggleCustomWindow" runat="server" Text="Show Customization Window"
                                AutoPostBack="false" TabIndex="17" ClientInstanceName="btnToggleCustomWindow">
                                <ClientSideEvents Click="function(s, e) {OnBtnToggleCustomWindowClick(s,e);}" />
                            </dx:ASPxButton>
                                    </div>
                                        <asp:UpdatePanel ID="upnlGridMast" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
                                            <ContentTemplate>
                                                <asp:Panel ID="PnlMaster" runat="server">
                                                    <dxwgv:ASPxGridView ID="Grd_DCPurchase" KeyFieldName="DcPurchaseID" runat="server"
                                                        Width="100%" CssClass="qfu-grid" ClientInstanceName="Grd_DCPurchase">
                                                        <Settings ShowFilterBar="Visible" ShowFilterRow="True" ShowFilterRowMenu="True" ShowFooter="True" HorizontalScrollBarMode="Auto"
                                                            ShowHeaderFilterButton="True" ShowGroupPanel="True" />
                                                        <SettingsBehavior ColumnResizeMode="Control" />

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
                                                                    <a href='../Purchase/TN_DC_Purchase.aspx?id=<%# Eval("DcPurchaseID")%> &amp;FA_VFlag=1'
                                                                        target="_blank">
                                                                        <%#Eval("VNo")%>
                                                                    </a>
                                                                </DataItemTemplate>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataDateColumn Caption="V.Date" FieldName="Date" Width="80" Settings-AllowAutoFilter="False" Settings-AllowHeaderFilter="False" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy" VisibleIndex="3">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataDateColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Supplier" FieldName="Supplier" Width="270" VisibleIndex="4">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Supp Ref No" FieldName="SuppRefNo" Width="200" VisibleIndex="5">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataDateColumn Caption="Supp Ref Date" FieldName="SuppRefDate" Width="100" Settings-AllowAutoFilter="False" Settings-AllowHeaderFilter="False" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy" VisibleIndex="6">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataDateColumn>

                                                            <dxwgv:GridViewDataColumn Caption="Against" FieldName="Against" Width="100" VisibleIndex="7">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Stock Point" FieldName="StkPtName" Width="200" VisibleIndex="8">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>


                                                            <dxwgv:GridViewDataTextColumn Caption="Reference" FieldName="Reference" Width="150" VisibleIndex="9">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataTextColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Total Qty" FieldName="TotalQuantity" Width="100" VisibleIndex="10">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Right">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>


                                                            <dxwgv:GridViewDataColumn Caption="Total Amount" FieldName="TotalAmount" Width="120" VisibleIndex="11">
                                                                <HeaderStyle HorizontalAlign="Center" />

                                                                <CellStyle HorizontalAlign="Right">
                                                                </CellStyle>

                                                            </dxwgv:GridViewDataColumn>

                                                            <dxwgv:GridViewDataColumn Caption="Remarks" FieldName="Remarks" Width="300" VisibleIndex="12">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                        </Columns>
                                                        <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True"
                                                            ShowGroupPanel="True" ShowHeaderFilterButton="True" />
                                                        <SettingsBehavior ColumnResizeMode="Control" />
                                                        <ClientSideEvents CustomizationWindowCloseUp="OnCustomizationWindowCloseUp" />
                                                        <Settings ShowHeaderFilterButton="true" />
                                                        <settingscustomizationwindow enabled="True" />
                                                        <SettingsPager AllButton-Visible="true" PrevPageButton-Visible="true" PageSize="10"
                                                            NextPageButton-Visible="true">
                                                        </SettingsPager>
                                                        <TotalSummary>
                                                            <dxwgv:ASPxSummaryItem DisplayFormat="Grand Total : " FieldName="Reference" ShowInColumn="Reference"
                                                                ShowInGroupFooterColumn="true" SummaryType="Count" />
                                                            <dxwgv:ASPxSummaryItem DisplayFormat="{0}" FieldName="TotalQuantity" ShowInColumn="Total Qty"
                                                                ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                            <dxwgv:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="TotalAmount" ShowInColumn="Total Amount"
                                                                ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                        </TotalSummary>
                                                        <Styles>
                                                            <Header Font-Bold="True" ForeColor="White" Wrap="False">
                                                            </Header>
                                                            <AlternatingRow Enabled="True">
                                                            </AlternatingRow>
                                                            <Cell Wrap="True">
                                                            </Cell>
                                                            <Footer HorizontalAlign="Right" ForeColor="White" Font-Bold="true">
                                                            </Footer>
                                                        </Styles>
                                                    </dxwgv:ASPxGridView>
                                                </asp:Panel>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                        <asp:UpdatePanel ID="upnlGridDet" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
                                            <ContentTemplate>
                                                <asp:Panel ID="pnlDetailed" runat="server">
                                                    <dxwgv:ASPxGridView ID="Grd_DCPurchaseDet" KeyFieldName="DcPurchaseID" runat="server"
                                                        Width="100%" CssClass="qfu-grid" ClientInstanceName="Grd_DCPurchaseDet">
                                                        <Settings ShowFilterBar="Visible" ShowFilterRow="True" ShowFilterRowMenu="True" ShowFooter="True" HorizontalScrollBarMode="Auto"
                                                            ShowHeaderFilterButton="True" ShowGroupPanel="True" />
                                                        <SettingsBehavior ColumnResizeMode="Control" />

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
                                                                    <a href='../Purchase/TN_DC_Purchase.aspx?id=<%# Eval("DcPurchaseID")%> &amp;FA_VFlag=1'
                                                                        target="_blank">
                                                                        <%#Eval("VNo")%>
                                                                    </a>
                                                                </DataItemTemplate>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataDateColumn Caption="Date" FieldName="Date" Width="80" Settings-AllowAutoFilter="False" Settings-AllowHeaderFilter="False" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy" VisibleIndex="3">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataDateColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Supplier" FieldName="Supplier" Width="270" VisibleIndex="4">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Supp Ref No" FieldName="SuppRefNo" Width="200" VisibleIndex="5">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataDateColumn Caption="Supp Ref Date" FieldName="SuppRefDate" Width="100" Settings-AllowAutoFilter="False" Settings-AllowHeaderFilter="False" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy" VisibleIndex="6">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataDateColumn>

                                                            <dxwgv:GridViewDataColumn Caption="Against" FieldName="Against" Width="100" VisibleIndex="7">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Stock Point" FieldName="StkPtName" Width="200" VisibleIndex="8">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>


                                                            <dxwgv:GridViewDataTextColumn Caption="Reference" FieldName="Reference" Width="150" VisibleIndex="9">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataTextColumn>
                                                            <dxwgv:GridViewDataColumn Caption="PO No" FieldName="PONo" Width="100" VisibleIndex="10">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                                <DataItemTemplate>
                                                                    <a href='../Purchase/TN_Purchase_Order.aspx?id=<%# Eval("PurchaseOrderID")%> &amp;FA_VFlag=1'
                                                                        target="_blank">
                                                                        <%#Eval("PONo")%>
                                                                    </a>
                                                                </DataItemTemplate>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Part No" FieldName="PartNo" Width="100" VisibleIndex="11">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Item" FieldName="ItemName" Width="160" VisibleIndex="12">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="UOM" FieldName="UOM" Width="60" VisibleIndex="13">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Qty" FieldName="Quantity" Width="90" VisibleIndex="14">
                                                                <HeaderStyle HorizontalAlign="Center" />

                                                                <CellStyle HorizontalAlign="Right">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Rate" FieldName="Rate" Width="100" VisibleIndex="15">
                                                                <HeaderStyle HorizontalAlign="Center" />

                                                                <CellStyle HorizontalAlign="Right">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Item Amount" FieldName="Amount" Width="110" VisibleIndex="16">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Right">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Total Qty" FieldName="TotalQuantity" Width="100" VisibleIndex="17">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Right">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                            <dxwgv:GridViewDataColumn Caption="Total Amount" FieldName="TotalAmount" Width="120" VisibleIndex="18">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Right">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>

                                                            <dxwgv:GridViewDataColumn Caption="Remarks" FieldName="Remarks" Width="300" VisibleIndex="19">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dxwgv:GridViewDataColumn>
                                                        </Columns>
                                                        <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True"
                                                            ShowGroupPanel="True" ShowHeaderFilterButton="True" />
                                                        <SettingsBehavior ColumnResizeMode="Control" />
                                                        <ClientSideEvents CustomizationWindowCloseUp="OnCustomizationWindowCloseUp" />
                                                        <Settings ShowHeaderFilterButton="true" />
                                                        <settingscustomizationwindow enabled="True" />
                                                        <SettingsPager AllButton-Visible="true" PrevPageButton-Visible="true" PageSize="10"
                                                            NextPageButton-Visible="true">
                                                        </SettingsPager>
                                                        <TotalSummary>
                                                            <dxwgv:ASPxSummaryItem DisplayFormat="Grand Total : " FieldName="ItemName" ShowInColumn="Item"
                                                                ShowInGroupFooterColumn="true" SummaryType="Count" />
                                                            <dxwgv:ASPxSummaryItem DisplayFormat="{0}" FieldName="Quantity" ShowInColumn="Qty"
                                                                ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                            <dxwgv:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="Amount" ShowInColumn="Item Amount"
                                                                ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                            <dxwgv:ASPxSummaryItem DisplayFormat="{0}" FieldName="TotalQuantity" ShowInColumn="Total Qty"
                                                                ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                            <dxwgv:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="TotalAmount" ShowInColumn="Total Amount"
                                                                ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                        </TotalSummary>
                                                        <Styles>
                                                            <Header Font-Bold="True" ForeColor="White" Wrap="False">
                                                            </Header>
                                                            <AlternatingRow Enabled="True">
                                                            </AlternatingRow>
                                                            <Cell Wrap="True">
                                                            </Cell>
                                                            <Footer HorizontalAlign="Right" ForeColor="White" Font-Bold="true">
                                                            </Footer>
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
    <asp:UpdateProgress ID="udpMsg" runat="server" AssociatedUpdatePanelID="UpdatePanelSecond">
        <ProgressTemplate>
            <div id="progressBackgroundFilter">
            </div>
            <div id="processMessage">
                Loading&#8230;<br />
                <br />
                <img src="../images/Progress.gif" alt="" id="Progress" /></div>
            &nbsp;</ProgressTemplate>
    </asp:UpdateProgress>

    <dx:ASPxGridViewExporter ID="gvExport_DCPurchase" TopMargin="19" LeftMargin="19"
        RightMargin="19" BottomMargin="19" runat="server">
        <PageHeader>
            <Font Size="Smaller"></Font>
        </PageHeader>
        <PageFooter>
            <Font Size="Smaller"></Font>
        </PageFooter>
    </dx:ASPxGridViewExporter>
    </div>
    </div>
</asp:Content>

