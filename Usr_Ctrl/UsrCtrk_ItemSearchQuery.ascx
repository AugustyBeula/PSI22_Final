<%@ control language="VB" autoeventwireup="false" inherits="usrctrl_UsrCtrk_ItemSearchQuery, Search2005_deploy" %>
<LINK rel="stylesheet" type="text/css" href="../css/GridStyle.css" />
 <script language =javascript>
   function postBackHiddenField(hiddenFieldID) 
         {
               var hiddenField = $get(hiddenFieldID);
               if (hiddenField)
                {
                   hiddenField.value = (new Date()).getTime();
                   __doPostBack(hiddenFieldID,'');
                }
         }
 function fnSelect()
 {
 
   postBackHiddenField('IdeatecMaster_ContentPlaceHolder1_HiddenSecondLevel');
 }
 function fnChange(ctrl,uomscale)
 {
 ctrl.value =custRound(ctrl.value,uomscale);
 }
  function fnGeneral1()
 {
      var masterctrl="IdeatecTransaction";
      var contentholder="ContentPlaceHolder1";
      var PagectrlBasestr=masterctrl +"_" + contentholder+"_"  ;
      GV_Items=document.getElementById(PagectrlBasestr+"GVItems");  
//       for(i=0;i<GV_Items.rows.length-1;i++)
//       {
//  
//        GV_Items.rows(i).cells(8).style.display="none";
//        GV_Items.rows(i).cells(7).style.display="none";
//        GV_Items.rows(i).cells(6).style.display="none";
//        GV_Items.rows(i).cells(5).style.display="none";
//        GV_Items.rows(i).cells(4).style.display="none";
//        GV_Items.rows(i).cells(0).style.display="none";
//        }

 }
  function RequestHandlerload() 
                {
                
                  Sys.WebForms.PageRequestManager.getInstance().add_endRequest(fnGeneral1);
                } 
                function fnGeneral()
                {
//                 var masterctrl="IdeatecTransaction";
//      var contentholder="ContentPlaceHolder1";
//      var PagectrlBasestr=masterctrl +"_" + contentholder+"_"  ;
//      GV_Items=document.getElementById(PagectrlBasestr+"GVItems"); 
//      if(GV_Items!=null)
//      {
//               for(i=0;i<GV_Items.rows.length-1;i++)
//       {
//  
//        GV_Items.rows(i).cells(8).style.display="table-cell";
//        GV_Items.rows(i).cells(7).style.display="table-cell";
//        GV_Items.rows(i).cells(6).style.display="table-cell";
//        GV_Items.rows(i).cells(5).style.display="table-cell";
//        GV_Items.rows(i).cells(4).style.display="table-cell";
//        GV_Items.rows(i).cells(0).style.display="table-cell";
//        }
//        }
                }
            
 </script>
<TABLE  cellSpacing=0 cellPadding=0 width="850" align=center bgcolor="#9DC7F6" border=0><TBODY>
 
<TR><TD colSpan=6>
<asp:Label id="Label1" runat="server"  CssClass="hiddencol" Text="Label"></asp:Label></TD></TR>
<tr><td align=center class="hiddencol" colspan="6">
<asp:Button ID="btnSelect" runat="server" CssClass="btn" Text="Select" />
    <asp:Button ID="Button1" runat="server" CssClass="btn" Text="Select All " /></td></tr>
<tr><td colspan="6">
<asp:UpdatePanel id="UpdatePanel1" updatemode=conditional runat="server">
     <contenttemplate>
      <asp:HiddenField id="hidQuery" runat="server"></asp:HiddenField>
<table> 
<TR>
<TD align="right" class="lbl" width="100">Part Number</TD>
<TD align="left" width="200"><asp:TextBox id="txtCode" runat="server" CssClass="txtbox" Width="180"></asp:TextBox></TD>
<TD class="lbl" align="right" width="50">Name</TD>
<TD align="left" width="200"><asp:TextBox id="txtName" runat="server" CssClass="txtbox" Width="180"></asp:TextBox></TD>
<TD class="lbl" align="right" width="110">Property Group</TD>
<TD align="left" width="195"><asp:DropDownList id="cboPropertyGroup" runat="server"  AutoPostBack=true  CssClass="txtbox"></asp:DropDownList></TD>
</TR>
<TR><TD class="lbl" colSpan=6><asp:Label id="lblerrmsg" runat="server" ></asp:Label></TD>
</TR><TR><TD class="lbl"></TD><TD></TD><TD class="lbl"></TD>
<TD Class="hiddencol">

<asp:Button id="btnSearch" runat="server" Text="Search" CssClass="btn" BorderWidth="1px"></asp:Button> 
<asp:Button id="btnClear" onclick="btnClear_Click" runat="server" Text="Clear" CssClass="btn" BorderWidth="1px"></asp:Button> 
 
</TD><TD align=right colspan=2>
    </TD>
 </TR><TR><TD colSpan=6> 
  
    <asp:datalist runat=server id=GVProperties RepeatColumns =3  RepeatDirection=Horizontal>
      <HeaderTemplate>
 <table width="850" border="0" cellspacing="2" cellpadding="0">   <tr align =left>
</HeaderTemplate><ItemTemplate>
    <td align=right class="lbl"><label id=lblpropertyid runat =server  class ="hiddencol" ><%#Container.DataItem("propertyid")%></label>
    <label id=lbltype runat =server  class ="hiddencol"><%#Container.DataItem("type")%></label>
    <label id=lblname runat =server class ="hiddencol"><%#Container.DataItem("name")%></label><%#Container.DataItem("name")%></td>
    <td><asp:TextBox runat=server  CssClass ="txtbox" ID="propertyvalue"></asp:TextBox></td>
 </ItemTemplate><FooterTemplate> </tr>
 </table>
</FooterTemplate>
    </asp:datalist> 
 
    </TD></TR><TR><TD align=center colSpan=6>
      
    <asp:GridView id="GVItems" runat="server" PageSize="10" OnPageIndexChanging="grdView_PageIndexChanging" AllowPaging="true" AutoGenerateSelectButton="false" AutoGenerateEditButton="false" AutoGenerateDeleteButton="false">
       <HeaderStyle CssClass =grd_head />
                      <RowStyle CssClass=grd_altcolrs />
                      <AlternatingRowStyle CssClass=grd_content />
                      <FooterStyle CssClass ="grd_head" />
    </asp:GridView>

    </TD></TR></TBODY></TABLE>
    
         </contenttemplate>
    </asp:UpdatePanel>

 </td></tr>
 </TBODY>
 </table>
  
<script language=javascript >
 fnGeneral1();
</script>