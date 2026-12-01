<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="TN_Quotation_ITEMA.aspx.vb" Inherits="ITEMA_TN_Quotation_ITEMA" title="Quotation" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC"	Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGRID_Sale_PurVer11.ascx"  %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx"  %>
<%@ Register Src="~/Usr_Ctrl/UsrCtrlOtherChargesVer2.ascx" TagName="UsrCtrlOtherCharges" TagPrefix="uc3" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<br />
<script language='javascript' src="../js/ideavalidation.js"></script>
<script language='javascript' src="../js/calendar.js"></script>
<script language='javascript' src="../js/calendar-en.js"></script>
<script language='javascript' src="../js/calendar-setup.js"></script>
<script language='javascript' src="../js/Quotation.js"></script>
<script language='javascript' src="../js/Usrctrl.js"></script>
<script language='JavaScript' src='../js/OtherChargesGridVer1.js' ></script>
<div>
<asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat=server>
<Services>
	   <asp:ServiceReference Path="../webservice/QuotationService.asmx" />
	   <asp:ServiceReference Path="../webservice/SearchList.asmx" />
	</Services>
</asp:ScriptManager>
<asp:UpdatePanel ID="UpdatePanelSecond" runat=server UpdateMode="Conditional" ChildrenAsTriggers="false" >
<ContentTemplate>
<TABLE class="bor_table" cellSpacing=0 cellPadding=0 width="907" align=center bgColor="#ebf3fb" border=0>
<TBODY>
<TR><TD class="head" bgColor="#3c7eae">Quotation</TD></TR>
<TR><TD height=20>
<asp:HiddenField id="hidDate" runat="server"></asp:HiddenField> 
<asp:HiddenField id="hidpyear" runat="server"></asp:HiddenField> 
<asp:HiddenField id="hidQNo" runat="server"></asp:HiddenField> 
<asp:HiddenField id="hidcustomerid" runat="server"></asp:HiddenField> 
<asp:HiddenField id="hiddelflg" runat="server"></asp:HiddenField> 
<asp:HiddenField id="HidPopUp" runat="server" Value="0"></asp:HiddenField> 
<asp:HiddenField id="hidOtherDelete" runat="Server"></asp:HiddenField> 
<asp:HiddenField id="hidGridFill" runat="server"></asp:HiddenField> 
<asp:HiddenField id="hidGridFormat" runat="server"></asp:HiddenField> 
<asp:HiddenField id="hidqtyoverride" runat="server" Value="0"></asp:HiddenField> 
<asp:HiddenField id="hidreateoverride" runat="server" Value="0"></asp:HiddenField>  
<asp:HiddenField id="hiduomscale" runat="server"></asp:HiddenField>
<asp:HiddenField id="hid_SessionClear" runat="server"></asp:HiddenField>  
<asp:HiddenField id="hidGridFormatOC" runat="server"></asp:HiddenField> 
</TD>
</TR>

<!--top-->
<TR>
<TD>
<TABLE cellSpacing=0 cellPadding=0 width="100%" border=0>
<TBODY>
<TR>
<!--Left-->
<TD vAlign=top width="50%">
<TABLE cellSpacing=0 cellPadding=0 width="100%" border=0>
<TBODY>
<TR>
<TD class="lbl" width="20%">Q.No</TD>
<TD width="20%">
<asp:TextBox id="txtQuotationNo" tabIndex=1 runat="server" enabled=false CssClass="txtbox" Width="100%"></asp:TextBox></TD><TD class="lbl" width="20%">Date</TD><TD width="39%"><asp:UpdatePanel id="UpdatePaneldate" runat="server" UpdateMode="Conditional"><ContentTemplate>
<asp:textbox id="txtDate" tabIndex=2 runat="server" CssClass="txtbox_disable" Width="58%" MaxLength="50" ReadOnly="True" enabled="false" BorderWidth="1px"></asp:textbox>&nbsp;<DIV style="POSITION: absolute" id="divdt" runat="server"><BUTTON id="btndt" class="btn" tabIndex=3 type=reset causesvalidation="false">...</BUTTON> </DIV>
</ContentTemplate>
</asp:UpdatePanel></TD><TD width="1%"></TD></TR><TR><TD colSpan=5 height=5></TD></TR>
<TR><TD class="lbl" width="20%">Customer</TD>
<TD width="79%" colSpan=3>
<TABLE cellSpacing=0 cellPadding=0 width="100%" border=0>
<TBODY>
<TR><TD width="290"><usrctrl:SearchList id="usrctrlCustomer" UsrCtrlListWidth="450" tabIndex=5 runat="server" WebFunctionName="GetCustData" WebServiceName="SearchList" ItemSelectedJsFn="fncustomerselected();" DelayTime="250" ListHeight="170" MaxLength="50" UsrCtrlWidth="350"></usrctrl:SearchList></TD><TD><INPUT id="btnSearch" onclick="fnCustomerSearch(1);" class="btn" tabIndex=7 type=button value="..." runat="server" /></TD><TD><INPUT id="btnnew" class="btn" tabIndex=8  onclick="fnCustomerSearch(2);" type=button value="New" runat="server" /></TD>
</TR>
</TBODY>
</TABLE>
</TD><TD width="1%"></TD>
</TR>
<tr>
<td height="3" colspan="5"></td>
</tr>
<tr>
<td width="22%" align="right" class="lbl">Sales Executive</td>
<td colspan="3" width="79%">
<table border="0" cellspacing="0" cellpadding="0" width="100%">
<tr>
<td width="290"><usrctrl:SearchList id="usrctrlSalesExecutive" tabIndex=17 runat="server" WebFunctionName="GetCustData" WebServiceName="SearchList" ItemSelectedJsFn="fncustomerselected();" DelayTime="250" ListHeight="170" MaxLength="50" UsrCtrlWidth="280"></usrctrl:SearchList></td>
<td><INPUT id="btnExecutiveSearch" class="btn" tabIndex=19 type=button value="..." runat="server" /></td>
<td><INPUT id="btnExecutivePersonnew" class="btn" tabIndex=20 type=button value="New" runat="server" /></td>
</tr>
</table>
</td>
<td width="1%"></td>
</tr>
<tr>
<td height="3" colspan="5"></td>
</tr>
<tr>
<td width="22%"></td>
<td width="78%" colspan="4"><asp:CheckBox ID="chkIsvat" runat="server" Text="Is Vat?" CssClass="lbl_chk"></asp:CheckBox></td>
</tr>
</TBODY></TABLE></TD>

<!--End Left-->

<!--right-->
<TD  vAlign=top width="50%">
<TABLE cellSpacing=0 cellPadding=0 width="100%" border=0>
<TBODY>
<TR>
<TD class="lbl" width="25%">Reference</TD>
<TD width="70%"><asp:Textbox id="txtReference" tabIndex=4 runat="server" CssClass="txtbox" Width="75%" MaxLength="50"></asp:Textbox></TD>
<TD width="5%"></TD>
</TR>
<tr>
<td height="5" colspan="3"></td>
</tr>
<tr>
<td width="25%" class="lbl">Contact Person</td>
<td width="70%">
<table border="0" cellspacing="0" cellpadding="0" width="100%">
<tr>
<td width="245"><usrctrl:SearchList id="usrctrlContactPerson" tabIndex=9 runat="server" WebFunctionName="GetCustData" WebServiceName="SearchList" ItemSelectedJsFn="fncustomerselected();" DelayTime="250" ListHeight="170" MaxLength="50" UsrCtrlWidth="238"></usrctrl:SearchList></td>
<td><INPUT id="btnConPersonSearch" class="btn" tabIndex=11 type=button value="..." runat="server" /></td>
<td><INPUT id="btnConPersonnew" class="btn" tabIndex=12 type=button value="New" runat="server" /></td>
</tr>
</table>
</td>
<td width="5%"></td>
</tr>
<tr>
<td height="3" colspan="3"></td>
</tr>
<tr>
<td width="25%" class="lbl"><asp:Label ID="lblMachineGroup" runat="server" CssClass="lbl" Text="Machine Group"></asp:Label></td>
<td width="70%">
<TABLE cellSpacing=0 cellPadding=0 width="100%" border=0>
<TBODY>
<TR><TD width="245"><usrctrl:SearchList id="usrctrlMachineGroup" tabIndex=13 runat="server" WebFunctionName="GetCustData" WebServiceName="SearchList" ItemSelectedJsFn="fncustomerselected();" DelayTime="250" ListHeight="170" MaxLength="50" UsrCtrlWidth="238"></usrctrl:SearchList></TD>
<TD><INPUT id="btnMachineSearch" class="btn" tabIndex=15 type=button value="..." runat="server" /></TD>
<TD><INPUT id="btnMachinenew" class="btn" tabIndex=16 type=button value="New" runat="server" /></TD>
</TR>

</TBODY>
</TABLE>
</td>
<td width="5%"></td>
</tr>
<tr>
<td height="3" colspan="5"></td>
</tr>
<TR>
<TD class="lbl" width="25%">Tax</TD>
<TD width="70%"><asp:DropDownlist id="cboTax" runat="server" CssClass="txtbox" Width="77%"></asp:DropDownlist></TD>
<TD width="5%"></TD>
</TR>
</TBODY></TABLE></TD>
<!--End right-->
</TR>
</TBODY>
</TABLE>
</TD>
</TR>
<!--End top-->

<!--Middle-->
<TR><TD valign="top">
<TABLE cellSpacing=0 cellPadding=0 width="100%" border=0>
<TBODY>
<TR><TD height=15></TD></TR>

<TR>
<TD align=center><usrctrl:Grid id="THIRDLEVEL" runat="server"></usrctrl:Grid></TD>
</TR>

<TR><TD height=15></TD></TR>

<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="100%">
<tr>
<td width="50%" valign="top">
<asp:UpdatePanel id="pnlOTherCharges" runat="server" UpdateMode="Conditional"><ContentTemplate>
<TABLE cellSpacing=0 cellPadding=0 width="100%" border=0>
<TBODY>
<tr>
<td width="21%"></td>
<td align=left>
<uc3:UsrCtrlOtherCharges id="FIFTHLEVEL" runat="server"></uc3:UsrCtrlOtherCharges> 
</td>
</tr>
</TBODY></TABLE>
</ContentTemplate>
</asp:UpdatePanel>
</td>
<td width="50%" valign="top">
<TABLE cellSpacing=0 cellPadding=0 width="100%" border=0>
<TBODY><TR>
<td width="25%"></td>
<TD align=left><asp:updatePanel id="pnlGridTotal" runat="server" UpdateMode="Conditional"><ContentTemplate>
<asp:GridView id="gvtotal" runat="server" AutoGenerateColumns="False"><Columns>
<asp:BoundField DataField="Description" HeaderText="Description"></asp:BoundField>
<asp:BoundField DataField="Amount" HeaderText="Total Amount">
<ItemStyle HorizontalAlign="Right" VerticalAlign="Middle"></ItemStyle>
</asp:BoundField>
</Columns>
<RowStyle CssClass="grd_content"></RowStyle>
<HeaderStyle CssClass="grd_head"></HeaderStyle>
<AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
</asp:GridView> 
</ContentTemplate>
</asp:updatePanel></TD></TR></TBODY></TABLE>
</td>
</tr>
<tr>
<td colspan="2" height="15"></td>
</tr>
</table>
</td>
</tr>
</TBODY></TABLE></TD></TR><!--end Middle-->

<!--Bottom--><TR><TD>
<TABLE cellSpacing=0 cellPadding=0 width="100%" border=0>
<TBODY>
<TR>
<TD vAlign=top width="50%">
<TABLE cellSpacing=0 cellPadding=0 width="100%" border=0>
<TBODY>

<TR>
<TD style="WIDTH: 22%" class="lbl">Cust Ref</TD>
<TD width="79%" colspan="3"><asp:Textbox id="txtCustRef" tabIndex=34 runat="server" CssClass="txtbox" Width="79%" MaxLength="50"></asp:Textbox></TD>
<TD width="1%"></TD>
</TR>

<TR><TD colSpan=5 height=5></TD></TR>

<TR>
<TD style="WIDTH: 22%" class="lbl">Validity</TD>
<TD width="30%"><asp:Textbox id="txtValidity" tabIndex=35 runat="server" CssClass="txtbox" Width="100%" MaxLength="50"></asp:Textbox></TD>
<td width="10%" class="lbl">Date</td>
<td width="39%"><asp:UpdatePanel id="UpdatePanelUntildate" runat="server" UpdateMode="Conditional"><ContentTemplate>
<asp:textbox id="txtUntilDate" tabIndex=2 runat="server" CssClass="txtbox_disable" Width="57%" MaxLength="50" ReadOnly="True" enabled="false" BorderWidth="1px"></asp:textbox>&nbsp;<DIV style="POSITION: absolute" id="divUntildt" runat="server"><BUTTON id="btnUntildt" class="btn" tabIndex=3 type=reset causesvalidation="false">...</BUTTON> </DIV>
</ContentTemplate>
</asp:UpdatePanel></td>
<TD width="1%"></TD>
</TR>

<TR><TD colSpan=5 height=5></TD></TR>

<TR>
<TD style="WIDTH: 22%" class="lbl"><asp:Label ID="lblPreparedBy" runat="server" Text="Prepared By"></asp:Label></TD>
<TD width="79%" colspan="3"><asp:Textbox id="txtPreparedBy" tabIndex=34 runat="server" CssClass="txtbox" Width="79%" MaxLength="50"></asp:Textbox></TD>
<TD width="1%"></TD>
</TR>

<TR><TD colSpan=5 height=5></TD></TR>


<TR>
<TD style="WIDTH: 22%" class="lbl">Remarks</TD>
<TD width="79%" colspan="3"><asp:TextBox id="txtRemarks" tabIndex=36 runat="server" CssClass="txtbox" Width="79%" MaxLength="1000" Height="40px" TextMode="MultiLine"></asp:TextBox></TD>
<TD width="1%"></TD>
</TR>

<TR><TD colSpan=3 height=5></TD></TR>

</TBODY></TABLE></TD>
<TD vAlign=top width="50%">
<TABLE cellSpacing=0 cellPadding=0 width="100%" border=0>
<TBODY>
<TR>
<TD style="WIDTH: 25%" class="lbl">Delivery</TD>
<TD width="70%"><asp:Textbox id="txtDelivery" tabIndex=34 runat="server" Width="80%" CssClass="txtbox" MaxLength="50" TextMode="MultiLine" Height="40"></asp:Textbox></TD>
<TD width="5%"></TD>
</TR>

<TR><TD colSpan=5 height=5></TD></TR>

<TR>
<TD style="WIDTH: 25%" class="lbl"><asp:Label ID="lblPackingForwarding" runat="server" Text="Packing & Forwarding"></asp:Label></TD>
<TD width="70%" colspan="3"><asp:Textbox id="txtPackingForwarding" tabIndex=34 runat="server" CssClass="txtbox" Width="75%" MaxLength="50" Height="40" TextMode="MultiLine"></asp:Textbox></TD>
<TD width="5%"></TD>
</TR>

<TR><TD colSpan=5 height=5></TD></TR>

<TR>
<TD style="WIDTH: 25%" class="lbl"><asp:Label ID="lblPaymentTerms" runat="server" Text="Payment Terms"></asp:Label></TD>
<TD width="70%" colspan="3"><asp:Textbox id="txtPaymentTerms" tabIndex=34 runat="server" CssClass="txtbox" Width="75%" MaxLength="50" Height="40" TextMode="MultiLine"></asp:Textbox></TD>
<TD width="5%"></TD>
</TR>


<TR><TD height=15></TD></TR>

<TR>
<TD>
</TD></TR></TBODY></TABLE></TD></TR></TBODY></TABLE></TD></TR>

<TR><TD height=20></TD></TR><TR><TD align=center><asp:UpdatePanel id="UpdatePanelCtrl" runat="server" UpdateMode="Conditional"><ContentTemplate>
<usrctrl:AMDVC id="AMDVC" runat="server"></usrctrl:AMDVC> 
</ContentTemplate>
</asp:UpdatePanel></TD></TR><!--End Bottom--></TBODY></TABLE>
</ContentTemplate>
</asp:UpdatePanel>
<usrctrl:Color id="GridColor" runat="server"></usrctrl:Color>
</div>
<br />
</asp:Content>


