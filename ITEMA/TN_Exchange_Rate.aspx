<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="TN_Exchange_Rate.aspx.vb" Inherits="Maintenance_TN_Exchange_Rate" title="Exchange Rate" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC"	Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/MasterGrid_ITEMA.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar-setup.js" type="text/javascript" ></script>
<script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>
<script language='javascript' src="../js/UsrCtrl.js" type="text/javascript"></script>
<script language='javascript' src="../js/ExchangeRate.js" type="text/javascript"></script>
<asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat=server>
    <services>
<asp:ServiceReference Path="../WebService/ExchangeRateService.asmx"></asp:ServiceReference>
</services>
</asp:ScriptManager>
<br />
<asp:UpdatePanel id="pnlSecond" runat="server" UpdateMode="Conditional"><ContentTemplate>
<table border="0" cellpadding="0" cellspacing="0" width="650" align="center" bgColor="#ebf3fb" class="bor_table">
<tr>
<td class="head" bgcolor="#3c7eae" colspan="3">Exchange Rate</td>
</tr>
<tr>
<td height="20" colspan="3">
<asp:HiddenField id="hid_GridFormat" runat="server"></asp:HiddenField>
<asp:HiddenField id="hid_Year" runat="server"></asp:HiddenField>
<asp:HiddenField id="hid_Date" runat="server"></asp:HiddenField>
<asp:HiddenField id="hid_id" runat="server"></asp:HiddenField>
<asp:HiddenField id="hid_SessionClear" runat="server"></asp:HiddenField>
</td>
</tr>
<tr>
<td class="lbl" width="100">Date</td>
<td width="150"><asp:UpdatePanel id="UpdatePaneldate" runat="server" UpdateMode="Conditional"><ContentTemplate>
<asp:textbox id="txtDate" runat="server"  CssClass="txtbox_date" enabled="false" BorderWidth="1px" TabIndex="1"></asp:textbox>&nbsp;<DIV style="POSITION: absolute" id="divdt" runat="server"><BUTTON id="btnDate" class="btn" type=reset causesvalidation="false" TabIndex="2">...</BUTTON> </DIV>
</ContentTemplate>
</asp:UpdatePanel></td>
<td width="400"><asp:Button id="btnLoadAll" runat="server" cssclass="btn" text="Load List" TabIndex="3"/></td>
</tr>
<tr>
<td height="20" colspan="3" align="center">
<asp:UpdatePanel id="pnlErrorLbl" runat="server" UpdateMode="Conditional"><ContentTemplate>
<asp:Label id="lblGridError" runat="server"></asp:Label>
</ContentTemplate>
</asp:UpdatePanel>
</td>
</tr>

<tr>
<td align="center" colspan="3">
<asp:UpdatePanel id="pnlGrid" runat="server" UpdateMode="Conditional"><ContentTemplate>
<usrctrl:GRID id="THIRDLEVEL" runat="server"></usrctrl:GRID>
</ContentTemplate>
</asp:UpdatePanel>
</td>
</tr>
<tr>
<td height="20" colspan="3"></td>
</tr>
<tr>
<td colspan="3" align="center"><usrctrl:AMDVC id="AMDVC" runat="server"></usrctrl:AMDVC></td>
</tr>
</table>
</ContentTemplate>
</asp:UpdatePanel>
<br />
</asp:Content>

