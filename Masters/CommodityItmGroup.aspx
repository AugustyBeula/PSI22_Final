<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false"
    CodeFile="CommodityItmGroup.aspx.vb" Inherits="Masters_CommodityItmGroup" Title="Untitled Page" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxtc" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxw" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script type="text/javascript" language="javascript" src="../js/UsrCtrl.js"></script>

    <script type="text/javascript" language="javascript" src="../js/ComodityItemGroup.js?v=2"></script>

    <asp:HiddenField ID="hidTaxAreaID" runat="server" />
    <br />
    <table border="0" cellpadding="0" cellspacing="0" width="853" class="bor_table" align="center">
        <tr>
            <td class="head">
                Commodity Item Group Master</td>
        </tr>
        <tr>
            <td height="20">
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="280" align="center">
                    <tr>
                        <td class="lbl">
                            Tax Area</td>
                        <td>
                            <asp:DropDownList ID="ddlTaxArea" runat="server" CssClass="txtbox">
                            </asp:DropDownList></td>
                        <td>
                            <asp:Button ID="btnSearch" OnClientClick="return btnSearch_Click();" runat="server"
                                Text="Search" CssClass="btn" /></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="20">
            </td>
        </tr>
        <tr>
            <td>
                <asp:Label runat="server" ID="lblErrMsg" CssClass="error_msg"></asp:Label></td>
        </tr>
        <tr>
            <td height="10">
            </td>
        </tr>
        <tr>
            <td align="center">
                <dxwgv:ASPxGridView ID="gvwComodity" ClientInstanceName="gvwComodity" runat="server"
                    KeyFieldName="Property_DDLID" AutoGenerateColumns="False" SettingsPager-PageSize="10"
                    Width="700px" OnCellEditorInitialize="grid_CellEditorInitialize">
                    <SettingsEditing Mode="EditForm" NewItemRowPosition="Bottom" />
                    <Columns>
                        <dxwgv:GridViewCommandColumn Caption="Edit" ShowEditButton="true"  VisibleIndex="0" Width="20">
                            
                        </dxwgv:GridViewCommandColumn>
                        <dxwgv:GridViewDataColumn FieldName="CommodityDetailID" Caption="CommodityDetailID"
                            Visible="false" VisibleIndex="0" Width="250">
                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewDataColumn FieldName="Property_DDLID" Caption="Property_DDLID" Visible="false"
                            VisibleIndex="0" Width="250">
                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewDataColumn FieldName="ItemGroup" Caption="Item Group" VisibleIndex="0"
                            Width="250">
                            <EditFormSettings VisibleIndex="1" ColumnSpan="1" CaptionLocation="default" Caption="Item Group :" />
                            <EditCellStyle HorizontalAlign="Left">
                            </EditCellStyle>
                            <EditFormCaptionStyle HorizontalAlign="Justify" VerticalAlign="Middle">
                            </EditFormCaptionStyle>
                            <EditItemTemplate>
                                <asp:Label ID="lblItemGroupE" runat="server" Text='<%# Bind("ItemGroup") %>'></asp:Label>
                            </EditItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" />
                            <CellStyle HorizontalAlign="Left">
                            </CellStyle>
                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewDataComboBoxColumn Width="60" PropertiesComboBox-TextField="Commoditycode"
                            PropertiesComboBox-ValueField="CommodityID" FieldName="Commoditycode" Caption="ComodityCode"
                            VisibleIndex="1">
                            <PropertiesComboBox EnableSynchronization="False">
                                <ClientSideEvents EndCallback="OnEndCallback" />
                            </PropertiesComboBox>
                        </dxwgv:GridViewDataComboBoxColumn>
                        <dxwgv:GridViewCommandColumn Visible="false" ShowCancelButton="true"  ShowUpdateButton="true"  VisibleIndex="3" Width="1">
                        </dxwgv:GridViewCommandColumn>
                    </Columns>
                    <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True"
                        ShowGroupPanel="True" ShowHeaderFilterButton="True" />
                    <SettingsBehavior ColumnResizeMode="Control" />
                </dxwgv:ASPxGridView>
            </td>
        </tr>
        <tr>
            <td height="20">
            </td>
        </tr>
        <tr>
            <td align="center">
                <table cellspacing="0" cellpadding="0" border="0" align="center" width="280">
                    <tr>
                        <td>
                            <dxwgv:ASPxGridViewExporter ID="gveCommodityItemGroup" GridViewID="gvwComodity" MaxColumnWidth="500"
                                runat="server">
                            </dxwgv:ASPxGridViewExporter>
                        </td>
                    
                        <td class="lbl">
                            <asp:Label ID="lblEType" runat="server" Text="Export Type" ></asp:Label></td>
                        <td>
                            <asp:DropDownList ID="cboExport" runat="server" CssClass="txtbox" >
                                <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                                <asp:ListItem Text="Csv" Value="1"></asp:ListItem>
                                <asp:ListItem Text="Pdf" Value="2"></asp:ListItem>
                                <asp:ListItem Text="Xls" Value="3"></asp:ListItem>
                                <asp:ListItem Text="Rtf" Value="4"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td>
                            <asp:Button runat="server" ID="btn_Export" CssClass="btn" Text="Export" >
                            </asp:Button>
                        </td>
                    </tr>
        <tr>
            <td height="15">
            </td>
        </tr>
    </table>
    </td> </tr> </table>
    <asp:SqlDataSource ID="DSrcComCode" runat="server" ConnectionString="<%$ appSettings:ConnectionInfo %>"
        ProviderName="System.Data.OleDb" SelectCommand="SSP_Comoditycode" SelectCommandType="StoredProcedure">
        <SelectParameters>
            <asp:Parameter Name="TaxAreaID" DbType="int32" />
        </SelectParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="DSrcItemGroup" runat="server" ConnectionString="<%$ appSettings:ConnectionInfo %>"
        ProviderName="System.Data.OleDb" SelectCommand="SSP_ItemGroup" SelectCommandType="StoredProcedure">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="DSrcTaxArea" runat="server" ConnectionString="<%$ appSettings:ConnectionInfo %>"
        ProviderName="System.Data.OleDb" SelectCommand="SSP_TaxArea" SelectCommandType="StoredProcedure">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="DSrcComodityMaster" runat="server" ConnectionString="<%$ appSettings:ConnectionInfo %>"
        ProviderName="System.Data.OleDb" SelectCommand="CommodityItemGroup" SelectCommandType="StoredProcedure"
        UpdateCommand="SSP_IUCommodityItemGroup" UpdateCommandType="StoredProcedure">
        <SelectParameters>
            <asp:Parameter Name="TaxAreaID" DbType="Int32" DefaultValue="-1" />
        </SelectParameters>
        <UpdateParameters>
            <asp:Parameter Name="TaxAreaID" Type="int32" />
            <asp:Parameter Name="Commoditycode" Type="int32" />
            <asp:Parameter Name="CommodityDetailID" Type="int32" />
            <asp:Parameter Name="Property_DDLID" Type="int32" />
        </UpdateParameters>
    </asp:SqlDataSource>
    <br />
</asp:Content>
