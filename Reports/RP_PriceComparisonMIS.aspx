<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="RP_PriceComparisonMIS.aspx.vb" Inherits="Reports_RP_PriceComparisonMIS" title="Price Comparison Report" %>
<%@ Register Assembly="System.Web.Extensions" Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="Header"	Src="~/usr_ctrl/UsrCtrk_ItemSearchQuery.ascx"%>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<br />
<asp:ScriptManager id="SM_PriceComparisonMIS" runat="server">
<services>
<asp:ServiceReference Path="..\WebService\SearchList.asmx"></asp:ServiceReference>
</services>
</asp:ScriptManager>
<table border="0" cellpadding="0" cellspacing="0" width="75%" bgcolor="#ebf3fb" class="bor_table" align="center">
<tr>
<td bgcolor="#3c7eae" colspan="4" class="head" style="height: 20px">Price Comparison Report</td>
</tr>
<tr>
<td height="20" colspan="4"></td>
</tr>
<tr>
<td height="25" colspan="4" align=center>
<asp:Label ID="lblerrmsg" runat="server"></asp:Label></td>
</tr>
<!--Report-->
<tr>
<td colspan="4">
<CR:CrystalReportViewer ID="PriceComparisonReportViewer" runat="server" AutoDataBind="true" 
                      CssFilename="../css/stylz_rept.css"  HasSearchButton="False"
                    HasToggleGroupTreeButton="False" ToolPanelView="None" />
                    </td>
</tr>
<!--End Report -->
<tr>
<td height="10" colspan="4">
</td>
</tr>
</table>
<br />
</asp:Content>

