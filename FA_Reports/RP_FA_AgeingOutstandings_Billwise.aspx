<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_FA_AgeingOutstandings_Billwise.aspx.vb" Inherits="FA_Reports_RP_FA_AgeingOutstandings_Billwise" title="FA - Ageing Outstandings Billwise" %>
<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar-setup.js" type="text/javascript" ></script>
<script language='javascript' src="../js/calendar1.js" type="text/javascript" ></script>
<script language='javascript' src="../js/ideavalidation.js" type="text/javascript" ></script>
<script language='javascript' src="../js/FARepAgeingOutstandings_Billwise.js" type="text/javascript" ></script>
<br />
<asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
<Services>
<asp:ServiceReference Path="~/webservice/FARepSearchList.asmx"></asp:ServiceReference>
</Services>
</asp:ScriptManager> 
<table border="0" cellpadding="0" cellspacing="0" width="780" align="center" class="bor_table">
<tr>
<td class="head">FA -Ageing Outstandings Billwise</td>
</tr>
<tr>
<td height="20">
<asp:HiddenField ID="hidFinStartDate" runat="server" />
<asp:HiddenField ID="hidFinEndDate" runat="server" />
<asp:HiddenField ID="hidLedger" runat="server"/>
<asp:HiddenField ID="hidLedgerID" runat="server"/>
</td>
</tr>
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="500" align="center">
<tr>
<td class="lbl" width="80">As on Date</td>
<td width="130"><input id="txtDate" runat="server" Class="txtbox_date" enabled="false" MaxLength="50" BorderWidth="1px" type="text" readonly="readOnly" tabindex="1"/>&nbsp;<BUTTON id="btndate" type=reset causesvalidation="false" class="btn" tabindex="2">...</BUTTON></td>
<td class="lbl" width="50">Branch</td>
<td width="240"><asp:DropDownList ID="cboBranch" runat="server" CssClass="txtbox" Width="160" TabIndex="3">
<asp:ListItem Text="All" Value="-1"></asp:ListItem>
</asp:DropDownList></td>
</tr>
<tr>
<td height="4" colspan="4"></td>
</tr>
<tr>
<td class="lbl">Outstandings</td>
<td><asp:DropDownList ID="cboOutstandings" runat="server" CssClass="txtbox" Width="104" TabIndex="4">
<asp:ListItem Text="Receivable" Value="1"></asp:ListItem>
<asp:ListItem Text="Payable" Value="2"></asp:ListItem>
</asp:DropDownList></td>
<td class="lbl">Show?</td>
<td><asp:DropDownList ID="cboShow" runat="server" CssClass="txtbox" Width="160" TabIndex="5" AutoPostBack="True">
<asp:ListItem Text="All" Value="-1"></asp:ListItem>
<asp:ListItem Text="Receivable Parties" Value="4"></asp:ListItem>
<asp:ListItem Text="Payable Parties" Value="3"></asp:ListItem>
</asp:DropDownList></td>
</tr>
<tr>
<td height="5" colspan="4"></td>
</tr>
<tr>
<td colspan="4">
<asp:UpdatePanel ID="pnlLedgerGroup" runat="Server" UpdateMode="Conditional">
<contenttemplate>
<table border="0" cellpadding="0" cellspacing="0" width="500">
<tr>
<td class="lbl" width="80">Ledger Group</td>
<td width="420">
<asp:DropDownList id="cboLedgerGroup" tabIndex=6 runat="server" Width="344" CssClass="txtbox" onchange="cboLedgerGroup_Click();">
<asp:ListItem Text="All" Value="-1"></asp:ListItem>
</asp:DropDownList> 
</td>
</tr>
<tr>
<td height="5" colspan="4"></td>
</tr>
<tr>
<td class="lbl" width="80">Ledger</td>
<td wpdth="420">
<%--<usrctrl:SearchList id="usrctrlLedger" tabIndex=7 runat="server" MaxLength="50" UsrCtrlWidth="339" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnLedgerSelected();" WebServiceName="FARepSearchList" WebFunctionName="GetAgainstLedgerList" ValidateJsFn="fnValidateLedger();" TextOnChangeJSFn="fnLedgerChanged();" UsrCtrlListWidth="261"></usrctrl:SearchList>--%>
<asp:TextBox ID="txtLedgerName" Runat="Server" CssClass="txtbox" Width="339" MaxLength="50"></asp:TextBox>
</td>
</tr>
</table>
</contenttemplate>
<triggers>
<asp:AsyncPostBackTrigger ControlID="cboShow" EventName="SelectedIndexChanged"></asp:AsyncPostBackTrigger>
</triggers>
</asp:UpdatePanel>
</td>
</tr>
</table>
</td>
</tr>
<tr>
<td height="15"></td>
</tr>
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="190" align="center" class="bor_table">
<tr>
<td height="7" colspan="2"></td>
</tr>
<tr>
<td class="lbl">Order By</td>
<td><asp:DropDownList ID="cboOrderBy" runat="server" CssClass="txtbox" Width="110" TabIndex="8">
<asp:ListItem Text="Name" Value="1"></asp:ListItem>
<asp:ListItem Text="Amount ASC" Value="2"></asp:ListItem>
<asp:ListItem Text="Amount DESC" Value="3"></asp:ListItem>
</asp:DropDownList></td> 
</tr>
<tr>
<td height="7" colspan="2"></td>
</tr>
</table>
</td>
</tr>
<tr>
<td height="15"></td>
</tr>
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="120" align="center">
<tr>
<td><asp:Button ID="btnSearch" OnClientClick="return fnValidate();" runat="server" Text="Search" CssClass="btn" Width="55" TabIndex="9"/></td>
<td><asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn" Width="55" TabIndex="10"/></td>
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
<table border="0" cellpadding="0" cellspacing="0" width="780">
<tr>
<td width="40"></td>
<td><CR:CrystalReportViewer ID="crvOutstandingsNew" runat="server" AutoDataBind="true"  HasGotoPageButton="False" HasSearchButton="False" HasToggleGroupTreeButton="False" HyperlinkTarget="_blank"/></td>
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

