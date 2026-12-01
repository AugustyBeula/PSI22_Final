// JScript File

var strerrmsg;
var transactionctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var ctrlstr=transactionctrl +"_" + contentholder+"_";

var usrctrlMechanic;
var usrctrlMechanicName;
var hidMechanic;
var hidMechanicName;
var txtFromDate;
var txtToDate;
var hidCurrDt;
var InvDateFrom;
var InvDateTo;

function fnElements()
  {
    usrctrlMechanicName=document.getElementById(ctrlstr+"usrctrlMechanic_txtsearch");
    usrctrlMechanic=document.getElementById(ctrlstr+"usrctrlMechanic_id");
    hidMechanicName=document.getElementById(ctrlstr+"hidMechanicName");
    hidMechanic=document.getElementById(ctrlstr+"hidMechanic");
    txtFromDate=document.getElementById(ctrlstr+"txtDtFrom");
    txtToDate=document.getElementById(ctrlstr+"txtDtTo");
    hidCurrDt=document.getElementById(ctrlstr+"hidCurrDt");
    txtInvDateFrom=document.getElementById(ctrlstr+"txtInvDateFrom");
    txtInvDateTo=document.getElementById(ctrlstr+"txtInvDateTo");
  }        

function RequestHandlerload()
  {
  
  }
function fnGeneral()
  {
  
  } 


    function fnExcutiveSelected()
    {
        fnElements();
        var strExecutive =document.getElementById(ctrlstr+"usrctrlMechanic_txtsearch").value;
        var strSplit=strExecutive.split(",")
        var ExecutiveName= strSplit[0];
        document.getElementById(ctrlstr+"usrctrlMechanic_txtsearch").value=ExecutiveName;
        hidMechanic.value=usrctrlMechanic.value;
        hidMechanicName.value=usrctrlMechanicName.value;
    }

   function fnvalidate() 
    {
        fnElements();
        var strErrMsg="";
         if((trimAll(txtFromDate.value)=="") && (trimAll(txtToDate.value)=="") && (trimAll(txtInvDateFrom.value)=="") && (trimAll(txtInvDateTo.value)==""))
              {
               strErrMsg += "Completed Date OR Invoice Date Should be selected\n";
              }
         if((trimAll(txtFromDate.value)!="")&&(trimAll(txtToDate.value)==""))
              {
               strErrMsg += "Completed To Date Should be selected\n";
              }
         if((trimAll(txtFromDate.value)=="")&&(trimAll(txtToDate.value)!=""))
              {
               strErrMsg += "Completed From Date Should be selected\n";
              }
         if((trimAll(txtInvDateFrom.value)!="")&&(trimAll(txtInvDateTo.value)==""))
              {
               strErrMsg += "Invoice To Date Should be selected\n";
              }
         if((trimAll(txtInvDateFrom.value)=="")&&(trimAll(txtInvDateTo.value)!=""))
              {
               strErrMsg += "Invoice From Date Should be selected\n";
              }

       if(trimAll(txtFromDate.value)!="")
        {
            if(fnCompareDt(txtFromDate.value,hidCurrDt.value)==1)
            {
                strErrMsg+="From Date should be Less than or equal to Current Date\n";
            }
           
        }
        
        if(trimAll(txtToDate.value)!="")
        {
            if(fnCompareDt(txtToDate.value,hidCurrDt.value)==1)
            {
                strErrMsg += "To Date should be Less than or equal to Current Date\n";
            }       
        }

        if(trimAll(txtToDate.value)!="" && trimAll(txtFromDate.value)!="")
        {
            if(fnCompareDt(txtFromDate.value,txtToDate.value)==1)
            {
                strErrMsg += "To Date should be Greater than or equal to From Date\n";
            }
        }
        if(strErrMsg!="")
            {
                alert("Enter Valid Data For :\n"+strErrMsg);
                return false;
            }
    }   
    
    function fnCustomerClear()
        {
        fnElements();
        
        if(usrctrlMechanicName.value=="")
        {
            usrctrlMechanic.value="";
            hidMechanicName.value="";
            hidMechanic.value="";
        }
        
//    usrctrlMechanic=document.getElementById(ctrlstr+"usrctrlMechanic_id");
//    hidMechanicName=document.getElementById(ctrlstr+"hidMechanicName");
//    hidMechanic=document.getElementById(ctrlstr+"hidMechanic");
//    
//        if (toNumber(usrctrlMechanic.value) == 0)
//            {
//            usrctrlMechanicName.value="";
//            usrctrlMechanic.value="";
//            
//            hidMechanic.Value="";

//            hidMechanicName.value="";
//            }

        }