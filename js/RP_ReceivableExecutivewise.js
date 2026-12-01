// JScript File

var strerrmsg;
var transactionctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var ctrlstr=transactionctrl +"_" + contentholder+"_"; 
 
    var hidWEFDate;
    var AsOnDate;
    var hidExecutive;
    var hidExecutiveID;
    var usrctrlExecutive;
    var usrctrlExecutiveID;
    
    var usrctrlCustomer;
    var usrctrlCustomerID;
    var hidCustomer;
    var hidCustomerID;
    var cboBranch;
    var cboExecutiveBranch;
    var hidCurrDt;
    
    function fnGetElements()
    {
        hidExecutive = document.getElementById(ctrlstr+"hidExecutive");
        hidExecutiveID = document.getElementById(ctrlstr+"hidExecutiveID");
        usrctrlExecutive = document.getElementById(ctrlstr+"usrctrlExecutive_txtsearch");
        usrctrlExecutiveID = document.getElementById(ctrlstr+"usrctrlExecutive_id");

        hidCustomer = document.getElementById(ctrlstr+"hidCustomer");
        hidCustomerID = document.getElementById(ctrlstr+"hidCustomerID");
        usrctrlCustomer = document.getElementById(ctrlstr+"usrctrlCustomer_txtsearch");
        usrctrlCustomerID = document.getElementById(ctrlstr+"usrctrlCustomer_id");
        cboBranch = document.getElementById(ctrlstr+"cboBranch");
        cboExecutiveBranch = document.getElementById(ctrlstr+"cboExecutiveBranch");
    }
    
         function fnDateCompare()
         {
               hidWEFDate=document.getElementById(ctrlstr+"hid_WEFDate");
               AsOnDate=document.getElementById(ctrlstr+"txtDateFrom");
               hid_validatereturn=document.getElementById(ctrlstr+"hid_validatereturn");
               hidCurrDt = document.getElementById(ctrlstr+"hidCurrDt");
               strerrmsg=""
                if(trimAll(AsOnDate.value)!="" && trimAll(hidWEFDate.value)!="") 
                {
                   if(fnCompareDt(AsOnDate.value,hidWEFDate.value)==2)
                      strerrmsg="As On Date should be greater than or equal to " + hidWEFDate.value + " Receivable WEF Date \n";
                }   

               if(fnCompareDt(AsOnDate.value,hidCurrDt.value)==1)
                  strerrmsg="As On Date should be Less than or equal to Current Date\n";
                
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
 
    function fnExecutiveSelected1()
    {
        fnGetElements();
        var arrStr = new Array();
        arrStr = usrctrlExecutive.value.split(",");
        usrctrlExecutive.value = arrStr[0];
        hidExecutive.value = usrctrlExecutive.value;
        hidExecutiveID.value = usrctrlExecutiveID.value;
    }
    
    function fnExecutiveChanged1()
    {
         fnGetElements();

          if(trimAll(usrctrlExecutive.value)=="")
          {
              hidExecutive.value = "";
          }
          if(trimAll(usrctrlExecutiveID.value)=="" ||  trimAll(usrctrlExecutiveID.value)=="0")
          {
            hidExecutiveID.value="";
          }
    }
    
    function fnCustomerSelected1()
    {
        fnGetElements();
        hidCustomer.value = usrctrlCustomer.value;
        hidCustomerID.value = usrctrlCustomerID.value;
    }
    
    function ValidateCustomer()
    { 
        fnGetElements();
        txt_Param=document.getElementById(ctrlstr+"usrctrlCustomer_webfnparam");
        if(cboBranch.value =="-1")
        {
           txt_Param.value=",0" ;
           return true;
        }
        txt_Param.value="," + cboBranch.value;
        return true;       
    }
    
    function fnCustomerChanged1()
    {
         fnGetElements();

          if(trimAll(usrctrlCustomer.value)=="")
          {
              hidCustomer.value = "";
          }
          if(trimAll(usrctrlCustomerID.value)=="" ||  trimAll(usrctrlCustomerID.value)=="0")
          {
            hidCustomerID.value="";
          }
    }
    
    function fnExecutiveValidate()
    {
        fnGetElements();
        txt_Param=document.getElementById(ctrlstr+"usrctrlExecutive_webfnparam");
        if(cboExecutiveBranch.value =="-1")
        {
           txt_Param.value=",0" ;
           return true;
        }
        txt_Param.value="," + cboExecutiveBranch.value;
        return true;       
    }
    
    function ExecutiveBRChange()
    {
      fnGetElements();

      hidExecutive.value = "";
      hidExecutiveID.value = "";
      usrctrlExecutive.value = "";
      usrctrlExecutiveID.value = "";
      
      fnCallWS("SearchList",cboExecutiveBranch.value,"fnExecutivesByBR",ReturnExecBr)
    }
    
    function ReturnExecBr(strResult)
    {
        fnGetElements();
        
        if (strResult != "")
        {
            var Executive = new Array();
            Executive = strResult.split("$");

            hidExecutive.value = Executive[0];
            hidExecutiveID.value = Executive[1];
            usrctrlExecutive.value = Executive[0];
            usrctrlExecutiveID.value = Executive[1];
        }
    }
    
    function fnValidate()
    {
        fnGetElements();
        hid_validatereturn=document.getElementById(ctrlstr+"hid_validatereturn");
        hid_validatereturn.value = 1;

        /*
        if(usrctrlExecutive.value=="" || usrctrlExecutiveID.value=="" || usrctrlExecutiveID.value=="0")
        {
            hid_validatereturn.value = 0;
            alert("Enter valid data for Executive");
            return false;
        }
        */
        
       return fnDateCompare();
    }
    
    function TimeOutHandler(result)
    {
        alert("Timeout :" + result);
    }

   function ErrorHandler(result)
    {
        var msg=result.get_exceptionType() + "\r\n";
        msg += result.get_message() + "\r\n";
        msg += result.get_stackTrace();
        alert(msg);
    }
    
    