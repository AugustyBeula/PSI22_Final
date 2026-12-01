<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_GeneralDeliveryReg.aspx.vb" Inherits="Reports_RP_GeneralDeliveryReg" title="General Delivery" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx"  %>    
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar-setup.js" type="text/javascript" ></script>
<script language='javascript' src="../js/calendar1.js" type="text/javascript" ></script>
<script language='javascript' src="../js/RP_AdhocStock.js?ver=1.1" type="text/javascript" ></script>
<script language='javascript' src="../js/ideavalidation.js" type="text/javascript" ></script>
<asp:HiddenField ID="hidCurrDt" runat="server" />
<br/>
<asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat=server>
<services>
<asp:ServiceReference Path="~/WebService/SearchList.asmx"></asp:ServiceReference>
</services>
</asp:ScriptManager>        
        
<table border="0" cellpadding="0" cellspacing="0" width="85%" align="center" bgcolor="#ebf3fb" class="bor_table">
<tr>
<td class="head" bgcolor="#3c7eae" style="height: 20px">
    General Delivery Reports</td>
</tr>
<tr>
<td height="20"></td>
</tr>
<tr>
<td><asp:HiddenField id="hidName" runat="server"></asp:HiddenField>
    <asp:HiddenField id="hidIncharge" runat="server"></asp:HiddenField> 
    <asp:HiddenField id="hidItem" runat="server"></asp:HiddenField> 
    <asp:HiddenField id="hidDtFrom" runat="server"></asp:HiddenField>
    <asp:HiddenField id="hidDtTo" runat="server"></asp:HiddenField> </td>
<td align="center"><asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg"></asp:Label></td>
</tr>
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="70%" align="center">
<tr>



</tr>
<tr>
<td height="5" colspan="4"></td>
</tr>

<tr>
<td class="lbl">DC Date From</td>

<td style="width: 220px">
<input id="txtDateFrom" runat="server" Class="txtbox_date" enabled="false" Width="81px" MaxLength="50" BorderWidth="1px" type="text" readonly="readOnly" />&nbsp

<BUTTON style="WIDTH: 21px; HEIGHT: 17px" id="btndtfrm" type=reset causesvalidation="false">...</BUTTON> 
</td>
<td class="lbl">DC Date To</td>  
<td style="width: 178px">    
<input id="txtDateTo" runat="server" BorderWidth="1px" MaxLength="50" Width="81px" enabled="false" Class="txtbox_date" type ="text" readonly="readOnly">&nbsp

<BUTTON style="WIDTH: 21px; HEIGHT: 17px" id="btnreqdt" type=reset causesvalidation="false">...</BUTTON> 
        
</td> 
</tr>
<tr>
<td height="5" colspan="4"></td>
</tr>
<tr>
<td class="lbl" style="height: 26px">DC No From</td>
<td style="width: 220px; height: 26px;"><asp:TextBox runat="server" ID="txtDCNoFrom" CssClass="txtbox"></asp:TextBox></td>
<td class="lbl" style="height: 26px">DC No To</td>
<td style="width: 178px; height: 26px;"><asp:TextBox runat="server" ID="txtDcNoTo" CssClass="txtbox"></asp:TextBox></td>
</tr>
<tr>
</tr>
<tr>
<td height="5" colspan="4"></td>
</tr>
<tr>
<td class="lbl">Delivery To</td>
<td><asp:DropDownList ID="cboDeliveryTo" runat="server" CssClass="txtbox" onChange="fndeliveryto();">
   <%-- <asp:ListItem Value ="0">Select</asp:ListItem>--%>
    <asp:ListItem Value ="1">Supplier</asp:ListItem>
    <asp:ListItem Value ="2">Customer</asp:ListItem>
    <asp:ListItem Value ="3">Executive</asp:ListItem>
     <asp:ListItem Value ="4">Others</asp:ListItem>
</asp:DropDownList></td>
<td class="lbl">Name</td>
<td style="width: 178px">
<asp:TextBox ID="txtName" runat="server" CssClass="txtbox"></asp:TextBox>
<usrctrl:SearchList id="usrctrlName" runat="server" WebServiceName="SearchList" WebFunctionName="GetSupCusExeData" ValidateJsFn="fndeliverytoVal();" ItemSelectedJsFn="fnSupplierselected();" DelayTime="250" ListHeight="75" MaxLength="50" UsrCtrlWidth="230"></usrctrl:SearchList></td>
</tr>
<tr>
<td height="5" colspan="4"></td>
</tr>
<tr>
<td class="lbl">Item</td>
<td><usrctrl:SearchList id="usrctrlItem" runat="server"  ValidateJsFn="fnOutItemValidate();" WebServiceName="SearchList" WebFunctionName="UsrctrlItemGeneralTrans" ItemSelectedJsFn="fnItemSelected();" DelayTime="250" ListHeight="150" MaxLength="50" UsrCtrlWidth="230"></usrctrl:SearchList></td>
<td class="lbl">Incharge</td>
<td style="width: 178px">
<usrctrl:SearchList id="usrctrlIncharge" runat="server" WebServiceName="SearchList" WebFunctionName="fnExecutives_GenDlyReg" ItemSelectedJsFn="fnInchargeSelected();" DelayTime="250" ListHeight="150" MaxLength="50" UsrCtrlWidth="230"></usrctrl:SearchList></td>
</tr>
<tr>
<td height="5" colspan="4"></td>
</tr>
<tr>
<td class="lbl">Type</td>
<td><asp:DropDownList ID ="cbotype" runat ="server" CssClass ="txtbox">
<asp:ListItem Value ="0">Select</asp:ListItem>
    <asp:ListItem Value ="1">Return Delivery</asp:ListItem>
    <asp:ListItem Value ="2">Receivable</asp:ListItem>
    <asp:ListItem Value ="3">Non Receivable</asp:ListItem>
</asp:DropDownList>
</td>
<td></td>
<td colspan="3"><asp:CheckBox ID="chkReportType" runat="server" onClick="fnchkDetail(1);" CssClass ="lbl_chk" Text="Detailed" />
</td>
</tr>
<tr>
<td height="15" colspan="4"></td>
</tr>
<tr>
<td colspan="4" align="center" style="height: 19px"><asp:Button  ID="btnSearch" CssClass="btn" runat="server" Text="Search" ></asp:Button>&nbsp;<asp:Button runat="server" CssClass="btn" ID="btnClear" Text="Clear" ></asp:Button>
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
            
                <CR:CrystalReportViewer ID="crvGenOutReg" runat="server" AutoDataBind="true"
                    CssFilename="../css/stylz_rept.css"  HasSearchButton="False"
                    HasToggleGroupTreeButton="False" ToolPanelView="None"  />
           </td>
        </tr>
    </table>            
</td>   
</tr>
<!--End Report-->
</table>
<br />
</asp:Content>

