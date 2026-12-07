<%@ Page Title="Sales Invoice Register New" Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="RP_SalesInvoiceRegisterNew.aspx.vb" Inherits="Reports_RP_SalesInvoiceRegisterNew" %>

<%@ Register Assembly="DevExpress.Web.v19.2" Namespace="DevExpress.Web"
    TagPrefix="dxe" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxtc" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxw" %>

<%@ Register TagPrefix="usrctrl" TagName="CustomerProperty" Src="~/Usr_Ctrl/UsrCtrk_CustProperty_Search.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>

    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>

    <script language='javascript' src="../js/UsrCtrlCustProperty.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_SalesinvRegisternew.js?v=3.3" type="text/javascript"></script>

    <!-- Redesign: same look as Reports/RP_SalesDeliveryReg_DevEx.aspx (qsx header +
         cards, Quotation Followup grid skin).
         Original markup: RP_SalesInvoiceRegisterNew.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* The code-behind and scrResolution() set this panel to the screen width in px;
           keep it inside the card instead (the grid scrolls sideways). */
        .qtn-app [id$="pnlIndentInvoice"] { width: 100% !important; }

        /* Export button: report-redesign.css styles "btn_Export"; this page's button is btn_export. */
        .qtn-app .qrg-tools input[id$="btn_export"] {
            height: 26px; padding: 0 16px; border: 0 !important; border-radius: 13px;
            background: #ffb547 !important; background-image: none !important; color: #2a1a00 !important;
            font-weight: 600; font-size: 13px; cursor: pointer; box-shadow: 0 1px 3px rgba(0,0,0,.2); width: auto !important;
        }
        .qtn-app .qrg-tools input[id$="btn_export"]:hover { background: #ffc66e !important; }

        /* Header Filter toggle: one-character gap between the box and "Filter",
           and the whole toggle moved 15px in from the Export controls. */
        .qtn-app .qrg-filtertoggle { margin-right: 15px; }
        .qtn-app .qrg-filtertoggle input[type="checkbox"] { margin: 0 .4em 0 0 !important; }

        /* Customer Property Search block: same blue box, steel-blue title bar. */
        .qtn-app .qrg-custprop { margin-top: 10px; }
        .qtn-app .qrg-custprop table { width: auto !important; margin-left: auto; margin-right: auto; }
        .qtn-app .qrg-custprop > div > table,
        .qtn-app .qrg-custprop table[bgcolor] { min-width: 853px; border: 1px solid #7fa7d4; border-radius: 6px; overflow: hidden; }
        .qtn-app .qrg-custprop td.head {
            background: #24598c !important; color: #fff !important; text-align: center;
            font-weight: 700; font-size: 12px; letter-spacing: .3px; padding: 6px 10px; height: auto;
        }
        .qtn-app .qrg-custprop td.lbl {
            width: auto !important; text-align: right; white-space: nowrap;
            padding: 4px 8px 4px 12px !important;
        }
        .qtn-app .qrg-custprop td.lbl + td { width: auto !important; padding: 4px 4px 4px 0 !important; }
        .qtn-app .qrg-custprop td.lbl + td select { width: 200px !important; height: 26px; box-sizing: border-box; }
        .qtn-app .qrg-custprop td:not(.lbl):not(:has(*)) { padding: 0 !important; }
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
                <div class="qsx-header__icon">&#129534;</div>
                <div>
                    <div class="qs-title">Sales Invoice Register</div>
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
                    <span>Export Option</span>
                    <asp:DropDownList ID="cboEMode" runat="server" CssClass="txtbox" TabIndex="25">
                        <asp:ListItem Value="1">Master</asp:ListItem>
                        <asp:ListItem Value="2">Master &amp; Detail</asp:ListItem>
                    </asp:DropDownList>
                    <span>Export Type</span>
                    <asp:DropDownList ID="cboExport" runat="server" CssClass="txtbox" TabIndex="26">
                        <asp:ListItem Text="Pdf" Value="2"></asp:ListItem>
                        <asp:ListItem Text="Csv" Value="1"></asp:ListItem>
                        <asp:ListItem Text="Xls" Value="3"></asp:ListItem>
                        <asp:ListItem Text="Rtf" Value="4"></asp:ListItem>
                    </asp:DropDownList>
                    <asp:Button ID="btn_export" runat="server" Text="Export" CssClass="btn" TabIndex="29" />
                </div>
            </div>
        </div>

    <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
        <ContentTemplate>
            <table border="0" cellpadding="0" cellspacing="0" width="1500px" class="bor_table qsx-maintable" align="center">
                <tr style="display: none;">
                    <td class="head">Sales Invoice Register New</td>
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
                        <asp:HiddenField ID="hidSupplier" runat="server" />
                        <asp:HiddenField ID="hidSupplierID" runat="server" />
                        <asp:HiddenField ID="hidSupProf" runat="server"></asp:HiddenField>
                        <asp:HiddenField ID="hidSupProfID" runat="server"></asp:HiddenField>
                        <asp:HiddenField ID="hidctrlclear" runat="server"></asp:HiddenField>
                        <asp:HiddenField ID="hdnScreenwid" runat="server" />
                        <asp:HiddenField ID="hdnScreeheight" runat="server" />
                        <asp:HiddenField ID="hiditem" runat="server" />
                        <asp:HiddenField ID="hidExec" runat="server" />
                        <asp:HiddenField ID="hidExecname" runat="server" />
                        <asp:HiddenField ID="hidItemID" runat="server" />
                        <asp:HiddenField ID="hidoption" runat="server" />
                        <asp:HiddenField ID="hidCustID" runat="server" />
                        <asp:HiddenField ID="hidCustName" runat="server" />
                        <asp:HiddenField ID="hidPartNumber" runat="server" />
                        <asp:HiddenField ID="hidPartNumberID" runat="server" />
                    </td>
                </tr>
                <!--Filter-->
                <tr>
                    <td>
                        <div class="qrg-err">
                            <asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg"></asp:Label>
                            <asp:Label ID="lblItems" runat="server" CssClass="error_msg"></asp:Label>
                        </div>
                        <div class="qs-card qs-gap qsx-filtercard">
                            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filter</div>
                            <div class="qs-card__body">
                        <asp:Panel ID="PnlDateFilter" runat="server">
                            <div class="qrg-fgrid" style="--qrg-cols:5; --qrg-fw:200px;">
                                <%-- Row 1 --%>
                                <span class="qs-label">V.No From</span>
                                <div onkeypress="if ( isNaN( String.fromCharCode(event.keyCode) )) return false;">
                                    <asp:UpdatePanel ID="udpVouFrom" UpdateMode="Conditional" runat="server">
                                        <ContentTemplate>
                                            <asp:TextBox runat="server" ID="txtVoucherFrom" CssClass="txtbox" Width="100px" TabIndex="5"></asp:TextBox>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                                <span class="qs-label">V.No To</span>
                                <div onkeypress="if ( isNaN( String.fromCharCode(event.keyCode) )) return false;">
                                    <asp:UpdatePanel ID="udpVouTo" UpdateMode="Conditional" runat="server">
                                        <ContentTemplate>
                                            <asp:TextBox runat="server" ID="txtVoucherTo" CssClass="txtbox" Width="100px" TabIndex="6"></asp:TextBox>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                                <span class="qs-label">V.Date From</span>
                                <asp:UpdatePanel ID="udpdtfrom" UpdateMode="Conditional" runat="server">
                                    <ContentTemplate>
                                        <div class="qrg-date">
                                            <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" width="80px"
                                                maxlength="15" borderwidth="1px" type="text" readonly="readOnly" tabindex="1" />
                                            <button id="btndtfrm" value="..." type="reset" causesvalidation="false" class="btn"
                                                tabindex="2" title="Pick date">&#128197;</button>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                                <span class="qs-label">V.Date To</span>
                                <asp:UpdatePanel ID="udpdateto" UpdateMode="Conditional" runat="server">
                                    <ContentTemplate>
                                        <div class="qrg-date">
                                            <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="15" width="80px"
                                                enabled="false" class="txtbox_date" type="text" readonly="readOnly" tabindex="3" />
                                            <button class="btn" id="btnreqdt" type="reset" value="..." causesvalidation="false"
                                                tabindex="4" title="Pick date">&#128197;</button>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                                <span class="qs-label">Stock Point</span>
                                <div>
                                    <asp:DropDownList ID="cboStockPoint" runat="server" CssClass="txtbox" TabIndex="9">
                                    </asp:DropDownList>
                                </div>
                                <%-- Row 2 --%>
                                <span class="qs-label">Customer</span>
                                <div class="qrg-cust">
                                    <asp:UpdatePanel ID="udpusrctrlcuspnl" UpdateMode="Conditional" runat="server">
                                        <ContentTemplate>
                                            <usrctrl:SearchList ID="usrctrlCustomer" runat="server" MaxLength="50" UsrCtrlWidth="200"
                                                ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnCustSelected();" WebServiceName="SearchList"
                                                WebFunctionName="fnCustomers" ValidateJsFn="fnCustomerValidate();" UsrCtrlListWidth="450"
                                                TabIndex="7"></usrctrl:SearchList>
                                            <input id="btnCustSearch" class="btn" tabindex="8" onclick="fnCustomerSearch(1);"
                                                type="button" value="..." runat="server" visible="false"/>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                                <span class="qs-label">Part Number</span>
                                <div class="qrg-cust">
                                    <usrctrl:SearchList ID="usrctrlPartNumber" runat="server" MaxLength="50" UsrCtrlWidth="200"
                                        ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnItemselectedPartNumber();" WebServiceName="SearchList"
                                        WebFunctionName="GetItemData" UsrCtrlListWidth="275" TabIndex="10" ValidateJsFn="fnPartNumberValidate();">
                                    </usrctrl:SearchList>
                                </div>
                                <span class="qs-label">Item</span>
                                <div>
                                    <asp:TextBox ID="txtItem" Enabled="false" Width="200" CssClass="txtbox" runat="server"></asp:TextBox>
                                </div>
                                <span class="qs-label">S.Executive</span>
                                <div class="qrg-cust">
                                    <usrctrl:SearchList ID="usrctrlExec" runat="server" MaxLength="50" UsrCtrlWidth="200"
                                        ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnExecutiveSelected();" WebServiceName="SearchList"
                                        WebFunctionName="fnAllBranchExecutives" UsrCtrlListWidth="275" TabIndex="12"
                                        ValidateJsFn="fnExecutiveValidate();"></usrctrl:SearchList>
                                </div>
                                <span class="qs-label">Tax</span>
                                <div>
                                    <asp:DropDownList runat="server" CssClass="txtbox" ID="CboTax" TabIndex="13">
                                    </asp:DropDownList>
                                </div>
                                <%-- Row 3 --%>
                                <span class="qs-label">Against</span>
                                <div>
                                    <asp:DropDownList ID="cboBillAgainst" runat="server" CssClass="txtbox" TabIndex="14"
                                        onchange="return fnTypechange(1);">
                                        <asp:ListItem Value="0">All</asp:ListItem>
                                        <asp:ListItem Value="1">Direct</asp:ListItem>
                                        <asp:ListItem Value="2">Sales Order</asp:ListItem>
                                        <asp:ListItem Value="3">DC Sales </asp:ListItem>
                                        <asp:ListItem Value="4">Job No</asp:ListItem>
                                        <asp:ListItem Value="5">AMC</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <span class="qs-label">Type</span>
                                <div>
                                    <asp:DropDownList ID="cboInvoiceType" runat="server" CssClass="txtbox" TabIndex="16">
                                        <asp:ListItem Value="0">All</asp:ListItem>
                                        <asp:ListItem Value="1">Cash</asp:ListItem>
                                        <asp:ListItem Value="2">Credit</asp:ListItem>
                                        <asp:ListItem Value="3">Card</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <span class="qs-label">Sale Type</span>
                                <div>
                                    <asp:DropDownList ID="cboSaleVoucherType" runat="server" CssClass="txtbox" TabIndex="17">
                                        <asp:ListItem Value="0">All</asp:ListItem>
                                        <asp:ListItem Value="1">Default</asp:ListItem>
                                        <asp:ListItem Value="2">E1 Sales</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <span class="qs-label">Collection Planned</span>
                                <div>
                                    <asp:DropDownList ID="ddlcolplan" runat="server" TabIndex="18" CssClass="txtbox">
                                        <asp:ListItem Value="-1" Text="All"></asp:ListItem>
                                        <asp:ListItem Value="0" Text="Not Planned"></asp:ListItem>
                                        <asp:ListItem Value="1" Text="Planned"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <span class="qs-label">Plan Approved</span>
                                <div>
                                    <asp:DropDownList ID="ddlcolApproved" runat="server" TabIndex="19" CssClass="txtbox">
                                        <asp:ListItem Value="-1" Text="All"></asp:ListItem>
                                        <asp:ListItem Value="0" Text="Not Approved"></asp:ListItem>
                                        <asp:ListItem Value="1" Text="Approved"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <%-- "Option" (charge type): the code-behind always hides it; kept for the scripts. --%>
                            <div style="display: none;">
                                <asp:Label ID="lblChargeType" runat="server" Text="Option" CssClass="lbl"></asp:Label>
                                <asp:DropDownList ID="cbochargetype" runat="server" CssClass="txtbox" Width="103"
                                    TabIndex="15">
                                    <asp:ListItem Value="0">All</asp:ListItem>
                                    <asp:ListItem Value="1">Spare</asp:ListItem>
                                    <asp:ListItem Value="2">Labour Charge</asp:ListItem>
                                    <asp:ListItem Value="3">Both</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="qrg-custprop">
                                <asp:UpdatePanel ID="upnlCustomerPropertyGRID" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <usrctrl:CustomerProperty ID="CustomerPropertyGRID" runat="server"></usrctrl:CustomerProperty>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                            <div class="qrg-actions">
                                <asp:Button runat="server" ID="btn_Search" CssClass="btn" Text="Search" Width="55"
                                    TabIndex="22"></asp:Button>
                                <asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear" Width="55" OnClick="btnClear_Click"
                                    OnClientClick="return fnctrlclear();" TabIndex="23"></asp:Button>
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
                            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Sales Invoices</div>
                            <div class="qs-card__body" id="qsxRepBody">
                                <div class="qrg-gridtools">
                                    <dxe:ASPxButton ID="btShowCustomizationWindow" AutoPostBack="false" runat="server"
                                        TabIndex="24" Text="Show Customization Window"
                                        ClientInstanceName="btShowColumnChooser">
                                        <ClientSideEvents Click="function (s, e) {onShowChooserClick(s,e);}" />
                                    </dxe:ASPxButton>
                                </div>
                                    <asp:UpdatePanel ID="udppnlgrdctrl" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:Panel ID="pnlIndentInvoice" runat="server" Wrap="true">
                                                <dxwgv:ASPxGridView ID="gv_IndentInvoice" AutoGenerateColumns="false" ClientInstanceName="gv_IndentInvoice"
                                                    runat="server" KeyFieldName="SaleID" Width="100%" CssClass="qfu-grid">
                                                    <Settings HorizontalScrollBarMode="Auto" />
                                                    <SettingsCustomizationWindow Enabled="true" />
                                                    <SettingsPager AlwaysShowPager="true" AllButton-Visible="true" PageSize="10" />
                                                    <Columns>
                                                        <dxwgv:GridViewDataTextColumn Caption="S.No" VisibleIndex="1" Width="35">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Center">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataTextColumn>
                                                        <dxwgv:GridViewDataColumn Caption="V.No" FieldName="No" Width="50" VisibleIndex="2">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Center">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataTextColumn Caption="Date" FieldName="Date" Width="80" Settings-AllowAutoFilter="False"
                                                            Settings-AllowHeaderFilter="False" PropertiesTextEdit-DisplayFormatString="dd-MMM-yyyy"
                                                            VisibleIndex="3">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Center">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataTextColumn>
                                                        <dxwgv:GridViewDataColumn Caption="Inv Type" FieldName="SType" Width="80" VisibleIndex="4">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataColumn Caption="Customer" FieldName="Customer" Width="150" VisibleIndex="5">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataColumn Caption="GST No" FieldName="GSTNO" Width="150" VisibleIndex="6">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataColumn Caption="Sale Type" FieldName="SaleVoucherType" Width="100"
                                                            VisibleIndex="7">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataTextColumn Caption="Bill Against" FieldName="SaleAgainst" Width="150"
                                                            VisibleIndex="8">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataTextColumn>
                                                        <dxwgv:GridViewDataColumn Caption="Stock Point" FieldName="StockPoint" Width="150"
                                                            VisibleIndex="9">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataColumn Caption="Sales Executive" FieldName="ExecutiveName" Width="150"
                                                            VisibleIndex="10">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataColumn Caption="Tax" FieldName="TaxName" Width="80" VisibleIndex="11">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataColumn Caption="Reference" FieldName="Reference" Width="100" VisibleIndex="12">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                        
                                                        <dxwgv:GridViewDataColumn Caption="Collection Planned" FieldName="IscollectionPlan"
                                                            Width="150" VisibleIndex="13" Settings-AllowAutoFilter="false">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                            <DataItemTemplate>
                                                                <a href='../Sales/TN_InvoiceV1.aspx?id=<%# Eval("SaleID")%> &invflag=1' target="bor_blank">
                                                                    <%#Eval("IscollectionPlan")%>
                                                                </a>
                                                            </DataItemTemplate>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataColumn Caption="Collection plan approved" FieldName="IsApprove"
                                                            Width="150" VisibleIndex="14">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                        <%--<dxwgv:GridViewDataHyperLinkColumn FieldName="IscollectionPlan" Caption="Collection planned"
                                                            VisibleIndex="14" Width="110">
                                                            <HeaderStyle HorizontalAlign="center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                            <DataItemTemplate>
                                                                <asp:HyperLink ID="collectionplanlink" runat="server" Text='<%#Eval("IscollectionPlan")%>'
                                                                    Target="_blank">
                                                                </asp:HyperLink>
                                                            </DataItemTemplate>
                                                        </dxwgv:GridViewDataHyperLinkColumn>--%>
                                                        <dxwgv:GridViewDataColumn Caption="T.Qty" FieldName="TotalQuantity" VisibleIndex="15"
                                                            Width="100">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataColumn Caption="T.Amt" FieldName="GrandTotalAmount" Width="150"
                                                            VisibleIndex="16">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                    </Columns>
                                                    <Templates>
                                                        <DetailRow>
                                                            <dxtc:ASPxPageControl ID="pclitemdetails" runat="server" ActiveTabIndex="0">
                                                                <TabPages>
                                                                    <dxtc:TabPage Text="ITEM DETAILS" ActiveTabStyle-BackColor="#3c7eae" ActiveTabStyle-ForeColor="White"
                                                                        ActiveTabStyle-Font-Bold="true">
                                                                        <ContentCollection>
                                                                            <dxw:ContentControl ID="ContentControl1" runat="server">
                                                                                <asp:Panel ID="pnlIndentInvoicedetail" runat="server" Width="800" ScrollBars="None">
                                                                                    <dxwgv:ASPxGridView ID="gv_IndentInvoiceItem" AutoGenerateColumns="false" runat="server"
                                                                                        DataSourceID="SqlDS_IndentinvItem" OnBeforePerformDataSelect="sb_IndentinvItem"
                                                                                        OnCustomColumnDisplayText="gv_IndentInvoiceItem_CustomColumnDisplayText" Width="800">
                                                                                        <SettingsBehavior AllowSort="false" />
                                                                                        <Columns>
                                                                                            <dxwgv:GridViewDataTextColumn Caption="S.No" VisibleIndex="1" Width="35">
                                                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                                                <CellStyle HorizontalAlign="Center">
                                                                                                </CellStyle>
                                                                                            </dxwgv:GridViewDataTextColumn>
                                                                                            <dxwgv:GridViewDataColumn Caption="Ref No" FieldName="JobNo" Width="80" VisibleIndex="2">
                                                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                                                <CellStyle HorizontalAlign="Left">
                                                                                                </CellStyle>
                                                                                            </dxwgv:GridViewDataColumn>
                                                                                            <dxwgv:GridViewDataColumn Caption="Part No" FieldName="PartNo" Width="100" VisibleIndex="3">
                                                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                                                <CellStyle HorizontalAlign="Left">
                                                                                                </CellStyle>
                                                                                            </dxwgv:GridViewDataColumn>
                                                                                            <dxwgv:GridViewDataDateColumn FieldName="ItemName" Caption="Item" Width="100" VisibleIndex="4">
                                                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                                                <CellStyle HorizontalAlign="Left">
                                                                                                </CellStyle>
                                                                                            </dxwgv:GridViewDataDateColumn>
                                                                                            <dxwgv:GridViewDataColumn FieldName="ItemRate" Caption="Rate" Width="100" VisibleIndex="5">
                                                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                                                <CellStyle HorizontalAlign="Right">
                                                                                                </CellStyle>
                                                                                            </dxwgv:GridViewDataColumn>
                                                                                            <dxwgv:GridViewDataColumn FieldName="ItemDiscount" Caption="ID%" Width="50" VisibleIndex="6">
                                                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                                                <CellStyle HorizontalAlign="Right">
                                                                                                </CellStyle>
                                                                                            </dxwgv:GridViewDataColumn>
                                                                                            <dxwgv:GridViewDataColumn FieldName="CustomerDiscount" Caption="CD%" Width="50" VisibleIndex="7">
                                                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                                                <CellStyle HorizontalAlign="Right">
                                                                                                </CellStyle>
                                                                                            </dxwgv:GridViewDataColumn>
                                                                                            <dxwgv:GridViewDataColumn FieldName="UOM" Caption="UOM" Width="50" VisibleIndex="8">
                                                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                                                <CellStyle HorizontalAlign="Left">
                                                                                                </CellStyle>
                                                                                            </dxwgv:GridViewDataColumn>
                                                                                            <dxwgv:GridViewDataColumn FieldName="Quantity" Caption="Qty" Width="100" VisibleIndex="9">
                                                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                                                <CellStyle HorizontalAlign="Right">
                                                                                                </CellStyle>
                                                                                            </dxwgv:GridViewDataColumn>
                                                                                            <dxwgv:GridViewDataColumn FieldName="Amount" Caption="Amt" Width="150" VisibleIndex="10">
                                                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                                                <CellStyle HorizontalAlign="Right">
                                                                                                </CellStyle>
                                                                                            </dxwgv:GridViewDataColumn>
                                                                                        </Columns>
                                                                                        <SettingsPager Mode="ShowAllRecords">
                                                                                        </SettingsPager>
                                                                                        <SettingsBehavior ColumnResizeMode="Control" />
                                                                                        <SettingsDetail ExportIndex="0" />
                                                                                        <Styles>
                                                                                            <Header BackColor="#3c7eae" Font-Bold="True" ForeColor="White">
                                                                                            </Header>
                                                                                            <AlternatingRow BackColor="#B1D6FA">
                                                                                            </AlternatingRow>
                                                                                            <Footer BackColor="#3c7eae" ForeColor="White" HorizontalAlign="Right">
                                                                                            </Footer>
                                                                                        </Styles>
                                                                                    </dxwgv:ASPxGridView>
                                                                                </asp:Panel>
                                                                            </dxw:ContentControl>
                                                                        </ContentCollection>
                                                                    </dxtc:TabPage>
                                                                </TabPages>
                                                                <TabPages>
                                                                    <dxtc:TabPage Text="TAX" ActiveTabStyle-BackColor="#3c7eae" ActiveTabStyle-ForeColor="White"
                                                                        ActiveTabStyle-Font-Bold="true">
                                                                        <ContentCollection>
                                                                            <dxw:ContentControl ID="ContentControl3" runat="server">
                                                                                <asp:Panel ID="Panel1" runat="server" Width="300" ScrollBars="Horizontal">
                                                                                    <dxwgv:ASPxGridView ID="gv_tax" AutoGenerateColumns="false" runat="server" DataSourceID="SqlDS_Indentinvtax"
                                                                                        OnBeforePerformDataSelect="sb_Indentinvtax" OnCustomColumnDisplayText="gv_IndentInvoicetax_CustomColumnDisplayText"
                                                                                        Width="300">
                                                                                        <SettingsBehavior AllowSort="false" />
                                                                                        <Columns>
                                                                                            <dxwgv:GridViewDataTextColumn Caption="S.No" VisibleIndex="1" Width="35">
                                                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                                                <CellStyle HorizontalAlign="Center">
                                                                                                </CellStyle>
                                                                                            </dxwgv:GridViewDataTextColumn>
                                                                                            <dxwgv:GridViewDataColumn Caption="%" FieldName="Percent" Width="30" VisibleIndex="2">
                                                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                                                <CellStyle HorizontalAlign="Right">
                                                                                                </CellStyle>
                                                                                            </dxwgv:GridViewDataColumn>
                                                                                            <dxwgv:GridViewDataColumn Caption="A.Value" FieldName="Value" Width="100" VisibleIndex="3">
                                                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                                                <CellStyle HorizontalAlign="Right">
                                                                                                </CellStyle>
                                                                                            </dxwgv:GridViewDataColumn>
                                                                                            <dxwgv:GridViewDataColumn Caption="Tax" FieldName="Amount" Width="80" VisibleIndex="2">
                                                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                                                <CellStyle HorizontalAlign="Right">
                                                                                                </CellStyle>
                                                                                            </dxwgv:GridViewDataColumn>
                                                                                        </Columns>
                                                                                        <SettingsPager Mode="ShowAllRecords">
                                                                                        </SettingsPager>
                                                                                        <SettingsBehavior ColumnResizeMode="Control" />
                                                                                        <SettingsDetail ExportIndex="1" />
                                                                                        <Styles>
                                                                                            <Header BackColor="#3c7eae" Font-Bold="True" ForeColor="White">
                                                                                            </Header>
                                                                                            <AlternatingRow BackColor="#B1D6FA">
                                                                                            </AlternatingRow>
                                                                                            <Footer BackColor="#3c7eae" ForeColor="White" HorizontalAlign="Right">
                                                                                            </Footer>
                                                                                        </Styles>
                                                                                    </dxwgv:ASPxGridView>
                                                                                </asp:Panel>
                                                                            </dxw:ContentControl>
                                                                        </ContentCollection>
                                                                    </dxtc:TabPage>
                                                                </TabPages>
                                                                <TabPages>
                                                                    <dxtc:TabPage Text="OTHER CHARGES" ActiveTabStyle-BackColor="#3c7eae" ActiveTabStyle-ForeColor="White"
                                                                        ActiveTabStyle-Font-Bold="true">
                                                                        <ContentCollection>
                                                                            <dxw:ContentControl ID="ContentControl2" runat="server" TabIndex="2">
                                                                                <asp:Panel ID="pnlIndentOC" runat="server" Width="300" ScrollBars="Horizontal">
                                                                                    <dxwgv:ASPxGridView ID="gv_IndentInvoiceOc" AutoGenerateColumns="false" runat="server"
                                                                                        DataSourceID="SqlDS_IndentinvOc" OnBeforePerformDataSelect="sb_IndentinvOc" OnCustomColumnDisplayText="gv_IndentInvoiceOc_CustomColumnDisplayText"
                                                                                        Width="300">
                                                                                        <SettingsBehavior AllowSort="false" />
                                                                                        <Columns>
                                                                                            <dxwgv:GridViewDataTextColumn Caption="S.No" VisibleIndex="1" Width="20">
                                                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                                                <CellStyle HorizontalAlign="Center">
                                                                                                </CellStyle>
                                                                                            </dxwgv:GridViewDataTextColumn>
                                                                                            <dxwgv:GridViewDataColumn Caption="Charges" FieldName="Name" Width="100" VisibleIndex="2">
                                                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                                                <CellStyle HorizontalAlign="Left">
                                                                                                </CellStyle>
                                                                                            </dxwgv:GridViewDataColumn>
                                                                                            <dxwgv:GridViewDataColumn Caption="Amount" FieldName="Amount" Width="100" VisibleIndex="3">
                                                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                                                <CellStyle HorizontalAlign="Right">
                                                                                                </CellStyle>
                                                                                            </dxwgv:GridViewDataColumn>
                                                                                        </Columns>
                                                                                        <SettingsPager Mode="ShowAllRecords">
                                                                                        </SettingsPager>
                                                                                        <SettingsBehavior ColumnResizeMode="Control" />
                                                                                        <SettingsDetail ExportIndex="2" />
                                                                                        <Styles>
                                                                                            <Header BackColor="#3c7eae" Font-Bold="True" ForeColor="White">
                                                                                            </Header>
                                                                                            <AlternatingRow BackColor="#B1D6FA">
                                                                                            </AlternatingRow>
                                                                                            <Footer BackColor="#3c7eae" ForeColor="White" HorizontalAlign="Right">
                                                                                            </Footer>
                                                                                        </Styles>
                                                                                    </dxwgv:ASPxGridView>
                                                                                </asp:Panel>
                                                                            </dxw:ContentControl>
                                                                        </ContentCollection>
                                                                    </dxtc:TabPage>
                                                                </TabPages>
                                                                <TabPages>
                                                                    <dxtc:TabPage Text="Collection Plan" ActiveTabStyle-BackColor="#3c7eae" ActiveTabStyle-ForeColor="White"
                                                                        ActiveTabStyle-Font-Bold="true">
                                                                        <ContentCollection>
                                                                            <dxw:ContentControl ID="ContentControl4" runat="server" TabIndex="2">
                                                                                <asp:Panel ID="Panel2" runat="server" Width="700" ScrollBars="Horizontal">
                                                                                    <dxwgv:ASPxGridView ID="gv_colplan" AutoGenerateColumns="false" runat="server" DataSourceID="sqlDS_colplan"
                                                                                        OnBeforePerformDataSelect="sb_Colplan" OnCustomColumnDisplayText="gv_Colplan_CustomColumnDisplayText"
                                                                                        Width="600">
                                                                                        <SettingsBehavior AllowSort="false" />
                                                                                        <Columns>
                                                                                            <dxwgv:GridViewDataTextColumn Caption="S.No" VisibleIndex="1" Width="20">
                                                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                                                <CellStyle HorizontalAlign="Center">
                                                                                                </CellStyle>
                                                                                            </dxwgv:GridViewDataTextColumn>
                                                                                            <dxwgv:GridViewDataColumn Width="150" FieldName="CollectionPlan" VisibleIndex="2"
                                                                                                Caption="Collection Plan">
                                                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                                                <CellStyle HorizontalAlign="Center">
                                                                                                </CellStyle>
                                                                                            </dxwgv:GridViewDataColumn>
                                                                                            <dxwgv:GridViewDataColumn Width="120" FieldName="Type" VisibleIndex="3" Caption="Type">
                                                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                                                <CellStyle HorizontalAlign="Left">
                                                                                                </CellStyle>
                                                                                            </dxwgv:GridViewDataColumn>
                                                                                            <dxwgv:GridViewDataColumn Width="90" FieldName="DueDate" VisibleIndex="4" Caption="Due Date">
                                                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                                                <CellStyle HorizontalAlign="Center">
                                                                                                </CellStyle>
                                                                                            </dxwgv:GridViewDataColumn>
                                                                                            <dxwgv:GridViewDataColumn Width="90" FieldName="Percent" VisibleIndex="5" Caption="Percent">
                                                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                                                <CellStyle HorizontalAlign="Center">
                                                                                                </CellStyle>
                                                                                            </dxwgv:GridViewDataColumn>
                                                                                            <dxwgv:GridViewDataColumn Width="120" FieldName="Amount" VisibleIndex="6" Caption="Amount">
                                                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                                                <CellStyle HorizontalAlign="Right">
                                                                                                </CellStyle>
                                                                                            </dxwgv:GridViewDataColumn>
                                                                                        </Columns>
                                                                                        <SettingsPager Mode="ShowAllRecords">
                                                                                        </SettingsPager>
                                                                                        <SettingsBehavior ColumnResizeMode="Control" />
                                                                                        <SettingsDetail ExportIndex="2" />
                                                                                        <Styles>
                                                                                            <Header BackColor="#3c7eae" Font-Bold="True" ForeColor="White">
                                                                                            </Header>
                                                                                            <AlternatingRow BackColor="#B1D6FA">
                                                                                            </AlternatingRow>
                                                                                            <Footer BackColor="#3c7eae" ForeColor="White" HorizontalAlign="Right">
                                                                                            </Footer>
                                                                                        </Styles>
                                                                                    </dxwgv:ASPxGridView>
                                                                                </asp:Panel>
                                                                            </dxw:ContentControl>
                                                                        </ContentCollection>
                                                                    </dxtc:TabPage>
                                                                </TabPages>
                                                            </dxtc:ASPxPageControl>
                                                        </DetailRow>
                                                    </Templates>
                                                    <Styles>
                                                        <Header Font-Bold="True" ForeColor="White" Wrap="False"></Header>
                                                        <AlternatingRow Enabled="True"></AlternatingRow>
                                                        <Footer HorizontalAlign="Right" ForeColor="White" Font-Bold="true"></Footer>
                                                    </Styles>
                                                    <Settings ShowFilterRow="true" ShowGroupPanel="true" ShowFilterRowMenu="true" ShowFooter="true"
                                                        ShowFilterBar="Visible" ShowHeaderFilterButton="true" />
                                                    <Settings ShowGroupPanel="true" ShowHeaderFilterButton="true" />
                                                    <SettingsBehavior ColumnResizeMode="Control" />
                                                    <SettingsDetail ShowDetailRow="True" AllowOnlyOneMasterRowExpanded="True" ExportMode="All" />
                                                    <ClientSideEvents CustomizationWindowCloseUp="gv_IndentInvoice_CustomizationWindowCloseUp" />
                                                </dxwgv:ASPxGridView>
                                            </asp:Panel>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                            </div>
                        </div>
                    </td>
                </tr>
                <!--End Grid-->
                <tr>
                    <td>
                        <asp:SqlDataSource ID="SqlDS_IndentinvMaster" runat="server" SelectCommand="RP_10533_S_InvoiceRegNewMaster"
                            SelectCommandType="StoredProcedure" ProviderName="System.Data.OleDb" ConnectionString="<%$ appSettings:ConnectionInfo %>"
                            CancelSelectOnNullParameter="false">
                            <SelectParameters>
                                <asp:Parameter Name="DateFrom" DbType="DateTime" />
                                <asp:Parameter Name="DateTo" DbType="DateTime" />
                                <asp:Parameter Name="VNoFrom" DbType="Int32" />
                                <asp:Parameter Name="VNoTo" DbType="Int32" />
                                <asp:Parameter Name="Item" DbType="String" />
                                <asp:Parameter Name="Customer" DbType="String" />
                                <asp:Parameter Name="StockPoint" DbType="Int32" />
                                <asp:SessionParameter Name="BranchID" DbType="Int32" />
                                <asp:SessionParameter Name="SaleType" DbType="Int16" />
                                <asp:Parameter Name="Against" DbType="int16" />
                                <asp:SessionParameter Name="SaleVoucherType" DbType="Int16" />
                                <asp:Parameter Name="IsVat" DbType="int16" />
                                <asp:SessionParameter Name="TaxType" DbType="Int16" />
                                <asp:Parameter Name="ChargeType" DbType="int16" />
                                <asp:SessionParameter Name="PartNumber" DbType="int32" />
                                <asp:Parameter Name="ExecutiveID" DbType="Int32" />
                                <asp:SessionParameter Name="FinYear" DbType="Int16" />
                                <asp:Parameter Name="CustPropertyGroup" DbType="String" />
                                <asp:Parameter Name="CustPropertyValue" DbType="String" />
                                <asp:SessionParameter Name="CustomerID" DbType="Int32" />
                                <asp:SessionParameter Name="IsCollectionPlanned" DbType="Int32" />
                                <asp:SessionParameter Name="ISApproved" DbType="Int32" />
                            </SelectParameters>
                        </asp:SqlDataSource>
                        <asp:SqlDataSource ID="SqlDS_IndentinvItem" runat="server" SelectCommand="RP_10534_S_InvoiceRegNew"
                            SelectCommandType="StoredProcedure" ProviderName="System.Data.OleDb" ConnectionString="<%$ appSettings:ConnectionInfo %>"
                            CancelSelectOnNullParameter="false">
                            <SelectParameters>
                                <asp:Parameter Name="SaleID" DbType="Int64" />
                                <asp:Parameter Name="FinYear" DbType="Int16" />
                            </SelectParameters>
                        </asp:SqlDataSource>
                        <asp:SqlDataSource ID="SqlDS_Indentinvtax" runat="server" SelectCommand="RP_10535_S_InvoiceRegNewTax"
                            SelectCommandType="StoredProcedure" ProviderName="System.Data.OleDb" ConnectionString="<%$ appSettings:ConnectionInfo %>"
                            CancelSelectOnNullParameter="false">
                            <SelectParameters>
                                <asp:Parameter Name="SaleID" DbType="Int64" />
                            </SelectParameters>
                        </asp:SqlDataSource>
                        <asp:SqlDataSource ID="SqlDS_Indentinvoc" runat="server" SelectCommand="RP_10536_S_InvoiceRegNewOC"
                            SelectCommandType="StoredProcedure" ProviderName="System.Data.OleDb" ConnectionString="<%$ appSettings:ConnectionInfo %>"
                            CancelSelectOnNullParameter="false">
                            <SelectParameters>
                                <asp:Parameter Name="SaleID" DbType="Int64" />
                            </SelectParameters>
                        </asp:SqlDataSource>
                        <asp:SqlDataSource ID="sqlDS_colplan" runat="server" SelectCommand="RP_10537_S_InvCollectionplan"
                            SelectCommandType="StoredProcedure" ProviderName="System.Data.OleDb" ConnectionString="<%$ appSettings:ConnectionInfo %>"
                            CancelSelectOnNullParameter="false">
                            <SelectParameters>
                                <asp:Parameter Name="SaleID" DbType="Int64" />
                            </SelectParameters>
                        </asp:SqlDataSource>
                    </td>
                </tr>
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
    <dxwgv:ASPxGridViewExporter ID="gvExp_Indent" GridViewID="gv_IndentInvoice" TopMargin="19"
        BottomMargin="30" LeftMargin="19" RightMargin="0" runat="server">
        <PageHeader>
            <Font Size="Smaller"></Font>
        </PageHeader>
        <PageFooter>
            <Font Size="Smaller"></Font>
        </PageFooter>
    </dxwgv:ASPxGridViewExporter>
    </div></div><%-- /qsx-page /qsxFitRoot --%>
</asp:Content>
