// JScript File

 var strService="GroupAdministrationService";
 var masterctrl="IdeatecMaster";
 var contentholder="ContentPlaceHolder1";
 var ctrlstr=masterctrl +"_" + contentholder+"_";
 var cbo_AvailableGroups;
 var lst_AvailableUsers;
 var lst_SelectedUsers;
 var hiddelid; 
 var hidaddid; 
 var btn_Left;
 var btn_Right;
 var lbl_avl;
 var lbl_sel;
 var usrctrlstr  =ctrlstr + "_" +"AMDVC"; 
         function fnservice()
           {
                return strService;
           }

         function fnElements()
         {
     
                    cbo_AvailableGroups=document.getElementById(ctrlstr+"cboAvailableGroups");
                    lst_AvailableUsers=document.getElementById(ctrlstr+"lstAvailableUsers");
                    lst_SelectedUsers=document.getElementById(ctrlstr+"lstSelectedUsers");
                    hiddelid=document.getElementById(ctrlstr+"hid_deleteID");
                    hidaddid=document.getElementById(ctrlstr+"hid_AddId");
                    btn_Left=document.getElementById(ctrlstr+"btnLeft");
                    btn_Right=document.getElementById(ctrlstr+"btnRight");
                    lbl_avl=document.getElementById(ctrlstr+"lblavl");
                    lbl_sel=document.getElementById(ctrlstr+"lblsel");
         }
          
 
         function fnvalidate()
            {

                    var strerrmsg="";
                    fnElements();
                    
                               
                    if(cbo_AvailableGroups.value=="-1")
                        strerrmsg+="UserGroup Name\n";
                       
                    if(strerrmsg!="")
                        {
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            return false;
                        }
                    else
                        return true;
            }
          function fnGroupsSeleted()
            {
                    var strerrmsg="";
                    fnElements();
                    if(cbo_AvailableGroups.value!="-1")
                    if(lst_AvailableUsers.value=="-1")
                         strerrmsg+="AvailableUsers Name\n";

                    if(lst_SelectedUsers.value=="-1")
                         strerrmsg+="SelectedUsers Name\n";   
                    
                    if(strerrmsg!="")
                        {
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            return false;
                        }
                    else
                        return true;
            }  
        
       function CallWebMethod(methodType)
            {
          
           var lblMsg = document.getElementById("lblmsg");
                 lblMsg.innerText ="";
                
                  var stractive=true;
                 var strinactive=false;
                 
                 fnElements();
                                                  
                 var strparam=""
                 
                  switch(methodType)
                      {
                            
                         case "insert":
                               
                               return strparam;
                               break;
                              
                        case "update":
                        
                              strparam=fnconcat("UserGroupID" , OleDbTypeInteger  , cbo_AvailableGroups.value,1);
                              strparam += fnconcat("ExecutiveID" , OleDbTypeInteger , hidaddid.value,1);
                              strparam += fnconcat("UserGroupExecutiveID" , OleDbTypeInteger , hiddelid.value,0);
                              return strparam;
                              break;
                            
                        case "delete":
                        
//                              strparam = fnconcat("UserGroupID" , OleDbTypeInteger , hidid.value,0);
                              return strparam;
                              break;
                               
                        case "Search":
                        
//                                  return "../Search.aspx?tgnm=sr_UserGroup";
                               break;
                      }
        
            }
            
            
        function fnInsert(result)
       { 

            var lblMsg = document.getElementById("lblmsg");
              fnDisErr("UserGroup", result, "Insertion", "Inserted" ,lblMsg );
          }

        function fnUpdate(result) {
            
            var divamod = document.getElementById("divmoddel");
            var lblMsg = document.getElementById("lblmsg");
            if (result == 1) {

                fnDisErr("UserGroup", result, "Updation", "Updated", lblMsg);
            }
            else {

                divamod.style.display = "table-cell";
                lblMsg.innerText = result;
            }
        }
        function fnDelete(result)
          {
            var lblMsg = document.getElementById("lblmsg");
              fnDelDisErr("UserGroup", result, "Deletion", "Deleted",lblMsg  );
          }
        
    
        function fnclear()
           {
                 fnElements();

             hiddelid.value="";
             hidaddid.value="";
              
             if(cbo_AvailableGroups.value!="-1")
              {
              lst_SelectedUsers.style.display="none";
              lst_AvailableUsers.style.display="none";
              lbl_avl.style.display="none";
              lbl_sel.style.display="none";
               var divimgbtn=document.getElementById("imgbtn");
                  divimgbtn.style.display="none";
            }
              
               cbo_AvailableGroups.value="-1";
               cbo_AvailableGroups.focus();
               
              var divaadd=document.getElementById("divadd");
                  divaadd.style.display="none";
              var divamod=document.getElementById("divmoddel");
                  divamod.style.display="table-cell";
            }
            
            function fnFormatGrid()
            {
                var hidActiveCtrlColorReQ =document.getElementById(masterctrl + "_" + contentholder + "_" + "GridColor_hid_ActiveCtrlColorReQ");
                if(hidActiveCtrlColorReQ.value=="1")
                    fn_SetCtrlColors();
                    
                    fnload(1);
            }

                function fnSelectItem()
                   {
                    postBackHiddenField(ctrlstr+"HiddendrpAvagroup");
                    return true;
                   }

               function postBackHiddenField(hiddenFieldID)
                    {
                       var hiddenField = $get(hiddenFieldID);
                       if (hiddenField)
                        {
                          hiddenField.value = (new Date()).getTime();
                          __doPostBack(hiddenFieldID,'');
                        }
                    }
                    
                    function RequestHandlerload() 
                {
                
                Sys.WebForms.PageRequestManager.getInstance().add_endRequest(fnpageload);
                } 
            
            function fnpageload()
                {
                
                      var ctrl_mode=document.getElementById(ctrlstr + "AMDVC_" +"ctrlmode");
                      var  strck=ctrl_mode.value;
                      fnElements();
                     if(strck=="1")
                        { 
                        var divaadd=document.getElementById("divadd");
                        divadd.style.display ="none";
                  
                        var divamod=document.getElementById("divmoddel");
                        divamod.style.display="table-cell";
                        }
                }
                
         function fnnewuserPopUp()
           {
             fnElements();
             window.open("../Admin/User_Group.aspx");
           }