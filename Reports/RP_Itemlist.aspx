<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_Itemlist.aspx.vb" Inherits="Reports_RP_Itemlist" Title="Item List" %>

<%@ Register TagPrefix="usrctrl" TagName="Header" Src="~/Usr_Ctrl/UsrCtrk_ItemSearchQuery_Stock_Property.ascx" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxtc" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxw" %>
<%--<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" >--%>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language="JavaScript" src="../js/RP_Itemlist.js?v1.3" type='text/javascript'></script>
    <script language="JavaScript" src="../js/UsrCtrl.js" type='text/javascript'></script>
    <script language="JavaScript" src="../js/UsrCtrlReport.js?v=1.5" type="text/javascript"></script>
    <br />
    <asp:ScriptManager ID="SM_OpeningStock" runat="server">
        <Services>
            <asp:ServiceReference Path="../WebService/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
        <ContentTemplate>
            <table border="0" cellpadding="0" cellspacing="0" width="800" align="center" class="bor_table">
                <tr>
                    <td height="15"></td>
                </tr>
                <tr>
                    <td class="head">Item List</td>
                </tr>
                <tr>
                    <td height="15"></td>
                </tr>
                <tr>
                    <td>
                        <table border="0" cellpadding="0" cellspacing="0" width="800">
                            <tr>
                                <td align="center" colspan="6">
                                    <usrctrl:Header ID="GRID" runat="server"></usrctrl:Header>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="6" height="15"></td>
                            </tr>
                            <tr>
                                <td align="center" colspan="6">
                                    <table cellspacing="0" cellpadding="0" width="130" border="0">
                                        <tbody>
                                            <tr>
                                                <td style="height: 18px">
                                                    <asp:Button ID="btnSearch" OnClick="btnSearch_Click" runat="server" CssClass="btn" Width="60" Text="Search"></asp:Button></td>
                                                <td style="height: 18px">
                                                    <asp:Button ID="btnClear" runat="server" CssClass="btn" Width="60" Text="Clear"></asp:Button></td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:UpdatePanel ID="UpdatePanel2" UpdateMode="Conditional" runat="server">
                                        <ContentTemplate>
                                            <dxwgv:ASPxGridView ID="gvwItems" runat="server" AutoGenerateColumns="False" KeyFieldName="ItemId" SettingsPager-PageSize="10" ClientInstanceName="gvwItems">
                                                <Columns>
                                                    <dxwgv:GridViewDataColumn FieldName="PropertyGroup" Caption="PropertyGroup" VisibleIndex="0" Width="110">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataHyperLinkColumn FieldName="ItemCode" Caption="ItemCode" VisibleIndex="1" Width="110">
                                                        <HeaderStyle HorizontalAlign="center" />
                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                        <DataItemTemplate>
                                                            <asp:HyperLink ID="aItemCode" runat="server" Text='<%#Eval("ItemCode")%>' Target="_blank">
                                                            </asp:HyperLink>
                                                        </DataItemTemplate>
                                                    </dxwgv:GridViewDataHyperLinkColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="Name" Caption="Name" VisibleIndex="2" Width="305">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left"></CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="UOM" Caption="UOM" VisibleIndex="3" Width="80">
                                                        <HeaderStyle HorizontalAlign="center" />
                                                        <CellStyle HorizontalAlign="Center"></CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="AL UOM" Caption="AL UOM" VisibleIndex="4" Width="80">
                                                        <HeaderStyle HorizontalAlign="center" />
                                                        <CellStyle HorizontalAlign="Center"></CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn FieldName="Status" Caption="STATUS" VisibleIndex="5" Width="90">
                                                        <HeaderStyle HorizontalAlign="center" />
                                                        <CellStyle HorizontalAlign="Center"></CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                </Columns>
                                                <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True" ShowGroupPanel="True" ShowHeaderFilterButton="True" />
                                                <SettingsBehavior ColumnResizeMode="Control" />
                                            </dxwgv:ASPxGridView>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <asp:Label runat="server" ID="lblErrMsg" CssClass="error_msg"></asp:Label></td>
                </tr>
                <tr>
                    <td height="15"></td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>



