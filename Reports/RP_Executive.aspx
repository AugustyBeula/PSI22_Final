<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="RP_Executive.aspx.vb" Inherits="Reports_RP_Executive" title="Executive Report" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<br />
<table border="0" cellpadding="0" cellspacing="0" width="75%" bgcolor="#EBF3FB" class="bor_table" align="center">
<tr>
<td bgcolor="#3C7EAE" colspan="4" class="head">Executive Report</td>
</tr>
<tr>
<td height="20" colspan="4"></td>
</tr>
<tr>
<td class="lbl" width="20%">Executive Name</td>
<td width="7%"><asp:TextBox runat="server" ID="txtExecutiveName" CssClass="txtbox"></asp:TextBox></td>
<td class="lbl" width="7%">Status</td>
<td width="25%"><asp:DropDownList runat="server" ID="cboStatus" CssClass="txtbox">
<asp:ListItem Value="-1">All</asp:ListItem>
<asp:ListItem Value="1">Active</asp:ListItem>
<asp:ListItem Value="0">InActive</asp:ListItem>
</asp:DropDownList></td>
</tr>
<tr>
<td height="10" colspan="4"></td>
</tr>
<tr>
<td class="lbl">Department</td>
<td><asp:DropDownList runat="server" ID="cboDepartment" CssClass="txtbox"></asp:DropDownList></td>
<td class="lbl">Branch</td>
<td><asp:DropDownList runat="server" ID="cboBranch" CssClass="txtbox"></asp:DropDownList></td>
</tr>
<tr>
<td height="10" colspan="4"></td>
</tr>
<tr>
<td class="lbl" style="height: 19px">Type</td>
<td style="height: 19px"><asp:DropDownList runat="server" ID="cboType" CssClass="txtbox">
<asp:ListItem Value ="-1">All</asp:ListItem>
<asp:ListItem Value ="1">Working</asp:ListItem>
<asp:ListItem Value ="0">Discountinued</asp:ListItem>
</asp:DropDownList></td>
</tr>
<tr>
<td height="20" colspan="4"></td>
</tr>
<tr>
<td colspan="4" align="center"><asp:Button runat="server" ID="btnSearch" CssClass="btn" Text="Search"></asp:Button>&nbsp;<asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear"></asp:Button></td>
</tr>
<tr>
<td height="25" colspan="4" align ="center" >
    <asp:Label ID="lblerrmsg" runat="server"></asp:Label></td>
</tr>
<!--Report-->
<tr>
<td colspan="4"><CR:CrystalReportViewer ID="ExecutiveReportViewer" runat="server" AutoDataBind="true" HasToggleGroupTreeButton="false" ToolPanelView="None"/></td>
</tr>
<!--End Report-->
<tr>
<td height="10" colspan="4"></td>
</tr>
</table>
<br />
</asp:Content>

