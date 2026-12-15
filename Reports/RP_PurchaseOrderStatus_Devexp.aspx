<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_PurchaseOrderStatus_Devexp.aspx.vb" Inherits="Reports_RP_PurchaseOrderStatus_Devexp" Title="Purchase Order Status Report " %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>

<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar1.js" type="text/javascript" ></script>
    

    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>

    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_PurchaseorderStatusVoucherno_Devexp.js?v=1.3" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_ReportSearch.js" type="text/javascript"></script>

    <!-- Redesign: same look as Reports/RP_PurchaseRatehistory.aspx (qsx header +
         cards, Quotation Followup grid skin).
         Original markup: RP_PurchaseOrderStatus_Devexp.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* Header Filter toggle: one-character gap between the box and "Filter",
           and the whole toggle moved 15px in from the Export controls. */
        .qtn-app .qrg-filtertoggle { margin-right: 15px; }
        .qtn-app .qrg-filtertoggle input[type="checkbox"] { margin: 0 .4em 0 0 !important; }
        /* Supplier suggestion list: as wide as the Supplier box, drawn above the
           results card below. */
        .qtn-app .qsx-filtercard { position: relative; z-index: 20; overflow: visible !important; }
        .qtn-app .qsx-filtercard .qs-card__body { overflow: visible !important; }
        .qtn-app .qrg-cust select[id$="lstitems"] { width: 370px !important; box-sizing: border-box; }
        /* Narrower PO No From / To boxes with "To" pulled in next to them; Supplier spans
           exactly those two boxes. The whole filter block stays centred. */
        .qtn-app .qrg-fgrid.pos-fgrid { grid-template-columns: max-content 160px max-content 160px max-content 220px max-content 220px; }
        /* Expanded row (item details): light background around the item grid. */
        .qfu-grid td[class*="dxgvDetailCell"] { background: #f9fbfe !important; padding: 10px !important; }
    </style>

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
                    <div class="qs-title">Purchase Order Status</div>
                    <div class="qs-subtitle">Purchase / Reports</div>
                </div>
            </div>
            <div class="qsx-header__right">
                <div class="qrg-tools">
                    <span class="qrg-filtertoggle">
                        <asp:CheckBox ID="chkFilters" onclick="fnGetIfFilters()" runat="server" Text="Filter" TabIndex="1"></asp:CheckBox>
                    </span>
                    <asp:Label ID="lblEMode" runat="server" Text="Export Mode"></asp:Label>
                    <asp:DropDownList ID="cboEMode" runat="server" CssClass="txtbox" Width="116px" TabIndex="14">
                        <asp:ListItem Value="1">Master</asp:ListItem>
                        <asp:ListItem Value="2">Master &amp; Detail</asp:ListItem>
                    </asp:DropDownList>
                    <asp:Label ID="lblEType" runat="server" Text="Export Type"></asp:Label>
                    <asp:DropDownList ID="cboExport" runat="server" Width="125" CssClass="txtbox" TabIndex="15">
                        <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                        <asp:ListItem Text="Csv" Value="1"></asp:ListItem>
                        <asp:ListItem Text="Pdf" Value="2" Selected="True"></asp:ListItem>
                        <asp:ListItem Text="Xls" Value="3"></asp:ListItem>
                        <asp:ListItem Text="Rtf" Value="4"></asp:ListItem>
                    </asp:DropDownList>
                    <asp:Button ID="btn_Export" TabIndex="16" runat="server" CssClass="btn" Text="Export" OnClientClick="return fnexporttype()"></asp:Button>
                </div>
            </div>
        </div>

    <table border="0" cellpadding="0" cellspacing="0" width="100%" class="bor_table qsx-maintable" align="center">
        <tr style="display: none;">
            <td class="head">Purchase Order Status</td>
        </tr>
        <tr>
            <td>
                <asp:HiddenField ID="hidCurrDt" runat="server" />
                <asp:HiddenField ID="hidSupplier" runat="server" />
                <asp:HiddenField ID="hidItem" runat="server" />
                <asp:HiddenField ID="hidPartNumber" runat="server" />
                <asp:HiddenField ID="hidItemId" runat="server" />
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
                    <div class="qrg-fgrid pos-fgrid">
                        <%-- Row 1 --%>
                        <span class="qs-label">PO No From</span>
                        <div>
                            <asp:TextBox ID="txtPONoFrom" runat="server" onkeypress="if (isNaN( String.fromCharCode(event.keyCode) )) return false;" CssClass="txtbox" Width="100" TabIndex="2"></asp:TextBox>
                        </div>
                        <span class="qs-label">To</span>
                        <div>
                            <asp:TextBox ID="txtPOTo" runat="server" onkeypress="if (isNaN( String.fromCharCode(event.keyCode) )) return false;" CssClass="txtbox" Width="100" TabIndex="3"></asp:TextBox>
                        </div>
                        <span class="qs-label">PO Date From</span>
                        <div class="qrg-date">
                            <input id="txtDateFrom" runat="server" borderwidth="1px" maxlength="50" width="90px"
                                class="txtbox_date" type="text" readonly="readOnly" />
                            <button id="btndtfrm" type="reset" causesvalidation="false" class="btn" tabindex="4" title="Pick date">&#128197;</button>
                        </div>
                        <span class="qs-label">To</span>
                        <div class="qrg-date">
                            <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50" width="90px"
                                enabled="false" class="txtbox_date" type="text" readonly="readOnly" />
                            <button id="btndtto" type="reset" causesvalidation="false" class="btn" tabindex="5" title="Pick date">&#128197;</button>
                        </div>
                        <%-- Row 2 (same order as before: Supplier on the left, Due Dates on the right) --%>
                        <span class="qs-label">Supplier</span>
                        <div class="qrg-cust" style="grid-column: span 3;">
                            <usrctrl:SearchList ID="usrctrlSupplier" runat="server" MaxLength="50" UsrCtrlWidth="275"
                                ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnSupplierSelected();" WebServiceName="SearchList"
                                WebFunctionName="GetSuppData" UsrCtrlListWidth="275" TabIndex="6"></usrctrl:SearchList>
                        </div>
                        <span class="qs-label">Due Date From</span>
                        <div class="qrg-date">
                            <input name="text" type="text" class="txtbox_date" id="txtDueFrom" maxlength="50"
                                readonly="readOnly" width="90px" runat="server" borderwidth="1px" enabled="false" />
                            <button id="btnDueFrom" type="reset" causesvalidation="false" class="btn" tabindex="7" title="Pick date">&#128197;</button>
                        </div>
                        <span class="qs-label">To</span>
                        <div class="qrg-date">
                            <input id="txtDueTo" runat="server" borderwidth="1px" maxlength="50" width="90px"
                                enabled="false" class="txtbox_date" type="text" readonly="readOnly" />
                            <button id="btnDueTo" type="reset" causesvalidation="false" class="btn" tabindex="8" title="Pick date">&#128197;</button>
                        </div>
                        <%-- Row 3: Po Status under Supplier, Balance Qty under Due Date From --%>
                        <span class="qs-label">Po Status</span>
                        <div>
                            <asp:DropDownList ID="cboPoStatus" TabIndex="9" runat="server" CssClass="txtbox">
                                <asp:ListItem Value="-1">All</asp:ListItem>
                                <asp:ListItem Value="0" Text="Open"></asp:ListItem>
                                <asp:ListItem Value="1" Text="Completed"></asp:ListItem>
                                <asp:ListItem Value="2" Text="Cancelled"></asp:ListItem>
                                <asp:ListItem Value="3" Text="ShortClosed"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <span></span><div></div>
                        <span class="qs-label">Balance Qty</span>
                        <div>
                            <asp:DropDownList runat="server" ID="cboBalQty" CssClass="txtbox" TabIndex="10" Width="130">
                                <asp:ListItem Value="0">All</asp:ListItem>
                                <asp:ListItem Value="1">>0</asp:ListItem>
                                <asp:ListItem Value="2">=0</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <span></span><div></div>
                    </div>
                    <div class="qrg-actions">
                        <asp:Button runat="server" ID="btnSearch" CssClass="btn" Text="Search" Width="55"
                            TabIndex="11" OnClientClick="return fntxtVnoSelected();"></asp:Button>
                        <asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear" Width="55" TabIndex="12" OnClientClick="return  fnCustomizationWindowClear();"></asp:Button>
                    </div>
                </asp:Panel>
                    </div>
                </div>
            </td>
        </tr>
        <!--Grid-->
        <tr>
            <td>
                <div class="qs-card qs-gap">
                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Purchase Orders</div>
                    <div class="qs-card__body" id="qsxRepBody">
                        <div class="qrg-gridtools">
                            <dxe:ASPxButton ID="btn_CustomizationWindow" runat="server" Text="Show Customization Window"
                                TabIndex="13" AutoPostBack="false" UseSubmitBehavior="false" ClientInstanceName="POStatus">
                                <ClientSideEvents Click="function (s,e){ fnCustomizationWindowbtnClick(s,e);}" />
                            </dxe:ASPxButton>
                        </div>
                            <asp:UpdatePanel ID="upnlGrid" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
                                <ContentTemplate>
                                    <dxwgv:ASPxGridView ID="Grd_PurchaseOrderStatus" KeyFieldName="PurchaseOrderID" runat="server"
                                        Width="100%" CssClass="qfu-grid" DataSourceID="Sql_DSPurchaseOrderStatus" ClientInstanceName="PurchaseOrderStatus">
                                        <Settings ShowFilterBar="Visible" ShowFilterRow="True" ShowFilterRowMenu="True" ShowFooter="True"
                                            ShowHeaderFilterButton="True" ShowGroupPanel="True" />
                                        <SettingsBehavior ColumnResizeMode="Control" />
                                        <SettingsDetail ShowDetailRow="True" AllowOnlyOneMasterRowExpanded="True" />
                                        <Columns>

                                           <%--  <dxwgv:GridViewDataTextColumn Caption="S.No" VisibleIndex="0" Width="50">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Center">
                                                </CellStyle>
                                            </dxwgv:GridViewDataTextColumn>--%>

                                            <dxwgv:GridViewDataColumn Caption="PO.No" FieldName="PINo" Width="70" VisibleIndex="1">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Center">
                                            </CellStyle>
                                            <DataItemTemplate>
                                                <a href='../Purchase/TN_Purchase_Order.aspx?id=<%# Eval("PurchaseOrderID")%> &amp;FA_VFlag=1'
                                                    target="bor_blank">
                                                    <%#Eval("PINo")%>
                                                </a>
                                            </DataItemTemplate>
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataTextColumn Caption="PO Date" FieldName="Date" Width="110" Settings-AllowAutoFilter="False" Settings-AllowHeaderFilter="False" PropertiesTextEdit-DisplayFormatString="dd-MMM-yyyy" VisibleIndex="2">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Center">
                                                </CellStyle>
                                            </dxwgv:GridViewDataTextColumn>
                                            <dxwgv:GridViewDataColumn Caption="Supplier" FieldName="Supplier" Width="400" VisibleIndex="3">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataColumn Caption="Total Qty" FieldName="TotalQuantity" Width="110" VisibleIndex="4">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Right">
                                                </CellStyle>
                                            </dxwgv:GridViewDataColumn>
                                            <dxwgv:GridViewDataTextColumn Caption="Due Date" FieldName="DueDate" Width="110" Settings-AllowAutoFilter="False" Settings-AllowHeaderFilter="False" PropertiesTextEdit-DisplayFormatString="dd-MMM-yyyy" VisibleIndex="5">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <CellStyle HorizontalAlign="Center">
                                                </CellStyle>
                                            </dxwgv:GridViewDataTextColumn>

                                             <dxwgv:GridViewDataTextColumn Caption="Internal Ref" FieldName="InternalReference" Width="200" Settings-AllowAutoFilter="False" Settings-AllowHeaderFilter="False" PropertiesTextEdit-DisplayFormatString="dd-MMM-yyyy" VisibleIndex="6">
                                                 <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Center">
                                            </CellStyle>
                                                </dxwgv:GridViewDataTextColumn>

                                            <dxwgv:GridViewDataColumn Caption="Status" FieldName="PoStatus" Width="150" VisibleIndex="6">
                                                <HeaderStyle HorizontalAlign="Center" />

                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                                            </dxwgv:GridViewDataColumn>
                                        </Columns>
                                        <Styles>
                                            <Header Font-Bold="True" ForeColor="White" Wrap="False">
                                            </Header>
                                            <AlternatingRow Enabled="True">
                                            </AlternatingRow>
                                            <Footer HorizontalAlign="Right" ForeColor="White" Font-Bold="true">
                                            </Footer>
                                        </Styles>
                                        <SettingsPager AlwaysShowPager="true" Position="Bottom" AllButton-Visible="True">
                                        </SettingsPager>
                                        <Templates>
                                            <DetailRow>
                                                <dxwgv:ASPxGridView ID="Grd_DetPurchaseOrderStatus" runat="server" Width="800" OnBeforePerformDataSelect="OnBef_DSPurchaseOrderStatus">
                                                    <Columns>
                                                        <dxwgv:GridViewDataColumn Caption="Part Number" FieldName="PartNumber" Width="150">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataDateColumn FieldName="ItemName" Caption="Item Name" Width="350">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataDateColumn>

                                                        <dxwgv:GridViewDataColumn FieldName="POQty" Caption="PO Qty" Width="100">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataColumn FieldName="RcvdQty" Caption="Rcvd Qty" Width="100">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>
                                                        <dxwgv:GridViewDataColumn FieldName="BalQty" Caption="Bal Qty" Width="100">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>

                                                    </Columns>
                                                    <SettingsPager Mode="ShowAllRecords">
                                                    </SettingsPager>
                                                    <Styles>
                                                        <Header Font-Bold="True" ForeColor="White">
                                                        </Header>
                                                        <AlternatingRow Enabled="True">
                                                        </AlternatingRow>
                                                    </Styles>
                                                    <SettingsBehavior ColumnResizeMode="Control" />
                                                    <Settings
                                                        ShowFooter="False" />
                                                    <SettingsPager AllButton-Visible="true" AlwaysShowPager="False">
                                                    </SettingsPager>
                                                    <%-- <TotalSummary>
                                                <dxwgv:ASPxSummaryItem FieldName="BalAmount" SummaryType="Sum">
                                                </dxwgv:ASPxSummaryItem>
                                            </TotalSummary>--%>
                                                    <Styles>
                                                        <Footer Font-Bold="true">
                                                        </Footer>
                                                    </Styles>
                                                    <SettingsBehavior AllowSort="false" />

                                                </dxwgv:ASPxGridView>
                                            </DetailRow>

                                        </Templates>
                                        <settingscustomizationwindow enabled="True" />
                                        <ClientSideEvents CustomizationWindowCloseUp="PurchaseOrderStatus_CustomizationWindowCloseUp" />
                                    </dxwgv:ASPxGridView>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                    </div>
                </div>
                            <asp:SqlDataSource runat="server" ID="Sql_DSPurchaseOrderStatus" SelectCommandType="StoredProcedure"
                                SelectCommand="RP_00173_S_PurchaseOrderStatus_Devexp" CancelSelectOnNullParameter="false"
                                ConnectionString="<%$appSettings:ConnectionInfo %>" ProviderName="System.Data.OleDb">
                                <SelectParameters>
                                    <asp:Parameter Name="PONoFrom" DbType="int16" />
                                    <asp:Parameter Name="PONoTo" DbType="int16" />
                                    <asp:Parameter Name="FromDate" DbType="DateTime" />
                                    <asp:Parameter Name="ToDate" DbType="DateTime" />
                                    <asp:Parameter Name="Supplier" DbType="String" />

                                    <asp:Parameter Name="DueFrom" DbType="DateTime" />
                                    <asp:Parameter Name="DueTo" DbType="DateTime" />
                                    <asp:SessionParameter Name="BranchID" DbType="int16" />
                                    <asp:SessionParameter Name="FYear" DbType="int64" />
                                    <asp:Parameter Name="PoStatus" DbType="int16" />
                                    <asp:Parameter Name="BalQty" DbType="int16" />  

                                </SelectParameters>
                            </asp:SqlDataSource>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:SqlDataSource ID="Sql_DSDetPurchaseOrderStatus" runat="server" SelectCommand="RP_00173_S_PurchaseOrderStatusDetail_Devexp"
                                SelectCommandType="StoredProcedure" ConnectionString="<%$appSettings:ConnectionInfo %>"
                                ProviderName="System.Data.OleDb" CancelSelectOnNullParameter="false">
                                <SelectParameters>
                                    <asp:Parameter Name="PurchaseOrderID" DbType="int16" />
                                    <asp:Parameter Name="BalQty" DbType="int16" />
                                    <%-- <asp:Parameter Name="PartNumber" DbType="String" />
                                    <asp:Parameter Name="ItemName" DbType="String" />
                                    <asp:Parameter Name="BalQty" DbType="int16" />--%>
                                </SelectParameters>
                            </asp:SqlDataSource>
            </td>
        </tr>
        <!--End Grid-->
    </table>
    <dxwgv:ASPxGridViewExporter ID="gvexport_PurchaseOrderStatus" GridViewID="Grd_PurchaseOrderStatus"
        runat="server">
    </dxwgv:ASPxGridViewExporter>
    </div>
    </div>
</asp:Content>
