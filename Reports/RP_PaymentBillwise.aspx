<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_PaymentBillwise.aspx.vb" Inherits="Reports_RP_PaymentBillwise" title="Payable Billwise" %>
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
<script language ='javascript' src ="../js/RP_Receivable.js" type ="text/javascript" ></script>
<script language='javascript' src="../js/RP_TextListSearch.js" type="text/javascript" ></script>
<br/>
<asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat=server>
<services>
<asp:ServiceReference Path="~/webservice/SearchList.asmx"></asp:ServiceReference>
</services>
</asp:ScriptManager>        
<table border="0" cellpadding="0" cellspacing="0" width="800" align="center" class="bor_table">
<tr>
<td class="head">Payable Billwise Report</td>
</tr>
<tr>
<td height="20">
<asp:HiddenField ID="hidCurrDt" runat="server" />
<asp:HiddenField ID ="hid_validatereturn" runat ="server" />
<asp:HiddenField ID ="hid_WEFDate" runat ="server" />   
<asp:HiddenField ID="hidSupplier" runat ="server" />
<asp:HiddenField ID="hidSupplierID" runat ="server" /> 
</td>
</tr>
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="700" align="center">
<tr>
<td class="lbl">As On Date</td>
<td><input id="txtDateFrom" runat="server" Class="txtbox_date" enabled="false" Width="81px" MaxLength="50" BorderWidth="1px" type="text" readonly="readOnly" tabindex="1"/>&nbsp;<BUTTON class="btn" id="btndtfrm" type=reset causesvalidation="false" tabindex="2">...</BUTTON> </td>
<td class="lbl">Supplier</td>
<td><usrctrl:SearchList id="usrctrlSupplier"   runat="server" MaxLength="50" UsrCtrlWidth="289" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnSupplierSelected();" WebServiceName="SearchList" WebFunctionName="GetSuppData" UsrCtrlListWidth="294" TabIndex="3"></usrctrl:SearchList></td>
</tr>
<tr>
<td height="15" colspan="4"></td>
</tr>
</table>
</td>
</tr>
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="250" align="center" class="bor_table">
<tr>
<td height="10" colspan="2"></td>
</tr>
<tr>
<td class="lbl" width="70">Order By</td>
<td>
<asp:DropDownList id="cboOrderBy"  runat="server" CssClass="txtbox" TabIndex="4">   
<asp:ListItem Text ="Supplier" Value ="1"></asp:ListItem>
<asp:ListItem Text ="Bal Asc" Value ="2"></asp:ListItem> 
<asp:ListItem Text ="Bal Desc" Value ="3"></asp:ListItem> 
</asp:DropDownList></td>
</tr>
<tr>
<td height="10" colspan="2"></td>
</tr>
</table>
</td>
</tr>
<tr>
<td height="15"></td>
</tr>
<tr>
<td>
<table border="0" cellspacing="0" cellpadding="0" width="120" align="center">
<tr>
<td><asp:Button  ID="btnSearch" CssClass="btn" runat="server" Text="Search" OnClientClick ="fnDateComparePayment();"  Width="55" TabIndex="5"></asp:Button></td>
<td><asp:Button runat="server" CssClass="btn" ID="btnClear" Text="Clear" UseSubmitBehavior="False" Width="55" TabIndex="6"></asp:Button></td>
</tr>
</table>
</td>
</tr>
<tr>
<td height="5"></td>
</tr>
<tr>
<td align="center"><asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg"></asp:Label></td>
</tr>
<tr>
<td height="15"></td>
</tr>
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="800">
<tr>
<td>
<CR:CrystalReportViewer ID="crvPayment" runat="server" AutoDataBind="true" CssFilename="../../css/stylz_rept.css"  HasSearchButton="False"
HasToggleGroupTreeButton="False"  HyperlinkTarget="_blank"  ToolPanelView="None" /></td>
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