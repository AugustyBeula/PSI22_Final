 <%@ control language="VB" autoeventwireup="false" inherits="Usr_Ctrl_SearchList, SearchList_deploy" %>
<script language="javascript" src="../js/ideavalidation.js" type="text/javascript"></script>
<script language ="javascript" type ="text/javascript">
function fnKeyDown(UsrID,e)
{
//alert(event.keyCode);
 
var usrctrlListID =UsrID.id ;
var StrUsrCtrl =usrctrlListID.substring(0,usrctrlListID.lastIndexOf("_"));
var t =document.getElementById(StrUsrCtrl +"_lstItems");
if(e.keyCode==8)
{
 var cid=document.getElementById(StrUsrCtrl +"_hidId");  
 cid.value="";  
 }
pbeventkeydown(StrUsrCtrl+ "_hidkeypress" ,50,event,StrUsrCtrl +"_lstItems" ,StrUsrCtrl+ "_txtsearch" );
}
 
function pbkd(ele,e)
{
  var strid = ele.id;
  var strcid = strid.substring(0,strid.lastIndexOf('_'));
  var t =document.getElementById(strcid +"_lstItems");
//alert(t.style.visibility);
  return pbeventkeydown(strcid + "_hidkeypress",document.getElementById(strcid + '_' + 'deval').value,e,strcid + "_lstItems",strcid + "_txtsearch");
  
}

function fn_ListChange(ele,e)
{
 
  var strid = ele.id;
  var strcid = strid.substring(0,strid.lastIndexOf('_'));
  ItemScroll(strcid + "_hiditemscroll" ,strcid + "_txtsearch" ,strcid + "_lstItems" ,strcid + "_hidId");
  var hidstr = document.getElementById( strcid+"_hidUsrCtrlID");
}

function fn_ListKeyDown(ele,e)
{
 // alert("keydown")
  if(e.keyCode==8)
  return false;
  var strid = ele.id;
  var strcid = strid.substring(0,strid.lastIndexOf('_'));
  
   var lst =document.getElementById(strcid +"_lstItems");
    lst.style.display="table-cell";
   var hidstr = document.getElementById( strcid+"_hidUsrCtrlID");
 ItemSelected(e,strcid + "_lstItems",strcid + "_txtsearch", strcid + "_hidselected") ;
 // ItemSelectedMouse(strcid + "_lstItems" ,strcid + "_txtsearch" ,strcid + "_hidselected",strcid + "_hidId");
 if(e.keyCode==13)
   eval("ItemSelectedjsfn" + hidstr.value +"()");
   return true;

}
function fn_ListClick(ele)
{
    var strid = ele.id;
    var strcid = strid.substring(0,strid.lastIndexOf('_'));
    //    ItemSelectedMouse(strcid + "_lstItems" ,strcid + "_txtsearch" ,strcid + "_hidselected",strcid + "_hidId");
     var hidstr = document.getElementById( strcid+"_hidUsrCtrlID");
     ItemSelectedMouse(strcid + "_lstItems" ,strcid + "_txtsearch" ,strcid + "_hidselected",strcid + "_hidId");
     eval("ItemSelectedjsfn" + hidstr.value +"()");
    
}
function fn_lstBlur(UsrID)
{

 var strid =UsrID.id;
 var strcid = strid.substring(0,strid.lastIndexOf('_'));
 
 
 //Today
             var hidstr = document.getElementById( strcid+"_hidUsrCtrlID");
             eval("ItemSelectedjsfn" + hidstr.value +"()");
      //Today    
      
       UsrID.selectedIndex=-1;
 UsrID.style.display="none";   
}

        function ItemSelectedMouse(lst,txt,sel,id)
         { 
          //   postBackHiddenField(sel);
             var ctxt =document.getElementById(txt);
             var clst=document.getElementById(lst);
             var cid=document.getElementById(id);  
             ctxt.value=clst.options[clst.selectedIndex].text;
             cid.value=clst.value;  
             clst.style.display='none';
             ctxt.focus();
         }
     function ItemSelected(textEvent,lst,txt,sel){
  
          var strcid = txt.substring(0,txt.lastIndexOf('_'));
          var code = textEvent.which;
          if (code == null){code = textEvent.keyCode;}
          if( code == 9 ){
          document.getElementById(lst).style.display='none';
          }
          if( code == 13 ) 
             { 
            // postBackHiddenField(sel);
               var ctxt =document.getElementById(txt);
             var clst=document.getElementById(lst);
             var cid=document.getElementById(strcid + "_hidId");  
             ctxt.value=clst.options[clst.selectedIndex].text;
             cid.value=clst.value;  
             clst.style.display='none';
             ctxt.focus();
             
//              document.getElementById(lst).style.display='none';
//              document.getElementById(txt).focus();
             }
             return true;
         }
           function ItemScroll(ctrlid,txt,lst,id){
        var ctxt =document.getElementById(txt);
         var clst=document.getElementById(lst);  
                        var cid=document.getElementById(id);
                        ctxt.value=clst.options[clst.selectedIndex].text;
                        cid.value=clst.options[clst.selectedIndex].value; 
                        }
              function InitializeTimer()
              {secs = 1;StopTheClock();StartTheTimer();}
              function StopTheClock() 
                     {if(timerRunning)clearTimeout(timerID);timerRunning = false;}function StartTheTimer(){if (secs==0){StopTheClock();
                     postBackHiddenField(pbctrl);}else{secs = secs - 1;timerRunning = true;timerID = self.setTimeout('StartTheTimer()', delay);}}

</script>
    
<table   border="0" cellpadding="0" cellspacing="0" width="100%">
    
    
<asp:UpdatePanel ID="pnlsearch" runat="server" UpdateMode="Conditional" RenderMode="Inline" ChildrenAsTriggers="False">
<ContentTemplate> 
<asp:Panel ID="PanelSrch" runat="server" >
<table   border="0" cellpadding="0" cellspacing="0" width="100%">
<tr>
<td width="5%" align="right" valign="middle"><asp:Label ID="lblName" runat="server" CssClass="lbl_usrctrl"></asp:Label></td>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="50%">
<tr>
<td>
    <asp:TextBox ID="txtsearch"      onkeydown="return fnKeyDown(this,event);"  runat="server"   CssClass="txtbox" ToolTip="Enter search text"></asp:TextBox></tr>
<tr>
<td><asp:UpdatePanel ID="pnlListBox" runat="server" UpdateMode="Conditional" RenderMode="Inline" ChildrenAsTriggers ="false" >
<ContentTemplate>
<table border="0" cellpadding="0" cellspacing="0" width="100%">
<tr>
<td align="left">
<asp:ListBox runat="server" style="z-index:200;position:absolute" ID="lstItems" TabIndex="1" ToolTip="Select an item"  onblur="fn_lstBlur(this);"  onClick="fn_ListClick(this);" onkeydown ="return fn_ListKeyDown(this,event)" onchange="fn_ListChange(this,event);"  Rows="4" ></asp:ListBox>
<asp:HiddenField ID="hidId" runat="server"/>
    <asp:HiddenField ID="hidkeypress" runat="server" />
    <asp:HiddenField ID="hidselected" runat="server" OnValueChanged="hidselected_ValueChanged" />
        <asp:HiddenField ID="deval" runat="server" />
        <asp:HiddenField ID="hidUsrCtrlID" runat="server" />
        <asp:HiddenField ID="hidBlur" runat="server" OnValueChanged="hidblur_ValueChanged" />
        </td>
        
</tr>
<tr>
<asp:Label ID="lblmessage" runat="server" style="z-index:201;position:absolute" ForeColor="Red"></asp:Label>

</tr>

</table>
</ContentTemplate>
</asp:UpdatePanel></td>
</tr>
</td>
</tr>
</table>
</asp:Panel>
 </ContentTemplate>
</asp:UpdatePanel> 

</table>
