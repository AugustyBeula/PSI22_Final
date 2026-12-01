<%@ Page Title="Purchase Register New" Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_PurchaseRegister_Devexp.aspx.vb" Inherits="Reports_PurchaseRegister_Devexp" %>



<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Header" Src="~/Usr_Ctrl/UsrCtrk_ItemSearchQuery_Stock_Property.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">


     <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>

    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>

<%--    <script language='javascript' src="../js/RP_PurchaseReceiptRegVoucherno.js" type="text/javascript" ></script>
    
    <script language='javascript' src="../js/RP_ReportSearch.js" type="text/javascript" ></script>--%>

    <script language="javascript" src="../js/RP_PurchaseRegister_Devexp.js?v=2.1" type="text/javascript"></script>
    

    <asp:HiddenField ID="hidCurrDt" runat="server" />
    <br />
    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    

    <!--Header-->


     <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
        <ContentTemplate>
            <table class="bor_table" cellspacing="0" cellpadding="0" align="center" border="0"  width="1200px">
                <tbody>
                    <tr>
                        <td class="head">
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
                                            Purchase Register New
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
                            <asp:HiddenField ID="hidSupplier" runat="server" />
                            <asp:HiddenField ID="hidSupplierID" runat="server" />
                            <asp:HiddenField ID="HidFinYear" runat="server" />   
                            <asp:HiddenField ID="hidCurDate" runat="server" />
                            <asp:HiddenField ID="hidScreenwidth" runat="server" />
                            <asp:HiddenField ID="hidCustCheck" runat="server" />
                            <asp:HiddenField ID="hidCustCheckChanged" runat="server" />
                            <asp:HiddenField ID="hidSuppRefNoID" runat="server" />
                            <asp:HiddenField ID="hiddetail" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td style="padding-left:550px">
                            <asp:Label ID="lblerrmsg" runat="server" CssClass="error_msg"></asp:Label>
                        </td>
                    </tr>
                    <tr align="left">
                        <td align="left" width="1500">
                            <asp:Panel ID="PnlDateFilter" runat="server">
                                <table cellspacing="0" cellpadding="0">
                                     <tr>
                                        <td class="lbl" style="padding-left:30px">
                                             Date From
                                        </td>
                                        <td>
                                            <input id="txtDateFrom" runat="server" width="81px" maxlength="50" readonly="readonly"
                                                borderwidth="1px" class="txtbox_date" type="text" style="width: 88px" />&nbsp
                                            <button style="width: 21px; height: 17px" id="btndtfrm" type="reset" causesvalidation="false"
                                                class="btn" TabIndex="2">
                                                ...</button>
                                        </td>
                                        <td class="lbl">
                                            Date To
                                        </td>
                                        <td>
                                            <input id="txtDateTo" runat="server" width="81px" maxlength="50" readonly="readonly"
                                                borderwidth="1px" class="txtbox_date" type="text" style="width: 88px" />&nbsp
                                            <button style="width: 21px; height: 17px" id="btnreqdt" type="reset" causesvalidation="false"
                                                class="btn" TabIndex="3" >
                                                ...</button>
                                        </td>
                                        <td class="lbl">
                                            V.No From
                                        </td>
                                        <td style="width: 166px">
                                            <asp:UpdatePanel ID="Upl_lbl_PrefixFrom" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <table>
                                                        <tr>
                                                            <td>
                                                                <asp:TextBox Width="80" runat="server" ID="txtVoucherFrom" TabIndex="4" CssClass="txtbox"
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
                                        <td style="width: 137px" align="left">
                                            <asp:UpdatePanel ID="Upl_lbl_PrefixTo" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <table>
                                                        <tr>
                                                            <td>
                                                                <asp:TextBox runat="server" Width="80" ID="txtVoucherTo" TabIndex="5" CssClass="txtbox"
                                                                    MaxLength="50" onkeypress="return PrecessKeyNumeric(this,event)"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                       </td>
                                         <td class="lbl" style="padding-left:20px">
                                            Supplier Reference No
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtSuppRefNo" runat="server" CssClass="txtbox" onkeypress="return alpha(event)" TabIndex="6"></asp:TextBox>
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
                                        <td class="lbl">
                                            Supplier
                                        </td>
                                        <td style="width: 103px">
                                            <usrctrl:SearchList ID="usrctrlSupplier" runat="server" DelayTime="250" ItemSelectedJsFn="fnSupplierSelected();"
                                                ListHeight="170" TabIndex="7" UsrCtrlMaxLength="100" UsrCtrlWidth="200" ValidateJsFn="fnSupplierValidate();"
                                                WebFunctionName="GetSuppData" WebServiceName="SearchList" />
                                        </td>
                                        <td class="lbl">
                                        V.Type
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="cboVType" runat="server" CssClass="txtbox" onchange="fnsplock();"
                                            TabIndex="8" Width="131">
                                            <asp:ListItem Text="All" Value="0"></asp:ListItem>
                                            <asp:ListItem Text="Purchase Bill" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="Purchase Receipt" Value="2"></asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                         <td class="lbl" style="height: 19px;Padding-left:20px">
                                             Stock Point
                                        </td>
                                        <td style="height: 19px; width: 166px;">
                                            <asp:DropDownList ID="cboStockPoint" runat="server" TabIndex="9" CssClass="txtbox">
                                            </asp:DropDownList>
                                        </td>
                                        
                                        <td class="lbl">Against
                                        </td>
                                        <td align="left">
                                            <asp:DropDownList ID="cboAgainst" TabIndex="10" runat="server" CssClass="txtbox"
                                                Width="115">
                                                <asp:ListItem Value="-1">All</asp:ListItem>
                                                <asp:ListItem Value="1">Direct</asp:ListItem>
                                                <asp:ListItem Value="2">Purchase Order</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                       
                                         
                                    <td class="lbl" style="padding-left:95px">
                                        <asp:Label ID="PurVoucherType" runat="server" Text="Pur Type"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="cboE1voucher" CssClass="txtbox" Width="117" runat="server"
                                            TabIndex="11">
                                            <asp:ListItem Text="Default" Value="1"></asp:ListItem>
                                            <%--<asp:ListItem Text="E1 Purchase" Value="2"></asp:ListItem>--%>
                                        </asp:DropDownList>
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
                                    
                                        <td class="lbl">
                                        Type
                                    </td>
                                    <td style="height: 19px">
                                        <asp:DropDownList ID="cboType" runat="server" CssClass="txtbox" TabIndex="12" Width="105">
                                            <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                                            <asp:ListItem Text="Cash" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="Credit" Value="2"></asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                     <td class="lbl"> 
                                            Order By
                                        </td>
                                        <td>
                                            <asp:DropDownList ID="cboOrder" runat="server" CssClass="txtbox" TabIndex="13">
                                                <asp:ListItem Value="1" Text="V.No"></asp:ListItem>
                                                <asp:ListItem Value="2" Text="V.Date"></asp:ListItem>
                                                <asp:ListItem Value="3" Text="Supplier"></asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                        <td class="lbl"> 
                                            Sort By
                                        </td>
                                        <td>
                                            <asp:DropDownList ID="cboAss" runat="server" CssClass="txtbox" TabIndex="14">
                                                <asp:ListItem Value="1" Text="Desc"></asp:ListItem>
                                                <asp:ListItem Value="2" Text="Asc"></asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                   <td colspan="2" style="padding-left: 3em">
                                        
                                    <asp:CheckBox ID="Chkdetailed" runat="server" AutoPostBack="true" CssClass="lbl_chk"
                                         TabIndex="15" Width="102px" Text=" Detailed" OnClick="fnchkchange();" />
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
                                    <tr >
                                        <td align="right" style="width: 300px">
                                            <asp:Button ID="btnSearch" runat="server" CssClass="btn" TabIndex="16" Text="Search"
                                                Width="50px" />
                                        </td>
                                        <td align="left" style="padding-left:10px" width="500">
                                            <asp:Button ID="btnClear" runat="server" CssClass="btn" TabIndex="17" Text="Clear"
                                                OnClientClick="return fnctrlclear();" Width="50px" />
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </td>
                    </tr>
                    <tr>
                        <td align="left" style="padding-left:30px">
                            <dx:ASPxButton ID="buttonToggleCustomWindow" runat="server" Text="Show Customization Window"
                                AutoPostBack="false" TabIndex="18" ClientInstanceName="btnToggleCustomWindow">
                                <ClientSideEvents Click="function(s, e) {OnBtnToggleCustomWindowClick(s,e);}" />
                            </dx:ASPxButton>
                        </td>
                    </tr>

                    <!--/Header-->
                    <!--Master Report-->

                    <tr>
                        <td style="width: 4000px">
                            <table align="left">
                                <tr>
                                    <td align="left">
                                        <asp:UpdatePanel ID="UpnlgrdMaster" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:Panel ID="PnlMaster" runat="server" Wrap="False" Width="4000px">
                                                    <dx:ASPxGridView ID="gv_PurRegisterMaster" runat="server" KeyFieldName="PurchaseReceiptID"
                                                        ClientInstanceName="gv_PurRegisterMaster" AutoGenerateColumns="false" width="2500px">
                                                        <ClientSideEvents CustomizationWindowCloseUp="OnCustomizationWindowCloseUp" />
                                                        <SettingsCustomizationWindow Enabled="True" />
                                                        <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True"
                                                            ShowGroupPanel="True" ShowHeaderFilterButton="True" HorizontalScrollBarMode="Visible" />
                                                        <Columns>
                                                            <dx:GridViewDataColumn Caption="S.No" VisibleIndex="1" Width="70px" Settings-AllowSort="False">
                                                                <Settings AllowSort="False"  AllowAutoFilter="False" AllowGroup="False" AllowFilterBySearchPanel="False" ShowInFilterControl="False" AllowHeaderFilter="False" />
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataColumn Caption="V.Type" FieldName="VType" VisibleIndex="1" Width="130px" Settings-AllowSort="False">
                                                                <Settings AllowSort="False" />
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataColumn Caption="V.No" FieldName="No" Width="100px" VisibleIndex="2">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                                <DataItemTemplate>
                                                                    <a href='<%#Eval("URL")%><%# Eval("ID")%> &amp;FA_VFlag=1'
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
                                                            <dx:GridViewDataColumn Caption="Supplier" FieldName="Supplier" VisibleIndex="4"
                                                                Width="250px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataColumn Caption="SuppRefNo" FieldName="SuppRefNo" VisibleIndex="5"
                                                                Width="100px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataDateColumn Caption="SuppRefDate" FieldName="SuppRefDate" Width="130px" VisibleIndex="6" >
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                                <Settings AllowAutoFilter="False" />
                                                                <PropertiesDateEdit DisplayFormatString="dd-MMM-yyyy" EditFormat="Date"  EditFormatString="dd-MMM-yyyy"></PropertiesDateEdit>
                                                            </dx:GridViewDataDateColumn>
                                                             <dx:GridViewDataColumn Caption="Against" FieldName="Against" Width="120px"
                                                                VisibleIndex="7">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                             <dx:GridViewDataColumn Caption="Stock Point" FieldName="StkPtName" Width="120px"
                                                                VisibleIndex="8">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataColumn Caption="Type" FieldName="Type" Width="120px"
                                                                VisibleIndex="8">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataColumn Caption="Reference" FieldName="Reference" Width="300px"
                                                                VisibleIndex="9">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataColumn Caption="Tot Qty" FieldName="TotalQuantity" VisibleIndex="10"
                                                                Width="130px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Right">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataColumn Caption="Tot Amt" FieldName="TotalAmount" VisibleIndex="11"
                                                                Width="130px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Right">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataColumn Caption="Tot Tax Amt" FieldName="TotalTaxAmount" VisibleIndex="12"
                                                                Width="120px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Right">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataColumn Caption="Tot Other Amt" FieldName="TotalOtherAmount" VisibleIndex="13"
                                                                Width="130px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Right">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataColumn Caption="Grand Tot Amt" FieldName="GrandTotalAmount" VisibleIndex="14"
                                                                Width="150px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Right">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataColumn Caption="Remarks" FieldName="Remarks" VisibleIndex="15"
                                                                Width="290px">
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
                                                            <dx:ASPxSummaryItem DisplayFormat="Grand Total : " FieldName="Reference" ShowInColumn="Reference"
                                                                ShowInGroupFooterColumn="true" SummaryType="Count" />
                                                            <dx:ASPxSummaryItem DisplayFormat="{0}" FieldName="TotalQuantity" ShowInColumn="Tot Qty"
                                                                ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                            <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="TotalAmount" ShowInColumn="Tot Amt"
                                                                ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                            <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="TotalTaxAmount" ShowInColumn="Tot Tax Amt"
                                                                ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                            <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="TotalOtherAmount" ShowInColumn="Tot Other Amt"
                                                                ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                            <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="GrandTotalAmount" ShowInColumn="Grand Tot Amt"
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

                    <!--/Master Report-->
 <!--Detailed Report-->
                        <tr>
                        <td style="width: 1500px">
                            <table align="left" >
                                <tr>
                                    <td align="left">
                                        <asp:UpdatePanel ID="UpnlgrdDetailed" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:Panel ID="PnlgrdDetailed" runat="server" Width="1500px" Wrap="true">
                                                    <dx:ASPxGridView ID="gv_PurRegisterDetailed" runat="server" KeyFieldName="PurchaseReceiptID"
                                                        ClientInstanceName="gv_PurRegisterDetailed" AutoGenerateColumns="false" Width="4060px">
                                                        <ClientSideEvents CustomizationWindowCloseUp="OnCustomizationWindowCloseUp" />
                                                        <SettingsCustomizationWindow Enabled="True" />
                                                        <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True"
                                                            ShowGroupPanel="True" ShowHeaderFilterButton="True" HorizontalScrollBarMode="Visible" />
                                                        <SettingsPager AllButton-Visible="true" PrevPageButton-Visible="true" PageSize="10"
                                                            NextPageButton-Visible="true">
                                                        </SettingsPager>
                                                        <Columns>
                                                            <dx:GridViewDataColumn Caption="S.No" VisibleIndex="1" Width="100px" Settings-AllowSort="False">
                                                                <Settings AllowSort="False"  AllowAutoFilter="False" AllowGroup="False" AllowFilterBySearchPanel="False" ShowInFilterControl="False" AllowHeaderFilter="False" />
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataColumn Caption="V.Type" FieldName="VType" VisibleIndex="1" Width="130px" Settings-AllowSort="False">
                                                                <Settings AllowSort="False" />
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataColumn Caption="V.No" FieldName="VNo" Width="100px" VisibleIndex="2">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                                <DataItemTemplate>
                                                                    <a href='<%#Eval("URL")%><%# Eval("ID")%> &amp;FA_VFlag=1'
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
                                                            <dx:GridViewDataColumn Caption="Supplier" FieldName="Supplier" VisibleIndex="4"
                                                                Width="250px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataColumn Caption="SuppRefNo" FieldName="SuppRefNo" VisibleIndex="5"
                                                                Width="100px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataDateColumn Caption="SuppRefDate" FieldName="SuppRefDate" Width="130px" VisibleIndex="6" >
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                                <Settings AllowAutoFilter="False" />
                                                                <PropertiesDateEdit DisplayFormatString="dd-MMM-yyyy" EditFormat="Date"  EditFormatString="dd-MMM-yyyy"></PropertiesDateEdit>
                                                            </dx:GridViewDataDateColumn>
                                                            <dx:GridViewDataColumn Caption="Against" FieldName="Against" Width="100px"
                                                                VisibleIndex="7">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                             <dx:GridViewDataColumn Caption="Stock Point" FieldName="StkPtName" Width="120px"
                                                                VisibleIndex="8">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataColumn Caption="Type" FieldName="Type" Width="120px"
                                                                VisibleIndex="8">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataColumn Caption="Reference" FieldName="Reference" Width="300px"
                                                                VisibleIndex="9">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataColumn Caption="PO.No / Ref" FieldName="PONo" Width="120px"
                                                                VisibleIndex="10">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                               <DataItemTemplate>
                                                                    <a href='../Purchase/TN_Purchase_Order.aspx?id=<%# Eval("PurchaseOrderID")%> &amp;FA_VFlag=1'
                                                                        target="_blank">
                                                                        <%#Eval("PONo")%>
                                                                    </a>
                                                                </DataItemTemplate>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataColumn Caption="DCP NO" FieldName="DCPNo" Width="120px"
                                                                VisibleIndex="10">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                                <DataItemTemplate>
                                                                    <a href='../Purchase/TN_DC_Purchase.aspx?id=<%# Eval("DCPurchaseID")%> &amp;FA_VFlag=1'
                                                                        target="_blank">
                                                                        <%#Eval("DCPNO")%>
                                                                    </a>
                                                                </DataItemTemplate>
                                                            </dx:GridViewDataColumn>
                                                            <%--<dx:GridViewDataColumn Caption="PO Ref" FieldName="PoRef" Width="120px"
                                                                VisibleIndex="10">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>--%>
                                                            <dx:GridViewDataColumn Caption="Part No" FieldName="PartNo" VisibleIndex="11"
                                                                Width="100px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataColumn Caption="Item" FieldName="ItemName" VisibleIndex="12"
                                                                Width="100px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Left">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataColumn Caption="UOM" FieldName="UOM" VisibleIndex="13"
                                                                Width="100px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Center">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataColumn Caption="Tax" FieldName="Tax" VisibleIndex="14"
                                                                Width="100px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Right">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataColumn Caption="HSN/SAC" FieldName="HSN" VisibleIndex="15"
                                                                Width="100px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Right">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                             <dx:GridViewDataColumn Caption="Dis %" FieldName="DiscountPercent" VisibleIndex="16"
                                                                Width="100px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Right">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataColumn Caption="Dis Amt" FieldName="DiscountAmount" VisibleIndex="17"
                                                                Width="100px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Right">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataColumn Caption="Qty" FieldName="Quantity" VisibleIndex="18"
                                                                Width="100px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Right">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataColumn Caption="Rate" FieldName="Rate" VisibleIndex="19"
                                                                Width="100px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Right">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                           
                                                            <dx:GridViewDataColumn Caption="Item Amount" FieldName="Amount" VisibleIndex="20"
                                                                Width="120px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Right">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataColumn Caption="Tax Amount" FieldName="TaxAmount" VisibleIndex="21"
                                                                Width="100px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Right">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataColumn Caption="Other Amount" FieldName="OtherAmount" VisibleIndex="22"
                                                                Width="130px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Right">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataColumn Caption="Tot Qty" FieldName="TotalQuantity" VisibleIndex="23"
                                                                Width="130px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Right">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataColumn Caption="Tot Amt" FieldName="TotalAmount" VisibleIndex="24"
                                                                Width="130px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Right">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataColumn Caption="Tot Tax Amt" FieldName="TotalTaxAmount" VisibleIndex="25"
                                                                Width="120px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Right">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataColumn Caption="Tot Other Amt" FieldName="TotalOtherAmount" VisibleIndex="26"
                                                                Width="130px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Right">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataColumn Caption="Grand Tot Amt" FieldName="GrandTotalAmount" VisibleIndex="27"
                                                                Width="150px">
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                <CellStyle HorizontalAlign="Right">
                                                                </CellStyle>
                                                            </dx:GridViewDataColumn>
                                                            <dx:GridViewDataColumn Caption="Remarks" FieldName="Remarks" VisibleIndex="28"
                                                                Width="350px">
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
                                                             <dx:ASPxSummaryItem DisplayFormat="Grand Total :" FieldName="DiscountAmount" ShowInColumn="Dis Amt"
                                                                ShowInGroupFooterColumn="true" SummaryType="Count" />
                                                            <dx:ASPxSummaryItem DisplayFormat="{0}" FieldName="Quantity" ShowInColumn="Qty"
                                                                ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                            <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="Amount" ShowInColumn="Item Amount"
                                                                ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                            <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="TaxAmount" ShowInColumn="Tax Amount"
                                                                ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                            <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="OtherAmount" ShowInColumn="Other Amount"
                                                                ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                            <dx:ASPxSummaryItem DisplayFormat="{0}" FieldName="TotalQuantity" ShowInColumn="Tot Qty"
                                                                ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                            <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="TotalAmount" ShowInColumn="Tot Amt"
                                                                ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                            <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="TotalTaxAmount" ShowInColumn="Tot Tax Amt"
                                                                ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                            <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="TotalOtherAmount" ShowInColumn="Tot Other Amt"
                                                                ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                            <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="GrandTotalAmount" ShowInColumn="Grand Tot Amt"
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
                            <dx:ASPxGridViewExporter ID="gvExport_PurRegister" TopMargin="19" LeftMargin="19"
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
                            <asp:DropDownList ID="cboExport" runat="server" Width="125" CssClass="txtbox" TabIndex="19">
                                <asp:ListItem Text="Pdf" Value="1"></asp:ListItem>
                                <asp:ListItem Text="Xls" Value="2"></asp:ListItem>
                            </asp:DropDownList>
                            &nbsp;
                            <asp:Button ID="btn_Export" TabIndex="20" runat="server" CssClass="btn" Text="Export">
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

