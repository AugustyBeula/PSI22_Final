<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master"  AutoEventWireup="false" CodeFile="Bank.aspx.vb" Inherits="Masters_Bank"title="Bank" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC"	Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer1.1.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<br />
<script language='javascript' type='text/javascript' src='../js/Bank.js'></script>
<script language='javascript' type='text/javascript' src='../js/UsrCtrl.js'></script>
<script language='javascript' type='text/javascript' src='../js/ideavalidation.js'></script>
<asp:ScriptManager id="ScriptManager1" runat="server"><services>
<asp:ServiceReference Path="~/webservice/BankService.asmx"></asp:ServiceReference>
</services></asp:ScriptManager>
<asp:UpdatePanel id="UpdatePanel1" runat="server">
<contenttemplate>
<table border="0" cellpadding="0" cellspacing="0" width="500" align="center" class="bor_table">
<tr>
<td class="head">Bank</td>
</tr>
<tr>
<td height="20"><INPUT id="hid_id" type=hidden runat="server" /></td>
</tr>
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="500">
<tr>
<td class="lbl" width="120">Name</td>
<td width="300"><asp:TextBox id="txtName" runat="server" MaxLength="50" CssClass="txtbox_name" Width="300" TabIndex="1"></asp:TextBox></td>
<td width="80"><DIV id="divActive"><asp:CheckBox id="chkActive" runat="server" CssClass="lblchkbox" Visible="false" Text="Active?" TabIndex="2"></asp:CheckBox></DIV></td>
</tr>
<tr>
<td height="5" colspan="3"></td>
</tr>
<tr>
<td class="lbl">Address1</td>
<td colspan="2"><asp:TextBox id="txtAddress1" runat="server" MaxLength="50" CssClass="txtbox_name" Width="300" TabIndex="3"></asp:TextBox></td>
</tr>
<tr>
<td height="5" colspan="3"></td>
</tr>
<tr>
<td class="lbl">Address2</td>
<td colspan="2"><asp:TextBox id="txtAddress2" runat="server" MaxLength="50" CssClass="txtbox_name" Width="300" TabIndex="4"></asp:TextBox></td>
</tr>
<tr>
<td height="5" colspan="3"></td>
</tr>
<tr>
<td class="lbl">Address3</td>
<td colspan="2"><asp:TextBox id="txtAddress3" runat="server" MaxLength="50" CssClass="txtbox_name" Width="300" TabIndex="5"></asp:TextBox></td>
</tr>
<tr>
<td height="5" colspan="3"></td>
</tr>
<tr>
<td class="lbl">City</td>
<td colspan="2"><asp:TextBox id="txtcity" runat="server" MaxLength="50" CssClass="txtbox_name" Width="300" TabIndex="6"></asp:TextBox></td>
</tr>
<tr>
<td height="5" colspan="3"></td>
</tr>
<tr>
<td class="lbl">Pincode</td>
<td colspan="2"><asp:TextBox id="txtPincode" runat="server" MaxLength="10" CssClass="txtbox_name" Width="150" TabIndex="7"></asp:TextBox></td>
</tr>
<tr>
<td height="5" colspan="3"></td>
</tr>
<tr>
<td class="lbl">Country Name</td>
<td colspan="2"><asp:DropDownList id="cboCountryid" runat="server" CssClass="txtbox" Width="153" TabIndex="8"></asp:DropDownList></td>
</tr>
<tr>
<td height="5" colspan="3"></td>
</tr>
<tr>
<td class="lbl">Customer Name</td>
<td colspan="2"><asp:DropDownList id="cboCustomerid" runat="server" CssClass="txtbox" Width="153" TabIndex="9"></asp:DropDownList></td>
</tr>
<tr>
<td height="5" colspan="3"></td>
</tr>
</table>
</td>
</tr>
<tr>
<td height="20"></td>
</tr>
<tr>
<td align="center"><usrctrl:AMDVC id="AMDVC" runat="server"></usrctrl:AMDVC></td>
</tr>
<tr>
<td height="5"></td>
</tr>
</table>
</contenttemplate>
</asp:UpdatePanel>
<br />
<usrctrl:Color id="GridColor" runat="server"></usrctrl:Color>
</asp:Content>