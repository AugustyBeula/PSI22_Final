<%@ Control Language="VB" AutoEventWireup="false" CodeFile="SessionRefresher.ascx.vb" Inherits="Usr_Ctrl_SessionRefresher" %>
 

<table   border="0" cellpadding="0" cellspacing="0" width="100%">
<tr>
<td><asp:Timer ID="tmrSessRefresh" runat="server" Interval="1000000" Enabled="False">
</asp:Timer>   
</td>
</tr>
</table>
  