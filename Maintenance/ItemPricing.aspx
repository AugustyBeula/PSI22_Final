<%@ Page Language="VB" AutoEventWireup="false" MasterPageFile="~/General/Transaction.master" CodeFile="ItemPricing.aspx.vb" Inherits="Masters_ItemPricing" %>
<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGridVer10.ascx"%>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer1.1.ascx"%>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script language='javascript' src="../js/itemPricing.js"></script>
<script language='javascript' src="../js/ideavalidation.js"></script>
<script language='javascript' src="../js/calendar.js"></script>
<script language='javascript' src="../js/calendar-en.js"></script>
<script language='javascript' src="../js/calendar-setup.js"></script>
<script language='javascript' src="../js/Usrctrl.js"></script>
<br />
    <div>
    <asp:ScriptManager ID="ScriptManager1" runat=server>
								      <Services>
<asp:ServiceReference Path="~/webservice/itempricingservice.asmx"></asp:ServiceReference>
</Services>
        <scripts>
</scripts></asp:ScriptManager>
<table border="0" cellpadding="0" cellspacing="0" width="100%" bgcolor="#EBF3FB" class="bor_table">
<tr>
<td bgcolor="#3C7EAE" colspan="2" class="head">Item Pricing</td>
</tr>
<tr>
<td  height="20" colspan="2"></td>
</tr>
 
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="100%">
<tr>
<td>&nbsp;</td>
<td class="lbl">

 </td>
<td><asp:UpdatePanel ID="UpdatePanel2"   UpdateMode="Conditional" runat="server">

 <ContentTemplate>
 <asp:Label id="currentdate" runat="server" text="Select Date"></asp:Label>
 <asp:HiddenField id="hidGridFill" runat="server"></asp:HiddenField>
  <asp:HiddenField ID="hidMaxUomScale" runat="server"/><asp:textbox id="txtreqdt" runat="server" Width="81px" MaxLength="50" BorderWidth="1px" CssClass="txtbox"></asp:textbox>
 <div id="divdt" runat="server" style="position:absolute;">
 <BUTTON style="WIDTH: 21px; HEIGHT: 17px" id="btnreqdt" type=reset causesvalidation="false">...</BUTTON></div> 
</ContentTemplate>
</asp:UpdatePanel>
</td>
<td><asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional"><contenttemplate>
<asp:HiddenField id="hidSessclr" runat="server"></asp:HiddenField>Branch <asp:DropDownList id="ddpBranch" runat="server"></asp:DropDownList>&nbsp;<asp:Button id="btnLoadList" runat="server" CssClass="btn" onclientclick="return fn_BranchChange();" Text="Load Grid"></asp:Button> 
</contenttemplate>
                                  </asp:UpdatePanel></td></tr></table> </td>
</tr>

<tr>
<td height="10" colspan="2"></td>
</tr>
<tr>
<td colspan="2"><asp:UpdatePanel ID="UpdatePanelThird" UpdateMode="Conditional" runat=server>
                                   			    <ContentTemplate>
<asp:HiddenField id="HiddenSecondLevel" runat="server" OnValueChanged="sb_LoadItems"></asp:HiddenField>&nbsp; <usrctrl:GRID id="SECONDLEVEL" runat="server"></usrctrl:GRID> 
 <asp:HiddenField id="HidChangeIndex" runat="server"></asp:HiddenField> 
</ContentTemplate>
								    
								</asp:UpdatePanel></td>
</tr>
<tr>
<td colspan="2" height="10"></td>
</tr>
<tr>
<td colspan="2" align="center"><asp:UpdatePanel ID="UpdatePaneltest" runat=server updatemode="conditional"  >
								    <ContentTemplate>
                                        <usrctrl:AMDVC id="AMDVC" runat="server"></usrctrl:AMDVC>
								  
                                     </ContentTemplate>
								</asp:UpdatePanel></td>
</tr>
<tr>
<td height="10"></td>
</tr>
</table></div> 
    <br />
    </asp:Content>

 

    
 