<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="Maintenance_Index.aspx.vb" Inherits="Maintenance_Maintenance_Index" title="Maintenance" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<br />
<table border="0" cellpadding="0" cellspacing="0" width="75%" align="center" class="bor_table" bgcolor="#ebf3fb">
<tr>
<td  bgcolor="#3c7eae" class="head" colspan="2">Maintenance</td>
</tr>
<tr>
<td height="50" colspan="2"></td>
</tr>
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="75%" align="center"> 
<tr>
<!--left-->
<td width="50%" valign="top">
<table border="0" cellpadding="0" cellspacing="0" width="100%">
<tr>
<td><img src="../images/top_transaction.gif" /></td>
</tr>
<tr>
<td valign="top">
<table border="0" cellspacing="0" cellpadding="0" width="232">
<tr>
<td width="1" bgcolor="#437DAE"></td>
<td  bgcolor="#FFFFFF">
<table border="0" cellpadding="0" cellspacing="0" width="230">
<tr>
<td><a href="../Maintenance/Opening_StockFinal.aspx" class="lbl_index">Opening Stock</a></td>
</tr>
<tr>
<td height="10"></td>
</tr>
<tr>
<td><a href="../Maintenance/Item_Pricing_Final.aspx" class="lbl_index">Item Pricing(Branch)</a></td>
</tr>
<tr>
<td height="10"></td>
</tr>
<tr>
<td><a href="../Maintenance/Item_Pricing_Final.aspx?BranchCommon=1" class="lbl_index">Item Pricing(Common)</a></td>
</tr>
<tr>
<td height="10"></td>
</tr>
<tr>
<td><a href="../Maintenance/ItemPricing_Bulk.aspx" class="lbl_index">Item Pricing(Bulk)</a></td>
</tr>
<tr>
<td height="10"></td>
</tr>
<tr>
<td><a href="../Maintenance/TN_CustomerItemRate.aspx" class="lbl_index">Customer Item Rate</a></td>
</tr>
</table>
</td>
<td width="1" bgcolor="#437DAE"></td>
</tr>
</table>
</td>
</tr>
<tr>
<td><img src="../images/bottom1.png" /></td>
</tr>
</table>
</td>
<!--end left-->
<!--right-->
<td width="50%" valign="top">
<table border="0" cellpadding="0" cellspacing="0" width="100%">
<tr>
<td><img src="../images/top_reports.gif" /></td>
</tr>
<tr>
<td valign="top">
<table border="0" cellspacing="0" cellpadding="0" width="232">
<tr>
<td width="1" bgcolor="#437DAE"></td>
<td  bgcolor="#FFFFFF">
<table border="0" cellpadding="0" cellspacing="0" width="230">
<tr>
<td><a href="../Reports/RP_OPeningStockStatement.aspx?RepType=OPSTOCK" class="lbl_index">Opening Stock Register</a></td>
</tr>
<tr>
<td height="10"></td>
</tr>
<tr>
<td><a href="../General/pageunderconstruction.aspx" class="lbl_index">Item Pricing Branch Register</a></td>
</tr>
<tr>
<td height="10"></td>
</tr>
<tr>
<td><a href="../General/pageunderconstruction.aspx" class="lbl_index">Item Pricing Common Register</a></td>
</tr>
<tr>
<td height="10"></td>
</tr>
<tr>
<td><a href="../General/pageunderconstruction.aspx" class="lbl_index">Customer Item Rate Register</a></td>
</tr>
<tr>
<td height="10"></td>
</tr>
<tr>
<td><a href="../Reports/RP_PriceComparisonMIS.aspx" class="lbl_index">Price Comparison Report</a></td>
</tr>
<tr>
<td height="10"></td>
</tr>
<tr>
<td><a href="../Reports/RP_PriceList.aspx" class="lbl_index">Price List</a></td>
</tr>

<tr>
<td height="10"></td>
</tr>
<tr>
<td><a href="../Reports/RP_CommonItemPricing.aspx" class="lbl_index">Common Price List</a></td>
</tr>
<tr>
<td height="10"></td>
</tr>
<tr>
<td><a href="../Reports/RP_ExecutiveTarget_Report.aspx" class="lbl_index">Executives Target</a></td>
</tr>
</table>
</td>
<td width="1" bgcolor="#437DAE"></td>
</tr>
</table>
</td>
</tr>
<tr>
<td><img src="../images/bottom1.png" /></td>
</tr>
</table>
</td>
<!--end right-->
</tr>
<tr>
<td height="50"></td>
</tr>
</table>
</td>
</tr>
</table>
<br />
</asp:Content>

