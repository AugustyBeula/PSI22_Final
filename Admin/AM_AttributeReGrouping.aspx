<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="AM_AttributeReGrouping.aspx.vb" Inherits="Admin_AM_AttributeReGrouping" title="Attribute Regrouping" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC"	Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx"    %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<br />
<script language='JavaScript' src='../js/AttributeReGrouping.js' type='text/javascript'></script>  
<script language='JavaScript' src='../js/ideavalidation.js' type='text/javascript'></script> 
<script language='JavaScript' src='../js/UsrCtrl.js' type='text/javascript'></script> 
<%--<asp:ScriptReference Path="../Js/ideavalidation.js">
<asp:ScriptReference Path="../Js/UsrCtrl.js">--%>
<asp:ScriptManager id="ScriptManager1" runat="server">
</asp:ScriptManager>
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
<contenttemplate>
<TABLE class="bor_table" cellSpacing=0 cellPadding=0 width=853 align=center border=0><TBODY><TR><TD class="head" style="height: 19px">Attribute Re-Grouping</TD></TR><TR><TD height=20><asp:HiddenField id="HiddendrpPropertygroup" runat="server"></asp:HiddenField> <asp:HiddenField id="HiddendrpPropertyValue" runat="server"></asp:HiddenField> </TD></TR><TR><TD><TABLE cellSpacing=0 cellPadding=0 width=750 align=center border=0><TBODY><TR><TD class="lbl" width=100>Attribute Groups</TD><TD width=110><asp:DropDownList id="cboAttributeGroups" tabIndex=1 runat="server" AutoPostBack="True" CssClass="txtbox" Width="100"></asp:DropDownList></TD><TD class="lbl" width=60>Attribute</TD><TD width=110><asp:UpdatePanel id="pnlAttributes" runat="server" UpdateMode="Conditional"><ContentTemplate>
<asp:DropDownList id="cboAttribute" runat="server" AutoPostBack="True" CssClass="txtbox" Width="100" TabIndex="2">
<asp:ListItem Value="-1" Text="Select"></asp:ListItem>
</asp:DropDownList> 
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="cboAttributeGroups" EventName="SelectedIndexChanged"></asp:AsyncPostBackTrigger>
</Triggers>
</asp:UpdatePanel> </TD><TD class="lbl" width=100>Attribute Value</TD><TD width=270><asp:UpdatePanel id="pnlAttributeValues" runat="server" UpdateMode="Conditional"><ContentTemplate>
<asp:DropDownList id="cboAttributeValueFilter" runat="server" AutoPostBack="True"  CssClass="txtbox" Width="250" TabIndex="3">
<asp:ListItem Value="-1" Text="Select"></asp:ListItem>
</asp:DropDownList> 
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="cboAttribute" EventName="SelectedIndexChanged"></asp:AsyncPostBackTrigger>
</Triggers>
</asp:UpdatePanel> </TD></TR>
<TR><TD height=20></TD></TR>
<TR><TD class="lbl" width=100>Property Groups</TD><TD width=110><asp:DropDownList id="cboPropertyGroups" tabIndex=1 runat="server" AutoPostBack="True" CssClass="txtbox" Width="100"></asp:DropDownList></TD><TD class="lbl" width=60>Property</TD><TD width=110><asp:UpdatePanel id="pnlProperties" runat="server" UpdateMode="Conditional"><ContentTemplate>
<asp:DropDownList id="cboProperty" runat="server" AutoPostBack="True" CssClass="txtbox" Width="100" TabIndex="2">
<asp:ListItem Value="-1" Text="Select"></asp:ListItem>
</asp:DropDownList> 
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="cboPropertyGroups" EventName="SelectedIndexChanged"></asp:AsyncPostBackTrigger>
</Triggers>
</asp:UpdatePanel> </TD><TD class="lbl" width=100>Property Value</TD><TD width=270><asp:UpdatePanel id="pnlPropertyValues" runat="server" UpdateMode="Conditional"><ContentTemplate>
<asp:DropDownList id="cboPropertyValueFilter" runat="server" AutoPostBack="True"  CssClass="txtbox" Width="250" TabIndex="3">
<asp:ListItem Value="-1" Text="Select"></asp:ListItem>
</asp:DropDownList> 
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="cboProperty" EventName="SelectedIndexChanged"></asp:AsyncPostBackTrigger>
</Triggers>
</asp:UpdatePanel> </TD></TR>
</TBODY></TABLE></TD></TR><TR><TD height=20></TD></TR>
<TR><TD height=20></TD></TR>
<TR><TD style="HEIGHT: 19px" align=center><asp:Button id="btnLoad" tabIndex=4 runat="Server" Width="60" onClientClick="return bntLoad_Click();" cssclass="btn" text="Load"></asp:Button> </TD></TR><TR><TD height=20></TD></TR><TR><TD><TABLE cellSpacing=0 cellPadding=0 width=650 align=center border=0><TBODY><TR><TD width=100></TD><!--left--><TD vAlign=top><TABLE cellSpacing=0 cellPadding=0 width=200 border=0><TBODY><TR><TD class="lbl_pro_group"><asp:Label id="lblItems" runat="server" Text="Items"></asp:Label></TD></TR><TR><TD height=5></TD></TR><TR><TD><asp:UpdatePanel id="pnlItems" runat="server" UpdateMode="Conditional"><ContentTemplate>
<asp:ListBox id="lstItems" tabIndex=5 runat="server" CssClass="listbox" SelectionMode="Multiple"></asp:ListBox> 
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="btnLeft" EventName="Click"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="btnRight" EventName="Click"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="cboAttribute" EventName="SelectedIndexChanged"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="cboAttributeValueFilter" EventName="SelectedIndexChanged"></asp:AsyncPostBackTrigger>
</Triggers>
</asp:UpdatePanel> </TD></TR></TBODY></TABLE></TD><!--end left--><!--middle--><TD vAlign=middle align=center><TABLE cellSpacing=0 cellPadding=0 width=50 align=center border=0><TBODY><TR><TD>
<asp:ImageButton id="btnLeft" tabIndex=6 onClientClick = "return fnbtnLeft_Click();" onclick="btnLeft_Click" runat="server" ImageUrl="../images/arrow.jpg"></asp:ImageButton></TD></TR><TR><TD height=10></TD></TR>
<TR><TD><asp:ImageButton id="btnRight" tabIndex=7 onClientClick = "return fnbtnRight_Click();"  runat="server" ImageUrl="../images/arrow1.jpg"></asp:ImageButton></TD></TR></TBODY></TABLE></TD><!--endmiddle--><!--right--><TD><TABLE cellSpacing=0 cellPadding=0 width=300 border=0><TBODY><TR><TD class="lbl_pro_group"><asp:Label id="lblSelectedItems" runat="server" Text="Selected Items"></asp:Label></TD></TR><TR><TD height=5></TD></TR><TR><TD><asp:UpdatePanel id="pnlSelectedItems" runat="server" UpdateMode="Conditional"><ContentTemplate>
<asp:ListBox id="lstSelectedItems" runat="server" CssClass="listbox" SelectionMode="Multiple" TabIndex="8"></asp:ListBox> 
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="btnLeft" EventName="Click"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="btnRight" EventName="Click"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="cboAttribute" EventName="SelectedIndexChanged"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="cboAttributeValueFilter" EventName="SelectedIndexChanged"></asp:AsyncPostBackTrigger>
</Triggers>
</asp:UpdatePanel> </TD></TR></TBODY></TABLE></TD><!--end right--></TR></TBODY></TABLE></TD></TR><TR><TD height=20></TD></TR><TR><TD><TABLE cellSpacing=0 cellPadding=0 width=750 border=0><TBODY><TR><TD class="lbl" width=145><asp:Label id="lblAttributeValue" runat="server" Text="New Attribute Value"></asp:Label></TD><TD width=605><asp:UpdatePanel id="pnlAttributeValue" runat="server" UpdateMode="Conditional"><ContentTemplate>
<asp:DropDownList id="cboAttributeValue" tabIndex=9 runat="server" CssClass="txtbox" Width="274">
<asp:ListItem Value="-1" Text="Select"></asp:ListItem>
</asp:DropDownList> 
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="cboAttribute" EventName="SelectedIndexChanged"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="cboAttributeValueFilter" EventName="SelectedIndexChanged"></asp:AsyncPostBackTrigger>
</Triggers>
</asp:UpdatePanel> </TD></TR>
</TBODY></TABLE></TD></TR><TR><TD height=10></TD></TR><TR><TD align=center><asp:UpdatePanel id="pnlProgressImage" runat="server" UpdateMode="Conditional"><ContentTemplate>
<asp:UpdateProgress id="udpMsg" runat="server"><ProgressTemplate>
<IMG src="../images/Progress.gif" />&nbsp; 
</ProgressTemplate>
</asp:UpdateProgress> 
</ContentTemplate>
</asp:UpdatePanel> </TD></TR><TR><TD height=20></TD></TR><TR><TD class="hiddencol" align=center>
<usrctrl:AMDVC id="AMDVC" runat="server"></usrctrl:AMDVC> </TD></TR><TR><TD><TABLE cellSpacing=0 cellPadding=0 width=120 align=center border=0><TBODY><TR><TD><asp:Button id="btnUpdate" tabIndex=10 runat="server" cssclass="btn" Text="Update" onclientClick="return btnUpdate_Click();" width="55"></asp:Button></TD><TD><asp:Button id="btnUpdateReset" tabIndex=11 runat="server" cssclass="btn" Text="Reset" width="55" onClientlick="return btnUpdateReset_Click();"></asp:Button></TD></TR></TBODY></TABLE></TD></TR><TR><TD height=10></TD></TR><TR><TD align=center><asp:Label id="lblErrorMsg" runat="server" cssclass="error_msg"></asp:Label></TD></TR><TR><TD height=15></TD></TR></TBODY></TABLE>
</contenttemplate>
</asp:UpdatePanel>
<usrctrl:Color id="GridColor" runat="server"></usrctrl:Color>
<br/>
</asp:Content>

