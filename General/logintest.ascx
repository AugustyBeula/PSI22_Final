<%@ Control Language="VB" AutoEventWireup="false" CodeFile="logintest.ascx.vb" Inherits="logintest" %>
<script language='javascript' type='text/javascript' src="../js/ideavalidation.js"></script>
<script language='javascript' type='text/javascript' src="../js/index.js"></script>

<asp:ScriptManager ID="ScriptManager1" runat="server">
</asp:ScriptManager>
<asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
    <ContentTemplate>
<table border="0" cellpadding="0" cellspacing="0" width="300" bgcolor="#EBF3FB" class="bor_table">
<tr>
<td bgcolor="#3C7EAE" colspan="4" class="head">Login</td>
</tr>
<tr>
<td height="20" colspan="2"></td>
</tr>
<tr>
<td class="lbl">User Name</td>
<td><asp:TextBox runat="server" ID="txtLogin" CssClass="txtbox"></asp:TextBox></td>
</tr>
<tr>
<td height="5" colspan="2"></td>
</tr>
<tr>
<td class="lbl">Password</td>
<td><asp:TextBox runat="server" ID="txtPassword" CssClass="txtbox" TextMode="Password"></asp:TextBox></td>
</tr>
<tr>
<td height="5" colspan="2"></td>
</tr>
<tr>
<td colspan="2" align="center"><asp:ImageButton id="btnlogin" ImageUrl="../images/login.gif" Width="60" Height="20" OnClientClick="return fnvalidate();"  runat="server" />&nbsp;<asp:ImageButton id="btnreset"  ImageUrl="../images/reset.gif"  Width="60" Height="20" runat="server" /></td>
</tr>
<tr>
<td height="5" colspan="2"></td>
</tr>
<tr>
<td colspan="2" align="left"><a href="#" class="newusr">New User</a></td>
</tr>
<tr>
<td height="10" colspan="2"></td>
</tr>
<tr>
<td colspan="2" align="left"><a href="#" class="newusr">Forget Password</a></td>
</tr>
<tr>
<td height="20" colspan="2"><asp:HiddenField ID="hidoffset" runat="server"/></td>
</tr>
</table>
    </ContentTemplate>
    <Triggers>
        <asp:AsyncPostBackTrigger ControlID="btnlogin" EventName="Click" />
    </Triggers>
</asp:UpdatePanel>
&nbsp;&nbsp;
