<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="RP_Manufacture_ProductionEntry.aspx.vb" Inherits="Reports_RP_Manufacture_ProductionEntry"
    Title="Production Entry Report" %>

<%@ Register Assembly="DevExpress.Web.v19.2" Namespace="DevExpress.Web"
    TagPrefix="dxe" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Header" Src="~/Usr_Ctrl/UsrCtrk_ItemSearchQuery_Stock_Property.ascx" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />

    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>

    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>

    <script language="javascript" src="../js/Rp_ProdEntry.js" type="text/javascript"></script>

    <asp:ScriptManager runat="server">
        <services>
         <asp:ServiceReference Path="../WebService/SearchList.asmx" />
</services>
    </asp:ScriptManager>
    <table border="0" cellpadding="0" cellspacing="0" width="900" align="center" class="bor_table">
        <tr>
            <td class="head">
                Production Entry Report</td>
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
                <table border="0" cellpadding="0" cellspacing="0" width="900">
                    <tr>
                        <!--Left-->
                        <td width="450">
                            <table border="0" cellpadding="0" cellspacing="0" width="450">
                                <tr>
                                    <td class="lbl" width="90">
                                        Date From</td>
                                    <td width="150">
                                        <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" width="81px"
                                            maxlength="50" borderwidth="1px" type="text" readonly="readOnly" tabindex="1" />&nbsp;
                                        <button id="btndtfrm" value="..." type="reset" causesvalidation="false" class="btn"
                                            tabindex="2">
                                            ...</button>
                                    </td>
                                    <td class="lbl" width="30">
                                        To</td>
                                    <td width="200">
                                        <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50" width="81px"
                                            enabled="false" class="txtbox_date" type="text" readonly="readOnly" tabindex="3">&nbsp;
                                        <button class="btn" id="btnreqdt" type="reset" value="..." causesvalidation="false"
                                            tabindex="4">
                                            ...</button></td>
                                </tr>
                                <tr>
                                    <td height="5" colspan="4">
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <!--End Left-->
                        <!--Right-->
                        <td>
                            <table border="0" cellpadding="0" cellspacing="0" width="450">
                                <tr>
                                    <td height="30" colspan="2">
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <!--End Right-->
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="10">
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="900">
                    <tr>
                        <td width="23">
                        </td>
                        <td align="center" width="853" class="bor_table">
                            <usrctrl:Header ID="GRID" runat="server"></usrctrl:Header>
                        </td>
                        <td width="24">
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="15">
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="120" align="center">
                    <tr>
                        <td>
                            <asp:Button runat="server" ID="btnSearch" CssClass="btn" Text="Search" Width="55"
                                TabIndex="7" OnClientClick="return fnDatevalidate();"></asp:Button></td>
                        <td>
                            <asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear" Width="55" TabIndex="8"
                                OnClientClick="clearAll();"></asp:Button></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="20">
                <asp:Label ID="lblErrMsg" runat="server"></asp:Label>
            </td>
        </tr>
        <!--End Top-->
        <!--Report-->
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="900">
                    <tr>
                        <td>
                            <asp:Panel ID="pnlGrid" runat="server" Style="padding-left: 10px; padding-right: 10px;"
                                ScrollBars="Horizontal" Width="1000">
                                <dxwgv:ASPxGridView ID="gv_prodEntry" AutoGenerateColumns="false" runat="server"
                                    KeyFieldName="ProductionEntryID" Width="1000px" DataSourceID="SqlDS_ProdEntryMas">
                                    <Columns>
                                        <dxwgv:GridViewDataColumn Caption="S.No" Width="50Px" VisibleIndex="1">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Caption="V.No" FieldName="VNo" Width="50Px" VisibleIndex="2">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataDateColumn  Caption="Date" FieldName="Date" Width="100Px" VisibleIndex="3" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy" >
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataDateColumn>
                                        <dxwgv:GridViewDataColumn Caption="Department" FieldName="Dapartment" Width="200Px"
                                            VisibleIndex="4">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Caption="Shift" FieldName="Shift" Width="200Px" VisibleIndex="5">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Caption="Resource" FieldName="Resource" Width="200Px" VisibleIndex="6">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataColumn Caption="Operator" FieldName="Operator" Width="200Px" VisibleIndex="7">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                    </Columns>
                                    <Settings ShowFilterRow="true" ShowGroupPanel="true" ShowFilterRowMenu="true" ShowFooter="true"
                                        ShowFilterBar="Visible" ShowHeaderFilterButton="true" />
                                    <SettingsBehavior ColumnResizeMode="Control" />
                                    <SettingsDetail ShowDetailRow="True" AllowOnlyOneMasterRowExpanded="True" ExportMode="All" />
                                    <Templates>
                                        <DetailRow>
                                            <dxwgv:ASPxGridView ID="gv_prodEntryItem" AutoGenerateColumns="false" runat="server"
                                                Width="660px" DataSourceID="SqlDS_ProdEntryItem" OnBeforePerformDataSelect="sb_ProdEntryItem">
                                                <Columns>
                                                    <dxwgv:GridViewDataColumn Caption="Job No" FieldName="JobNo" Width="100Px" VisibleIndex="1">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn Caption="Part Number" FieldName="PartNumber" Width="100Px"
                                                        VisibleIndex="2">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn Caption="Item Name" FieldName="ItemName" Width="350Px" VisibleIndex="3">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn Caption="Stage" FieldName="Stage" Width="70Px" VisibleIndex="4">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn Caption="UOM" FieldName="UOM" Width="40Px" VisibleIndex="5">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn Caption="Qty" FieldName="Quantity" Width="60Px" VisibleIndex="6">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Right">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                </Columns>
                                                <SettingsBehavior ColumnResizeMode="Control" />
                                            </dxwgv:ASPxGridView>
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
            <td height="20">
            </td>
        </tr>
        <tr>
            <td>
                <table cellspacing="0" cellpadding="0" align="center" width="500">
                    <tr>
                        <td colspan="6">
                            <dxwgv:ASPxGridViewExporter ID="GvExp_ProdEntry" runat="server" GridViewID="gv_prodEntry">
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
                            <asp:DropDownList ID="cboExport" runat="server" CssClass="txtbox" Width="80" TabIndex="9"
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
                <asp:SqlDataSource ID="SqlDS_ProdEntryMas" runat="server" SelectCommand="RP_10487_S_ProductionEntry"
                    SelectCommandType="StoredProcedure" ProviderName="System.Data.OleDb" ConnectionString="<%$ appSettings:ConnectionInfo %>"
                    CancelSelectOnNullParameter="false">
                    <SelectParameters>
                        <asp:Parameter Name="DateFrom" DbType="datetime" />
                        <asp:Parameter Name="DateTo" DbType="datetime" />
                        <asp:Parameter Name="ItemName" DbType="String" />
                        <asp:Parameter Name="ItemCode" DbType="String" />
                        <asp:Parameter Name="PropertyGroup" DbType="String" />
                        <asp:Parameter Name="strWHProp" DbType="String" />
                        <asp:SessionParameter Name="BranchId" DbType ="int64" />
                    </SelectParameters>
                </asp:SqlDataSource>
            </td>
            <td>
                <asp:SqlDataSource ID="SqlDS_ProdEntryItem" runat="server" SelectCommand="RP_10492_S_ProductionEntryItem"
                    SelectCommandType="StoredProcedure" ProviderName="System.Data.OleDb" ConnectionString="<%$ appSettings:ConnectionInfo %>"
                    CancelSelectOnNullParameter="false">
                    <SelectParameters>
                        <asp:Parameter Name="ProductionEntryID" DbType="int64" />
                    </SelectParameters>
                </asp:SqlDataSource>
            </td>
        </tr>
        <!--End Bottom-->
    </table>
    <br />
</asp:Content>
