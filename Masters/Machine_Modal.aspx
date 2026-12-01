<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="Machine_Modal.aspx.vb" Inherits="Masters_Machine_Modal" title="Machine Model" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC"	Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer1.1.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<br />
<script language='JavaScript' src='../js/MachineModal.js?v=1' type='text/javascript'></script>
<script language='javascript' src="../js/UsrCtrl.js"></script>
<asp:ScriptManager id="ScriptManager1" runat="server">
<Services>
<asp:ServiceReference Path="~/webservice/MachineModalService.asmx" />
</Services>
</asp:ScriptManager>
<br />    
<asp:UpdatePanel id="UpdatePanel1" runat="server">
<ContentTemplate>
<table border="0" cellpadding="0" cellspacing="0" width="500" class="bor_table" align="center">
<tr>
<td class="head">Machine Model</td>
</tr>
<tr>
<td height="20"><input type ="hidden" id ="hidid" runat ="server" /></td>
</tr>
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="500">
<tr>
<td class="lbl" width="100">Model Name</td>
<td width="300"><asp:TextBox id="txtName" tabIndex=1 runat="server" CssClass="txtbox_name" MaxLength="50" Width="300"></asp:TextBox></td>
<td width="100"><DIV id="divActive"><asp:CheckBox id="chkActive" tabIndex=2 runat="server" CssClass="lblchkbox" visible="false" Text="Active?"></asp:CheckBox></DIV></td>
</tr>
<tr>
<td height="5" colspan="3"></td>
</tr>
<tr>
<td class="lbl">Machine Group</td>
<td colspan="2"><asp:DropDownList id="cboParent" tabIndex=3 runat="server" CssClass="txtbox" Width="205"></asp:DropDownList></td>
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
<usrctrl:Color id="GridColor" runat="server"></usrctrl:Color>
<br />
</asp:Content>

