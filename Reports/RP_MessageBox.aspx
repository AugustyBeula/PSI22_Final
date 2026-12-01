<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_MessageBox.aspx.vb" Inherits="Reports_RP_MessageBox" title="Untitled Page" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC"	Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script language='javascript' src="../js/ideavalidation.js"></script>
<script language='javascript' src="../js/UsrCtrl.js"></script>
<script language='javascript' src="../js/RP_MessageBox.js"></script>
<table border="0" cellpadding="0" cellspacing ="0" runat="server" width="5" height="10">
<tr>
<td class="hiddencol">
<asp:HiddenField ID="hidMsg" runat="server" />
<usrctrl:AMDVC id="AMDVC" runat="server"></usrctrl:AMDVC>
</td>
</tr>
</table>
</asp:Content>

