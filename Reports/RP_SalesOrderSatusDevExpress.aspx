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
    <br />
    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/WebService/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>


    <table class="bor_table" cellspacing="0" cellpadding="0" border="0" width="850px"
        align="center">
        <tbody>
            <tr>
                <td class="head">
                    <table cellspacing="0" cellpadding="0" width="100%" border="0">
                        <tbody>
                            <tr>
                                <td style="width: 80px" align="left">
                                    <input type="checkbox" id="chkFilters" name="chk_filters" onclick="fnGetIfFilters();"
                                        checked="checked" runat="server" tabindex="1" />
                                    <label id="Label1" for="chkFilters" runat="server">
                                        Filter</label>
                                </td>
                                <td align="center">Sales Order Status And Review
                                </td>
                                <td align="left">&nbsp;
                                </td>
                            </tr>
                        </tbody>
                    </table>
                </td>
            </tr>
            <tr>
                <td height="20">
                    <asp:HiddenField ID="hidCurrDt" runat="server" />
                    <asp:HiddenField ID="hidCustomer" runat="server" />
                    <asp:HiddenField ID="hidItem" runat="server" />
                    <asp:HiddenField ID="hidPartNumber" runat="server" />
                    <asp:HiddenField ID="hidSupplier" runat="server" />
                    <asp:HiddenField ID="hidItemId" runat="server" />
                    <asp:HiddenField ID="hidDate" runat="server"></asp:HiddenField>
                </td>
            </tr>
            <tr>
                <td align="left">
                    <asp:Panel ID="PnlDateFilter" runat="server" Width="892px">
                        <table align="center" width="900">
                            <tr>
                                <td valign="top" width="400">
                                    <table width="400">
                                        <tr>
                                            <td class="lbl" width="170">SO No From
                                            </td>
                                            <td onkeypress="if ( isNaN( String.fromCharCode(event.keyCode) )) return false;">
                                                <asp:TextBox ID="txtSONoFrom" runat="server" CssClass="txtbox" TabIndex="2" Width="100"></asp:TextBox>
                                            </td>
                                            <td class="lbl" width="60">SO No To
                                            </td>
                                            <td onkeypress="if ( isNaN( String.fromCharCode(event.keyCode) )) return false;"
                                                width="100">
                                                <asp:TextBox ID="txtSOTo" runat="server" CssClass="txtbox" TabIndex="3" Width="100"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td height="5"></td>
                                        </tr>
                                        <tr>
                                            <td class="lbl" width="170">Customer
                                            </td>
                                            <td width="120" colspan="3">
                                                <usrctrl:SearchList ID="usrctrlCustomer" UsrCtrlListWidth="450" runat="server" maxlength="50"
                                                    TabIndex="7" UsrCtrlWidth="269" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnCustomerSelected();"
                                                    WebServiceName="SearchList" WebFunctionName="GetCustData"></usrctrl:SearchList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td height="5"></td>
                                        </tr>
                                        <tr>
                                            <td class="lbl" width="100">Status
                                            </td>
                                            <td width="100">
                                                <asp:DropDownList runat="server" ID="cboStatus" CssClass="txtbox" TabIndex="11" Width="100">
                                                    <asp:ListItem Value="0">All</asp:ListItem>
                                                    <asp:ListItem Value="1">Open</asp:ListItem>
                                                    <asp:ListItem Value="2">Completed</asp:ListItem>
                                                    <asp:ListItem Value="3">ShortClosed</asp:ListItem>
                                                    <asp:ListItem Value="4">Cancelled</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td valign="top" width="450">
                                    <table width="480">
                                        <tr>
                                            <td class="lbl" width="230">SO Date From
                                            </td>
                                            <td width="180">
                                                <input id="txtDateFrom" runat="server" enabled="false" style="width: 90px;" maxlength="50"
                                                    class="txtbox_date" borderwidth="1px" type="text" readonly="readOnly" tabindex="4"
                                                    cssclass="txtbox_disable" />
                                                &nbsp;
                                                <button id="btndtfrm" type="reset" causesvalidation="false" tabindex="5" class="btn">
                                                    ...</button>
                                            </td>
                                            <td class="lbl" width="190">SO Date To
                                            </td>
                                            <td style="width: 239px">
                                                <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50" style="width: 90px;"
                                                    enabled="false" type="text" readonly="readOnly" tabindex="6" class="txtbox_date"
                                                    cssclass="txtbox_disable" />
                                                &nbsp;
                                                <button id="btnreqdt" type="reset" causesvalidation="false" class="btn" tabindex="6">
                                                    ...</button>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td height="5"></td>
                                        </tr>
                                        <tr>
                                            <td class="lbl" width="230">Due Date From
                                            </td>
                                            <td>

                                                <%-- <asp:UpdatePanel ID="upnlDueFrom" runat="server" UpdateMode="Conditional"  ChildrenAsTriggers="false">
    <ContentTemplate>--%><input name="text" type="text" class="txtbox_date" id="txtDueFrom" tabindex="8" maxlength="50"
        readonly="readOnly" style="width: 90px;" runat="server" borderwidth="1px" enabled="false" />
                                                &nbsp;
                                                            <button id="btnDueFrom" type="reset" causesvalidation="false" class="btn" tabindex="9">
                                                                ...</button>
                                                <%-- </ContentTemplate> 
                                            </asp:UpdatePanel> --%>
                                            </td>
                                            <td class="lbl" width="100">Due Date To</td>
                                            <td style="width: 239px">

                                                <%-- <asp:UpdatePanel ID="upnlDueTo" runat="server" UpdateMode="Conditional"  ChildrenAsTriggers="false">
    <ContentTemplate>--%><input id="txtDueTo" runat="server" borderwidth="1px" maxlength="50" style="width: 90px;"
        enabled="false" class="txtbox_date" type="text" readonly="readOnly" tabindex="9" />
                                                &nbsp;
                                                            <button id="btnDueTo" type="reset" causesvalidation="false" class="btn" tabindex="10">
                                                                ...</button>
                                                <%-- </ContentTemplate> 
                                            </asp:UpdatePanel> --%>
                                                        
                                            </td>
                                        </tr>


                                        <tr>

                                            <td class="lbl">Balance Qty
                                            </td>
                                            <td style="height: 25px; width: 138px;">
                                                <asp:DropDownList runat="server" ID="cboBalanceQty" CssClass="txtbox" TabIndex="12" Width="130">
                                                    <asp:ListItem Value="0">All</asp:ListItem>
                                                    <asp:ListItem Value="1">>0</asp:ListItem>
                                                    <asp:ListItem Value="2">=0</asp:ListItem>
                                                </asp:DropDownList>


                                            </td>
                                            <td class="lbl">Approval Status
                                            </td>
                                            <td style="height: 25px; width: 138px;">
                                                <asp:DropDownList runat="server" ID="cboApprovalStatus" CssClass="txtbox" TabIndex="13" Width="130">
                                                    <asp:ListItem Value="0">All</asp:ListItem>
                                                    <asp:ListItem Value="1">Yes</asp:ListItem>
                                                    <asp:ListItem Value="2">No</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                    </table>
                                </td>



                            </tr>
                            <tr>
                                <td height="5"></td>
                            </tr>
                            <tr>
                                <td align="center" width="850px" colspan="2" style="height: 27px">
                                    <table border="0" cellpadding="0" cellspacing="0" width="850px" align="center">
                                        <tr>
                                            <td width="850px" align="center">
                                                <asp:Button runat="server" ID="btnSearch" CssClass="btn" Text="Search" Width="55"
                                                    TabIndex="14" OnClientClick=" return fnFromToDateCompare();"></asp:Button>
                                                &nbsp;
                                                <asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear" Width="55" TabIndex="15"
                                                    OnClientClick="return  fnCustomizationWindowClear();"></asp:Button>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </td>
            </tr>
            <tr>
                <td style="height: 10px"></td>
            </tr>
            <tr>
                <td>
                    <table>
                        <tbody>
                            <tr>
                                <td>
                                    <dx:ASPxButton ID="btn_CustomizationWindow" runat="server" Text="Show Customization Window"
                                        TabIndex="16" AutoPostBack="false" UseSubmitBehavior="false" ClientInstanceName="SalesOrderRegister">
                                        <ClientSideEvents Click="function (s,e){ fnCustomizationWindowbtnClick(s,e);}" />
                                    </dx:ASPxButton>
                                </td>
                            </tr>
                        </tbody>
                    </table>
                </td>
            </tr>


            <tr>
                <td align="center">
                    <asp:Label runat="server" ID="lblErrMsg" CssClass="error_msg"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:UpdatePanel ID="uplGrid" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <asp:Panel ID="pnlGridsales" runat="server" Style="padding: 0 0 0 5px" ScrollBars="Horizontal">
                                <dx:ASPxGridView ID="gvwSalesOrderViewer" runat="server" AutoGenerateColumns="False" Settings-HorizontalScrollBarMode="Auto"
                                    Width="1300px" KeyFieldName="SaleOrderID" ClientInstanceName="sbSalesOrder">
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
                                        <Header Font-Bold="True" ForeColor="White" Wrap="True">
                                        </Header>
                                        <AlternatingRow BackColor="#B1D6FA">
                                        </AlternatingRow>
                                        <Footer BackColor="#3C7FAF" ForeColor="White" HorizontalAlign="Right">
                                        </Footer>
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
                </td>
            </tr>
            <tr>
                <td>
                    <table cellspacing="0" cellpadding="0" width="500" align="center">
                        <tr>
                            <td colspan="6">
                                <dx:ASPxGridViewExporter ID="gweSalesOrder" GridViewID="gvwSalesOrderViewer" TopMargin="19"
                                    runat="server" Landscape="True">
                                    <PageHeader>
                                        <Font Size="Smaller"></Font>
                                    </PageHeader>
                                    <PageFooter>
                                        <Font Size="Smaller"></Font>
                                    </PageFooter>
                                </dx:ASPxGridViewExporter>
                            </td>
                        </tr>
                        <tr style="padding-left: 10px">
                            <td width="100" class="lbl">
                                <asp:Label ID="lblEMode" runat="server" Text="Export Mode" Width="80"></asp:Label>
                            </td>
                            <td width="130">
                                <asp:DropDownList ID="cboEMode" CssClass="txtbox" runat="server" Width="116px" TabIndex="17">
                                    <asp:ListItem Value="0">Master</asp:ListItem>
                                    <asp:ListItem Value="1">Master &amp; Detail</asp:ListItem>
                                </asp:DropDownList>
                            </td>
                            <td width="100" class="lbl">
                                <asp:Label ID="lblEType" runat="server" Text="Export Type" Width="80"></asp:Label>
                            </td>
                            <td width="90">
                                <asp:DropDownList ID="cboExport" runat="server" CssClass="txtbox" Width="125" TabIndex="18">
                                    <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                                    <asp:ListItem Text="Csv" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Pdf" Value="2"></asp:ListItem>
                                    <asp:ListItem Text="Xls" Value="3"></asp:ListItem>
                                    <asp:ListItem Text="Rtf" Value="4"></asp:ListItem>
                                </asp:DropDownList>
                            </td>
                            <td>
                                <asp:Button ID="btn_Export" runat="server" Text="Export" TabIndex="19" OnClientClick="return fnExport();"
                                    CssClass="btn" />
                            </td>
                </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td height="10"></td>
            </tr>
    </table>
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



</asp:Content>
