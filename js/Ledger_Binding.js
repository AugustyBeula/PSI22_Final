// JScript File

var strService="LedgerBindingService";
 var masterctrl="IdeatecMaster";
 var contentholder="ContentPlaceHolder1";
 var ctrlstr=masterctrl +"_" + contentholder+"_";
 var cbo_CashLedger;
 var cbo_CreditCardLedger;
 var cbo_LabourCharges;
 var cbo_STCPurchase;
 var cbo_STCSales; 
 var hid_ServTax_LedgerID;
 var hid_RoundOff_LedgerID;
 var usrctrlServTax;
 var usrctrlRoundOff;
  
        function fnservice()
        {
            return strService;
        }

         function fnElements()
        {
             
                cbo_CashLedger=document.getElementById(ctrlstr+"cboCashLedger");
                cbo_CreditCardLedger=document.getElementById(ctrlstr+"cboCreditCardLedger");
                cbo_LabourCharges=document.getElementById(ctrlstr+"cboLabourCharges");
                cbo_STCPurchase=document.getElementById(ctrlstr+"cboSTCPurchase");
                cbo_STCSales=document.getElementById(ctrlstr+"cboSTCSales");
                hid_ServTax_LedgerID=document.getElementById(ctrlstr+"hidServTaxLedgerID");
                hid_RoundOff_LedgerID=document.getElementById(ctrlstr+"hidRoundOffLedgerID");
                usrctrlServTax=document.getElementById(ctrlstr+"usrctrlServiceTax_id");
                usrctrlRoundOff=document.getElementById(ctrlstr+"usrctrlRoundoff_id");
         }
          
 
        function fnvalidate()
        {
            var strerrmsg="";

            fnElements();
            
            var lblMsg=document.getElementById("lblmsg");
            lblMsg.innerText ="";           

            if(cbo_CashLedger.value==-1) 
                strerrmsg+="Cash Ledger\n";

            if(cbo_CreditCardLedger.value==-1) 
                strerrmsg+="Credit Card Ledger\n";
            
            if(cbo_LabourCharges.value==-1) 
                strerrmsg+="Labour Charges\n";
                
            if(usrctrlServTax.value=="") 
                strerrmsg+="Service Tax\n";

            if(cbo_STCPurchase.value==-1) 
                strerrmsg+="STC Purchase\n";

            if(cbo_STCSales.value==-1) 
                strerrmsg+="STC Sales\n";
                
            if(usrctrlRoundOff.value=="") 
                strerrmsg+="Round Off\n";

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
                    ModeFlag=true; 
                    
                    strparam = '141^' + cbo_CashLedger.value + '~';
                    strparam += '142^' + cbo_CreditCardLedger.value + '~';                        
                    strparam += '143^' + cbo_LabourCharges.value + '~';                        
                    strparam += '144^' + hid_ServTax_LedgerID.value + '~';                        
                    strparam += '145^' + cbo_STCPurchase.value + '~';                        
                    strparam += '146^' + cbo_STCSales.value + '~';                        
                    strparam += '147^' + hid_RoundOff_LedgerID.value;
                                                                    
                    return strparam;

                    break;

                case "update":
                    ModeFlag=true;
             
                    return strparam;

                    break;

                case "delete":
                    ModeFlag=true; 
                    
                    return strparam;
                    break;

                case "Search":
                    return "";
                    break;

                case "Report":
                    break;
            }

        }
         
            
        function fnInsert(result)
        {
            var lblAlertMsg = document.getElementById("lblAlertMsg");
            if (lblAlertMsg != null)
                lblAlertMsg.innerHTML = "";
            var lblMsg=document.getElementById("lblmsg");
            fnDisErr("Ledger Binding", result, "Updation", "Updated" ,lblMsg );
        }

        function fnUpdate(result)
        {
            var lblAlertMsg = document.getElementById("lblAlertMsg");
            if (lblAlertMsg != null)
                lblAlertMsg.innerHTML = "";
            var lblMsg=document.getElementById("lblmsg");
            fnDisErr("Ledger Binding", result, "Updation", "Updated",lblMsg  );
        }

        function fnDelete(result)
        {
            var lblAlertMsg = document.getElementById("lblAlertMsg");
            if (lblAlertMsg != null)
                lblAlertMsg.innerHTML = "";
            var lblMsg=document.getElementById("lblmsg");
            fnDelDisErr("", result, "Deletion", "Deleted",lblMsg  );
        }
     
    
        function fnclear()
        {
            if(ModeFlag==false)
            {
                // Exit = same as the header Home button: back to Smart Navigation (WelcomMenu.aspx)
                if (typeof psiGoHome == "function")
                    psiGoHome();
                else
                    location.href="../WelcomMenu.aspx";
            }
        }

              
        function fnServTaxLedgerSelected()
        {
            fnElements();
            hid_ServTax_LedgerID.value=document.getElementById(ctrlstr+"usrctrlServiceTax_id").value;
        }
        
        function fnRoundOffLedgerSelected()
        {
            fnElements();
            hid_RoundOff_LedgerID.value=document.getElementById(ctrlstr+"usrctrlRoundoff_id").value;
        }


        function fnServTaxParam()
        {
            txt_Param=document.getElementById(ctrlstr+"usrctrlServiceTax_webfnparam");
            txt_Param.value=",'76'";
        }    
        
        function fnRoundOffParam()
        {
            txt_Param=document.getElementById(ctrlstr+"usrctrlRoundoff_webfnparam");
            txt_Param.value=",'69:73'";
        }   