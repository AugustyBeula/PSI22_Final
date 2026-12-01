<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="RP_DCPurReturn.aspx.vb" Inherits="Reports_RP_DCPurReturn" title="DC Purchase Return" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
  
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
  
<br />
<table border="0" cellpadding="0" cellspacing="0" width="75%" bgcolor="#ebf3fb" class="bor_table" align="center">
<tr>
<td bgcolor="#3c7eae" colspan="4" class="head" style="height: 20px">
    DC
    Purchase Return Report</td>
</tr>
<tr>
<td height="20" colspan="4"></td>
</tr>
<tr>
<td height="25" colspan="4" align="center">
    <asp:Label ID="lblerrmsg" runat="server"></asp:Label></td>
</tr>
<!--Report -->
<tr>
<td colspan="4" align="center">
<table>
<tr>
<td width="10"></td>
<td align="left"><CR:CrystalReportViewer  ID="DCPurchaseReturnReportViewer" runat="server" AutoDataBind="true"  HasGotoPageButton="False" HasSearchButton="False" HasToggleGroupTreeButton="False" CssFilename="stylz_rept.css" EnableDrillDown="False" ToolPanelView="None" />
</td>
</tr>
</table>
</td>
</tr>
<!--End Report-->
<tr>
<td height="10" colspan="4">
    </td>
</tr>
</table>
<br />
</asp:Content>
