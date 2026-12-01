<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_JobCardNewPrint.aspx.vb" Inherits="Reports_RP_JobCardNewPrint" title="Untitled Page" %>
<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script language='javascript' src="../js/ideavalidation.js" type="text/javascript" ></script>
  <script language='javascript' src="../js/RP_StagePopupwindow1.js" type="text/javascript"></script>
<table border="0" cellpadding="0" cellspacing="0" height ="150px" width="200px" align="center" bgcolor="#ebf3fb" class="bor_table">
 
<tr>
<td class="head" bgcolor="#3c7eae" style="height: 20px"> Job Card Print </td>
</tr>
<tr>
<td><asp:HiddenField id="hidStageId" runat="server"></asp:HiddenField>
<asp:HiddenField id="hid_Stage" runat="server"></asp:HiddenField></td>
</tr>
<tr>
<td height="20"></td>
</tr>
<tr>
<td align ="center" >
<table >
<tr>
<td colspan="3">
<table  cellpadding="0" cellspacing="0" width="100%" border="0" align=center>
<tr>
<td align="left"><CR:CrystalReportViewer ID="crvJobCard" runat="server" AutoDataBind="true" CssFilename="../css/stylz_rept.css"  HasSearchButton="False" HasToggleGroupTreeButton="False" ToolPanelView="None"  />
</td>
</tr>
</table>            
</td>   
</tr>
<tr>
<td align="center"><asp:Label ID="lblErrMsg" runat="server" ></asp:Label></td>
</tr>
</table>
</td> 
</tr> 
</table> 

</asp:Content>

