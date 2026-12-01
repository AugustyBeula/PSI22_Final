<%@ Control Language="VB" AutoEventWireup="false" CodeFile="SearchHeader2005.ascx.vb" Inherits="Usr_Ctrl_SearchHeader2005" %>
<SCRIPT   src="../Menu/menu.js"></SCRIPT>
<script language="javascript" src="../js/DarkTheme.js?v=1.1" type="text/javascript"></script>
<table width="100%" border="0" cellspacing="0" cellpadding="0">
  <tr>
    <td valign="top" bgcolor="#3C7FAF">
		<table width="100%" border="0" cellspacing="0" cellpadding="0">
  <tr>
    <td width="356" align="left"><img src="../images/banner.jpg" id=banner runat =server alt="" width="553" height="102" /></td>
    <td valign="top" width="100%">&nbsp;</td>
    <td valign="top" width="400">
        <asp:HiddenField ID="hidListDark" runat="server" />
		<table width="400" border="0" cellspacing="0" cellpadding="0">
		  <tr>
			<td><table width="400" border="0" cellspacing="0" cellpadding="0">
              <tr>
                <td width="100%" valign="top"><table width="239" border="0" cellspacing="0" cellpadding="0">
                  <tr>
                    <td height="10">
                                         
					<asp:Label ID="lbllogin" runat="server" Height="14" CssClass="lbl_dt"/></td>
                  </tr>
                  <tr>
                    <td>
                      <asp:Label ID="lbltime" runat="server" Height="14" CssClass="lbl_dt" />                      
					</td>
                  </tr>
                </table>
                </td>
                
                <td valign=top><a href="../General/Logout.aspx" /><img src ="../images/q_lnk_03.gif"  border=0/> </a>
                  </tr>
            </table></td>
		  </tr>
		  <tr>
			<td valign=top style="height: 1px"> </td>
		  </tr>
		  <tr>
			<td height="2" bgcolor="#DBE7F0" valign=top></td>
		  </tr>
		   <tr>
			<td  valign="bottom">&nbsp;
                </td>
		  </tr>
		</table>
	</td>
  </tr>
</table>

	</td>
  </tr>
  <tr>
    <td valign="top" height="5" bgcolor="#FFFFFF"> </td>
  </tr>
</table>
