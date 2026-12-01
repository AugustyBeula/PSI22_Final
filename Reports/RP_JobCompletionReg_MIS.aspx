<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_JobCompletionReg_MIS.aspx.vb" Inherits="Reports_RP_JobCompletionReg_MIS" title="Job Completion Register" %>
<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx"  %>    
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar-setup.js" type="text/javascript" ></script>
<script language='javascript' src="../js/calendar1.js" type="text/javascript" ></script>
<script language='javascript' src="../js/RP_DateCompare_Job.js" type="text/javascript" ></script>
<script language='javascript' src="../js/ideavalidation.js" type="text/javascript" ></script>
<script language='javascript' src="../js/RP_JobAllocation_Comp.js" type="text/javascript" ></script>
<br />
<asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat=server>
<services>
<asp:ServiceReference Path="../webservice/SearchList.asmx">
</asp:ServiceReference>
</services>
</asp:ScriptManager>
<table border="0" cellpadding="0" cellspacing="0" width="853" class="bor_table" align="center"> 
<tr>
<td class="head">Work Allocation and Completion Chart</td>
</tr>
<tr>
<td height="20">
<asp:HiddenField ID="hidCurrDt" runat="server" />
<asp:HiddenField ID="hidMechanic" runat ="server" /> 
</td>
</tr>
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="550" align="center">
<tr>
<td class="lbl">Date</td>
<td>
<input id="txtDateFrom" runat="server" Class="txtbox_date" enabled="false" Width="81px" MaxLength="50" BorderWidth="1px" type="text" readonly="readOnly" tabindex="1"/>&nbsp;<BUTTON id="btndtfrm" type=reset causesvalidation="false" class="btn" tabindex="2">...</BUTTON>
</td>
<td class="lbl">Mechanic Name</td>
<td><usrctrl:SearchList id="usrctrlCustomer" UsrCtrlListWidth="450" runat="server" MaxLength="50" UsrCtrlWidth="249" ListHeight="150" DelayTime="250" ItemSelectedJsFn="fnMechanicSelected();" WebServiceName="SearchList" WebFunctionName="GetMechanicData" TabIndex="3"></usrctrl:SearchList></td>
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
<td><asp:Button runat="server" ID="btnSearch" CssClass="btn" Text="Search" Width="55" TabIndex="4"></asp:Button></td>
<td><asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear" Width="55" TabIndex="5"></asp:Button></td>
</tr> 
</table>
</td>
</tr>
<tr>
<td height="15" colspan="4"></td>
</tr>
<tr>
<td align="center"><asp:Label runat="server" ID="lblErrMsg" CssClass="error_msg"></asp:Label></td>
</tr>
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="853">
<tr>
<td width="100"></td>
<td><CR:CrystalReportViewer id="CRVJobCompletionReg1" runat="server" AutoDataBind="true"  HasSearchButton="False" HasToggleGroupTreeButton="False" CssFilename="../css/stylz_rept.css" ToolPanelView="None" ></CR:CrystalReportViewer></td>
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

