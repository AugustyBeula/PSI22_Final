// JScript File
var strService="MtaxService";
var masterctrl="IdeatecMaster";
var contentholder="ContentPlaceHolder1";
var ctrlstr=masterctrl +"$" + contentholder+"$";
var usrctrlstr  =masterctrl +"_" + contentholder+"_" +"AMDVC_";
var txt_Name;
var txt_Tax;
var chk_VAT;
var chk_Active;
var txthi_txtid;

function fnservice()
           {
                return strService;
           }

         function fnElements()
         {
                    txt_Name=document.getElementById(ctrlstr+"txtName");
                    txt_Tax=document.getElementById(ctrlstr+"txtTax");
                    chk_VAT=document.getElementById(ctrlstr+"chkVAT");
                    chk_Active=document.getElementById(ctrlstr+"chkActive");
                    txthi_txtid=document.getElementById(ctrlstr+"txthi_id");
          }
          
          
          
         function fnvalidate()
            {
                    var strerrmsg="";
                    fnElements();
                    
                                    
                    if(trimAll(txt_Name.value)=="") 
                        strerrmsg+="Tax Name\n";
                                    
                    if(trimAll(txt_Tax.value)=="") 
                        strerrmsg+="Tax \n";
                                                           
//                    if(trimAll(txt_Tax.value)!="") 
//                    if(checknumber(txt_Tax.value))
//                        strerrmsg+="Integer data \n";
                    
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
                               
                               strparam=fnconcat("Name" , OleDbTypeVarChar  , txt_Name.value,1);
                               strparam += fnconcat("Tax" , OleDbTypeNumeric , txt_Tax.value, 1);
                               strparam += fnconcat("IsVAT" , OleDbTypeBoolean  , chk_VAT.checked,1);
                               strparam += fnconcat("IsActive" , OleDbTypeBoolean  , stractive,1);
                               strparam +=fnconcat("createdby", OleDbTypeInteger , "EID", 0);
                               return strparam;
                               break;
                              
                        case "update":
                        
                               strparam = fnconcat("TaxId" , OleDbTypeInteger  ,txthi_txtid.value,1);
                               strparam +=fnconcat("Name" , OleDbTypeVarChar  , txt_Name.value,1);
                               strparam += fnconcat("tax" , OleDbTypeNumeric , txt_Tax.value, 1);
                               strparam += fnconcat("IsVAT" , OleDbTypeBoolean  , chk_VAT.checked,1);
                               strparam += fnconcat("IsActive" , OleDbTypeBoolean  , chk_Active.checked,1);
                               strparam +=fnconcat("updateddt",OleDbTypeDBDate, "dbdt", 1);
                               strparam +=fnconcat("updatedby", OleDbTypeInteger,"EID", 0);
                               return strparam;
                               break;
                            
                        case "delete":
                               strparam = fnconcat("TaxId" , OleDbTypeInteger  ,txthi_txtid.value,0);
                               return strparam;
                               break;
                               
                          case "Search":
                                  return "../Search.aspx?tgnm=sr_Tax";
                               break;
                      }
        
            }
            
            
        function fnInsert(result)
          { 
              var lblMsg=document.getElementById("lblmsg");
              fnDisErr("Tax", result, "Insertion", "Inserted" ,lblMsg );
          }

        function fnUpdate(result)
          {
              var lblMsg=document.getElementById("lblmsg");
              fnDisErr("Tax", result, "Updation", "Updated",lblMsg  );
          }

        function fnDelete(result)
          {
              var lblMsg=document.getElementById("lblmsg");
              fnDelDisErr("Tax", result, "Deletion", "Deleted",lblMsg  );
          }
        
    
        function fnclear()
           {
           
                 fnElements();

                 txt_Name.value="";
                 txt_Tax.value="";
//                 chk_VAT.checked=false;
//                 chk_Active.style.display='none';
//               

//                    var lblctrlmsg=document.getElementById(usrctrlstr+ "lblctrlerrmsg");
//                    lblctrlmsg.innerText="";      				        
                    
//                   var lblctrlmsg1=document.getElementById("IdeatecMaster_ContentPlaceHolder1_AMDVC_Span1");
//                    lblctrlmsg1.innerText="";      				        

                  var divaadd=document.getElementById("divadd");
                  divaadd.style.display="table-cell";
                  
                  var divamod=document.getElementById("divmoddel");
                   divamod.style.display="none";
                 
             }


