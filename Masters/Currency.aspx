<%@ Page Language="VB" MasterPageFile ="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="Currency.aspx.vb" Inherits="Masters_Currency" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC"	Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer1.1.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script language='JavaScript' src="../js/Currency.js"  type='text/javascript'></script>
<script language='javascript' src="../js/UsrCtrl.js"></script>
<br />
<asp:ScriptManager ID ="ScriptManager1" EnablePartialRendering ="true" runat ="server" >
<Services >
<asp:ServiceReference Path ="~/webservice/CurrencyService.asmx"/>
</Services>
</asp:ScriptManager>
<asp:UpdatePanel ID="UpdatePanel1" runat=server >
<ContentTemplate >
<table border="0" cellpadding="0" cellspacing="0" width="500" class="bor_table" align="center">
<tr>
<td class="head">Currency</td>
</tr>
<tr>
<td height="20"><INPUT id="hidid" type=hidden runat="server" /></td>
</tr>
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="500">
<tr>
<td class="lbl" width="150">Name</td>
<td width="175"><asp:TextBox id="txtName" tabIndex=1 runat="server" MaxLength="50" CssClass="txtbox" Width="175"></asp:TextBox></td>
<td width="175"><DIV id="divActive"><asp:CheckBox id="chkActive" tabIndex=2 runat="server" CssClass="lblchkbox" Text="Active?"></asp:CheckBox></DIV></td>
</tr>
<tr>
<td height="5" colspan="3"></td>
</tr>
<!--<tr>
<td class="lbl">Symbol</td>
<td colspan="2"><asp:TextBox id="txtSymbol" tabIndex=3 runat="server" MaxLength="5" CssClass="txtbox" Width="175"></asp:TextBox></td>
</tr>
<tr>
<td height="5" colspan="3"></td>
</tr>-->
<tr>
<td class="lbl" width="150">Short Name</td>
<td colspan="2" width="350" class="lbl_dis"><asp:TextBox id="txtShortName" tabIndex=4 runat="server" MaxLength="50" CssClass="txtbox" Width="175"></asp:TextBox>&nbsp;Ex:Rs</td>
</tr>
<tr>
<td height="5" colspan="3"></td>
</tr>
<tr>
<td class="lbl" width="150">Fraction Name</td>
<td colspan="2" width="350" class="lbl_dis"><asp:TextBox id="txtFraction" tabIndex=5 runat="server" MaxLength="50" CssClass="txtbox" Width="175"></asp:TextBox>&nbsp;Ex:Paise</td>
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

