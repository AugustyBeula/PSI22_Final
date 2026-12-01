<%@ Control Language="VB" AutoEventWireup="false" CodeFile="IdeaGRID_Sale_PurVer8.ascx.vb" Inherits="usrctrl_IdeaGRID_Sale_PurVer8" %>
<%@ Register TagPrefix="usrctrl" TagName="SECOND" Src="IdeaGridVer8.ascx"%>
<!---IdeaGridVer6.ascx - working fine jan 18--> 
<link href="../css/stylzTran.css" media="all" rel="stylesheet" title="win2k-cold-1"
    type="text/css" />
      <asp:UpdatePanel runat ="server" ID="UpdatePanelSecond" ><ContentTemplate>
 
  <table><tr><td>  <usrctrl:SECOND id="SECONDLEVEL" runat="server"></usrctrl:SECOND>
                     
      <asp:HiddenField ID="HiddenSecondLevel" runat="server" OnValueChanged="sb_LoadItems" />
      <asp:TextBox ID="txtChangeIndex"  Text="0" runat="server" cssclass=hiddencol></asp:TextBox>
      <asp:TextBox ID="txtPostBackFlag"  Text="0" runat="server" cssclass=hiddencol></asp:TextBox>
    
       </td></tr>
</table>
</ContentTemplate> 
</asp:UpdatePanel> 
 