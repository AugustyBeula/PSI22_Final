<%@ control language="VB" autoeventwireup="false" inherits="IdeaGridVer1, IdeaGrid_deploy" %>
	<LINK title="win2k-cold-1" media="all" href="../css/stylzTran.css" type="text/css" rel="stylesheet">
	 
		 <script language="javascript" src="../js/ideavalidation.js"></script>
 
		
		<script type=”text/javascript”>
var prm = Sys.WebForms.PageRequestManager.getInstance();
prm.add_initializeRequest(initializeRequest);
prm.add_initializeRequest(fnopen);
function initializeRequest(sender, args)
{
    args.set_cancel(!confirm(‘Are you sure?’));
}
function fnupdate()
{
__doPostBack('UpdatePanel1', '');
return false;
}
function fnopen(sender, args)
{
 args.set_cancel(!confirm(‘Are you sure?’));
}
 
</script>
<table border =1><tr><td>
		   
		                <asp:UpdatePanel runat =server ID="UpdatePanel2"  UpdateMode="Conditional"><ContentTemplate>
 
<table border =1>
    <tr>
        <td  >
            <asp:Label ID="lblhead" runat="server" Width="430px"></asp:Label></td>
    </tr>
    <tr>
                 <td>
                     
           
                         <asp:Button ID="GridView_btnAdd" runat="server" Text="Add" BorderWidth="1px"  />
         <asp:Button ID="GridView_btnUpdate" runat="server" BorderWidth="1px" Text="Update" Visible="False" />
         <asp:button id="btnClear"   runat="server" BorderWidth="1px" Text="Clear" CausesValidation="False"></asp:button>
                     <asp:TextBox ID="txtindex" runat="server" Visible="False"></asp:TextBox>
                     <asp:Button ID="btn_GridSearch" runat="server" BorderWidth="1px" Text="Search" OnClick="btn_GridSearch_Click"/>
                     <asp:HiddenField ID="HiddenField2" runat="server" />
                     </td>
             </tr>
   
     <tr><td >
       
         <table border =1>
          
         <tr><td> </td></tr>
         
             
         <tr><td>
                     <asp:PlaceHolder ID="PlaceHolder1" EnableViewState=true runat="server">
                     </asp:PlaceHolder>
                      <asp:HiddenField ID="HiddenField1" Value ="test" runat="server" />
           </td>
               
             </tr>
         </table>
         
     </td></tr>
    <tr>
        <td style="width: 896px">
            <asp:Label ID="lblerrmsg" runat="server"></asp:Label>
            
            </td>
    </tr>
   
    <tr>
        <td style="width: 896px">
        </td>
    </tr>
</table>
     </ContentTemplate>  
                    </asp:UpdatePanel> 
                          
      </td></tr> 
      <tr><td align=left>
                       <asp:UpdatePanel runat =server ID="UpdatePanel1"><ContentTemplate>
                       <table>
                        <tr>
        <td style="width: 896px; height: 154px;" align=center>  
                <asp:GridView ID="GridView1" runat="server"   Width =100%>
            </asp:GridView>
  
        </td>
    </tr>
                       </table>
     </ContentTemplate>  
                    </asp:UpdatePanel> 
               </td></tr></table>      