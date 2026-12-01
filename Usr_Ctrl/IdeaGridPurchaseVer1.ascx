<%@ Control Language="VB" AutoEventWireup="false" CodeFile="IdeaGridPurchaseVer1.ascx.vb" Inherits="IdeaGridPurchaseVer1" %>
<%@ Register TagPrefix="usrctrl" TagName="SECOND" Src="IdeaGridVer3.ascx"%>
<link href="../css/stylzTran.css" media="all" rel="stylesheet" title="win2k-cold-1"
    type="text/css" />
      <asp:UpdatePanel runat ="server" ID="UpdatePanelSecond" ><ContentTemplate>
 
  <table><tr><td>  <usrctrl:SECOND id="SECONDLEVEL" runat="server"></usrctrl:SECOND>
                     
      <asp:HiddenField ID="HiddenSecondLevel" runat="server" OnValueChanged="sb_LoadItems" />
      <asp:TextBox ID="txtChangeIndex"  Text="0" runat="server"></asp:TextBox>
      <asp:TextBox ID="txtPostBackFlag"  Text="0" runat="server"></asp:TextBox>
    
       </td></tr>
</table>
</ContentTemplate> 
</asp:UpdatePanel> 
 