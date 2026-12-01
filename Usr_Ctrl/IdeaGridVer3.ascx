<%@ control language="VB" autoeventwireup="false" inherits="usrctrl_IdeaGridVer3, IdeaGrid_deploy" %>

<script runat="server">

Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs)

End Sub
</script>

<script language="javascript"  type ="text/javascript" src="../js/ideavalidation.js"></script>
<asp:UpdatePanel runat =server ID=UpdatePanelFirstLevel UpdateMode="Conditional"><ContentTemplate>
 <table border =0 width ="100%">
  
    <tr><td align =center ><asp:Label ID="lblerrmsg" runat="server"></asp:Label><asp:HiddenField ID="HiddenFieldFirstLevel" runat="server" /></td></tr>
    
    
    <tr>
   <td align=left><asp:Label ID="lblhead" runat="server"></asp:Label>&nbsp;<asp:Button ID="GridView_btnAdd" runat="server" Text="Add" BorderWidth="1px"  /><asp:Button ID="GridView_btnUpdate" runat="server" BorderWidth="1px" Text="Update" Visible="False" />
         <asp:button id="btnClear"    visible =false runat="server" BorderWidth="1px" Text="Clear" CausesValidation="False"></asp:button>
         <asp:TextBox ID="txtindex" runat="server" Visible="false"></asp:TextBox>
         <asp:Button ID="btn_GridSearch"  visible =false runat="server" BorderWidth="1px" Text="Search" OnClick="btn_GridSearch_Click"/>
          </td>
             </tr>
     <tr  width=100%><td>
                  <asp:PlaceHolder ID="pl_Controls" EnableViewState=true runat="server">
                     </asp:PlaceHolder>
                      <asp:GridView ID="GV_IdeaGrid" runat="server" Width =100%>
            </asp:GridView>
         
     </td></tr>
</table>
     </ContentTemplate>  
     </asp:UpdatePanel> 
 