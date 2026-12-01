<%@ control language="VB" autoeventwireup="false" inherits="usrctrl_IdeaGridVer10, IdeaGrid_deploy" %>
<script language="javascript" src="../js/ideavalidation.js"></script>
<link href="../CSS/GridStyle.css" rel="stylesheet" type="text/css" />
<asp:UpdatePanel runat =server ID=UpdatePanelFirstLevel UpdateMode="Conditional" ><ContentTemplate>
 <table border =0 width=100% cellpadding =0 cellspacing =0>
    <tr>
        <td  align =center>
           
            <asp:Label ID="lblerrmsg" CssClass ="error_msg"  runat="server"></asp:Label><asp:HiddenField ID="HiddenFieldFirstLevel" runat="server" />
            </td>
    </tr>
    <tr>
   <td align=right width=100% nowrap=true valign =bottom>
       <table border=0 width=100% cellpadding =0 cellspacing =0><tr>
       <td align =left><asp:Label ID="lblhead"  CssClass ="lbl_grid" runat="server" Width="430px"></asp:Label></td>
       <td align =right>   <asp:TextBox ID="txtindex" runat="server" cssclass=hiddencol></asp:TextBox>
         <asp:TextBox ID="txtRowCount" runat="server" Text ="-1" cssclass=hiddencol></asp:TextBox>
           <asp:TextBox ID="txtKeyData" runat="server" cssclass=hiddencol></asp:TextBox> <asp:Button ID="GridView_btnAdd" runat="server"  accesskey="A" CssClass=btnusrctrl Text="Add" BorderWidth="1px" onClientClick="return fnGridValidate()"   />
         <asp:Button ID="GridView_btnUpdate" runat="server"  accesskey="U" CssClass=btnusrctrl  BorderWidth="1px" Text="Update"  onClientClick="return fnGridValidate()"  Visible="False" />
         </td><td align=right width=55px>
         <asp:button id="btnClear"   runat="server" CssClass=btnusrctrl accesskey="C" BorderWidth="1px" Text="Clear" CausesValidation="False"></asp:button>
        </td>
           </tr> 
           </table> 
          </td>
             </tr>
     <tr><td width=100% valign =top>
                  <asp:PlaceHolder ID="pl_Controls"  EnableViewState=true runat="server">
                     </asp:PlaceHolder>
                      <asp:GridView ID="GV_IdeaGrid"   ShowHeaderWhenEmpty="true" runat="server" Width =100%>
                        <HeaderStyle CssClass =grd_head />
                      <RowStyle CssClass=grd_content />
                      <AlternatingRowStyle CssClass=grd_altcolrs />
                      <FooterStyle CssClass ="grd_head" />
            </asp:GridView>
         
     </td></tr>
</table>
     </ContentTemplate>  
     </asp:UpdatePanel> 
 
