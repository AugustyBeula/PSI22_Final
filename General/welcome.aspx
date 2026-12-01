<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="welcome.aspx.vb" Inherits="Masters_welcome" title="Welcome Page" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC"	Src="~/Usr_Ctrl/usrctrl_GENAMDVC.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<table width="780" border="0" cellspacing="0" cellpadding="0" align="center">
  <tr>
    <td height="80">&nbsp;</td>
  </tr>
  <tr>
<td align="center"><img src="../images/welcome.jpg" /></td>
</tr>
  <tr>
    <td><asp:Label ID="lbllogin" runat="server" Height="14" /></td>
  </tr>
  <tr>
    <td height="50"></td>
  </tr>
</table>
</asp:Content>

