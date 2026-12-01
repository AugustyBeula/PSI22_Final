<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_FA_Costcentre.aspx.vb" Inherits="FA_Reports_RP_FA_Costcentre" title="CostCentre Report" %>
<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar-setup.js" type="text/javascript" ></script>
<script language='javascript' src="../js/calendar1.js" type="text/javascript" ></script>
<script language='javascript' src="../js/ideavalidation.js" type="text/javascript" ></script>
<script language='javascript' src="../js/RepFACostCentre.js" type="text/javascript" ></script>
<br />
<asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
<Services>
    <asp:ServiceReference Path="~/webservice/SearchList.asmx"></asp:ServiceReference>
</Services>
</asp:ScriptManager> 
<table border="0" cellpadding="0" cellspacing="0" width="853" class="bor_table" align="center">
<tr>
<td class="head">CostCentre Report</td>
</tr>
<tr>
<td height="20">
<asp:HiddenField ID="hidFinStartDate" runat="server" />
<asp:HiddenField ID="hidFinEndDate" runat="server" />
<asp:HiddenField ID="hidCostCentreID" runat="server" /> 
<asp:HiddenField ID="hidCostCentre" runat="server" />
</td>
</tr>
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="560" align="center">
<tr>
<td class="lbl">As on Date</td>
<td><input id="txtDate" runat="server" Class="txtbox_date" enabled="false" MaxLength="50" BorderWidth="1px" type="text" readonly="readOnly" tabindex="1"/>&nbsp;<BUTTON id="btndtfrm" type=reset causesvalidation="false" class="btn" tabindex="2">...</BUTTON></td>
<td class="lbl">Branch</td>
<td>
<asp:DropDownList ID="cboBranch" runat="server" CssClass="txtbox" Width="200" TabIndex="3">
<asp:ListItem Text="All" Value="-1"></asp:ListItem>
</asp:DropDownList>
</td>
</tr>
<tr>
<td height="20" colspan="4"></td>
</tr>
<tr>
<td class="lbl">CostCentre</td>
<td colspan="2">
<usrctrl:SearchList id="UsrCtrlCostCentre" runat="server" WebFunctionName="GetCostCentreSearchWOGroup" WebServiceName="SearchList" ItemSelectedJsFn="fnCostCentreselected();" DelayTime="250" ListHeight="170" MaxLength="50" UsrCtrlWidth="275"></usrctrl:SearchList>
</td>
</tr>

<tr>
<td height="20" colspan="4"></td>
</tr>
<tr>
<td colspan="4">
<table border="0" cellpadding="0" cellspacing="0" width="500" align="center" class="bor_table">
<tr>
<td height="7" colspan="2"></td>
<td width="1" bgcolor="#3c7eae"></td>
<td colspan="2"></td>
<td width="1" bgcolor="#3c7eae"></td>
<td colspan="2"></td>
<td width="1" bgcolor="#3c7eae"></td>
<td></td>
</tr>
<tr>
<td width="5"></td>
<td><asp:CheckBox ID="chkHideZeroValues" runat="server" Text="Hide Zero Values"  TabIndex="4" CssClass="lbl_chk"/></td>
<td width="1" bgcolor="#3c7eae"></td>
<td width="5"></td>
<td><asp:CheckBox ID="chkRepOpBalance" runat="server" Text="Report Opening Balance"  TabIndex="5" CssClass="lbl_chk"/></td>
<td width="1" bgcolor="#3c7eae"></td>
<td width="5"></td>
<td><asp:CheckBox ID="chkDetailed" runat="server" Text="Detailed" CssClass="lbl_chk" TabIndex="6"/></td>
<td width="1" bgcolor="#3c7eae"></td>
</tr>
<tr>
<td height="7" colspan="2"></td>
<td width="1" bgcolor="#3c7eae"></td>
<td colspan="2"></td>
<td width="1" bgcolor="#3c7eae"></td>
<td colspan="2"></td>
<td width="1" bgcolor="#3c7eae"></td>
<td></td>
</tr>
</table>
</td> 
</tr>
<tr>
<td height="20" colspan="4"></td>
</tr>
</table>
</td>
</tr>
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="120" align="center">
<tr>
<td><asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn" Width="55" TabIndex="7"/></td>
<td><asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn" Width="55" TabIndex="8"/></td>
</tr>
</table>
</td>
</tr>
<tr>
<td height="15"></td>
</tr>
<tr>
<td align="center"><asp:Label ID="lblerrmsg" runat="server" CssClass="error_msg"></asp:Label></td>
</tr>
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="800">
<tr>
<td width="60"></td>
<td><CR:CrystalReportViewer ID="crvBalanceSheet" runat="server" AutoDataBind="true"  HasGotoPageButton="False" HasSearchButton="False" HasToggleGroupTreeButton="False" HyperlinkTarget="_blank"/></td>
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
