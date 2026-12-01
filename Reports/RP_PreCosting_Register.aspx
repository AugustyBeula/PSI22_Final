<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="RP_PreCosting_Register.aspx.vb" Inherits="Reports_RP_PreCosting_Register"
    Title="Pre Costing Register Report" %>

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

    <script language='javascript' src="../js/Rp_PreCosting.js" type="text/javascript"></script>

    <asp:ScriptManager runat="server">
        <Services>
        </Services>
    </asp:ScriptManager>
    <table border="0" cellpadding="0" cellspacing="0" width="900" align="center" class="bor_table">
        <tr>
            <td class="head">Pre Costing Report</td>
        </tr>
        <tr>
            <td height="20">
                <asp:HiddenField ID="hidFinStartDate" runat="server" />
                <asp:HiddenField ID="hidDefaultEndDate" runat="server" />
                <asp:HiddenField ID="hidFinEndDate" runat="server" />
                <asp:HiddenField ID="hidCurrDt" runat="server" />
                <asp:HiddenField ID="hidFromDte" runat="server" />
                <asp:HiddenField ID="hidToDte" runat="server" />
            </td>
        </tr>
        <!--Top-->
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="450" align="center">
                    <tr>
                        <td class="lbl" width="100">Date From</td>
                        <td width="130">
                            <table>
                                <tr>
                                    <td>
                                        <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" width="81px"
                                            maxlength="50" borderwidth="1px" type="text" readonly="readOnly" tabindex="1" />
                                    </td>
                                    <td width="20"></td>
                                    <td>
                                        <button id="btndtfrm" value="..." type="reset" causesvalidation="false" class="btn"
                                            tabindex="2">
                                            ...</button>
                                    </td>

                                </tr>

                            </table>
                        </td>
                        <td class="lbl" width="30">To</td>
                        <td width="190">
                            <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50" width="81px"
                                enabled="false" class="txtbox_date" type="text" readonly="readOnly" tabindex="3">&nbsp;
                            <button class="btn" id="btnreqdt" type="reset" value="..." causesvalidation="false"
                                tabindex="4">
                                ...</button></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="20" align="center">
                <asp:Label ID="lblerrmsg" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="120" align="center">
                    <tr>
                        <td>
                            <asp:Button runat="server" ID="btnSearch" CssClass="btn" Text="Search" Width="55"
                                TabIndex="5" OnClientClick="return fnDatevalidate();"></asp:Button></td>
                        <td>
                            <asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear" Width="55" TabIndex="6"
                                OnClientClick="clearAll();"></asp:Button></td>
                    </tr>
                </table>
            </td>
        </tr>
        <!--End Top-->
        <!--Report-->
        <tr>
            <td height="15"></td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="900">
                    <tr>
                        <td>
                            <asp:Panel ID="pnlGrid" runat="server" Style="padding-left: 10px; padding-right: 10px;"
                                ScrollBars="Horizontal" Width="980">
                                <dxwgv:ASPxGridView ID="gv_PreCosting" AutoGenerateColumns="false" runat="server"
                                    KeyFieldName="PreCostingID" DataSourceID="SqlDS_PreCosting" Width="1580px">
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
                                        <dxwgv:GridViewDataDateColumn Caption="Date" FieldName="Date" Width="88Px" VisibleIndex="3"
                                            PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataDateColumn>
                                        <dxwgv:GridViewDataColumn Caption="Design No" FieldName="DesignNo" Width="140Px" VisibleIndex="4">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Caption="Part Number" FieldName="PartNumber" Width="190Px" VisibleIndex="5">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Caption="Item Name" FieldName="ItemName" Width="550Px" VisibleIndex="6">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Caption="UOM" FieldName="UOM" Width="50Px" VisibleIndex="7">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Caption="Qty" FieldName="Qty" Width="80Px" VisibleIndex="8">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Right">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Caption="Net Cost" FieldName="NettCost" Width="90Px" VisibleIndex="9">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Right">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Caption="List Price" FieldName="ListPrice" Width="90Px" VisibleIndex="10">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Right">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Caption="Margin" FieldName="MarginPrecent" Width="90Px" VisibleIndex="11">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Right">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Caption="Margin %" FieldName="MarginValue" Width="90Px" VisibleIndex="12">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Right">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                    </Columns>
                                    <Settings ShowFilterRow="true" ShowGroupPanel="true" ShowFilterRowMenu="true" ShowFooter="true"
                                        ShowFilterBar="Visible" ShowHeaderFilterButton="true" />
                                    <SettingsBehavior ColumnResizeMode="Control" />
                                    <SettingsDetail ShowDetailRow="True" AllowOnlyOneMasterRowExpanded="True" ExportMode="All" />
                                    <Templates>
                                        <DetailRow>
                                            <dxtc:ASPxPageControl ID="pclJobCardDet" runat="server">
                                                <TabPages>
                                                    <dxtc:TabPage Text="Costing Details">
                                                        <ContentCollection>
                                                            <dxw:ContentControl runat="server">
                                                                <dxwgv:ASPxGridView ID="gv_PreCostingCost" AutoGenerateColumns="false" runat="server"
                                                                    Width="720px" OnBeforePerformDataSelect="sb_PreCostingCost" DataSourceID="SqlDS_Cost">
                                                                    <Columns>
                                                                        <dxwgv:GridViewDataColumn Caption="Raw Material Cost" FieldName="TotalRawMaterialCost" Width="70Px"
                                                                            VisibleIndex="1">
                                                                            <HeaderStyle HorizontalAlign="Center" />
                                                                            <CellStyle HorizontalAlign="Right">
                                                                            </CellStyle>
                                                                        </dxwgv:GridViewDataColumn>
                                                                        <dxwgv:GridViewDataColumn Caption="Process Loss" FieldName="ProcessLossAmount" Width="60Px"
                                                                            VisibleIndex="2">
                                                                            <HeaderStyle HorizontalAlign="Center" />
                                                                            <CellStyle HorizontalAlign="Right">
                                                                            </CellStyle>
                                                                        </dxwgv:GridViewDataColumn>
                                                                        <dxwgv:GridViewDataColumn Caption="Direct Expenses" FieldName="TotalDirectExpenses" Width="60Px"
                                                                            VisibleIndex="3">
                                                                            <HeaderStyle HorizontalAlign="Center" />
                                                                            <CellStyle HorizontalAlign="Right">
                                                                            </CellStyle>
                                                                        </dxwgv:GridViewDataColumn>
                                                                        <dxwgv:GridViewDataColumn Caption="Consumable Cost" FieldName="ConsumableCost" Width="70Px"
                                                                            VisibleIndex="4">
                                                                            <HeaderStyle HorizontalAlign="Center" />
                                                                            <CellStyle HorizontalAlign="Right">
                                                                            </CellStyle>
                                                                        </dxwgv:GridViewDataColumn>
                                                                        <dxwgv:GridViewDataColumn Caption="Other Expenses" FieldName="OtherExpenses" Width="60Px"
                                                                            VisibleIndex="5">
                                                                            <HeaderStyle HorizontalAlign="Center" />
                                                                            <CellStyle HorizontalAlign="Right">
                                                                            </CellStyle>
                                                                        </dxwgv:GridViewDataColumn>
                                                                        <dxwgv:GridViewDataColumn Caption="Packing Cost" FieldName="PackingCost" Width="60Px"
                                                                            VisibleIndex="6">
                                                                            <HeaderStyle HorizontalAlign="Center" />
                                                                            <CellStyle HorizontalAlign="Right">
                                                                            </CellStyle>
                                                                        </dxwgv:GridViewDataColumn>
                                                                        <dxwgv:GridViewDataColumn Caption="Indirect Expenses" FieldName="InDirectExpensesAmount" Width="70Px"
                                                                            VisibleIndex="7">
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
                                                    <dxtc:TabPage Text="Raw Material Details">
                                                        <ContentCollection>
                                                            <dxw:ContentControl runat="server">
                                                                <dxwgv:ASPxGridView ID="gv_PreCostingRawMaterial" AutoGenerateColumns="false" runat="server"
                                                                    Width="1020px" OnBeforePerformDataSelect="sb_PreCostingRawMtrl" DataSourceID="SqlDS_RawMtrl">
                                                                    <Columns>
                                                                        <dxwgv:GridViewDataColumn Caption="Part Number" FieldName="PartNumber" Width="170Px"
                                                                            VisibleIndex="1">
                                                                            <HeaderStyle HorizontalAlign="Center" />
                                                                            <CellStyle HorizontalAlign="Left">
                                                                            </CellStyle>
                                                                        </dxwgv:GridViewDataColumn>
                                                                        <dxwgv:GridViewDataColumn Caption="Item Name" FieldName="ItemName" Width="520Px"
                                                                            VisibleIndex="2">
                                                                            <HeaderStyle HorizontalAlign="Center" />
                                                                            <CellStyle HorizontalAlign="Left">
                                                                            </CellStyle>
                                                                        </dxwgv:GridViewDataColumn>
                                                                        <dxwgv:GridViewDataColumn Caption="UOM" FieldName="UOM" Width="60Px"
                                                                            VisibleIndex="3">
                                                                            <HeaderStyle HorizontalAlign="Center" />
                                                                            <CellStyle HorizontalAlign="Left">
                                                                            </CellStyle>
                                                                        </dxwgv:GridViewDataColumn>
                                                                        <dxwgv:GridViewDataColumn Caption="Qty" FieldName="Quantity" Width="90Px"
                                                                            VisibleIndex="4">
                                                                            <HeaderStyle HorizontalAlign="Center" />
                                                                            <CellStyle HorizontalAlign="RIGHT">
                                                                            </CellStyle>
                                                                        </dxwgv:GridViewDataColumn>
                                                                        <dxwgv:GridViewDataColumn Caption="Rate" FieldName="Rate" Width="90Px"
                                                                            VisibleIndex="5">
                                                                            <HeaderStyle HorizontalAlign="Center" />
                                                                            <CellStyle HorizontalAlign="Right">
                                                                            </CellStyle>
                                                                        </dxwgv:GridViewDataColumn>
                                                                        <dxwgv:GridViewDataColumn Caption="Amount" FieldName="Amount" Width="90Px"
                                                                            VisibleIndex="6">
                                                                            <HeaderStyle HorizontalAlign="Center" />
                                                                            <CellStyle HorizontalAlign="Right">
                                                                            </CellStyle>
                                                                        </dxwgv:GridViewDataColumn>
                                                                    </Columns>
                                                                </dxwgv:ASPxGridView>
                                                            </dxw:ContentControl>
                                                        </ContentCollection>
                                                    </dxtc:TabPage>
                                                </TabPages>
                                            </dxtc:ASPxPageControl>
                                        </DetailRow>
                                    </Templates>
                                </dxwgv:ASPxGridView>
                            </asp:Panel>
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
                            <dxwgv:ASPxGridViewExporter runat="server" ID="gvExp_PreCosting" GridViewID="gv_PreCosting">
                            </dxwgv:ASPxGridViewExporter>
                        </td>
                    </tr>
                    <tr>
                        <td width="100" height="38" class="lbl">
                            <asp:Label ID="lblEMode" runat="server" Text="Export Option"></asp:Label></td>
                        <td width="130">
                            <asp:DropDownList ID="cboEMode" runat="server" Width="120" CssClass="txtbox" TabIndex="8" Height="20">
                                <asp:ListItem Value="0">Master</asp:ListItem>
                                <asp:ListItem Value="1">Master &amp; Detail</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td width="100" class="lbl">
                            <asp:Label ID="lblEType" runat="server" Text="Export Type"></asp:Label></td>
                        <td width="90">
                            <asp:DropDownList ID="cboExport" runat="server" CssClass="txtbox" Width="80" TabIndex="9" Height="20">
                                <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                                <asp:ListItem Text="Csv" Value="1"></asp:ListItem>
                                <asp:ListItem Text="Pdf" Value="2"></asp:ListItem>
                                <asp:ListItem Text="Xls" Value="3"></asp:ListItem>
                                <asp:ListItem Text="Rtf" Value="4"></asp:ListItem>
                            </asp:DropDownList></td>
                        <td width="80">
                            <asp:Button ID="btn_export" runat="server" Text="Export" CssClass="btn" TabIndex="10" OnClientClick="return fnExport();" /></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="20">
                <asp:SqlDataSource ID="SqlDS_PreCosting" runat="server" SelectCommand="RP_10508_S_PreCosting"
                    SelectCommandType="StoredProcedure" ProviderName="System.Data.OleDb" ConnectionString="<%$ appSettings:ConnectionInfo %>"
                    CancelSelectOnNullParameter="false">
                    <SelectParameters>
                        <asp:Parameter Name="FromDate" DbType="DateTime" />
                        <asp:Parameter Name="ToDate" DbType="DateTime" />
                    </SelectParameters>
                </asp:SqlDataSource>
                <asp:SqlDataSource ID="SqlDS_Cost" runat="server" SelectCommand="RP_10509_S_PreCostingAmount"
                    SelectCommandType="StoredProcedure" ProviderName="System.Data.OleDb" ConnectionString="<%$ appSettings:ConnectionInfo %>"
                    CancelSelectOnNullParameter="false">
                    <SelectParameters>
                        <asp:Parameter Name="PreCostingId" DbType="Int64" />
                    </SelectParameters>
                </asp:SqlDataSource>
                <asp:SqlDataSource ID="SqlDS_RawMtrl" runat="server" SelectCommand="RP_10510_S_PreCostingRawMaterial"
                    SelectCommandType="StoredProcedure" ProviderName="System.Data.OleDb" ConnectionString="<%$ appSettings:ConnectionInfo %>"
                    CancelSelectOnNullParameter="false">
                    <SelectParameters>
                        <asp:Parameter Name="PreCostingId" DbType="Int64" />
                    </SelectParameters>
                </asp:SqlDataSource>
            </td>
        </tr>
        <!--End Bottom-->
    </table>
    <br />
</asp:Content>
