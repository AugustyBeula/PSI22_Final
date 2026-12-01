<%@ Page Language="VB" MasterPageFile="~/General/GN_General.master" AutoEventWireup="false" CodeFile="GN_ItemSearch.aspx.vb" Inherits="GN_ItemSearch" title="Untitled Page" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="Content" Runat="Server">
<script language ="javascript" src ="js/ItemSearch.js"></script>
<table>
<tr><td align ="center">
    <asp:Label ID="lblerrmsg" runat="server"></asp:Label>Search</td></tr> 
    <tr><td align ="center">
 <asp:Button id="btnItemSelect" Text="Select" runat ="server"  /></td></tr> 
<tr><td align ="center">

    <asp:GridView ID="GV_ItemList" runat="server" AutoGenerateColumns =false>
    <Columns>
        <asp:BoundField HeaderText="ItemCode" DataField="PartNumber"></asp:BoundField>
        <asp:BoundField HeaderText="Item" DataField="ItemDesc"></asp:BoundField>
        <asp:TemplateField HeaderText="Select">
            <ItemTemplate>
               <asp:CheckBox ID="chk_SelectItem" runat ="server" />
            </ItemTemplate>
        </asp:TemplateField>
    </Columns>

    </asp:GridView>
    </td></tr></table>
</asp:Content>

