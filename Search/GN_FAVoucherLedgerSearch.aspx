<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="GN_FAVoucherLedgerSearch.aspx.vb" Inherits="Search_GN_FAVoucherLedgerSearch" title="Search Ledger" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx"  %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx"  %>
<%--<%@ Register TagPrefix="usrctrl" TagName="Header"	Src="~/usr_ctrl/searchheader.ascx"%>
<%@ Register TagPrefix="usrctrl" TagName="Footer"	Src="~/usr_ctrl/Footer.ascx"%>
--%><asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<br />
<script language='javascript' src="../js/Voucher.js"></script>
<script language='javascript' src="../js/Grid_Voucher.js"></script>
<link href="../css/stylz.css" type="text/css" rel="stylesheet">
<asp:ScriptManager id="ScriptManager1" runat="server">
<services>
<asp:ServiceReference Path="~/WebService/SearchList.asmx"></asp:ServiceReference>
</services>
</asp:ScriptManager>
<div>
<table border="0" cellpadding="0" cellspacing="0" width="100%">
<tr>
<td><%--<usrctrl:header id="header" runat="server"></usrctrl:header>--%></td>
</tr>
<tr>
<td height="20"></td>
</tr>
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="600" class="bor_table" align="center">
<tr>
<td class="head">Ledger Search</td>
</tr>
<tr>
<td height="20">
<asp:HiddenField ID="hid_LedgerID" runat="server" />
<asp:HiddenField ID="hid_LedgerIDAll" runat="server" />
<asp:HiddenField ID="hid_LedgerName" runat="server" />
<asp:HiddenField ID="hid_LedgerChange" runat="server" />
<asp:HiddenField ID="hid_VoucherID" runat="server" />
<asp:HiddenField ID="hid_ActypeID" runat="server" />
<asp:TextBox id="txtSearch" runat="server" cssclass="hiddencol" Text="Tax Collections"></asp:TextBox> 
<asp:TextBox id="txtLedgerID" runat="server" cssclass="hiddencol" Text="18"></asp:TextBox> 
<asp:TextBox id="txtGroupLevel" runat="server" cssclass="hiddencol" Text="1"></asp:TextBox> 
<asp:TextBox id="txtLAIE" runat="server" cssclass="hiddencol" Text="76"></asp:TextBox>  
<asp:Label id="Label1" runat="server"></asp:Label>
</td>
</tr>
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="260" align="center">
<tr>
  <td><asp:Button ID="btnCollapx" CssClass="btn" Text="Collapse All" runat="server" TabIndex="4" Width="80"/></td>
  <td><asp:Button ID="btnExpand" CssClass="btn" Text="Expand All" runat="server" TabIndex="5" Width="80"/></td>
<td><asp:Button ID="btnBack" CssClass="btn" Text="Back" runat="server" TabIndex="6" Width="80"/></td>
</tr>
<tr>
<td height="20" colspan="3"></td>
</tr>
</table>
</td>
</tr>
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="600">
<tr>
<td class="lbl" width="167">Ledger Search</td>
<td width="265"><usrctrl:SearchList id="usrctrlLedger" runat="server" UsrCtrlWidth="250" MaxLength="50" ListHeight="75" DelayTime="250" ItemSelectedJsFn="fnLedgerselected();" WebFunctionName="GetLedgervoucher" TabIndex="1" WebServiceName="SearchList" ValidateJsFn="fnpopLed();"></usrctrl:SearchList></td>
<td width="168"><asp:Button id="btnSearch" runat="server" Text="Search" CssClass="btn" TabIndex="2"></asp:Button></td>
</tr>
<tr>
<td height="10" colspan="3"></td>
</tr>
</table>
</td>
</tr>
<tr>
<td colspan="3">
<asp:TreeView ID="TVLedger" ExpandDepth="0" PopulateNodesFromClient="true" ShowLines="true" ShowExpandCollapse="true" runat="server" cssclass="tree_level" Tabindex="3">
<Nodes>
<asp:TreeNode Text="Ledgers" Value="P" Expanded=true>
<asp:TreeNode Text="Liabilities" Value="L" PopulateOnDemand =true>
</asp:TreeNode>
<asp:TreeNode Text="Assets" Value="A"  PopulateOnDemand =true>
</asp:TreeNode>
<asp:TreeNode Text="Incomes" Value="I"  PopulateOnDemand =true>
</asp:TreeNode>
<asp:TreeNode Text="Expenses" Value="E"  PopulateOnDemand =true>
</asp:TreeNode>
</asp:TreeNode>
</Nodes>
</asp:TreeView>
</td>
</tr>
<tr>
<td height="10" colspan="3"></td>
</tr>
<tr>
<td align="center"><asp:Label ID="lblerrmsg" runat="server" CssClass="error_msg"></asp:Label></td>
</tr>
</table>
</td>
</tr>
<tr>
<td height="20"></td>
</tr>
<tr>
<td><%--<usrctrl:footer id="Footer" runat="server"></usrctrl:footer>--%></td>
</tr>
</table>
</div>
<usrctrl:Color id="GridColor" runat="server"></usrctrl:Color>
<br />
</asp:Content>
