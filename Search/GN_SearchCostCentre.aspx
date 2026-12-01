<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="GN_SearchCostCentre.aspx.vb" Inherits="Search_GN_SearchCostCentre" title="CostCentre" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx"  %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<br />
<script language='javascript' src="../js/CostCentre.js"></script>
<script language='javascript' src="../js/UsrCtrl.js"></script>
<asp:ScriptManager ID="ScriptManager1"  EnablePartialRendering="true" runat="server">
<Services>
<asp:ServiceReference Path="~/WebService/CostCentre.asmx"></asp:ServiceReference>
</Services> 
</asp:ScriptManager>
<asp:UpdatePanel ID="UpdatePanelTree" runat="server"  updatemode="conditional">
<ContentTemplate>
<table border="0" cellpadding="0" cellspacing="0" width="600" class="bor_table" align="center">
<tr>
<td class="head">CostCentre Search </td>
</tr>
<tr>
<td height="20">
<asp:HiddenField id="hid_CostCentreID" runat="server"></asp:HiddenField>
<asp:HiddenField id="hid_CostCentreChange" runat="server"></asp:HiddenField>
<asp:TextBox id="txtSearch" runat="server" Text="Tax Collections" cssclass="hiddencol"></asp:TextBox> 
<asp:TextBox id="txtCostCentreID" runat="server" Text="18" cssclass="hiddencol"></asp:TextBox> 
<asp:TextBox id="txtUnderLevel" runat="server" Text="1" cssclass="hiddencol"></asp:TextBox> 
</td>
</tr>
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="260" align="center">
<tr>
<td><asp:Button id="btnCollapx" runat="server" Text="Collapse All" CssClass="btn" Width="80" OnClientClick="fnOnclick();"  TabIndex="4"></asp:Button></td>
<td><asp:Button id="btnExpand" runat="server" Text="Expand All" CssClass="btn" Width="80" TabIndex="5"></asp:Button></td>
<td><asp:Button id="btnBack" runat="server" Text="Back" CssClass="btn" Width="80" TabIndex="6"></asp:Button></td>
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
<td class="lbl" width="164">CostCentre Search</td>
<td width="265"><usrctrl:SearchList id="usrctrlCostCentre" runat="server" WebServiceName="CostCentre" WebFunctionName="GetCostCentre" ItemSelectedJsFn="fnCostCentreselected();" DelayTime="250" ListHeight="75" MaxLength="50" UsrCtrlWidth="255" Tabindex="1"></usrctrl:SearchList></td>
<td><asp:Button id="btnSelect" runat="server" onClientClick="return fnValidateSelect();" Text="Select" CssClass="btn" Width="60" TabIndex="2"></asp:Button></td>
</tr>
<tr>
<td colspan="3"><asp:Label id="lblerrmsg" runat="server"></asp:Label></td>
</tr>
<tr>
<td height="10" colspan="3"></td>
</tr>
<tr>
<td colspan="3">
<asp:TreeView id="TVLedger" runat="server" cssclass="tree_level" ExpandDepth="0" PopulateNodesFromClient="true" ShowLines="true" ShowExpandCollapse="true" TabIndex="3">
<Nodes>
<asp:TreeNode Text="CostCentre" Value="L" Expanded="true"></asp:TreeNode>
</Nodes>
</asp:TreeView>
</td>
</tr>
<tr>
<td height="10" colspan="3"></td>
</tr>
</table>
</td>
</tr>
</table>
</ContentTemplate> 
</asp:UpdatePanel> 
<usrctrl:Color id="GridColor" runat="server"></usrctrl:Color>
<br/>
</asp:Content>

