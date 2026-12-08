<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false"
    CodeFile="RP_SalesOrderSatusDevExpress.aspx.vb" Inherits="Reports_RP_SalesOrderSatusDevExpress"
    Title="Sales Order Status and Review" %>

<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>

    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>

    <script language='javascript' src="../js/SalesOrderStatusDevExpress.js?v=1.6" type="text/javascript"></script>

    <link href="../css/stylz.css" rel="stylesheet" type="text/css" />

    <!-- Redesign: same look as Reports/RP_SalesOrderReg_DevEx.aspx (qsx header +
         cards, Quotation Followup grid skin).
         Original markup: RP_SalesOrderSatusDevExpress.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* Header Filter toggle: one-character gap between the box and "Filter",
           and the whole toggle moved 15px in from the Export controls. */
        .qtn-app .qrg-filtertoggle { margin-right: 15px; }
        .qtn-app .qrg-filtertoggle input[type="checkbox"] { margin: 0 .4em 0 0 !important; accent-color: #ffb547; }
        /* Customer suggestion list: as wide as the Customer box, and drawn above the
           results card below. */
        .qtn-app .qsx-filtercard { position: relative; z-index: 20; overflow: visible !important; }
        .qtn-app .qsx-filtercard .qs-card__body { overflow: visible !important; }
        .qtn-app .qrg-cust select[id$="lstitems"] { width: 220px !important; box-sizing: border-box; }
        /* Keep the grid panel inside the card. */
        .qtn-app [id$="pnlGridsales"] { width: 100% !important; }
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
             the Export controls (were at the bottom) live here. --%>
        <div class="qsx-header">
            <div class="qsx-header__left">
                <div class="qsx-header__icon">&#128203;</div>
                <div>
                    <div class="qs-title">Sales Order Status and Review</div>
                    <div class="qs-subtitle">Sales / Reports</div>
                </div>
            </div>
            <div class="qsx-header__right">
                <div class="qrg-tools">
                    <span class="qrg-filtertoggle">
                        <input type="checkbox" id="chkFilters" name="chk_filters" onclick="fnGetIfFilters();"
                            checked="checked" runat="server" tabindex="1" />
                        <label id="Label1" for="chkFilters" runat="server">Filter</label>
                    </span>
                    <asp:Label ID="lblEMode" runat="server" Text="Export Mode"></asp:Label>
                    <asp:DropDownList ID="cboEMode" CssClass="txtbox" runat="server" Width="116px" TabIndex="17">
                        <asp:ListItem Value="0">Master</asp:ListItem>
                        <asp:ListItem Value="1">Master &amp; Detail</asp:ListItem>
                    </asp:DropDownList>
                    <asp:Label ID="lblEType" runat="server" Text="Export Type"></asp:Label>
                    <asp:DropDownList ID="cboExport" runat="server" CssClass="txtbox" Width="125" TabIndex="18">
                        <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                        <asp:ListItem Text="Csv" Value="1"></asp:ListItem>
                        <asp:ListItem Text="Pdf" Value="2"></asp:ListItem>
                        <asp:ListItem Text="Xls" Value="3"></asp:ListItem>
                        <asp:ListItem Text="Rtf" Value="4"></asp:ListItem>
                    </asp:DropDownList>
                    <asp:Button ID="btn_Export" runat="server" Text="Export" TabIndex="19" OnClientClick="return fnExport();"
                        CssClass="btn" />
                </div>
            </div>
        </div>

    <table class="bor_table qsx-maintable" cellspacing="0" cellpadding="0" border="0" width="850px" align="center">
        <tbody>
            <tr style="display: none;">
                <td class="head">Sales Order Status And Review</td>
            </tr>
            <tr>
                <td>
                    <asp:HiddenField ID="hidCurrDt" runat="server" />
                    <asp:HiddenField ID="hidCustomer" runat="server" />
                    <asp:HiddenField ID="hidItem" runat="server" />
                    <asp:HiddenField ID="hidPartNumber" runat="server" />
                    <asp:HiddenField ID="hidSupplier" runat="server" />
                    <asp:HiddenField ID="hidItemId" runat="server" />
                    <asp:HiddenField ID="hidDate" runat="server"></asp:HiddenField>
                </td>
            </tr>
            <!--Filter-->
            <tr>
                <td>
                    <div class="qrg-err">
                        <asp:Label runat="server" ID="lblErrMsg" CssClass="error_msg"></asp:Label>
                    </div>
                    <div class="qs-card qs-gap qsx-filtercard">
                        <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filter</div>
                        <div class="qs-card__body">
                    <asp:Panel ID="PnlDateFilter" runat="server">
                        <div class="qrg-fgrid">
                            <%-- Row 1 --%>
                            <span class="qs-label">SO No From</span>
                            <div onkeypress="if ( isNaN( String.fromCharCode(event.keyCode) )) return false;">
                                <asp:TextBox ID="txtSONoFrom" runat="server" CssClass="txtbox" TabIndex="2" Width="100"></asp:TextBox>
                            </div>
                            <span class="qs-label">SO No To</span>
                            <div onkeypress="if ( isNaN( String.fromCharCode(event.keyCode) )) return false;">
                                <asp:TextBox ID="txtSOTo" runat="server" CssClass="txtbox" TabIndex="3" Width="100"></asp:TextBox>
                            </div>
                            <span class="qs-label">SO Date From</span>
                            <div class="qrg-date">
                                <input id="txtDateFrom" runat="server" enabled="false" maxlength="50"
                                    class="txtbox_date" borderwidth="1px" type="text" readonly="readOnly" tabindex="4" />
                                <button id="btndtfrm" type="reset" causesvalidation="false" tabindex="5" class="btn" title="Pick date">&#128197;</button>
                            </div>
                            <span class="qs-label">SO Date To</span>
                            <div class="qrg-date">
                                <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50"
                                    enabled="false" type="text" readonly="readOnly" tabindex="6" class="txtbox_date" />
                                <button id="btnreqdt" type="reset" causesvalidation="false" class="btn" tabindex="6" title="Pick date">&#128197;</button>
                            </div>
                            <%-- Row 2 --%>
                            <span class="qs-label">Due Date From</span>
                            <div class="qrg-date">
                                <input name="text" type="text" class="txtbox_date" id="txtDueFrom" tabindex="8" maxlength="50"
                                    readonly="readOnly" runat="server" borderwidth="1px" enabled="false" />
                                <button id="btnDueFrom" type="reset" causesvalidation="false" class="btn" tabindex="9" title="Pick date">&#128197;</button>
                            </div>
                            <span class="qs-label">Due Date To</span>
                            <div class="qrg-date">
                                <input id="txtDueTo" runat="server" borderwidth="1px" maxlength="50"
                                    enabled="false" class="txtbox_date" type="text" readonly="readOnly" tabindex="9" />
                                <button id="btnDueTo" type="reset" causesvalidation="false" class="btn" tabindex="10" title="Pick date">&#128197;</button>
                            </div>
                            <span class="qs-label">Customer</span>
                            <div class="qrg-cust">
                                <usrctrl:SearchList ID="usrctrlCustomer" UsrCtrlListWidth="450" runat="server" maxlength="50"
                                    TabIndex="7" UsrCtrlWidth="220" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnCustomerSelected();"
                                    WebServiceName="SearchList" WebFunctionName="GetCustData"></usrctrl:SearchList>
                            </div>
                            <span class="qs-label">Status</span>
                            <div>
                                <asp:DropDownList runat="server" ID="cboStatus" CssClass="txtbox" TabIndex="11" Width="100">
                                    <asp:ListItem Value="0">All</asp:ListItem>
                                    <asp:ListItem Value="1">Open</asp:ListItem>
                                    <asp:ListItem Value="2">Completed</asp:ListItem>
                                    <asp:ListItem Value="3">ShortClosed</asp:ListItem>
                                    <asp:ListItem Value="4">Cancelled</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <%-- Row 3 --%>
                            <span class="qs-label">Balance Qty</span>
                            <div>
                                <asp:DropDownList runat="server" ID="cboBalanceQty" CssClass="txtbox" TabIndex="12" Width="130">
                                    <asp:ListItem Value="0">All</asp:ListItem>
                                    <asp:ListItem Value="1">>0</asp:ListItem>
                                    <asp:ListItem Value="2">=0</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <span class="qs-label">Approval Status</span>
                            <div>
                                <asp:DropDownList runat="server" ID="cboApprovalStatus" CssClass="txtbox" TabIndex="13" Width="130">
                                    <asp:ListItem Value="0">All</asp:ListItem>
                                    <asp:ListItem Value="1">Yes</asp:ListItem>
                                    <asp:ListItem Value="2">No</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="qrg-actions">
                            <asp:Button runat="server" ID="btnSearch" CssClass="btn" Text="Search" Width="55"
                                TabIndex="14" OnClientClick=" return fnFromToDateCompare();"></asp:Button>
                            <asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear" Width="55" TabIndex="15"
                                OnClientClick="return  fnCustomizationWindowClear();"></asp:Button>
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
                                <dx:ASPxButton ID="btn_CustomizationWindow" runat="server" Text="Show Customization Window"
                                    TabIndex="16" AutoPostBack="false" UseSubmitBehavior="false" ClientInstanceName="SalesOrderRegister">
                                    <ClientSideEvents Click="function (s,e){ fnCustomizationWindowbtnClick(s,e);}" />
                                </dx:ASPxButton>
                            </div>
                    <asp:UpdatePanel ID="uplGrid" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <asp:Panel ID="pnlGridsales" runat="server">
                                <dx:ASPxGridView ID="gvwSalesOrderViewer" runat="server" AutoGenerateColumns="False" Settings-HorizontalScrollBarMode="Auto"
                                    Width="100%" CssClass="qfu-grid" KeyFieldName="SaleOrderID" ClientInstanceName="sbSalesOrder">
                                    <Columns>

                                        <%--  <dx:GridViewDataTextColumn Caption="S.No" VisibleIndex="0" Width="40">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Center">
                                            </CellStyle>
                                        </dx:GridViewDataTextColumn>--%>

                                        <dx:GridViewDataColumn FieldName="ProcessExecutive" Caption="Process Executive" VisibleIndex="1"
                                            Width="150">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dx:GridViewDataColumn>

                                        <dx:GridViewDataColumn FieldName="ReviewDate" Caption="Next Review Date" VisibleIndex="2"
                                            Width="120">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dx:GridViewDataColumn>



                                        <dx:GridViewDataTextColumn FieldName="SONo" Caption="SO.No" VisibleIndex="3" Width="70">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Center">
                                            </CellStyle>
                                            <DataItemTemplate>
                                                <a href='../Sales/TN_Sales_Order.aspx?id=<%# Eval("SaleOrderID")%> &amp;FA_VFlag=1'
                                                    target="bor_blank">
                                                    <%#Eval("SONo")%>
                                                </a>
                                            </DataItemTemplate>
                                        </dx:GridViewDataTextColumn>

                                        <dx:GridViewDataColumn FieldName="ColorFlag" Visible="false" Caption="Color Flag"
                                            Width="0">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dx:GridViewDataColumn>

                                        <dx:GridViewDataTextColumn FieldName="Date" Caption="Date" PropertiesTextEdit-DisplayFormatString="dd-MMM-yyyy"
                                            Settings-AllowAutoFilter="False" VisibleIndex="4" Settings-AllowHeaderFilter="False"
                                            Width="90">
                                            <CellStyle HorizontalAlign="Center">
                                            </CellStyle>
                                            <HeaderStyle HorizontalAlign="Center" />
                                        </dx:GridViewDataTextColumn>
                                        <dx:GridViewDataColumn FieldName="Customer" Caption="Customer" VisibleIndex="5"
                                            Width="240">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dx:GridViewDataColumn>
                                        <dx:GridViewDataColumn FieldName="Reference" Caption="Reference" VisibleIndex="6"
                                            Width="150">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dx:GridViewDataColumn>
                                        <dx:GridViewDataColumn FieldName="SalesExecutive" Caption="Sales Executive" VisibleIndex="7"
                                            Width="150">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dx:GridViewDataColumn>
                                        <dx:GridViewDataColumn FieldName="ProcessExecutiveID" Caption="ProcessExecutiveID" Visible="false">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dx:GridViewDataColumn>



                                        <%--<dx:GridViewDataColumn FieldName="TotalQuantity" Caption="Total Quantity" VisibleIndex="8"
                                            Width="115">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Right">
                                            </CellStyle>
                                        </dx:GridViewDataColumn>--%>
                                        <dx:GridViewDataTextColumn FieldName="DueDate" Caption="Due Date" PropertiesTextEdit-DisplayFormatString="dd-MMM-yyyy"
                                            Settings-AllowAutoFilter="False" VisibleIndex="8" Settings-AllowHeaderFilter="False"
                                            Width="90">
                                            <CellStyle HorizontalAlign="Center">
                                            </CellStyle>
                                            <HeaderStyle HorizontalAlign="Center" />
                                        </dx:GridViewDataTextColumn>

                                        <dx:GridViewDataColumn FieldName="Status" Caption="Status" VisibleIndex="9" Width="90">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="left">
                                            </CellStyle>
                                        </dx:GridViewDataColumn>

                                        <dx:GridViewDataColumn FieldName="LastReviewStatus" Caption="Last Review Status" VisibleIndex="10" Width="120">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="left">
                                            </CellStyle>
                                        </dx:GridViewDataColumn>

                                        <dx:GridViewDataColumn FieldName="LastReviewDate" Caption="Last Review Date" VisibleIndex="11" Width="120">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="left">
                                            </CellStyle>
                                        </dx:GridViewDataColumn>


                                        <dx:GridViewDataTextColumn FieldName="Review" Caption="Review" VisibleIndex="12" Width="70">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Center">
                                            </CellStyle>
                                            <DataItemTemplate>
                                                <dx:ASPxHyperLink ID="lnkUrl" runat="server" Text="Review" Target="_parent">
                                                </dx:ASPxHyperLink>
                                            </DataItemTemplate>
                                        </dx:GridViewDataTextColumn>

                                        <dx:GridViewDataColumn Caption="Ok to Despatch" FieldName="Despatch" VisibleIndex="13" Width="100">
                                            <DataItemTemplate>
                                                <dx:ASPxCheckBox ID="chkaudited" runat="server" Checked='<%# Bind("Despatch")%>' AutoPostBack="true" OnCheckedChanged="Onchange"
                                                    ClientInstanceName="CIchkaudited" OnInit="GVSalesOrdereditors_Init">
                                                </dx:ASPxCheckBox>
                                            </DataItemTemplate>
                                            <HeaderStyle HorizontalAlign="center" />
                                            <CellStyle HorizontalAlign="center">
                                            </CellStyle>
                                        </dx:GridViewDataColumn>
                              
                                        <dx:GridViewDataColumn FieldName="ApprovalStatus" Caption="Approval Status" Visible="false" Width="0">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="left">
                                            </CellStyle>
                                        </dx:GridViewDataColumn>


                                    </Columns>
                                    <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True"
                                        ShowGroupPanel="True" ShowHeaderFilterButton="True" />
                                    <Styles>
                                        <Header Font-Bold="True" ForeColor="White" Wrap="False"></Header>
                                        <AlternatingRow Enabled="True"></AlternatingRow>
                                        <Footer HorizontalAlign="Right" ForeColor="White" Font-Bold="true"></Footer>
                                    </Styles>
                                    <SettingsPager AlwaysShowPager="true" Position="Bottom" AllButton-Visible="True">
                                    </SettingsPager>
                                    <Templates>
                                        <DetailRow>
                                            <dx:ASPxPageControl ID="Tab_Pages" runat="server">
                                                <TabPages>
                                                    <dx:TabPage Text="Item Details">
                                                        <ContentCollection>
                                                            <dx:ContentControl ID="ContentControl1" runat="server">
                                                                <dx:ASPxGridView ID="Gv_invItem" AutoGenerateColumns="false" runat="server" KeyFieldName="SaleOrderDetailID"
                                                                    SettingsBehavior-AllowSort="false" OnDataBinding="Gv_invItem_BeforePerformDataSelect" OnHtmlRowPrepared="Gv_invItem_HtmlRowPrepared"
                                                                    OnCustomColumnDisplayText="Salesorder_CustomColumnDisplayText" OnInit="Gv_invItem_init">
                                                                    <SettingsPager Mode="ShowAllRecords">
                                                                    </SettingsPager>
                                                                    <Columns>
                                                                        <dx:GridViewDataColumn FieldName="SNo" Caption="S.No" VisibleIndex="0" HeaderStyle-HorizontalAlign="Center"
                                                                            UnboundType="Integer" Width="10">
                                                                            <CellStyle HorizontalAlign="Center">
                                                                            </CellStyle>
                                                                        </dx:GridViewDataColumn>

                                                                        <dx:GridViewDataColumn FieldName="SaleOrderDetailID" Visible="false" Caption="SaleOrderDetailID"
                                                                            HeaderStyle-HorizontalAlign="Center" UnboundType="String" Width="150">
                                                                            <CellStyle HorizontalAlign="Left">
                                                                            </CellStyle>
                                                                        </dx:GridViewDataColumn>

                                                                        <dx:GridViewDataColumn FieldName="ItemID" Visible="false" Caption="ItemID"
                                                                            HeaderStyle-HorizontalAlign="Center" UnboundType="String" Width="150">
                                                                            <CellStyle HorizontalAlign="Left">
                                                                            </CellStyle>
                                                                        </dx:GridViewDataColumn>

                                                                        <dx:GridViewDataColumn FieldName="IsService" Visible="false" Caption="IsService"
                                                                            HeaderStyle-HorizontalAlign="Center" Width="150">
                                                                            <CellStyle HorizontalAlign="Left">
                                                                            </CellStyle>
                                                                        </dx:GridViewDataColumn>

                                                                        <dx:GridViewDataColumn FieldName="PartNumber" VisibleIndex="1" Caption="Part Number"
                                                                            HeaderStyle-HorizontalAlign="Center" UnboundType="String" Width="150">
                                                                            <CellStyle HorizontalAlign="Left">
                                                                            </CellStyle>
                                                                        </dx:GridViewDataColumn>
                                                                        <dx:GridViewDataColumn FieldName="Item" VisibleIndex="2" Caption="Item" HeaderStyle-HorizontalAlign="Center"
                                                                            UnboundType="String" Width="300">
                                                                            <CellStyle HorizontalAlign="Left">
                                                                            </CellStyle>
                                                                        </dx:GridViewDataColumn>
                                                                        <%--<dx:GridViewDataColumn FieldName="Quantity" VisibleIndex="3" Caption="Quantity"
                                                                            HeaderStyle-HorizontalAlign="Center" Width="60">
                                                                            <CellStyle HorizontalAlign="Right">
                                                                            </CellStyle>
                                                                        </dx:GridViewDataColumn>--%>
                                                                        <dx:GridViewDataColumn FieldName="SOQty" Caption="SO Qty" VisibleIndex="4" Width="100">
                                                                            <HeaderStyle HorizontalAlign="Center" />
                                                                            <CellStyle HorizontalAlign="Right">
                                                                            </CellStyle>
                                                                        </dx:GridViewDataColumn>

                                                                        <dx:GridViewDataColumn FieldName="DlvdQty" Caption="Dlvd Qty" VisibleIndex="5"
                                                                            Width="100">
                                                                            <HeaderStyle HorizontalAlign="Center" />
                                                                            <CellStyle HorizontalAlign="Right">
                                                                            </CellStyle>
                                                                        </dx:GridViewDataColumn>

                                                                        <dx:GridViewDataColumn FieldName="BalQty" Caption="Bal Qty" VisibleIndex="6" Width="100">
                                                                            <HeaderStyle HorizontalAlign="Center" />
                                                                            <CellStyle HorizontalAlign="Right">
                                                                            </CellStyle>
                                                                        </dx:GridViewDataColumn>

                                                                        <dx:GridViewDataColumn Caption="Stock Available" FieldName="IsStockAvailable" VisibleIndex="7" Width="100">
                                                                            <DataItemTemplate>
                                                                                <dx:ASPxCheckBox ID="chkStockavailable" runat="server" Checked='<%# Bind("IsStockAvailable")%>' AutoPostBack="true" OnCheckedChanged="OnchangeStockAvailable"
                                                                                    ClientInstanceName="CIchkIncludeHoliday" OnInit="editors_Init">
                                                                                </dx:ASPxCheckBox>
                                                                            </DataItemTemplate>
                                                                            <HeaderStyle HorizontalAlign="center" />
                                                                            <CellStyle HorizontalAlign="center">
                                                                            </CellStyle>
                                                                        </dx:GridViewDataColumn>

                                                                        <dx:GridViewDataColumn FieldName="ConsolidateItem" Caption="Consolidate Item" VisibleIndex="8" Width="100">
                                                                            <HeaderStyle HorizontalAlign="Center" />
                                                                            <CellStyle HorizontalAlign="Center">
                                                                            </CellStyle>
                                                                        </dx:GridViewDataColumn>

                                                                    </Columns>
                                                                    <Templates>
                                                                        <DetailRow>
                                                                            <dx:ASPxPageControl ID="Tab_Consolidate" runat="server">
                                                                                <TabPages>
                                                                                    <dx:TabPage Text="Consolidate Item Details">
                                                                                        <ContentCollection>
                                                                                            <dx:ContentControl ID="consocontentcontrol" runat="server">
                                                                                                <dx:ASPxGridView ID="GV_ConsolidateItem" AutoGenerateColumns="false" runat="server" KeyFieldName="ConsolidateItemID"
                                                                                                    SettingsBehavior-AllowSort="false" OnDataBinding="GV_ConsolidateItem_BeforePerformDataSelect">
                                                                                                    <Columns>
                                                                                                        <dx:GridViewDataColumn FieldName="SNo" Caption="S.No" VisibleIndex="1">
                                                                                                            <HeaderStyle HorizontalAlign="Center" />
                                                                                                            <CellStyle HorizontalAlign="Center"></CellStyle>
                                                                                                        </dx:GridViewDataColumn>

                                                                                                        <%--  <dx:GridViewDataColumn FieldName="ConsolidateItemID" Caption="ConsolidateItemID" CellStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" FooterCellStyle-CssClass="hiddencol">
                                                                                                            <HeaderStyle HorizontalAlign="Center" />
                                                                                                            <CellStyle HorizontalAlign="Center"></CellStyle>
                                                                                                        </dx:GridViewDataColumn>--%>

                                                                                                        <dx:GridViewDataColumn FieldName="PartNumber" Caption="Part Number" VisibleIndex="2">
                                                                                                            <HeaderStyle HorizontalAlign="Center" />
                                                                                                            <CellStyle HorizontalAlign="Center"></CellStyle>
                                                                                                        </dx:GridViewDataColumn>

                                                                                                        <dx:GridViewDataColumn FieldName="ItemName" Caption="Item Name" VisibleIndex="3">
                                                                                                            <HeaderStyle HorizontalAlign="Center" />
                                                                                                            <CellStyle HorizontalAlign="Center"></CellStyle>
                                                                                                        </dx:GridViewDataColumn>

                                                                                                        <dx:GridViewDataColumn FieldName="Quantity" Caption="Quantity" VisibleIndex="4">
                                                                                                            <HeaderStyle HorizontalAlign="Center" />
                                                                                                            <CellStyle HorizontalAlign="Right"></CellStyle>
                                                                                                        </dx:GridViewDataColumn>

                                                                                                        <dx:GridViewDataColumn FieldName="UOM" Caption="UOM" VisibleIndex="5">
                                                                                                            <HeaderStyle HorizontalAlign="Center" />
                                                                                                            <CellStyle HorizontalAlign="Center"></CellStyle>
                                                                                                        </dx:GridViewDataColumn>
                                                                                                    </Columns>
                                                                                                    <SettingsPager Mode="ShowAllRecords">
                                                                                                    </SettingsPager>
                                                                                                    <Styles>
                                                                                                        <Header BackColor="#3C7FAF" Font-Bold="True" ForeColor="White">
                                                                                                        </Header>
                                                                                                        <AlternatingRow BackColor="#B1D6FA">
                                                                                                        </AlternatingRow>
                                                                                                    </Styles>
                                                                                                </dx:ASPxGridView>
                                                                                            </dx:ContentControl>
                                                                                        </ContentCollection>
                                                                                    </dx:TabPage>
                                                                                </TabPages>
                                                                            </dx:ASPxPageControl>
                                                                        </DetailRow>
                                                                    </Templates>
                                                                    <SettingsPager Mode="ShowAllRecords">
                                                                    </SettingsPager>
                                                                    <SettingsDetail ShowDetailRow="true" AllowOnlyOneMasterRowExpanded="True" ExportMode="All" />
                                                                    <Styles>
                                                                        <Header BackColor="#3C7FAF" Font-Bold="True" ForeColor="White">
                                                                        </Header>
                                                                        <AlternatingRow BackColor="#B1D6FA">
                                                                        </AlternatingRow>
                                                                    </Styles>
                                                                </dx:ASPxGridView>
                                                            </dx:ContentControl>
                                                        </ContentCollection>
                                                    </dx:TabPage>

                                                    <dx:TabPage Text="Review History">
                                                        <ContentCollection>
                                                            <dx:ContentControl ID="ContentControl2" runat="server">
                                                                <dx:ASPxGridView ID="Gv_ReviewHistory" AutoGenerateColumns="false" runat="server" KeyFieldName="SaleOrderID"
                                                                    SettingsBehavior-AllowSort="false" OnBeforePerformDataSelect="Gv_ReviewHistory_BeforePerformDataSelect">
                                                                    <SettingsPager Mode="ShowAllRecords">
                                                                    </SettingsPager>
                                                                    <Columns>
                                                                        <dx:GridViewDataColumn FieldName="SNo" Caption="S.No" VisibleIndex="0" HeaderStyle-HorizontalAlign="Center"
                                                                            UnboundType="Integer" Width="10">
                                                                            <CellStyle HorizontalAlign="Center">
                                                                            </CellStyle>
                                                                        </dx:GridViewDataColumn>
                                                                        <dx:GridViewDataColumn FieldName="SaleOrderReviewID" Caption="SaleOrderReviewID" Visible="false"
                                                                            HeaderStyle-HorizontalAlign="Center">
                                                                            <CellStyle HorizontalAlign="Left">
                                                                            </CellStyle>
                                                                        </dx:GridViewDataColumn>

                                                                        <dx:GridViewDataColumn FieldName="SaleOrderID" Caption="SaleOrderID" Visible="false"
                                                                            HeaderStyle-HorizontalAlign="Center">
                                                                            <CellStyle HorizontalAlign="Left">
                                                                            </CellStyle>
                                                                        </dx:GridViewDataColumn>


                                                                        <dx:GridViewDataColumn FieldName="ReviewExecutive" VisibleIndex="1" Visible="false" Caption="Review Executive" HeaderStyle-HorizontalAlign="Center"
                                                                            UnboundType="String" Width="170">
                                                                            <CellStyle HorizontalAlign="Left">
                                                                            </CellStyle>
                                                                        </dx:GridViewDataColumn>

                                                                        <dx:GridViewDataColumn FieldName="ReviewDate" Caption="Review Date" VisibleIndex="2" Width="100">
                                                                            <HeaderStyle HorizontalAlign="Center" />
                                                                            <CellStyle HorizontalAlign="Left">
                                                                            </CellStyle>
                                                                        </dx:GridViewDataColumn>
                                                                        <dx:GridViewDataColumn FieldName="NextReviewOn" Caption="Next Review On" VisibleIndex="3"
                                                                            Width="100">
                                                                            <HeaderStyle HorizontalAlign="Center" />
                                                                            <CellStyle HorizontalAlign="Left">
                                                                            </CellStyle>
                                                                        </dx:GridViewDataColumn>
                                                                        <dx:GridViewDataColumn FieldName="Status" Caption="Status" VisibleIndex="4" Width="120">
                                                                            <HeaderStyle HorizontalAlign="Center" />
                                                                            <CellStyle HorizontalAlign="Left">
                                                                            </CellStyle>
                                                                        </dx:GridViewDataColumn>
                                                                        <dx:GridViewDataColumn FieldName="Reviewedby" Caption="Reviewed by" VisibleIndex="5" Width="130">
                                                                            <HeaderStyle HorizontalAlign="Center" />
                                                                            <CellStyle HorizontalAlign="Left">
                                                                            </CellStyle>
                                                                        </dx:GridViewDataColumn>

                                                                        <dx:GridViewDataColumn FieldName="Remarks" Caption="Remarks" VisibleIndex="6" Width="130">
                                                                            <HeaderStyle HorizontalAlign="Center" />
                                                                            <CellStyle HorizontalAlign="Left">
                                                                            </CellStyle>
                                                                        </dx:GridViewDataColumn>

                                                                        <dx:GridViewDataColumn FieldName="EscalatedPerson" Caption="Escalated Person" VisibleIndex="7" Width="110">
                                                                            <HeaderStyle HorizontalAlign="Center" />
                                                                            <CellStyle HorizontalAlign="Left">
                                                                            </CellStyle>
                                                                        </dx:GridViewDataColumn>

                                                                        <dx:GridViewDataColumn FieldName="EscalateReason" Caption="Escalate Reason" VisibleIndex="7" Width="110">
                                                                            <HeaderStyle HorizontalAlign="Center" />
                                                                            <CellStyle HorizontalAlign="Left">
                                                                            </CellStyle>
                                                                        </dx:GridViewDataColumn>

                                                                    </Columns>
                                                                    <SettingsPager Mode="ShowAllRecords">
                                                                    </SettingsPager>
                                                                    <Styles>
                                                                        <Header BackColor="#3C7FAF" Font-Bold="True" ForeColor="White">
                                                                        </Header>
                                                                        <AlternatingRow BackColor="#B1D6FA">
                                                                        </AlternatingRow>
                                                                    </Styles>
                                                                </dx:ASPxGridView>
                                                            </dx:ContentControl>
                                                        </ContentCollection>
                                                    </dx:TabPage>
                                                </TabPages>
                                            </dx:ASPxPageControl>
                                        </DetailRow>
                                    </Templates>
                                    <settingscustomizationwindow enabled="True" />
                                    <ClientSideEvents CustomizationWindowCloseUp="sbSalesOrder_CustomizationWindowCloseUp" />
                                    <SettingsDetail ShowDetailRow="True" AllowOnlyOneMasterRowExpanded="True" ExportMode="All" />
                                    <SettingsBehavior ColumnResizeMode="Control" />
                                </dx:ASPxGridView>
                            </asp:Panel>

                            <dx:ASPxPopupControl ID="PopupCtrl" runat="server" ClientInstanceName="CNPopUpCtrl" HeaderStyle-VerticalAlign="Middle"
                                HeaderText="Review" CloseAction="CloseButton" Width="800" Height="400px" PopupVerticalAlign="WindowCenter"
                                PopupHorizontalAlign="WindowCenter" AllowDragging="true" Modal="true" HeaderStyle-HorizontalAlign="Center">

                                <HeaderTemplate>
                                    <div style="vertical-align: middle;">
                                        <b>
                                            <dx:ASPxLabel ID="lblquote" Text="Review" runat="server" Font-Bold="true" Font-Size="Medium">
                                            </dx:ASPxLabel>
                                            <div style="float: right">
                                                <dx:ASPxImage ID="img" runat="server" ImageUrl="~/Images/close_button.gif" Cursor="pointer">
                                                    <ClientSideEvents Click="function(s, e){fnHidepopupEscalate();}" />
                                                </dx:ASPxImage>
                                            </div>
                                        </b>
                                    </div>
                                </HeaderTemplate>
                                <ContentCollection>
                                    <dx:PopupControlContentControl ID="PopUpWQWDtls" runat="server">
                                    </dx:PopupControlContentControl>
                                </ContentCollection>
                            </dx:ASPxPopupControl>

                        </ContentTemplate>
                    </asp:UpdatePanel>
                        </div>
                    </div>
                </td>
            </tr>
            <!--End Grid-->
        </tbody>
    </table>
    <dx:ASPxGridViewExporter ID="gweSalesOrder" GridViewID="gvwSalesOrderViewer" TopMargin="19"
        runat="server" Landscape="True">
        <PageHeader>
            <Font Size="Smaller"></Font>
        </PageHeader>
        <PageFooter>
            <Font Size="Smaller"></Font>
        </PageFooter>
    </dx:ASPxGridViewExporter>
    <br />
    <table class="hiddencol">
        <tr>
            <td class="lbl">Bal Qty
            </td>
            <td class="hiddencol">
                <asp:DropDownList runat="server" ID="cboBalQty" CssClass="txtbox" TabIndex="8" Width="104"
                    Visible="false">
                    <asp:ListItem Value="0">All</asp:ListItem>
                    <asp:ListItem Value="1">>0</asp:ListItem>
                    <asp:ListItem Value="2">=0</asp:ListItem>
                </asp:DropDownList>
            </td>
            <td class="lbl">Item
            </td>
            <td class="hiddencol">
                <usrctrl:SearchList ID="usrctrlItem" runat="server" maxlength="50" UsrCtrlWidth="275"
                    Visible="false" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnItemselected();"
                    WebServiceName="SearchList" WebFunctionName="GetUsrCtrlItemName" UsrCtrlListWidth="275"
                    TabIndex="11"></usrctrl:SearchList>
            </td>
            <td class="lbl">Part Number
            </td>
            <td class="hiddencol">
                <usrctrl:SearchList ID="usrctrlPartNumber" runat="server" DelayTime="250" ItemSelectedJsFn="fnItemselectedPart();"
                    ListHeight="170" maxlength="50" TabIndex="10" UsrCtrlListWidth="275" UsrCtrlWidth="269"
                    ValidateJsFn="fnPartNumberValidate();" Visible="false" WebFunctionName="GetItemData"
                    WebServiceName="SearchList" />
            </td>
        </tr>
    </table>
    </div></div><%-- /qsx-page /qsxFitRoot --%>

</asp:Content>
