<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="UOM.aspx.vb" Inherits="Masters_UOM" title="UOM" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC"	Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer1.1.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<br />
<script language='javascript' type='text/javascript' src='../js/UOM.js?v=1'></script>
<script language='javascript' type='text/javascript' src='../js/UsrCtrl.js'></script>
<asp:ScriptManager id="ScriptManager1" runat="server">
<services>
<asp:ServiceReference Path="~/webservice/UOMService.asmx"></asp:ServiceReference>
</services>
<scripts>
</scripts>
</asp:ScriptManager>
<asp:UpdatePanel id="UpdatePanel1" runat="server">
<contenttemplate>
<table border="0" cellpadding="0" cellspacing="0" width="500" align="center" class="bor_table">
<tr>
<td class="head">UOM</td>
</tr>
<tr>
<td height="20"><INPUT id="hid_id" type=hidden runat="server" /></td>
</tr>
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="500">
<tr>
<td class="lbl" width="100">UOM</td>
<td width="400"><asp:TextBox id="txtUOM" runat="server" MaxLength="50" onChange="fnUomChange();" CssClass="txtbox_name" TabIndex="1" Width="300"></asp:TextBox></td>
</tr>
<tr>
<td height="5" colspan="2"></td>
</tr>
<tr>
<td class="lbl">Basic UOM</td>
<td>
<asp:UpdatePanel id="UpdatePanel3" runat="server"><ContentTemplate>
<asp:DropDownList id="comboBasicUOM"  onChange="fnUomChange();" runat="server" cssclass="txtbox" Width="105" TabIndex="2"></asp:DropDownList>
</ContentTemplate>
</asp:UpdatePanel>
</td>
</tr>
<tr>
<td height="5" colspan="2"></td>
</tr>
<tr>
<td class="lbl">Precision</td>
<td><asp:TextBox id="txtPrecision" onkeypress="return PrecessKeyDecimal(this,event)" runat="server" MaxLength="1" onChange="fnMakeFormat();" CssClass="txtbox" Width="100" TabIndex="3"></asp:TextBox>&nbsp;<asp:Label id="lblTemp" runat="server" CssClass="lbl_dis" Text="(9)" Width="10px"></asp:Label></td>
</tr>
<tr>
<td height="25" colspan="2"></td>
</tr>
<tr>
<td colspan="2">
<asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
<ContentTemplate>
<table border="0" cellpadding="0" cellspacing="0" width="400" class="bor_table" align="center">
<tr>
<td height="15" colspan="4"></td>
</tr>
<tr>
<td align="right" width="100"><asp:Label id="lblRadioUm1" runat="server" CssClass="label"  Text="1 Dozen"></asp:Label></td>
<td class="label" width="10">=</td>
<td width="175"><asp:TextBox id="txtBUom1" onkeypress="return PrecessKeyDecimal(this,event)" runat="server" OnChange="fntxtBUom2Changed();" CssClass="txtbox" TabIndex="4"></asp:TextBox></td>
<td align="left" width="115"><asp:Label id="lblRadiobuom1" runat="server" CssClass="label_rht"  Text="0.083333 Dozen"></asp:Label></td>
</tr>
<tr>
<td height="10" colspan="2"></td>
</tr>
<tr>
<td align="right"><asp:Label id="lblRadioBUm2" runat="server" CssClass="label" Text="1 Number"></asp:Label></td>
<td class="label">=</td>
<td><asp:TextBox id="txtBUom2" onkeypress="return PrecessKeyDecimal(this,event)" runat="server" OnChange="fntxtBUom1Changed();" CssClass="txtbox" TabIndex="5"></asp:TextBox></td>
<td align="left"><asp:Label id="lblRadioUom2" runat="server" CssClass="label_rht" Text="0.083333 Dozen"></asp:Label></td>
</tr>
<tr>
<td height="15" colspan="4"></td>
</tr>
</table>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="txtPrecision" EventName="TextChanged"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="comboBasicUOM" EventName="SelectedIndexChanged"></asp:AsyncPostBackTrigger>
</Triggers>
</asp:UpdatePanel>
</td>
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
<usrctrl:Color id="GridColor" runat="server"></usrctrl:Color>
</br>
</asp:Content>

