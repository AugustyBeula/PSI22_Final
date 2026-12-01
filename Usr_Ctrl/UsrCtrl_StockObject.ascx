<%@ Control Language="VB" AutoEventWireup="false" CodeFile="UsrCtrl_StockObject.ascx.vb" Inherits="Usr_Ctrl_UsrCtrl_StockObject" %>
<table>
    <tr>
        <td style="width: 100px">
            Physical Stock</td>
        <td style="width: 100px">
            Reserved Stock</td>
        <td style="width: 100px">
            Available Stock</td>
    </tr>
    <tr>
        <td style="width: 100px">
            <asp:TextBox ID="txtPhysicalStock" CssClass=txtbox runat="server"></asp:TextBox></td>
        <td style="width: 100px">
            <asp:TextBox ID="txtReservedStock" CssClass=txtbox runat="server"></asp:TextBox></td>
        <td style="width: 100px">
            <asp:TextBox ID="txtAvailableStock" CssClass=txtbox runat="server"></asp:TextBox></td>
    </tr>
</table>
