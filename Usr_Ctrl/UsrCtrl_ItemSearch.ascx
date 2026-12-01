<%@ control language="VB" autoeventwireup="false" inherits="usrctrl_UsrCtrl_ItemSearch, Search2005_deploy" %>
<%@ Register TagPrefix="usrctrl" TagName="Header"	Src="~/usr_ctrl/searchheader.ascx"%>
<%@ Register TagPrefix="usrctrl" TagName="Footer"	Src="~/usr_ctrl/Footer.ascx"%>
<LINK rel="stylesheet" type="text/css" href="../css/GridStyle.css" />
<LINK href="../css/stylz.css" type="text/css" rel="stylesheet">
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
// function fnChange(ctrl,uomscale)
// {
// if(parseFloat(ctrl.value)==0)
// return;
//// ctrl.value =custRound(ctrl.value,uomscale);
//var RetData=custRound(ctrl.value,uomscale);
//if(parseFloat(RetData)==0)
//ctrl.value="";
//else
//ctrl.value =RetData;
// }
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
 <script language =javascript src="../js/ideavalidation.js"></script>
    <asp:ScriptManager id="ScriptManager1" runat="server"><services>
<asp:ServiceReference Path="~/webservice/BankService.asmx"></asp:ServiceReference>
</services></asp:ScriptManager>
    
     <table border="0" cellpadding="0" cellspacing="0" width="100%">
<tr>
<td><usrctrl:header id="header" runat="server"></usrctrl:header></td>
</tr>
<tr>
<td height="30"></td>
</tr>
<tr>
<td>
     
<TABLE class="bor_table" cellSpacing=0 cellPadding=0 width="85%" align=center bgColor=#ebf3fb border=0><TBODY>
 
<TR>
<TD class="head" bgColor=#3c7eae colSpan=6>Item Search</TD></TR><TR><TD colSpan=6 height=15>
<asp:Label id="Label1" runat="server"  CssClass="hiddencol" Text="Label"></asp:Label></TD></TR>
<tr><td align=center>
<asp:Button ID="btnSelect" runat="server" CssClass="btn" Text="Select" /></td></tr>
<tr><td>
<asp:UpdatePanel id="UpdatePanel1" updatemode=conditional runat="server">
     <contenttemplate>
<table> 

<TR>
<TD class="lbl">Code</TD><TD><asp:TextBox id="txtCode" runat="server" CssClass="txtbox_date"></asp:TextBox></TD><TD class="lbl">Name</TD>
<TD><asp:TextBox id="txtName" runat="server" CssClass="txtbox"></asp:TextBox></TD><TD class="lbl">Property Group</TD><TD>
<asp:DropDownList id="cboPropertyGroup" runat="server"  AutoPostBack=true  CssClass="txtbox"></asp:DropDownList></TD></TR>
<TR><TD style="HEIGHT: 36px" class="lbl" colSpan=6><asp:Label id="lblerrmsg" runat="server" ></asp:Label></TD>
</TR><TR><TD class="lbl"></TD><TD></TD><TD class="lbl"></TD><TD nowrap=true>

<asp:Button id="btnSearch" runat="server" Text="Search" CssClass="btn" BorderWidth="1px"></asp:Button> 
<asp:Button id="btnClear" onclick="btnClear_Click" runat="server" Text="Clear" CssClass="btn" BorderWidth="1px"></asp:Button> 
 
</TD><TD align=right colspan=2>
    </TD>
 </TR><TR><TD colSpan=6 height=15>&nbsp; 
  
    <asp:datalist runat=server id=GVProperties RepeatColumns =3  RepeatDirection=Horizontal>
      <HeaderTemplate>
 <table width="778" border="0" cellspacing="2" cellpadding="0">   <tr align =left>
</HeaderTemplate><ItemTemplate>
    <td width="259" align=right class="lbl" ><label id=lblpropertyid runat =server  class ="hiddencol" ><%#Container.DataItem("propertyid")%></label>
    <label id=lbltype runat =server  class ="hiddencol" ><%#Container.DataItem("type")%></label>
    <label id=lblname runat =server class ="hiddencol"  ><%#Container.DataItem("name")%></label><%#Container.DataItem("name")%>&nbsp;   </td>
    <td width="259"><asp:TextBox runat=server  CssClass ="txtbox" ID="propertyvalue"></asp:TextBox></td>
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

    </TD></TR><TR><TD align=center colSpan=6></TD></TR><TR><TD colSpan=6 height=20></TD></TR></TBODY></TABLE>
    
         </contenttemplate>
    </asp:UpdatePanel><BR />

 </td></tr>
 </table>
 </td>
</tr>
<tr>
<td height="30"></td>
</tr>
<tr>
<td><usrctrl:footer id="Footer" runat="server"></usrctrl:footer></td>
</tr>
</table>
<script language=javascript >
 fnGeneral1();

</script>