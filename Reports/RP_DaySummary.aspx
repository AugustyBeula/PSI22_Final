<%@ Page Language="VB" enableEventValidation="false" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_DaySummary.aspx.vb" Inherits="Reports_RP_DaySummary" title=""  %>
<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="Header"	Src="~/usr_ctrl/UsrCtrk_ItemSearchQuery.ascx"%> 
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script language='JavaScript' src="../js/RP_DaySummary.js" type='text/javascript'></script>
<script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar-setup.js" type="text/javascript" ></script>
<script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript" ></script>
<br/>
<asp:ScriptManager id="SM_DailySummary" runat="server" AsyncPostBackTimeOut="1000000">
<services>
</services>
</asp:ScriptManager>
<table border="0" cellpadding="0" cellspacing="0" width="853" align="center" class="bor_table">
<tr>
<td class="head"><asp:Label id="lblTitle" runat="Server"></asp:Label></td>
</tr>
<tr>
<td height="20"></td>
</tr>
<tr>
<td style="height: 42px">
<table border="0" cellpadding="0" cellspacing="0" width="650" align="center">
<tr>
<td class="lbl">Branch</td>
<td><asp:DropDownList id="cboBranch" runat="server" Width="200" CssClass="txtbox" TabIndex="5"></asp:DropDownList></td>
<td class="lbl"><asp:Label id="lblDateFrom" BorderStyle="none" runat="server">Date From</asp:Label></td>
<td><INPUT id="txtDtFrom" class="txtbox_date" type=text runat="server" readonly="readOnly" width="80px"/>&nbsp;<BUTTON id="btnDtFrom" class="btn" onclick="return btnDt_onclick()" type=reset causesvalidation="false">...</BUTTON></td>
<td class="lbl"><asp:Label id="lblDateTo" BorderStyle="none" runat="server">To</asp:Label></td>
<td><INPUT id="txtDtTo" class="txtbox_date" type=text runat="server" readonly="readOnly" width="80px"/>&nbsp;<BUTTON id="btnDtTo" class="btn" onclick="return btnDt_onclick()" type=reset causesvalidation="false">...</BUTTON></td>
</tr>
</table>
</td>
</tr>
<tr>
<td height="20"></td>
</tr>
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="200" align="center">
<tr>
<td class="hiddencol"><asp:Button id="btnGenerate"  OnClientClick="return fnValidate();" runat="server" CssClass="btn" Text="Generate" Width="60"></asp:Button></td>
<td><asp:Button id="btnSearch" OnClientClick="return fnValidate();" runat="server" CssClass="btn" Text="Search" Width="55"></asp:Button></td>
<td><asp:Button id="btnClear" runat="server"  CssClass="btn" Text="Clear" Width="55"></asp:Button></td>
</tr>
</table>
</td>
</tr>
<tr>
<td height="5"></td>
</tr>
<tr>
<td align="center">
    <asp:UpdatePanel id="pnlProgressImage" runat="server" UpdateMode="Conditional">
    <ContentTemplate>
        <asp:UpdateProgress id="udpMsg" runat="server">
        <ProgressTemplate>
            <span class="error_msg">Day Summary calculation inprogress...</span><IMG src="../images/Progress.gif" />&nbsp;
        </ProgressTemplate>
</asp:UpdateProgress> 
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="btnGenerate" EventName="Click"></asp:AsyncPostBackTrigger>
</Triggers></asp:UpdatePanel> 
</td>
</tr>
<tr>
<td align="center" style="height: 12px">
<asp:UpdatePanel id="pnllabel" runat="server" UpdateMode="Conditional">
<ContentTemplate>
<asp:Label id="lblerrmsg" runat="server" CssClass="error_msg"></asp:Label> 
</ContentTemplate> 
    <triggers>
<asp:AsyncPostBackTrigger ControlID="btnGenerate" EventName="Click"></asp:AsyncPostBackTrigger>
</triggers>
</asp:UpdatePanel> 
</td>
</tr>
<tr>
<td height="20"></td>
</tr>
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="853">
<tr>
<td width="100"></td>
<td><CR:CrystalReportViewer id="DaySummary" runat="server" AutoDataBind="true"  EnableDrillDown="false" HasDrillUpButton="false" ToolPanelView ="None" HasSearchButton="False" HasToggleGroupTreeButton="False" ></CR:CrystalReportViewer></td>
</tr>
</table>
</td> 
</tr>
<tr>
<td height="5"></td>
</tr>
</table>
<BR/>
</asp:Content>