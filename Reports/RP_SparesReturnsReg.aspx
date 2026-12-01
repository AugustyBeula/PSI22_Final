<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_SparesReturnsReg.aspx.vb" Inherits="Reports_RP_SparesReturnsReg" title="Spares Returns Reg" %>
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
<script language='javascript' src="../js/RP_SparesReturnReg.js" type="text/javascript" ></script>


<asp:HiddenField ID="hidCurrDt" runat="server" />
<asp:HiddenField ID="hidDtFrom" runat="server" />    
<asp:HiddenField ID="hidDtTo" runat="server" />  

<br />
<asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat=server>
 <services>
   <asp:ServiceReference Path="~/WebService/SearchList.asmx"></asp:ServiceReference>
 </services>
</asp:ScriptManager>      
<table border="0" cellpadding="0" cellspacing="0" width="85%" class="bor_table"  align="center" bgcolor="#ebf3fb">
<tr>
<td class="head" bgcolor="#3c7eae">Spares Returns Register</td>
</tr>
<tr>
<td height="20" ></td>
</tr>
<tr>
<td>
<asp:HiddenField id="hidItem" runat="server"></asp:HiddenField>
</td>
<td align="center"><asp:Label runat="server" ID="lblErrMsg" CssClass="error_msg"></asp:Label></td>
</tr>
<tr>

<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="100%">
<tr>
<td width="20%" class="lbl">V.No From</td>
<td width="30%"><asp:TextBox ID="txtVNOFrom" runat="server" CssClass="txtbox"></asp:TextBox></td>
<td width="20%" class="lbl">V.No To</td>
<td width="30%"><asp:TextBox ID="txtVNOTo" runat="server" CssClass="txtbox"></asp:TextBox></td>
</tr>
<tr>
<td height="5" colspan="4"></td>
</tr>
<tr>
<td width="20%" class="lbl">Date From</td>
<td width="30%"><input type="text" id="txtDateFrom" runat="server" class="txtbox" />&nbsp;<BUTTON id="btndtfrm" class="btn" type=reset causesvalidation="false">...</BUTTON></td>
<td width="20%" class="lbl">Date To</td>
<td width="30%"><input type="text" id="txtDateTo" runat="server" class="txtbox" />&nbsp;<BUTTON id="btndtto" class="btn" type=reset causesvalidation="false">...</BUTTON></td>
</tr>
<tr>
<td height="5" colspan="4"></td>
</tr>
<tr>
<td width="20%" class="lbl">Job No From</td>
<td width="30%"><asp:TextBox ID="txtJobNOFrom" runat="server" CssClass="txtbox"></asp:TextBox></td>
<td width="20%" class="lbl">Job No To</td>
<td width="30%"><asp:TextBox ID="txtJobNOTo" runat="server" CssClass="txtbox"></asp:TextBox></td>
</tr>
<tr>
<td height="5" colspan="4"></td>
</tr>
<tr>
<td width="20%" class="lbl">
    Returned By</td>
<td width="30%"><asp:DropDownList ID="cboReturnedBy" runat="server" CssClass="txtbox"></asp:DropDownList></td>
<td width="20%" class="lbl">Recd By</td>
<td width="30%"><asp:DropDownList ID="cboRecdBy" runat="server" CssClass="txtbox"></asp:DropDownList></td>
</tr>
<tr>
<td height="5" colspan="4"></td>
</tr>
<tr>
<td width="20%" class="lbl">Stock Point</td>
<td width="30%"><asp:DropDownList ID="cboStockPoint" runat="server" CssClass="txtbox"></asp:DropDownList></td>
<td width="20%" class="lbl" id="tdlblItm" runat ="server">Item</td>
<td width="30%" id="tdItem" runat="server">
<%--<asp:TextBox ID="txtItem" runat="server" CssClass="txtbox"></asp:TextBox>--%>
<usrctrl:SearchList id="usrctrlItem" runat="server" WebServiceName="SearchList" WebFunctionName="UsrctrlItemName" ItemSelectedJsFn="fnItemSelected();" DelayTime="250" ListHeight="75" MaxLength="50" UsrCtrlWidth="230"></usrctrl:SearchList></td>
</tr>
<tr>
<td height="5" colspan="4"></td>
</tr>
<tr>
<td width="20%" class="lbl">Order By</td>
<td width="30%"><asp:DropDownList ID="cboOrderBy" runat="server" CssClass="txtbox">
    <asp:ListItem Value="0">VNo</asp:ListItem>
    <asp:ListItem Value="1">Date</asp:ListItem>
</asp:DropDownList></td>
<td width="20%" class="lbl"></td>
<td width="30%"><asp:Checkbox ID="chkDetail" runat="server" onClick="fnchkDetail();" CssClass="lbl_chk" Text="Detail"></asp:Checkbox></td>
</tr>
<tr>
<td height="15" colspan="4"></td>
</tr>
<tr>
<td align="center" colspan="4"><asp:Button runat="server" ID="btnSearch" CssClass="btn" Text="Search"></asp:Button>&nbsp;<asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear"></asp:Button></td>
</tr>
<tr>
<td height="30" colspan="4"></td>
</tr>
</table>
</td>
</tr>
<tr>
<td>
 <CR:CrystalReportViewer ID="crvSparesReturnsReg" runat="server" AutoDataBind="true" HasSearchButton="False"
                    HasToggleGroupTreeButton="False"   EnableDrillDown="False" ToolPanelView="None"  />

</td>
</tr>
<tr>
<td height="15" colspan="4"></td>
</tr>
</table>
<br />
</asp:Content>
