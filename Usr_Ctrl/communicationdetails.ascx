<%@ Control Language="VB" AutoEventWireup="false" CodeFile="communicationdetails.ascx.vb" Inherits="communicationdetails" %>
<table border="0" cellpadding="0" cellspacing="0" width="450">
<tr>
<td colspan="4" class="subhead_communication" align="left">Communication Details</td>
</tr>
<tr>
<td colspan="4" height="10"></td>
</tr>
<tr>
<td width="63" class="lbl">Address1</td>
<td colspan="3" align="left"><asp:TextBox ID="txtAddress1" runat="server"  CssClass="txtbox_name" MaxLength="50" Width="328" TabIndex="6"/></td>
</tr>
<tr>
<td colspan="4" height="5"></td>
</tr>
<tr>
<td class="lbl">Address2</td>
<td colspan="3" align="left"><asp:TextBox ID="txtAddress2" runat="server"  CssClass="txtbox_name" MaxLength="50" Width="328" TabIndex="7"/></td>
</tr>
<tr>
<td colspan="4" height="5"></td>
</tr>
<tr>
<td class="lbl">City</td>
<td align="left" width="144"><asp:TextBox ID="txtCity" runat="server"  CssClass="txtbox" MaxLength="50" Width="130" TabIndex="8"/></td>
<td class="lbl" width="49" align="right">Pincode</td>
<td align="left" width="184"><asp:TextBox ID="txtPincode" runat="server"  CssClass="txtbox" MaxLength="50" Width="130" TabIndex="9"/></td>
</tr>
<tr>
<td colspan="4" height="5"></td>
</tr>
<tr>
<td class="lbl">Phone1</td>
<td align="left" width="144"><asp:TextBox ID="txtPhone1" runat="server"  CssClass="txtbox" MaxLength="50" Width="130" TabIndex="10"/></td>
<td class="lbl" width="49" align="right">Phone2</td>
<td align="left" width="184"><asp:TextBox ID="txtPhone2" runat="server"  CssClass="txtbox" MaxLength="50" Width="130" TabIndex="11"/></td>
</tr>
<tr>
<td colspan="4" height="5"></td>
</tr>
<tr>
<td class="lbl">Mobile</td>
<td align="left" width="144"><asp:TextBox ID="txtMobile" runat="server"  CssClass="txtbox" MaxLength="50" Width="130" TabIndex="12"/></td>
<td class="lbl" width="49" align="right">Fax</td>
<td align="left" width="184"><asp:TextBox ID="txtFax" runat="server"  CssClass="txtbox" MaxLength="50" Width="130" TabIndex="13"/></td>
</tr>
<tr>
<td colspan="4" height="5"></td>
</tr>
<tr>
<td class="lbl">Email</td>
<td colspan="3" align="left"><asp:TextBox ID="txtEmail" runat="server"  CssClass="txtbox_name" MaxLength="50" Width="328" TabIndex="14"/></td>
</tr>
</table>
 