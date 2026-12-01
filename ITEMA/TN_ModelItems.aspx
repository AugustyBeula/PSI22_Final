<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="TN_ModelItems.aspx.vb" Inherits="ITEMA_TN_ModelItems"  title="Machine Model and Item Binding"  %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx"  %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC"	Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer1.1.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<br />
<table border="0" cellpadding="0" cellspacing="0" width="650" align="center" bgColor="#ebf3fb" class="bor_table">
<tr>
<td class="head" bgcolor="#3c7eae" colspan="4">Machine Model and Item Binding</td>
</tr>
<tr>
<td height="20" colspan="4"></td>
</tr>
<tr>
<td class="lbl">Machine Group</td>
<td><asp:DropDownList ID="cboMachineGroup" runat="server" CssClass="txtbox" TabIndex="1"></asp:DropDownList></td>
<td class="lbl">Machine Model</td>
<td><usrctrl:SearchList id="usrctrlModel" runat="server" WebFunctionName="fnCustomers" WebServiceName="SearchList" ItemSelectedJsFn="fncustomerselected();" DelayTime="250" ListHeight="170" MaxLength="50" UsrCtrlWidth="270" TabIndex="2"></usrctrl:SearchList></td>
</tr>
<tr>
<td height="20" colspan="4"></td>
</tr>
<tr>
<td align="center" colspan="4">Grid</td>
</tr>
<tr>
<td height="20" colspan="4"></td>
</tr>
<tr>
<td colspan="4" align="center"><usrctrl:AMDVC id="AMDVC" runat="server"></usrctrl:AMDVC></td>
</tr>
</table>
<br />
</asp:Content>

