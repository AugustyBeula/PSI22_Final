<%@ Control Language="VB" AutoEventWireup="false" CodeFile="usrctrl_GENAMDVC_Rights.ascx.vb" Inherits="Usr_Ctrl_usrctrl_GENAMDVC_Rights" %>
<script language ="javascript" type="text/javascript">
var lretval;
//var masterctrl="IdeatecMaster";
//var contentholder="ContentPlaceHolder1";
var usrctrlstr  =masterctrl +"_" + contentholder+"_" +"AMDVC_";
function fnCall(DbMethodType)
    { 
         if(DbMethodType=="insert" || DbMethodType=="update")
              if(!fnvalidate())
                 return;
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
          
function fnusrCtrlReset()
{
//                  var pnl_Add=document.getElementById(masterctrl + "_" + contentholder  + "_" + "AMDVC_" +"pnlAdd");
//                  var pnl_Mod=document.getElementById(masterctrl + "_" + contentholder  + "_" + "AMDVC_" +"pnlModDel");
//                 // var pnl_Del=document.getElementById(masterctrl + "_" + contentholder  + "_" + "AMDVC_" +"pnlDel");
//              
//                  
//                  
//                  pnl_Add.style.display ="table-cell";
//                  pnl_Mod.style.display ="none";
//              //    pnl_Del.style.display ="none";
                  var divaadd=document.getElementById("divadd");
                  divadd.style.display ="table-cell";
                  var divamod=document.getElementById("divmod");
                  divamod.style.display="none";
                  var divadel=document.getElementById("divdel");
                  divadel.style.display="none";
}  
function fnErrCtrlReset()
{
         var lblmsg1=document.getElementById("lblmsg");
        lblmsg1.innerText="";
        var lblctrlmsg=document.getElementById(usrctrlstr+"lblctrlerrmsg");
        lblctrlmsg.innerText="";
}         
 function fnload(pageflag)
    {
         var ctrl_mode=document.getElementById(masterctrl + "_" + contentholder  + "_" + "AMDVC_" +"ctrlmode");

         if(ctrl_mode==null)
            ctrl_mode.value="0";
           
               var hbtnAdd=document.getElementById("IdeatecMaster_ContentPlaceHolder1_" + "AMDVC_" +"btnAdd");
               var hbtnMod=document.getElementById("IdeatecMaster_ContentPlaceHolder1_" + "AMDVC_" +"btnMod");
               var hbtnDel=document.getElementById("IdeatecMaster_ContentPlaceHolder1_" + "AMDVC_" +"btnDel");
               var hbtnSearch=document.getElementById("IdeatecMaster_ContentPlaceHolder1_" + "AMDVC_" +"btnSearch");
               var hidRights=document.getElementById("IdeatecMaster_ContentPlaceHolder1_" + "AMDVC_" +"hid_Rights");
               StrRights=hidRights.value;
             //   alert(StrRights);
               arRights=StrRights.split("_");
     
               if(arRights[0]=="Y")
                hbtnAdd.style.display="table-cell";
                else
                 hbtnAdd.style.display="none";
                 
              if(arRights[1]=="Y")
                 hbtnMod.style.display="table-cell";
               else
                 hbtnMod.style.display="none";
               
               if(arRights[2]=="Y")
                 hbtnDel.style.display="table-cell";
               else
                 hbtnDel.style.display="none";
                 
                if(arRights[3]=="Y")
                   hbtnSearch.style.display ="table-cell";
                 else
                   hbtnSearch.style.display ="none";
                   
                   
                      var divaSearch=document.getElementById("divSearch");
                       divaSearch.style.display ="table-cell";
               if (ctrl_mode.value== 1)  
               {
                  var divaadd=document.getElementById("divadd");
                  divadd.style.display ="none";
                  var divamod=document.getElementById("divmod");
                  divamod.style.display="table-cell";
                  var divadel=document.getElementById("divdel");
                  divadel.style.display="table-cell";
                  
                   divadd.style.width="20";
                  divaSearch.style.width="40";
                  divamod.style.width="0";
                  divadel.style.width="0";
               }
               else
                {
                  var divaadd=document.getElementById("divadd");
                  divadd.style.display ="table-cell";
                    divadd.style.width="0";
                  var divamod=document.getElementById("divmod");
                  divamod.style.display="none";
                    divamod.style.width="40";
                  var divadel=document.getElementById("divdel");
                  divadel.style.display="none";
                    divadel.style.width="40";
               }
//                 var pnl_Search=document.getElementById(masterctrl + "_" + contentholder  + "_" + "AMDVC_" +"pnlSearch");
//                 var pnl_Add=document.getElementById(masterctrl + "_" + contentholder  + "_" + "AMDVC_" +"pnlAdd");
//                 var pnl_Mod=document.getElementById(masterctrl + "_" + contentholder  + "_" + "AMDVC_" +"pnlModDel");
//                // var pnl_Del=document.getElementById(masterctrl + "_" + contentholder  + "_" + "AMDVC_" +"pnlDel");
//                 
//                pnl_Search.style.display ="table-cell";
//                if (ctrl_mode.value== 1)  
//                 {
//           
//                  pnl_Add.style.display ="none";
//                  pnl_Mod.style.display ="table-cell";
//               //   pnl_Del.style.display ="table-cell";
//                }
//               else
//                {
//                  pnl_Add.style.display ="table-cell";
//                  pnl_Mod.style.display ="none";
//            //      pnl_Del.style.display ="none";
//               }
     }
    
   
</script>
    
    <table><tr><td> 
<table border="0" cellpadding ="0"  cellspacing ="2">
    
     <tr>
                    <td align="right" valign =top >
                        <div id="divadd" style="display:table-cell;"><input id="btnAdd" class=btn name =btnAdd type="button" 
runat=server value="Add" onclick="fnCall('insert')" /></div>
                        </td><td align="left" nowrap valign =top>
                            <div id="divmod" style="display:none;"><input id="btnMod" class=btn name="btnMod" type="button" runat=server value="Update" onclick="fnCall('update')"/></div></td>
                           <td align="left" nowrap valign =top>
                            <div id="divdel" style="display:none; "> <input id="btnDel" class=btn name="btnDel" type="button" runat=server  value="Delete" onclick="fnCall('delete')"/></div></td>
                        <td align="left"><div id="divSearch" style="display:none; "><input id="btnSearch" class=btn 
name="btnSearch"  type="button" runat=server value="Search" onclick="fnCall('Search')"/></div></td>
                        <td  align="left"><div id="div1" style="display:table-cell;"><input id="btnClear" class=btn name="btnClear" type="button" runat=server 

value="Reset" onclick="fnallclear()"/></div></td>
        
                </tr>   
                </table>
                </td></tr>
                   <tr><td   colspan=5  align=center class =error_msg><span class =error_msg id="lblmsg"></span>
                          <asp:hiddenfield ID=ctrlmode runat =server />
                           <asp:hiddenfield ID=hid_Rights runat =server />
                </td></tr>
                  <tr><td   colspan=5 align=center class =error_msg><span  class =error_msg id="lblctrlerrmsg" runat =server></span></td></tr>
</table>



