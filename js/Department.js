
 var strService="DepartmentService";
 var masterctrl="IdeatecMaster";
 var contentholder="ContentPlaceHolder1";
 var ctrlstr=masterctrl +"_" + contentholder+"_";
 var txt_id;
 var txt_Name;
 var txt_Desc;
 var chk_Active;
 var hid_id; 
 var usrctrlstr  =ctrlstr + "_" +"AMDVC"; 
         function fnservice()
           {
                return strService;
           }

         function fnElements()
         {
     
                    txt_Name=document.getElementById(ctrlstr+"txtName");
                    hid_id=document.getElementById(ctrlstr+"hidid");
           
               
          }
          
          function fnFormatGrid()
            {

               fnPrintDisable();
               var hidActiveCtrlColorReQ =document.getElementById(masterctrl + "_" + contentholder + "_" + "GridColor_hid_ActiveCtrlColorReQ");
               if(hidActiveCtrlColorReQ.value=="1")
                fn_SetCtrlColors();
                fnload(1);
            }
          
          
          
 
         function fnvalidate()
            {
             
                    var strerrmsg="";
                         if(fnRestrictSplChars()==false)
                  return false;
                    fnElements();
                    var lblMsg = document.getElementById("lblmsg");
                   lblMsg.innerText =""; 
                                    
                    if(trimAll(txt_Name.value)=="") 
                        strerrmsg+="Department Name\n";
                    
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
                               strparam=fnconcat("Dname" , OleDbTypeVarChar  , trimAll(txt_Name.value),1);
                  
                               strparam +=fnconcat("createdby", OleDbTypeInteger , "EID", 0);
                                                                            
                               return strparam;
                               
                               break;
                              
                        case "update":
                              ModeFlag=true;
                              strparam = fnconcat("Dname" , OleDbTypeVarChar  , trimAll(txt_Name.value),1);
                          
                              strparam += fnconcat("DepartmentID" , OleDbTypeInteger , hid_id.value,1);
                              strparam +=fnconcat("updateddt",OleDbTypeDBDate, "dbdt", 1)
                              strparam +=fnconcat("updatedby", OleDbTypeInteger,"EID", 0)
                       
                            
                               return strparam;
                              
                               break;
                            
                        case "delete":
                              
                             strparam = fnconcat("MachineGroupID" , OleDbTypeInteger , hid_id.value,0);
                           
                           //   strparam += fnconcat("IsActive" ,  OleDbTypeBoolean  , strinactive,0);
                            
                               return strparam;
                               break;
                               
                          case "Search":
                                  return "../Search/Search2005.aspx?tgnm=sr_Department";
                               break;
                          case "Report":
                             window.open("../Reports/RP_Department.aspx");
                              break;     
                      }
        
            }
            
            
//        function fnInsert(result)
//          { 
//              var lblMsg=document.getElementById("lblMsg");
//              fnDisErr("Department", result, "Insertion", "Inserted" ,lblMsg );
//          }

//        function fnUpdate(result)
//          {
//              var lblMsg=document.getElementById("lblMsg");
//              fnDisErr("Department", result, "Updation", "Updated",lblMsg  );
//          }

//        function fnInsert(result)
//            { 
//                var lblMsg=document.getElementById("lblmsg");
//                if(result== -1  ||  result==-100)
//                {
//                if(result!="-1")
//                    fnDisErr("Department:"+result, 1, "Insertion", "Inserted" ,lblMsg );
//                    else
//                    fnDisErr("Department",result, "Insertion", "Inserted" ,lblMsg );
//                }
//                else
//                {
//                    lblMsg.innerHTML ="Department Inserted Successfully";
//                    fnAddctrlSetting();
//                    fnPrintDisable();
//                }
//            }



//        function fnUpdate(result)
//            {
//                lblMsg=document.getElementById("lblmsg");

//                if(result== -1  ||  result==-100)
//                    {
//                        fnDisErr("Department", result, "Updation", "Updated",lblMsg  );
//                        fnusrctrl_moddelBlock();
//                    }
//                    else
//                    {
//                        if(result=="1")
//                        {
//                            fnDisErr("Department", result, "Updation", "Updated",lblMsg  );
//                            fnPrintDisable();
//                        }
//                        else
//                            lblMsg.innerText=result;
//                    }
//            }



function fnInsert(result)
       {
    
                var lblMsg=document.getElementById("lblmsg");
                if(result== -1  ||  result==-100)
                {
                if(result!="-1")
                    fnDisErr("Department:",result,"Duplication","Duplication",lblMsg);
                    //fnDisErr("Machine Model:"+result, 1, "Insertion", "Inserted" ,lblMsg );
                    else
                    fnDisErr("Department",result, "Insertion", "Inserted" ,lblMsg );
                }
                else
                {
                    lblMsg.innerHTML ="Department Inserted Successfully";
                    fnAddctrlSetting();
                    fnPrintDisable();
                }
            }
            
            
            function fnUpdate(result)
            {
                lblMsg=document.getElementById("lblmsg");

                if(result== -1  ||  result==-100)
                    {
                    if(result!="-1")
                    fnDisErr("Department:",result,"Duplication","Duplication",lblMsg);
                    else
                    fnDisErr("Department",result, "Updation", "Updated" ,lblMsg );
                }
                else
                {
                    if(result=="1")
                        {
                            fnDisErr("Department", result, "Updation", "Updated",lblMsg  );
                            fnPrintDisable();
                        }
                        else
                            lblMsg.innerText=result;
                }
                        
            }
            


        function fnDelete(result)
          {
            var lblMsg = document.getElementById("lblmsg");
               if(!isNaN(result))
                fnDelDisErr("Department", result, "Deletion", "Deleted",lblMsg);
                else
                   fnDelErr("Department",lblMsg);
          }
        
    
        function fnclear()
           {
                 fnElements();
                  if(ModeFlag==false)
                 {
                 txt_Name.value="";
                 txt_Name.focus();
                 fnusctrl_Clear();
                 }
                 if(ModeFlag==true)
                 {
                 var divamod=document.getElementById("divmod");
                        if(divamod!=null)
                        divamod.style.display="none";
                 }

             }



