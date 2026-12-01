<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_GeneralInwardReg.aspx.vb" Inherits="Reports_RP_GeneralInwardReg" title="General Inward " %>
<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx"  %>   
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
<script language='javascript' src="../js/calendar-setup.js" type="text/javascript" ></script>
<script language='javascript' src="../js/calendar1.js" type="text/javascript" ></script>
<script language='javascript' src="../js/RP_AdhocStock.js?ver=1.3" type="text/javascript" ></script>
<script language='javascript' src="../js/ideavalidation.js" type="text/javascript" ></script>
<asp:HiddenField ID="hidCurrDt" runat="server" />
<asp:HiddenField id="hidItem" runat="server"></asp:HiddenField> 
<asp:HiddenField ID ="hidPartNumber" runat ="server" />
<br/>
<asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat=server>
 <services>
  <asp:ServiceReference Path="~/WebService/SearchList.asmx"></asp:ServiceReference>
 </services>
</asp:ScriptManager>        
        
<table border="0" cellpadding="0" cellspacing="0" width="85%" align="center" bgcolor="#ebf3fb" class="bor_table">
<tr>
<td class="head" bgcolor="#3c7eae" style="height: 20px">
    General Inward Reports</td>
</tr>
<tr>
<td height="20"></td>
</tr>
<tr>
<td><asp:HiddenField id="hidName" runat="server"></asp:HiddenField>
    <asp:HiddenField id="hidIncharge" runat="server"></asp:HiddenField> 
    <asp:HiddenField id="hidDtFrom" runat="server"></asp:HiddenField>
    <asp:HiddenField id="hidDtTo" runat="server"></asp:HiddenField>
 </td>   
<td align="center"><asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg"></asp:Label></td>
</tr>
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="70%" align="center">
<tr>
<td height="5" colspan="4"></td>
</tr>

<tr>
<td class="lbl">Inw Date From</td>

<td style="width: 220px">
<input id="txtDateFrom" runat="server" Class="txtbox_date" enabled="false" Width="81px" MaxLength="50" BorderWidth="1px" type="text" readonly="readOnly" />&nbsp

<BUTTON style="WIDTH: 21px; HEIGHT: 17px" id="btndtfrm" type=reset causesvalidation="false">...</BUTTON> 
</td>
<td class="lbl">Inw Date To</td>  
<td style="width: 178px">    
<input id="txtDateTo" runat="server" BorderWidth="1px" MaxLength="50" Width="81px" enabled="false" Class="txtbox_date" type ="text" readonly="readOnly">&nbsp

<BUTTON style="WIDTH: 21px; HEIGHT: 17px" id="btnreqdt" type=reset causesvalidation="false">...</BUTTON> 
        
</td> 
</tr>
<tr>
<td height="5" colspan="4"></td>
</tr>
<tr>
<td class="lbl" style="height: 26px">Inw No From</td>
<td style="width: 220px; height: 26px;"><asp:TextBox runat="server" ID="txtInwNoFrom" CssClass="txtbox"></asp:TextBox></td>
<td class="lbl" style="height: 26px">Inw No To</td>
<td style="width: 178px; height: 26px;"><asp:TextBox runat="server" ID="txtInwNoTo" CssClass="txtbox"></asp:TextBox></td>
</tr>
<tr>
<td height="5" colspan="4"></td>
</tr>
<tr>
<td class="lbl">Received From</td>
<td><asp:DropDownList ID="cboReceivedFrom" runat="server" CssClass="txtbox" onChange="fnReceivedFrom();">
    <%--<asp:ListItem Value ="0">Select</asp:ListItem>--%>
    <asp:ListItem Value ="1">Supplier</asp:ListItem>
    <asp:ListItem Value ="2">Customer</asp:ListItem>
    <asp:ListItem Value ="3">Executive</asp:ListItem>
     <asp:ListItem Value ="4">Others</asp:ListItem>
</asp:DropDownList></td>
<td class="lbl">Name</td>
<td style="width: 178px"><asp:TextBox ID="txtName" runat="server" CssClass="txtbox"></asp:TextBox>
<usrctrl:SearchList id="usrctrlName" runat="server" WebServiceName="SearchList" WebFunctionName="GetSupCusExeData" ValidateJsFn="fnReceivedFrom
    Val();" ItemSelectedJsFn="fnSupplierselected();" DelayTime="250" ListHeight="75" MaxLength="50" UsrCtrlWidth="230"></usrctrl:SearchList></td>
</tr>
<tr>
<td height="5" colspan="4"></td>
</tr>
<tr>
<td class="lbl">Item</td>
<td> 
<usrctrl:SearchList id="usrctrlItem" runat="server" ValidateJsFn="fnItemValidate();" WebServiceName="SearchList" WebFunctionName="UsrctrlItemGeneralTrans" ItemSelectedJsFn="fnItemSelected();" DelayTime="250" ListHeight="150" MaxLength="50" UsrCtrlWidth="230"></usrctrl:SearchList></td>
<td class="lbl">Incharge</td>
<td style="width: 178px"><usrctrl:SearchList id="usrctrlIncharge" runat="server" WebServiceName="SearchList" WebFunctionName="fnExecutives_GenDlyReg" ItemSelectedJsFn="fnInchargeSelected();" DelayTime="250" ListHeight="150" MaxLength="50" UsrCtrlWidth="230"></usrctrl:SearchList></td>
</tr>
<tr>
<td height="5" colspan="4"></td>
</tr>
<tr>
<td class="lbl">Type</td>
<td><asp:DropDownList ID ="cbotype" runat ="server" CssClass ="txtbox">
<asp:ListItem Value ="0">Select</asp:ListItem>
    <asp:ListItem Value ="1">Return Receipt</asp:ListItem>
    <asp:ListItem Value ="2">Returnable</asp:ListItem>
    <asp:ListItem Value ="3">Non Returnable</asp:ListItem>
</asp:DropDownList>
</td>
<td></td>
<td colspan="3"><asp:CheckBox ID="chkReportType" runat="server" onClick="fnchkDetail(0);" CssClass ="lbl_chk" Text="Detailed" />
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
            
                <CR:CrystalReportViewer ID="crvGenInsReg" runat="server" AutoDataBind="true"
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

