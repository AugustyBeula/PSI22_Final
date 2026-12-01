<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_ProformaInvoiceReg.aspx.vb" Inherits="Reports_RP_ProformaInvoiceReg" title="Proforma Invoice Register Report" %>
<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar-setup.js" type="text/javascript" ></script>
<script language='javascript' src="../js/calendar1.js" type="text/javascript" ></script>
<%--<script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript" ></script>--%>
<script language='javascript' src="../js/ideavalidation.js" type="text/javascript" ></script>
<%--<script language="javascript" src="../js/RP_ProformaInvoiceReg.js" type="text/javascript"></script>--%>
<asp:HiddenField ID="hidCurrDt" runat="server" />
 <asp:HiddenField ID="hidFinStartDate" runat="server" />
 <asp:HiddenField ID="hidDefaultEndDate" runat="server" />
 <asp:HiddenField ID="hidFinEndDate" runat="server" />
 <asp:HiddenField ID="hidFromDte" runat="server" />
<asp:HiddenField ID="hidToDte" runat="server" />
<script language="javascript" src="../js/ProformainvolddateNo.js" type="text/javascript"></script>

<br/>
<asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
 <services>
             <asp:ServiceReference Path="~/webservice/SearchList.asmx">
             </asp:ServiceReference>
        </services>
        </asp:ScriptManager>        
        
<table border="0" cellpadding="0" cellspacing="0" width="85%" align="center" bgcolor="#ebf3fb" class="bor_table">
<tr>
<td class="head" bgcolor="#3c7eae" style="height: 20px">
    Proforma Invoice Register Reports</td>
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
<td class="lbl">Customer</td>
<td style="width: 220px">
                            <usrctrl:SearchList ID="usrctrlCustomer" runat="server"  ValidateJsFn="fnCustomerValidate();"
                                WebServiceName="SearchList" WebFunctionName="fnCustomers" ItemSelectedJsFn="fnCustSelected();"
                                DelayTime="250" ListHeight="75" MaxLength="50" UsrCtrlWidth="230"></usrctrl:SearchList>
                            <asp:HiddenField ID="hidCustomer" runat="server" />
                            <%-- <asp:TextBox ID="txtCustomer" runat="server" CssClass="txtbox"></asp:TextBox>--%>
                        </td>

<td class="lbl">Status</td>
<td  style="height: 23px" colspan="3"><asp:DropDownList runat="server" ID="cboStatus" CssClass="txtbox">
<asp:ListItem Value="-1">All</asp:ListItem>
              <asp:ListItem Value="1">Active</asp:ListItem>
            <asp:ListItem Value="0">InActive</asp:ListItem>
</asp:DropDownList></td>

</tr>
<tr>
<td height="5" colspan="4"></td>
</tr>

<tr>
<td class="lbl">Voucher Date From</td>

<td style="width: 220px">
<input id="txtDateFrom" runat="server" Class="txtbox_date" enabled="false" Width="81px" MaxLength="50" BorderWidth="1px" type="text" readonly="readOnly" />&nbsp

<BUTTON style="WIDTH: 21px; HEIGHT: 17px" id="btndtfrm" type=reset causesvalidation="false" class="btn">...</BUTTON> 
</td>
<td class="lbl">Voucher Date To</td>  
<td>    
<input id="txtDateTo" runat="server" BorderWidth="1px" MaxLength="50" Width="81px" enabled="false" Class="txtbox_date" type ="text" readonly="readOnly">&nbsp

<BUTTON style="WIDTH: 21px; HEIGHT: 17px" id="btnreqdt" type=reset causesvalidation="false" class="btn">...</BUTTON> 
        
</td> 
</tr>
<tr>
<td height="5" colspan="4"></td>
</tr>
<tr>
<td class="lbl">Voucher No From</td>
<td style="width: 220px" onkeypress="if ( isNaN( String.fromCharCode(event.keyCode) )) return false;"><asp:TextBox runat="server" ID="txtVoucherFrom" CssClass="txtbox"></asp:TextBox></td>
<td class="lbl">Voucher No To</td>
<td onkeypress="if ( isNaN( String.fromCharCode(event.keyCode) )) return false;"><asp:TextBox runat="server" ID="txtVoucherTo" CssClass="txtbox"></asp:TextBox></td>
</tr>
<tr>
<td class="lbl">PartNumber</td>
  <td style="width: 220px">
                            <usrctrl:SearchList ID="usrctrlPartNumber" runat="server" MaxLength="50" UsrCtrlWidth="280"
                                ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnItemselectedPartNumber();"
                                WebServiceName="SearchList" WebFunctionName="GetItemData" UsrCtrlListWidth="275"
                                TabIndex="10" ValidateJsFn="fnPartNumberValidate();"></usrctrl:SearchList>
                            <asp:HiddenField ID="hidPartNumber" runat="server" />
                        </td>         
<td class="lbl">Item</td>
<td><asp:TextBox ID="txtItem" Enabled="false" CssClass="txtbox" runat="server"></asp:TextBox><asp:HiddenField ID="hiditem" runat="server" />
                            <asp:HiddenField ID="hidItemId" runat="server" /></td>

</tr>
<tr>
<td height="5" colspan="4"></td>
</tr>
<tr>
<td class="lbl">Order By</td>
<td colspan="2"><asp:DropDownList ID="cboOrderBy" runat="server" CssClass="txtbox">
    <asp:ListItem>Voucher No</asp:ListItem>
    <asp:ListItem>Voucher Date</asp:ListItem>
    <asp:ListItem>Customer</asp:ListItem>
</asp:DropDownList></td>
<td><asp:CheckBox ID="chkReportType" runat="server" onClick="fnchkDetail();" CssClass ="" Text="Detailed" />
</td>
</tr>
<tr>
<td height="15" colspan="4"></td>
</tr>
<tr>
<td colspan="4" align="center" style="height: 19px"><asp:Button  ID="btnSearch" CssClass="btn" runat="server" Text="Search" OnClientClick="return fndateandNo();" ></asp:Button>&nbsp;<asp:Button runat="server" CssClass="btn" ID="btnClear" Text="Clear" UseSubmitBehavior="False"></asp:Button>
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
            
                <CR:CrystalReportViewer ID="crvProformaInvoiceReg" runat="server" AutoDataBind="true"
                    CssFilename="../css/stylz_rept.css"  HasSearchButton="False"
                    HasToggleGroupTreeButton="False" CodeFile="RP_ProformaInvoiceReg.aspx" ToolPanelView ="None" />
           </td>
        </tr>
    </table>            
</td>   
</tr>


<!--End Report-->
</table>
<br />
</asp:Content>

