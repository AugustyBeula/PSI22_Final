 var strService="SupplierService";
  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var ctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL" +"_";
  var ctrlstrn="IdeatecTransaction_ContentPlaceHolder1_ctrlcommunicationdetails_";
  var usrctrlstr="ctrlcommunicationdetails_";
  var ctrlBasestr=masterctrl +"_" + contentholder+"_";
  var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
  var PageGridCtrl = masterctrl + "_" + contentholder + "_" + "THIRDLEVEL" + "_" + "SECONDLEVEL" + "_" + "GV_IdeaGrid_ctl01" + "_";
  var pageCtrlBaseStr = masterctrl + "_" + contentholder + "_";

  var txt_id;
  var txt_SupplierName;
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
  var txt_Discount;
  var txt_Website;
  var chk_Active;
  var txtcontact;
  var txtcphone;
  var txtcemail;
  var txtSupplierId;
 var cboStates;
  var txt_PANNo;
  var txt_ARNNo;
  var txt_GSTNo;
  var txt_ProvisionalID;
  var chkGST;
  
   var txt_Designation;
  var txt_Designation_ID;
   var dd_TitleSelection;
  var dd_TitleSelection_ID;
  
  var txtMimeNo;
  var GSTScheme;

  var hidStateCode;
  var hidIsValidGST;
  var btnGSTValid;
 
       function fnFormatGrid()
        {
        fnPrintDisable();
        fn_SetCtrlColors();
        fnload(1);
        }
        function fnservice()
           {
                return strService;
           }

         function fnElements()
         
         {         
         
                  
                    
                    txt_id=document.getElementById(ctrlBasestr+"hid_id");
                    txt_SupplierName=document.getElementById(ctrlBasestr+"txtName");
                    txt_TinNO=document.getElementById(ctrlBasestr+"txtTinNO");
                    txt_CST=document.getElementById(ctrlBasestr+"txtCST");
                    txt_Website=document.getElementById(ctrlBasestr+"txtWebsite");
                    txt_Discount=document.getElementById(ctrlBasestr+"txtDiscount");
                    txt_Address1 =document.getElementById(ctrlstrn + "txtAddress1");
                    txt_Address2 =  document.getElementById(ctrlstrn + "txtAddress2");
                    txt_City=document.getElementById(ctrlstrn + "txtCity");
                    txt_PinCode=document.getElementById(ctrlstrn + "txtPincode");
                    txt_Phone1=document.getElementById(ctrlstrn + "txtPhone1");
                    txt_Phone2=document.getElementById(ctrlstrn + "txtPhone2");
                    txt_Mobile=document.getElementById(ctrlstrn + "txtMobile");
                    txt_Fax=document.getElementById(ctrlstrn + "txtFax");
                    txt_Email=document.getElementById(ctrlstrn + "txtEmail");
                    gv=document.getElementById(pageCtrlStr+"GV_IdeaGrid"); 
                    txtcontact=document.getElementById(ctrlstr+"txt_SupplierName");
                    txtcphone=document.getElementById(ctrlstr+"txt_Phone");
                    txtcemail=document.getElementById(ctrlstr+"txt_eMail");
                    txtSupplierId=document.getElementById(ctrlBasestr+"txtSupplierId");
                  
                      cboStates =document.getElementById(ctrlBasestr+"cboStates");
                        txt_PANNo=document.getElementById(ctrlBasestr+"txt_PANNo");
                          txt_ARNNo=document.getElementById(ctrlBasestr+"txt_ARNNo");
                            txt_GSTNo =document.getElementById(ctrlBasestr+"txt_GSTNo");
                  txt_ProvisionalID=document.getElementById(ctrlBasestr+"txt_ProvisionalID");
                     
      chkGST=document.getElementById(ctrlBasestr+"chkGST");
      txtMimeNo=document.getElementById(ctrlBasestr+"txtMimeNo");
      GSTScheme = document.getElementById(ctrlBasestr + "ddl_GSTScheme");

      hidStateCode = document.getElementById(ctrlBasestr + "hidStateCode");
      hidIsValidGST = document.getElementById(ctrlBasestr + "hidIsValidGST");

      btnGSTValid = document.getElementById(ctrlBasestr + "btnGSTValid");
      hidSessionId = document.getElementById(ctrlBasestr + "hidGID");

                    
          }
          
            function FnChkGSTChanged()
           {
         
           fnElements();
           if (chkGST.checked == true)
             {
                 txt_ARNNo.value="";
                 txt_GSTNo.value="";
                 txt_ProvisionalID.value="";
                 txt_ARNNo.disabled=true;
                 txt_GSTNo.disabled=true;
                 txt_ProvisionalID.disabled=true;
              }
              else
              {
              txt_ARNNo.disabled=false;
                 txt_GSTNo.disabled=false;
                 txt_ProvisionalID.disabled=false;
              }
              hidIsValidGST.value = "0";
            return true;
    
           }
          
          
          
              function  fnGetGridElements()
           {
           
             txtContactName=document.getElementById(PageGridCtrl+"txt_ContactName");
             txteMail=document.getElementById(PageGridCtrl+"txt_eMail");
             
               txt_Designation = document.getElementById(PageGridCtrl+"txt_Designation_txtsearch");
        txt_Designation_ID = document.getElementById(PageGridCtrl+"txt_Designation_id");
        txt_Designation_HID = document.getElementById(PageGridCtrl+"txt_Designation_HID");
         dd_Title = document.getElementById(PageGridCtrl+"dd_Title");
        txt_Title_ID = document.getElementById(PageGridCtrl+"txt_Title_ID");
           }
           
          
           function fnGridValidate()
            {
                
                     var strerrmsg="";
                     fnGetGridElements();
                     fnGridBtnCtrl(false, pageCtrlStr);
                        
                     if(trimAll(txt_Title_ID.value)==-1 || trimAll(dd_Title.value)==-1)
                     strerrmsg+="Title\n";     
                                 
                    if(trimAll(txtContactName.value)=="") 
                        strerrmsg+="Contact Name\n";
                        
                          
                    if(!trimAll(txteMail.value)=="")
                    if(isEmail(txteMail.value)==false)  
                      strerrmsg+="Email\n";
                    
                     if(trimAll(txt_Designation.value)=="" || trimAll(txt_Designation_ID.value)=="")
                     strerrmsg+="Designation\n";    
                    
                    
                        
                    if(strerrmsg!="")
                        {
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            fnGridBtnCtrl(true, pageCtrlStr);
                            return false;
                        }
                    else
                        return true;
            }
        
          
          
          
          
        function fnvalidate()
       
           { 
            
            var strerrmsg="";
                 if(fnRestrictSplChars()==false)
                  return false;
            fnElements();
            
         
           
               
           if(trimAll(txt_SupplierName.value)=="") 
           strerrmsg+="Supplier Name\n";
          
                      
            if(!isEmpty(trimAll(txt_Email.value)))
            if(isEmail(txt_Email.value)==false)  
            strerrmsg+="Email\n";
            
            
//            if(trimAll(txt_Website.value)!="") 
//            if(isValidURL(txt_Website)==false)
//                strerrmsg += "Website\n";

//           if (trimAll(txt_Website.value) != "")
//           if (ValidWebAddress(txt_Website.value)== false)
//           {
//             strerrmsg+="Website\n";
//           }
            if (trimAll(txt_Website.value) != "")
            {
           if (fnValidWebsite(trimAll(txt_Website.value))== false)
           {
             strerrmsg+="Website\n";
           }
           }

      if(trimAll(GSTScheme.value)=="0") 
                   {
                    strerrmsg+="GST Scheme \n";
                   }
     if(GSTScheme.value!="0" && GSTScheme.value!="4")  
             {           
     if(trimAll(cboStates.value)=="-1") 
            {
                strerrmsg+="State \n";
            }
           } 
           
            if(GSTScheme.value=="1" || GSTScheme.value=="2" || GSTScheme.value=="5")  
             {     
             if(trimAll(txt_GSTNo.value)=="")
                   {                    
                    strerrmsg+="GST No \n";
                   } 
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
            
             if(GSTScheme.value=="3")  
             {     
              if(chkGST.checked == false)
            {
                         
                    strerrmsg+="GST Exempted \n";
                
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
                     
//             if(gv==null )
//                       strerrmsg+="Contact Details To The Grid\n";
//                       
//                       
//             if(gv!=null )
//             if(gv.rows.length<=1)
//                       strerrmsg+="Contact Details To The Grid\n";
                       
                       
             if(trimAll(txt_Discount.value)=="") 
             txt_Discount.value="0";   
              if(parseFloat(txt_Discount.value)>100)
               strerrmsg+="Discount Should be Less than 100%\n";


             if(trimAll(txt_Discount.value)!="")           
                if(fn2Decimal_2(trimAll(txt_Discount.value))==false)
                   strerrmsg+="Discount Format Should be 99.99\n";        
            if(strerrmsg!="")
                {
                      alert("Enter Valid Data for.\n" +strerrmsg);
                      return false;
                 }
            else {

                if (chkGST.checked != true) {
                    if (!(GSTScheme.value == 3 || GSTScheme.value == 4)) {
                        if (hidIsValidGST.value == "0") {
                            if (alert("Please validate GST number")) {
                                return false;
                            }

                        }
                        else if (hidIsValidGST.value == "1") {
                            return true;
                        }
                    }
                    else { return true; }
                }
                else {
                    return true;
                }
    
                }
     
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
                               strparam = fnconcat("Name" , OleDbTypeVarChar  ,  trimAll(txt_SupplierName.value),1);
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
                               //strparam += fnconcat("LedgerID" , OleDbTypeInteger ,"Ledid",1);
                               strparam += fnconcat("Website" , OleDbTypeVarChar  ,txt_Website.value,1);
                               strparam += fnconcat("Discount" , OleDbTypeNumeric ,txt_Discount.value,1);
                               strparam += fnconcat("IsActive" ,  OleDbTypeBoolean ,stractive ,1);
                                strparam += fnconcat("StateID" ,  OleDbTypeInteger ,cboStates.value ,1);
                               strparam += fnconcat("PANNo" ,  OleDbTypeVarChar ,txt_PANNo.value ,1);
                               strparam += fnconcat("GSTExempted" ,  OleDbTypeBoolean ,chkGST.checked ,1);
                               strparam += fnconcat("ARNNo" ,  OleDbTypeVarChar ,txt_ARNNo.value ,1);
                               strparam += fnconcat("GSTNo" ,  OleDbTypeVarChar ,txt_GSTNo.value ,1);
                               strparam += fnconcat("ProvisionalID" ,  OleDbTypeVarChar ,txt_ProvisionalID.value ,1);
                               strparam +=fnconcat("createdby", OleDbTypeInteger , "EID", 1);
                               strparam +=fnconcat("MimeNo", OleDbTypeVarChar , txtMimeNo.value, 1);
                               strparam += fnconcat("GSTScheme", OleDbTypeTinyInt, GSTScheme.value, 1);
                               strparam += fnconcat("isValidGSTNo", OleDbTypeTinyInt, hidIsValidGST.value, 0);
                               return strparam + "^" + hidSessionId.value;
                               break;  
                        
                        case "update":
                              
                               ModeFlag=true;
                               chk_Active=document.getElementById(ctrlBasestr+"chkActive")
                               strparam = fnconcat("Name" , OleDbTypeVarChar  ,  trimAll(txt_SupplierName.value),1);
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
                               //strparam += fnconcat("LedgerID" , OleDbTypeInteger ,"Ledid",1);
                               strparam += fnconcat("Website" , OleDbTypeVarChar  ,txt_Website.value,1);
                               strparam += fnconcat("Discount" , OleDbTypeNumeric ,txt_Discount.value,1);
                               strparam += fnconcat("IsActive" ,  OleDbTypeBoolean , chk_Active.checked ,1);
                               strparam += fnconcat("SupplierID" ,  OleDbTypeInteger , txt_id.value,1);
                                 strparam += fnconcat("StateID" ,  OleDbTypeInteger ,cboStates.value ,1);
                               strparam += fnconcat("PANNo" ,  OleDbTypeVarChar ,txt_PANNo.value ,1);
                               strparam += fnconcat("GSTExempted" ,  OleDbTypeBoolean ,chkGST.checked ,1);
                               strparam += fnconcat("ARNNo" ,  OleDbTypeVarChar ,txt_ARNNo.value ,1);
                               strparam += fnconcat("GSTNo" ,  OleDbTypeVarChar ,txt_GSTNo.value ,1);
                               strparam += fnconcat("ProvisionalID" ,  OleDbTypeVarChar ,txt_ProvisionalID.value ,1); 
                               strparam +=fnconcat("updateddt",OleDbTypeDBDate, "dbdt", 1)
                               strparam +=fnconcat("updatedby", OleDbTypeInteger,"EID", 1)
                               strparam +=fnconcat("MimeNo", OleDbTypeVarChar , txtMimeNo.value, 1);
                               strparam += fnconcat("GSTScheme", OleDbTypeTinyInt, GSTScheme.value, 1);
                               strparam += fnconcat("isValidGSTNo", OleDbTypeTinyInt, hidIsValidGST.value, 0);

                               return strparam + "^" + hidSessionId.value;
                               break;
                        
                        case "delete":
                            
                               strparam = fnconcat("SupplierID" ,  OleDbTypeInteger , txt_id.value,1);
                               strparam += fnconcat("IsActive" ,  OleDbTypeBoolean ,strinactive ,0);
                               return strparam + "^" + hidSessionId.value;
                               break;
                           
                          case "Search":
                               return "../Search/Search2005.aspx?tgnm=sr_Supplier";
                              
                               break;
                           case "Report":
                             window.open("../Reports/RP_Suppliers.aspx");
                              break;
                          case "clear":
                              return "test" + "^" + hidSessionId.value;
                      }
        
            }
          
            
        
//         function fnInsert(result)
//          { 
//              lblMsg=document.getElementById("lblmsg");
//              fnDisErr("Supplier", result, "Insertion", "Inserted" ,lblMsg );
//          }



////           function fnInsert(result)
////            { 
////                var lblMsg=document.getElementById("lblmsg");
////                if(result== -1  ||  result==-100)
////                {
////                if(result!="-1")
////                    fnDisErr("Supplier:"+result, 1, "Insertion", "Inserted" ,lblMsg );
////                    else
////                    fnDisErr("Supplier",result, "Insertion", "Inserted" ,lblMsg );
////                }
////                else
////                {
////                    lblMsg.innerHTML ="Supplier Inserted Successfully";
////                    fnAddctrlSetting();
////                    fnPrintDisable();
////                }
////            }
  function fnInsert(result)
         {
             var divadd = document.getElementById("divadd");
             var lblAlertMsg = document.getElementById("lblAlertMsg");

              if(lblAlertMsg!=null)
                 lblAlertMsg.innerHTML=""; 
                 
              var lblMsg=document.getElementById("lblmsg");
              if(result== -1  ||  result==-100)
              {
                  divadd.style.display = "table-cell";
                  if(result!="-1")
                  fnDisErr("Supplier:",result,"Duplication","Duplication",lblMsg);
                  else
                  fnDisErr("Supplier",result, "Insertion", "Inserted" ,lblMsg );
              }
              else
              {
                  if(result.indexOf(":")!="-1")
                  {
                          var coid= result.split(":");
                          var hid_popup=document.getElementById(ctrlBasestr+"hidpopup");
                          if(hid_popup.value=="1")
                          {
                            window.opener.fnsupplierAssign(result);self.close();
                          }
                          else
                          {
                            txtSupplierId=document.getElementById(ctrlBasestr+"txtSupplierId");
                            txtSupplierId.value="S" + coid[0];
                            lblMsg.innerHTML ="Supplier Inserted Successfully";
                            fnclear();
                            fnAddctrlSetting();
                            fnPrintDisable();
                          }
                  }
                 else
                          lblMsg.innerText=result;
              }     
              } 




 
       
        function fnUpdate(result)
            { 
              var divaadd=document.getElementById("divadd");
              var lblAlertMsg=document.getElementById("lblAlertMsg");              
              if(lblAlertMsg!=null)
                 lblAlertMsg.innerHTML="";
                 
              var lblMsg=document.getElementById("lblmsg");   
                
                if(result== -1  ||  result==-100)
                    {
                      divadd.style.display ="table-cell";
                        fnDisErr("Supplier", result, "Updation", "Updated",lblMsg  );
                        fnusrctrl_moddelBlock();
                    }
                    else
                    {
//                        if(result=="1")
//                        {
//                            fnDisErr("Supplier", result, "Updation", "Updated",lblMsg  );
//                            fnPrintDisable();
//                        }
//                        else
//                            lblMsg.innerText=result;
                        if(result=="1")
                        {
                          var hid_popup=document.getElementById(ctrlBasestr+"hidpopup");
                          if(hid_popup.value=="1")
                           {
                            result = txt_id.value + ":" + txt_SupplierName.value; 
                            window.opener.fnsupplierAssign(result);self.close();
                           }
                          else
                           {
                            fnDisErr("Supplier", result, "Updation", "Updated",lblMsg  );
                            fnPrintDisable();
                           } 
                        }
                        else
                        {
                            lblMsg.innerText=result;
                             divadd.style.display ="table-cell";
}                            
                            
                    }
            }

       
              
//        function fnUpdate(result)
//          {
//              lblMsg=document.getElementById("lblmsg");
//              fnDisErr("Supplier", result, "Updation", "Updated",lblMsg  );
//          }

//        function fnDelete(result)
//          {
//                 lblMsg=document.getElementById("lblmsg");
//                 fnDelDisErr("Supplier", result, "Deletion", "Deleted",lblMsg  );
//          }


      function fnDelete(result)
            {
                var lblMsg=document.getElementById("lblMsg");
                if(!isNaN(result))
                fnDelDisErr("Supplier", result, "Deletion", "Deleted",lblMsg);
                else
                fnDelErr("Supplier",lblMsg);
            }
            
            
        function fnclear()
           {
                 fnElements();
                 
                if(ModeFlag==false)
                {
                 txt_id.value="0";
                 txt_SupplierName.value="";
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
                 txt_Discount.value="";
                 txt_Website.value="";
                 txtSupplierId.value="";
                  GSTScheme.selectedIndex=0;
                   cboStates.selectedIndex=0;
                 txt_PANNo.value="";
                 txt_ARNNo.value="";
                 txt_GSTNo.value="";
                 txt_ProvisionalID.value="";
                 chkGST.checked=false;
                 GSTScheme.disabled=false;
                  txt_ARNNo.disabled=false;
                  txt_GSTNo.disabled=false;
                  txt_ProvisionalID.disabled=false;
                  txtMimeNo.value = "";
                  hidStateCode.value = "0";
                  hidIsValidGST.value = "0";
                 
                 postBackHiddenField(ctrlBasestr+"hidSessclr");
                 var divaActive=document.getElementById("divActive");
                 if(divaActive!=null)
                 divaActive.style.display="none";
                 ModeFlag=true;
                 }
           
            if(ModeFlag==true)
                {
                for(i=0;i<gv.rows.length;i++)
                    {
                        gv.rows(i).cells(gv.rows(i).cells.length-1).style.display="none";
                        gv.rows(i).cells(gv.rows(i).cells.length-2).style.display="none";
                    }
                gv.disabled=true;
                  var divaadd=document.getElementById("divadd");
                  divadd.style.display ="none";
                fnusctrl_Clear();
  	            var  GridBtnAdd =document.getElementById( pageCtrlStr + "GridView_btnAdd");
                 if(GridBtnAdd!=null)
                 GridBtnAdd.style.display="none";
                 
                 var GridBtnUpdate =document.getElementById( pageCtrlStr + "GridView_btnUpdate");
                 if(GridBtnUpdate!=null)
                 GridBtnUpdate.style.display="none";
                 
                 var GridBtnClear=document.getElementById( pageCtrlStr + "btnClear");
                 if(GridBtnClear!=null)
                 GridBtnClear.style.display="none";
		        
                ModeFlag=false;
                }
             }
 
              function fnGeneral()
             {
//               fnElements();
//               txt_Date.value =fnRetLocalDt();
            }
            
 function fnDesignationChange(){
    fnGetGridElements();
       if(txt_Designation.value !="")
         txt_Designation_HID.value = txt_Designation_ID.value
       else
         alert('Select the Designation');    
    }
//     function fnRoleSelChange(){
//    
//        fnGetGridElements();
//        var TitleSelection;
//        dd_TitleSelection_ID.value = dd_Title.value;        
//        
//    }  
     function fnTitleSelChange(){
    
        fnGetGridElements();
        var TitleSelection;
        txt_Title_ID.value = dd_Title.value;        
        
    }
    
     function fnValidWebsite(url)
   {   
     
     var strreg=/^(([\w]+:)?\/\/)?(([\d\w]|%[a-fA-f\d]{2,2})+(:([\d\w]|%[a-fA-f\d]{2,2})+)?@)?([\d\w][-\d\w]{0,253}[\d\w]\.)+[\w]{2,4}(:[\d]+)?(\/([-+_~.\d\w]|%[a-fA-f\d]{2,2})*)*(\?(&?([-+_~.\d\w]|%[a-fA-f\d]{2,2})=?)*)?(#([-+_~.\d\w]|%[a-fA-f\d]{2,2})*)?$/; 
     var RegPat = new RegExp(strreg);   
     if(RegPat.test(url))
     { 
       return true; 
     }
     else
     { 
       return false; 
     }   
   }
   function GSTSchemeChanged()
        {
        
        fnElements();
        if(GSTScheme.value==1 || GSTScheme.value==2 || GSTScheme.value==5)
        {
        chkGST.checked=false;
        chkGST.disabled=true;
        txt_GSTNo.disabled=false;
        txt_GSTNo.value="";
        cboStates.value="-1";
        cboStates.disabled = false;
        btnGSTValid.disabled = false;
        }
        else if(GSTScheme.value==3)
        {
        chkGST.checked=true;
        chkGST.disabled=true;
        txt_GSTNo.disabled=true;
        txt_GSTNo.value="";
        cboStates.value="-1";
        cboStates.disabled = false;
        btnGSTValid.disabled = true;
        }
        else if(GSTScheme.value==4)
        {
        chkGST.checked=false;
        chkGST.disabled=true;
        txt_GSTNo.disabled=false;
        txt_GSTNo.value="";
        cboStates.value="-1";
        cboStates.disabled = true;
        btnGSTValid.disabled = true;
        }
   }


   function fnGSTPopUp() {
       
       fnElements();
       var strStateCode;
       var strErrMSG = "";

       if (trimAll(cboStates.value) == "-1") {
           strErrMSG += "Invalid State \n";
       }

       if (trimAll(txt_GSTNo.value) == "") {
           strErrMSG += "Please enter 15 Digit GST number \n";
       }
       else {
           if ((trimAll(txt_GSTNo.value).length > 15) || (trimAll(txt_GSTNo.value).length < 15)) {
               strErrMSG += "GST No must be 15 Digits \n";
           }
       }

       if (strErrMSG == "") {
           var strGST = "";
           var strSupName = "";
           // ="33AAGCC7144L6ZE"
           strGST = trimAll(txt_GSTNo.value);
           strStateCode = strGST.substring(0, 2)
           strSupName = trimAll(txt_SupplierName.value)

           if (hidStateCode.value != strStateCode) {
               alert("Selected State Name and Its State Code in GST No is Mismatch");
           }
           else {

               var strParam = "";
               strParam = strGST + "^" + strSupName + "^" + hidSessionId.value;
               fnCallWS("SupplierService", strParam, "getSupplierDetailsGST", fnResult)
               //SupplierService.getSupplierDetailsGST(strGST, strSupName);

           }
       }
       else {
           alert(strErrMSG);
       }

       //return true;
   }

   function fnResult(result) {
       fnElements();
       var strErrorMsg = result;

       if (strErrorMsg != "") {
           alert(strErrorMsg);
       }
       else {
           postBackHiddenField(pageCtrlBaseStr + "hidPostBack");
       }

   }


   function fnAccept() {
       fnElements();
       hidIsValidGST.value = 1
       postBackHiddenField(pageCtrlBaseStr + "hidColseGrid");
   }

   function fnCancel() {
       fnElements();
       //if (hidIsValidGST.value == "1") {
       //    postBackHiddenField(pageCtrlBaseStr + "hidColseGrid");
       //}
       //else {
       hidIsValidGST.value = 0
       postBackHiddenField(pageCtrlBaseStr + "hidColseGrid");
       // }
   }


   function GSTNoOnchange() {
       fnElements();
       hidIsValidGST.value = "0";
   }

   function fnStateChange() {
       fnElements();
       if (cboStates.value != "-1") {
           strparam = fnconcat("StateID", OleDbTypeInteger, cboStates.value, 0);
           fnCallWS("SupplierService", strparam, "GetStateCode", "fnStateCode")
       }
       else {
           hidStateCode.value = "0";
       }
   }

   function fnStateCode(result) {
       fnElements();
       hidStateCode.value = result;

   }



