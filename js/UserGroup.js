// JScript File

 var strService="UserGroupExeAssService";
 var masterctrl="IdeatecMaster";
 var contentholder="ContentPlaceHolder1";
 var ctrlstr=masterctrl +"_" + contentholder+"_";
 var txt_Name;
 var hidid; 
 var usrctrlstr  =ctrlstr + "_" +"AMDVC"; 
         function fnservice()
           {
                return strService;
           }

         function fnElements()
         {
            
                    txt_Name=document.getElementById(ctrlstr+"txtName");
                    hidid=document.getElementById(ctrlstr+"hid_ID");
           
               
          }
          
 
         function fnvalidate()
            {

                    var strerrmsg="";
                    fnElements();
                    
                                    
                    if(trimAll(txt_Name.value)=="") 
                        strerrmsg+="User Group Name\n";
                    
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
         
         
           var lblMsg = document.getElementById("lblmsg");
                 lblMsg.innerText ="";
                
                  var stractive=true;
                 var strinactive=false;
                 
                 fnElements();
                                                  
                 var strparam=""
                 
                  switch(methodType)
                      {
                            
                         case "insert":
                               
                               strparam=fnconcat("UName" , OleDbTypeVarChar  , txt_Name.value,0);
                               return strparam;
                               break;
                              
                        case "update":
                        
                              strparam = fnconcat("Dname" , OleDbTypeVarChar  , txt_Name.value,1);
                              strparam += fnconcat("UserGroupID" , OleDbTypeInteger , hidid.value,0);
                              return strparam;
                              break;
                            
                        case "delete":
                        
                              strparam = fnconcat("UserGroupID" , OleDbTypeInteger , hidid.value,0);
                              return strparam;
                              break;
                               
                        case "Search":
                        
                                  return "../Search/Search2005.aspx?tgnm=sr_UserGroup";
                               break;
                      }
        
            }
            
            
        function fnInsert(result)
       {
            
            var lblMsg = document.getElementById("lblmsg");
            if (result == "1") {
                fnDisErr("User Group", result, "Insertion", "Inserted", lblMsg);
            }
            
            else{
                lblMsg.innerText = result
            }
          }

        function fnUpdate(result)
          {
            var lblMsg = document.getElementById("lblmsg");
            if (result == "1") {
                fnDisErr("User Group", result, "Updation", "Updated", lblMsg);
            }

            else {
                lblMsg.innerText = result
            }
          }

        function fnDelete(result)
          {
            var lblMsg = document.getElementById("lblmsg");
              fnDelDisErr("User Group", result, "Deletion", "Deleted", lblMsg);
          }
        
    
        function fnclear()
           {
                 fnElements();

              txt_Name.value="";
              txt_Name.focus();
              
              var divaadd=document.getElementById("divadd");
                  divaadd.style.display="table-cell";
              var divamod=document.getElementById("divmoddel");
                  divamod.style.display="none";
            }

               