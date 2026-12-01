<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_Machine_Receipt_Reg.aspx.vb" Inherits="Reports_RP_Machine_Receipt_Reg" title="Machine Receipt Register" %>
<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar-setup.js" type="text/javascript" ></script>
<script language='javascript' src="../js/calendar1.js" type="text/javascript" ></script>
<script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript" ></script>
<script language='javascript' src="../js/ideavalidation.js" type="text/javascript" ></script>
<script language='javascript' src="../js/RP_MachineReceiptReg.js?v=1.1" type="text/javascript" ></script>

<asp:HiddenField ID="hidCurrDt" runat="server" />
<asp:HiddenField ID="hidCustomer" runat="server" />
<asp:HiddenField ID="hidMachine" runat="server" />
<asp:HiddenField ID="hidAssessor" runat="server" />
<asp:HiddenField ID="hidDtFrom" runat="server" />    
<asp:HiddenField ID="hidDtTo" runat="server" />  

<br />
<asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat=server>
 <services>
   <asp:ServiceReference Path="~/WebService/SearchList.asmx"></asp:ServiceReference>
   <asp:ServiceReference Path="~/WebService/MachineReceiptRegService.asmx"></asp:ServiceReference>
 </services>
</asp:ScriptManager>
<table border="0" cellpadding="0" cellspacing="0" width="85%" class="bor_table"  align="center" bgcolor="#ebf3fb">
<tr>
<td class="head" bgcolor="#3c7eae">Machine Receipt Register</td>
</tr>
<tr>
<td height="20" ></td>
</tr>
<tr>
<td style="height: 296px">
<table border="0" cellpadding="0" cellspacing="0" width="100%">
<tr>
<td align="center"><asp:Label runat="server" ID="lblErrMsg" CssClass="error_msg"></asp:Label></td>
</tr>
<tr>
<td class="lbl" width="20%">Customer</td>
<td width="30%">
<%--<asp:TextBox ID="txtCustomer" runat="server" CssClass="txtbox_big"></asp:TextBox>--%>
<usrctrl:SearchList id="usrctrlCustomer" runat="server" WebServiceName="SearchList" WebFunctionName="fnCustomers" ItemSelectedJsFn="fnCustSelected();" DelayTime="250" ListHeight="75" MaxLength="50" UsrCtrlWidth="230"></usrctrl:SearchList>
</td>
<td class="lbl" width="20%">Machine</td>
<td width="30%">
<%--<asp:DropDownList ID="cboMachine" runat="server" CssClass="txtbox"></asp:DropDownList>--%>
<usrctrl:SearchList id="usrctrlMachine" runat="server" WebServiceName="MachineReceiptRegService" WebFunctionName="fnMachines" ItemSelectedJsFn="fnMachineSelected();" DelayTime="250" ListHeight="75" MaxLength="50" UsrCtrlWidth="230"></usrctrl:SearchList>
</td>
</tr>
<tr>
<td colspan="4" height="5"></td>
</tr>
<tr>
<td class="lbl" width="20%">V.No From</td>
<td width="30%"><asp:TextBox ID="txtVNoFrom" runat="server" CssClass="txtbox"></asp:TextBox></td>
<td class="lbl" width="20%">V.No To</td>
<td width="30%"><asp:TextBox ID="txtVNoTo" runat="server" CssClass="txtbox"></asp:TextBox></td>
</tr>
<tr>
<td colspan="4" height="5"></td>
</tr>
<tr>
<td class="lbl">Voucher Date From</td>

<td style="width: 220px">
<input id="txtDateFrom" runat="server" Class="txtbox_date" enabled="false" Width="81px" MaxLength="50" BorderWidth="1px" type="text" readonly="readOnly" style="width: 88px" />&nbsp

<BUTTON style="WIDTH: 21px; HEIGHT: 17px" id="btndtfrm" type=reset causesvalidation="false" class="btn">...</BUTTON> 
</td>
<td class="lbl">Voucher Date To</td>  
<td>    
<input id="txtDateTo" runat="server" BorderWidth="1px" MaxLength="50" Width="81px" enabled="false" Class="txtbox_date" type ="text" readonly="readOnly" style="width: 88px">&nbsp

<BUTTON style="WIDTH: 21px; HEIGHT: 17px" id="btndtto" type=reset causesvalidation="false" class="btn">...</BUTTON> 
        
</td> 

</tr>
<tr>
<td colspan="4" height="5"></td>
</tr>
<tr>
<td class="lbl">Due Date From</td>
<td>
<input id="txtDueDate" runat="server" Width="81px" MaxLength="50" BorderWidth="1px" cssclass="txtbox_date" type="text" style="width: 88px" class="txtbox_date" readonly="readOnly" />&nbsp

<BUTTON id="btnDueDate" class="btn" type=reset causesvalidation="false">...</BUTTON> 
        </td>
		<td class="lbl">Due Date To</td>
<td colspan="3">
<input id="txtDueDateTo" runat="server" Width="81px" MaxLength="50" BorderWidth="1px" cssclass="txtbox_date" type="text" style="width: 88px" class="txtbox_date" readonly="readOnly" />&nbsp

<BUTTON id="btnDueDateTo" class="btn" type=reset causesvalidation="false">...</BUTTON> 
        </td>
</tr>
<tr>

<tr>
<td colspan="4" height="5"></td>
</tr>

<tr>
<td class="lbl" width="20%" style="height: 13px">Assessor</td>
<td width="30%" style="height: 13px">
<%--<asp:DropDownList ID="cboAssessor" runat="server" CssClass="txtbox"></asp:DropDownList>--%>
<usrctrl:SearchList id="usrctrlAssessor" runat="server" WebServiceName="MachineReceiptRegService" WebFunctionName="fnAssessor" ItemSelectedJsFn="fnAsseSelected();" DelayTime="250" ListHeight="75" MaxLength="50" UsrCtrlWidth="230"></usrctrl:SearchList>
</td>
<td class="lbl" width="20%" style="height: 13px">Job Type</td>
<td width="30%" style="height: 13px"><asp:DropDownList ID="cboJobType" runat="server" CssClass="txtbox">
    <asp:ListItem Value="-1">ALL</asp:ListItem>
    <asp:ListItem Value="0">NEW</asp:ListItem>
    <asp:ListItem Value="1">REWORK</asp:ListItem>
</asp:DropDownList></td>
</tr>
<tr>
<td colspan="4" style="height: 7px"></td>
</tr>
<tr>
<td class="lbl">Order By</td>
<td><asp:DropDownList ID="cboOrderBy" runat="server" CssClass="txtbox">
    <asp:ListItem Value="0">Voucher No</asp:ListItem>
    <asp:ListItem Value="1">Voucher Date</asp:ListItem>
    <asp:ListItem Value="2">Customer</asp:ListItem>
</asp:DropDownList></td>
<td>&nbsp;</td>
<td><asp:CheckBox ID="chkReportType" runat="server" CssClass ="lbl_chk" Text="Detailed" x Checked="True"/>
</td>
</tr>
<tr>
<td colspan="4" height="15"></td>
</tr>
<tr>
<td colspan="4" align="center"><asp:Button runat="server" ID="btnSearch" CssClass="btn" Text="Search"></asp:Button>&nbsp;<asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear"></asp:Button></td>
</tr>
<tr>
<td colspan="4" style="height: 30px"></td>
</tr>
</table>
</td>
<tr>
<td align="center">
<tr>
<td colspan="3">
  <table  cellpadding="0" cellspacing="0" width="100%" border="0" align=center>
        <tr>
            <td width="120px"> </td>
            <td align="left">                            
<CR:CrystalReportViewer id="CRVMRReg" runat="server" AutoDataBind="true"  HasSearchButton="False" HasToggleGroupTreeButton="False" CssFilename="../css/stylz_rept.css" EnableDrillDown="False" ToolPanelView="None"></CR:CrystalReportViewer>
           </td>
        </tr>
    </table>            
</td>   
</tr>
</td>
</tr>
<tr>
<td  height="15"></td>
</tr>
</table>
<br />
</asp:Content>

