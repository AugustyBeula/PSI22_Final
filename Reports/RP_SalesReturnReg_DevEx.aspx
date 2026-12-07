<%@ Page Title="Sales Return Register new" Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_SalesReturnReg_DevEx.aspx.vb" Inherits="Reports_RP_SalesReturn_DevEx" %>

<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Header" Src="~/Usr_Ctrl/UsrCtrk_ItemSearchQuery_Stock_Property.ascx" %>


<%@ Register Assembly="DevExpress.Web.v19.2" Namespace="DevExpress.Web"
    TagPrefix="dxe" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxtc" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxw" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar.js?v=1.1" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>

    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>


    <script language='javascript' src="../js/RP_SalesReturnReg_DevEx.js?v=1.4" type="text/javascript"></script>

    <!-- Redesign: same look as Reports/RP_SalesDeliveryReg_DevEx.aspx (qsx header +
         cards, Quotation Followup grid skin).
         Original markup: RP_SalesReturnReg_DevEx.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* Header Filter toggle: one-character gap between the box and "Filter",
           and the whole toggle moved 15px in from the Export controls. */
        .qtn-app .qrg-filtertoggle { margin-right: 15px; }
        .qtn-app .qrg-filtertoggle input[type="checkbox"] { margin: 0 .4em 0 0 !important; }

        /* Item property panel (same as the Sales Delivery registers): the top row and
           the property DataList rows are separate tables. Give both the same
           label | field widths so the columns line up, and collapse the empty
           cells the DataList puts before each label. */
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
                <div class="qsx-header__icon">&#8634;</div>
                <div>
                    <div class="qs-title">Sales Return Register</div>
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
            <table border="0" cellpadding="0" cellspacing="0" width="1500px" class="bor_table qsx-maintable" align="center">
                <tr style="display: none;">
                    <td class="head">Sales Return Register new</td>
                </tr>
                <tr>
                    <td>
                        <asp:HiddenField ID="hidCurrDt" runat="server" />
                        <asp:HiddenField ID="hidFinStartDate" runat="server" />
                        <asp:HiddenField ID="hidDefaultEndDate" runat="server" />
                        <asp:HiddenField ID="hidFinEndDate" runat="server" />
                        <asp:HiddenField ID="HiddenField2" runat="server" />
                        <asp:HiddenField ID="hidFromDte" runat="server" />
                        <asp:HiddenField ID="hidToDte" runat="server" />
                        <asp:HiddenField ID="hidCustCheck" runat="server" />
                        <asp:HiddenField ID="hidCustCheckChanged" runat="server" />
                        <asp:HiddenField ID="HiddenField3" runat="server" />
                        <asp:HiddenField ID="hidcustomerid" runat="server"></asp:HiddenField>
                        <asp:HiddenField ID="HidFinYear" runat="server" />
                        <asp:HiddenField ID="hidCurDate" runat="server" />
                        <asp:HiddenField ID="hidScreenwidth" runat="server" />
                        <asp:HiddenField ID="hiddetail" runat="server" />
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
                            <div class="qrg-fgrid" style="--qrg-cols:5; --qrg-fw:200px;">
                                <%-- Row 1 --%>
                                <span class="qs-label">V.No From</span>
                                <div>
                                    <asp:TextBox ID="txtVoucherFrom" runat="server" BorderWidth="1px" onkeypress="if (isNaN( String.fromCharCode(event.keyCode) )) return false;" CssClass="txtbox"
                                        MaxLength="50" Width="81px" TabIndex="1"></asp:TextBox>
                                </div>
                                <span class="qs-label">V.No To</span>
                                <div>
                                    <asp:TextBox ID="txtVoucherTo" runat="server" BorderWidth="1px" onkeypress="if (isNaN( String.fromCharCode(event.keyCode) )) return false;" CssClass="txtbox"
                                        MaxLength="50" Width="81px" TabIndex="2"></asp:TextBox>
                                </div>
                                <span class="qs-label">V.Date From</span>
                                <div class="qrg-date">
                                    <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" width="81px"
                                        maxlength="50" borderwidth="1px" type="text" readonly="readOnly" />
                                    <button id="btndtfrm" value="..." type="reset" causesvalidation="false" class="btn"
                                        tabindex="3" title="Pick date">&#128197;</button>
                                </div>
                                <span class="qs-label">V.Date To</span>
                                <div class="qrg-date">
                                    <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50" width="81px"
                                        enabled="false" class="txtbox_date" type="text" readonly="readOnly" />
                                    <button class="btn" id="btnreqdt" type="reset" value="..." causesvalidation="false"
                                        tabindex="4" title="Pick date">&#128197;</button>
                                </div>
                                <span class="qs-label">Customer</span>
                                <div class="qrg-cust">
                                    <usrctrl:SearchList ID="usrctrlCustomer" runat="server" TabIndex="5" ValidateJsFn="fnCustomerValidate();"
                                        WebServiceName="SearchList" WebFunctionName="fnCustomers" ItemSelectedJsFn="fnCustSelected();"
                                        DelayTime="250" ListHeight="75" MaxLength="50" UsrCtrlWidth="200"></usrctrl:SearchList>
                                    <asp:HiddenField ID="hidCustomer" runat="server" />
                                </div>
                                <%-- Row 2 --%>
                                <span class="qs-label">Order By</span>
                                <div>
                                    <asp:DropDownList ID="cboOrderBy" runat="server" TabIndex="6" CssClass="txtbox">
                                        <asp:ListItem Value="1" Text="V.No"></asp:ListItem>
                                        <asp:ListItem Value="2">V.Date</asp:ListItem>
                                        <asp:ListItem Value="3">Customer</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <span class="qs-label">Sort By</span>
                                <div>
                                    <asp:DropDownList ID="cboOrder" runat="server" TabIndex="7" CssClass="txtbox">
                                        <asp:ListItem Value="-1">Desc</asp:ListItem>
                                        <asp:ListItem Value="1" Text="Asc"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <span class="qs-label">Stock Point</span>
                                <div>
                                    <asp:DropDownList ID="cboStockPoint" TabIndex="8" runat="server" CssClass="txtbox">
                                    </asp:DropDownList>
                                </div>
                                <span class="qs-label">Type</span>
                                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="cboType" runat="server" TabIndex="9" CssClass="txtbox">
                                            <asp:ListItem Value="-1">All</asp:ListItem>
                                            <asp:ListItem Value="1">Cash</asp:ListItem>
                                            <asp:ListItem Value="2">Credit</asp:ListItem>
                                        </asp:DropDownList>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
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
                                <asp:Button ID="btnSearch" runat="server" CssClass="btn" OnClientClick="return fnvnovalidate();" TabIndex="18" Text="Search" Width="50px" />
                                <asp:Button ID="btnClear" runat="server" CssClass="btn" OnClientClick="return fnctrlclear();" TabIndex="19" Text="Clear" Width="50px" />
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
                            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Sales Returns</div>
                            <div class="qs-card__body" id="qsxRepBody">
                                <div class="qrg-gridtools">
                                    <dx:ASPxButton ID="buttonToggleCustomWindow" runat="server" Text="Show Customization Window"
                                        AutoPostBack="false" TabIndex="20" ClientInstanceName="btnToggleCustomWindow">
                                        <ClientSideEvents Click="function(s, e) {OnBtnToggleCustomWindowClick(s,e);}" />
                                    </dx:ASPxButton>
                                </div>

                                <!--Master Report-->
                                <asp:UpdatePanel ID="UpnlgrdMaster" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:Panel ID="PnlMaster" runat="server" Wrap="False">
                                            <dxwgv:ASPxGridView ID="gv_SalesReturnRegisterMaster" ClientInstanceName="gv_SalesReturnRegisterMaster" runat="server" AutoGenerateColumns="false" Width="100%" CssClass="qfu-grid">
                                                <ClientSideEvents CustomizationWindowCloseUp="OnCustomizationWindowCloseUp" />
                                                <settingscustomizationwindow enabled="True" />
                                                <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True" HorizontalScrollBarMode="Auto"
                                                    ShowGroupPanel="True" ShowHeaderFilterButton="True" />
                                                <SettingsPager AllButton-Visible="true" PrevPageButton-Visible="true" PageSize="10"
                                                    NextPageButton-Visible="true">
                                                </SettingsPager>
                                                <Columns>
                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="S.No" Settings-AllowAutoFilter="False" Settings-AllowSort="False" Settings-AllowGroup="False" Settings-AllowHeaderFilter="False" Width="50px">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Center">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>

                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="V.No" Width="60px" FieldName="No">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Center">
                                                        </CellStyle>
                                                        <DataItemTemplate>
                                                            <a href='../Sales/TN_Sales_Return.aspx?id=<%# Eval("SaleReturnID")%> &amp;FA_VFlag=1'
                                                                target="bor_blank">
                                                                <%#Eval("No")%>
                                                            </a>
                                                        </DataItemTemplate>

                                                    </dxwgv:GridViewDataColumn>

                                                    <dxwgv:GridViewDataDateColumn runat="Server" Caption="Date" Width="100px" Settings-AllowAutoFilter="false" SettingsHeaderFilter-DateRangePickerSettings-DisplayFormatString="DD-MMM-YYYY" FieldName="Date">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Center">
                                                        </CellStyle>
                                                        <PropertiesDateEdit DisplayFormatString="dd-MMM-yyyy" EditFormat="Custom" EditFormatString="dd-MMM-yyyy"></PropertiesDateEdit>
                                                    </dxwgv:GridViewDataDateColumn>

                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Customer" Width="250px" FieldName="Customer">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Customer Address" Width="200px" FieldName="CustAddress">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="left">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="City" Width="150px" FieldName="City">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="left">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Pincode" Width="100px" FieldName="Pincode">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="left">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>


                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Stock Point" Width="150px" FieldName="Stock Point">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="left">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>



                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Reference" Width="200px" FieldName="Reference">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="left">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>


                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Invoice No" Width="90px" FieldName="InvoiceNo">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Center">
                                                        </CellStyle>
                                                        <DataItemTemplate>
                                                            <a href='../Sales/TN_InvoiceV1.aspx?id=<%# Eval("SaleID")%> &amp;FA_VFlag=1'
                                                                target="bor_blank">
                                                                <%#Eval("InvoiceNo")%>
                                                            </a>
                                                        </DataItemTemplate>
                                                    </dxwgv:GridViewDataColumn>

                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Type" Width="100px" FieldName="Type">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="left">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>

                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Tot Qty" Width="100px" FieldName="TotalQuantity">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Right">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>



                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Tot Amt" Width="100px" FieldName="TotalAmount">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Right">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>

                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Tot Other Amt" Width="110px" FieldName="TotalOtherAmount">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Right">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>

                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Tot Tax Amt" Width="100px" FieldName="TotalTaxAmount">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Right">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                       <dxwgv:GridViewDataColumn runat="Server" Caption="Roundoff" Width="100px" FieldName="RoundOff">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Right">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>

                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Grand Tot Amt" Width="150px" FieldName="GrandTotalAmount">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Right">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>


                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Remarks" Width="200px" FieldName="Remarks">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="left">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>

                                                </Columns>

                                                <TotalSummary>
                                                    <dx:ASPxSummaryItem DisplayFormat="Grand Total : " FieldName="Reference" ShowInColumn="Reference"
                                                        ShowInGroupFooterColumn="true" SummaryType="Count" />
                                                    <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="GrandTotalAmount" ShowInColumn="GrandTotalAmount"
                                                        ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                    <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="TotalOtherAmount" ShowInColumn="TotalOtherAmount"
                                                        ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                    <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="TotalTaxAmount" ShowInColumn="TotalTaxAmount"
                                                        ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                    <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="TotalAmount" ShowInColumn="TotalAmount"
                                                        ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                    <dx:ASPxSummaryItem DisplayFormat="{0}" FieldName="TotalQuantity" ShowInColumn="TotalQuantity"
                                                        ShowInGroupFooterColumn="true" SummaryType="Sum" />

                                                </TotalSummary>
                                                <Styles>
                                                    <Header Font-Bold="True" ForeColor="White" Wrap="False"></Header>
                                                    <AlternatingRow Enabled="True"></AlternatingRow>
                                                    <Footer HorizontalAlign="Right" ForeColor="White" Font-Bold="true"></Footer>
                                                </Styles>
                                                <settingscustomizationwindow enabled="true" />
                                                <Settings ShowFilterRow="true" ShowGroupPanel="true" ShowFilterRowMenu="true" ShowFooter="true"
                                                    ShowFilterBar="Visible" ShowHeaderFilterButton="true" />
                                                <Settings ShowGroupPanel="true" ShowHeaderFilterButton="true" />
                                                <SettingsBehavior ColumnResizeMode="Control" />
                                            </dxwgv:ASPxGridView>
                                        </asp:Panel>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                                <!--/Master Report-->

                                <!--Detailed Report-->
                                <asp:UpdatePanel ID="UpnlgrdDetail" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:Panel ID="pnlDetailed" runat="server" Wrap="true">
                                            <dxwgv:ASPxGridView ID="gv_SalesReturnRegisterDetail" ClientInstanceName="gv_SalesReturnRegisterDetail" runat="server" AutoGenerateColumns="false" Width="100%" CssClass="qfu-grid">
                                                <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True" HorizontalScrollBarMode="Auto"
                                                    ShowGroupPanel="True" ShowHeaderFilterButton="True" />
                                                <SettingsPager AllButton-Visible="true" PrevPageButton-Visible="true" PageSize="10"
                                                    NextPageButton-Visible="true">
                                                </SettingsPager>
                                                <Columns>

                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="S.No" Settings-AllowAutoFilter="False" Settings-AllowSort="False" Settings-AllowGroup="False" Settings-AllowHeaderFilter="False" Width="50px">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Center">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>

                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="V.No" Width="60px" FieldName="No">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Center">
                                                        </CellStyle>
                                                        <DataItemTemplate>
                                                            <a href='../Sales/TN_Sales_Return.aspx?id=<%# Eval("SaleReturnID")%> &amp;FA_VFlag=1'
                                                                target="bor_blank">
                                                                <%#Eval("No")%>
                                                            </a>
                                                        </DataItemTemplate>

                                                    </dxwgv:GridViewDataColumn>

                                                    <dxwgv:GridViewDataDateColumn runat="Server" Caption="Date" Width="100px" Settings-AllowAutoFilter="false" SettingsHeaderFilter-DateRangePickerSettings-DisplayFormatString="DD-MMM-YYYY" FieldName="Date">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Center">
                                                        </CellStyle>
                                                        <PropertiesDateEdit DisplayFormatString="dd-MMM-yyyy" EditFormat="Custom" EditFormatString="dd-MMM-yyyy"></PropertiesDateEdit>
                                                    </dxwgv:GridViewDataDateColumn>

                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Customer" Width="250px" FieldName="Customer">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>


                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Customer Address" Width="200px" FieldName="CustAddress">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="left">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="City" Width="150px" FieldName="City">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="left">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Pincode" Width="100px" FieldName="Pincode">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="left">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>

                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Stock Point" Width="150px" FieldName="Stockpoint">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="left">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>



                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Reference" Width="200px" FieldName="Reference">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="left">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>


                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Invoice No" Width="90px" FieldName="InvoiceNo">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Center">
                                                        </CellStyle>

                                                        <DataItemTemplate>
                                                            <a href='../Sales/TN_InvoiceV1.aspx?id=<%# Eval("SaleID")%> &amp;FA_VFlag=1'
                                                                target="bor_blank">
                                                                <%#Eval("InvoiceNo")%>
                                                            </a>
                                                        </DataItemTemplate>
                                                    </dxwgv:GridViewDataColumn>

                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Type" Width="70px" FieldName="Type">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="left">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>

                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="SO Ref" Width="70px" FieldName="SORef">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Center">
                                                        </CellStyle>

                                                        <DataItemTemplate>
                                                            <a href='../Sales/TN_Sales_Order.aspx?id=<%# Eval("SaleOrderID")%> &amp;FA_VFlag=1'
                                                                target="bor_blank">
                                                                <%#Eval("SORef")%>
                                                            </a>
                                                        </DataItemTemplate>
                                                    </dxwgv:GridViewDataColumn>


                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Part No" Width="100px" FieldName="Partno">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="left">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>





                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Item" Width="200px" FieldName="Item">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="left">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>


                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="UOM" Width="100px" FieldName="UOM">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="left">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>

                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Tax%" Width="70px" FieldName="Tax%">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="right">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>

                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="HSN/SAC" Width="100px" FieldName="HSN/SAC">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="left">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>




                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Qty" Width="100px" FieldName="Quantity">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="right">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>

                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Rate" Width="100px" FieldName="Rate">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="right">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>

                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Item Amount" Width="110px" FieldName="Amount_Item">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="right">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Tax Amount" Width="100px" FieldName="Amount_Tax">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="right">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>

                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Other Amount" Width="150px" FieldName="Amount_Other">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="right">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>

                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Tot Qty" Width="100px" FieldName="TotalQuantity">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Right">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>



                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Tot Amt" Width="100px" FieldName="TotalAmount">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Right">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>

                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Tot Other Amt" Width="110px" FieldName="TotalOtherAmount">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Right">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>

                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Tot Tax Amt" Width="100px" FieldName="TotalTaxAmount">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Right">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>

                                                     <dxwgv:GridViewDataColumn runat="Server" Caption="Roundoff" Width="100px" FieldName="RoundOff">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Right">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>


                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Grand Tot Amt" Width="150px" FieldName="GrandTotalAmount">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Right">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>

                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Remarks" Width="200px" FieldName="Remarks">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="left">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>

                                                </Columns>

                                                <TotalSummary>
                                                    <dx:ASPxSummaryItem DisplayFormat="Grand Total : " FieldName="Item" ShowInColumn="Item"
                                                        ShowInGroupFooterColumn="true" SummaryType="Count" />
                                                    <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="Amount_Other" ShowInColumn="Other Amount"
                                                        ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                    <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="Amount_Tax" ShowInColumn="Tax Amount"
                                                        ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                    <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="Amount_Item" ShowInColumn="Item Amount"
                                                        ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                    <dx:ASPxSummaryItem DisplayFormat="{0}" FieldName="Quantity" ShowInColumn="Quantity"
                                                        ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                    <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="GrandTotalAmount" ShowInColumn="GrandTotalAmount"
                                                        ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                    <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="TotalOtherAmount" ShowInColumn="TotalOtherAmount"
                                                        ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                    <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="TotalTaxAmount" ShowInColumn="TotalTaxAmount"
                                                        ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                    <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="TotalAmount" ShowInColumn="TotalAmount"
                                                        ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                    <dx:ASPxSummaryItem DisplayFormat="{0}" FieldName="TotalQuantity" ShowInColumn="TotalQuantity"
                                                        ShowInGroupFooterColumn="true" SummaryType="Sum" />

                                                </TotalSummary>
                                                <Styles>
                                                    <Header Font-Bold="True" ForeColor="White" Wrap="False"></Header>
                                                    <AlternatingRow Enabled="True"></AlternatingRow>
                                                    <Footer HorizontalAlign="Right" ForeColor="White" Font-Bold="true"></Footer>
                                                </Styles>
                                                <settingscustomizationwindow enabled="true" />
                                                <Settings ShowFilterRow="true" ShowGroupPanel="true" ShowFilterRowMenu="true" ShowFooter="true"
                                                    ShowFilterBar="Visible" ShowHeaderFilterButton="true" />
                                                <Settings ShowGroupPanel="true" ShowHeaderFilterButton="true" />
                                                <SettingsBehavior ColumnResizeMode="Control" />
                                            </dxwgv:ASPxGridView>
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
    <dx:ASPxGridViewExporter ID="gvExport_SaleReturnDev" TopMargin="19" LeftMargin="19"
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
