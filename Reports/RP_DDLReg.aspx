<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_DDLReg.aspx.vb" Inherits="Reports_RP_DDLReg" title="DDL Master Report" %>
<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register Src="../Usr_Ctrl/ItemPropertyDDLS.ascx" TagName="ItemPropertyDDLS" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<br />
<script language='javascript' type='text/javascript' src="../js/RP_DDL.js"></script>
<script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar-setup.js" type="text/javascript" ></script>
<script language='javascript' src="../js/RP_Date_RequestHandler.js"  type="text/javascript"></script>
<script language='javascript' src="../js/RP_DDL.js"  type="text/javascript"></script>

<asp:ScriptManager id="ScriptManager1" runat="server">
</asp:ScriptManager>

<table border="0" cellpadding="0" cellspacing="0" width="800" class="bor_table" align="center">
<tr>
<td class="head">DDL Master Report</td>
</tr>
<tr>
<td height="20">
<asp:HiddenField ID ="hid_pg" runat ="server" />
<asp:HiddenField ID ="hid_PName" runat ="server" />
<asp:HiddenField ID ="hid_valueruturn" runat ="server" />
</td>
</tr>
<tr>
<td>
<asp:updatepanel id="pnlPropertyGroup" runat="server" >
<ContentTemplate>
<table border="0" cellpadding="0" cellspacing="0" width="600" align="center">
<tr>
<td>

<table border="0" cellpadding="0" cellspacing="0" width="600">
<tr>
<td class="lbl">Property Group</td>
<td><asp:DropDownList runat="server" ID="cboPGroup" onchange="fnGroupSelect();" CssClass="txtbox" TabIndex="1" Width="180"></asp:DropDownList></td>
<td class="lbl">Property Name</td>
<td><asp:UpdatePanel id="pnlPropertyName" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="False">
<ContentTemplate>
<asp:DropDownList id="cboPName" tabIndex=2 runat="server" Width="180" CssClass="txtbox" >
<%--<asp:ListItem Value="-1">Select</asp:ListItem>
--%></asp:DropDownList> 
</ContentTemplate>
    <triggers>
<asp:AsyncPostBackTrigger ControlID="cboPGroup" EventName="SelectedIndexChanged"></asp:AsyncPostBackTrigger>
</triggers>
</asp:UpdatePanel>
</td>
</tr>
</table>
</td>
</tr>
</table>
</ContentTemplate>
</asp:updatepanel>
</td>
</tr>
<tr>
<td height="15"></td>
</tr>
<tr>
<td colspan="4">
<table border="0" cellpadding="0" cellspacing="0" width="120" align="center">
<tr>
<td><asp:Button runat="server" ID="btnSearch" CssClass="btn" Text="Search"  Width="55" TabIndex="3"></asp:Button></td>
<td><asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear"   Width="55" TabIndex="4"></asp:Button></td>
</tr>
</table>
</td>
</tr>
<tr>
<td align="center"><asp:Label runat="server" ID="lblErrMsg" CssClass="error_msg"></asp:Label></td>
</tr>
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="800">
<tr>
<td width="50"></td>
<td><CR:CrystalReportViewer ID="CRVDDL" runat="server" HasSearchButton ="False" HasToggleGroupTreeButton ="False"  AutoDataBind="true"  ToolPanelView="None"/></td>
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

