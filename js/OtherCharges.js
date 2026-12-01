// JScript File

var strService="OtherChargeService";
 var masterctrl="IdeatecMaster";
 var contentholder="ContentPlaceHolder1";
 var ctrlstr=masterctrl +"_" + contentholder+"_";
 var txt_id;
 var txt_Name;
 var txt_Ledger;
 var chk_Active;
 var hid_id; 
 var hid_LedgerID;
 var usrctrlLedger;
 var txtSACCode;
 var chkTaxable;
  
         function fnservice()
           {
                return strService;
           }

         function fnElements()
         {
             
                    hid_LedgerID=document.getElementById(ctrlstr+"hid_LedgerID");
                    txt_Name=document.getElementById(ctrlstr+"txtName");
                    hid_id=document.getElementById(ctrlstr+"hidid");
                    chk_Active=document.getElementById(ctrlstr+"chkActive");
                    usrctrlLedger=document.getElementById(ctrlstr+"usrctrlLedger_id");
                    txtSACCode =document.getElementById(ctrlstr+"txtSACCode");
                    chkTaxable=document.getElementById(ctrlstr+"chkTaxable");
          }
          
 
         function fnvalidate()
            {
            
                    var strerrmsg="";
                         if(fnRestrictSplChars()==false)
                  return false;
                    fnElements();
                   //var lblMsg=document.getElementById("lblMsg");
                   //lblMsg.innerText ="";           
                   
                    if(trimAll(txt_Name.value)=="") 
                        strerrmsg+="OtherCharges Name\n";
                    
                    if(trimAll(usrctrlLedger.value)=="") 
                        strerrmsg+="Ledger\n";
                        
                         if (chkTaxable.checked == true)
                    {
                       if (txtSACCode.value == "")
                          {
                            strerrmsg+="SAC Code\n";
                          }
                    } 
                     
                     if (txtSACCode.value != "")
                         if (trimAll(txtSACCode.value).length < 6)
                         {
                             strerrmsg += "SAC Code must have 6 or above digits\n";
                         }
                     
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
          
                  //var lblMsg=document.getElementById("lblMsg");
                  //lblMsg.innerText ="";         
                
                  var stractive=true;
                 var strinactive=false;
                 
                 fnElements();
                                                  
                 var strparam=""
                 
                  switch(methodType)
                      {
                            
                         case "insert":
                               ModeFlag=true; 
                               strparam=fnconcat("OCname" , OleDbTypeVarChar  , trimAll(txt_Name.value),1);
                               strparam+=fnconcat("LedgerID" , OleDbTypeVarChar  , hid_LedgerID.value,1);
                               strparam += fnconcat("IsActive" , OleDbTypeBoolean  ,stractive,1);
                               strparam +=fnconcat("createdby", OleDbTypeInteger , "EID", 1);
                                if(chkTaxable.checked==true)                               
                               strparam +=fnconcat("Taxable", OleDbTypeInteger , 1, 1);
                               else
                               strparam +=fnconcat("Taxable", OleDbTypeInteger , 0, 1);
                               strparam +=fnconcat("SACCode", OleDbTypeVarChar , txtSACCode.value, 0);
                                                                            
                               return strparam;
                               
                               break;
                              
                        case "update":
                               ModeFlag=true;
                               strparam = fnconcat("OCName" , OleDbTypeVarChar  , trimAll(txt_Name.value),1);
                               strparam += fnconcat("LedgerID" , OleDbTypeVarChar  , hid_LedgerID.value,1);                        
                               strparam += fnconcat("IsActive" , OleDbTypeBoolean  ,chk_Active.checked,1);
                               strparam += fnconcat("OtherChargeID" , OleDbTypeInteger , hid_id.value,1);
                               strparam +=fnconcat("updateddt",OleDbTypeDBDate, "dbdt", 1)
                                strparam +=fnconcat("updatedby", OleDbTypeInteger,"EID", 1)
                                if(chkTaxable.checked==true)                               
                               strparam +=fnconcat("Taxable", OleDbTypeInteger , 1, 1);
                               else
                               strparam +=fnconcat("Taxable", OleDbTypeInteger , 0, 1);
                               strparam +=fnconcat("SACCode", OleDbTypeVarChar , txtSACCode.value, 0);
                            
                               return strparam;
                              
                               break;
                            
                        case "delete":
                               ModeFlag=true; 
                               strparam = fnconcat("OtherChargeID" , OleDbTypeInteger , hid_id.value,1);
                               strparam += fnconcat("IsActive" ,  OleDbTypeBoolean  , strinactive,0);
                            
                               return strparam;
                               break;
                               
                          case "Search":
                                  return "../Search/Search2005.aspx?tgnm=sr_OtherCharges";
                               break;
                          
                          case "Report":
                             window.open("../Reports/RP_OtherCharge.aspx");
                              break;
                      }
        
            }
         
         function fnInsert(result)
            { 
                var lblMsg=document.getElementById("lblmsg");
                if(result== -1  ||  result==-100)
                {
                if(result!="-1")
                    fnDisErr("Other Charges:",result,"Insertion", "Inserted" ,lblMsg );
                    else
                    fnDisErr("Other Charges",result, "Insertion", "Inserted" ,lblMsg );
                }
                else
                {
                    lblMsg.innerHTML ="Other Charges Inserted Successfully";
                    fnAddctrlSetting();
                    fnPrintDisable();
                }
            }
            
            
            function fnUpdate(result)
            {
                lblMsg=document.getElementById("lblmsg");

                if(result== -1  ||  result==-100)
                    {
                        fnDisErr("Other Charges", result, "Updation", "Updated",lblMsg  );
                        fnusrctrl_moddelBlock();
                    }
                    else
                    {
                        if(result=="1")
                        {
                            fnDisErr("Other Charges", result, "Updation", "Updated",lblMsg  );
                            fnPrintDisable();
                        }
                        else
                            lblMsg.innerText=result;
                    }
            }
            
         
            
            
//        function fnInsert(result)
//          { 
//              var lblMsg=document.getElementById("lblMsg");
//              fnDisErr("Other Charges", result, "Insertion", "Inserted" ,lblMsg );
//          }

//        function fnUpdate(result)
//          {
//              var lblMsg=document.getElementById("lblMsg");
//              fnDisErr("Other Charges", result, "Updation", "Updated",lblMsg  );
//          }

//        function fnDelete(result)
//          {
//              var lblMsg=document.getElementById("lblMsg");
//              fnDelDisErr("Other Charges", result, "Deletion", "Deleted",lblMsg  );
//          }
     function fnDelete(result)
            {
                var lblMsg=document.getElementById("lblMsg");
                if(!isNaN(result))
                fnDelDisErr("Other Charges", result, "Deletion", "Deleted",lblMsg);
                else
                fnDelErr("Other Charges",lblMsg);
            }   
    
        function fnclear()
           {
                 fnElements();
           
                if(ModeFlag==false)
                 {
                 txt_Name.value="";
                 hid_LedgerID.value="";
                 document.getElementById(ctrlstr+"usrctrlLedger_id").value="";       
                 document.getElementById(ctrlstr+"usrctrlLedger_txtsearch").value="";
                 
                 var divaActive=document.getElementById("divActive");
                 divaActive.style.display="none"; 
                 fnusctrl_Clear();
                 txt_Name.focus();
                   txtSACCode.value="";
                 chkTaxable.cheked=false;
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


              
        function fnLedgerselected()
            {
                fnElements();
                hid_LedgerID.value=document.getElementById(ctrlstr+"usrctrlLedger_id").value;
            }


        function fnLAIEParam()
        {
            txt_Param=document.getElementById(ctrlstr+"usrctrlLedger_webfnparam");
            txt_Param.value=",'69:73'";
        }      