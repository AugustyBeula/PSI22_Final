// JScript File

  var strService="BranchService";
  var masterctrl="IdeatecMaster";
  var contentholder="ContentPlaceHolder1";
  var ctrlstr=masterctrl +"_" + contentholder+"_";
  var usrctrlstr="ctrlcommunicationdetails_";
  
  var txt_id;
  var txt_BranchName;
  var txt_Address1;
  var txt_Address2;
  var txt_City;
  var txt_PinCode;
  var txt_Phone1;
  var txt_Phone2;
  var txt_Mobile;
  var txt_Fax;
  var txt_Email;
  var txt_TinNO;
  var txt_CST;
  var txt_ContactPerson;
  var cbo_TaxArea;
  var cbo_BankLedger;
  var txt_Code;
  var chk_Active;
  var txt_ShortName;
  var cboStates;
  var txt_PANNo;
  var txt_ARNNo;
  var txt_GSTNo;
  var txt_ProvisionalID;
  var hidindex;
  var lblStockPoint;
   
        function fnservice()
           {
                return strService;
           }

         function fnElements()
         {          
                    txt_id=document.getElementById(ctrlstr+"hid_id");
                    txt_BranchName=document.getElementById(ctrlstr+"txtName");
//                    txt_Address1 =document.getElementById(ctrlstr+ usrctrlstr + "txtAddress1");
//                    txt_Address2 =  document.getElementById(ctrlstr+ usrctrlstr + "txtAddress2");
//                    txt_City=document.getElementById(ctrlstr+ usrctrlstr + "txtCity");
//                    txt_PinCode=document.getElementById(ctrlstr+usrctrlstr + "txtPincode");
//                    txt_Phone1=document.getElementById(ctrlstr+usrctrlstr + "txtPhone1");
//                    txt_Phone2=document.getElementById(ctrlstr+usrctrlstr + "txtPhone2");
//                    txt_Mobile=document.getElementById(ctrlstr+usrctrlstr + "txtMobile");
//                    txt_Fax=document.getElementById(ctrlstr+usrctrlstr + "txtFax");
//                    txt_Email=document.getElementById(ctrlstr+usrctrlstr + "txtEmail");

                    txt_Address1 =document.getElementById("IdeatecMaster_ContentPlaceHolder1_ctrlcommunicationdetails_txtAddress1");
                    txt_Address2 =  document.getElementById("IdeatecMaster_ContentPlaceHolder1_ctrlcommunicationdetails_txtAddress2");
                    txt_City=document.getElementById("IdeatecMaster_ContentPlaceHolder1_ctrlcommunicationdetails_txtCity");
                    txt_PinCode=document.getElementById("IdeatecMaster_ContentPlaceHolder1_ctrlcommunicationdetails_txtPincode");
                    txt_Phone1=document.getElementById("IdeatecMaster_ContentPlaceHolder1_ctrlcommunicationdetails_txtPhone1");
                    txt_Phone2=document.getElementById("IdeatecMaster_ContentPlaceHolder1_ctrlcommunicationdetails_txtPhone2");
                    txt_Mobile=document.getElementById("IdeatecMaster_ContentPlaceHolder1_ctrlcommunicationdetails_txtMobile");
                    txt_Fax=document.getElementById("IdeatecMaster_ContentPlaceHolder1_ctrlcommunicationdetails_txtFax");
                    txt_Email=document.getElementById("IdeatecMaster_ContentPlaceHolder1_ctrlcommunicationdetails_txtEmail");
                    
                    txt_TinNO=document.getElementById(ctrlstr+"txtTinNO");
                    txt_CST=document.getElementById(ctrlstr+"txtCST");
                    txt_ContactPerson=document.getElementById(ctrlstr+"txtContactPerson");
                    cbo_TaxArea = document.getElementById(ctrlstr+"cboTaxArea");
                    cbo_BankLedger = document.getElementById(ctrlstr+"cboBankLedger");  //Sathis - 28-May-2009                    
                    txt_Code=document.getElementById(ctrlstr+"txtCode");
                    chk_Active=document.getElementById(ctrlstr+"chkActive");
                    txt_ShortName=document.getElementById(ctrlstr+"txtShortName"); //Dhanam -04-Jan-2010
                    
                    cboStates =document.getElementById(ctrlstr+"cboStates");
                    txt_PANNo=document.getElementById(ctrlstr+"txt_PANNo");
                    txt_ARNNo=document.getElementById(ctrlstr+"txt_ARNNo");
                    txt_GSTNo =document.getElementById(ctrlstr+"txt_GSTNo");
                    txt_ProvisionalID = document.getElementById(ctrlstr + "txt_ProvisionalID");
                    cbo_StockPoint = document.getElementById(ctrlstr + "cbostockpoint");
                    hidindex = document.getElementById(ctrlstr + "HidSTkClear");
                    lblStockPoint = document.getElementById(ctrlstr + "lblStockPoint");
          }
          
        function fnvalidate()
           { 
                  var strerrmsg="";
                  if(fnRestrictSplChars()==false)
                  return false;
                  
                 fnElements();
                   lblMsg=document.getElementById("lblmsg");
                   lblMsg.innerText ="";  
                  if(trimAll(txt_BranchName.value)=="") 
                        strerrmsg+="Branch Name\n";
                        
                  if(trimAll(txt_Phone1.value)=="")
                        strerrmsg+="Phone 1\n";
                        
//                           if(trimAll(txt_Mobile .value) != "")
//            {
//                if((trimAll(txt_Mobile.value).length > 10)||(trimAll(txt_Mobile.value).length < 10))
//                {                    
//                    strerrmsg+="Mobile must be 10 Digits \n";
//                } 
//            }
                        
                  if(cbo_TaxArea.value=="-1")
                       strerrmsg+="Tax Area \n";
                                         
                  if(!isEmpty(trimAll(txt_Email.value)))
                  if(isEmail(txt_Email.value)==false)  
                      strerrmsg+="Email\n";
                      
                  if(cbo_BankLedger.value=="-1")     //Sathis - 28-May-2009
                       strerrmsg+="Bank Ledger \n";
                       
                  if(trimAll(txt_ShortName.value)=="") //Dhanam -04-Jan-2010
                        strerrmsg+="Short Name\n"     

     if(trimAll(cboStates.value)=="-1") 
            {
                strerrmsg+="State \n";
            }
            
              if(trimAll(txt_PANNo .value) != "")
            {
                if((trimAll(txt_PANNo.value).length > 10)||(trimAll(txt_PANNo.value).length < 10))
                {                    
                    strerrmsg+="PAN No must be 10 Digits \n";
                } 
            }
            
              if(trimAll(txt_ARNNo.value) != "")
            {
                if((trimAll(txt_ARNNo.value).length > 15)||(trimAll(txt_ARNNo.value).length < 15))
                {                    
                    strerrmsg+="ARN No must be 15 Digits \n";
                } 
            }
            
              if(trimAll(txt_GSTNo .value) != "")
            {
                if((trimAll(txt_GSTNo.value).length > 15)||(trimAll(txt_GSTNo.value).length < 15))
                {                    
                    strerrmsg+="GST No must be 15 Digits \n";
                } 
            }
              if(trimAll(txt_ProvisionalID .value) != "")
            {
                if((trimAll(txt_ProvisionalID.value).length > 15)||(trimAll(txt_ProvisionalID.value).length < 15))
                {                    
                    strerrmsg+="GST Provisional ID must be 15 Digits \n";
                } 
            }  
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
//                 lblMsg=document.getElementById("lblmsg");
//                 lblMsg.innerText ="";
                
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
                               strparam = fnconcat("Name" , OleDbTypeVarChar  ,  trimAll(txt_BranchName.value),1);
                               strparam += fnconcat("Address1" , OleDbTypeVarChar  , txt_Address1.value,1);
                               strparam += fnconcat("Address2" , OleDbTypeVarChar  ,txt_Address2.value,1);
                               strparam += fnconcat("City" , OleDbTypeVarChar  , txt_City.value,1);
                               strparam += fnconcat("Pincode" , OleDbTypeVarChar  , txt_PinCode.value,1);
                               strparam += fnconcat("Phone1" , OleDbTypeVarChar  , txt_Phone1.value,1);
                               strparam += fnconcat("Phone2" , OleDbTypeVarChar  , txt_Phone2.value,1);
                               strparam += fnconcat("Fax" , OleDbTypeVarChar  , txt_Fax.value,1);
                               strparam += fnconcat("Mobile" , OleDbTypeVarChar  , txt_Mobile.value,1);
                               strparam += fnconcat("Email" , OleDbTypeVarChar  , txt_Email.value,1);
                               strparam += fnconcat("TIN" , OleDbTypeVarChar  ,  txt_TinNO.value,1);
                               strparam += fnconcat("CST" , OleDbTypeVarChar  ,    txt_CST.value,1);
                               strparam += fnconcat("ContactPerson" , OleDbTypeVarChar  ,txt_ContactPerson.value,1);
                               strparam += fnconcat("IsActive" ,  OleDbTypeBoolean ,stractive ,1);
                               strparam += fnconcat("TaxAreaID" ,  OleDbTypeInteger ,cbo_TaxArea.value,1);
                               strparam += fnconcat("FA_LedgerID_Bank" ,  OleDbTypeInteger ,cbo_BankLedger.value,1); //Sathis
                               strparam +=fnconcat("createdby", OleDbTypeInteger , "EID", 1);
                                strparam += fnconcat("StateID" ,  OleDbTypeInteger ,cboStates.value ,1);
                               strparam += fnconcat("PANNo" ,  OleDbTypeVarChar ,txt_PANNo.value ,1);
                               strparam += fnconcat("ARNNo" ,  OleDbTypeVarChar ,txt_ARNNo.value ,1);
                               strparam += fnconcat("GSTNo" ,  OleDbTypeVarChar ,txt_GSTNo.value ,1);
                               strparam += fnconcat("ProvisionalID" ,  OleDbTypeVarChar ,txt_ProvisionalID.value ,1);
                               strparam += fnconcat("ShortName", OleDbTypeVarChar, txt_ShortName.value, 1);
                               strparam += fnconcat("StockPoint", OleDbTypeInteger, "", 0);//Dhanam -04-Jan-2010
                               return strparam;
                               break;  
                                                       
                        case "update":
                               ModeFlag=true;
                               strparam = fnconcat("Name" , OleDbTypeVarChar  ,  trimAll(txt_BranchName.value),1);
                               strparam += fnconcat("Address1" , OleDbTypeVarChar  , txt_Address1.value,1);
                               strparam += fnconcat("Address2" , OleDbTypeVarChar  ,txt_Address2.value,1);
                               strparam += fnconcat("City" , OleDbTypeVarChar  , txt_City.value,1);
                               strparam += fnconcat("Pincode" , OleDbTypeVarChar  , txt_PinCode.value,1);
                               strparam += fnconcat("Phone1" , OleDbTypeVarChar  , txt_Phone1.value,1);
                               strparam += fnconcat("Phone2" , OleDbTypeVarChar  , txt_Phone2.value,1);
                               strparam += fnconcat("Fax" , OleDbTypeVarChar  , txt_Fax.value,1);
                               strparam += fnconcat("Mobile" , OleDbTypeVarChar  , txt_Mobile.value,1);
                               strparam += fnconcat("Email" , OleDbTypeVarChar  , txt_Email.value,1);
                               strparam += fnconcat("TIN" , OleDbTypeVarChar  ,  txt_TinNO.value,1);
                               strparam += fnconcat("CST" , OleDbTypeVarChar  ,    txt_CST.value,1);
                               strparam += fnconcat("ContactPerson" , OleDbTypeVarChar  ,txt_ContactPerson.value,1);
                               strparam += fnconcat("IsActive" ,  OleDbTypeBoolean , chk_Active.checked ,1);
                               strparam += fnconcat("TaxAreaID" ,  OleDbTypeInteger ,cbo_TaxArea.value,1);
                               strparam += fnconcat("FA_LedgerID_Bank" ,  OleDbTypeInteger ,cbo_BankLedger.value,1);   //Sathis
                               strparam += fnconcat("BranchID" ,  OleDbTypeInteger , txt_id.value,1);
                               strparam += fnconcat("updateddt",OleDbTypeDBDate, "dbdt", 1);
                               strparam += fnconcat("updatedby", OleDbTypeInteger,"EID", 1);
                                strparam += fnconcat("StateID" ,  OleDbTypeInteger ,cboStates.value ,1);
                               strparam += fnconcat("PANNo" ,  OleDbTypeVarChar ,txt_PANNo.value ,1);
                               strparam += fnconcat("ARNNo" ,  OleDbTypeVarChar ,txt_ARNNo.value ,1);
                               strparam += fnconcat("GSTNo" ,  OleDbTypeVarChar ,txt_GSTNo.value ,1);
                               strparam += fnconcat("ProvisionalID" ,  OleDbTypeVarChar ,txt_ProvisionalID.value ,1);
                               strparam += fnconcat("ShortName", OleDbTypeVarChar, txt_ShortName.value, 1);
                               strparam += fnconcat("StockPoint", OleDbTypeInteger, cbo_StockPoint.value, 0);//Dhanam -04-Jan-2010
                              
                               return strparam;
                               break;
//                            
                        case "delete":
                              ModeFlag=true;
                               strparam = fnconcat("BranchID" ,  OleDbTypeInteger , txt_id.value,1);
                               strparam += fnconcat("IsActive" ,  OleDbTypeBoolean ,strinactive ,0);
                               return strparam;
                               break;
//                               
                          case "Search":
                               return "../Search/Search2005.aspx?tgnm=sr_Branch";
                               break;
                          case "Report":
                             window.open("../Reports/RP_Branch.aspx");
                              break;
                      }
        
            }
//            
            
          
    function fnInsert(result)
    { 
        var lblMsg=document.getElementById("lblmsg");
        var divaadd=document.getElementById("divadd");
        var lblAlertMsg=document.getElementById("lblAlertMsg");
        if(lblAlertMsg!=null)
            lblAlertMsg.innerHTML="";

        if(result== -1  ||  result==-100)
        {
            divadd.style.display ="table-cell";
            if(result!="-1")
                fnDisErr("Branch:",result,"Duplication","Duplication",lblMsg);
            else
                fnDisErr("Branch",result, "Insertion", "Inserted" ,lblMsg );
        }
        else
        {
            if(parseInt(result)>=1)
            {
                lblMsg.innerHTML ="Branch Inserted Successfully";
                fnAddctrlSetting();
                fnPrintDisable();
            }
            else
            {
                lblMsg.innerHTML =result;
                divadd.style.display ="table-cell";
            }
        }
    }
            
            
    function fnUpdate(result)
    {
        lblMsg=document.getElementById("lblmsg");
        var divamod=document.getElementById("divmod");
        var lblAlertMsg=document.getElementById("lblAlertMsg");
        if(lblAlertMsg!=null)
            lblAlertMsg.innerHTML="";


        if(result== -1  ||  result==-100)
        {
            divamod.style.display="table-cell";
            fnDisErr("Branch", result, "Updation", "Updated",lblMsg  );
            fnusrctrl_moddelBlock();
        }
        else
        {
            if(result=="1")
            {
                fnDisErr("Branch", result, "Updation", "Updated",lblMsg  );
                fnPrintDisable();
            }
            else
            {
         
             lblMsg.innerText=result;
                divamod.style.display="table-cell";
            }
        }
    }

            
            
        


    function fnDelete(result)
    {
        lblMsg=document.getElementById("lblmsg");
        var lblAlertMsg=document.getElementById("lblAlertMsg");
        if(lblAlertMsg!=null)
            lblAlertMsg.innerHTML="";

        if(!isNaN(result))
            fnDelDisErr("Branch", result, "Deletion", "Deleted",lblMsg);
        else
            fnDelErr("Branch",lblMsg);
    }
            
            
        function fnclear()
        {
            
                 fnElements();      

                if(ModeFlag==false)
                 {
                 txt_BranchName.value="";                
                 txt_Address1.value="";
                 txt_Address2.value="";
                 txt_City.value="";             
                 txt_PinCode.value="";
                 txt_Phone1.value="";
                 txt_Phone2.value="";               
                 txt_Mobile.value="";
                 txt_Fax.value="";
                 txt_Email.value="";
                 txt_TinNO.value="";
                 txt_CST.value="";
                 txt_ContactPerson.value="";
                 cbo_TaxArea.value = -1;
                 cbo_BankLedger.value = -1;                 
                 txt_Code.value="";
                 txt_ShortName.value=""; //Dhanam -04-Jan-2010
              //   postBackHiddenField(ctrlstr + "hidSessclr");
                cboStates.value=-1;
                 txt_PANNo.value="";
                 txt_ARNNo.value="";
                 txt_GSTNo.value="";
                 txt_ProvisionalID.value = "";

                // hidindex.value = 1;
                    //if (hidindex.value = 0) {
               hidindex.value = document.getElementById(ctrlstr + "HidSTkClear").value;
               if (hidindex.value != "") {
                   
                   hidindex.value = document.getElementById(ctrlstr + "HidSTkClear").value;
                   cbo_StockPoint.selectedIndex = hidindex.value;
               }
               else {
                   cbo_StockPoint.value = -1;
               }

               lblStockPoint.style.display = "none";
               cbo_StockPoint.style.display = "none";

                 //}
                 //   else{
                 //    cbo_StockPoint.value = hidindex.value;
//}                 
                 fnusctrl_Clear();
                 txt_BranchName.focus();
        //         
                 				        
//                  var divaadd=document.getElementById("divadd");
//                  //divaadd.style.visibility="visible";
//                  divaadd.style.display="table-cell";
//                  
//                  var divamod=document.getElementById("divmoddel");
//                  //divamod.style.visibility="hidden";
//                  divamod.style.display="none";
//                  
                  var divaActive=document.getElementById("divActive");
                  divaActive.style.display = "none";
              //    postBackHiddenField(ctrlstr + "HidSTkClear");
                }
                
                if(ModeFlag==true)
                 {
                 var divamod=document.getElementById("divmod");
                        if(divamod!=null)
                            divamod.style.display = "none";
                        //hidindex.value = document.getElementById(ctrlstr + "cbostockpoint").value;
                        //if (hidindex.value != "") {

                        //    hidindex.value = document.getElementById(ctrlstr + "cbostockpoint").value;
                        //    cbo_StockPoint.selectedIndex = hidindex.value;
                        //}
                        //else {
                        //    cbo_StockPoint.value = -1;
                        //}
                 }                
           //     
             }



      function fnFormatGrid()
            {

            fnPrintDisable();
               var hidActiveCtrlColorReQ =document.getElementById(masterctrl + "_" + contentholder + "_" + "GridColor_hid_ActiveCtrlColorReQ");
               if(hidActiveCtrlColorReQ.value=="1")
                    fn_SetCtrlColors();
                fnload(1);
            }

