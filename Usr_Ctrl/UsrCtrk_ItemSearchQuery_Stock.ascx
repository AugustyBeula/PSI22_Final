<%@ control language="VB" autoeventwireup="false" inherits="usrctrl_UsrCtrk_ItemSearchQuery_Stock, Search2005_deploy" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/usr_ctrl/usrctrl_searchlistver2.ascx"  %>
<%@ Register Assembly="System.Web.Extensions" Namespace="System.Web.UI" TagPrefix="asp" %>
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
 
   postBackHiddenField('hidfnchange');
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
<TABLE cellSpacing="0"  border="0" cellPadding="0" width="850" align="center"  bgcolor="#9DC7F6">
<TBODY>
<tr>
<td colspan="6">
<asp:HiddenField id="hidQuery" runat="server"></asp:HiddenField>
<asp:HiddenField id="hidfnchange" runat="server"></asp:HiddenField>
<asp:HiddenField id="hidItemID" runat="server"></asp:HiddenField>
</td>
</tr>
<TR>
<TD colSpan=6>
<asp:Label id="Label1" runat="server"  CssClass="hiddencol" Text="Label"></asp:Label>
</TD>
</TR>
<tr>
<td align=center Class="hiddencol" colspan="6">
<asp:Button ID="btnSelect" runat="server" CssClass="btn" Text="Select" />
<asp:Button ID="Button1" runat="server" CssClass="btn" Text="Select All " />
</td>
</tr>
<tr>
<td colspan="6">
<asp:UpdatePanel id="UpdatePanel1" updatemode=conditional runat="server">
<contenttemplate>
<table border="0" cellpadding="0" cellspacing="0" width="850"> 
<TR>
<td class="lbl" width="80">Part Number</td>
<td width="200">
<usrctrl:SearchList id="usrctrlPartNumber" tabIndex="10" runat="server" WebFunctionName="UsrctrlPartNumber" WebServiceName="SearchList" ItemSelectedJsFn="fnPartNumber();" DelayTime="250" ListHeight="170" UsrCtrlWidth="200" UsrCtrllistWidth="205" MaxLength="50" ValidateJsFn="fnPartNumberValidate()"></usrctrl:SearchList>
<asp:HiddenField id="hid_usrctrlPartNumber" runat="Server"></asp:HiddenField>
</td>
<td class="lbl" width="90">Item Name</td>
<td width="200">
<usrctrl:SearchList id="usrctrlItemName" tabIndex="11" runat="server" WebFunctionName="UsrctrlItemName" WebServiceName="SearchList" ItemSelectedJsFn="fnItemName();" DelayTime="250" ListHeight="170" UsrCtrlWidth="200" UsrCtrllistWidth="205" MaxLength="50" ValidateJsFn="fnitemValidate();"></usrctrl:SearchList>
<asp:HiddenField id="hid_usrctrlItemName" runat="Server"></asp:HiddenField>
</td>
<TD class="lbl" width="125">Property Group</TD>
<TD width="155"><asp:DropDownList id="cboPropertyGroup" runat="server"  autopostback="true" onchange="fnSelect();"  CssClass="txtbox" TabIndex="12"></asp:DropDownList></TD>

</TR>
<TR>
<TD colSpan=6><asp:Label id="lblerrmsg" runat="server" ></asp:Label></TD>
</TR>

<TR>
<TD Class="hiddencol" colspan="6">
<asp:Button id="btnSearch" runat="server" Text="Search" CssClass="btn" BorderWidth="1px"></asp:Button> 
<asp:Button id="btnClear" onclick="btnClear_Click" runat="server" Text="Clear" CssClass="btn" BorderWidth="1px"></asp:Button> 
</TD>
</TR>
<TR>
<TD colSpan=6> 
<asp:datalist runat=server id=GVProperties RepeatColumns=3  RepeatDirection=Horizontal>
<HeaderTemplate>
<table width="800" border="0" cellspacing="0" cellpadding="0">   
<tr align =left>
</HeaderTemplate><ItemTemplate>
<td class="lbl" width="250">
<label id=lblpropertyid runat =server  class ="hiddencol" ><%#Container.DataItem("propertyid")%></label>
<label id=lbltype runat =server  class ="hiddencol" ><%#Container.DataItem("type")%></label>
<label id=lblname runat =server class ="hiddencol"  ><%#Container.DataItem("name")%></label><%#Container.DataItem("name")%>  
</td>
<td><asp:TextBox runat=server  CssClass ="txtbox" ID="propertyvalue"></asp:TextBox></td>
</ItemTemplate><FooterTemplate> 
</tr> 
</table>
</FooterTemplate>
</asp:datalist> 
</TD>
</TR>
<TR>
<TD align=center colSpan=6>
<asp:GridView id="GVItems" runat="server" PageSize="10" OnPageIndexChanging="grdView_PageIndexChanging" AllowPaging="true" AutoGenerateSelectButton="false" AutoGenerateEditButton="false" AutoGenerateDeleteButton="false">
<HeaderStyle CssClass =grd_head />
<RowStyle CssClass=grd_altcolrs />
<AlternatingRowStyle CssClass=grd_content />
<FooterStyle CssClass ="grd_head" />
</asp:GridView>
</TD>
</TR>
<tr>
<td height="10"></td>
</tr>
</TBODY>
</TABLE>
</contenttemplate>
</asp:UpdatePanel>
</td>
</tr>
</table>
<script language=javascript >
fnGeneral1();
</script>