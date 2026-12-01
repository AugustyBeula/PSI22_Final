// JScript File

var strerrmsg;
var transactionctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var ctrlstr=transactionctrl +"_" + contentholder+"_"; 
 
    var hidWEFDate;
    var AsOnDate;
  
         function fnDateCompare()
         {
               hidWEFDate=document.getElementById(ctrlstr+"hid_WEFDate");
               AsOnDate=document.getElementById(ctrlstr+"txtDateFrom");
               hid_validatereturn=document.getElementById(ctrlstr+"hid_validatereturn");
               strerrmsg=""
                if(trimAll(AsOnDate.value)!="" && trimAll(hidWEFDate.value)!="") 
                {
                   if(fnCompareDt(AsOnDate.value,hidWEFDate.value)==2)
                      strerrmsg="As On Date should be greater than or equal to " + hidWEFDate.value + " Receivable WEF Date \n";
                     
                }   
               if(strerrmsg!="")
                {
                    alert(strerrmsg);
                    hid_validatereturn.value=0; 
                    return false;
                }
                else 
                {
                  hid_validatereturn.value=1;             
                  return true;
                }
                   
                        
         }
                        
    
        function fnDateComparePayment()
         {
               hidWEFDate=document.getElementById(ctrlstr+"hid_WEFDate");
               AsOnDate=document.getElementById(ctrlstr+"txtDateFrom");
               hid_validatereturn=document.getElementById(ctrlstr+"hid_validatereturn");
               strerrmsg=""
                if(trimAll(AsOnDate.value)!="" && trimAll(hidWEFDate.value)!="") 
                {
                   if(fnCompareDt(AsOnDate.value,hidWEFDate.value)==2)
                      strerrmsg="As On Date should be greater than or equal to " + hidWEFDate.value + " Payable WEF Date \n";
                     
                }   
               if(strerrmsg!="")
                {
                    alert(strerrmsg);
                    hid_validatereturn.value=0; 
                    return false;
                }
                else 
                {
                  hid_validatereturn.value=1;             
                  return true;
                }
                   
                        
         }
 
