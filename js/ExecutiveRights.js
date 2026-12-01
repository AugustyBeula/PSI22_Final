 var masterctrl="IdeatecMaster";
  var contentholder="ContentPlaceHolder1";
    var ctrlstr=masterctrl +"$" + contentholder+"$";
      var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
      
      
var cbo_AvailableUsers;
var lbl_errmsg;
var hid_memberid;
var hid_moduleid;
var hidmember;
var hidmodule;
var usrctrlExecutive;
var usrctrlExecutiveID;
var usrctrlModule;
var usrctrlModuleID;
var DbGrid;
var btnadd;
var btnDelete;
var lblErrormsg;

function fnElements()

            {
   
            lbl_errmsg=document.getElementById(pageCtrlBaseStr+"lblerrmsg");
            usrctrlExecutive=document.getElementById(pageCtrlBaseStr+"usrctrlExecutive_txtsearch");
            usrctrlExecutiveID=document.getElementById(pageCtrlBaseStr+"usrctrlExecutive_id");
            usrctrlModule=document.getElementById(pageCtrlBaseStr+"usrctrlModule_txtsearch");
            usrctrlModuleID=document.getElementById(pageCtrlBaseStr+"usrctrlModule_id");
//            
            hid_memberid=document.getElementById(pageCtrlBaseStr+"hid_memberid");
            hid_moduleid=document.getElementById(pageCtrlBaseStr+"hid_moduleid");
            hidmember=document.getElementById(pageCtrlBaseStr+"hidmember");
            hidmodule=document.getElementById(pageCtrlBaseStr+"hidmodule");
            DbGrid=document.getElementById(pageCtrlBaseStr+"DbGrid");
            btnadd=document.getElementById(pageCtrlBaseStr+"btn_Add");
            btnDelete=document.getElementById(pageCtrlBaseStr+"btn_delete");
            lblErrormsg=document.getElementById(pageCtrlBaseStr+"lblErrormsg");
            
          }
            
            function fnvalidate(flag)
            {
                  var strerrmsg="";
                    fnElements();
                    
                    if(usrctrlExecutive.value=="")              
                     strerrmsg+="Member\n";
                
                    if(usrctrlModule.value=="")
                    strerrmsg+="Module\n";
                                          
                    if(strerrmsg!="")
                        {
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            return false;
                        }
                    else
                    {
                        var r;
                        if(flag==1)
                        {
                            r = confirm("Are you sure to Delete ?")
                            if(r==true)
                            return true;
                            else
                            return false;
                         }
                        else
                        return true;
                    }
            }
         
 function fnExecutiveAssign(result)
{
    var strid= result.split(":");
    var ExecutiveSearch=document.getElementById(pageCtrlBaseStr+"usrctrlExecutive_id");
    var ExecutiveSearch_txt=document.getElementById(pageCtrlBaseStr+"usrctrlExecutive_txtsearch");
    ExecutiveSearch.value=strid[0];
    ExecutiveSearch_txt.value=strid[1];
    fnmemberSelected();
}
           
           function fnmemberSelected()
           {
          
                    fnElements();
                    
                     var strExecutive =document.getElementById(pageCtrlBaseStr+"usrctrlExecutive_txtsearch").value;
                     var strSplit=strExecutive.split(",")
                     var ExecutiveName= strSplit[0];
                     document.getElementById(pageCtrlBaseStr+"usrctrlExecutive_txtsearch").value=ExecutiveName;   
                     hid_memberid.value = usrctrlExecutiveID.value;
                     hidmember.value = usrctrlExecutive.value; 
                      if(hid_memberid.value != "")
                     {
                     //if(DbGrid.value=="null")
                    // DbGrid.style.display="table-cell";
                          postBackHiddenField(pageCtrlBaseStr + "hidgridfill");
//                     btnadd.disabled=false;
//                     btnDelete.disabled=false; 
                     }  
           }
           
           function fnModuleAssign(result)
           {
            var strid= result.split(":");
            var ModuleSearch=document.getElementById(pageCtrlBaseStr+"usrctrlModule_id");
            var ModuleSearch_txt=document.getElementById(pageCtrlBaseStr+"usrctrlModule_txtsearch");
            ModuleSearch.value=strid[0];
            ModuleSearch_txt.value=strid[1];
            fnmoduleSelected();
            }
            
            function fnmoduleSelected()
           {
           
                   fnElements();
                    
                     var strModule = document.getElementById(pageCtrlBaseStr+"usrctrlModule_txtsearch").value;
                     var strSplit=strModule.split(",")
                     var ModuleName= strSplit[0];
                     document.getElementById(pageCtrlBaseStr+"usrctrlModule_txtsearch").value=ModuleName;
                     hid_moduleid.value = usrctrlModuleID.value;
                     hidmodule.value = usrctrlModule.value; 
                     if(hid_moduleid.value != "")
                     {
                     //if(DbGrid.value=="null")
                         postBackHiddenField(pageCtrlBaseStr + "hidgridfill");
//                     btnadd.disabled=false;
//                     btnDelete.disabled=false; 
                    //DbGrid.style.display="table-cell"
                     
                     }  
           }
           
       function fnmemberValidate()
       {
       
       fnElements();
         if(usrctrlExecutiveID.value =="" || usrctrlExecutiveID.value=="0") 
         {
         hid_memberid.value="0";
         DbGrid.style.display ="none";
         btnadd.disabled=false;
         btnDelete.disabled=false;
         lbl_errmsg.innerText="";
         lblErrormsg.innerText="";
         // postBackHiddenField(ctrlstr+"hidgridfill");   
         }
          if(usrctrlModuleID.value =="" || usrctrlModuleID.value=="0") 
         {
         hid_moduleid.value="0";
         DbGrid.style.display ="none";
         btnadd.disabled=false;
         btnDelete.disabled=false; 
         lbl_errmsg.innerText="";
         lblErrormsg.innerText="";
          
         // postBackHiddenField(ctrlstr+"hidgridfill");   
         }    
          }    
    
           
        function fnGridfill()
            {
            if(hid_memberid.value=="" || hid_memberid.value=="0")
            { 
                postBackHiddenField(pageCtrlBaseStr + "hidgridfill");
               }
               if(hid_moduleid.value=="" || hid_moduleid.value=="0")
            { 
                   postBackHiddenField(pageCtrlBaseStr + "hidgridfill");
               }
            }