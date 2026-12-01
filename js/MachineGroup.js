// JScript File

 var strService="MachineGroupService";
 var masterctrl="IdeatecMaster";
 var contentholder="ContentPlaceHolder1";
 var ctrlstr=masterctrl +"_" + contentholder+"_";
 var txt_id;
 var txt_Name;
 var txt_Desc;
 var chk_Active;
 var hid_id; 
 var usrctrlstr  =ctrlstr + "$" +"AMDVC"; 
         function fnservice()
           {
                return strService;
           }

         function fnElements()
         {
     
                    txt_Name=document.getElementById(ctrlstr+"txtName");
                    txt_Desc=document.getElementById(ctrlstr+"txtDesc");
                    chk_Active=document.getElementById(ctrlstr+"chkActive");
                    hid_id=document.getElementById(ctrlstr+"hidid");
             
               
          }
          
 
         function fnvalidate()
            {

                    var strerrmsg="";
                         if(fnRestrictSplChars()==false)
                  return false;
                    fnElements();
                    
                       
                 var lblMsg=document.getElementById("lblmsg");
                 lblMsg.innerText ="";             
                    if(trimAll(txt_Name.value)=="") 
                        strerrmsg+="Machine Group Name\n";
                    
                    var s= txt_Desc.value.length
                    if(s>1000) 
                     strerrmsg+="Enter Description length with in 1000 Characters";
                                       
                     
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
                  
                  var stractive=true;
                 var strinactive=false;
                 
                 fnElements();
                                                  
                 var strparam=""
                 
                  switch(methodType)
                      {
                            
                         case "insert":
                               ModeFlag=true;
                               strparam=fnconcat("MGname" , OleDbTypeVarChar  , trimAll(txt_Name.value),1);
                            
                              
                           
                              
                               strparam += fnconcat("Desc" , OleDbTypeVarChar  ,fnNewLineChar(txt_Desc.value),1);
                              
                               strparam += fnconcat("IsActive" , OleDbTypeBoolean  ,stractive,1);
                               strparam +=fnconcat("createdby", OleDbTypeInteger , "EID", 0);
                                                                            
                               return strparam;
                               
                               break;
                              
                        case "update":
                              ModeFlag=true;  
                              strparam = fnconcat("MGname" , OleDbTypeVarChar  , trimAll(txt_Name.value),1);
                              
                               strparam += fnconcat("Desc" , OleDbTypeVarChar  , fnNewLineChar(txt_Desc.value),1);                        
                               strparam += fnconcat("IsActive" , OleDbTypeBoolean  ,chk_Active.checked,1);
                               strparam += fnconcat("MachineGroupID" , OleDbTypeInteger , hid_id.value,1);
                                strparam +=fnconcat("updateddt",OleDbTypeDBDate, "dbdt", 1)
                                strparam +=fnconcat("updatedby", OleDbTypeInteger,"EID", 0)
                       
                            
                               return strparam;
                              
                               break;
                            
                        case "delete":
                              ModeFlag=true;
                               strparam = fnconcat("MachineGroupID" , OleDbTypeInteger , hid_id.value,1);
                           
                              strparam += fnconcat("IsActive" ,  OleDbTypeBoolean  , strinactive,0);
                            
                               return strparam;
                               break;
                               
                          case "Search":
                                  return "../Search/Search2005.aspx?tgnm=sr_MachineGroup";
                               break;
                         case "Report":
                             window.open("../Reports/RP_MachineGroup.aspx");
                              break;
                      }
        
            }
            
            
//        function fnInsert(result)
//          { 
//              var lblMsg=document.getElementById("lblMsg");
//              fnDisErr("Machine Group", result, "Insertion", "Inserted" ,lblMsg );
//          }

//        function fnUpdate(result)
//          {
//              var lblMsg=document.getElementById("lblMsg");
//              fnDisErr("Machine Group", result, "Updation", "Updated",lblMsg  );
//          }



    function fnInsert(result)
            { 
                var lblMsg=document.getElementById("lblmsg");
                if(result== -1  ||  result==-100)
                {
                if(result!="-1")
                    fnDisErr("Tax:"+result, 1, "Insertion", "Inserted" ,lblMsg );
                    else
                    fnDisErr("Tax",result, "Insertion", "Inserted" ,lblMsg );
                }
                else
                {
                    lblMsg.innerHTML ="Machine Group Inserted Successfully";
                    fnAddctrlSetting();
                    fnPrintDisable();
                }
            }
            
            
    function fnUpdate(result)
            {
                lblMsg=document.getElementById("lblmsg");

                if(result== -1  ||  result==-100)
                    {
                        fnDisErr("Machine Group", result, "Updation", "Updated",lblMsg  );
                        fnusrctrl_moddelBlock();
                    }
                    else
                    {
                        if(result=="1")
                        {
                            fnDisErr("Machine Group", result, "Updation", "Updated",lblMsg  );
                            fnPrintDisable();
                        }
                        else
                            lblMsg.innerText=result;
                    }
            }




//        function fnDelete(result)
//          {
//              var lblMsg=document.getElementById("lblMsg");
//              fnDelDisErr("Machine Group", result, "Deletion", "Deleted",lblMsg  );
//          }
        
       function fnDelete(result)
            {
           var lblMsg = document.getElementById("lblmsg");
                if(!isNaN(result))
                fnDelDisErr("Machine Group", result, "Deletion", "Deleted",lblMsg);
                else
                fnDelErr("Machine Group",lblMsg);
            }
            
        function fnclear()
           {
                 fnElements();
         
                
                if(ModeFlag==false)
                 {
                 txt_Name.value="";
                 txt_Desc.value="";
                 fnusctrl_Clear();
                 var divaActive=document.getElementById("divActive");
                 divaActive.style.display="none"; 
                 txt_Name.focus();
                 }
                 
                if(ModeFlag==true)
                 {
                    var divamod=document.getElementById("divmod");
                        if(divamod!=null)
                        divamod.style.display="none";
                 }


                 
             }





 function fnFormatGrid()
            {

            fnPrintDisable();
               var hidActiveCtrlColorReQ =document.getElementById(masterctrl + "_" + contentholder + "_" + "GridColor_hid_ActiveCtrlColorReQ");
               if(hidActiveCtrlColorReQ.value=="1")
                    fn_SetCtrlColors();
                fnload(1);
            }