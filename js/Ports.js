
// JScript File

  var strService="PortsService";
  var masterctrl="IdeatecMaster";
  var contentholder="ContentPlaceHolder1";
  var ctrlstr=masterctrl +"_" + contentholder+"_";
  var usrctrlstr="ctrlcommunicationdetails_";
  
  var hid_id;
  var txt_PortName;
  var cbo_country;
  var chk_Active;
  var txtCode;
  
        function fnservice()
           {
                return strService;
           }

         function fnElements()
         {          
                    hid_id=document.getElementById(ctrlstr+"hidid");
                    txt_PortName=document.getElementById(ctrlstr+"txtName");
                    cbo_country=document.getElementById(ctrlstr+"cboCountry");
                    chk_Active = document.getElementById(ctrlstr + "chkActive")
                    txtCode = document.getElementById(ctrlstr + "txtCode");
                    
          }
          
          
          
        function fnvalidate()
       
         {
            if (fnRestrictSplChars() == false)
                return false;

           fnErrCtrlReset();
          
            var strerrmsg="";
               if(fnRestrictSplChars()==false)
                  return false;
                    fnElements();
                    
                                    
           if(trimAll(txt_PortName.value)=="") 
               strerrmsg+="Port Name\n";
              
           if (trimAll(txtCode.value) == "")
               strerrmsg += "Port Code\n";

           if(trimAll(cbo_country.value)=="-1" || trimAll(cbo_country.value)=="") 
               strerrmsg+="Country Name\n";
                 
                
                         
                   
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
                 lblMsg=document.getElementById("lblmsg");
                 lblMsg.innerText ="";
                
                 var stractive=true;
                 var strinactive=false;
                 
                 fnElements();
                 
                                  
                 var strparam="";
                 
                  switch(methodType)
                      {
                          case "insert":
                               
                               ModeFlag=true;
                               strparam = fnconcat("Name" , OleDbTypeVarChar  ,  trimAll(txt_PortName.value),1);
                               strparam += fnconcat("Country" , OleDbTypeInteger  ,  cbo_country.value,1);
                               strparam += fnconcat("IsActive", OleDbTypeBoolean, stractive, 1);
                               strparam += fnconcat("Code", OleDbTypeVarChar, trimAll(txtCode.value), 1);
                               strparam +=fnconcat("createdby", OleDbTypeInteger , "EID", 0);
                               return strparam;
                               break;  
                         
                              
                        case "update":
                               ModeFlag=true;
                               strparam = fnconcat("Name" , OleDbTypeVarChar  ,  trimAll(txt_PortName.value),1);
                               strparam += fnconcat("Country" , OleDbTypeInteger  ,  cbo_country.value,1);
                               strparam += fnconcat("IsActive", OleDbTypeBoolean, chk_Active.checked, 1);
                               strparam += fnconcat("Code", OleDbTypeVarChar, trimAll(txtCode.value), 1);
                               strparam += fnconcat("PortID" ,  OleDbTypeInteger , hid_id.value,1);
                               strparam +=fnconcat("updateddt",OleDbTypeDBDate, "dbdt", 1)
                                strparam +=fnconcat("updatedby", OleDbTypeInteger,"EID", 0)
                             
         
                               return strparam;
                               break;
//                            
                        case "delete":
                                ModeFlag=true;
                                strparam = fnconcat("PortID" ,  OleDbTypeInteger , hid_id.value,0);
                             //   strparam += fnconcat("IsActive" ,  OleDbTypeBoolean ,strinactive ,0);
                                return strparam;
                                break;
//                               
                          case "Search":
                                  return "../Search/Search2005.aspx?tgnm=sr_Ports";
                               break;
                         case "Report":
                             window.open("../Reports/RP_Ports.aspx");
                              break;
                      }
        
            }
//            
            
            
            function fnInsert(result)
         {
               
                var lblMsg=document.getElementById("lblmsg");
                if(result== -1  ||  result==-100)
                {
                    if (result != "-1")
                    fnDisErr("Port Name or Code", result, "Duplication", "Duplication", lblMsg);
                   
                    else
                        fnDisErr("Port Name or Code", result, "Duplication", "Duplication", lblMsg);
                }
                else
                {
                    lblMsg.innerHTML ="Port Inserted Successfully";
                    fnAddctrlSetting();
                    fnPrintDisable();
                }
            }

            
            
            
            function fnUpdate(result)
            {
                lblMsg=document.getElementById("lblmsg");

                if(result== -1  ||  result==-100)
                    {
                    fnDisErr("Port Name or Code", result, "Duplication", "Duplication", lblMsg);
                        fnusrctrl_moddelBlock();
                    }
                    else
                    {
                        if(result=="1")
                        {
                            fnDisErr("Port", result, "Updation", "Updated",lblMsg  );
                            fnPrintDisable();
                        }
                        else
                            lblMsg.innerText=result;
                    }
            }
            
        
////         function fnInsert(result)
////          { 
////              lblMsg=document.getElementById("lblmsg");
////              fnDisErr("Port", result, "Insertion", "Inserted" ,lblMsg );
////          }

////        function fnUpdate(result)
////          {
////              lblMsg=document.getElementById("lblmsg");
////              fnDisErr("Port", result, "Updation", "Updated",lblMsg  );
////             // chk_Active.style.display="none";
////          }

//        function fnDelete(result)
//          {
//                 lblMsg=document.getElementById("lblmsg");
//                 fnDelDisErr("Port", result, "Deletion", "Deleted",lblMsg  );
//          }


        function fnDelete(result)
            {
                var lblMsg=document.getElementById("lblMsg");
                if(!isNaN(result))
                fnDelDisErr("Port", result, "Deletion", "Deleted",lblMsg);
                else
                fnDelErr("Port",lblMsg);
            }


        function fnclear()
           {
            fnElements();
            if (ModeFlag == false) {
                txt_PortName.value = "";
                txtCode.value = "";
                cbo_country.value = "-1";
                fnusctrl_Clear();
                var divaActive = document.getElementById("divActive");
                divaActive.style.display = "none";
                txt_PortName.focus();
            }
            if (ModeFlag == true) {
                var divamod = document.getElementById("divmod");
                if (divamod != null)
                    divamod.style.display = "none";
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



