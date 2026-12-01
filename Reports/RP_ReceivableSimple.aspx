<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_ReceivableSimple.aspx.vb" Inherits="Reports_RP_ReceivableSimple" title="Receivable Simple" %>
<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar-setup.js" type="text/javascript" ></script>
<script language='javascript' src="../js/calendar1.js" type="text/javascript" ></script>
<script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript" ></script>
<script language='javascript' src="../js/ideavalidation.js" type="text/javascript" ></script>
<script language ='javascript' src ="../js/RP_Receivable.js" type ="text/javascript" ></script>
<asp:HiddenField ID="hidCurrDt" runat="server" />
<br/>
<asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat=server>
        </asp:ScriptManager>        
  <asp:HiddenField ID ="hid_WEFDate" runat ="server" />      
<table border="0" cellpadding="0" cellspacing="0" width="85%" align="center" bgcolor="#ebf3fb" class="bor_table">
<tr>
<td class="head" bgcolor="#3c7eae" colspan="4">Receivables Simple Report</td>
</tr>
<tr>
<td height="20" colspan="4">
<asp:HiddenField ID ="hid_validatereturn" runat ="server" />
</td>
</tr>
<tr>
<td class="lbl">As On Date</td>
<td>
<input id="txtDateFrom" runat="server" Class="txtbox_date" enabled="false" Width="81px" MaxLength="50" BorderWidth="1px" type="text" readonly="readOnly" />&nbsp
<BUTTON style="WIDTH: 21px; HEIGHT: 17px" id="btndtfrm" type=reset causesvalidation="false">...</BUTTON> 
</td>
<td class="lbl">Order By</td>
<td>
<asp:DropDownList id="cboOrderBy"  runat="server" CssClass="txtbox" TabIndex="5">   
<asp:ListItem Text ="Customer" Value ="1"></asp:ListItem>
<asp:ListItem Text ="Bal Asc" Value ="2"></asp:ListItem> 
<asp:ListItem Text ="Bal Desc" Value ="3"></asp:ListItem> 

</asp:DropDownList></td>
</tr>
<tr>
<td align="center" colspan="4"><asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg"></asp:Label></td>
</tr>

<tr>
<td colspan="4">
<table border="0" cellpadding="0" cellspacing="0" width="600" align="center">
<tr>
<td height="5"></td>
</tr>
<tr>
<td align="center" style="height: 19px"><asp:Button  ID="btnSearch" CssClass="btn" runat="server" Text="Search" OnClientClick ="fnDateCompare();" ></asp:Button>&nbsp;<asp:Button runat="server" CssClass="btn" ID="btnClear" Text="Clear" UseSubmitBehavior="False"></asp:Button>
</td>
</tr>
<tr>
<td height="15"></td>
</tr>
</table>
</td>
</tr>
<!---Report-->
<tr align ="center" >
<td colspan ="4">
  <table  cellpadding="0" cellspacing="0"  border="0">
        <tr>
            <td width="120"> </td>
            <td align="left">
            
                <CR:CrystalReportViewer ID="ReceivableSimple" runat="server" AutoDataBind="true"
                    CssFilename="../../css/stylz_rept.css"  HasSearchButton="False"
                    HasToggleGroupTreeButton="False"  HyperlinkTarget="_blank" ToolPanelView="None"/>
<%--                    <asp:HyperLink runat ="server" Text ="Customer Name" NavigateUrl ="~/Reports/RP_ReceivablesBillwise.aspx">
                   <a href ="RP_ReceivablesBillwise.aspx">Customer Name</a>
                   </asp:HyperLink>--%>
                                <%--<a href="javascript:window.open('RP_ReceivableBillWise.aspx'):" accesskey ="ReceivableSimple">Customer Name</a>--%>
                    
           </td>
        </tr>
    </table>            
</td>   
</tr>
<!--End Report-->
</table>
<br />
</asp:Content>

