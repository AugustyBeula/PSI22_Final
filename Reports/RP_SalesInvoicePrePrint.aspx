<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_SalesInvoicePrePrint.aspx.vb" Inherits="Reports_RP_SalesInvoicePrePrint" title="Sales Invoice PrePrint" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
   <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar-setup.js" type="text/javascript" ></script>
<script language='javascript' src="../js/calendar1.js" type="text/javascript" ></script>
<script language='javascript' src="../js/RP_AdhocStock.js" type="text/javascript" ></script>
<script language='javascript' src="../js/ideavalidation.js" type="text/javascript" ></script>
<asp:HiddenField ID="hidCurrDt" runat="server" />
<br/>
<asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat=server>
        </asp:ScriptManager>        
        
   <table border="0" cellpadding="0" cellspacing="0" width="85%" align="center" bgcolor="#ebf3fb" class="bor_table">
<tr>
<td class="head" bgcolor="#3c7eae" style="height: 20px">
    Sales Invoice </td>
</tr>
<tr>
<td height="20"></td>
</tr>
<tr>
<td align="center"><asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg"></asp:Label></td>
</tr>



<tr>
<td colspan="3">
  <table  cellpadding="0" cellspacing="0" width="100%" border="0" align=center>
        <tr>
            <td width="120px"> </td>
            <td align="left">
            
                <CR:CrystalReportViewer ID="crvSalesInvoicePrePrint" runat="server" AutoDataBind="true"
                    CssFilename="../css/stylz_rept.css"  HasSearchButton="False"
                    HasToggleGroupTreeButton="False" ToolPanelView="None" />
           </td>
        </tr>
    </table>            
</td>   
</tr>
<!--End Report-->
</table>
<br />
</asp:Content>

