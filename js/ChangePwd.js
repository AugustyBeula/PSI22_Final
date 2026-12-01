var strService="ChangePwdService";
 var masterctrl="IdeatecMaster";
  var contentholder="ContentPlaceHolder1";
    var ctrlstr=masterctrl+"_" + contentholder+"_";

var txt_AvailableUsers;
var txt_AvailableUsersID;
var txt_Password;
var txt_ConfirmPassword;
var hidpwd;
var txtUserName;
var hid_IsSupervisor;

        function fnservice()
            {
                return strService;
            }

        function fnElements()
            {
                txt_AvailableUsers=document.getElementById(ctrlstr+"txtAvailableUsers_txtsearch");
                txt_AvailableUsersID=document.getElementById(ctrlstr+"txtAvailableUsers_id");
                txt_Password=document.getElementById(ctrlstr+"txtPassword");
                txt_ConfirmPassword=document.getElementById(ctrlstr+"txtConfirmPassword");
                hidpwd=document.getElementById(ctrlstr+"hid_pwd");
                txtUserName=document.getElementById(ctrlstr+"txtUserName");
                hid_IsSupervisor=document.getElementById(ctrlstr+"hid_IsSupervisor");
            }

        function fnUserselected()
        {
            fnElements();
            txt_ConfirmPassword.value="";
            txt_Password.value="";
        }

        function fnvalidate()
            {
                var strerrmsg="";
                    fnElements();
                    
                    if(trimAll(txt_AvailableUsersID.value)=="") 
                        strerrmsg+="Available Users \n";
                    
                    if(trimAll(txt_AvailableUsersID.value)!="")     
                    if(trimAll(txt_Password.value)=="") 
                        strerrmsg+="Password \n";
                        
                    if(trimAll(txt_Password.value)!="")     
                    if(trimAll(txt_ConfirmPassword.value)=="") 
                        strerrmsg+="Confirm Password \n";
                        
                    if(trimAll(txt_Password.value)!="")
                    if(trimAll(txt_ConfirmPassword.value)!="")
                    if((trimAll(txt_ConfirmPassword.value))!=(trimAll(txt_Password.value)))  
                        strerrmsg+="Passwords does not match \n";
                       
                    if(strerrmsg!="")
                        {
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            txt_Password.value=""
                            txt_ConfirmPassword.value=""
                            txt_Password.focus();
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
                               
                                strparam=fnconcat("ExecutiveID" , OleDbTypeInteger  , txt_AvailableUsersID.value,1);
                                strparam += fnconcat("Password" , OleDbTypeVarChar ,"pwd", 0);
                                return strparam+ "^" +txt_Password.value;
                                break;
                              
                            case "update":
                        
                               
                                return strparam;
                                break;
                            
                            case "delete":
                              
                               
                    
                            
                                return strparam;
                                break;
                                
                           case "clear":
                              strparam = "clear";
                              return strparam;
                                break;    
                                
                            case "Search":
                            return strparam;
                                break;
                        }
        
            }
            
            
        function fnInsert(result)
          { 
              var lblMsg=document.getElementById("lblmsg");
              fnDisErr("Password Changed", result, "", "" ,lblMsg );
          }

        function fnUpdate(result)
          {
              var lblMsg=document.getElementById("lblmsg");
              fnDisErr("Password Changed", result, "Saved", "Saved",lblMsg  );
          }

        function fnDelete(result)
          {
              var lblMsg=document.getElementById("lblmsg");
              fnDelDisErr("ChangePassword", result, "Deletion", "Deleted",lblMsg  );
          }
        
        function fnclear()
           {
                 fnElements();
              if(hid_IsSupervisor.value!="1")
              {
              txt_AvailableUsersID.value="";
              txt_AvailableUsers.value="";
              txtUserName.value="";
              txt_AvailableUsers.focus();
              }
              else
              {
              txt_Password.focus();
              }
              txt_Password.value="";
              txt_ConfirmPassword.value="";
              fnusctrl_Clear();
              
              
                 				        
//                  var divaadd=document.getElementById("divadd");
//                  divaadd.style.display="table-cell";
//                  
//                  var divamod=document.getElementById("divmoddel");
//                  divamod.style.display="none";
                                                
            }
            
            function fnFormatGrid()
            {
                var hidActiveCtrlColorReQ =document.getElementById(masterctrl + "_" + contentholder + "_" + "GridColor_hid_ActiveCtrlColorReQ");
                if(hidActiveCtrlColorReQ.value=="1")
                    fn_SetCtrlColors();
//                    fnSearchList_HideLstBox();
//                    StartTheTimer();
//                    ItemSelectedMouse(this);
                    fnload(1);
            }
            
            function fnUserselected()
            {
                fnElements();
                var strLoginName =txt_AvailableUsers.value
                var splitLoginUserName = strLoginName.split(',')
                txtUserName.value=splitLoginUserName[1];
                txt_AvailableUsers.value=splitLoginUserName[0];
            }