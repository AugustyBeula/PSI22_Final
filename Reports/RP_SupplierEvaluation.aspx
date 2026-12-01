<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="RP_SupplierEvaluation.aspx.vb" Inherits="Reports_RP_SupplierEvaluation" title="Untitled Page" %>
<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script language="javascript" type="text/javascript">
</script>
<br />
<table border="0" cellpadding="0" cellspacing="0" width="75px" class="bor_table" align="center">
<tr>
<td style="height: 20px">
</td>
</tr>
<tr>
<td class="head">Supplier Evaluation Form </td>
</tr>
<tr>
<td height="25" align="center">
    <asp:Label ID="lblerrmsg" runat="server" CssClass="error_msg"></asp:Label>
</td>
</tr>


<!--Report-->
<tr>
<td align ="center">
<table cellpadding="0" cellspacing="0" border="0">
<tr>
<td align="left">
    <CR:CrystalReportViewer ID="crvSupplierEvaluation" runat="server" AutoDataBind="true"  HasGotoPageButton="False" HasSearchButton="False" HasToggleGroupTreeButton="False" ToolPanelView="None" />
</td>
</tr>
<!--End Report-->
</table>
</td>
</tr>
<tr>
<td height="10">
    </td>
</tr>
</table>

</asp:Content>

