<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="Machine_Group.aspx.vb" Inherits="Masters_Machine_Group" title="Machine Group" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC"	Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer1.1.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script language='JavaScript' src='../js/MachineGroup.js?ver=1' type='text/javascript'></script>
<script language='javascript' src="../js/UsrCtrl.js"></script>
<br />
<asp:ScriptManager id="ScriptManager1" runat="server">
<Services>
<asp:ServiceReference Path="~/webservice/MachineGroupService.asmx" />
</Services>
</asp:ScriptManager>
<asp:UpdatePanel id="UpdatePanel1" runat="server">
<ContentTemplate>
<table border="0" cellpadding="0" cellspacing="0" width="500" align="center" class="bor_table">
<tr>
<td class="head">Machine Group</td>
</tr>
<tr>
<td height="20"><INPUT id="hidid" type=hidden runat="server" /> </td>
</tr>
<tr>
<td>
<table border="0" cellspacing="0" cellpadding="0" width="500">
<tr>
<td class="lbl" width="100">Name</td>
<td width="300"><asp:TextBox id="txtName" tabIndex=1 runat="server" CssClass="txtbox_name" MaxLength="50" Width="300"></asp:TextBox></td>
<td width="100"><DIV id="divActive"><asp:CheckBox id="chkActive" tabIndex=3 runat="server" CssClass="lblchkbox" Text="Active?" visible="false"></asp:CheckBox></DIV></td>
</tr>
<tr>
<td height="5" colspan="3"></td>
</tr>
<tr>
<td class="lbl">Description</td>
<td colspan="2"><asp:TextBox id="txtDesc" runat="server" CssClass="txtbox" Textmode="multiline" Tabindex="4" Height="40" width="300"></asp:TextBox></td>
</tr>
</table>
</td>
</tr>
<tr>
<td height="15"></td>
</tr>
<tr>
<td align="center"><usrctrl:AMDVC id="AMDVC" runat="server"></usrctrl:AMDVC></td>
</tr>
<tr>
<td height="5"></td>
</tr>
</table>
</ContentTemplate>
</asp:UpdatePanel>
<br />
<usrctrl:Color id="GridColor" runat="server"></usrctrl:Color>
</asp:Content>

