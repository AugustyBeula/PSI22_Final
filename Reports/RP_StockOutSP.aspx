<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="RP_StockOutSP.aspx.vb"
    Inherits="Reports_RP_StockOutSP" Title="Stock Out Stockpoint" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />
    <table border="0" cellpadding="0" cellspacing="0" width="75%" bgcolor="#ebf3fb" class="bor_table" align="center">
        <tr>
            <td bgcolor="#3c7eae" colspan="4" class="head" style="height: 20px">Stock Transfer Out</td>
        </tr>
        <tr>
            <td height="20" colspan="4"></td>
        </tr>

        <tr>
            <td height="25" colspan="4" align="center">
                <asp:Label ID="lblerrmsg" runat="server"></asp:Label></td>
        </tr>
        <!--Report-->
        <tr>
            <td colspan="4">
                <CR:CrystalReportViewer ID="crvStockOutBranch" runat="server" AutoDataBind="true" ToolPanelView="None" />
            </td>
        </tr>
        <!--End Report -->
        <tr>
            <td height="10" colspan="4"></td>
        </tr>
    </table>
    <br />
</asp:Content>


