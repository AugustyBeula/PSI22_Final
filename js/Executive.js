// JScript File
  var strService="ExecutiveService";
  var masterctrl="IdeatecMaster";
  var contentholder="ContentPlaceHolder1";
  var ctrlstr=masterctrl +"_" + contentholder+"_";
  var usrctrlstr="IdeatecMaster_ContentPlaceHolder1_ctrlcommunicationdetails_";
  var ctrlusr="IdeatecMaster_ContentPlaceHolder1_ctrlcommunicationdetails_";
  
  var txt_id;
  var txt_ExecName;
  var txt_LoginName;
  var txt_Password;
  var txt_ConfirmPassword;
  var txt_Address1;
  var txt_Address2;
  var txt_City;
  var txt_PinCode;
  var txt_Phone1;
  var txt_Phone2;
  var txt_Mobile;
  var txt_Fax;
  var txt_Email;
  var cbo_Dept;
  var cbo_Branch;
  var txt_jn;
  var txt_Discnt;
  var chk_Active;
//  var hid_pwd;
  var hpwd;
  var hid_CurrentDt;
  var strPwd;
  var exec_mode;
  var hid_Branchid;
        function fnservice()
           {
                return strService;
           }

         function fnElements()
       
         {          
         
                              
                    hpwd=document.getElementById(ctrlstr+"hpws");
                    txt_id=document.getElementById(ctrlstr+"hid_id");
                    txt_ExecName=document.getElementById(ctrlstr+"txtName");
//                    txt_Address1 =document.getElementById( usrctrlstr + "txtAddress1");
//                    txt_Address2 =document.getElementById( usrctrlstr + "txtAddress2");
//                    txt_City=document.getElementById( usrctrlstr + "txtCity");
//                    txt_PinCode=document.getElementById(usrctrlstr + "txtPincode");
//                    txt_Phone1=document.getElementById(usrctrlstr + "txtPhone1");
//                    txt_Phone2=document.getElementById(usrctrlstr + "txtPhone2");
//                    txt_Mobile=document.getElementById(usrctrlstr + "txtMobile");
//                    txt_Fax=document.getElementById(usrctrlstr + "txtFax");
//                    txt_Email=document.getElementById(usrctrlstr + "txtEmail");

                    txt_Address1 =document.getElementById(ctrlusr+"txtAddress1");
                    txt_Address2 =document.getElementById( ctrlusr+"txtAddress2");
                    txt_City=document.getElementById( ctrlusr+"txtCity");
                    txt_PinCode=document.getElementById(ctrlusr+"txtPincode");
                    txt_Phone1=document.getElementById(ctrlusr+"txtPhone1");
                    txt_Phone2=document.getElementById(ctrlusr+"txtPhone2");
                    txt_Mobile=document.getElementById(ctrlusr+"txtMobile");
                    txt_Fax=document.getElementById(ctrlusr+"txtFax");
                    txt_Email=document.getElementById(ctrlusr+"txtEmail");
                    
                    cbo_Dept=document.getElementById(ctrlstr+"cboDept");
                    cbo_Branch=document.getElementById(ctrlstr+"cboBranch");
                    txt_jn=document.getElementById(ctrlstr+"txtjn");
                    txt_Discnt=document.getElementById(ctrlstr+"txtDiscnt");
                    txt_LoginName=document.getElementById(ctrlstr+"txtLoginName");
                    txt_Password=document.getElementById(ctrlstr+"txtPassword");
                    hid_Branchid=document.getElementById(ctrlstr+"hid_Branchid");
                     
                    txt_ConfirmPassword=document.getElementById(ctrlstr+"txtConfirmPassword");
                    chk_Active=document.getElementById(ctrlstr+"chkActive");
                    hid_CurrentDt=document.getElementById(ctrlstr+"hidCurrentDt");
                    exec_mode=document.getElementById("IdeatecMaster" + "_" + "ContentPlaceHolder1"  + "_" + "AMDVC_" +"ctrlmode");                         

            
                    
          }
          
          
          
        function fnvalidate()
       
         {
            
                   var strerrmsg="";
                        if(fnRestrictSplChars()==false)
                  return false;
                    fnElements();
                   
                    
                  if(trimAll(txt_ExecName.value)=="") 
                        strerrmsg+="Executive Name\n";

                  if(trimAll(txt_jn.value)=="") 
                        strerrmsg+="Date of Join\n";
                        
                  if(!isEmpty(trimAll(txt_Email.value)))
                  if(isEmail(txt_Email.value)==false)  
                      strerrmsg+="Email\n";
                             
                        
 
//                  if(cbo_Branch.value=="-1")
//                        strerrmsg+="Branch \n";
                        
//          var exec_mode=document.getElementById("IdeatecMaster" + "_" + "ContentPlaceHolder1"  + "_" + "AMDVC_" +"ctrlmode");                        
                if(exec_mode.value=="0")   
                 {
         
                   
				   if(trimAll(txt_LoginName.value)!="") 						
				   if(trimAll(txt_Password.value)=="") 
                        strerrmsg+="Password \n";
						
				   if(trimAll(txt_LoginName.value)!="") 						
                   if(trimAll(txt_ConfirmPassword.value)=="") 
                        strerrmsg+="Confirm Password \n";
						
				if(trimAll(txt_LoginName.value)!="") 	
				if(fnStringCompare(txt_Password.value,txt_ConfirmPassword.value)=="0")
                        strerrmsg+="Password Mismatch\n";
         
                   }
                           
                           
                    if(trimAll(txt_jn.value)!="") 
                     if(fnCompareDt(txt_jn.value,hid_CurrentDt.value)==1)
                      strerrmsg+="Join Date should be Less than or Equal to Current Date\n";
                      
                      
                      
                    if(trimAll(txt_Discnt.value)!="") 
                     if(fnCompareDt(txt_Discnt.value,hid_CurrentDt.value)==1)
                      strerrmsg+="Discontinued Date should be Less than or Equal to Current Date\n";
                      
                      
                 
                    if(trimAll(txt_jn.value)!="" && trimAll(txt_Discnt.value)!="" ) 
                     if(fnCompareDt(txt_Discnt.value,txt_jn.value)==2)
                      strerrmsg+="Discontinue Date should be Greater than or Equal to Join Date\n";
                    if(cbo_Branch.value=="-1")
                      strerrmsg+="Branch\n";
//                  if(fnCompareDt(txt_jn.value,txt_Discnt.value)==0 ||fnCompareDt(txt_jn.value,txt_Discnt.value)==1)
//                           strerrmsg+="Discontinue date is less than Joining Date\n";
//                  if(trimAll(txt_Discnt.value)!="" && trimAll(txt_jn.value)!="" ) 
//                     if(fnCompareDt(txt_Discnt.value,txt_jn.value)==2)
//                      strerrmsg+="Discontinue date is less than Joining Date\n";
         
                   if(strerrmsg!="")
                        {
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            return false;
                        }
                    else
                        return true;
     
          }
        

                    function fnpasswordvalidation()
                        {
//                            fnElements();
//                            if(txt_Password.value!=txt_ConfirmPassword.value)
//                                {
//                                    alert("Password mismatch");
//                                    return false;
//                                }
//                            return true;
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
                               strparam = fnconcat("Name" , OleDbTypeVarChar  ,  trimAll(txt_ExecName.value),1);
                               strparam += fnconcat("Address1" , OleDbTypeVarChar  , txt_Address1.value,1);
                               strparam += fnconcat("Address2" , OleDbTypeVarChar  ,txt_Address2.value,1);
                               strparam += fnconcat("City" , OleDbTypeVarChar  , txt_City.value,1);
                               strparam += fnconcat("Pincode" , OleDbTypeVarChar  , txt_PinCode.value,1);
                               strparam += fnconcat("Phone1" , OleDbTypeVarChar  , txt_Phone1.value,1);
                               strparam += fnconcat("Phone2" , OleDbTypeVarChar  , txt_Phone2.value,1);
                               strparam += fnconcat("Fax" , OleDbTypeVarChar  , txt_Fax.value,1);
                               strparam += fnconcat("Mobile" , OleDbTypeVarChar  , txt_Mobile.value,1);
                               strparam += fnconcat("Email" , OleDbTypeVarChar  , txt_Email.value,1);
                               if(cbo_Dept.value=="-1")
                               strparam += fnconcat("DepartmentID" , OleDbTypeInteger  ,  "",1);
                               else
                               strparam += fnconcat("DepartmentID" , OleDbTypeInteger  ,  cbo_Dept.value,1);
                               strparam += fnconcat("BranchID" , OleDbTypeInteger  ,    cbo_Branch.value,1);
                               strparam += fnconcat("DOJ" ,OleDbTypeDBDate  , txt_jn.value,1);
                               strparam += fnconcat("DOD" ,OleDbTypeDBDate  , txt_Discnt.value,1);
                               strparam += fnconcat("LoginName" , OleDbTypeVarChar  ,  txt_LoginName.value,1);
                               strparam += fnconcat("LoginPassword" , OleDbTypeVarChar  , "pwd",1);
                               strparam += fnconcat("IsActive" ,  OleDbTypeBoolean ,stractive ,1);
                               strparam +=fnconcat("createdby", OleDbTypeInteger , "EID", 0);
                               return strparam+ "^" + txt_Password.value
                               break;  
                         
                              
                        case "update":
                        
                               ModeFlag=true;
                               strparam = fnconcat("Name" , OleDbTypeVarChar  ,  trimAll(txt_ExecName.value),1);
                               strparam += fnconcat("Address1" , OleDbTypeVarChar  , txt_Address1.value,1);
                               strparam += fnconcat("Address2" , OleDbTypeVarChar  ,txt_Address2.value,1);
                               strparam += fnconcat("City" , OleDbTypeVarChar  , txt_City.value,1);
                               strparam += fnconcat("Pincode" , OleDbTypeVarChar  , txt_PinCode.value,1);
                               strparam += fnconcat("Phone1" , OleDbTypeVarChar  , txt_Phone1.value,1);
                               strparam += fnconcat("Phone2" , OleDbTypeVarChar  , txt_Phone2.value,1);
                               strparam += fnconcat("Fax" , OleDbTypeVarChar  , txt_Fax.value,1);
                               strparam += fnconcat("Mobile" , OleDbTypeVarChar  , txt_Mobile.value,1);
                               strparam += fnconcat("Email" , OleDbTypeVarChar  , txt_Email.value,1);
                                if(cbo_Dept.value=="-1")
                               strparam += fnconcat("DepartmentID" , OleDbTypeInteger  ,  "",1);
                               else
                               strparam += fnconcat("DepartmentID" , OleDbTypeInteger  ,  cbo_Dept.value,1);
                               //strparam += fnconcat("DepartmentID" , OleDbTypeInteger  ,  cbo_Dept.value,1);
                               strparam += fnconcat("BranchID" , OleDbTypeInteger  ,    cbo_Branch.value,1);
                               strparam += fnconcat("DOJ" ,OleDbTypeDBDate  , txt_jn.value,1);
                               strparam += fnconcat("DOD" ,OleDbTypeDBDate  , txt_Discnt.value,1);
                               strparam += fnconcat("LoginName" , OleDbTypeVarChar  ,  txt_LoginName.value,1);
                               strparam += fnconcat("LoginPassword" , OleDbTypeVarChar  ,"pwd",1);
                               strparam += fnconcat("IsActive" ,  OleDbTypeBoolean , chk_Active.checked ,1);
                               strparam += fnconcat("ExecutiveID" ,  OleDbTypeInteger , txt_id.value,1);
                               strparam +=fnconcat("updateddt",OleDbTypeDBDate, "dbdt", 1)
                                strparam +=fnconcat("updatedby", OleDbTypeInteger,"EID", 0)
                              
         
                               return strparam+ "^" + txt_Password.value;
                               break;
                            
                          case "delete":
                                ModeFlag=true;
                               strparam = fnconcat("ExecutiveID" ,  OleDbTypeInteger , txt_id.value,1);
                               strparam += fnconcat("IsActive" ,  OleDbTypeBoolean ,strinactive ,0);
                               return strparam;
                               break;
                               
                          case "Search":
                                  return "../Search/Search2005.aspx?tgnm=sr_Executive";
                               break;
                          case "view":
                               strparam = txt_Password.value;
                               return strparam;
                               break;
                               
                          case "Report":
                             window.open("../Reports/RP_Executive.aspx");
                              break;     
                      }
        
            }
            
            
            function fnInsert(result)
         { 
                
              var lblMsg=document.getElementById("lblmsg");
              if(result== -1  ||  result==-100 ||  result==-200 ||  result==-300)
              {
                  if(result!="-1")
                  fnDisErr("Executive:",result, "Insertion", "Inserted" ,lblMsg );
                  if(result!="-100")
                  fnDisErr("Executive (or) Login Name ",result, "Insertion", "Inserted" ,lblMsg );
//                  if(result!="-200")
//                  fnDisErr("Executive ",result, "Insertion", "Inserted" ,lblMsg );
//                  if(result!="-300")
//                  fnDisErr("Login Name ",result, "Insertion", "Inserted" ,lblMsg );
              }
              else
              {
                  if(result.indexOf(":")!="-1")
                  {
                          var hid_popup=document.getElementById(ctrlstr+"hidpopup");
                          if(hid_popup.value=="1")
                          {
                            window.opener.fnExecutiveAssign(result);self.close();
                          }
                          else
                          {
                          var chkresult="1";
                          fnDisErr("Executive", chkresult, "Insertion", "Inserted" ,lblMsg );
                          fnclear();
                          fnAddctrlSetting();
                          fnPrintDisable();
                          }
                  }
                 else
                          lblMsg.innerText=result;
              }     
          }
            
            
            
//            
//         function fnInsert(result)
//         { 

//              var lblMsg=document.getElementById("lblMsg");
//              if(result== -1  ||  result==-100)
//              {
//                  if(result!="-1")
//                  fnDisErr("Executive:",result, "Insertion", "Inserted" ,lblMsg );
//                  else
//                  fnDisErr("Executive",result, "Insertion", "Inserted" ,lblMsg );
//              }
//              else
//              {
//                  if(result.indexOf(":")!="-1")
//                  {
//                          var hid_popup=document.getElementById(ctrlstr+"hidpopup");
//                          if(hid_popup.value=="0")
//                          {
//                            window.opener.fnExecutiveAssign(result);self.close();
//                          }
//                          else
//                          {
//                          var chkresult="1";
//                          fnDisErr("Executive", chkresult, "Insertion", "Inserted" ,lblMsg );
//                          fnPrintDisable();
//                          fnclear();
//                          fnAddctrlSetting();
//                          }
//                  }
//                 else
//                          lblMsg.innerText=result;
//              }     
//          }   
//          
          
          function fnUpdate(result)
            {   
                lblMsg=document.getElementById("lblmsg");

                    if(result== -1  ||  result==-100 ||  result==-200 ||  result==-300)
                    {
                      if(result!="-1")
                      fnDisErr("Executive:",result, "Updation", "Updated" ,lblMsg );
                      if(result!="-100")
                      fnDisErr("Executive (or) Login Name ",result, "Updation", "Updated" ,lblMsg );
//                      if(result!="-200")
//                      fnDisErr("Executive ",result, "Updation", "Updated" ,lblMsg );
//                      if(result!="-300")
//                      fnDisErr("Login Name ",result, "Updation", "Updated" ,lblMsg );
                    }
                    else
                    {
                        if(result=="1")
                        {
//                            fnDisErr("Executive", result, "Updation", "Updated",lblMsg  );
//                            fnPrintDisable();
                           var hid_popup=document.getElementById(ctrlstr+"hidpopup");
                          if(hid_popup.value=="1")
                          {
                            result = txt_id.value + ":" + trimAll(txt_ExecName.value); 
                            window.opener.fnExecutiveAssign(result);
                            self.close();
                          }
                          else
                          {
                            fnDisErr("Executive", result, "Updation", "Updated",lblMsg  );
                            fnPrintDisable();
                          }   
                        }
                        else
                            lblMsg.innerText=result;
                    }
            }         
 
//        function fnUpdate(result)
//          {
//              lblMsg=document.getElementById("lblmsg");
//              fnDisErr("Executive", result, "Updation", "Updated",lblMsg  );
//        
//          }

 
        function fnDelete(result)
            {
                var lblMsg=document.getElementById("lblMsg");
                if(!isNaN(result))
                fnDelDisErr("Executive", result, "Deletion", "Deleted",lblMsg);
                else
                fnDelErr("Executive",lblMsg);
            }

        function fnclear()
           {
                 fnElements();
                  if(ModeFlag==false)
                 {
                 var hid_popup=document.getElementById(ctrlstr+"hidpopup");
                 txt_ExecName.value="";
                 txt_Address1.value="";
                 txt_Address2.value="";
                 txt_City.value="";
                 txt_PinCode.value="";
                 txt_Phone1.value="";
                 txt_Phone2.value="";
                 txt_Mobile.value="";
                 txt_Fax.value="";
                 txt_Email.value="";
                 cbo_Dept.value="-1";
//                 if(hid_popup.value!="0")
                 cbo_Branch.value= hid_Branchid.value;
                 txt_jn.value="";
                 txt_Discnt.value="";
                 txt_LoginName.value="";
                 txt_Password.value="";
                 if(chk_Active!=null)
                    chk_Active.disabled=false;
                 txt_ExecName.focus();
                 txt_ConfirmPassword.value="";
                 fnusctrl_Clear();
                 document.getElementById("IdeatecMaster" + "_" + "ContentPlaceHolder1"  + "_" + "AMDVC_" +"ctrlmode").value="0";
                 var divaActive=document.getElementById("divActive");
                 divaActive.style.display="none";
                 var divalogin=document.getElementById(ctrlstr+"divlogin");
                 divalogin.style.display="table-cell";
                 txt_ExecName.focus();
         
                  }
                  if(ModeFlag==true)
                  {
                        var divamod=document.getElementById("divmod");
                        if(divamod!=null)
                        divamod.style.display="none";
                   }
                  
               }
             
              function fnView(result)
                {
                fnElements();
                hpwd.value=result;
                strPwd=result;
                }
                function fnEncrypt()
                {
                 postBackHiddenField('IdeatecMaster$ContentPlaceHolder1$HiddenSecondLevel');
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
                
               
        function fnFormatGrid()
            {

             
               var hidActiveCtrlColorReQ =document.getElementById(masterctrl + "_" + contentholder + "_" + "GridColor_hid_ActiveCtrlColorReQ");
               if(hidActiveCtrlColorReQ.value=="1")
                    fn_SetCtrlColors();
                fnload(1);
            }             








