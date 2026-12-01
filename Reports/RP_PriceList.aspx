<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_PriceList.aspx.vb" Inherits="Reports_RP_PriceList" title="Untitled Page" %>
<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx"  %>    
<%@ Register TagPrefix="usrctrl" TagName="AMDVC"	Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Header"	Src="~/Usr_Ctrl/UsrCtrk_ItemSearchQuery_Stock_Property.ascx"  %> 
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar-setup.js" type="text/javascript" ></script>
<script language='javascript' src="../js/calendar1.js" type="text/javascript" ></script>
<script language='javascript' src="../js/RP_DateCompare_Job.js" type="text/javascript" ></script>
<script language='javascript' src="../js/ideavalidation.js" type="text/javascript" ></script>
<script language='javascript' src="../js/RP_PriceList.js" type="text/javascript" ></script>
<script language='javascript' src="../js/UsrCtrlReport.js" type="text/javascript" ></script>
<br />
<asp:ScriptManager ID="ScriptManager1" EnablePartialRendering ="true" runat="server" >
<Services>
<asp:ServiceReference Path="../WebService/SearchList.asmx"></asp:ServiceReference>
</Services>
</asp:ScriptManager>
<table border="0" cellpadding="0" cellspacing="0" width="900" align="center" class="bor_table">
<tr>
<td class="head">Price List</td>
</tr>
<tr>
<td height="20">
<asp:HiddenField ID="hidCurrDt" runat="server" />
<asp:HiddenField ID="hidMechanic" runat="server" /> 
<asp:HiddenField id="Hid_postback" runat="server"></asp:HiddenField>
</td>
</tr>
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="600" align="left">
<tr> 

<td class="lbl" width="103">Date</td>
<td width="150">
<input id="txtDateFrom" runat="server" Class="txtbox_date" enabled="false" Width="81px" MaxLength="50" BorderWidth="1px" type="text" readonly="readOnly" />&nbsp<BUTTON  id="btnDate" type=reset causesvalidation="false" class="btn">...</BUTTON> 
</td>
<td class="lbl" width="143">Branch</td>
<td width="204"><asp:DropDownList runat="server" ID="cboBranch" CssClass="txtbox" Width="204" TabIndex="3"></asp:DropDownList></td>
</tr>
<tr>
<td height="15" colspan="4"></td>
</tr>
</table>
</td>
</tr>
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="800" class="bor_table" align="center">
<tr>
<td height="12" bgcolor="A0C6F7"></td>
</tr>
<tr>
<td align="center"><usrctrl:header id="GRID" runat="server"></usrctrl:header></td>
</tr>
</table>
</td>
</tr>
<tr>
<td height="20"></td>
</tr>
<tr>
<td colspan="4">
<table border="0" cellpadding="0" cellspacing="0" width="120" align="center">
<tr>
<td><asp:Button runat="server" ID="btnSearch" CssClass="btn" Text="Search" Width="55" TabIndex="9" OnClientClick="return fnDtValidate();"></asp:Button></td>
<td><asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear" Width="55" TabIndex="10"></asp:Button></td>
</tr> 
</table>
</td>
</tr>
<tr>
<td align="center"><asp:Label runat="server" ID="lblErrMsg" CssClass="error_msg"></asp:Label></td>
</tr>
<tr>
<td height="15" colspan="4"></td>
</tr>
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="853">
<tr>
<td width="70"></td>
<td><CR:CrystalReportViewer id="CRVPriceList"  HyperlinkTarget="_new" runat="server" AutoDataBind="true"  HasSearchButton="False" HasToggleGroupTreeButton="False" ToolPanelView="None" ></CR:CrystalReportViewer></td>
</tr>
</table>
</td>
</tr>
<tr>
<td height="20"></td>
</tr>
</table>
<br />	
</asp:Content>

