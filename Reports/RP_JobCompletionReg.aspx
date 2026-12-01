<%@ Page Language="VB" MasterPageFile ="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_JobCompletionReg.aspx.vb" Inherits="Reports_RP_JobCompletionReg" Title = "Job Completion Register" %>
<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx"  %>    
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar-setup.js" type="text/javascript" ></script>
<script language='javascript' src="../js/calendar1.js" type="text/javascript" ></script>
<script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript" ></script>
<script language='javascript' src="../js/ideavalidation.js" type="text/javascript" ></script>
<script language='javascript' src="../js/RP_TextListSearch.js" type="text/javascript" ></script>
<br />
<asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat=server>
<services>
<asp:ServiceReference Path="~/webservice/SearchList.asmx">
</asp:ServiceReference>
</services>
</asp:ScriptManager>
<table border="0" cellpadding="0" cellspacing="0" width="853" class="bor_table" align="center"> 
<tr>
<td class="head">Job Completion Register</td>
</tr>
<tr>
<td height="20">
<asp:HiddenField ID="hidCurrDt" runat="server" />
<asp:HiddenField ID="hidCustomer" runat ="server" /> 
</td>
</tr>
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="500" align="center">
<tr>
<td class="lbl">Date From</td>
<td>
<input id="txtDateFrom" runat="server" Class="txtbox_date" enabled="false" Width="81px" MaxLength="50" BorderWidth="1px" type="text" readonly="readOnly" tabindex="1"/>&nbsp;<BUTTON id="btndtfrm" type=reset causesvalidation="false" class="btn" tabindex="2">...</BUTTON>
</td>
<td class="lbl">To</td>
<td>
<input id="txtDateTo" runat="server" BorderWidth="1px" MaxLength="50" Width="81px" enabled="false" Class="txtbox_date" type ="text" readonly="readOnly" tabindex="3">&nbsp;<BUTTON id="btndtto" type=reset causesvalidation="false" class="btn" tabindex="4">...</BUTTON> 
</td>
</tr>
<tr>
<td height="3" colspan="4"></td>
</tr>
<tr>
<td class="lbl">Customer</td>
<td colspan="3" width="360">
<table border="0" cellpadding="0" cellspacing="0" width="400">
<tr>
<td width="358"><usrctrl:SearchList id="usrctrlCustomer" UsrCtrlListWidth="450" runat="server" MaxLength="50" UsrCtrlWidth="349" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnCustomerSelected();" WebServiceName="SearchList" WebFunctionName="GetCustData" TabIndex="5"></usrctrl:SearchList></td>
<td><INPUT id="btnCustSearch" class="btn" tabIndex=0 onclick="fnCustomerSearch(1);" type=button value="..." runat="server" /></td>
</tr>
</table>
</td>
</tr>
<tr>
<td height="2" colspan="4"></td>
</tr>
<tr>
<td class="lbl">Job No</td>
<td><asp:TextBox ID="txtJNo" runat="server" CssClass="txtbox" Width="100" TabIndex="6"></asp:TextBox></td>
<td class="lbl">Job Status</td>
<td>
<asp:DropDownList runat="server" ID="cboStatus" CssClass="txtbox" Width="104" TabIndex="7">
<asp:ListItem Value="-1">Select</asp:ListItem>
<asp:ListItem Value="0">Inprocess</asp:ListItem>
<asp:ListItem Value="1">Completed</asp:ListItem>
<asp:ListItem Value="2">Cancelled</asp:ListItem>
</asp:DropDownList>
</td>
</tr>
<tr>
<td height="4" colspan="3"></td>
</tr>
<tr>
<td></td>
<td class="lbl_chk" colspan="3"><span style="font-weight:bold; color:Red;">Ex:123/2009</span></td>
</tr>
<tr>
<td height="15" colspan="4"></td>
</tr>
<tr>
<td colspan="4">
<table border="0" cellpadding="0" cellspacing="0" width="120" align="center">
<tr>
<td><asp:Button runat="server" ID="btnSearch" CssClass="btn" Text="Search" Width="55" TabIndex="8"></asp:Button></td>
<td><asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear" Width="55" TabIndex="9"></asp:Button></td>
</tr> 
</table>
</td>
</tr>
<tr>
<td height="15" colspan="4"></td>
</tr>
</table>
</td>
</tr>
<tr>
<td align="center"><asp:Label runat="server" ID="lblErrMsg" CssClass="error_msg"></asp:Label></td>
</tr>
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="853">
<tr>
<td width="100"></td>
<td><CR:CrystalReportViewer id="CRVJobCompletionReg" runat="server" AutoDataBind="true"  HasSearchButton="False" HasToggleGroupTreeButton="False" CssFilename="../css/stylz_rept.css" ToolPanelView="None" ></CR:CrystalReportViewer></td>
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

