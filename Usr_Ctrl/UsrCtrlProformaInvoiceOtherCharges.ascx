<%@ Control Language="VB" AutoEventWireup="false" CodeFile="UsrCtrlProformaInvoiceOtherCharges.ascx.vb" Inherits="UsrCtrlProformaInvoiceOtherCharges" %>
<%@ Register TagPrefix="usrctrl" TagName="SECOND" Src="~/usr_ctrl/usrctrlproformaotherchargesgrid.ascx"%>
<!---IdeaGridVer6.ascx - working fine jan 18--> 
      <asp:UpdatePanel runat ="server" ID="UpdatePanelSecond" ><ContentTemplate>
   <table><tr><td>  <usrctrl:SECOND id="SECONDLEVEL" runat="server"></usrctrl:SECOND>
                     
      <asp:HiddenField ID="HiddenSecondLevel" runat="server" OnValueChanged="sb_LoadItems" />
      <asp:TextBox ID="txtChangeIndex"  Text="0" runat="server" cssclass="hiddencol"></asp:TextBox>
      <asp:TextBox ID="txtPostBackFlag"  Text="0" runat="server" cssclass="hiddencol"></asp:TextBox>
    
      <asp:HiddenField ID="hidMaxUomScale" runat="server"/>
       </td></tr>
</table>
</ContentTemplate> 
</asp:UpdatePanel>