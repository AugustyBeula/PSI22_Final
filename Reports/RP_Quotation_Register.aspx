<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="RP_Quotation_Register.aspx.vb" Inherits="Reports_RP_Quotation_Register"
    Title="Quotation Register Report" %>

<%@ Register Assembly="DevExpress.Web.v19.2" Namespace="DevExpress.Web"
    TagPrefix="dxe" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxtc" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxw" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />
    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>

    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>

    <script language='javascript' src="../js/Rp_Quotation.js" type="text/javascript"></script>

    <style type="text/css">
        .wraptext{
            width:50px;
                word-break:break-all;
        }
    </style>
    <asp:ScriptManager runat="server">
        <Services>
            <asp:ServiceReference Path="../WebService/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>

    <table border="0" cellpadding="0" cellspacing="0" width="900" align="center" class="bor_table">
        <tr>
            <td class="head">Quotation Report</td>
        </tr>
        <tr>
            <td height="20">
                <asp:HiddenField ID="hidFinStartDate" runat="server" />
                <asp:HiddenField ID="hidDefaultEndDate" runat="server" />
                <asp:HiddenField ID="hidFinEndDate" runat="server" />
                <asp:HiddenField ID="hidCurrDt" runat="server" />
                <asp:HiddenField ID="hidFromDte" runat="server" />
                <asp:HiddenField ID="hidToDte" runat="server" />
                <asp:HiddenField ID="hidcustomerid" runat="server"></asp:HiddenField>
                <asp:HiddenField ID="hidcustomer" runat="server"></asp:HiddenField>
            </td>
        </tr>
        <!--Top-->
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="450" align="center">
                    <tr>
                        <td class="lbl" width="100">Date From</td>
                        <td width="150">
                            <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" width="81px"
                                maxlength="50" borderwidth="1px" type="text" readonly="readOnly" tabindex="1" />&nbsp;
                            <button id="btndtfrm" value="..." type="reset" causesvalidation="false" class="btn"
                                tabindex="2">
                                ...</button>
                        </td>
                        <td class="lbl" width="30">To</td>
                        <td width="190">
                            <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50" width="81px"
                                enabled="false" class="txtbox_date" type="text" readonly="readOnly" tabindex="3">&nbsp;
                            <button class="btn" id="btnreqdt" type="reset" value="..." causesvalidation="false"
                                tabindex="4">
                                ...</button></td>
                    </tr>
                    <tr>
                        <td height="3" colspan="4"></td>
                    </tr>
                    <tr>
                        <td class="lbl">Customer</td>
                        <td colspan="3">
                            <usrctrl:SearchList ID="usrctrlCustomer" runat="server" MaxLength="50" UsrCtrlWidth="264"
                                ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnCustomerSelected();" ValidateJsFn="ValidateCustomer();" WebServiceName="SearchList"
                                WebFunctionName="GetCustNewData" UsrCtrlListWidth="450" TabIndex="5"></usrctrl:SearchList>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="15">
                <asp:Label ID="lblErrMsg" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="120" align="center">
                    <tr>
                        <td>
                            <asp:Button runat="server" ID="btnSearch" CssClass="btn" Text="Search" Width="55"
                                TabIndex="6" OnClientClick="return fnDatevalidate();"></asp:Button></td>
                        <td>
                            <asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear" Width="55" TabIndex="7" OnClick="btnClear_Click" OnClientClick="clearAll();"></asp:Button></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="20"></td>
        </tr>
        <!--End Top-->
        <!--Report-->
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="900">
                    <tr>
                        <td>
                            <dxwgv:ASPxGridView ID="gv_Quotation" AutoGenerateColumns="false" runat="server"
                                KeyFieldName="QuotationID" DataSourceID="SqlDS_Quotation" Width="2200px">
                                <Columns>
                                    <dxwgv:GridViewDataColumn Caption="S.No" Width="35Px" VisibleIndex="1">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="V.No" FieldName="VNo" Width="50Px" VisibleIndex="2">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataDateColumn Caption="Date" FieldName="Date" Width="100Px" VisibleIndex="3"
                                        PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy" Settings-AllowAutoFilter="False">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataDateColumn>
                                    <dxwgv:GridViewDataColumn Caption="Customer Name" FieldName="CustomerName" Width="300Px"
                                        VisibleIndex="4">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Reference" FieldName="Reference" Width="220Px"
                                        VisibleIndex="5">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left" CssClass="wraptext">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Cust Reference" FieldName="CustomerReference"
                                        Width="300Px" VisibleIndex="6">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Validity" FieldName="Validity" Width="100Px" VisibleIndex="7">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Remarks" FieldName="Remarks" Width="310Px" VisibleIndex="8">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Total Qty" FieldName="TotalQuantity"
                                        Width="100Px" VisibleIndex="9">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Right">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Total Amt" FieldName="TotalAmount"
                                        Width="150Px" VisibleIndex="10">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Right">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Total Tax Amt" FieldName="TotalTaxAmount"
                                        Width="150Px" VisibleIndex="11">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Right">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Total Other Amt" FieldName="TotalOtherAmount"
                                        Width="150Px" VisibleIndex="12">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Right">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Grand Total Amt" FieldName="GrandTotalAmount"
                                        Width="150Px" VisibleIndex="13">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Right">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                </Columns>
                                <Templates>
                                    <DetailRow>
                                        <dxtc:ASPxPageControl ID="pclJobCardDet" runat="server">
                                            <TabPages>
                                                <dxtc:TabPage Text="Item Details">
                                                    <ContentCollection>
                                                        <dxw:ContentControl runat="server">
                                                            <dxwgv:ASPxGridView ID="gv_QuotationItem" AutoGenerateColumns="false" runat="server"
                                                                DataSourceID="SqlDS_QuotationItem" OnBeforePerformDataSelect="sb_QuotationItem"
                                                                Width="750px" OnCustomColumnDisplayText="gv_Quotation_CustomColumnDisplayTextDetailedItem">
                                                                <Columns>
                                                                    <dxwgv:GridViewDataColumn Caption="Part Number" FieldName="PartNumber" Width="120Px"
                                                                        VisibleIndex="1">
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn Caption="Item Name" FieldName="ItemName" Width="500Px"
                                                                        VisibleIndex="2">
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn Caption="UOM" FieldName="UOM" Width="50Px" VisibleIndex="3">
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn Caption="Tax" FieldName="Tax" Width="50Px" VisibleIndex="3">
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn Caption="Rate" FieldName="Rate" Width="80Px" VisibleIndex="4">
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Right">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn Caption="Qty" FieldName="Quantity" Width="80Px" VisibleIndex="5">
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Right">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn Caption="Amount" FieldName="Amount" Width="150Px" VisibleIndex="6">

                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Right">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                </Columns>
                                                                <SettingsBehavior ColumnResizeMode="Control" />
                                                            </dxwgv:ASPxGridView>
                                                        </dxw:ContentControl>
                                                    </ContentCollection>
                                                </dxtc:TabPage>
                                                <dxtc:TabPage Text="Tax">
                                                    <ContentCollection>
                                                        <dxw:ContentControl runat="server">
                                                            <dxwgv:ASPxGridView ID="gv_QuotationTax" AutoGenerateColumns="false" runat="server"
                                                                DataSourceID="SqlDS_QuotationTax" OnBeforePerformDataSelect="sb_QuotationTax"
                                                                OnCustomColumnDisplayText="gv_Quotation_CustomColumnDisplayTextTax" Width="400px">
                                                                <Columns>
                                                                    <dxwgv:GridViewDataColumn Caption="TaxType" FieldName="TaxType" Width="50Px"
                                                                        VisibleIndex="1">
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn Caption="Ass.Value" FieldName="Ass.Value" Width="100Px" VisibleIndex="2">
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Right">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn Caption="Tax" FieldName="Tax" Width="50Px" VisibleIndex="2">
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Right">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn Caption="Amount" FieldName="Amount" Width="100Px" VisibleIndex="2">
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Right">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                </Columns>
                                                                <SettingsBehavior ColumnResizeMode="Control" />
                                                            </dxwgv:ASPxGridView>
                                                        </dxw:ContentControl>
                                                    </ContentCollection>
                                                </dxtc:TabPage>
                                                <dxtc:TabPage Text="Other Charges">
                                                    <ContentCollection>
                                                        <dxw:ContentControl runat="server">
                                                            <dxwgv:ASPxGridView ID="gv_QuotationOtherCharge" AutoGenerateColumns="false" runat="server"
                                                                DataSourceID="SqlDS_QuotationOC" OnBeforePerformDataSelect="sb_QuotationOtherCharge"
                                                                OnCustomColumnDisplayText="gv_Quotation_CustomColumnDisplayTextOther" Width="400px">
                                                                <Columns>
                                                                    <dxwgv:GridViewDataColumn Caption="Other Charge Name" FieldName="OtherCharges" Width="300Px"
                                                                        VisibleIndex="1">
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn Caption="Tax" FieldName="Tax" Width="50Px" VisibleIndex="3">
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn Caption="Amount" FieldName="OtherAmount" Width="150Px" VisibleIndex="2">
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Right">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn Caption="Tax Amount" FieldName="TaxAmount" Width="150Px" VisibleIndex="2">
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Right">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                </Columns>
                                                                <SettingsBehavior ColumnResizeMode="Control" />
                                                            </dxwgv:ASPxGridView>
                                                        </dxw:ContentControl>
                                                    </ContentCollection>
                                                </dxtc:TabPage>
                                            </TabPages>
                                        </dxtc:ASPxPageControl>
                                    </DetailRow>
                                </Templates>
                                <Settings ShowFilterRow="true" ShowGroupPanel="true" ShowFilterRowMenu="true" ShowFooter="true"
                                    ShowFilterBar="Visible" ShowHeaderFilterButton="true" />
                                <SettingsBehavior ColumnResizeMode="Control" />
                                <SettingsDetail ShowDetailRow="True" AllowOnlyOneMasterRowExpanded="True" ExportMode="All" />
                            </dxwgv:ASPxGridView>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <!--End Report-->
        <!--Bottom-->
        <tr>
            <td height="20"></td>
        </tr>
        <tr>
            <td>
                <table cellspacing="0" cellpadding="0" align="center" width="500">
                    <tr>
                        <td colspan="6">
                            <dxwgv:ASPxGridViewExporter ID="gvExp_Quotation" GridViewID="gv_Quotation" runat="server">
                            </dxwgv:ASPxGridViewExporter>
                        </td>
                    </tr>
                    <tr>
                        <td width="100" height="38" class="lbl">
                            <asp:Label ID="lblEMode" runat="server" Text="Export Option"></asp:Label></td>
                        <td width="130">
                            <asp:DropDownList ID="cboEMode" runat="server" Width="120" CssClass="txtbox" TabIndex="8"
                                Height="20">
                                <asp:ListItem Value="0">Master</asp:ListItem>
                                <asp:ListItem Value="1">Master &amp; Detail</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td width="100" class="lbl">
                            <asp:Label ID="lblEType" runat="server" Text="Export Type"></asp:Label></td>
                        <td width="90">
                            <asp:DropDownList ID="cboExport" runat="server" CssClass="txtbox" Width="85" TabIndex="9"
                                Height="20">
                                <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                                <asp:ListItem Text="Csv" Value="1"></asp:ListItem>
                                <asp:ListItem Text="Pdf" Value="2"></asp:ListItem>
                                <asp:ListItem Text="Xls" Value="3"></asp:ListItem>
                                <asp:ListItem Text="Rtf" Value="4"></asp:ListItem>
                            </asp:DropDownList></td>
                        <td width="80">
                            <asp:Button ID="btn_export" runat="server" Text="Export" CssClass="btn" TabIndex="10"
                                OnClientClick="return fnExport();" /></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="20">
                <asp:SqlDataSource ID="SqlDS_Quotation" runat="server" SelectCommand="RP_10499_S_Quotation"
                    SelectCommandType="StoredProcedure" ProviderName="System.Data.OleDb" ConnectionString="<%$ appSettings:ConnectionInfo %>"
                    CancelSelectOnNullParameter="false">
                    <SelectParameters>
                        <asp:Parameter Name="FromDate" DbType="DateTime" />
                        <asp:Parameter Name="ToDate" DbType="DateTime" />
                        <asp:Parameter Name="CustomerId" DbType="int64" />
                        <asp:SessionParameter Name="BranchId" DbType="int64" />
                    </SelectParameters>
                </asp:SqlDataSource>
                <asp:SqlDataSource ID="SqlDS_QuotationItem" runat="server" SelectCommand="RP_10500_S_QuotationItem"
                    SelectCommandType="StoredProcedure" ProviderName="System.Data.OleDb" ConnectionString="<%$ appSettings:ConnectionInfo %>"
                    CancelSelectOnNullParameter="false">
                    <SelectParameters>
                        <asp:Parameter Name="QuotationID" DbType="int64" />
                    </SelectParameters>
                </asp:SqlDataSource>
                <asp:SqlDataSource ID="SqlDS_QuotationOC" runat="server" SelectCommand="RP_10501_S_QuotationOtherCharge"
                    SelectCommandType="StoredProcedure" ProviderName="System.Data.OleDb" ConnectionString="<%$ appSettings:ConnectionInfo %>"
                    CancelSelectOnNullParameter="false">
                    <SelectParameters>
                        <asp:Parameter Name="QuotationID" DbType="int64" />
                    </SelectParameters>
                </asp:SqlDataSource>
                <asp:SqlDataSource ID="SqlDS_QuotationTax" runat="server" SelectCommand="RP_10502_S_QuotationTax"
                    SelectCommandType="StoredProcedure" ProviderName="System.Data.OleDb" ConnectionString="<%$ appSettings:ConnectionInfo %>"
                    CancelSelectOnNullParameter="false">
                    <SelectParameters>                        
                        <asp:Parameter Name="QuotationID" DbType="int64"   />                        
                    </SelectParameters>
                </asp:SqlDataSource>
            </td>
        </tr>
        <!--End Bottom-->
    </table>
    <br />
</asp:Content>
