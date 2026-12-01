<%@ Page Language="VB" MasterPageFile ="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_ConsolidatedBill.aspx.vb" Inherits="Reports_RP_ConsolidatedBill" %>
<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>

<asp:Content ID="Content1"  ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar-setup.js" type="text/javascript" ></script>
<script language='javascript' src="../js/calendar1.js" type="text/javascript" ></script>
<script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript" ></script>
<script language='javascript' src="../js/ideavalidation.js" type="text/javascript" ></script>
<asp:HiddenField ID="hidCurrDt" runat="server" />
<br/>
<asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat=server>
        </asp:ScriptManager>        
        
<table border="0" cellpadding="0" cellspacing="0" width="85%" align="center" bgcolor="#ebf3fb" class="bor_table">
<tr>
<td class="head" bgcolor="#3c7eae" style="height: 20px">Consolidated Bill Statement </td>
</tr>
<tr>
<td height="20"></td>
</tr>
<tr>
<td align="center"><asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg"></asp:Label></td>
</tr>
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="70%" align="center">
<tr>
<td class="lbl">Date From</td>

<td style="width: 220px">
<input id="txtDateFrom" runat="server" Class="txtbox_date" enabled="false" Width="81px" MaxLength="50" BorderWidth="1px" type="text" readonly="readOnly" />&nbsp;

<BUTTON id="btndtfrm" type=reset causesvalidation="false" class="btn">...</BUTTON> 
</td>
<td class="lbl">Date To</td>  
<td>    
<input id="txtDateTo" runat="server" BorderWidth="1px" MaxLength="50" Width="81px" enabled="false" Class="txtbox_date" type ="text" readonly="readOnly">&nbsp;

<BUTTON id="btnreqdt" type=reset causesvalidation="false" class="btn">...</BUTTON> 
        
</td> 
</tr>



<tr>
<td height="15" colspan="4"></td>
</tr>
<tr>
<td colspan="4" align="center"><asp:Button  ID="btnSearch" CssClass="btn" runat="server" Text="Search" ></asp:Button>&nbsp;<asp:Button runat="server" CssClass="btn" ID="btnClear" Text="Clear" UseSubmitBehavior="False"></asp:Button>
</td>
</tr>
<tr>
<td height="15" colspan="4"></td>
</tr>
</table>
</td>
</tr>
<!---Report-->


<tr>
<td colspan="3">
  <table  cellpadding="0" cellspacing="0" width="100%" border="0" align=center>
        <tr>
            <td width="120px"> </td>
            <td align="left">
            
                <ContentTemplate>
<CR:CrystalReportViewer id="CRVConsolidatedBill" runat="server"  EnableDrillDown="False" AutoDataBind="true" ToolPanelView ="None"  HasSearchButton="False" HasToggleGroupTreeButton="False" CssFilename="../css/stylz_rept.css"></CR:CrystalReportViewer> 
</ContentTemplate>
           </td>
        </tr>
    </table>            
</td>   
</tr>


<!--End Report-->
</table>
<br/>
</asp:Content>

