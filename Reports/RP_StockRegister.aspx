<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master"    AutoEventWireup="false" CodeFile="RP_StockRegister.aspx.vb" Inherits="Reports_RP_StockRegister" title=""  %>
<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="Header"	Src="~/Usr_Ctrl/UsrCtrk_ItemSearchQuery_Stock_Property.ascx" %> 
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script language='JavaScript' src="../js/RP_OpeningS.js" type='text/javascript'></script>
<script language='JavaScript' src="../js/UsrCtrl.js"  type='text/javascript'></script>
<script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar-setup.js" type="text/javascript" ></script>
<script language='javascript' src="../js/UsrCtrlReport.js" type="text/javascript" ></script>
<br/>
<asp:ScriptManager id="SM_OpeningStock" runat="server">
<services>
<asp:ServiceReference Path="../webservice/RP_OpeningStockService.asmx"></asp:ServiceReference>
<asp:ServiceReference Path="../WebService/SearchList.asmx"></asp:ServiceReference>
</services>
</asp:ScriptManager>
<table border="0" cellpadding="0" cellspacing="0" align="center" width="900" class="bor_table">
<tr>
<td class="head" colspan="2"><asp:Label id="lblTitle" runat="Server"></asp:Label></td>
</tr>
<tr>
<td height="20" colspan="2">
<asp:HiddenField id="Hid_postback" runat="server"></asp:HiddenField> 
<asp:HiddenField ID="hid_usrctrlProperty" runat="Server" />
</td>
</tr>
<tr>
<td width="20"></td>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="880" align="left">
<tr>
<!--left-->
<td width="380" valign="top">
<table border="0" cellpadding="0" cellspacing="0" width="380">
<tr>
<td class="lbl">Date From</td>
<td><INPUT id="txtDtFrom" class="txtbox_date" type=text runat="server" readonly="readOnly" width="80px" tabindex="1"/>&nbsp;<BUTTON id="btnDtFrom" class="btn" onclick="return btnDt_onclick()" type=reset causesvalidation="false" tabindex="2">...</BUTTON></td>
<td class="lbl">To</td>
<td><INPUT id="txtDtTo" class="txtbox_date" type=text runat="server" readonly="readOnly" width="80px" tabindex="3"/>&nbsp;<BUTTON id="btnDtTo" class="btn" onclick="return btnDt_onclick()" type=reset causesvalidation="false" tabindex="4">...</BUTTON></td>
</tr>
<tr>
<td height="5" colspan="4"></td>
</tr>
<tr>
<td class="lbl">Qty</td>
<td>
<asp:DropDownList id="cboQty" tabIndex=7 runat="server" CssClass="txtbox" Width="103">
<asp:ListItem Selected="True" Value="-1">All</asp:ListItem>
<asp:ListItem Value="1">=0</asp:ListItem>
<asp:ListItem Value="2"><>0</asp:ListItem>
<asp:ListItem Value="3">>0</asp:ListItem>
<asp:ListItem Value="4"><0</asp:ListItem>
</asp:DropDownList>
</td>

<td class="lbl">Status</td>
<td><asp:UpdatePanel id="upl_ItemStatus" runat= "server" UpdateMode="Conditional">
<ContentTemplate>
<asp:DropDownList id="cboIsActive" tabIndex=4 runat="server" CssClass="txtbox" Width="80">
<asp:ListItem Selected="True" Value="-1">All</asp:ListItem>
<asp:ListItem Value="1">Active</asp:ListItem>
<asp:ListItem Value="0">InActive</asp:ListItem>
</asp:DropDownList>
</ContentTemplate>
</asp:UpdatePanel></td>

</tr>
<tr>
<td height="20" colspan="4"></td>
</tr>
</table>
</td>
<!--left-->
<!--right-->
<td valign="top" width="500">
<table border="0" cellpadding="0" cellspacing="0" width="500">
<tr>
<td class="lbl">Branch</td>
<td><asp:DropDownList id="cboBranch" runat="server" Width="175" CssClass="txtbox" TabIndex="5"></asp:DropDownList></td>
<td class="lbl">Stock Point</td>
<td><asp:DropDownList id="cboStockPoint" runat="server" CssClass="txtbox" TabIndex="6" Width="195"></asp:DropDownList></td>
</tr>
<tr>
<td height="20" colspan="4"></td>
</tr>
</table>
</td>
<!--right-->
</tr>
<tr>
<td colspan="3" align="center">
<table border="0" cellpadding="0" cellspacing="0" width="800" class="bor_table">
<tr>
<td bgcolor="#9dc7f6" height="10"></td>
</tr>
<tr>
<td><usrctrl:header id="GRID" runat="server"></usrctrl:header></td>
</tr>
</table>
</td>
</tr>
<tr>
<td height="20" colspan="3"></td>
</tr>
<tr>
<td colspan="3">
<table border="0" cellpadding="0" cellspacing="0" width="500" class="bor_table" align="center">
<tr>
<td height="10" colspan="3"></td>
<td width="1" bgColor="#3c7eae"></td>
<td></td>
</tr>
<tr>
<td width="20"></td>
<td class="lbl">Order By</td>
<td>
<asp:RadioButton id="optPartNumber" runat="server" CssClass="lbl_chk" text="Part Number" GroupName="optOrderBy" TabIndex="13"></asp:RadioButton> 
<asp:RadioButton id="optName" runat="server" CssClass="lbl_chk" text="Name" GroupName="optOrderBy" TabIndex="14"></asp:RadioButton> 
</td>
<td width="1" bgColor="#3c7eae"></td>
<td width="10"></td>
<td>
<asp:UpdatePanel id="UP_OptBR" runat="server" UpdateMode="Conditional">
<ContentTemplate>
<asp:RadioButton id="optConsolidated" runat="server" CssClass="lbl_chk" GroupName="optReport" text="Consolidated" TabIndex="15"></asp:RadioButton> 
<asp:RadioButton id="optDetailed" runat="server" CssClass="lbl_chk" GroupName="optReport" text="Detailed" TabIndex="16"></asp:RadioButton> 
</ContentTemplate>
<triggers>
<asp:AsyncPostBackTrigger ControlID="cboBranch" EventName="SelectedIndexChanged"></asp:AsyncPostBackTrigger>
</triggers>
</asp:UpdatePanel>
</td>
</tr>
<tr>
<td height="10" colspan="3"></td>
<td width="1" bgColor="#3c7eae"></td>
<td></td>
</tr>
</table>
</td>
</tr>
<tr>
<td height="20" colspan="3"></td>
</tr>
<tr>
<td colspan="3">
<table border="0" cellpadding="0" cellspacing="0" width="120" align="center">
<tr>
<td><asp:Button id="btnSearch" OnClientClick="return fnDtValidateSR();" runat="server" CssClass="btn" Text="Search" Width="55" TabIndex="17"></asp:Button></td>
<td><asp:Button id="btnClear" runat="server"  CssClass="btn" Text="Clear" Width="55" TabIndex="18"></asp:Button></td>
</tr>
</table>
</td>
</tr>
<tr>
<td colspan="3"></td>
</tr>
<tr>
<td align="center" colspan="3"><asp:Label id="lblerrmsg" runat="server" CssClass="error_msg"></asp:Label></td>
</tr>
</table>
</td>
</tr>
<tr>
<td colspan="2">
<table border="0" cellpadding="0" cellspacing="0" width="900">
<tr>
<td width="80"></td>
<td><CR:CrystalReportViewer id="StockRegister" runat="server" HyperlinkTarget="_new" AutoDataBind="true"  EnableDrillDown="False" HasDrillUpButton="False" HasSearchButton="False" HasToggleGroupTreeButton="False" ToolPanelView="None"  ></CR:CrystalReportViewer></td>
</tr>
</table>
</td>
</tr>
<tr>
<td height="20" colspan="2"></td>
</tr>
</table>
<BR/>
</asp:Content>