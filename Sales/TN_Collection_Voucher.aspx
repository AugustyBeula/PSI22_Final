<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="TN_Collection_Voucher.aspx.vb" Inherits="Collection_collection_voucher" title="Collection" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer1.1.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/usr_ctrl/GeneralGrid.ascx"%>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<br />
<script language='javascript' src="../js/ideavalidation.js"></script>
<script language='javascript' src="../js/calendar.js"></script>
<script language='javascript' src="../js/calendar-en.js"></script>
<script language='javascript' src="../js/calendar-setup.js"></script>
<script language='javascript' src="../js/Receipts.js"></script>
<script language='javascript' src="../js/UsrCtrl.js"></script>
<div>
<asp:ScriptManager ID="ScriptManager1"  EnablePartialRendering="true" runat=server>
<Services>
<asp:ServiceReference Path="~/webservice/ReceiptService.asmx"></asp:ServiceReference>
<asp:ServiceReference Path="~/WebService/SearchList.asmx"></asp:ServiceReference>
</Services> 
</asp:ScriptManager>
<asp:UpdatePanel ID="pnlSecond" runat=server UpdateMode="Conditional" ChildrenAsTriggers="false" >
<ContentTemplate>
<TABLE class="bor_table" cellSpacing=0 cellPadding=0 width="85%" align=center bgColor=#ebf3fb border=0><TBODY><TR><TD class="head" bgColor=#3c7eae>Receipt Voucher</TD></TR><TR><TD height=20>
<asp:HiddenField id="hid_ChkAgainst" runat="server"></asp:HiddenField>
<asp:HiddenField id="hiddate" runat="server"></asp:HiddenField> <asp:HiddenField id="hidyear" runat="server"></asp:HiddenField> <asp:HiddenField id="hidgridfill" runat="server"></asp:HiddenField> <INPUT id="hidReceiptid" type=hidden runat="server" /> <asp:HiddenField id="hidGridFormat" runat="server"></asp:HiddenField> <asp:HiddenField id="hidtype" runat="server"></asp:HiddenField> <asp:HiddenField id="hidagainst" runat="server"></asp:HiddenField><asp:HiddenField id="hidchkdetails" runat="server"></asp:HiddenField><asp:HiddenField id="hidCustomerid" runat="server"></asp:HiddenField><asp:HiddenField id="hidtotal" runat="server"></asp:HiddenField> <asp:HiddenField id="Hidtesting" runat="server"></asp:HiddenField><asp:HiddenField id="hidcustomerchage" runat="server"></asp:HiddenField><asp:HiddenField id="hid_Sessclr" runat="server"></asp:HiddenField></TD></TR><!--top--><TR><TD><TABLE cellSpacing=0 cellPadding=0 width="100%" border=0><TBODY><TR><!--Left--><TD vAlign=top width="50%"><TABLE cellSpacing=0 cellPadding=0 width="100%" border=0><TBODY><TR><TD style="WIDTH: 30%" class="lbl">Type</TD><TD width="79%" colSpan=3><asp:DropDownList id="cboType" runat="server" onchange="fntype();" CssClass="txtbox" Width="31%">
<asp:listitem value="1">Receipts</asp:listitem>
<asp:listitem value="2">Adjustments</asp:listitem>
</asp:DropDownList></TD><TD style="WIDTH: 1%">&nbsp;</TD></TR><TR><TD colSpan=5 height=5></TD></TR><TR><TD style="WIDTH: 30%" class="lbl">Voucher No</TD><TD width="20%"><asp:Textbox id="txtVoucherNo" runat="server" CssClass="txtbox" Width="100%" Enabled="False"></asp:Textbox></TD><TD class="lbl" width="10%">Date</TD><TD width="39%"><asp:UpdatePanel id="UpdatePaneldate" runat="server" UpdateMode="Conditional"><ContentTemplate>
<asp:textbox id="txtreqdt" runat="server" Width="52%" MaxLength="50" cssclass="txtbox_date" BorderWidth="1px" enabled="false"></asp:textbox>&nbsp;<DIV style="POSITION: absolute" id="divdt"><BUTTON id="btnreqdt" class="btn" type=reset causesvalidation="false">...</BUTTON></DIV>
</ContentTemplate>
</asp:UpdatePanel></TD><TD style="WIDTH: 1%">&nbsp;</TD></TR><TR><TD style="HEIGHT: 5px" colSpan=5></TD></TR><TR><TD style="WIDTH: 30%" class="lbl">Customer</TD><TD width="69%" colSpan=3>
<table border="0" cellpadding="0" cellspacing="0" width="100%">
<tr>
<td width="80%">
<usrctrl:SearchList id="usrctrlCustomer" UsrCtrlListWidth="450" runat="server" WebFunctionName="GetCustData" WebServiceName="SearchList" ItemSelectedJsFn="fncustomerselected();" DelayTime="250" ListHeight="170" MaxLength="50" UsrCtrlWidth="215"></usrctrl:SearchList>
</td>
<td align="left" width="1%"><INPUT id="btnSearch" class="btn" onclick="fnCustomerSearch(1);" type=button value="..." runat="server" /></td>
<td align="center"> <INPUT id="btnnew" class="btn" onclick="fnCustomerSearch(2);" type=button value="New" runat="server" /></td>
</tr>
</table>
</TD><TD style="WIDTH: 1%">&nbsp;</TD></TR><TR><TD colSpan=5 height=2></TD></TR></TBODY></TABLE></TD><!--End Left--><!--Right--><TD vAlign=top width="50%"><TABLE cellSpacing=0 cellPadding=0 width="100%" border=0><TBODY><TR><TD class="lbl" width="30%"><asp:Label id="lblAdjtype" runat="server" text="Adjustment Type"></asp:Label></TD><TD width="65%"><asp:DropDownList id="cboAdjustmentType" runat="server" CssClass="txtbox" Width="65%"></asp:DropDownList></TD><TD width="5%">&nbsp;</TD></TR><TR><TD colSpan=3 height=5></TD></TR><TR><TD class="lbl" width="30%">Reference</TD><TD width="65%"><asp:Textbox id="txtReference" runat="server" CssClass="txtbox" Width="63%"></asp:Textbox></TD><TD width="5%">&nbsp;</TD></TR><TR><TD colSpan=3 height=5></TD></TR><TR><TD width="30%"></TD><TD width="70%" colSpan=2><asp:Panel id="pnlCheck" runat="server"> 
<asp:RadioButton ID="chkCash" runat="server" CssClass="lbl_chk" Text="Cash" groupname="optpaymode" value="1" onclick="fnchequedel();"></asp:RadioButton>
<asp:RadioButton ID="chkCheque" runat="server" CssClass="lbl_chk" Text="Cheque" groupname="optpaymode"   value="2" onclick="fnchequedel();"></asp:RadioButton>
<asp:RadioButton ID="chkDD" runat="server" CssClass="lbl_chk" Text="DD" groupname="optpaymode"  value="3" onclick="fnchequedel();"></asp:RadioButton>
</asp:Panel> </TD></TR></TBODY></TABLE></TD><!--End right--></TR></TBODY></TABLE></TD></TR><!--End Top--><!--middle--><TR><TD><asp:Panel id="pnlCheque" runat="server"><TABLE cellSpacing=0 cellPadding=0 width="100%" border=0><TBODY><TR><TD vAlign=top width="50%"><TABLE cellSpacing=0 cellPadding=0 width="100%" border=0><TBODY><TR><TD class="subhead_voucher1" colSpan=3><asp:Label id="lblCheDel" runat="server" Text="Cheque Details"></asp:Label></TD></TR><TR><TD height=10></TD></TR><TR><TD class="lbl" width="30%">No</TD><TD width="69%"><asp:Textbox id="txtNo" runat="server" CssClass="txtbox" Width="38%"></asp:Textbox></TD><TD width="1%"></TD></TR><TR><TD colSpan=3 height=5></TD></TR><TR><TD class="lbl" width="30%">Date</TD><TD width="69%"><asp:UpdatePanel id="UpdatePanelChqdate" runat="server" UpdateMode="Conditional"><ContentTemplate>
<asp:textbox id="txtChqDate" runat="server" Width="38%" MaxLength="50" cssclass="txtbox_date" BorderWidth="1px" enabled="false"></asp:textbox>&nbsp;<DIV style="POSITION: absolute" id="divdt"><BUTTON id="btnChqDate" class="btn" type=reset causesvalidation="false">...</BUTTON></DIV>
</ContentTemplate>
</asp:UpdatePanel></TD><TD width="1%"></TD></TR><tr><td height="5" colspan3></td></tr></TBODY></TABLE></TD><TD style="WIDTH: 50%" vAlign=top><TABLE cellSpacing=0 cellPadding=0 width="100%" border=0><TBODY><TR><TD class="lbl" width="30%">Bank Details</TD><TD width="65%"><asp:TextBox id="txtBankDeatails" runat="server" CssClass="txtbox" Width="100%" TextMode="MultiLine" Height="40"></asp:TextBox></TD><TD width="5%"></TD></TR><TR><TD width=20 colSpan=3>&nbsp;</TD></TR></TBODY></TABLE></TD></TR></TBODY></TABLE></asp:Panel> </TD></TR><!--end middle--><TR><TD><TABLE cellSpacing=0 cellPadding=0 width="100%" border=0><TBODY><TR><TD vAlign=top width="50%"><TABLE cellSpacing=0 cellPadding=0 width="100%" border=0><TBODY><TR><TD class="lbl" width="30%">Amount</TD><TD width="69%"><asp:UpdatePanel id="pnlautofill" runat="server" UpdateMode="Conditional"><ContentTemplate>
<table border="0" cellpadding="0" cellspacing="0" width="100%">
<tr>
<td width="10%"><asp:TextBox id="txtAmount" onkeypress="return PrecessKeyDecimal(this,event)" onchange="fnAmount();" runat="server" CssClass="txtbox" Width="98%" align="right"></asp:TextBox></td>
<td width="25%" style="padding-left:5px;"><BUTTON id="btnfill" class="btn" onclick="fnAutoFill();" runat="server" type=button causesvalidation="false">AutoFill</BUTTON></td>
</tr>
</table>
</ContentTemplate>
</asp:UpdatePanel></TD><TD width="1%"></TD></TR><TR><TD width="20%"></TD><TD align=left colSpan=2></TD></TR></TBODY></TABLE></TD><TD vAlign=top width="50%"><TABLE cellSpacing=0 cellPadding=0 width="100%" border=0><TBODY><TR><TD style="HEIGHT: 19px" class="lbl" width="30%">Against</TD><TD style="HEIGHT: 19px" width="65%"><asp:DropDownList id="cboAgainst" runat="server" onchange="fnagainstgrid();" CssClass="txtbox" Width="65%">
<asp:listitem value="1">Sales</asp:listitem>
<asp:listitem value="2">Advance</asp:listitem>
</asp:DropDownList></TD><TD style="HEIGHT: 19px" width="5%"></TD></TR><TR><TD>&nbsp;</TD><TD><asp:Label id="lblagainst" runat="server" cssclass="lbl_red"></asp:Label> </TD></TR></TBODY></TABLE></TD></TR></TBODY></TABLE></TD></TR><TR><TD><TABLE cellSpacing=0 cellPadding=0 width="100%" border=0><TBODY><TR><TD height=20></TD></TR>



<tr><td align="center">
<asp:updatepanel id="pnlLblError" runat="server" updateMode="Conditional">
<contentTemplate>
<asp:Label id="lblErr" runat="server" cssclass="error_msg"></asp:Label>
</contentTemplate></asp:updatepanel>
</td></tr>

<TR><TD align=center><asp:UpdatePanel id="pnlgrid" runat="server" UpdateMode="Conditional"><ContentTemplate><usrctrl:GRID id="THIRDLEVEL" runat="server"></usrctrl:GRID></ContentTemplate>
</asp:UpdatePanel></TD></TR><TR><TD height=20></TD></TR></TBODY></TABLE></TD></TR><!--botttom--><TR><TD><TABLE cellSpacing=0 cellPadding=0 width="100%" border=0><TBODY><TR><TD vAlign=top width="50%"><TABLE cellSpacing=0 cellPadding=0 width="100%" border=0><TBODY><TR><TD class="lbl" width="29%">Un Adjust Amt</TD><TD width="69%"><asp:UpdatePanel id="pnlUnAdjAmount" runat="server" UpdateMode="Conditional"><ContentTemplate>
<asp:TextBox id="txtUnAdjAmt" runat="server" Width="39%" CssClass="txtbox" Enabled="False" __designer:wfdid="w1"></asp:TextBox>
</ContentTemplate>
</asp:UpdatePanel></TD><TD width="1%"></TD></TR></TBODY></TABLE></TD><TD vAlign=top width="50%"><TABLE cellSpacing=0 cellPadding=0 width="100%" border=0><TBODY><TR><TD class="lbl" width="30%">Narration</TD><TD width="65%"><asp:TextBox id="txtNarration" runat="server" CssClass="txtbox" Width="100%" TextMode="MultiLine" Height="40"></asp:TextBox></TD><TD width="5%"></TD></TR></TBODY></TABLE></TD></TR></TBODY></TABLE></TD></TR><TR><TD height=20></TD></TR><TR><TD align=center><asp:UpdatePanel id="UpdatePanelCtrl" runat="server">
<ContentTemplate>
 <usrctrl:AMDVC id="AMDVC" runat="server"></usrctrl:AMDVC>
</ContentTemplate>
</asp:UpdatePanel> </TD></TR><TR><TD height=20></TD></TR><!--End Bottom--></TBODY></TABLE>
</ContentTemplate>
</asp:UpdatePanel>
</div>
<br />
</asp:Content>

