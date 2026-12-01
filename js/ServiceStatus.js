// JScript File
var strService="ServiceStatus";
 var masterctrl="IdeatecMaster";
  var contentholder="ContentPlaceHolder1";
  var ctrlstr = masterctrl + "_" + contentholder + "_";

var txtName;
var txtbox_area;
var cbo_PriorityLevel;
var txthi_id;
var chk_Active;

        function fnservice()
            {
                return strService;
            }

        function fnElements()
        {
            
                txtName=document.getElementById(ctrlstr+"txtName");
                txtbox_area=document.getElementById(ctrlstr+"textarea_Description");
                cbo_PriorityLevel=document.getElementById(ctrlstr+"cboPriorityLevel");
                chk_Active=document.getElementById(ctrlstr+"chkActive");
                txthi_id=document.getElementById(ctrlstr+"hid_id");
            }


        function fnvalidate()
            {
                var strerrmsg="";
                 if(fnRestrictSplChars()==false)
                  return false;
                    fnElements();
                                    
                    if(trimAll(txtName.value)=="") 
                        strerrmsg+="ServiceStatus Name\n";
                                    
                var s= txtbox_area.value.length
                    
                    if(s>1000) 
                        strerrmsg+="Enter Description length with in 1000 Characters\n";
                     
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
          
                var lblMsg=document.getElementById("lblmsg");
                    lblMsg.innerText ="";
                
                var stractive=true;
                var strinactive=false;
                 
                    fnElements();
                 
                var strparam=""
                     
                    switch(methodType)
                        {
                       
                            case "insert":
                                ModeFlag=true;
                                strparam=fnconcat("Name" , OleDbTypeVarChar  , trimAll(txtName.value),1);
                                strparam += fnconcat("Description" , OleDbTypeVarChar , fnNewLineChar(txtbox_area.value), 1);
                                //strparam += fnconcat("Priority" , OleDbTypeInteger  , cbo_PriorityLevel.value,1);
                                if(cbo_PriorityLevel.value=="-1")
                                strparam += fnconcat("Priority" , OleDbTypeInteger  , "",1);
                                else
                                strparam += fnconcat("Priority" , OleDbTypeInteger  , cbo_PriorityLevel.value,1);
                                strparam += fnconcat("IsActive" , OleDbTypeBoolean  , stractive,1);
                                 strparam +=fnconcat("createdby", OleDbTypeInteger , "EID", 0);

                                return strparam;
                                break;
                              
                            case "update":
                                ModeFlag=true;
                                strparam = fnconcat("ServiceStatusID" , OleDbTypeInteger  ,txthi_id.value,1);
                                strparam +=fnconcat("Name" , OleDbTypeVarChar  , trimAll(txtName.value),1);
                                strparam += fnconcat("Description" , OleDbTypeVarChar , fnNewLineChar(txtbox_area.value), 1);
                                //strparam += fnconcat("Priority" , OleDbTypeInteger  , cbo_PriorityLevel.value,1);
                                if(cbo_PriorityLevel.value=="-1")
                                strparam += fnconcat("Priority" , OleDbTypeInteger  , "",1);
                                else
                                strparam += fnconcat("Priority" , OleDbTypeInteger  , cbo_PriorityLevel.value,1);
                                strparam += fnconcat("IsActive" , OleDbTypeBoolean  , chk_Active.checked,1);
                                strparam +=fnconcat("updateddt",OleDbTypeDBDate, "dbdt", 1)
                                strparam +=fnconcat("updatedby", OleDbTypeInteger,"EID", 0)
                               
                                return strparam;
                                break;
                            
                            case "delete":
                              
                                ModeFlag=true;
                                strparam = fnconcat("ServiceStatusID" , OleDbTypeInteger  ,txthi_id.value,0);
                               
                            
                                return strparam;
                                break;
                               
                            case "Search":
                                return "../Search/Search2005.aspx?tgnm=sr_ServiceStatus";
                                break;
                            
                            case "Report":
                             window.open("../Reports/RP_ServiceStatus.aspx");
                              break;
                        }
        
            }
            
            
             function fnInsert(result)
            { 
                var lblMsg=document.getElementById("lblmsg");
                if(result== -1  ||  result==-100)
                {
                if(result!="-1")
                    fnDisErr("Service Status:"+result, 1, "Insertion", "Inserted" ,lblMsg );
                    else
                    fnDisErr("Service Status",result, "Insertion", "Inserted" ,lblMsg );
                }
                else
                {
                    lblMsg.innerHTML ="Service Status Inserted Successfully";
                    fnAddctrlSetting();
                    fnPrintDisable();
                }
            }



            function fnUpdate(result)
            {
                lblMsg=document.getElementById("lblmsg");

                if(result== -1  ||  result==-100)
                    {
                        fnDisErr("Service Status", result, "Updation", "Updated",lblMsg  );
                        fnusrctrl_moddelBlock();
                    }
                    else
                    {
                        if(result=="1")
                        {
                            fnDisErr("Service Status", result, "Updation", "Updated",lblMsg  );
                            fnPrintDisable();
                        }
                        else
                            lblMsg.innerText=result;
                    }
            }
            
            
            
//            
//        function fnInsert(result)
//          { 
//              var lblMsg=document.getElementById("lblmsg");
//              fnDisErr("Service Status", result, "Insertion", "Inserted" ,lblMsg );
//          }

//        function fnUpdate(result)
//          {
//              var lblMsg=document.getElementById("lblmsg");
//              fnDisErr("Service Status", result, "Updation", "Updated",lblMsg  );
//          }

//        function fnDelete(result)
//          {
//              var lblMsg=document.getElementById("lblmsg");
//              fnDelDisErr("Service Status", result, "Deletion", "Deleted",lblMsg  );
//          }
        function fnDelete(result)
            {
                var lblMsg=document.getElementById("lblMsg");
                if(!isNaN(result))
                fnDelDisErr("Service Status", result, "Deletion", "Deleted",lblMsg);
                else
                fnDelErr("Service Status",lblMsg);
            }
    
        function fnclear()
           {
              
                fnElements();
                  if(ModeFlag==false)
                    {
                txtName.value="";
                txtbox_area.value="";
                cbo_PriorityLevel.selectedIndex="0";
               // chk_Active.style.display='none';
                fnusctrl_Clear();
                txtName.focus();
                }
                 if(ModeFlag==true)
                 {
                 var divamod=document.getElementById("divmod");
                        if(divamod!=null)
                        divamod.style.display="none";
                 }

                var divaActive=document.getElementById("divActive");
                    divaActive.style.display="none";
                 
            }
            
            
            function fnFormatGrid()
            {

               fnPrintDisable();
               var hidActiveCtrlColorReQ =document.getElementById(masterctrl + "_" + contentholder + "_" + "GridColor_hid_ActiveCtrlColorReQ");
               if(hidActiveCtrlColorReQ.value=="1")
               fn_SetCtrlColors();
               fnload(1);
            }