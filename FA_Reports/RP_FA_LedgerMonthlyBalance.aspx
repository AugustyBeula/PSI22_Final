<%@ Page Language="VB" AutoEventWireup="false" MasterPageFile="~/General/Transaction.master" CodeFile="RP_FA_LedgerMonthlyBalance.aspx.vb" Inherits="FA_Reports_RP_FA_LedgerMonthlyBalance" Title="Ledger Monthly Balance" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />
    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
    </asp:ScriptManager>
    <table border="0" cellpadding="0" cellspacing="0" width="800" class="bor_table" align="center">
        <tr>
            <td class="head">Monthly Balance Report</td>
        </tr>
        <tr>
            <td height="20">
                <asp:HiddenField ID="hidFinStartDate" runat="server" />
                <asp:HiddenField ID="hidFinEndDate" runat="server" />
            </td>
        </tr>
        <tr>
            <td align="center">
                <asp:Label ID="lblerrmsg" runat="server" CssClass="error_msg"></asp:Label></td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="800">
                    <tr>
                        <td width="50"></td>
                        <td>
                            <CR:CrystalReportViewer ID="crvLedgerMonthlyBal" runat="server" AutoDataBind="true" HasGotoPageButton="False" HasSearchButton="False" ToolPanelView="None" HasToggleGroupTreeButton="False" HyperlinkTarget="_blank" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="20"></td>
        </tr>
    </table>
    <br />
</asp:Content>
