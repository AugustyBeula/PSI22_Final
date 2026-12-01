<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="RP_StockPoint.aspx.vb" Inherits="Reports_RP_StockPoint" title="Stock Point Report" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<br />
<table border="0" cellpadding="0" cellspacing="0" width="75%" bgcolor="#EBF3FB" class="bor_table" align="center">
<tr>
<td bgcolor="#3C7EAE" colspan="4" class="head">Stock Point Report</td>
</tr>
<tr>
<td height="20" colspan="4"></td>
</tr>
<tr>
<td class="lbl" width="20%" style="height: 23px">Stock Point</td>
<td width="7%" style="height: 23px"><asp:TextBox runat="server" ID="txtStockPoint" CssClass="txtbox"></asp:TextBox></td>
<td class="lbl" width="7%" style="height: 23px">Status</td>
<td width="25%" style="height: 23px">


<asp:DropDownList runat="server" ID="cboStatus" CssClass="txtbox">


<asp:ListItem Value="-1">All</asp:ListItem>
              <asp:ListItem Value="1">Active</asp:ListItem>
            <asp:ListItem Value="0">InActive</asp:ListItem>

</asp:DropDownList></td>
</tr>
<tr>
<td height="10" colspan="4"></td>
</tr>
<tr>
<td class="lbl">Branch</td>
<td><asp:DropDownList runat="server" ID="cboBranch" CssClass="txtbox"></asp:DropDownList></td>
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
<td colspan="4"><CR:CrystalReportViewer ID="StockPointReportViewer" runat="server" AutoDataBind="true"  HasToggleGroupTreeButton="false" ToolPanelView="None"/>
</td>
</tr>
<!--End Report-->
<tr>
<td height="10" colspan="4"></td>
</tr>
</table>
<br />
</asp:Content>

