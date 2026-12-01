<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="Physical_stock.aspx.vb" Inherits="Physical_stock_" %>
<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGridVer10.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer1.1.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceholder1" Runat="Server">
<br />
<script language='javascript' src="../js/Physicalstock.js"></script>
<script language='javascript' src="../js/ideavalidation.js"></script>
<script language='javascript' src="../js/calendar.js"></script>
<script language='javascript' src="../js/calendar-en.js"></script>
<script language='javascript' src="../js/calendar-setup.js"></script>
<script language='javascript' src="../js/Usrctrl.js"></script>
    <div >

        <asp:ScriptManager ID="ScriptManager1" runat="server">
            <services>
<asp:ServiceReference Path="~/webservice/PhysicalST.asmx"></asp:ServiceReference>
</services>
      <%--      <scripts>
<asp:ScriptReference Path="../js/ideavalidation.js"></asp:ScriptReference>
<asp:ScriptReference Path="../js/calendar.js"></asp:ScriptReference>
<asp:ScriptReference Path="../js/calendar-en.js"></asp:ScriptReference>
<asp:ScriptReference Path="../js/calendar-setup.js"></asp:ScriptReference>

</scripts>--%>
        </asp:ScriptManager>
        <table border="0" cellpadding="0" cellspacing="0" width="90%" align="center" bgcolor="#EBF3FB" class="bor_table">
        <asp:HiddenField id="hidGridFill" runat="server"></asp:HiddenField>
        <asp:HiddenField id="hidyear" runat="server"></asp:HiddenField>
         <asp:HiddenField ID="hidMaxUomScale" runat="server"/>
            <input id="hidDate" type="hidden" runat="server" />
         
		<tr>
<td bgcolor="#3C7EAE" class="head">Physical Stock</td>
</tr>
		
		<tr>
		<td height="20"></td>
		</tr>
		<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="600" align="center">
<tr><td>
        <asp:UpdatePanel ID="UpdatePanel2"   UpdateMode="Conditional" runat="server">
        <ContentTemplate>
            
        Date:<asp:textbox id="txtreqdt" runat="server" BorderWidth="1px" MaxLength="50" Width="81px" enabled="false"></asp:textbox><div id="divdt" runat="server" style="position:absolute;"><BUTTON  causesvalidation=false  class="btn" id="btnreqdt" type=reset>...</BUTTON></div>
        </ContentTemplate>
        </asp:UpdatePanel>
        </td>
        <td>
         <asp:UpdatePanel ID="UpdatePaneldrop"   UpdateMode="Conditional" runat="server">
        <ContentTemplate>
        
          </ContentTemplate>
        </asp:UpdatePanel>
        </td>
        </tr><tr><td colspan =2>
        <asp:UpdatePanel ID="UpdatePanel1"   UpdateMode="Conditional" runat="server">
        <ContentTemplate>
        <asp:HiddenField id="hidSessclr" runat="server"></asp:HiddenField>
        <asp:HiddenField id="HiddenSecondLevel" runat="server" OnValueChanged="sb_LoadItems"></asp:HiddenField>
 <asp:HiddenField id="HidChangeIndex" runat="server"></asp:HiddenField> 
  <INPUT id="Hi_PID" type=hidden runat="server" />
        <table><tr><td>Branch:</td><td><asp:DropDownList id="ddpBranch" runat="server"></asp:DropDownList></td>
        <td>Stock Point:</td>
        <td align=left> <asp:DropDownList id="ddpPhyStock" runat="server"></asp:DropDownList>&nbsp;
        <asp:Button runat="server" id="btnLoadList" text="Load List" cssclass="btn"/></td>
        </tr> 
  <TR align=center><TD colSpan=4><usrctrl:GRID id="SECONDLEVEL" runat="server" __designer:wfdid="w49"></usrctrl:GRID>

  <BR /><asp:Label id="lblerr" runat="server" __designer:wfdid="w50"></asp:Label></TD></TR>
  <tr><td colspan =4 align=center>
    </td></tr>
  </TABLE>

</ContentTemplate>
            <triggers>
<asp:AsyncPostBackTrigger ControlID="txtreqdt"></asp:AsyncPostBackTrigger>
</triggers>
        </asp:UpdatePanel>&nbsp;&nbsp;<br />
        <asp:UpdatePanel id="UpdatePanelCtrl" updatemode="conditional" runat="server">
<ContentTemplate>
 <usrctrl:AMDVC id="AMDVC" runat="server"></usrctrl:AMDVC>
</ContentTemplate>
</asp:UpdatePanel>
        </td></tr></table> </td></tr></table> 
        </div></br>
        
     
 
</asp:Content>
