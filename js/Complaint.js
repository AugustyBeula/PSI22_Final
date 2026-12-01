// JScript File
var strService="ComplaintService";
var masterctrl="IdeatecMaster";
var contentholder="ContentPlaceHolder1";
var ctrlstr = masterctrl + "_" + contentholder + "_";
  
var txtName;
var txt_Description;
var cboPriorityLevel;
var chkActive;
var h_txt_id;
var lblMsg;
  
        function fnservice()
           {
                return strService;
           }

         function fnElements()
        {
             

                    txtName=document.getElementById(ctrlstr+"txtName");
                    txt_Description = document.getElementById(ctrlstr + "txt_description");
                    cboPriorityLevel=document.getElementById(ctrlstr+"cboPriorityLevel");
                    chkActive = document.getElementById(ctrlstr + "chkActive");
                    h_txt_id=document.getElementById(ctrlstr+"h_txt_id");
         }
          
                    
          
         function fnvalidate()
         {
             
                  var strerrmsg="";
                  if(fnRestrictSplChars()==false)
                  return false;
                    fnElements();
                    lblMsg = document.getElementById("lblmsg");
                    lblMsg.innerText =""; 
                    
                                    
                    if(trimAll(txtName.value)=="") 
                        strerrmsg+="Name\n";
                   
                    if(trimAll(cboPriorityLevel.value)=="-1") 
                        strerrmsg+="Priority\n";
                         
                    
                                       
                   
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
                 lblMsg = document.getElementById("lblmsg");
                    lblMsg.innerText =""; 

                 var strparam=""
                 
                 
             
                  switch(methodType)
                      {
                            
                         case "insert":
                               ModeFlag=true;
                               strparam  = fnconcat("Name" , OleDbTypeVarChar  , trimAll(txtName.value),1);
                               strparam += fnconcat("Description" , OleDbTypeVarChar  , fnNewLineChar(txt_Description.value),1);
                               strparam += fnconcat("Priority" , OleDbTypeInteger  , cboPriorityLevel.value,0); 
                               
                        
                               return strparam;
                               break;
                              
                        case "update":
                               ModeFlag=true;
                               strparam = fnconcat("ComplaintID" , OleDbTypeInteger  , h_txt_id.value,1); 
                               strparam += fnconcat("Name" , OleDbTypeVarChar  , trimAll(txtName.value),1);
                               strparam += fnconcat("Description" , OleDbTypeVarChar  , fnNewLineChar(txt_Description.value),1);
                               strparam += fnconcat("Priority" , OleDbTypeInteger  , cboPriorityLevel.value,1); 
                               if (chkActive.checked)
                               {
                                    strparam += fnconcat("IsActive" , OleDbTypeBoolean  , stractive,0); 
                               }
                               else
                               {
                                    strparam += fnconcat("IsActive" , OleDbTypeBoolean  , strinactive,0); 
                                }
                               return strparam;
                               break;
                            
                        case "delete":
                              
                               ModeFlag=true;
                               strparam = fnconcat("ComplaintID" , OleDbTypeInteger  , h_txt_id.value,0); 
                            
                               return strparam;
                               break;
                               
                          case "Search":
                                  return "../Search/Search2005.aspx?tgnm=sr_complaint";
                               break;
                               
                        case "Report":
                             window.open("../Reports/RP_Complaint.aspx");
                              break;
                      }
        
            }
            
            
            
            
  function fnInsert(result)
            { 
      var lblMsg = document.getElementById("lblmsg");
                if(result== -1  ||  result==-100)
                {
                if(result!="-1")
                    fnDisErr("Complaint:"+result, 1, "Insertion", "Inserted" ,lblMsg );
                    else
                    fnDisErr("Complaint",result, "Insertion", "Inserted" ,lblMsg );
                }
                else
                {
                    lblMsg.innerHTML ="Complaint Inserted Successfully";
                    fnAddctrlSetting();
                    fnPrintDisable();
                }
            }



            function fnUpdate(result)
            {
                lblMsg = document.getElementById("lblmsg");

                if(result== -1  ||  result==-100)
                    {
                        fnDisErr("Complaint", result, "Updation", "Updated",lblMsg  );
                        fnusrctrl_moddelBlock();
                    }
                    else
                    {
                        if(result=="1")
                        {
                            fnDisErr("Complaint", result, "Updation", "Updated",lblMsg  );
                            fnPrintDisable();
                        }
                        else
                            lblMsg.innerText=result;
                    }
            }
            
            
//        function fnInsert(result)
//          { 
//          
//              lblMsg=document.getElementById("lblmsg");
//              fnDisErr("Complaint", result, "Insertion", "Inserted" ,lblMsg );
//          }

//        function fnUpdate(result)
//          {
//              lblMsg=document.getElementById("lblmsg");
//              fnDisErr("Complaint", result, "Updation", "Updated",lblMsg  );
//          }

//        function fnDelete(result)
//          {
//                 lblMsg=document.getElementById("lblmsg");
//                 fnDelDisErr("Complaint", result, "Deletion", "Deleted",lblMsg  );
//          }
        
    function fnDelete(result)
            {
        var lblMsg = document.getElementById("lblmsg");
                if(!isNaN(result))
                fnDelDisErr("Complaint", result, "Deletion", "Deleted",lblMsg);
                else
                fnDelErr("Complaint",lblMsg);
            }
            
        function fnclear()
           {
                 fnElements();
                   
                if(ModeFlag==false)
                    {
                    txtName.value="";
                    txt_Description.value="";
                    cboPriorityLevel.value = "-1";
                     var divaActive=document.getElementById("divActive");
                     divaActive.style.display="none";
                    fnusctrl_Clear();
                    txtName.focus(); txtName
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