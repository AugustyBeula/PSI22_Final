// JScript File
var strService="taxService";
 var masterctrl="IdeatecMaster";
  var contentholder="ContentPlaceHolder1";
    var ctrlstr=masterctrl +"_" + contentholder+"_";
    
   
var txt_Name;
var txt_Tax;
//var chk_VAT;
var chk_Active;
var txthi_txtid;
var rb_cst;
var rb_vat;
var rb_import;
var hid_rblVat;
var Cbo_VAT;
var CboClassification;
 
function fnservice()
           {
                return strService;
           }

         function fnElements()
         {
                    txt_Name=document.getElementById(ctrlstr+"txtName");
                    txt_Tax=document.getElementById(ctrlstr+"txtTax");
                    //chk_VAT=document.getElementById(ctrlstr+"chkVAT");
                    chk_Active=document.getElementById(ctrlstr+"chkActive");
                    txthi_txtid=document.getElementById(ctrlstr+"hid_id");
                    rb_cst=document.getElementById(ctrlstr+"rb_cst");
                    rb_vat=document.getElementById(ctrlstr+"rb_vat");
                    rb_import=document.getElementById(ctrlstr+"rb_import");
                    hid_rblVat = document.getElementById(ctrlstr + "hid_rblVat");
                    Cbo_VAT = document.getElementById(ctrlstr + "CboVAT");
                    CboClassification = document.getElementById(ctrlstr + "CboClassification");
                   
          }
          
          
          
         function fnvalidate()
            {
                    var strerrmsg="";
                     if(fnRestrictSplChars()==false)
                  return false;
                    fnElements();
                     lblMsg=document.getElementById("lblmsg");
                     lblMsg.innerText ="";  
                                    
                    if(trimAll(txt_Name.value)=="") 
                        strerrmsg+="Tax Name\n";
                                    
                    if(trimAll(txt_Tax.value)=="")
                        strerrmsg += "Tax \n";
                        
                        if(CboClassification.value =="2" || CboClassification.value =="3")
                        {
                         if(trimAll(txt_Tax.value)!="") 
                         {
                         if(parseFloat(trimAll(txt_Tax.value)) !=0) 
                         {
                         strerrmsg += "Tax must have 0  \n";
                         }
                         }
                         }
                        
//                    if (trimAll(Cbo_VAT.value) == "-1")
//                        strerrmsg += "Tax Type \n";   
                        if(CboClassification.value == "-1")
                        strerrmsg += "Classification \n";    
                        
       
                                                           
                    if((txt_Tax.value)>50)
                        strerrmsg+="Tax Should be Lessthan 50%\n";
                    
                    if(trimAll(txt_Tax.value)!="")           
                    if(fn2Decimal_2(trimAll(txt_Tax.value))==false)
                             strerrmsg+="Tax format Should be 99.99\n";
                             
                             
//                    if(trimAll(txt_Tax.value)!="")     
//                    if(fn2Decimal(txt_Tax.value)==false)     
//                        strerrmsg+="Tax format Should be 99.99\n";
                    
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
             
                       
                 var strparam=""
                 
                  switch(methodType)
                      {

                          case "insert":
                              
                          
                              ModeFlag = true;
                              strparam = fnconcat("tname", OleDbTypeVarChar, trimAll(txt_Name.value), 1);
                              strparam += fnconcat("tax", OleDbTypeNumeric, txt_Tax.value, 1);
                              //strparam += fnconcat("IsVAT" , OleDbTypeBoolean  , chk_VAT.checked,1);
                              //                               if (rb_cst.checked==true)
                              //                               strparam += fnconcat("IsVAT" , OleDbTypeTinyInt  , 0,1);
                              //                               else if (rb_vat.checked==true)
                              //                               strparam += fnconcat("IsVAT" , OleDbTypeTinyInt  , 1,1);
                              //                               else if (rb_import.checked==true)
                              //                               strparam += fnconcat("IsVAT" , OleDbTypeTinyInt  , 2,1);
                              strparam += fnconcat("IsVAT", OleDbTypeTinyInt, Cbo_VAT.value, 1);
                              strparam += fnconcat("IsActive", OleDbTypeBoolean, stractive, 1);
                              strparam += fnconcat("CreatedBy", OleDbTypeInteger, "EID", 1);
                              strparam += fnconcat("Classification", OleDbTypeInteger, CboClassification.value, 0);
                              return strparam;
                              break;

                          case "update":
                             
                              ModeFlag = true;
                              strparam = fnconcat("TaxId", OleDbTypeInteger, txthi_txtid.value, 1);
                              strparam += fnconcat("Name", OleDbTypeVarChar, trimAll(txt_Name.value), 1);
                              strparam += fnconcat("tax", OleDbTypeNumeric, txt_Tax.value, 1);
                              //strparam += fnconcat("IsVAT" , OleDbTypeBoolean  , chk_VAT.checked,1); 
                              //                               if (rb_cst.checked==true)
                              //                               strparam += fnconcat("IsVAT" , OleDbTypeTinyInt  , 0,1);
                              //                               else if (rb_vat.checked==true)
                              //                               strparam += fnconcat("IsVAT" , OleDbTypeTinyInt  , 1,1);
                              //                               else if (rb_import.checked==true)
                              //                               strparam += fnconcat("IsVAT" , OleDbTypeTinyInt  , 2,1);
                              strparam += fnconcat("IsVAT", OleDbTypeTinyInt, Cbo_VAT.value, 1);
                              strparam += fnconcat("IsActive", OleDbTypeBoolean, chk_Active.checked, 1);
                              strparam += fnconcat("updateddt", OleDbTypeDBDate, "dbdt", 1);
                              strparam += fnconcat("updatedby", OleDbTypeInteger, "EID", 1);
                              strparam += fnconcat("Classification", OleDbTypeInteger, CboClassification.value, 0);

                              return strparam;
                              break;
                            
                        case "delete":
                        
                               ModeFlag=true;
                               strparam = fnconcat("TaxId" , OleDbTypeInteger  ,txthi_txtid.value,0);
                               return strparam;
                               break;
                               
                          case "Search":
                                  return "../Search/Search2005.aspx?tgnm=sr_Tax";
                               break;
                         case "Report":
                             window.open("../Reports/RP_tax.aspx");
                              break;               
                    }
        
            }
            
            
            
            function fnInsert(result) {
                
                var lblMsg=document.getElementById("lblmsg");
                if(result== -1  ||  result==-100)
                {
                if(result!="-1")
                    fnDisErr("Tax:",result,"Duplication","Duplication",lblMsg);
                    else
                    fnDisErr("Tax",result, "Insertion", "Inserted" ,lblMsg );
                }
                else
                {
                    lblMsg.innerHTML ="Tax Inserted Successfully";
                    fnAddctrlSetting();
                    fnPrintDisable();
                }
            }



            function fnUpdate(result)
            {
                lblMsg=document.getElementById("lblmsg");

                if(result== -1  ||  result==-100)
                    {
                    if(result!="-1")
                    fnDisErr("Tax:",result,"Duplication","Duplication",lblMsg);
                    else
                    fnDisErr("Tax",result, "Updation", "Updated" ,lblMsg );
                }
                else
                {
                    if(result=="1")
                        {
                            fnDisErr("Tax", result, "Updation", "Updated",lblMsg  );
                            fnPrintDisable();
                        }
                        else
                            lblMsg.innerText=result;
                }
                        
            }
            


            
            
            
            
//        function fnInsert(result)
//          { 
//              var lblMsg=document.getElementById("lblmsg");
//              fnDisErr("Tax", result, "Insertion", "Inserted" ,lblMsg );
//          }

//        function fnUpdate(result)
//          {
//              var lblMsg=document.getElementById("lblmsg");
//              fnDisErr("Tax", result, "Updation", "Updated",lblMsg  );
//          }

//        function fnDelete(result)
//          {
//              var lblMsg=document.getElementById("lblmsg");
//              fnDelDisErr("Tax", result, "Deletion", "Deleted",lblMsg  );
//          }
        
    
        function fnDelete(result)
            {
                var lblMsg=document.getElementById("lblMsg");
                if(!isNaN(result))
                fnDelDisErr("Tax", result, "Deletion", "Deleted",lblMsg);
                else
                fnDelErr("Tax",lblMsg);
            }
           function fnDisable()
           {

               fnElements();
               Cbo_VAT.disabled = true;
//                 rb_cst.disabled=true;
//                 rb_vat.disabled=true;
//                 rb_import.disabled=true;
             } 
             
        function fnclear()
           {
           
                 fnElements();
                if(ModeFlag==false)
                    {

                 txt_Name.value="";
                 txt_Tax.value = "";
                 Cbo_VAT.value = "3";
                 CboClassification.value="1";
                 //chk_VAT.checked=false;
                //    fnusrCtrlReset(); 				        
                  fnusctrl_Clear();
                  
                  var divaActive=document.getElementById("divActive");
                  divaActive.style.display="none";
                  //chk_VAT.disabled =false;
//                  rb_cst.disabled=false;
//                 rb_vat.disabled=false;
//                 rb_import.disabled=false;
//                 rb_cst.checked = true;
                 Cbo_VAT.disabled = true;
                  txt_Name.focus();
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
            
            
//        function fnselChanVat()
//        {
////          //postBackHiddenField(ctrlstr+'hid_rblVat');
//          fnElements();
//          if (rb_cst.checked == true)
//          hid_rblVat.value = 0;
//         }