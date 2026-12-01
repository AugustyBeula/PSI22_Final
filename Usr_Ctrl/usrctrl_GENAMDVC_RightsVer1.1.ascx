<%@ Control Language="VB" AutoEventWireup="false" CodeFile="usrctrl_GENAMDVC_RightsVer1.1.ascx.vb" Inherits="Usr_Ctrl_usrctrl_GENAMDVC_RightsVer1" %>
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
//                  var divaadd=document.getElementById("divadd");
//                  divadd.style.display ="none";
                fnstring=fnservice()+'.fnAdd("'+CallWebMethod(DbMethodType)+ '",fnInsert,ErrorHandler,TimeOutHandler)';
                     //fnstring=fnservice()+".fnAdd('"+CallWebMethod(DbMethodType)+ "',fnInsert,ErrorHandler,TimeOutHandler)";
                if(fnstring!="")
                  eval(fnstring);
                   
                break;
                  
            case "update":
//              var divamod=document.getElementById("divmod");
//                  divamod.style.display="none";
                fnstring=fnservice()+'.fnUpdate("'+CallWebMethod(DbMethodType)+ '" ,fnUpdate,ErrorHandler,TimeOutHandler)';
                //fnstring=fnservice()+".fnUpdate('"+CallWebMethod(DbMethodType)+ "' ,fnUpdate,ErrorHandler,TimeOutHandler)";
                if(fnstring!="")
                   eval(fnstring);
                   
                break;
                
            case "delete":
            
                if(!confirm("Are u sure to Delete?"))
                   return;
//                  var divadel=document.getElementById("divdel");
//                  divadel.style.display="none";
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
                  window.location.href=CallWebMethod(DbMethodType); 
                  break;
            case "Report":
                  CallWebMethod(DbMethodType);
                  break;
             case "print":
                  CallWebMethod(DbMethodType);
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

//Nathan - 30-Jun-2009
function fnSearchList_HideLstBox()
{
//   var strFlag=ItemSelectedMouse(this)
//   if(strFlag==false)
//   {
       elm=document.all;
       var OldClassNm;
       for(i=0;i<elm.length;i++)
       {
            var lstNm =elm[i].id;
            if(lstNm.indexOf("_lstitems")!=-1)
            document.getElementById(elm[i].id).style.display="none";
      }
//   }
}
//Nathan - 30-Jun-2009//
function fnallclear()
    {
        ModeFlag=false;
        fnclear();
        var lblmsg1=document.getElementById("lblmsg");
        lblmsg1.innerText="";
        var lblctrlmsg=document.getElementById(usrctrlstr+"lblctrlerrmsg");
        lblctrlmsg.innerText="";
        fnCall('clear');
                //Nathan - 30-Jun-2009
        fnSearchList_HideLstBox()
        //Nathan - 30-Jun-2009//

    }
    
   function fnRetClear(result)
          {
         
          }
          
function fnusrCtrlReset()
{
                  var divaadd=document.getElementById("divadd");
                  divadd.style.display ="table-cell";
                  var divamod=document.getElementById("divmod");
                  divamod.style.display="none";
                  var divadel=document.getElementById("divdel");
                  divadel.style.display="none";
                  var divaSearch=document.getElementById("divSearch");
                  divaSearch.style.display="none";
                  var divaReport=document.getElementById("divReport");
                  divaReport.style.display="none";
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
        
               var hbtnAdd=document.getElementById(masterctrl + "_" + contentholder  + "_" + "AMDVC_" +"btnAdd");
               var hbtnMod=document.getElementById(masterctrl + "_" + contentholder  + "_" + "AMDVC_" +"btnMod");
               var hbtnDel=document.getElementById(masterctrl + "_" + contentholder  + "_" + "AMDVC_" +"btnDel");
               var hbtnSearch=document.getElementById(masterctrl + "_" + contentholder  + "_" + "AMDVC_" +"btnSearch");
               var hbtnPrint=document.getElementById(masterctrl + "_" + contentholder  + "_" + "AMDVC_" +"btnPrint");
               var hbtnReport=document.getElementById(masterctrl + "_" + contentholder  + "_" +"AMDVC_" +"btnReport");
               var hidRights=document.getElementById(masterctrl + "_" + contentholder  + "_" + "AMDVC_" +"hid_Rights");
               
               var hidQty=document.getElementById(masterctrl + "_" + contentholder  + "_" + "AMDVC_" +"hid_Qty");
               var hidRate=document.getElementById(masterctrl + "_" + contentholder  + "_" + "AMDVC_" +"hid_Rate");
               var hidDate=document.getElementById(masterctrl + "_" + contentholder  + "_" + "AMDVC_" +"hid_Date");
               
               var divaadd=document.getElementById("divadd");
               var divamod=document.getElementById("divmod");        
               var divadel=document.getElementById("divdel");    
               var divaSearch=document.getElementById("divSearch");     
               var divaReport=document.getElementById("divReport");
                   
               StrRights=hidRights.value;
   // alert(StrRights);
               arRights=StrRights.split("_");
     
               if(arRights[0]=="Y")
               {
                hbtnAdd.style.display="table-cell";
                divadd.style.width="20";
                }
                else
                {
                 hbtnAdd.style.display="none";
                 divadd.style.width="0";
                 }
              if(arRights[1]=="Y")
                {
                 hbtnMod.style.display="table-cell";
                 divamod.style.width="20";
                 }
               else
               {
                 hbtnMod.style.display="none";
                 divamod.style.width="0";
                 }
               
               if(arRights[2]=="Y")
               {
               divadel.style.width="20";
                 hbtnDel.style.display="table-cell";
                 }
               else
               {
                 hbtnDel.style.display="none";
                 divadel.style.width="0";
                 }
                 
                if(arRights[3]=="Y")
                {
                   divaSearch.style.width="20";
                   hbtnSearch.style.display ="table-cell";
                   }
                 else
                 {
                   hbtnSearch.style.display ="none";
                   divaSearch.style.width="0";
                   }
                 
                 if(arRights[4]=="Y")
                 {
                   hbtnReport.style.display ="table-cell";
                   divaReport.style.width="20";
                   }
                 else
                 {
                   hbtnReport.style.display ="none";  
                   divaReport.style.width="0";
                   }
                   if(arRights[5]=="Y")
                        hidQty.value="Y";
                     else
                        hidQty.value="N";
                    if(arRights[6]=="Y")
                       hidRate.value="Y";
                     else
                        hidRate.value="N";
                    if(arRights[7]=="Y")
                       hidDate.value="Y";
                     else
                        hidDate.value="N";
//alert(hidQty.value);
//alert(hidRate.value);
 
//              var hbtnPrint=document.getElementById("divSearch");
//              hbtnPrint.style.display ="table-cell";
               if (ctrl_mode.value== 1)  
               {

                  divadd.style.display ="none";
                  divamod.style.display="table-cell";
                  divadel.style.display="table-cell";
                  divaSearch.style.display="table-cell";
                  divaReport.style.display="table-cell";
               }
               else
                {
                  divadd.style.display ="table-cell";
                  divamod.style.display="none";
                  divadel.style.display="none";
                  divaSearch.style.display="table-cell";
                  divaReport.style.display="table-cell";
               }
     }
     
     
     function fnPrint()
     {
        var divaprint=document.getElementById("divprint");
        divaprint.style.display="table-cell";
     }
     
      function fnPrintDisable()
     {
        var divaprint=document.getElementById("divprint");
        divaprint.style.display="none";
     }
     function fnAddReset()
        {
         var divaadd=document.getElementById("divadd");
         divadd.style.display ="table-cell";
        }
</script>
    
    <table><tr><td> 
<table border="0" cellpadding ="0"  cellspacing ="2">
    
     <tr>
                    <td align="right" valign =top >
                        <div id="divadd" style="display:table-cell;"><input id="btnAdd" class=btnusrctrl name =btnAdd type="button" 
runat=server value="Add" onclick="fnCall('insert')" TabIndex="100" /></div>
                        </td><td align="left" nowrap valign =top>
                            <div id="divmod" style="display:none;"><input id="btnMod" class=btnusrctrl name="btnMod" type="button" runat=server value="Update" onclick="fnCall('update')"   TabIndex="101" /></div></td>
                            <td align="right" valign =top >
                            <div id="divprint"  style="display:none;"><input id="btnPrint" class=btnusrctrl name="btnPrint" type="button" runat=server value="Print" onclick="fnCall('print')"  TabIndex="102"  /></div>
                        </td>
                           <td align="left" nowrap valign =top>
                            <div id="divdel" style="display:none; "> <input id="btnDel" class=btnusrctrl name="btnDel" type="button" runat=server  value="Delete" onclick="fnCall('delete')"  TabIndex="103" /></div></td>
                        <td align="left"><div id="divSearch" style="display:table-cell; "><input id="btnSearch" class=btnusrctrl 
name="btnSearch"  type="button" runat=server value="List" onclick="fnCall('Search')"   TabIndex="104" /></div></td>
                        <td  align="left"><div id="divReset" style="display:table-cell;"><input id="btnClear" class=btnusrctrl name="btnClear" type="button" runat=server 
value="Reset" onclick="fnallclear()"  TabIndex="105" /></div></td>
                        <td  align="left"><div id="divReport" style="display:table-cell;"><input id="btnReport"  class=btnusrctrl name="btnReport" type="button" runat=server 
value="Report" onclick="fnCall('Report')"  TabIndex="106" /></div></td>
        
                </tr>   
                </table>
                </td></tr>
                   <tr><td   colspan=5  align=center class =error_msg><span class =error_msg id="lblmsg"></span>
                          <asp:hiddenfield ID=ctrlmode runat =server />
                           <asp:hiddenfield ID=hid_Rights runat =server />
                           <asp:hiddenfield ID=hid_Qty runat =server />
                           <asp:hiddenfield ID=hid_Rate runat =server />
                           <asp:hiddenfield ID=hid_Date runat =server />
                           <span class =error_msg id="lnkReport"></span>
                           
                </td></tr>
                  <tr><td   colspan=5 align=center class =error_msg><span  class =error_msg id="lblctrlerrmsg" runat =server></span></td></tr>
</table>



