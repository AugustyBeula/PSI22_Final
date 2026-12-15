<%@ Page Title="Purchase Bill Register New" Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_PurchaseBillRegister_DevEx.aspx.vb" Inherits="Reports_RP_PurchaseBillRegister_DevEx" %>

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

    <script language='javascript' src="../js/RP_PurchaseBillRegister.js?v=2.1" type="text/javascript"></script>

    <!-- Redesign: same look as Reports/RP_PurchaseRegister_Devexp.aspx (qsx header +
         cards, Quotation Followup grid skin).
         Original markup: RP_PurchaseBillRegister_DevEx.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* Header Filter toggle: one-character gap between the box and "Filter",
           and the whole toggle moved 15px in from the Export controls. */
        .qtn-app .qrg-filtertoggle { margin-right: 15px; }
        .qtn-app .qrg-filtertoggle input[type="checkbox"] { margin: 0 .4em 0 0 !important; }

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
        /* Loading popup: centre the text and the spinner. */
        #processMessage { text-align: center; }
        #processMessage img { display: block; margin: 0 auto; }
    </style>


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
                <div class="qsx-header__icon">&#129534;</div>
                <div>
                    <div class="qs-title">Purchase Bill Register</div>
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
                        <td class="head">Purchase Bill Register New</td>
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
                    <asp:HiddenField ID="hidSuppRefNo" runat="server" />
                    <asp:HiddenField ID="hidCustCheck" runat="server" />
                    <asp:HiddenField ID="hidCustCheckChanged" runat="server" />
                    <asp:HiddenField ID="hidSuppRefNoID" runat="server" />
                    <asp:HiddenField ID="HiddenField3" runat="server" />
                    <asp:HiddenField ID="hidSupplierID" runat="server" />
                    <asp:HiddenField ID="HidFinYear" runat="server" />
                    <asp:HiddenField ID="hidCurDate" runat="server" />
                    <asp:HiddenField ID="hidScreenwidth" runat="server" />
                    <asp:HiddenField ID="hiddetail" runat="server" />
                    <%--<asp:HiddenField ID="hidrights" runat="server" />--%>
                        </td>
                    </tr>
                    <!--Filter-->
                    <tr>
                        <td>
                            <div class="qs-card qs-gap qsx-filtercard">
                                <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filter</div>
                                <div class="qs-card__body">
                        <asp:Panel ID="PnlDateFilter" runat="server">
                                <div class="qrg-err">
                                    <asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg"></asp:Label>
                                </div>
                                <div class="qrg-fgrid">
                                    <%-- Row 1 --%>
                                    <span class="qs-label">V.No From</span>
                                    <div>
                                        <asp:TextBox ID="txtVoucherFrom" runat="server" BorderWidth="1px" onkeypress="if (isNaN( String.fromCharCode(event.keyCode) )) return false;" CssClass="txtbox"
                                            MaxLength="50" Width="81px" TabIndex="2"></asp:TextBox>
                                    </div>
                                    <span class="qs-label">V.No To</span>
                                    <div>
                                        <asp:TextBox ID="txtVoucherTo" runat="server" BorderWidth="1px" onkeypress="if (isNaN( String.fromCharCode(event.keyCode) )) return false;" CssClass="txtbox"
                                            MaxLength="50" Width="81px" TabIndex="3"></asp:TextBox>
                                    </div>
                                    <span class="qs-label">Date From</span>
                                    <div class="qrg-date">
                                        <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" width="81px"
                                            maxlength="50" borderwidth="1px" type="text" readonly="readOnly" />
                                        <button id="btndtfrm" value="..." type="reset" causesvalidation="false" class="btn" tabindex="4" title="Pick date">&#128197;</button>
                                    </div>
                                    <span class="qs-label">Date To</span>
                                    <div class="qrg-date">
                                        <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50" width="81px"
                                            enabled="false" class="txtbox_date" type="text" readonly="readOnly" />
                                        <button class="btn" id="btnreqdt" type="reset" value="..." causesvalidation="false" tabindex="5" title="Pick date">&#128197;</button>
                                    </div>
                                    <%-- Row 2 --%>
                                    <span class="qs-label">Supplier</span>
                                    <div class="qrg-cust">
                                        <usrctrl:SearchList ID="usrctrlSupplier" runat="server" MaxLength="50" UsrCtrlWidth="275"
                                            ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnSupplierSelected();" WebServiceName="SearchList"
                                            WebFunctionName="GetSuppData" UsrCtrlListWidth="275" TabIndex="6"></usrctrl:SearchList>
                                        <asp:HiddenField ID="hidSupplier" runat="server" />
                                    </div>
                                    <span class="qs-label">Supp. Ref No</span>
                                    <div>
                                        <asp:TextBox ID="txtsuprefno" runat="server" CssClass="txtbox" onkeypress="return alpha(event)" TabIndex="7"></asp:TextBox>
                                        <asp:HiddenField ID="HiddenField1" runat="server" />
                                    </div>
                                    <span class="qs-label">Order By</span>
                                    <div>
                                        <asp:DropDownList ID="cboOrderBy" runat="server" TabIndex="8" CssClass="txtbox">
                                            <asp:ListItem Value="1" Text="V.No"></asp:ListItem>
                                            <asp:ListItem Value="2">V.Date</asp:ListItem>
                                            <asp:ListItem Value="3">Supplier</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <span class="qs-label">Sort By</span>
                                    <div>
                                        <asp:DropDownList ID="cboOrder" runat="server" TabIndex="9" CssClass="txtbox">
                                            <asp:ListItem value="-1">Desc</asp:ListItem>
                                            <asp:ListItem Value="1" Text="Asc"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <%-- Row 3 --%>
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
                                    <asp:Button ID="btnSearch" runat="server" CssClass="btn" OnClientClick="return fnvnovalidate();" TabIndex="18" Text="Search" Width="55" />
                                    <asp:Button ID="btnClear" runat="server" CssClass="btn" OnClientClick="return fnctrlclear();" TabIndex="19" Text="Clear" Width="55" />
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
                                <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Purchase Bills</div>
                                <div class="qs-card__body" id="qsxRepBody">
                                    <div class="qrg-gridtools">
                        <dx:ASPxButton ID="buttonToggleCustomWindow" runat="server" Text="Show Customization Window"
                            AutoPostBack="false" TabIndex="20" ClientInstanceName="btnToggleCustomWindow">
                            <ClientSideEvents Click="function(s, e) {OnBtnToggleCustomWindowClick(s,e);}" />
                        </dx:ASPxButton>
                                    </div>
                                    <asp:UpdatePanel ID="UpnlgrdMaster" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:Panel ID="PnlMaster" runat="server">

                                                <dxwgv:ASPxGridView ID="gv_PurchaseBillRegisterMaster" ClientInstanceName="gv_PurchaseBillRegisterMaster" KeyFieldName="DCPurchaseBillID" runat="server" AutoGenerateColumns="false" Width="100%" CssClass="qfu-grid">
                                                    <ClientSideEvents CustomizationWindowCloseUp="OnCustomizationWindowCloseUp" />
                                                    <settingscustomizationwindow enabled="True" />
                                                    <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True" HorizontalScrollBarMode="Auto"
                                                        ShowGroupPanel="True" ShowHeaderFilterButton="True" />
                                                    <SettingsPager AllButton-Visible="true" PrevPageButton-Visible="true" PageSize="10"
                                                        NextPageButton-Visible="true">
                                                    </SettingsPager>
                                                    <Columns>

                                                        <dxwgv:GridViewDataColumn runat="Server" Caption="S.No"  Settings-AllowAutoFilter="False" Settings-AllowSort="False" Settings-AllowGroup="False" Settings-AllowHeaderFilter="False"  Width="50px">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Center">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>

                                                        <dxwgv:GridViewDataColumn runat="Server" Caption="V.No" Width="60px" FieldName="No">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Center">
                                                            </CellStyle>
                                                            <DataItemTemplate>
                                                                <a href='../Purchase/TN_Purchase_bill.aspx?id=<%# Eval("DCPurchaseBillID")%> &amp;FA_VFlag=1'
                                                                    target="_blank">
                                                                    <%#Eval("No")%>
                                                                </a>
                                                            </DataItemTemplate>
                                                        </dxwgv:GridViewDataColumn>

                                                        <dxwgv:GridViewDataDateColumn runat="Server" Caption="Date" Width="100px" Settings-AllowAutoFilter="false" SettingsHeaderFilter-DateRangePickerSettings-DisplayFormatString="DD-MMM-YYYY" FieldName="Date">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Center">
                                                            </CellStyle>
                                                            <PropertiesDateEdit DisplayFormatString="dd-MMM-yyyy" EditFormat="Custom" EditFormatString="dd-MMM-yyyy">
                                                            </PropertiesDateEdit>
                                                        </dxwgv:GridViewDataDateColumn>


                                                        <dxwgv:GridViewDataColumn runat="Server" Caption="Supplier" Width="250px" FieldName="SuppName">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>


                                                        <dxwgv:GridViewDataColumn runat="Server" Caption="Supp Ref No" Width="100px" FieldName="SuppRefNo">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>

                                                        <dxwgv:GridViewDataDateColumn runat="Server" Caption="Supp Ref Date" Settings-AllowAutoFilter="false" Width="120px" FieldName="SuppRefDate">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Center">
                                                            </CellStyle>
                                                            <PropertiesDateEdit DisplayFormatString="dd-MMM-yyyy" EditFormat="Custom" EditFormatString="dd-MMM-yyyy">
                                                            </PropertiesDateEdit>
                                                        </dxwgv:GridViewDataDateColumn>

                                                        <dxwgv:GridViewDataColumn runat="Server" Caption="Type"  Width="70px" FieldName="Type">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>

                                                        <dxwgv:GridViewDataColumn runat="Server" Caption="Reference"   Width="200px" FieldName="Reference">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>

                                                        <dxwgv:GridViewDataColumn runat="Server" Caption="Tot Qty"  Width="100px" FieldName="TotalQuantity">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>



                                                        <dxwgv:GridViewDataColumn runat="Server" Caption="Tot Amt"  Width="100px" FieldName="TotalAmount">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>

                                                        <dxwgv:GridViewDataColumn runat="Server" Caption="Tot Tax Amt"  Width="100px" FieldName="TotalTaxAmount">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataColumn runat="Server" Caption="Tot Other Amt"  Width="110px" FieldName="TotalOtherAmount">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>



                                                        <dxwgv:GridViewDataColumn runat="Server" Caption="Grand Tot Amt"  Width="150px" FieldName="GrandTotalAmount">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>


                                                        <dxwgv:GridViewDataColumn runat="Server" Caption="Remarks"  Width="200px" FieldName="Remarks">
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
                                                        <dx:ASPxSummaryItem  DisplayFormat="{0:n2}" FieldName="TotalOtherAmount" ShowInColumn="TotalOtherAmount"
                                                            ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                        <dx:ASPxSummaryItem  DisplayFormat="{0:n2}" FieldName="TotalTaxAmount" ShowInColumn="TotalTaxAmount"
                                                            ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                        <dx:ASPxSummaryItem  DisplayFormat="{0:n2}" FieldName="TotalAmount" ShowInColumn="TotalAmount"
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
                                    <asp:UpdatePanel ID="UpnlgrdDetail" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:Panel ID="pnlDetailed" runat="server">
                                                <dxwgv:ASPxGridView ID="gv_PurchaseBillRegister" ClientInstanceName="gv_PurchaseBillRegister" KeyFieldName="DCPurchaseBillID" runat="server" AutoGenerateColumns="false" Width="100%" CssClass="qfu-grid">

                                                    <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True" HorizontalScrollBarMode="Auto"
                                                        ShowGroupPanel="True" ShowHeaderFilterButton="True" />
                                                    <SettingsPager AllButton-Visible="true" PrevPageButton-Visible="true" PageSize="10"
                                                        NextPageButton-Visible="true">
                                                    </SettingsPager>
                                                    <Columns>

                                                        <dxwgv:GridViewDataColumn runat="Server" Caption="S.No" Settings-AllowAutoFilter="False" Settings-AllowSort="False" Settings-AllowGroup="False" Settings-AllowHeaderFilter="False"  Width="50px">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Center">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>




                                                        <dxwgv:GridViewDataColumn runat="Server" Caption="V.No"  Width="60px" FieldName="No">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Center">
                                                            </CellStyle>
                                                            <DataItemTemplate>
                                                                <a href='../Purchase/TN_Purchase_bill.aspx?id=<%# Eval("DCPurchaseBillID")%> &amp;FA_VFlag=1'
                                                                    target="_blank">
                                                                    <%#Eval("No")%>
                                                                </a>
                                                            </DataItemTemplate>
                                                        </dxwgv:GridViewDataColumn>

                                                        <dxwgv:GridViewDataDateColumn runat="Server" Caption="Date" Settings-AllowAutoFilter="false" Width="100px" FieldName="Date">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Center">
                                                            </CellStyle>
                                                            <PropertiesDateEdit DisplayFormatString="dd-MMM-yyyy" EditFormat="Custom" EditFormatString="dd-MMM-yyyy">
                                                            </PropertiesDateEdit>
                                                        </dxwgv:GridViewDataDateColumn>


                                                        <dxwgv:GridViewDataColumn runat="Server" Caption="Supplier" Width="250px" FieldName="SuppName">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>


                                                        <dxwgv:GridViewDataColumn runat="Server" Caption="Supp Ref No" Width="100px" FieldName="SuppRefNo">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>

                                                        <dxwgv:GridViewDataDateColumn runat="Server" Caption="Supp Ref Date" Settings-AllowAutoFilter="false" Width="120px" FieldName="SuppRefDate">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="center">
                                                            </CellStyle>
                                                            <PropertiesDateEdit DisplayFormatString="dd-MMM-yyyy" EditFormat="Custom" EditFormatString="dd-MMM-yyyy">
                                                            </PropertiesDateEdit>
                                                        </dxwgv:GridViewDataDateColumn>



                                                        <dxwgv:GridViewDataColumn runat="Server" Caption="Type" Width="70px" FieldName="Type">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>

                                                        <dxwgv:GridViewDataColumn runat="Server" Caption="Reference"  Width="200px" FieldName="Reference">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataColumn runat="Server" Caption="DCP No" Width="70px" FieldName="DCPNO">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Center">
                                                            </CellStyle>
                                                            <DataItemTemplate>
                                                                <a href='../Purchase/TN_DC_Purchase.aspx?id=<%# Eval("DCPurchaseID")%> &amp;FA_VFlag=1'
                                                                    target="_blank">
                                                                    <%#Eval("DCPNO")%>
                                                                </a>
                                                            </DataItemTemplate>
                                                        </dxwgv:GridViewDataColumn>

                                                        <dxwgv:GridViewDataColumn runat="Server" Caption="Po Ref" Width="70px" FieldName="PORef">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Center">
                                                            </CellStyle>
                                                            <DataItemTemplate>
                                                                <a href='../Purchase/TN_Purchase_Order.aspx?id=<%# Eval("PurchaseOrderID")%> &amp;FA_VFlag=1'
                                                                    target="_blank">
                                                                    <%#Eval("PORef")%>
                                                                </a>
                                                            </DataItemTemplate>
                                                        </dxwgv:GridViewDataColumn>


                                                        <dxwgv:GridViewDataColumn runat="Server" Caption="Part No" Width="100px" FieldName="ItemCode">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>

                                                        <dxwgv:GridViewDataColumn runat="Server" Caption="Item" Width="200px" FieldName="ItemDesc">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>

                                                        <dxwgv:GridViewDataColumn runat="Server" Caption="UOM"  Width="100px" FieldName="UOM">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>

                                                        <dxwgv:GridViewDataColumn runat="Server" Caption="HSN/SAC"  Width="100px" FieldName="Commoditycode">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>

                                                        <dxwgv:GridViewDataColumn runat="Server" Caption="Tax"  Width="50px" FieldName="Tax">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="right">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>

                                                        <dxwgv:GridViewDataColumn runat="Server" Caption="Dis%"  Width="60px" FieldName="DiscountPercent">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="right">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>

                                                        <dxwgv:GridViewDataColumn runat="Server" Caption="Dis Amt"  Width="100px" FieldName="DiscountAmount">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="right">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>

                                                        <dxwgv:GridViewDataColumn runat="Server" Caption="Qty"  Width="100px" FieldName="Quantity">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="right">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>



                                                        <dxwgv:GridViewDataColumn runat="Server" Caption="Rate"  Width="100px" FieldName="Rate">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="right">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>

                                                        <dxwgv:GridViewDataColumn runat="Server" Caption="Item Amount"  Width="110px" FieldName="ItemAmount">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="right">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataColumn runat="Server" Caption="Tax Amount" Width="100px" FieldName="TaxAmount">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="right">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>



                                                        <dxwgv:GridViewDataColumn runat="Server" Caption="Other Amount"  Width="150px" FieldName="OtherAmount">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="right">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>

                                                         <dxwgv:GridViewDataColumn runat="Server" Caption="Tot Qty"  Width="100px" FieldName="TotalQuantity">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>



                                                        <dxwgv:GridViewDataColumn runat="Server" Caption="Tot Amt"  Width="100px" FieldName="TotalAmount">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>

                                                         <dxwgv:GridViewDataColumn runat="Server" Caption="Tot Tax Amt"  Width="100px" FieldName="TotalTaxAmount">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataColumn runat="Server" Caption="Tot Other Amt"  Width="110px" FieldName="TotalOtherAmount">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>

                                                        <dxwgv:GridViewDataColumn runat="Server" Caption="Grand Tot Amt"  Width="150px" FieldName="GrandTotalAmount">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>


                                                        <dxwgv:GridViewDataColumn runat="Server" Caption="Remarks"  Width="200px" FieldName="Remarks">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>

                                                    </Columns>

                                                    <TotalSummary>
                                                        <dx:ASPxSummaryItem DisplayFormat="Grand Total : " FieldName="Commoditycode" ShowInColumn="HSN/SAC"
                                                            ShowInGroupFooterColumn="true" SummaryType="Count" />
                                                        <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="DiscountAmount" ShowInColumn="Dis Amt"
                                                            ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                        <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="OtherAmount" ShowInColumn="OtherAmount"
                                                            ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                        <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="TaxAmount" ShowInColumn="TaxAmount"
                                                            ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                        <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="ItemAmount" ShowInColumn="ItemAmount"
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

    <dx:ASPxGridViewExporter ID="gvExport_PurchaseBill" TopMargin="19" LeftMargin="19"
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
