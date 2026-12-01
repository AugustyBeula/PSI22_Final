<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_StockTransitInward.aspx.vb" Inherits="Reports_RP_StockTransitInward" title="Stock In -Transit(Inward)" %>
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
<script language='javascript' src="../js/RP_ReportValidate.js" type="text/javascript" ></script>

<br />
<asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat=server>
<services>
<asp:ServiceReference Path="~/WebService/SearchList.asmx"></asp:ServiceReference>
</services>
</asp:ScriptManager>
<table border="0" cellpadding="0" cellspacing="0" width="800" class="bor_table" align="center">
<tr>
<td class="head">Stock In-Transit (Inward) Report</td>
</tr>
<tr>
<td height="20">
<asp:HiddenField ID="hidCurrDt" runat="server" />
<asp:HiddenField ID="hidSupplier" runat ="server" />
<asp:HiddenField ID ="hidItem" runat ="server"/>
<asp:HiddenField ID="hidPartNumber" runat ="server"/>
<asp:HiddenField ID ="hidItemId" runat ="server" />
</td>
</tr>
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="700" align="center">
<tr>
<td class="lbl">From Branch</td>
<td>
<asp:DropDownList ID="cboFromBranch" runat="server" CssClass="txtbox" TabIndex="1" Width="200"></asp:DropDownList></td>
<td class="lbl">To Branch</td>
<td><asp:DropDownList ID="cboToBranch" runat="server" CssClass="txtbox" TabIndex="2" Width="200"></asp:DropDownList></td>
</tr>
</table> 
</td>
</tr>
<tr>
<td height="20"></td>
</tr>
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="120" align="center">
<tr>
<td><asp:Button runat="server" ID="btnSearch" CssClass="btn" Text="Search" Width="55" TabIndex="3" OnClientClick="return fnbranchvalidate();"></asp:Button></td>
<td><asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear" Width="55" TabIndex="4"></asp:Button></td>
</tr>
</table>
</td>
</tr>
<tr>
<td height="15"></td>
</tr>
<tr>
<td align="center"><asp:Label runat="server" ID="lblErrMsg" CssClass="error_msg"></asp:Label></td>
</tr>
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="853">
<tr>
<td width="50"></td>
<td><CR:CrystalReportViewer id="StockTransit" runat="server" AutoDataBind="true"  HasSearchButton="False" HasToggleGroupTreeButton="False" CssFilename="../css/stylz_rept.css" ToolPanelView="None" ></CR:CrystalReportViewer>
</td>
</tr>
</table>
</td>
</tr>
<tr>
<td height="20" colspan="4"></td>
</tr>
</table>
<br />
</asp:Content>

