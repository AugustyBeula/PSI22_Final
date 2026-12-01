// JScript File
var strService="StockPointService";
  var masterctrl="IdeatecMaster";
  var contentholder="ContentPlaceHolder1";
  var ctrlstr = masterctrl + "_" + contentholder + "_";
  
 var txtName;
var cboIncharge;
var cboBranch;
var chkActive;
var h_txt_id;
var lblMsg;
var hidpopincharge;
  
        function fnservice()
           {
                return strService;
           }

         function fnElements()
        {
             
             txtName = document.getElementById(ctrlstr + "txtName");
                    cboIncharge=document.getElementById(ctrlstr+"cboIncharge");
                    cboBranch = document.getElementById(ctrlstr + "cboBranch");
                    chkActive = document.getElementById(ctrlstr + "chkActive");
                    h_txt_id = document.getElementById(ctrlstr + "h_txt_id");
                    hidpopincharge = document.getElementById(ctrlstr + "hidpopincharge");
                    lblMsg=document.getElementById("lblmsg");
                    
            
          }
          
    function pbackincharge()
    {
     postBackHiddenField(ctrlstr+"hidpopincharge");
    
    }
          
          
         function fnvalidate()
            {
                  var strerrmsg="";
                  if(fnRestrictSplChars()==false)
                  return false;

                    fnElements();
                    
                    
                                    
                    if(trimAll(txtName.value)=="") 
                        strerrmsg+="Name\n";
                     if(trimAll(cboIncharge.value)=="-1" || trimAll(cboIncharge.value)=="") 
                        strerrmsg+="Incharge\n";
                     if(trimAll(cboBranch.value)=="-1" || trimAll(cboBranch.value)=="") 
                        strerrmsg+="Branch\n";
                    
                    
                                       
                   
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
          
                
                
                
                 var stractive=true;
                 var strinactive=false;
                 
                 fnElements();
                 lblMsg.innerText =""; 

                 var strparam=""
                 
                 
             
                  switch(methodType)
                      {
                            
                         case "insert":
                               
                               ModeFlag=true;
                               strparam  = fnconcat("Name" , OleDbTypeVarChar  , trimAll(txtName.value),1);
                               strparam += fnconcat("BranchID" , OleDbTypeInteger  , cboBranch.value,1); 
                               strparam += fnconcat("InchargeExecutiveID" , OleDbTypeInteger  , cboIncharge.value,0); 
                               
                        
                               return strparam;
                               break;
                              
                        case "update":
                               
                                ModeFlag=true; 
                               strparam = fnconcat("StockPointID" , OleDbTypeInteger  , h_txt_id.value,1); 
                               strparam += fnconcat("Name" , OleDbTypeVarChar  , trimAll(txtName.value),1);                               
                               strparam += fnconcat("BranchID" , OleDbTypeInteger  , cboBranch.value,1); 
                               strparam += fnconcat("InchargeExecutiveID" , OleDbTypeInteger  , cboIncharge.value,1); 
                               if (chkActive.checked)
                               {
                                    strparam += fnconcat("IsActive" , OleDbTypeBoolean  , stractive,0); 
                               }
                               else
                               {
                                    strparam += fnconcat("IsActive" , OleDbTypeBoolean  , strinactive,0); 
                                }
                               return strparam;
                               break;
                            
                        case "delete":
                              
                                ModeFlag=true;
                        
                               strparam = fnconcat("StockPointID" , OleDbTypeInteger  , h_txt_id.value,0); 
                            
                               return strparam;
                               break;
                               
                          case "Search":
                                  return "../Search/Search2005.aspx?tgnm=sr_stockpoint";
                               break;
                          
                          case "Report":
                             window.open("../Reports/RP_StockPoint.aspx");
                              break;
                      }
        
            }
            
            
            
            
  function fnInsert(result)
            { 
                var lblMsg=document.getElementById("lblmsg");
                if(result== -1  ||  result==-100)
                {
                if(result!="-1")
                    fnDisErr("Stock Point:"+result, 1, "Insertion", "Inserted" ,lblMsg );
                    else
                    fnDisErr("Stock Point",result, "Insertion", "Inserted" ,lblMsg );
                }
                else
                {
                    lblMsg.innerHTML ="Stock Point Inserted Successfully";
                    fnAddctrlSetting();
                    fnPrintDisable();
                }
            }



            function fnUpdate(result)
            {
                lblMsg=document.getElementById("lblmsg");

                if(result== -1  ||  result==-100)
                    {
                        fnDisErr("Stock Point", result, "Updation", "Updated",lblMsg  );
                        fnusrctrl_moddelBlock();
                    }
                    else
                    {
                        if(result=="1")
                        {
                            fnDisErr("Stock Point", result, "Updation", "Updated",lblMsg  );
                            fnPrintDisable();
                        }
                        else
                            lblMsg.innerText=result;
                    }
            }

            
            
            
//        function fnInsert(result)
//          { 
//          
//              lblMsg=document.getElementById("lblmsg");
//              fnDisErr("Stock Point", result, "Insertion", "Inserted" ,lblMsg );
//          }

//        function fnUpdate(result)
//          {
//              lblMsg=document.getElementById("lblmsg");
//              fnDisErr("Stock Point", result, "Updation", "Updated",lblMsg  );
//          }

//        function fnDelete(result)
//          {
//                 lblMsg=document.getElementById("lblmsg");
//                 fnDelDisErr("Stock Point", result, "Deletion", "Deleted",lblMsg  );
//          }

        function fnDelete(result)
            {
                var lblMsg=document.getElementById("lblMsg");
                if(!isNaN(result))
                fnDelDisErr("Stock Point", result, "Deletion", "Deleted",lblMsg);
                else
                fnDelErr("Stock Point",lblMsg);
            } 
            
        function fnclear()
           {
                fnElements();
                if(ModeFlag==false)
                {
                txtName.value="";
                cboIncharge.value="-1";
                cboBranch.value = "-1";
                cboBranch.disabled=false;
                    //chkActive.style.display="none";
                 
               var divaActive=document.getElementById("divActive");
               divaActive.style.display="none";
                 fnusctrl_Clear();
                 txtName.focus();      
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
