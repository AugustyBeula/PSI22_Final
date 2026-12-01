<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_TransLogReg.aspx.vb" Inherits="Reports_RP_TransLogReg" title="Transaction Log" %>
<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx"%>    
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar-setup.js" type="text/javascript" ></script>
<script language='javascript' src="../js/calendar1.js" type="text/javascript" ></script>
<script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript" ></script>
<script language='javascript' src="../js/ideavalidation.js" type="text/javascript" ></script>
<script language='javascript' src="../js/RP_ReportSearch.js" type="text/javascript" ></script>
<br />
<asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat=server>
<services>
<asp:ServiceReference Path="~/webservice/SearchList.asmx">
</asp:ServiceReference>
</services>
</asp:ScriptManager>        
<table border="0" cellpadding="0" cellspacing="0" width="800" align="center" class="bor_table">
<tr>
<td class="head">Transaction Log Report</td>
</tr>
<tr>
<td height="20">
<asp:HiddenField ID="hidCurrDt" runat="server" />
<asp:HiddenField ID ="hidExecname" runat ="server" />
<asp:HiddenField ID ="hidExec" runat ="server" />
<asp:HiddenField ID ="hidFormID" runat ="server" />
<asp:HiddenField ID ="hidForm" runat ="server" />
</td>
</tr>
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="800">
<tr>
<!--left-->
<td width="400" valign="top">
<table border="0" cellpadding="0" cellspacing="0" width="400">
<tr>
<td class="lbl">Date From</td>
<td><input id="txtDateFrom" runat="server" Width="90px" MaxLength="50" readonly="readonly" BorderWidth="1px" class="txtbox_date" type="text" tabindex="1"/>&nbsp;<BUTTON id="btndtfrm" type=reset causesvalidation="false" class="btn" tabindex="2">...</BUTTON></td>
<td class="lbl">To</td>
<td><input id="txtDateTo" runat="server" Width="90px" MaxLength="50" readonly="readonly" BorderWidth="1px" class="txtbox_date" type="text" tabindex="3" />&nbsp;<BUTTON id="btnreqdt" type=reset causesvalidation="false" class="btn" tabindex="4">...</BUTTON></td>
</tr>
<tr>
<td height="3" colspan="4"></td>
</tr>
<tr>
<td class="lbl">Transaction</td>
<td><usrctrl:SearchList id="usrctrlForm" runat="server" MaxLength="50" UsrCtrlWidth="100" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnFormSelected();" WebServiceName="SearchList" WebFunctionName="fnFormName" UsrCtrlListWidth="275" TabIndex="7"></usrctrl:SearchList></td>
<td class="lbl">Activity</td>
<td>
<asp:DropDownList ID="cboActivity" runat="server" CssClass="txtbox" TabIndex="8" Width="104">
<asp:ListItem Text ="All" Value ="0"></asp:ListItem>
<asp:ListItem Text ="ADD" Value ="1"></asp:ListItem>
<asp:ListItem Text ="UPDATE" Value ="2"></asp:ListItem>
<asp:ListItem Text ="DELETE" Value ="3"></asp:ListItem>
</asp:DropDownList>
</td>
</tr>
<tr>
<td height="2" colspan="4"></td>
</tr>
<tr>
<td class="lbl">Executive</td>
<td colspan="3"><usrctrl:SearchList id="usrctrlExec" runat="server" MaxLength="50" UsrCtrlWidth="286" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnExecutiveSelected();" WebServiceName="SearchList" WebFunctionName="fnBranchExecutiveName" UsrCtrlListWidth="280" TabIndex="9" ValidateJsFn ="fnBrExecutiveSelected();" ></usrctrl:SearchList></td>
</tr>

</table>
</td>
<!--end left-->
<!--right-->
<td width="400" valign="top">
<table border="0" cellpadding="0" cellspacing="0" width="400">
<tr>
<td class="lbl" width="100">V.No From</td>
<td width="110"><asp:TextBox runat="server" ID="txtVoucherFrom" CssClass="txtbox" TabIndex="5" Width="100"></asp:TextBox></td>
<td class="lbl" width="60">To</td>
<td width="146"><asp:TextBox runat="server" ID="txtVoucherTo" CssClass="txtbox" TabIndex="6" Width="100"></asp:TextBox></td>
</tr>
<tr>
<td height="6" colspan="4"></td>
</tr>
<tr>
<td></td>
<td class="error_msg">Ex:12/2008</td>
<td></td>
<td class="error_msg">Ex:12/2008</td>
</tr>
<tr>
<td height="11" colspan="4"></td>
</tr>
<tr>
<td class="lbl">Branch</td>
<td colspan="3"><asp:DropDownList ID="cboBranch" runat="server" CssClass="txtbox" TabIndex="10" Width="272" onchange="fnbrchange();"></asp:DropDownList></td>
</tr>
<tr>
<td height="5" colspan="4"></td>
</tr>
</table>
</td>
<!--end right-->
</tr>
</table>
</td>
</tr>
<tr>
<td height="15"></td>
</tr>
<tr>
<td align="center"><asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg"></asp:Label></td>
</tr>
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="120" align="center">
<tr>
<td><asp:Button id="btnSearch" runat="server" CssClass="btn" Text="Search" Width="55" TabIndex="11"></asp:Button></td>
<td><asp:Button runat="server" CssClass="btn" ID="btnClear" Text="Clear" UseSubmitBehavior="False" Width="55" TabIndex="12"></asp:Button></td>
</tr>
</table>
</td>
</tr>
<tr>
<td height="15"></td>
</tr>
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="800">
<tr>
<td width="100"></td>
<td><CR:CrystalReportViewer id="TransLog" runat="server" AutoDataBind="true"  HasSearchButton="False" HasToggleGroupTreeButton="False" CssFilename="../css/stylz_rept.css" EnableDrillDown="False" ToolPanelView="None" ></CR:CrystalReportViewer></td>
</tr>
</table>
</td>
</tr>
<tr>
<td height="15"></td>
</tr>
</table>
<br />
</asp:Content>
