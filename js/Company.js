// JScript File


  var strService="CompanyService";
  var masterctrl="IdeatecMaster";
  var contentholder="ContentPlaceHolder1";
  var ctrlstr=masterctrl +"_" + contentholder+"_";
  var usrctrlstr="ctrlcommunicationdetails_";
  
  
 var txt_id;
  var txt_CompanyName;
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
  var txt_Code;
  var chk_Active;
  var txtServiceTax;
  var txtPanNo;
  var txt_ARN;
  var txt_GST;
  var cbo_state;
  var txt_Provisional;
  var HidState;
  
  
        function fnservice()
           {
                return strService;
           }

         function fnElements()
         {          
   
//                    txt_id=document.getElementById(ctrlstr+"txtid");
//                    txt_BranchName=document.getElementById(ctrlstr+"txtName");
                    //txt_Address1 =document.getElementById(ctrlstr+ usrctrlstr + "txtAddress1");
                    txt_Address1 =document.getElementById("IdeatecMaster_ContentPlaceHolder1_ctrlcommunicationdetails_txtAddress1");
                    txt_Address2 =  document.getElementById("IdeatecMaster_ContentPlaceHolder1_ctrlcommunicationdetails_txtAddress2");
                     txt_City=document.getElementById("IdeatecMaster_ContentPlaceHolder1_ctrlcommunicationdetails_txtCity");
                    txt_PinCode=document.getElementById("IdeatecMaster_ContentPlaceHolder1_ctrlcommunicationdetails_txtPincode");
                    txt_Phone1=document.getElementById("IdeatecMaster_ContentPlaceHolder1_ctrlcommunicationdetails_txtPhone1");
                    txt_Phone2=document.getElementById("IdeatecMaster_ContentPlaceHolder1_ctrlcommunicationdetails_txtPhone2");
                    txt_Mobile=document.getElementById("IdeatecMaster_ContentPlaceHolder1_ctrlcommunicationdetails_txtMobile");
                    txt_Fax=document.getElementById("IdeatecMaster_ContentPlaceHolder1_ctrlcommunicationdetails_txtFax");
                    txt_Email = document.getElementById("IdeatecMaster_ContentPlaceHolder1_ctrlcommunicationdetails_txtEmail");
                    txt_ARN = document.getElementById("IdeatecMaster_ContentPlaceHolder1_txtARNno");
                    txt_GST = document.getElementById("IdeatecMaster_ContentPlaceHolder1_txtGSTNo");
                    cbo_state = document.getElementById("IdeatecMaster_ContentPlaceHolder1_cboState");
                    txt_Provisional = document.getElementById("IdeatecMaster_ContentPlaceHolder1_txtProvisional");
                    HidState = document.getElementById("IdeatecMaster_ContentPlaceHolder1_HidState");
//                    txt_City=document.getElementById(ctrlstr+ usrctrlstr + "txtCity");
//                    txt_PinCode=document.getElementById(ctrlstr+usrctrlstr + "txtPincode");
//                    txt_Phone1=document.getElementById(ctrlstr+usrctrlstr + "txtPhone1");
//                    txt_Phone2=document.getElementById(ctrlstr+usrctrlstr + "txtPhone2");
//                    txt_Mobile=document.getElementById(ctrlstr+usrctrlstr + "txtMobile");
//                    txt_Fax=document.getElementById(ctrlstr+usrctrlstr + "txtFax");
//                    txt_Email=document.getElementById(ctrlstr+usrctrlstr + "txtEmail");
                    txt_TinNO=document.getElementById(ctrlstr+"txtTinNO");
                    txt_CST=document.getElementById(ctrlstr+"txtCST");
                    txt_ContactPerson=document.getElementById(ctrlstr+"txtContactPerson");
                    txtServiceTax = document.getElementById(ctrlstr+"txtServiceTax");
                    txtPanNo = document.getElementById(ctrlstr+"txtPanNo");
          }
          
          
          
        function fnvalidate()
           {        
                    var strerrmsg="";
                    fnElements();                                                   
                   
                      if(trimAll(txt_Email.value)!="")
                      if(!isEmail(trimAll(txt_Email.value)))
                         strerrmsg+="Email\n";

                     if (cbo_state.value == "-1") {
                         strerrmsg += "State\n";
                     }

                     if (trimAll(txtPanNo.value) == "") {
                         strerrmsg += "PAN No\n";
                     }

                     if (trimAll(txtPanNo.value) != "") {
                         if ((trimAll(txtPanNo.value).length > 10) || (trimAll(txtPanNo.value).length < 10)) {
                             strerrmsg += "PAN No must be 10 Digits \n";
                         }
                     }

                     if (txt_ARN.value != "") {
                         if (txt_ARN.value.length < 15) {
                             strerrmsg += "ARN No Should have 15 Characters\n";
                         }
                     }

                     if (txt_GST.value != "") {
                         if (txt_GST.value.length < 15) {
                             strerrmsg += "GST No Should have 15 Characters \n";
                         }
                     }

                     if (txt_Provisional.value != "") {
                         if (txt_Provisional.value.length < 15) {
                             strerrmsg += "Provisional ID Should have 15 Characters \n";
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
                 lblMsg=document.getElementById("lblmsg");
                 lblMsg.innerText ="";
                
                 var stractive=true;
                 var strinactive=false;
                 
                 fnElements();
                 
                                  
                 var strparam=""
                 
                  switch(methodType)
                  {                      
                        case "update":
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
                               strparam += fnconcat("ServiceTaxNo" , OleDbTypeVarChar  ,txtServiceTax.value,1);
                               strparam += fnconcat("PANNo", OleDbTypeVarChar, txtPanNo.value, 1);
                               strparam += fnconcat("ARNNO", OleDbTypeVarChar, txt_ARN.value, 1);
                               strparam += fnconcat("GSTNO", OleDbTypeVarChar, txt_GST.value, 1);
                               if (HidState.value == "0")
                                   strparam += fnconcat("StateID", OleDbTypeInteger, HidState.value, 1);
                               else
                                   strparam += fnconcat("StateID", OleDbTypeInteger, cbo_state.value, 1);

                               strparam += fnconcat("ProvisionalID", OleDbTypeVarChar, txt_Provisional.value, 1);
                               strparam += fnconcat("CompanyID" ,  OleDbTypeInteger , 1,1);
                               strparam +=fnconcat("updateddt",OleDbTypeDBDate, "dbdt", 1);
                               strparam +=fnconcat("updatedby", OleDbTypeInteger,"EID", 0);         
                               return strparam;
                               break;                                               
                      }
            }
        
         function fnUpdate(result)
          {  
              lblMsg=document.getElementById("lblmsg");
              fnDisErr("Company", result, "Updation", "Updated",lblMsg  );
          }


        function fnclear()
           {
                 fnElements();
                  var divaadd=document.getElementById("divadd");
                  divaadd.style.display="none";
                  var divamod=document.getElementById("divmoddel");
                  if (divamod != null)
                    divamod.style.display="none";
             }
             
    function fnUsrCtrlDlpy()
    {
        var divadel=document.getElementById("divdel");
        var divaSearch=document.getElementById("divSearch");
        var divaReport=document.getElementById("divReport");
        var divaprint=document.getElementById("divprint");
        var divReset=document.getElementById("divReset");
        
        
        divadel.style.display="none";
        divaSearch.style.display="none";
        divaReport.style.display="none";
        divaprint.style.display="none";
        divReset.style.display="none";
    }




