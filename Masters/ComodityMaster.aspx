<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false"
    CodeFile="ComodityMaster.aspx.vb" Inherits="Masters_ComodityMaster" Title="Commodity Master" %>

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
<script type="text/javascript">
function fnvalidateExport()
{
var cboExport=document.getElementById('IdeatecMaster_ContentPlaceHolder1_cboExport');
if (cboExport.value==-1)
{
alert("Export Type");
return false;
}
}

</script>

    <br />
    <table border="0" cellpadding="0" cellspacing="0" width="853" class="bor_table" align="center">
        <tr>
            <td class="head">
                HSN/SAC Master</td>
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
                            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn" /></td>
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
                    KeyFieldName="CommodityID" AutoGenerateColumns="False" SettingsPager-PageSize="10" >
                    <SettingsEditing Mode="EditForm" NewItemRowPosition="Bottom" PopupEditFormWidth="600"/>
                    <Columns>
                    <%--    <dxwgv:GridViewCommandColumn Caption="New &amp; Edit" VisibleIndex="0" Width="50">
                            <EditButton Visible="True">
                            </EditButton>
                            <HeaderCaptionTemplate>
                                <dxe:ASPxHyperLink ID="btnNew" runat="server" Text="New">
                                    <ClientSideEvents Click="function(s,e){gvwComodity.AddNewRow();}" />
                                </dxe:ASPxHyperLink>
                            </HeaderCaptionTemplate>
                        </dxwgv:GridViewCommandColumn>--%>
                         <dxwgv:GridViewCommandColumn Caption="New" VisibleIndex="0" Width="50">
                               <HeaderCaptionTemplate>
                                <dxe:ASPxHyperLink ID="btnNew" runat="server" Text="New">
                                    <ClientSideEvents Click="function(s,e){gvwComodity.AddNewRow();}" />
                                </dxe:ASPxHyperLink>
                            </HeaderCaptionTemplate>
                        </dxwgv:GridViewCommandColumn>
                        <dxwgv:GridViewDataComboBoxColumn Width="120" FieldName="TaxAreaID" Caption="Tax Area"
                            VisibleIndex="0">
                            <PropertiesComboBox DataSourceID="DSrcTaxArea" TextField="TaxArea" ValueField="TaxAreaID"
                                ValueType="System.Int32">
                            </PropertiesComboBox>
                        </dxwgv:GridViewDataComboBoxColumn>
                        <dxwgv:GridViewDatamemoColumn FieldName="CommodityName" Caption="HSN/SAC Name" VisibleIndex="1"
                            Width="250">
                            <EditFormSettings VisibleIndex="1" />
                            <HeaderStyle HorizontalAlign="Center" />
                            <CellStyle HorizontalAlign="Left">
                            </CellStyle>
                        </dxwgv:GridViewDatamemoColumn>
                        <dxwgv:GridViewDataColumn FieldName="Commoditycode" Caption="HSN/SAC Code" VisibleIndex="2"
                            Width="250">
                            <EditFormSettings VisibleIndex="2" />
                            <HeaderStyle HorizontalAlign="Center" />
                            <CellStyle HorizontalAlign="Left">
                            </CellStyle>
                        </dxwgv:GridViewDataColumn>
                         <dxwgv:GridViewDataComboBoxColumn Width="120" FieldName="UQCID" Caption="UQC" 
                            VisibleIndex="3">
                            <PropertiesComboBox DataSourceID="DSUQCS" TextField="UQCName" ValueField="UQCID"
                                ValueType="System.Int32" enableIncrementalFiltering="true" DropDownStyle="DropDown"  >
                            </PropertiesComboBox>
                        </dxwgv:GridViewDataComboBoxColumn>
                      <%--  <dxwgv:GridViewCommandColumn Caption="New & Delete" VisibleIndex="4" Width="100">
                            <DeleteButton Visible="True">
                            </DeleteButton>
                            <CancelButton Visible="True">
                            </CancelButton>
                            <UpdateButton Visible="True">
                            </UpdateButton>
                        </dxwgv:GridViewCommandColumn>--%>
                          <dxwgv:GridViewCommandColumn Caption="Edit" ShowEditButton="true"  VisibleIndex="3" Width="50">
                        </dxwgv:GridViewCommandColumn>
                        <dxwgv:GridViewCommandColumn Caption="Delete" ShowDeleteButton="true"  VisibleIndex="3" Width="50">
                        </dxwgv:GridViewCommandColumn>
                    </Columns>
                    
                    <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True"
                        ShowGroupPanel="True" ShowHeaderFilterButton="True" />
                  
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
                            <dxwgv:ASPxGridViewExporter ID="gveCommodityMaster" GridViewID="gvwComodity" MaxColumnWidth="500"
                                runat="server">
                            </dxwgv:ASPxGridViewExporter>
                        </td>
                        <td class="lbl">
                            <asp:Label ID="lblEType" runat="server" Text="Export Type"></asp:Label></td>
                        <td>
                            <asp:DropDownList ID="cboExport" runat="server" CssClass="txtbox">
                                <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                                <asp:ListItem Text="Csv" Value="1"></asp:ListItem>
                                <asp:ListItem Text="Pdf" Value="2"></asp:ListItem>
                                <asp:ListItem Text="Xls" Value="3"></asp:ListItem>
                                <asp:ListItem Text="Rtf" Value="4"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td>
                            <asp:Button runat="server" ID="btn_Export" CssClass="btn" Text="Export"  OnClientClick="return fnvalidateExport();"
                           >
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
    <asp:SqlDataSource ID="DSrcTaxArea" runat="server" ConnectionString="<%$ appSettings:ConnectionInfo %>"
        ProviderName="System.Data.OleDb" SelectCommand="SSP_TaxArea" SelectCommandType="StoredProcedure">
    </asp:SqlDataSource>
        <asp:SqlDataSource ID="DSUQCS" runat="server" ConnectionString="<%$ appSettings:ConnectionInfo %>"
        ProviderName="System.Data.OleDb" SelectCommand="SP_20363_S_UQCS" SelectCommandType="StoredProcedure">
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="DSrcComodityMaster" runat="server" ConnectionString="<%$ appSettings:ConnectionInfo %>"
        ProviderName="System.Data.OleDb" SelectCommand="SSP_ComodityMaster" SelectCommandType="StoredProcedure"
        DeleteCommand="SSP_DelComodityMaster" DeleteCommandType="StoredProcedure" UpdateCommand="SSP_UComodityMaster"
        UpdateCommandType="StoredProcedure" InsertCommand="SSP_IComodityMaster" InsertCommandType="StoredProcedure">
        <SelectParameters>
            <asp:Parameter Name="TaxAreaID" DbType="Int32" DefaultValue="-1" />
        </SelectParameters>
        <DeleteParameters>
            <asp:Parameter Name="CommodityID" Type="Int32" />
        </DeleteParameters>
        <UpdateParameters>
            <asp:Parameter Name="TaxAreaID" Type="int32" DefaultValue="-1" />
            <asp:Parameter Name="CommodityName" Type="String" DefaultValue="*"/>
            <asp:Parameter Name="Commoditycode" Type="String" DefaultValue="*"/>
            <asp:Parameter Name="UQCID" Type="int32" DefaultValue="-1"/>
            <asp:Parameter Name="CommodityID" Type="int32" />            
        </UpdateParameters>
        <InsertParameters>
            <asp:Parameter Name="TaxAreaID" DbType="int32" DefaultValue="-1" />
            <asp:Parameter Name="CommodityName" Type="String" DefaultValue="*" />
            <asp:Parameter Name="Commoditycode" Type="String" DefaultValue="*"  />
            <asp:Parameter Name="UQCID" Type="int32" DefaultValue="-1"/>
        </InsertParameters>
    </asp:SqlDataSource>
    <br />
</asp:Content>
