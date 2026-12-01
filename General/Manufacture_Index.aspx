<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="Manufacture_Index.aspx.vb" Inherits="General_Manufacture_Index" title="Manufacture" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<br />
<table border="0" cellpadding="0" cellspacing="0" width="65%" align="center" class="bor_table" bgcolor="#ebf3fb">
<tr>
<td  bgcolor="#3c7eae" class="head" colspan="2">Manufacture</td>
</tr>
<tr>
<td height="20" colspan="2"></td>
</tr>
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="850" align="center"> 
<tr>
<td width="20"></td>
<!--left-->
<td width="232" valign="top">
<table border="0" cellpadding="0" cellspacing="0" width="232">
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
<td><a href="../Manufacture/TN_WorkOrder.aspx" class="lbl_index">Work Order</a></td>
</tr>
<tr>
<td height="10"></td>
</tr>
<tr>
<td><a href="../Manufacture/TN_JobCard.aspx" class="lbl_index">New Job Card</a></td>
</tr>
<tr>
<td height="10"></td>
</tr>
<tr>
<td><a href="../Manufacture/TN_MfgViewJobs.aspx" class="lbl_index">View Job Card</a></td>
</tr>
<tr>
<td height="10"></td>
</tr>
<tr>
<td><a href="../Manufacture/TN_Production_Issues.aspx" class="lbl_index">Production Issue</a></td>
</tr>
<tr>
<td height="10"></td>
</tr>
<tr>
<td><a href="../Manufacture/TN_ProductionEntry.aspx" class="lbl_index">Production Entry</a></td>
</tr>
<tr>
<td height="10"></td>
</tr>
<tr>
<td><a href="../Manufacture/TN_GoodsReceivedNote.aspx" class="lbl_index">Finished Goods Receipt</a></td>
</tr>
<tr>
<td height="10"></td>
</tr>
<tr>
<td><a href="../Manufacture/TN_Production_Return.aspx" class="lbl_index">Production Return</a></td>
</tr>
<tr>
<td height="10"></td>
</tr>
<tr>
<td><a href="../Manufacture/TN_Production_Expenses.aspx" class="lbl_index">Production Expenses</a></td>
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
<!--middle-->

<td width="232" valign="top">
<table border="0" cellpadding="0" cellspacing="0" width="232">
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
<td><a href="../Reports/RP_Manufacture_WorkOrder.aspx" class="lbl_index">Work Order Register</a></td>
</tr>
<tr>
<td height="10"></td>
</tr>
<tr>
<td><a href="../Reports/RP_Manufacture_JobCard.aspx" class="lbl_index">Job Card Register</a></td>
</tr>
<tr>
<td height="10"></td>
</tr>
<tr>
<td><a href="../Reports/RP_Manufacture_ProductionIssue.aspx" class="lbl_index">Production Issue Register</a></td>
</tr>
<tr>
<td height="10"></td>
</tr>
<tr>
<td><a href="../Reports/RP_Manufacture_ProductionEntry.aspx" class="lbl_index">Production Entry Register</a></td>
</tr>
<tr>
<td height="10"></td>
</tr>
<tr>
<td><a href="../Reports/RP_Manufacture_FinishedGoodsReceipt.aspx" class="lbl_index">Finished Goods Receipt Register</a></td>
</tr>
<tr>
<td height="10"></td>
</tr>
<tr>
<td><a href="../Reports/RP_Manufacture_ProductionReturn.aspx" class="lbl_index">Production Return Register</a></td>
</tr>
<tr>
<td height="10"></td>
</tr>
<tr>
<td><a href="../Reports/RP_Manufacture_ProductionExpenses.aspx" class="lbl_index">Production Expenses Register</a></td>
</tr>
<tr>
<td height="10"></td>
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
<!--end middle-->
<!--right-->
<td width="232" valign="top">
<table border="0" cellpadding="0" cellspacing="0" width="100%">
<tr>
<td><img src="../images/top_status.gif" /></td>
</tr>
<tr>
<td valign="top">
<table border="0" cellspacing="0" cellpadding="0" width="232">
<tr>
<td width="1" bgcolor="#437DAE"></td>
<td  bgcolor="#FFFFFF">
<table border="0" cellpadding="0" cellspacing="0" width="230">
<tr>
<td><a href="../Reports/RP_WorkOrderStatusReport.aspx" class="lbl_index">WorkOrder Status</a></td>
</tr>
<tr>
<td height="10"></td>
</tr>
<tr>
<td><a href="../Reports/RP_ProductionReport.aspx" class="lbl_index">Job Status 1</a></td>
</tr>
<tr>
<td height="10"></td>
</tr>
<tr>
<td><a href="../Reports/RP_JobCard_Status2.aspx" class="lbl_index">Job Status 2</a></td>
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
</table>
</td>

</tr>
<tr>
<td height="20"></td>
</tr>
</table>
<br />
</asp:Content>

