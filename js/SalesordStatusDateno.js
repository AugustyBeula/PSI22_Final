var strerrmsg;
var transactionctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var ctrlstr=transactionctrl +"_" + contentholder+"_";
function fnFromToDateCompare()
{ 
    strerrmsg=""
    var hid_CurrDt=document.getElementById(ctrlstr+"hidCurrDt");
    var txt_Date=document.getElementById(ctrlstr+"txtDateFrom");
    var txt_DateTo=document.getElementById(ctrlstr+"txtDateTo");
    var usrctrlVoucherNoFrm=document.getElementById(ctrlstr+"txtSONoFrom");
    var usrctrlVoucherNoTo=document.getElementById(ctrlstr+"txtSOTo");
    if(trimAll(txt_Date.value)!="" && trimAll(txt_DateTo.value)!="") 
    {
       if(fnCompareDt(txt_Date.value,hid_CurrDt.value)==1)
          strerrmsg="Date From should be Less than or equal to Current Date\n";
       else if(fnCompareDt(txt_DateTo.value,hid_CurrDt.value)==1)
               strerrmsg="Date To should be Less than or equal to Current Date\n";
       else if(fnCompareDt(txt_Date.value,txt_DateTo.value)==1)
               strerrmsg="Date From should be Less than Date To\n";
          
    }  
    if(trimAll(usrctrlVoucherNoFrm.value)!="" && trimAll(usrctrlVoucherNoTo.value)!="") 
    {   
     if (parseInt(usrctrlVoucherNoFrm.value) > parseInt(usrctrlVoucherNoTo.value))
     strerrmsg=("Voucher No From Should be less than Voucher No To");
    }   

    if(strerrmsg!="")
    {
        alert(strerrmsg);
        return false;
    }
    
    return true;
}
