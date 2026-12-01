<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_PendingJobsReg.aspx.vb" Inherits="Reports_RP_PendingJobsReg" title="Pending Jobs Register" %>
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
<asp:HiddenField ID="hidCurrDt" runat="server" />
<br />
<asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
<services>
<asp:ServiceReference Path="~/webservice/SearchList.asmx">
</asp:ServiceReference>
</services>
</asp:ScriptManager>
<asp:HiddenField ID="hidCustomer" runat ="server" /> 
<table border="0" cellpadding="0" cellspacing="0" width="853" class="bor_table" align="center">
<tr>
<td class="head"> Pending Jobs Register</td>
</tr>
<tr>
<td height="20"></td>
</tr>
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="500" align="center">
<tr>
<td class="lbl">As On Date</td>
<td colspan="3">
<input id="txtAsOn" runat="server" BorderWidth="1px" MaxLength="50" enabled="false" Class="txtbox_date" type ="text" readonly="readOnly" style="width: 88px" tabindex="1">&nbsp;<BUTTON id="btndtto" type=reset causesvalidation="false" tabindex="2" class="btn">...</BUTTON> 
</td>
</tr>
<tr>
<td height="3" colspan="3"></td>
</tr>
<tr>
<td class="lbl">Customer</td>
<td colspan="3" width="360">
<table border="0" cellpadding="0" cellspacing="0" width="400">
<tr>
<td width="357"><usrctrl:SearchList id="usrctrlCustomer" UsrCtrlListWidth="450" runat="server" MaxLength="50" UsrCtrlWidth="349" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnCustomerSelected();" WebServiceName="SearchList" WebFunctionName="GetCustData" TabIndex="3"></usrctrl:SearchList></td>
<td><INPUT id="btnCustSearch" class="btn" tabIndex=0 onclick="fnCustomerSearch(1);" type=button value="..." runat="server" /></td>
</tr>
</table>
</td>
</tr>
<tr>
<td height="2" colspan="3"></td>
</tr>
<tr>
<td class="lbl">Job No</td>
<td><asp:TextBox ID="txtJNo" runat="server" CssClass="txtbox" Width="88" TabIndex="4"></asp:TextBox></td>
<td class="lbl">Status</td>
<td>
<asp:DropDownList runat="server" ID="cboStatus" CssClass="txtbox" Width="165" TabIndex="5">
<asp:ListItem Value="-1">Select</asp:ListItem>
<asp:ListItem Value="0">InProcess</asp:ListItem>
<asp:ListItem Value="1">Completed(UnDelivered)</asp:ListItem>
<asp:ListItem Value="2">Cancelled(UnDelivered)</asp:ListItem>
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
<td height="15" colspan="3"></td>
</tr>
<tr>
<td colspan="5">
<table border="0" cellpadding="0" cellspacing="0" width="120" align="center">
<tr>
<td><asp:Button runat="server" ID="btnSearch" CssClass="btn" Text="Search" Width="55" TabIndex="6"></asp:Button></td>
<td><asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear" Width="55" TabIndex="7"></asp:Button></td>
</tr> 
</table>
</td>
</tr>
<tr>
<td height="15" colspan="5"></td>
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
<td><CR:CrystalReportViewer id="CRVPendingJobReg" runat="server" AutoDataBind="true"  HasSearchButton="False" HasToggleGroupTreeButton="False" CssFilename="../css/stylz_rept.css" ToolPanelView="None" ></CR:CrystalReportViewer></td>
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


