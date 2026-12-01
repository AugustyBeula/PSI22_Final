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



    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">

        <Services>
            <asp:ServiceReference Path="~/webservice/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>


    <asp:UpdatePanel ID="UpdatePanelSecond" width="80%" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
        <ContentTemplate>

            <table border="0" cellpadding="0" cellspacing="0" width="80%" bgcolor="#EBF3FB" class="bor_table"
                align="center">
                <tr>
                      <td class="head" style="width: 80%">
                        <table cellspacing="0" cellpadding="0" border="0" style="width: 50%">
                            <tbody>
                                <tr>
                                    <td style="width: 60px">
                                        <asp:UpdatePanel ID="uplFilter" style="width: 60px" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:CheckBox ID="chkFilters" onclick="fnGetIfFilters()" runat="server" Text="Filter"
                                                    TabIndex="1"></asp:CheckBox>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                    <td bgcolor="#3C7EAE" style="width: 94%; padding-left: 450px" align="left">Purchase Bill Register New</td>
                                </tr>
                            </tbody>
                        </table>
                    </td>

                  
                </tr>
                <tr>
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
                </tr>

                <tr>
                    <td height="20"></td>
                </tr>
                <tr>
                    <td>
                        <asp:Panel ID="PnlDateFilter" runat="server">
                            <table border="0" cellpadding="0" cellspacing="0" align="left">
                                <tr>
                                    <td colspan="6">
                                        <asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td>
                                        <table border="0" cellpadding="0" cellspacing="0" align="left">
                                            <tr>
                                                <td width="12px"></td>
                                                <td width="200px" style="align: left" class="lbl">V.No From
                                    <asp:TextBox ID="txtVoucherFrom" runat="server" BorderWidth="1px" onkeypress="if (isNaN( String.fromCharCode(event.keyCode) )) return false;" CssClass="txtbox"
                                        MaxLength="50" Width="81px" TabIndex="1"></asp:TextBox>
                                                </td>
                                                <td width="58px"></td>
                                                <td class="lbl" width="50px">V.No To</td>
                                                <td>
                                                    <asp:TextBox ID="txtVoucherTo" runat="server" BorderWidth="1px" onkeypress="if (isNaN( String.fromCharCode(event.keyCode) )) return false;" CssClass="txtbox"
                                                        MaxLength="50" Width="81px" TabIndex="2"></asp:TextBox>
                                                </td>
                                                <td width="69px"></td>


                                                <td class="lbl" style="width=20px; padding-left: 100px">Date From
                                                </td>
                                                <td>
                                                    <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" width="81px"
                                                        maxlength="50" borderwidth="1px" type="text" readonly="readOnly" />&nbsp;
                                        <button id="btndtfrm" value="..." type="reset" causesvalidation="false" class="btn"
                                            tabindex="3">
                                            ...</button>
                                                    &nbsp;&nbsp;&nbsp;
                                                </td>
                                                <td class="lbl" style="width=200px">Date To</td>
                                                <td colspan="3">
                                                    <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50" width="81px"
                                                        enabled="false" class="txtbox_date" type="text" readonly="readOnly">&nbsp;
                                        <button class="btn" id="btnreqdt" type="reset" value="..." causesvalidation="false"
                                            tabindex="4">
                                            ...</button></td>
                                                <td class="lbl" width="107px">Supplier</td>
                                                <td>
                                                    <usrctrl:SearchList ID="usrctrlSupplier" runat="server" MaxLength="50" UsrCtrlWidth="280"
                                                        ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnSupplierSelected();" WebServiceName="SearchList"
                                                        WebFunctionName="GetSuppData" UsrCtrlListWidth="275" TabIndex="5"></usrctrl:SearchList>
                                                    <asp:HiddenField ID="hidSupplier" runat="server" />
                                                </td>
                                              
                                            </tr>
                                        </table>
                                    </td>

                                </tr>
                                <tr>
                                    <td colspan="6" height="15"></td>
                                </tr>

                                <tr>
                                    <td>
                                        <table border="0" cellpadding="0" cellspacing="0" align="left">
                                            <tr>


                                                <td width="50px"></td>


                                                 <td width="20px"></td>
                                                  <td class="lbl" width="50px">Order By</td>
                                                <td>
                                                    <asp:DropDownList ID="cboOrderBy" runat="server" TabIndex="6"   CssClass="txtbox">
                                                       
                                                        <asp:ListItem Value="1" Text="V.No"></asp:ListItem>
                                                        <asp:ListItem Value="2">V.Date</asp:ListItem>
                                                        <asp:ListItem Value="3">Supplier</asp:ListItem>
                                                       
                                                    </asp:DropDownList></td>
                                                <td>
                                                    <td class="lbl" width="50px">Sort By</td>
                                                     <td>
                                                    <asp:DropDownList ID="cboOrder" runat="server" TabIndex="7"  CssClass="txtbox">
                                                        <asp:ListItem value="-1">Desc</asp:ListItem>
                                                        <asp:ListItem Value="1" Text="Asc"></asp:ListItem>
                                                       
                                                       
                                                    </asp:DropDownList></td>
                                                <td>
                                           
                                            
                                                <td width="42px"></td>

                                                <td class="lbl" style="align: left">Supplier Reference No</td>
                                                <td style="width: 162px">
                                                    <asp:TextBox ID="txtsuprefno" Width="280" runat="server" CssClass="txtbox" onkeypress="return alpha(event)" TabIndex="8"></asp:TextBox>
                                                    <asp:HiddenField ID="HiddenField1" runat="server" />
                                                </td>
                                              
                                                <td width="170px"></td>
                                                <td></td>

                                                <td>
                                                    <asp:CheckBox ID="Chkdetailed" runat="server" AutoPostBack="true" CssClass="lbl_chk"
                                                        TabIndex="9" Width="200px" Text=" Detailed" OnClick="fnchkchange();" />
                                                </td>
                                                
                                            </tr>
                                           


                                        </table>
                                    </td>

                                    <tr>
                                        <td colspan="6" height="15"></td>
                                      
                                              
                                    </tr>

                                </tr>
                               
                                <tr>

                                    <td>
                                        <table border="0" cellpadding="0" cellspacing="0" align="left">
                                            <tr>
                                                <td width="50px"></td>
                                                <td align="left" colspan="2">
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
                                                <td colspan="2" height="10">&nbsp;</td>
                                            </tr>
                                            <tr>

                                                <td style="width: 202px"></td>
                                                <td style="width: 502px">
                                                    <asp:Button ID="btnSearch" runat="server" Style="margin-left: 350px" CssClass="btn" OnClientClick="return fnvnovalidate();" TabIndex="18" Text="Search" Width="50px" />
                                                    <asp:Button ID="btnClear" runat="server" CssClass="btn" OnClientClick="return fnctrlclear();" TabIndex="19" Text="Clear" Width="50px" />
                                                </td>


                                                <td colspan="1" align="right" style="width: 123px">&nbsp;</td>
                                                <td align="left" style="width: 114px">&nbsp;</td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>

                        </asp:Panel>
                    </td>
                </tr>
                <tr>
                    <td height="10"></td>
                </tr>
                <tr>

                    <td>

                        <dx:ASPxButton ID="buttonToggleCustomWindow" runat="server" Text="Show Customization Window"
                            AutoPostBack="false" TabIndex="20" ClientInstanceName="btnToggleCustomWindow">
                            <ClientSideEvents Click="function(s, e) {OnBtnToggleCustomWindowClick(s,e);}" />
                        </dx:ASPxButton>

                    </td>
                </tr>
                <tr>
                    <td height="15"></td>
                </tr>
                <tr>
                    <td style="width: 1500px">
                        <table align="left">
                            <tr>
                                <td align="left">
                                    <asp:UpdatePanel ID="UpnlgrdMaster" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:Panel ID="PnlMaster" runat="server" align="center" Width="2500px" ScrollBars="Horizontal">
                                                <dxwgv:ASPxGridView ID="gv_PurchaseBillRegisterMaster" ClientInstanceName="gv_PurchaseBillRegisterMaster" KeyFieldName="DCPurchaseBillID" runat="server" AutoGenerateColumns="false">
                                                    <ClientSideEvents CustomizationWindowCloseUp="OnCustomizationWindowCloseUp" />
                                                    <settingscustomizationwindow enabled="True" />
                                                    <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True" HorizontalScrollBarMode="Visible"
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
                                                        <Header BackColor="#3c7eae" Font-Bold="true"></Header>
                                                        <AlternatingRow BackColor="#B1D6FA"></AlternatingRow>

                                                        <Footer HorizontalAlign="right" ForeColor="White" BackColor="#3c7eae" Font-Bold="true"></Footer>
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
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td style="width: 2422px">
                        <table align="left">
                            <tr>
                                <td align="left">
                                    <asp:UpdatePanel ID="UpnlgrdDetail" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:Panel ID="pnlDetailed" runat="server" align="center" Width="2500px" ScrollBars="Horizontal">
                                                <dxwgv:ASPxGridView ID="gv_PurchaseBillRegister" ClientInstanceName="gv_PurchaseBillRegister" KeyFieldName="DCPurchaseBillID" runat="server" AutoGenerateColumns="false">

                                                    <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True" HorizontalScrollBarMode="Visible"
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
                                                        <Header Font-Bold="true" BackColor="#3c7eae"></Header>
                                                        <AlternatingRow BackColor="#B1D6FA"></AlternatingRow>

                                                        <Footer HorizontalAlign="right" ForeColor="White" BackColor="#3c7eae" Font-Bold="true"></Footer>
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
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <caption>
                    <br />
                </caption>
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
                            <dx:ASPxGridViewExporter ID="gvExport_PurchaseBill" TopMargin="19" LeftMargin="19"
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
                            <asp:DropDownList ID="cboExport" runat="server" Width="125" CssClass="txtbox" TabIndex="21">
                                <asp:ListItem Text="Pdf" Value="1"></asp:ListItem>
                                <asp:ListItem Text="Xls" Value="2"></asp:ListItem>
                            </asp:DropDownList>
                            &nbsp;
                            <asp:Button ID="btn_Export" TabIndex="22" runat="server" CssClass="btn" Text="Export"></asp:Button>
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

