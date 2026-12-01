<%@ control language="VB" autoeventwireup="false" inherits="usrctrl_IdeaGridVer16, IdeaGrid_deploy" %>
<script language="javascript" src="../js/ideavalidation.js"></script>
<link href="../CSS/GridStyle.css" rel="stylesheet" type="text/css" />
<asp:UpdatePanel runat =server ID=UpdatePanelFirstLevel UpdateMode="Conditional"><ContentTemplate>
 <table border =0 width ="100%">
    <tr>
        <td  align =left>
            <asp:Label ID="lblhead" runat="server" Width="430px"></asp:Label>
            <asp:Label ID="lblerrmsg" runat="server"></asp:Label><asp:HiddenField ID="HiddenFieldFirstLevel" runat="server" />
            </td>
    </tr>
    <tr>
   <td align=right>
     <input type="button" runat="server" id="btnRate" value="Rate" />
    <input type=button ID="GridView_btnAdd" runat="server" Text="Add" BorderWidth="1px" />
    <input type=button ID="GridView_btnUpdate" runat="server" Text="Update" BorderWidth="1px" />
         <asp:Button ID="GridView_btnAdd1" cssclass="hiddencol" runat="server" Text="Add" BorderWidth="1px"  />
         <asp:Button ID="GridView_btnUpdate1" runat="server" BorderWidth="1px" Text="Update" Visible="False" />
         <asp:button id="btnClear"   runat="server" BorderWidth="1px" Text="Clear" CausesValidation="False"></asp:button>
         <asp:TextBox ID="txtindex" runat="server" cssclass="hiddencol"></asp:TextBox>
         <asp:TextBox ID="txtRowCount" runat="server" Text ="-1" cssclass="hiddencol"></asp:TextBox>
           <asp:TextBox ID="txtKeyData" runat="server" cssclass="hiddencol"></asp:TextBox>
           <asp:HiddenField ID="hidfocus" runat="server"  Value ="0"/>
            <asp:HiddenField ID="hidAddXML" runat="server"  Value =""/>
            <asp:HiddenField ID="hidUpdateXML" runat="server"  Value =""/>
          </td>
             </tr>
     <tr  width=100%><td>
                  <asp:PlaceHolder ID="pl_Controls"  EnableViewState=true runat="server">
                     </asp:PlaceHolder>
                     <div id="grid">
                      <asp:GridView ID="GV_IdeaGrid" UseAccessibleHeader=true  ShowHeaderWhenEmpty="true" runat="server"   Width =100%>
                        <HeaderStyle CssClass =grd_head />
                      <RowStyle CssClass=grd_content />
                      <AlternatingRowStyle CssClass=grd_altcolrs />
            </asp:GridView>
            </div>
            <asp:literal runat="server" id="ltCallback" />
          <script type="text/javascript"> 
function EndGetData(arg)
{
alert(arg);
 document.getElementById("grid").innerHTML = arg;
}

</script> 

 
     </td></tr>
</table>
     </ContentTemplate>  
     </asp:UpdatePanel> 
 
