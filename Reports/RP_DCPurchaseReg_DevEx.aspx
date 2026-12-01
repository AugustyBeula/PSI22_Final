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
    <br />


    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/WebService/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>

    <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
        <ContentTemplate>
            <table class="bor_table" cellspacing="0" cellpadding="0" align="center" border="0" width="1500">
                <tbody>
                    <tr>
                        <td class="head" style="width: 1200px">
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
                                        <td align="center" style="width: 1412px">DC Purchase Register New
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
                    <tr>
                        <td align="Left">
                            <asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="Left" width="1500">
                            <asp:Panel ID="PnlDateFilter" runat="server">
                                <table cellspacing="0" cellpadding="0">
                                    <tr>
                                        <td class="lbl">V.No From
                                        </td>
                                        <td style="width: 103px">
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
                                        <td class="lbl" align="right">V.No To
                                        </td>
                                        <td style="width: 137px" align="left">
                                            <asp:UpdatePanel ID="Upl_lbl_PrefixTo" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <table>
                                                        <tr>
                                                            <td>
                                                                <asp:TextBox runat="server" Width="80" ID="txtVoucherTo" TabIndex="3" CssClass="txtbox"
                                                                    MaxLength="50" onkeypress="return PrecessKeyNumeric(this,event)"></asp:TextBox>
                                                            </td>
                                                    </table>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                        <td class="lbl">Date From
                                        </td>
                                        <td align="left" style="width: 159px">
                                            <table>
                                                <tr>
                                                    <td>
                                                        <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" width="81"
                                                            tabindex="4" maxlength="50" borderwidth="1px" type="text" readonly="readOnly" />&nbsp;
                                                    </td>
                                                    <td>
                                                        <button style="width: 21px; height: 17px" id="btndtfrm" type="reset" causesvalidation="false"
                                                            tabindex="5" class="btn">
                                                            ...</button>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                        <td class="lbl">Date To
                                        </td>
                                        <td align="left" style="width: 159px">
                                            <table>
                                                <tr>
                                                    <td>
                                                        <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50" width="81px"
                                                            tabindex="6" enabled="false" class="txtbox_date" type="text" readonly="readOnly" />&nbsp;
                                                    </td>
                                                    <td>
                                                        <button style="width: 21px; height: 17px" id="btnreqdt" type="reset" causesvalidation="false"
                                                            tabindex="7" class="btn">
                                                            ...</button>
                                                    </td>
                                                </tr>
                                            </table>


                                        </td>


                                    </tr>
                                    <tr>
                                        <td height="5" colspan="4"></td>
                                    </tr>
                                    <tr>
                                        <td class="lbl" width="140">Stock Point
                                        </td>
                                        <td style="width: 220px">

                                            <asp:DropDownList ID="cbostockpoint" runat="server" CssClass="txtbox" TabIndex="8">
                                                <%-- <asp:ListItem Value="-1">All</asp:ListItem>
                                            <asp:ListItem Value="9" Text="ATHI STORE"></asp:ListItem>
                                            <asp:ListItem Value="4" Text="Godown"></asp:ListItem>
                                            <asp:ListItem Value="1" Text="HO"></asp:ListItem>
                                            <asp:ListItem Value="6" Text="New Stock Point"></asp:ListItem>
                                            <asp:ListItem Value="5" Text="STock"></asp:ListItem>--%>
                                            </asp:DropDownList>
                                        </td>
                                        <td class="lbl">Against
                                        </td>
                                        <td style="width: 220px">
                                            <asp:DropDownList ID="cboAgainst" runat="server" CssClass="txtbox" TabIndex="9">
                                                <asp:ListItem Value="-1">All</asp:ListItem>
                                                <asp:ListItem Value="1" Text="Direct"></asp:ListItem>
                                                <asp:ListItem Value="2" Text="Purchase Order"></asp:ListItem>
                                            </asp:DropDownList>
                                        </td>

                                        <td class="lbl">Supplier
                                        </td>
                                        <td colspan="3">
                                            <usrctrl:SearchList ID="usrctrlSupplier" runat="server" MaxLength="50" UsrCtrlWidth="300"
                                                ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnSupplierSelected();" WebServiceName="SearchList"
                                                WebFunctionName="GetSuppData" UsrCtrlListWidth="275" TabIndex="10"></usrctrl:SearchList>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td height="5" colspan="4"></td>
                                    </tr>

                                    <tr>
                                        <td class="lbl">Supplier Reference No
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtSuppRefNo" runat="server" MaxLength="50" CssClass="txtbox" TabIndex="11" onkeypress="return /[0-9a-zA-Z]/i.test(event.key)"></asp:TextBox>
                                        </td>

                                        <td class="lbl">Order By</td>
                                        <td>
                                            <asp:DropDownList ID="cboOrderBy" runat="server" CssClass="txtbox" TabIndex="12">
                                                <asp:ListItem Text="V.No" Value="-1"></asp:ListItem>
                                                <asp:ListItem Text="V.Date" Value="1"></asp:ListItem>
                                                <asp:ListItem Text="Supplier" Value="2"></asp:ListItem>
                                            </asp:DropDownList></td>
                                        <td class="lbl">Sort By</td>
                                        <td style="width: 220px" colspan="2">
                                            <asp:DropDownList ID="cboSortBy" runat="server" CssClass="txtbox" TabIndex="13">
                                                <asp:ListItem Text="Desc" Value="-1"></asp:ListItem>
                                                <asp:ListItem Text="Asc" Value="1"></asp:ListItem>
                                            </asp:DropDownList></td>
                                        <td>
                                            <asp:CheckBox ID="Chkdetailed" runat="server" AutoPostBack="true" CssClass="lbl_chk"
                                                TabIndex="14" Width="215px" Text="  Detailed" OnClick="fnchkchange();" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="4" height="20"></td>
                                    </tr>
                                </table>

                                <table>
                                    <tr>
                                        <td align="center" colspan="2" width="1500">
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
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" height="10"></td>
                                    </tr>
                                    <tr>
                                        <td align="center" width="850px" colspan="2" style="height: 27px">
                                            <table border="0" cellpadding="0" cellspacing="0" width="850px" align="center">
                                                <tr>
                                                    <td width="850px" align="center">
                                                        <asp:Button runat="server" ID="btnSearch" CssClass="btn" Text="Search" Width="55"
                                                            TabIndex="15"></asp:Button>
                                                        &nbsp;
                                                <asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear" Width="55" TabIndex="16"
                                                    OnClientClick="return fnctrlclear();"></asp:Button>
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
                        <td>
                            <dx:ASPxButton ID="buttonToggleCustomWindow" runat="server" Text="Show Customization Window"
                                AutoPostBack="false" TabIndex="17" ClientInstanceName="btnToggleCustomWindow">
                                <ClientSideEvents Click="function(s, e) {OnBtnToggleCustomWindowClick(s,e);}" />
                            </dx:ASPxButton>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 1725px">
                            <table align="left">
                                <tr>
                                    <td align="left">
                                        <asp:UpdatePanel ID="upnlGridMast" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
                                            <ContentTemplate>
                                                <asp:Panel ID="PnlMaster" runat="server" Width="1725px" Wrap="true" ScrollBars="Horizontal">

                                                    <dxwgv:ASPxGridView ID="Grd_DCPurchase" KeyFieldName="DcPurchaseID" runat="server"
                                                        Width="1725px" ClientInstanceName="Grd_DCPurchase">
                                                        <Settings ShowFilterBar="Visible" ShowFilterRow="True" ShowFilterRowMenu="True" ShowFooter="True" HorizontalScrollBarMode="Visible"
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
                                                            <Header BackColor="#3c7eae" Font-Bold="True" ForeColor="White">
                                                            </Header>
                                                            <AlternatingRow BackColor="#B1D6FA">
                                                            </AlternatingRow>
                                                            <Cell Wrap="True">
                                                            </Cell>
                                                            <Footer BackColor="#3c7eae" Font-Bold="true" ForeColor="White" HorizontalAlign="Right">
                                                            </Footer>
                                                        </Styles>
                                                    </dxwgv:ASPxGridView>
                                                </asp:Panel>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>

                    <tr>
                        <td style="width: 2445px">
                            <table align="left">
                                <tr>
                                    <td align="left">
                                        <asp:UpdatePanel ID="upnlGridDet" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">

                                            <ContentTemplate>
                                                <asp:Panel ID="pnlDetailed" runat="server" Width="2445px" Wrap="true" ScrollBars="Horizontal">
                                                    <dxwgv:ASPxGridView ID="Grd_DCPurchaseDet" KeyFieldName="DcPurchaseID" runat="server"
                                                        Width="2445px" ClientInstanceName="Grd_DCPurchaseDet">
                                                        <Settings ShowFilterBar="Visible" ShowFilterRow="True" ShowFilterRowMenu="True" ShowFooter="True" HorizontalScrollBarMode="Visible"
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
                                                            <Header BackColor="#3c7eae" Font-Bold="True" ForeColor="White">
                                                            </Header>
                                                            <AlternatingRow BackColor="#B1D6FA">
                                                            </AlternatingRow>
                                                            <Cell Wrap="True">
                                                            </Cell>
                                                            <Footer BackColor="#3c7eae" Font-Bold="true" ForeColor="White" HorizontalAlign="Right">
                                                            </Footer>
                                                        </Styles>
                                                    </dxwgv:ASPxGridView>
                                                </asp:Panel>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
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
                            &nbsp;
                        </ProgressTemplate>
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
                            <dx:ASPxGridViewExporter ID="gvExport_DCPurchase" TopMargin="19" LeftMargin="19"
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
                        <td height="10"></td>
                    </tr>
                    <tr align="center">
                        <td class="lbl">&nbsp;
                            <asp:Label ID="lblEType" runat="server" Width="751px" Text="Export" Height="16px"></asp:Label>
                        </td>
                        <td>
                            <asp:DropDownList ID="cboExport" runat="server" Width="125" CssClass="txtbox" TabIndex="18">
                                <asp:ListItem Text="Pdf" Value="1"></asp:ListItem>
                                <asp:ListItem Text="Xls" Value="2"></asp:ListItem>
                            </asp:DropDownList>
                            &nbsp;
                            <asp:Button ID="btn_Export" TabIndex="19" runat="server" CssClass="btn" Text="Export"></asp:Button>
                        </td>
                    </tr>
                    <tr>
                        <td height="15"></td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</asp:Content>


