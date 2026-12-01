<%@ control language="VB" autoeventwireup="false" inherits="usrctrl_IdeaGridVer19, IdeaGrid_deploy" %>
<script language="javascript" src="../js/ideavalidation.js"></script>
<link href="../CSS/GridStyle.css" rel="stylesheet" type="text/css" />
<script language =javascript >
 var currentRowId = 0;    
        function SelectRow()
        {
            if (event.keyCode == 40)
                MarkRow(currentRowId+1);
            else if (event.keyCode == 38)
                MarkRow(currentRowId-1);
        }   
        function MarkRow(rowId)
        {
            if (document.getElementById(rowId) == null)
                return;
            if (document.getElementById(currentRowId) != null )
                document.getElementById(currentRowId).style.backgroundColor = '#ffffff';
            currentRowId = rowId;
            document.getElementById(rowId).style.backgroundColor = '#ff0000';
        }   
</script>
<asp:UpdatePanel runat =server ID=UpdatePanelFirstLevel  UpdateMode="Conditional"><ContentTemplate>
  <table border =0 width ="100%" cellpadding =0 cellspacing =0>
    <tr>
        <td  align =left>
           
            <asp:Label ID="lblerrmsg" runat="server"  CssClass ="error_msg" ></asp:Label><asp:HiddenField ID="HiddenFieldFirstLevel" runat="server" />
            </td>
    </tr>
    <tr>
   <td  width=100% valign =bottom>
         <table border=0 width=100% cellpadding =0 cellspacing =0>
         <tr><td align =left><asp:Label ID="lblhead" runat="server" Width="430px"  CssClass=lbl_gridHeading></asp:Label></td><td align =right> 
           <asp:TextBox ID="txtindex" runat="server" cssclass=hiddencol></asp:TextBox>
         <asp:TextBox ID="txtRowCount" runat="server" Text ="-1" cssclass=hiddencol></asp:TextBox>
           <asp:TextBox ID="txtKeyData" runat="server" cssclass=hiddencol></asp:TextBox>
            <asp:HiddenField ID="hidfocus" runat="server"  Value ="0"/>
           <asp:Button ID="GridView_btnAdd" runat="server"  accesskey="A" CssClass=btnusrctrl Text="Add" BorderWidth="1px" onClientClick="return fnGridValidate()"   />
         <asp:Button ID="GridView_btnUpdate" runat="server"  accesskey="U" CssClass=btnusrctrl  BorderWidth="1px" Text="Update"  onClientClick="return fnGridValidate()"  Visible="False" />
         </td> 
         <td  align=right width=55px> 
         <asp:button id="btnClear"   runat="server" CssClass=btnusrctrl accesskey="C" BorderWidth="1px" Text="Clear" CausesValidation="False"></asp:button>
       </td>
            </tr> 
            </table> 
          </td>
             </tr>
     <tr  width=100%><td valign =top>
                  <asp:PlaceHolder ID="pl_Controls"  EnableViewState=true runat="server">
                     </asp:PlaceHolder>
                      <asp:GridView ID="GV_IdeaGrid"   ShowHeaderWhenEmpty="true" runat="server"   Width =100%>
                     <HeaderStyle CssClass =grd_head />
                      <RowStyle CssClass=grd_content />
                      <AlternatingRowStyle CssClass=grd_altcolrs />
                      <FooterStyle CssClass ="grd_head" />
            </asp:GridView>
         
     </td></tr>
</table>
     </ContentTemplate>  
     </asp:UpdatePanel> 
 
