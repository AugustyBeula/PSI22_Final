<%@ control language="VB" autoeventwireup="false" inherits="usrctrl_IdeaGridVer19, IdeaGrid_deploy" %>
 <script language="javascript" src="../js/ideavalidation.js"></script>
<link href="../CSS/GridStyle.css" rel="stylesheet" type="text/css" />
<asp:UpdatePanel runat="server" ID="UpdatePanelFirstLevel" UpdateMode="Conditional"><ContentTemplate>
 <table border="0" width ="100%" cellpadding="0" cellspacing="0">
    <tr>
        <td  align="left">
            
            <asp:Label ID="lblerrmsg" runat="server"  CssClass ="error_msg"></asp:Label><asp:HiddenField ID="HiddenFieldFirstLevel" runat="server" />
            </td>
    </tr>
    <tr>
   <td  width="100%" valign="bottom">
   <table width="100%" border="0" cellpadding="0" cellspacing="0"><tr><td align="left" valign="bottom"><asp:Label ID="lblhead" runat="server" Width="430px" cssclass="lbl_gridHeading"></asp:Label></td>
   <td align="right" valign="bottom">
    <asp:TextBox ID="txtindex" runat="server" cssclass="hiddencol"></asp:TextBox>
         <asp:TextBox ID="txtRowCount" runat="server" Text ="-1" cssclass="hiddencol"></asp:TextBox>
           <asp:TextBox ID="txtKeyData" runat="server" cssclass="hiddencol"></asp:TextBox>
           <asp:HiddenField ID="hidfocus" runat="server"  Value ="0"/>
         <asp:Button ID="GridView_btnAdd" runat="server" accesskey="A" CssClass="btnusrctrl" Text="Add" BorderWidth="1px" onClientClick="return fnGridValidateLabour()" />
         <asp:Button ID="GridView_btnUpdate" runat="server" BorderWidth="1px"  accesskey="U" CssClass="btnusrctrl" Text="Update" Visible="False" onClientClick="return fnGridValidateLabour()" />
         </td><td align="right" valign="bottom" width="55px">
         <asp:button id="btnClear"   runat="server" BorderWidth="1px" Text="Clear" CssClass="btnusrctrl" accesskey="C" CausesValidation="False"></asp:button>
           </td></tr></table>
          </td>
             </tr>
     <tr  width="100%"><td valign="top">
                  <asp:PlaceHolder ID="pl_Controls"  EnableViewState="true" runat="server">
                     </asp:PlaceHolder>
                      <asp:GridView ID="GV_IdeaGrid"   ShowHeaderWhenEmpty="true" runat="server" Width="100%">
                     <HeaderStyle CssClass ="grd_head" />
                      <RowStyle CssClass="grd_content" />
                      <AlternatingRowStyle CssClass="grd_altcolrs" />
                      <FooterStyle CssClass ="grd_head" />
            </asp:GridView>
         
     </td></tr>
</table>
</ContentTemplate>  
</asp:UpdatePanel> 
 
