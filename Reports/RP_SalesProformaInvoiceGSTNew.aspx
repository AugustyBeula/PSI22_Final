<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="RP_SalesProformaInvoiceGSTNew.aspx.vb" Inherits="Reports_RP_SalesProformaInvoiceGSTNew" title="Untitled Page" %>
<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script language="javascript" type="text/javascript">
</script>
 <%--<script language='JavaScript' src="../js/RP_Hide.js"  type='text/javascript' ></script>
   --%>
    
<br />
<table border="0" cellpadding="0" cellspacing="0" width="75%" bgcolor="#ebf3fb" class="bor_table" align="center" id="TABLE1" >
<tr>
<td bgcolor="#3c7eae" colspan="4" class="head" style="height: 20px">
    Proforma Invoice Printing</td>
</tr>
<tr>
<td colspan="4" style="height: 20px"></td>
</tr>

<tr>
<td height="25" colspan="4" align=center>
    <asp:Label ID="lblerrmsg" runat="server"></asp:Label></td>
</tr>
<!--Report-->
<tr>
<td colspan="4" style="height: 54px"><CR:CrystalReportViewer ID="crvSalesInvoice" runat="server" AutoDataBind="true"  HasGotoPageButton="False" HasSearchButton="False" HasToggleGroupTreeButton="False" ToolPanelView="None"/>
</td>
</tr>
<!--End Report-->
<tr>
<td height="10" colspan="4">
    </td>
</tr>
</table>
<br />
</asp:Content>

