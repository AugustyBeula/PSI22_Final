<%@ Page Title="Sales Delivery Return Register New" Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_DCSalesReturnReg_Devexp.aspx.vb" Inherits="Reports_RP_DCSalesReturnReg_Devexp" %>



<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Header" Src="~/Usr_Ctrl/UsrCtrk_ItemSearchQuery_Stock_Property.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <br />

    <script language='javascript' src="../js/calendar.js?v=1" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>

    <%--<script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>--%>

    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>

    <%--<script language='javascript' src="../js/RP_PurchaseOrderReg_Devexp.js?v=5.3" type="text/javascript"></script>--%>

    <script language='javascript' src="../js/RP_DCSalesReturnReg_Devexp.js?v=1.4" type="text/javascript"></script>




    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>

    <!--Header-->
    <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
        <ContentTemplate>
            <table class="bor_table" cellspacing="0" cellpadding="0" align="center" border="0" width="100%">
                <tbody>
                    <tr>
                        <td class="head" style="width: 1500px">
                            <table cellspacing="0" cellpadding="0" border="0" style="width: 1200px">
                                <tbody>
                                    <tr>
                                        <td style="width: 497px">
                                            <asp:UpdatePanel ID="uplFilter" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <asp:CheckBox ID="chkFilters" onclick="fnGetIfFilters()" runat="server" Text="Filter"
                                                        TabIndex="1"></asp:CheckBox>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                        <td align="center" style="width: 1412px">
                                            Sales Delivery Return Register New
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td height="20" style="width: 1200px">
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
                    <tr>
                        <td align="center">
                            <asp:Label ID="lblerrmsg" runat="server" CssClass="error_msg"></asp:Label>
                        </td>
                    </tr>
                    <tr align="left">
                        <td align="left" width="1500">
                            <asp:Panel ID="PnlDateFilter" runat="server">
                                <table cellspacing="0" cellpadding="0">
                                    <tr>
                                        <td class="lbl" style="padding-left:50px">
                                            V.No From
                                        </td>
                                        <td style="width: 154px">
                                            <asp:UpdatePanel ID="Upl_lbl_PrefixFrom" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <table>
                                                        <tr>
                                                            <td>
                                                                <asp:TextBox Width="80" runat="server" ID="txtVoucherFrom" TabIndex="2" CssClass="txtbox"
                                                                    MaxLength="50" onkeypress="return PrecessKeyNumeric(this,event)"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                        <td class="lbl" align="right">
                                            V.No To
                                        </td>
                                        <td style="width: 182px" align="left">
                                            <asp:UpdatePanel ID="Upl_lbl_PrefixTo" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <table>
                                                        <tr>
                                                            <td>
                                                                <asp:TextBox runat="server" Width="80" ID="txtVoucherTo" TabIndex="3" CssClass="txtbox"
                                                                    MaxLength="50" onkeypress="return PrecessKeyNumeric(this,event)"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                        <td class="lbl">
                                            Voucher Date From
                                        </td>
                                        <td align="left" style="width: 159px">
                                            <table>
                                                <tr>
                                                    <td>
                                                        <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" width="81"
                                                         maxlength="50" borderwidth="1px" type="text" readonly="readOnly" />&nbsp;
                                                    </td>
                                                    <td>
                                                        <button style="width: 21px; height: 17px" id="btndtfrm" type="reset" causesvalidation="false"
                                                tabindex="4" class="btn">
                                                ...</button>
                                                    </td>
                                                </tr>
                                            </table>
                                            
                                            
                                        </td>
                                        <td class="lbl">
                                            Voucher Date To
                                        </td>
                                        <td align="left" style="width: 159px">
                                            <table>
                                                <tr>
                                                    <td>
                                                        <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50" width="81px"
                                                     enabled="false" class="txtbox_date" type="text" readonly="readOnly" />&nbsp;
                                                    </td>
                                                    <td>
                                                         <button style="width: 21px; height: 17px" id="btnreqdt" type="reset" causesvalidation="false"
                                                tabindex="5" class="btn">
                                                ...</button>
                                                    </td>
                                                </tr>
                                            </table>
                                            
                                           
                                        </td>
                                        
                                    </tr>
                                    <tr>
                                        <td height="5" colspan="4">
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="4" height="5">
                                        </td>
                                    </tr>
                                     <tr>
                                         <td class="lbl" style="padding-left:20px">
                                                Customer</td>
                                            <td style="width: 200px">
                                                <usrctrl:SearchList ID="usrctrlCustomer" runat="server" ValidateJsFn="fnCustomerValidate();"
                                                    WebServiceName="SearchList" WebFunctionName="fnCustomers" ItemSelectedJsFn="fnCustSelected();"
                                                    DelayTime="100" ListHeight="150" MaxLength="50" UsrCtrlWidth="200" TabIndex="6" ></usrctrl:SearchList>
                                                <asp:HiddenField ID="hidCustomer" runat="server" />
                                                <asp:HiddenField ID="hidCustomerID" runat="server" />
                                                <%--<asp:TextBox ID="txtCustomer" runat="server" CssClass="txtbox"></asp:TextBox>--%>
                                            </td>
                                          <td class="lbl"  style="padding-left:20px">
                                                Stock Point</td>
                                            <td style="width: 182px">
                                                <asp:DropDownList ID="cboStockPoint" runat="server" CssClass="txtbox" TabIndex="7">
                                                </asp:DropDownList></td>
                                         <td class="lbl"> 
                                            Order By
                                        </td>
                                        <td>
                                            <asp:DropDownList ID="cboOrder" runat="server" CssClass="txtbox" TabIndex="8"> 
                                                <asp:ListItem Value="1" Text="V.No"></asp:ListItem>
                                                <asp:ListItem Value="2" Text="V.Date"></asp:ListItem>
                                                <asp:ListItem Value="3" Text="Customer"></asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                        <td class="lbl"> 
                                            Sort By
                                        </td>
                                        <td>
                                            <asp:DropDownList ID="cboAss" runat="server" CssClass="txtbox" TabIndex="9">
                                                <asp:ListItem Value="1" Text="Desc"></asp:ListItem>
                                                <asp:ListItem Value="2" Text="Asc"></asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                         <td colspan="2" style="padding-left: 1em">
                                            <asp:CheckBox ID="Chkdetailed" runat="server" AutoPostBack="true" CssClass="lbl_chk"
                                                TabIndex="10" Width="145px" Text=" Detailed" OnClick="fnchkchange();" />
                                        </td>

                                    </tr>
                                    <tr>
                                        <td colspan="4" height="20">
                                        </td>
                                    </tr>
                                </table>
                               
                                <table>
                                    <tr>
                                        <td colspan="2" width="1500" style="padding-left:100px">
                                             <asp:UpdatePanel ID="upnlproperty" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                            <asp:Panel ID="ItemGridPanel" runat="server" Width="1025px">
                                                <table border="0" cellpadding="0" cellspacing="0" width="800" class="bor_table" align="center">
                                                    <tr>
                                                        <td bgcolor="#9dc7f6" height="10">
                                                        </td>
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
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" height="10">
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="right" style="width: 320px">
                                            <asp:Button ID="btnSearch" runat="server" CssClass="btn" TabIndex="22" Text="Search"
                                                Width="50px" />
                                        </td>
                                        <td align="left" style="padding-left:10px" width="500">
                                            <asp:Button ID="btnClear" runat="server" CssClass="btn" TabIndex="23" Text="Clear"
                                                OnClientClick="return fnctrlclear();" Width="50px" />
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </td>
                    </tr>
                    <tr>
                        <td >
                            <dx:ASPxButton ID="buttonToggleCustomWindow" runat="server" Text="Show Customization Window"
                                AutoPostBack="false" TabIndex="24" ClientInstanceName="btnToggleCustomWindow">
                                <ClientSideEvents Click="function(s, e) {OnBtnToggleCustomWindowClick(s,e);}" />
                            </dx:ASPxButton>
                        </td>
                    </tr>
                   
                    <!--/Header-->

                    <!--Master Report-->

                    <tr>
                        <td>
                            <table align="left">
                                <tr>
                                    <td align="left">
                                        <asp:UpdatePanel ID="UpnlgrdMaster" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:Panel ID="PnlMaster" runat="server" Wrap="False">
                                                    <dx:ASPxGridView ID="gv_DCSalRetRegMaster" runat="server" KeyFieldName="DCSaleReturnID"
                                                        ClientInstanceName="gv_DCSalRetRegMaster" AutoGenerateColumns="false" width="1810px">
                                                        <ClientSideEvents CustomizationWindowCloseUp="OnCustomizationWindowCloseUp" />
                                                        <SettingsCustomizationWindow Enabled="True" />
                                                        <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True"
                                                            ShowGroupPanel="True" ShowHeaderFilterButton="True" HorizontalScrollBarMode="Visible" />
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
                                                        <SettingsBehavior ColumnResizeMode="Control" />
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
                                                            <Header Font-Bold="True" ForeColor="White" >
                                                            </Header>
                                                            <AlternatingRow BackColor="#B1D6FA">
                                                            </AlternatingRow>
                                                            <Cell Wrap="True">
                                                            </Cell>
                                                            <Footer BackColor="#3c7eae" ForeColor="White" Font-Bold="true" HorizontalAlign="Right">
                                                            </Footer>
                                                        </Styles>
                                                    </dx:ASPxGridView>
                                                </asp:Panel>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>

                <!--/Master Report-->

                <!--DetailedReport-->

                    <tr>
                        <td style="width: 1500px">
                            <table align="left" >
                                <tr>
                                    <td align="left">
                                        <asp:UpdatePanel ID="UpnlgrdDetailed" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:Panel ID="PnlgrdDetailed" runat="server" Width="1500px" Wrap="true">
                                                    <dx:ASPxGridView ID="gv_DCSalRetRegDetailed" runat="server" KeyFieldName="PurchaseOrderID"
                                                        ClientInstanceName="gv_DCSalRetRegDetailed" AutoGenerateColumns="false" Width="2770px">
                                                        <ClientSideEvents CustomizationWindowCloseUp="OnCustomizationWindowCloseUp" />
                                                        <SettingsCustomizationWindow Enabled="True" />
                                                        <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True"
                                                            ShowGroupPanel="True" ShowHeaderFilterButton="True" HorizontalScrollBarMode="Visible" />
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
                                                        <SettingsBehavior ColumnResizeMode="Control" />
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
                                                            <Header Font-Bold="True" ForeColor="White">
                                                            </Header>
                                                            <AlternatingRow BackColor="#B1D6FA">
                                                            </AlternatingRow>
                                                            <Cell Wrap="True">
                                                            </Cell>
                                                            <Footer BackColor="#3c7eae" ForeColor="White" Font-Bold="true" HorizontalAlign="Right">
                                                            </Footer>
                                                        </Styles>
                                                    </dx:ASPxGridView>
                                                </asp:Panel>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>

                    <!--/Detailed Report-->

                </tbody>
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
                                Loading…<br />
                                <br />
                                <img src="../images/Progress.gif" alt="" id="Progress" /></div>
                            &nbsp;</ProgressTemplate>
                    </asp:UpdateProgress>
                    &nbsp;
                </td>
            </tr>
        </table>
    </center>
        
     <table cellspacing="0" cellpadding="0" border="0" align="center" width="1500">
        <tr>
            <td style="width: 2422px">
                <table cellspacing="0" cellpadding="0" border="0">
                    <tr>
                        <td>
                            <dx:ASPxGridViewExporter ID="gvExport_DCSalRetReg" TopMargin="19" LeftMargin="19"
                                RightMargin="19" BottomMargin="19" runat="server">
                                <PageHeader>
                                    <Font Size="Smaller"></Font>
                                </PageHeader>
                                <PageFooter>
                                    <Font Size="Smaller"></Font>
                                </PageFooter>
                            </dx:ASPxGridViewExporter>
                        </td>
                    </tr>
                    <tr>
                        <td height="10">
                        </td>
                    </tr>
                    <tr align="center">
                        <td class="lbl">
                            &nbsp;
                            <asp:Label ID="lblEType" runat="server" Width="751px" Text="Export" Height="16px"></asp:Label>
                        </td>
                        <td>
                            <asp:DropDownList ID="cboExport" runat="server" Width="125" CssClass="txtbox" TabIndex="25">
                                <asp:ListItem Text="Pdf" Value="1"></asp:ListItem>
                                <asp:ListItem Text="Xls" Value="2"></asp:ListItem>
                            </asp:DropDownList>
                            &nbsp;
                            <asp:Button ID="btn_Export" TabIndex="26" runat="server" CssClass="btn" Text="Export">
                            </asp:Button>
                        </td>
                    </tr>
                    <tr>
                        <td height="15">
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>

</asp:Content>

