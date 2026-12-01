<%@ Control Language="VB" AutoEventWireup="false" CodeFile="FocusColoring.ascx.vb" Inherits="Usr_Ctrl_FocusColoring" %>
<script language ="javascript" type ="text/jscript" >


function fn_SetCtrlColors()
{
    elm=document.aspnetForm.elements;
    
      var OldClassNm;
   for(i=0;i<elm.length;i++)
   {
        if(elm[i].type=='text'|| elm[i].type =='textarea' || elm[i].type=='button' || elm[i].type=='submit')
           {
           
           var eid = elm[i].id;
           
            elm[i].onfocusin =  function(){
            var tobj= this;OldClassNm=tobj.className;
  
  
            switch(tobj.type)
            {
            case 'reset':
                         if(tobj.className=="btn"){tobj.className="btn_focus"; break;} 
                         if(tobj.className=="btnusrctrl"){ tobj.className="btnusrctrl_focus"; break;} 
             case 'button' :
                         if(tobj.className=="btn"){tobj.className="btn_focus"; break;} 
                         if(tobj.className=="btnusrctrl"){ tobj.className="btnusrctrl_focus"; break;} 
             case 'submit' :if(tobj.className=="btn"){ tobj.className="btn_focus"; break;} 
                         if(tobj.className=="btnusrctrl"){ tobj.className="btnusrctrl_focus"; break;} 
             default:tobj.className="txtbox_focus"; break;
             }
             
             return false;
              };

            elm[i].onfocusout =  function(){
            var tobj= this;OldClassNm=tobj.className; switch(tobj.type)
            {
            case 'reset':
                         if(tobj.className=="btn_focus"){tobj.className="btn"; break;} 
                         if(tobj.className=="btnusrctrl_focus"){ tobj.className="btnusrctrl"; break;} 
             case 'button' :
                         if(tobj.className=="btn_focus"){tobj.className="btn"; break;} 
                         if(tobj.className=="btnusrctrl_focus"){ tobj.className="btnusrctrl"; break;} 
             case 'submit' :if(tobj.className=="btn_focus"){ tobj.className="btn"; break;} 
                         if(tobj.className=="btnusrctrl_focus"){ tobj.className="btnusrctrl"; break;} 
             default:tobj.className="txtbox"; break;
             }
              return false;
                  };
           
        }
   
   }
   
 
}
</script>
            <asp:HiddenField ID="hid_ActiveCtrlColorReQ" runat="server" />
