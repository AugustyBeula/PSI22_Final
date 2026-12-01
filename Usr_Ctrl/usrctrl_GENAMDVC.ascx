<%@ Control Language="VB"   AutoEventWireup="false" Inherits="usrctrl_GENAMDVC, IdeaGrid_deploy" %>
<script language ="javascript" type="text/javascript">
var lretval;
//var masterctrl="IdeatecMaster";
//var contentholder="ContentPlaceHolder1";
var usrctrlstr  =masterctrl +"_" + contentholder+"_" +"AMDVC_";
function fnCall(DbMethodType)
    { 
         if(DbMethodType=="insert" || DbMethodType=="update")
         {
                          fnErrCtrlReset();
              if(!fnvalidate())
                 return;
                 }
         switch(DbMethodType)
           {
             case "insert":
             
        
                fnstring=fnservice()+'.fnAdd("'+CallWebMethod(DbMethodType)+ '",fnInsert,ErrorHandler,TimeOutHandler)';
                     //fnstring=fnservice()+".fnAdd('"+CallWebMethod(DbMethodType)+ "',fnInsert,ErrorHandler,TimeOutHandler)";
                if(fnstring!="")
                  eval(fnstring);
                   
                break;
                  
            case "update":
            
                fnstring=fnservice()+'.fnUpdate("'+CallWebMethod(DbMethodType)+ '" ,fnUpdate,ErrorHandler,TimeOutHandler)';
                //fnstring=fnservice()+".fnUpdate('"+CallWebMethod(DbMethodType)+ "' ,fnUpdate,ErrorHandler,TimeOutHandler)";
                if(fnstring!="")
                   eval(fnstring);
                   
                break;
                
            case "delete":
            
                if(!confirm("Are u sure to Delete?"))
                   return;
                        
                 fnstring=fnservice()+'.fnDelete("'+CallWebMethod(DbMethodType)+ '",fnDelete,ErrorHandler,TimeOutHandler)';
                // fnstring=fnservice()+".fnDelete('"+CallWebMethod(DbMethodType)+ "',fnDelete,ErrorHandler,TimeOutHandler)";
                 if(fnstring!="")
                    eval(fnstring);
                  break;   
                  
             case "view":
                 fnstring=fnservice()+'.fnView("'+CallWebMethod(DbMethodType)+ '",fnView,ErrorHandler,TimeOutHandler)';
                 if(fnstring!="")
                    eval(fnstring);
                  break;   
            case "clear":
                 fnstring=fnservice()+'.fnClear("'+CallWebMethod(DbMethodType)+ '",fnRetClear,ErrorHandler,TimeOutHandler)';
                 if(fnstring!="")
                    eval(fnstring);
                  break;     
            case "Search":
                  window.location.href=CallWebMethod(DbMethodType);//"searchpage.aspx";
                  break;
     }
     
    }
 function TimeOutHandler(result)
    {
        alert("Timeout :" + result);
    }

function ErrorHandler(result)
    {
        var msg=result.get_exceptionType() + "\r\n";
        msg += result.get_message() + "\r\n";
        msg += result.get_stackTrace();
        alert(msg);
    }

function fnallclear()
    {
    ModeFlag=false;
        fnclear();
        var lblmsg1=document.getElementById("lblmsg");
        lblmsg1.innerText="";
        var lblctrlmsg=document.getElementById(usrctrlstr+"lblctrlerrmsg");
        lblctrlmsg.innerText="";
       fnCall('clear');
    }
   function fnRetClear(result)
          {
 
          }
          
function fnErrCtrlReset()
{
        var lblmsg1=document.getElementById("lblmsg");
        lblmsg1.innerText="";
        var lblctrlmsg=document.getElementById(usrctrlstr+"lblctrlerrmsg");
        lblctrlmsg.innerText="";
}        


function fnusrCtrlReset()
{
                  var divaadd=document.getElementById("divadd");
                  divadd.style.display ="table-cell";
                  var divamod=document.getElementById("divmoddel");
                  divamod.style.display="none";
           
          
}   
 function fnload(pageflag)
    {
    
        var ctrl_mode=document.getElementById(masterctrl + "_" + contentholder  + "_" + "AMDVC_" +"ctrlmode");
   
         if(ctrl_mode==null)
            ctrl_mode.value="0";
            if (ctrl_mode.value== 1)  
               {
                  var divaadd=document.getElementById("divadd");
                  divadd.style.display ="none";
                  var divamod=document.getElementById("divmoddel");
                  divamod.style.display="table-cell";
               }
               else
                {
                  var divaadd=document.getElementById("divadd");
                  divadd.style.display ="table-cell";
                  var divamod=document.getElementById("divmoddel");
                  divamod.style.display="none";
               }
 
     }
    
</script>
    
    <table><tr><td>
<table border="0" cellpadding ="0" cellspacing ="0">
    
     <tr>
                    <td align="right" valign =top>
                    
                        <div id="divadd" style="display:table-cell;"><input id="btnAdd" class=btn name =btnAdd type="button" runat=server value="Add" onclick="fnCall('insert')" /></div>
                        </td><td align="right" valign =top><div id="divmoddel" style="display:none;"><input id="btnMod" class=btn name="btnMod" type="button" runat=server value="Update" onclick="fnCall('update')"/>&nbsp;<input id="btnDel" class=btn name="btnDel" type="button" runat=server  value="Delete"  style="display :none" onclick="fnCall('delete')"/></div></td>
                                         <td align="left" valign =top>&nbsp;<input id="btnSearch" class=btn name="btnSearch"  type="button" runat=server value="Search" onclick="fnCall('Search')"/>&nbsp;<input id="btnClear" class=btn name="btnClear" type="button" runat=server value="Reset" onclick="fnallclear()"/></td>
        
                </tr>
                <tr><td colspan=4  align=center class =error_msg><span class =error_msg id="lblmsg"></span>
                          <asp:hiddenfield ID=ctrlmode runat =server />
                           <asp:hiddenfield ID=hid_Rights runat =server />
                </td></tr>
                </table>
                </td></tr>
                
                  <tr><td colspan=4  align=center class =error_msg><span  class =error_msg id="lblctrlerrmsg" runat =server></span></td></tr>
</table>