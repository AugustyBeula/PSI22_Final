// JScript File
 

  var strService="LedgerTypesService";
  var masterctrl="IdeatecMaster";
  var contentholder="ContentPlaceHolder1";
  var ctrlstr=masterctrl +"_" + contentholder+"_";
  var usrctrlstr="ctrlcommunicationdetails_";
  
  var hid_id;
  var txt_Name;
  var chk_HasAddress;
  var cbo_BasicType;
  var chkIsActive;
  var btnLedgerList;
  
        function fnservice()
           {
                return strService;
           }

         function fnElements()
         {          
                    hid_id=document.getElementById(ctrlstr+"hidid");
                  
                    txt_Name=document.getElementById(ctrlstr+"txtName");
                    
                    chk_HasAddress=document.getElementById(ctrlstr+"chkHasAddress");
                     
                    cbo_BasicType = document.getElementById(ctrlstr + "cboBasicType");

                    chkIsActive = document.getElementById(ctrlstr + "chkIsActive");

                    btnLedgerList = document.getElementById(ctrlstr + "btnLedgerList");
                   
          }
          
          
          
        function fnvalidate()
       
           { 
                 
     
                    var strerrmsg="";
                    fnElements();
                     lblMsg=document.getElementById("lblmsg");
                     lblMsg.innerText ="";  
                                    
                if(fnRestrictSplChars()==false)
                    return false;
                    
                    if(trimAll(txt_Name.value)=="") 
                        strerrmsg+="Ledger Name\n";
                        
//                   if(trimAll(cbo_BasicType.value)=="-1") 
//                        strerrmsg+="Basic Type\n";
          
            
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
 
                 
                 fnElements();
                      lblMsg=document.getElementById("lblmsg");
                   lblMsg.innerText =""; 
                                  
                   var strparam = "";
                   var stractive = true;
                 
                  switch(methodType)
                      {
                          case "insert":
                                ModeFlag=true;
                               strparam = fnconcat("CompanyId" , OleDbTypeInteger, "compid",1);
                               strparam += fnconcat("Name" , OleDbTypeVarChar  ,  txt_Name.value,1);
                               strparam += fnconcat("HasAddress" , OleDbTypeBoolean  ,  chk_HasAddress.checked,1);
//                               strparam += fnconcat("Basic_LedgerTypeID" ,  OleDbTypeInteger ,cbo_BasicType.value ,1);
                               if(trimAll(cbo_BasicType.value)=="-1") 
                                  strparam += fnconcat("Basic_LedgerTypeID" ,  OleDbTypeInteger ,0 ,1);
                               else
                               strparam += fnconcat("Basic_LedgerTypeID" ,  OleDbTypeInteger ,cbo_BasicType.value ,1);
                               
                               strparam += fnconcat("Reserved", OleDbTypeInteger, 0, 1);

                               strparam += fnconcat("IsActive", OleDbTypeBoolean, stractive, 1);
                              
                               return strparam;
                               break;  
                         alert(strparam);
                              
                        case "update":
                               ModeFlag=true;
                               strparam = fnconcat("CompanyId" , OleDbTypeInteger, "compid",1);
                               strparam += fnconcat("Name" , OleDbTypeVarChar  ,  txt_Name.value,1);
                               strparam += fnconcat("HasAddress" , OleDbTypeBoolean  ,   chk_HasAddress.checked,1);
//                               strparam += fnconcat("Basic_LedgerTypeID" , OleDbTypeInteger  ,  cbo_BasicType.value,1);
                                if(trimAll(cbo_BasicType.value)=="-1") 
                                  strparam += fnconcat("Basic_LedgerTypeID" ,  OleDbTypeInteger ,0 ,1);
                                  else
                               strparam += fnconcat("Basic_LedgerTypeID" , OleDbTypeInteger  ,  cbo_BasicType.value,1);
                               
                               strparam += fnconcat("Reserved" ,  OleDbTypeInteger , 0 ,1);
                               strparam += fnconcat("LedgerTypeID", OleDbTypeInteger, hid_id.value, 1);
                               strparam += fnconcat("IsActive", OleDbTypeBoolean, chkIsActive.checked, 1);

                               return strparam;
                               break;
                            
                        case "delete":
                              ModeFlag=true;
                                strparam = fnconcat("FA_LedgerTypeID" ,  OleDbTypeInteger , hid_id.value,0);
                         
                                return strparam;
                                break;
                                
                          case "Search":
                                return "../Search/Search2005.aspx?tgnm=sr_LedgerTypes";
                                break;
                           case "Report":
                                //window.open("../Reports/RP_Currency.aspx");
                                break;
                      }
        
            }
//            
            
        
         function fnInsert(result)
          { 
              var lblAlertMsg=document.getElementById("lblAlertMsg");
                  if(lblAlertMsg!=null)
                  lblAlertMsg.innerHTML="";
              lblMsg=document.getElementById("lblmsg");
              var divaadd=document.getElementById("divadd");
              if(fnIsValidNumber(result)==true)
              {
              fnDisErr("Ledger Type", result, "Insertion", "Inserted" ,lblMsg );
              }
              else
              {
              divadd.style.display ="table-cell";
              fnDisErr("Ledger Type", result, "Insertion", "Inserted" ,lblMsg );
              }
          }

        function fnUpdate(result)
          {
              var lblAlertMsg=document.getElementById("lblAlertMsg");
                  if(lblAlertMsg!=null)
                  lblAlertMsg.innerHTML="";
              lblMsg=document.getElementById("lblmsg");
              var divamod=document.getElementById("divmod");
              if(fnIsValidNumber(result)==true)
              {
              fnDisErr("Ledger Type", result, "Updation", "Updated",lblMsg  );
              }
              else
              {
              fnDisErr("Ledger Type", result, "Updation", "Updated",lblMsg  );
              divamod.style.display="table-cell";
              }
          }

//        function fnDelete(result)
//          {
//                 lblMsg=document.getElementById("lblmsg");
//                 fnDelDisErr("Ledger Type", result, "Deletion", "Deleted",lblMsg  );
//          }

        function fnDelete(result)
            {
                var lblMsg=document.getElementById("lblMsg");
                if(!isNaN(result))
                fnDelDisErr("Ledger Type", result, "Deletion", "Deleted",lblMsg);
                else
                fnDelErr("Ledger Type",lblMsg);
            }



        function fnclear()
           {
                 fnElements();
                            
                 if(ModeFlag==false)
                 {
                 txt_Name.disabled=false;
                 chk_HasAddress.disabled=false;
                 cbo_BasicType.disabled=false;
                 txt_Name.value="";
                 chk_HasAddress.checked=false;
                 cbo_BasicType.value="-1";
                 txt_Name.focus();
                 var divaActive = document.getElementById("divActive");
                 divaActive.style.display = "none";
                 btnLedgerList.style.display = "none";
                 }
                 if(ModeFlag==true)
                 {
                 txt_Name.disabled=true;
                 chk_HasAddress.disabled=true;
                 cbo_BasicType.disabled = true;
                 chkIsActive.disabled = true;
                 }
                 fnusctrl_Clear();
        }

        function fnLedgerList()
        {
            
            fnElements();
            window.open("../FA/LedgerList.aspx?LedgerTypeID=" + hid_id.value);
        }





