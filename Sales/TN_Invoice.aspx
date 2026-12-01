<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="TN_Invoice.aspx.vb" Inherits="Sales_Invoice" title="Invoice" %>

<%@ Register Src="../Usr_Ctrl/ProcessDisplay.ascx" TagName="ProcessDisplay" TagPrefix="uc2" %>
<%@ Register Src="../Usr_Ctrl/SessionRefresher.ascx" TagName="SessionRefresher" TagPrefix="uc1" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC"	Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer1.1.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/TestGridVer1.ascx"  %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx"  %>
<%@ Register TagPrefix="usrctrl" TagName="Labour" Src="~/Usr_Ctrl/InvoiceLabourBill.ascx"  %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<br />
<script language='javascript' src="../js/ideavalidation.js"></script>
<script language='javascript' src="../js/calendar.js"></script>
<script language='javascript' src="../js/calendar-en.js"></script>
<script language='javascript' src="../js/calendar-setup.js"></script>
<script language='javascript' src="../js/Grid_SalesInvoice.js"></script>
<script language='javascript' src="../js/Invoice.js"></script>
<script language='javascript' src="../js/UsrCtrl.js"></script>
<script language='JavaScript' src='../js/InvoiceLabourBill.js' ></script>
<div>
<asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat=server>
<Services>
<asp:ServiceReference Path="../WebService/InvoiceService.asmx"></asp:ServiceReference>
<asp:ServiceReference Path="../WebService/SearchList.asmx"></asp:ServiceReference>
<asp:ServiceReference Path="../WebService/SessionRefreshService.asmx"></asp:ServiceReference>
</Services>
</asp:ScriptManager>
  <asp:HiddenField ID="hidAddXML" runat="server"  Value =""/>
          <asp:HiddenField ID="hidUpdateXML" runat="server"  Value =""/>
<asp:UpdatePanel ID="UpdatePanelSecond" runat=server UpdateMode="Conditional" ChildrenAsTriggers="false" >
<ContentTemplate>
<TABLE class="bor_table" cellSpacing=0 cellPadding=0 width="95%" align=center bgColor=#ebf3fb border=0><TBODY><TR><TD class="head" bgColor=#3c7eae>Invoice</TD></TR><!--Hidden_Ctrls--><TR><TD height=20><asp:UpdatePanel id="pnlHidden" runat="server" ChildrenAsTriggers="False" UpdateMode="Conditional" RenderMode="Inline"><ContentTemplate>
<asp:HiddenField id="hidbranch" runat="server"></asp:HiddenField> 
<asp:HiddenField id="hidpyear" runat="server"></asp:HiddenField> 
<asp:HiddenField id="hidpb" runat="server"></asp:HiddenField> 
<asp:HiddenField id="hidcustomerid" runat="server"></asp:HiddenField> 
<asp:HiddenField id="hidOtherDelete" runat="server"></asp:HiddenField> 
<asp:HiddenField id="Hid_ChangeIndex" runat="server" Value="0"></asp:HiddenField> 
<asp:HiddenField id="Hidvat_tax" runat="server"></asp:HiddenField> 
<asp:HiddenField id="hidqtyoverride" runat="server" Value="0"></asp:HiddenField> 
<asp:HiddenField id="hidBAChange" runat="server"></asp:HiddenField> 
<asp:HiddenField id="hidGridFill" runat="server"></asp:HiddenField> 
<asp:HiddenField id="HidPopUp" runat="server"></asp:HiddenField> 
<asp:HiddenField id="hidreateoverride" runat="server" Value="0"></asp:HiddenField> 
<asp:HiddenField id="hidMaxUomScale" runat="server"></asp:HiddenField> 
<asp:HiddenField id="hidGridFormat" runat="server"></asp:HiddenField> 
<asp:HiddenField id="hidservicetaxpercent" runat="server" Value="0"></asp:HiddenField> 
<asp:HiddenField id="hidservicetaxyesno" runat="server"></asp:HiddenField> 
<asp:HiddenField id="hidDate" runat="server"></asp:HiddenField> 
<asp:HiddenField id="customerselected" runat="server" OnValueChanged="customerselected_ValueChanged"></asp:HiddenField> <asp:HiddenField id="formreset" runat="server" OnValueChanged="formreset_ValueChanged"></asp:HiddenField> 
<asp:HiddenField id="taxpercent" runat="server" Value="0"></asp:HiddenField> 
<asp:HiddenField id="hidGridFormatLabour" runat="server"></asp:HiddenField> 

</ContentTemplate>
</asp:UpdatePanel></TD></TR><!--Hidden_Ctrls--><!--top--><TR><TD><TABLE cellSpacing=0 cellPadding=0 width="100%" border=0><TBODY><TR><!--left--><TD vAlign=top width="50%"><TABLE cellSpacing=0 cellPadding=0 width="100%" border=0><TBODY><TR><TD width="20%"></TD><TD><asp:UpdatePanel id="pnlprevinvno" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
<ContentTemplate>
<table border="0" cellpadding="0" cellspacing="0" width="100%">
<tr>

<td style="padding-left:5px;" width="10%"><IMG src="../images/prev_no.gif" /></td>
<td align="center"><img src="../images/arrow.gif" /></td>
<td align="left" width=40%><asp:Label id="lblprevinvno" runat="server" Text="" cssclass="lbl_invoice"></asp:Label> </td>
</tr>
</table>
</ContentTemplate>
</asp:UpdatePanel> </TD><TD width="55%" colSpan=3></TD></TR><TR><TD colSpan=5 height=5></TD></TR><TR><TD class="lbl" width="20%">V.No</TD><TD width="20%"><asp:TextBox id="txtVNO" tabIndex=1 runat="server" ReadOnly="True" CssClass="txtbox_no" Width="98%"></asp:TextBox></TD><TD class="lbl" width="10%">Date</TD><TD width="49%"><asp:UpdatePanel id="UpdatePaneldate" runat="server" ChildrenAsTriggers="False" UpdateMode="Conditional" RenderMode="Inline"><ContentTemplate>
<asp:textbox id="txtDate" tabIndex=2 runat="server" ReadOnly="True" CssClass="txtbox_date" MaxLength="50" BorderWidth="1px" enabled="false"></asp:textbox>&nbsp;<DIV style="POSITION: absolute" id="divdt" runat="server"><BUTTON id="btndt" class="btn" tabIndex=3 type=reset causesvalidation="false">...</BUTTON></DIV>
</ContentTemplate>
</asp:UpdatePanel></TD><TD width="1%"></TD></TR><TR><TD colSpan=5 height=5></TD></TR><TR><TD class="lbl" width="25%">Customer</TD><TD width="50%"><usrctrl:SearchList id="usrctrlCustomer" UsrCtrlListWidth="450" tabIndex=5 runat="server" ItemSelectedJsFn="fncustomerselected();" IDFieldName="CustomerID" FirstInstance="true" DelayTime="250" ContentID="ContentPlaceHolder1" MasterID="IdeatecTransaction" PmtrName="CustomerName" PmtrType="DbTypeVarChar" TextFieldName="Name" SPName="SP_CustSearch" ScriptRegistration="INLINEBLOCK" ListHeight="200" MaxLength="50" UsrCtrlWidth="220" UsrCtrlMaxLength="50" WebFunctionName="GetCustData" WebServiceName="SearchList"></usrctrl:SearchList></TD><TD width="24%" colSpan=2><TABLE cellSpacing=0 cellPadding=0 width="100%" border=0><TBODY><TR><TD align=center width="16%"><INPUT id="btnSearch" class="btn" tabIndex=7 onclick="fnCustomerSearch(1);" type=button value="..." runat="server" /></TD><TD align=left width="84%"><INPUT id="btnnew" class="btn" tabIndex=8 onclick="fnCustomerSearch(2);" type=button value="New" runat="server" /> </TD></TR></TBODY></TABLE></TD><TD width="1%"></TD></TR><TR><TD colSpan=5 height=5></TD></TR><TR><TD class="lbl" width="25%">Bill Against</TD><TD width="25%"><asp:DropDownList style="Z-INDEX: -1" id="cboBillAgainst" tabIndex=10 runat="server" CssClass="txtbox" Width="100%" onchange="BillAgainstChanged()"></asp:DropDownList> </TD><TD width="50%" colSpan=3></TD></TR><TR><TD colSpan=5 height=5></TD></TR><TR><TD width="25%"></TD><TD width="75%" colSpan=4><asp:CheckBox id="chkIsVat" tabIndex=12 onclick="cbovatED()" runat="server" CssClass="lbl_chk" Text="Is Vat?"></asp:CheckBox></TD></TR></TBODY></TABLE></TD><!--End left--><!--Right--><TD vAlign=top width="50%"><TABLE cellSpacing=0 cellPadding=0 width="100%" border=0><TBODY><TR><TD colSpan=3>&nbsp;</TD></TR><TR><TD colSpan=5 height=5></TD></TR><TR><TD class="lbl" width="30%">Reference</TD><TD width="35%"><asp:TextBox id="txtReference" tabIndex=4 runat="server" CssClass="txtbox_big" Width="97%" MaxLength="50"></asp:TextBox></TD><TD width="35%"></TD></TR><TR><TD colSpan=5 height=5></TD></TR><TR><TD class="lbl" width="30%">Invoice Type</TD><TD width="35%"><asp:DropDownList id="cboInvoiceType" tabIndex=9 runat="server" CssClass="txtbox" Width="100%" onchange="invtypechange()"><asp:ListItem Selected="True" Value="-1">Select</asp:ListItem>
<asp:ListItem Value="1">Cash</asp:ListItem>
<asp:ListItem Value="2">Credit</asp:ListItem>
<asp:ListItem Value="3">Card</asp:ListItem>
</asp:DropDownList></TD><TD style="PADDING-LEFT: 10px" vAlign=top width="35%" rowSpan=3><asp:Panel id="pnlCash" runat="server"><img src="../images/cash_animated.gif" /></asp:Panel><asp:Panel id="pnlCredit" runat="server"><img src="../images/credit_animated.gif" /></asp:Panel></TD></TR><TR><TD colSpan=5 height=5></TD></TR><TR><TD class="lbl" width="30%">Stock Point</TD><TD width="35%"><asp:dropdownlist id="cboStockPoint" tabIndex=11 runat="server" CssClass="txtbox" Width="100%"></asp:dropdownlist></TD><TD width="35%"></TD></TR><TR><TD colSpan=5 height=5></TD></TR><TR><TD class="lbl" width="30%">Tax</TD><TD width="35%"><asp:DropDownList id="cboTax" tabIndex=13 runat="server" CssClass="txtbox" Width="100%" onchange="cbovatED()"></asp:DropDownList></TD><TD width="35%"></TD></TR><TR><TD colSpan=5 height=5></TD></TR>
<TR><TD class="lbl" width="30%">Sales Executive</TD><TD width="35%"><usrctrl:SearchList id="ExecutiveSearch" tabIndex=14 runat="server" DelayTime="250" ListHeight="200" UsrCtrlWidth="170" UsrCtrlMaxLength="50" WebFunctionName="GetExeData" WebServiceName="InvoiceService"></usrctrl:SearchList></TD><TD align=left width="35%">&nbsp;<INPUT id="btnSearchExe" class="btn" tabIndex=16 type=button value="..." runat="server" />&nbsp;<asp:Button id="btnSalesNew" tabIndex=17 runat="server" cssclass="btn" text="New" OnClientClick="fnopenexecutive();"></asp:Button> </TD></TR><TR><TD colSpan=5 height=5></TD></TR></TBODY></TABLE></TD><!--End right--></TR></TBODY></TABLE></TD></TR><!--top--><!--middle--><TR><TD><TABLE cellSpacing=0 cellPadding=0 width="100%" border=0><TBODY><TR><!--grid--><TD><usrctrl:Grid id="THIRDLEVEL" runat="server"></usrctrl:Grid></TD><!--Grid--></TR><TR><TD height=10></TD></TR><TR><TD style="PADDING-LEFT: 10px"><asp:Panel id="pLabour" runat="server">
<table border="0" cellpadding="0" cellspacing="0" width="100%">
<tr>
<td><asp:Label id="lblLabour" runat="server" cssclass="lbl_grid">Labour Charges</asp:Label></td>
</tr>
<tr>
<td height="5"></td>
</tr>
<tr>
<td><asp:updatePanel id="pnlLabour" runat="server" UpdateMode="Conditional"><ContentTemplate>
<asp:GridView id="gvLabour" runat="server" ShowFooter="True" AutoGenerateColumns="False"><Columns>
<asp:BoundField DataField="SNO" HeaderText="SNo">
<ItemStyle HorizontalAlign="Center"></ItemStyle>
</asp:BoundField>
<asp:BoundField DataField="Description" HeaderText="Description">
<ItemStyle HorizontalAlign="Left"></ItemStyle>
</asp:BoundField>
<asp:BoundField DataField="Amount" HeaderText="Fixed Amount" htmlencode="False" dataformatstring="{0:F2}">
<ItemStyle HorizontalAlign="Right" VerticalAlign="Middle"></ItemStyle>
</asp:BoundField>
<asp:BoundField DataField="Amount_Item" HeaderText="Labour Charge" htmlencode="False" dataformatstring="{0:F2}" >
<ItemStyle HorizontalAlign="Right"></ItemStyle>

<FooterStyle HorizontalAlign="Right" VerticalAlign="Middle"></FooterStyle>
</asp:BoundField>
<asp:BoundField DataField="Amount_Tax" HeaderText="Service Tax @" htmlencode="False" dataformatstring="{0:F2}">
<ItemStyle HorizontalAlign="Right"></ItemStyle>

<FooterStyle HorizontalAlign="Right" VerticalAlign="Middle"></FooterStyle>
</asp:BoundField>
<asp:BoundField DataField="Amount" HeaderText="Total Amount" htmlencode="False" dataformatstring="{0:F2}">
<ItemStyle HorizontalAlign="Right" VerticalAlign="Middle"></ItemStyle>

<FooterStyle HorizontalAlign="Right" VerticalAlign="Middle"></FooterStyle>
</asp:BoundField>
</Columns>

<RowStyle CssClass="grd_content"></RowStyle>

<HeaderStyle CssClass="grd_head"></HeaderStyle>
<footerstyle CssClass="grd_head"></footerstyle>

<AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
</asp:GridView> 
</ContentTemplate>
</asp:updatePanel></td>
</tr>
</table>
</asp:Panel> </TD></TR></TBODY></TABLE></TD></TR><TR><TD height=10></TD></TR><TR><TD><TABLE cellSpacing=0 cellPadding=0 width="100%" border=0><TBODY><TR><TD><asp:Panel id="pnlFOURTHLEVEL" runat="server">
<usrctrl:Labour id="FOURTHLEVEL" runat="server"></usrctrl:Labour>
</asp:Panel> </TD></TR></TBODY></TABLE></TD></TR><TR><TD height=10></TD></TR><!--End middle--><!--middle1--><TR><TD><TABLE cellSpacing=0 cellPadding=0 width="100%" border=0><TBODY><TR><TD vAlign=top width="10%"></TD><TD vAlign=top width="25%"><TABLE cellSpacing=0 cellPadding=0 width="100%" border=0><TBODY><TR><TD class="lbl_grid">Tax Summary</TD></TR><TR><TD height=10></TD></TR><TR><TD><asp:updatePanel id="pnlTax" runat="server" UpdateMode="Conditional"><ContentTemplate>
<asp:GridView id="gvtax" runat="server" AutoGenerateColumns="False">
<RowStyle CssClass="grd_content"></RowStyle>
<Columns>
<asp:BoundField DataField="Ass.Value" HeaderText="Ass.Value" HtmlEncode="false" dataformatstring="{0:F2}">
<ItemStyle HorizontalAlign="Right" VerticalAlign="Middle"></ItemStyle>
</asp:BoundField>
<asp:BoundField DataField="%" HeaderText="Tax %" HtmlEncode="false" dataformatstring="{0:F2}">
<ItemStyle HorizontalAlign="Right" VerticalAlign="Middle"></ItemStyle>
</asp:BoundField>
<asp:BoundField DataField="Amount" HeaderText="Amount" HtmlEncode="false" dataformatstring="{0:F2}">
<ItemStyle HorizontalAlign="Right" VerticalAlign="Middle"></ItemStyle>
</asp:BoundField>
</Columns>

<HeaderStyle CssClass="grd_head"></HeaderStyle>

<AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
</asp:GridView> 
</ContentTemplate>
</asp:updatePanel></TD></TR></TBODY></TABLE></TD><TD vAlign=top width="15%"></TD><TD vAlign=top width="50%"><asp:UpdatePanel id="pnlOTherCharges" runat="server" UpdateMode="Conditional"><ContentTemplate>
<TABLE cellSpacing=0 cellPadding=0 width="100%" border=0><TBODY><TR><TD width="20%">&nbsp;</TD><TD class="lbl_grid" width="80%">Other Charge&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Amount</TD></TR><TR><TD style="HEIGHT: 5px" colSpan=2></TD></TR><TR><TD width="20%">&nbsp;</TD><TD width="80%"><asp:DropDownList id="cboOthercharges" tabIndex=60 runat="Server" cssclass="txtbox"></asp:DropDownList>&nbsp; <asp:TextBox id="txtAmount" tabIndex=61 onkeypress="return PrecessKeyDecimal(this,event)" runat="Server" cssclass="txtbox_date"></asp:TextBox> </TD></TR><TR><TD colSpan=2 height=5></TD></TR><TR><TD width="20%">&nbsp;</TD><TD width="80%" colSpan=2><asp:Button id="btnOtherGridAdd" tabIndex=62 onclick="btnOtherGridAdd_Click" runat="Server" cssclass="btn" text="Add"></asp:Button>&nbsp;<asp:Button id="btnOtherGridUpdate" tabIndex=63 onclick="btnOtherGridUpdate_Click" runat="server" Width="72px" cssclass="btn" text="Update"></asp:Button>&nbsp;<asp:Button id="btnOtherGridReset" tabIndex=64 runat="server" Text="Reset" cssclass="btn"></asp:Button></TD></TR><TR><TD align=center colSpan=2 height=5><asp:Label id="lblocmessage" runat="server" ForeColor="Red" __designer:wfdid="w1"></asp:Label></TD></TR><TR><TD width="20%">&nbsp;</TD><TD width="80%"><asp:GridView id="grdOthercharge" tabIndex=46 runat="Server" AutoGenerateColumns="False"><Columns>
<asp:BoundField DataField="OtherChargesId" Visible="False" HeaderText="OtherChargesId" ShowHeader="False"></asp:BoundField>
<asp:BoundField DataField="OtherCharges" HeaderText="OtherCharges"></asp:BoundField>
<asp:BoundField DataField="OtherAmount" HeaderText="Amount"></asp:BoundField>
<asp:CommandField ShowSelectButton="True" HeaderText="Select"></asp:CommandField>
<asp:CommandField ShowDeleteButton="True" HeaderText="Delete"></asp:CommandField>
</Columns>

<RowStyle CssClass="grd_content"></RowStyle>

<HeaderStyle CssClass="grd_head"></HeaderStyle>

<AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
</asp:GridView></TD></TR></TBODY></TABLE>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="btnOtherGridAdd" EventName="Click"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="btnOtherGridUpdate" EventName="Click"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="btnOtherGridReset" EventName="Click"></asp:AsyncPostBackTrigger>
</Triggers>
</asp:UpdatePanel></TD></TR></TBODY></TABLE></TD></TR><!--end middle1--><TR><TD height=10></TD></TR><!--bottom--><TR><TD><TABLE cellSpacing=0 cellPadding=0 width="100%" border=0><TBODY><TR><TD vAlign=top width="50%"><TABLE cellSpacing=0 cellPadding=0 width="100%" border=0><TBODY><TR><TD class="lbl" width="20%">Remarks</TD><TD width="70%"><asp:TextBox id="txtRemarks" tabIndex=65 runat="server" CssClass="txtbox" Width="100%" TextMode="MultiLine" Height="40"></asp:TextBox></TD><TD width="10%"></TD></TR></TBODY></TABLE></TD><TD vAlign=top width="50%"><TABLE cellSpacing=0 cellPadding=0 width="100%" border=0><TBODY><TR><TD width="20%"></TD><TD width="80%"><asp:updatePanel id="pnlGridTotal" runat="server" UpdateMode="Conditional"><ContentTemplate>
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
</asp:updatePanel></TD></TR></TBODY></TABLE></TD></TR></TBODY></TABLE></TD></TR><TR><TD><asp:UpdatePanel id="PnlSessrefresh" runat="server" ChildrenAsTriggers="False" UpdateMode="Conditional" RenderMode="Inline"><ContentTemplate>
<uc1:SessionRefresher id="SessionRefresher1" runat="server"  SessionPingTime="18"></uc1:SessionRefresher>
</ContentTemplate>
</asp:UpdatePanel></TD></TR><TR><TD height=15></TD></TR><TR><TD align=center><asp:UpdatePanel id="UpdatePanelCtrl" runat="server" updatemode="conditional">
<ContentTemplate>
 <usrctrl:AMDVC id="AMDVC" runat="server"></usrctrl:AMDVC>
</ContentTemplate>
</asp:UpdatePanel> </TD></TR><!--end bottom-->
<usrctrl:Color id="GridColor" runat="server"></usrctrl:Color>
</TBODY></TABLE>
</ContentTemplate>
</asp:UpdatePanel>
<br />
</asp:Content>


