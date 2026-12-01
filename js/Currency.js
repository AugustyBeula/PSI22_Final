// JScript File

var strService="CurrencyService";
  var masterctrl="IdeatecMaster";
  var contentholder="ContentPlaceHolder1";
  var ctrlstr=masterctrl +"_" + contentholder+"_";
  var usrctrlstr="ctrlcommunicationdetails_";
  
  var hid_id;
  var txt_CurrencyName;
  var txt_Symbol;
  var txt_ShortName;
  var txt_Fraction;
  var chk_Active;
 
  
        function fnservice()
           {
                return strService;
           }

         function fnElements()
         {          
             hid_id = document.getElementById(ctrlstr + "hidid");
                  
             txt_CurrencyName = document.getElementById(ctrlstr + "txtName");
                    
                //   txt_Symbol=document.getElementById(ctrlstr+"txtSymbol");
                     
             txt_ShortName = document.getElementById(ctrlstr + "txtShortName");
                   
             txt_Fraction = document.getElementById(ctrlstr + "txtFraction");
                   
             chk_Active = document.getElementById(ctrlstr + "chkActive")
                  
                    
          }
          
          
          
        function fnvalidate()
       
           { 
                 
           
                    var strerrmsg="";
                    if(fnRestrictSplChars()==false)
                  return false;
                    fnElements();
                     lblMsg=document.getElementById("lblmsg");
                     lblMsg.innerText ="";  
                                    
                    if(trimAll(txt_CurrencyName.value)=="") 
                        strerrmsg+="Currency Name\n";
                        
//                   if(trimAll(txt_Symbol.value)=="") 
//                        strerrmsg+="Symbol\n";
                        
                  if(trimAll(txt_Fraction.value)=="") 
                        strerrmsg+="Fraction\n";
                              
                 
                    if(trimAll(txt_ShortName.value)=="") 
                        strerrmsg+="ShortName\n";
                              
                    if(strerrmsg!="")
                        {
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            return false;
                        }
                    else
                        return true;
           
     
          }
        
//        
         function CallWebMethod(methodType)
            {
                 lblMsg=document.getElementById("lblmsg");
                 lblMsg.innerText ="";
                
                 var stractive=true;
                 var strinactive=false;
                 
                 fnElements();
                      lblMsg=document.getElementById("lblmsg");
                   lblMsg.innerText =""; 
                                  
                 var strparam="";
                 
                  switch(methodType)
                      {
                          case "insert":
                             
                              ModeFlag=true;
                               strparam = fnconcat("Name" , OleDbTypeVarChar  ,  trimAll(txt_CurrencyName.value),1);
                             //  strparam += fnconcat("Symbol" , OleDbTypeVarChar  ,  txt_Symbol.value,1);
                               strparam += fnconcat("Symbol" , OleDbTypeVarChar  ,  "",1);
                               strparam += fnconcat("ShortName" , OleDbTypeVarChar  ,  txt_ShortName.value,1);
                             
                               strparam += fnconcat("Fraction" , OleDbTypeVarChar  ,  txt_Fraction.value,1);
                               strparam += fnconcat("IsActive" ,  OleDbTypeBoolean ,stractive ,1);
                               strparam +=fnconcat("createdby", OleDbTypeInteger , "EID", 0);
                               return strparam;
                               break;  
                         
                              
                        case "update":
                               ModeFlag=true;
                               strparam = fnconcat("Name" , OleDbTypeVarChar  ,  trimAll(txt_CurrencyName.value),1);
                              // strparam += fnconcat("Symbol" , OleDbTypeVarChar  ,  txt_Symbol.value,1);
                               strparam += fnconcat("Symbol" , OleDbTypeVarChar  ,  "",1);
                               strparam += fnconcat("ShortName" , OleDbTypeVarChar  ,  txt_ShortName.value,1);
                             
                               strparam += fnconcat("Fraction" , OleDbTypeVarChar  ,  txt_Fraction.value,1);
                               strparam += fnconcat("IsActive" ,  OleDbTypeBoolean , chk_Active.checked ,1);
                               strparam += fnconcat("CurrencyID" ,  OleDbTypeInteger , hid_id.value,1);
                               strparam +=fnconcat("updateddt",OleDbTypeDBDate, "dbdt", 1);
                               strparam +=fnconcat("updatedby", OleDbTypeInteger,"EID", 0);
                             
         
                               return strparam;
                               break;
//                            
                        case "delete":
                               ModeFlag=true;
                                strparam = fnconcat("CurrencyID" ,  OleDbTypeInteger , hid_id.value,0);
                              //  strparam += fnconcat("IsActive" ,  OleDbTypeBoolean ,strinactive ,0);
                                return strparam;
                                break;
//                               
                          case "Search":
                                  return "../Search/Search2005.aspx?tgnm=sr_Currency";
                               break;
                           case "Report":
                             window.open("../Reports/RP_Currency.aspx");
                              break;
                      }
        
            }
//            
            
            function fnInsert(result)
            { 
                var lblMsg=document.getElementById("lblmsg");
                if(result== -1  ||  result==-100)
                {
                if(result!="-1")
                    fnDisErr("Currency:"+result, 1, "Insertion", "Inserted" ,lblMsg );
                    else
                    fnDisErr("Currency",result, "Insertion", "Inserted" ,lblMsg );
                }
                else
                {
                    lblMsg.innerHTML ="Currency Inserted Successfully";
                    fnAddctrlSetting();
                    fnPrintDisable();
                }
            }
            
            
            function fnUpdate(result)
            {
                lblMsg=document.getElementById("lblmsg");

                if(result== -1  ||  result==-100)
                    {
                        fnDisErr("Currency", result, "Updation", "Updated",lblMsg  );
                        fnusrctrl_moddelBlock();
                    }
                    else
                    {
                        if(result=="1")
                        {
                            fnDisErr("Currency", result, "Updation", "Updated",lblMsg  );
                            fnPrintDisable();
                        }
                        else
                            lblMsg.innerText=result;
                    }
            }
            
            
        
//         function fnInsert(result)
//          { 
//              lblMsg=document.getElementById("lblmsg");
//              fnDisErr("Currency", result, "Insertion", "Inserted" ,lblMsg );
//          }

//        function fnUpdate(result)
//          {
//              lblMsg=document.getElementById("lblmsg");
//              fnDisErr("Currency", result, "Updation", "Updated",lblMsg  );
//          }

//        function fnDelete(result)
//          {
//                 lblMsg=document.getElementById("lblmsg");
//                 fnDelDisErr("Currency", result, "Deletion", "Deleted",lblMsg  );
//          }

        function fnDelete(result)
            {
                var lblMsg=document.getElementById("lblMsg");
                if(!isNaN(result))
                fnDelDisErr("Currency", result, "Deletion", "Deleted",lblMsg);
                else
                fnDelErr("Currency",lblMsg);
            }



        function fnclear()
           {
                 fnElements();
                   

         if(ModeFlag==false)
                 {          
                 txt_CurrencyName.value="";
              //   txt_Symbol.value="";
                 txt_ShortName.value="";
                 txt_Fraction.value="";
                 
                
                var divaActive=document.getElementById("divActive");
                 divaActive.style.display="none"; 
                 fnusctrl_Clear();
                 txt_CurrencyName.focus();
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
