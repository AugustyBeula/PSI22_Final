<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_FA_LedgerBalances.aspx.vb" Inherits="FA_Reports_RP_FA_LedgerBalances" title="Ledger Balances" %>
<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar-setup.js" type="text/javascript" ></script>
<script language='javascript' src="../js/calendar1.js" type="text/javascript" ></script>
<script language='javascript' src="../js/ideavalidation.js" type="text/javascript" ></script>
<script language='javascript' src="../js/RP_FA_BalanceSheet.js" type="text/javascript" ></script>
<br />
<asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat=server>
</asp:ScriptManager> 
<table border="0" cellpadding="0" cellspacing="0" width="853" class="bor_table" align="center">
<tr>
<td class="head">Ledger Balances</td>
</tr>
<tr>
<td height="20">
<asp:HiddenField ID="hidFinStartDate" runat="server" />
<asp:HiddenField ID="hidFinEndDate" runat="server" /></td>
</tr>
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="600" align="center">
<tr>
<td class="lbl">As on Date</td>
<td><input id="txtDateFrom" runat="server" Class="txtbox_date" enabled="false" MaxLength="50" BorderWidth="1px" type="text" readonly="readOnly" tabindex="1"/>&nbsp;<BUTTON id="btndtfrm" type=reset causesvalidation="false" class="btn" tabindex="2">...</BUTTON></td>
<td class="lbl">Branch</td>
<td>
<asp:DropDownList ID="cboBranch" runat="server" CssClass="txtbox" Width="200" TabIndex="3">
<asp:ListItem Text="All" Value="-1"></asp:ListItem>
</asp:DropDownList>
</td>
<td><asp:CheckBox ID="chkDetailedReport" runat="server" Text="Detailed Report"  TabIndex="4" CssClass="lbl_chk"/></td>
</tr>
<tr>
<td height="20" colspan="4"></td>
</tr>
</table>
</td>
</tr>
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="120" align="center">
<tr>
<td><asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn" Width="55" TabIndex="4"/></td>
<td><asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn" Width="55" TabIndex="5" Visible="False"/></td>
</tr>
</table>
</td>
</tr>
<tr>
<td height="15"></td>
</tr>
<tr>
<td align="center"><asp:Label ID="lblerrmsg" runat="server" CssClass="error_msg"></asp:Label></td>
</tr>
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="800">
<tr>
<td width="60"></td>
<td><CR:CrystalReportViewer ID="crvLedgerBalances" runat="server" AutoDataBind="true"  HasGotoPageButton="False" ToolPanelView="None" HasSearchButton="False" HasToggleGroupTreeButton="False" HyperlinkTarget="_blank"/></td>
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

