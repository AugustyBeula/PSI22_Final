var strerrmsg;
var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var pageCtrlBaseStr1=masterctrl +"_" + contentholder+"_"  ;
var VoucherNoFrm;
var VoucherNoTo;
var hid_CurrDt;
var txt_DueDate;
var txt_DueDateTo;

function fnElements11()
{    
     hid_CurrDt=document.getElementById(pageCtrlBaseStr1+"hidCurrDt");
     VoucherNoFrm = document.getElementById(pageCtrlBaseStr1 + "txtPONoFrom");
     VoucherNoTo = document.getElementById(pageCtrlBaseStr1 + "txtPOTo");
     txt_DateTo=document.getElementById(pageCtrlBaseStr1+"txtDateTo"); 
     txt_Date=document.getElementById(pageCtrlBaseStr1+"txtDateFrom"); 
     txt_DueDate=document.getElementById(pageCtrlBaseStr1+"txtDueFrom");     
     txt_DueDateTo=document.getElementById(pageCtrlBaseStr1+"txtDueTo");
 }  
function fntxtVnoSelected()
{
    fnElements11();
strerrmsg=""
if(trimAll(txt_Date.value)!="" && trimAll(txt_DateTo.value)!="") 
{
if(fnCompareDt(txt_Date.value,hid_CurrDt.value)==1)
strerrmsg +="Date From should be Less than or equal to Current Date\n";
else if(fnCompareDt(txt_DateTo.value,hid_CurrDt.value)==1)
strerrmsg +="Date To should be Less than or equal to Current Date\n";
else if(fnCompareDt(txt_Date.value,txt_DateTo.value)==1)
strerrmsg +="Date From should be less than Date To\n";
}
 
if(trimAll(txt_DueDate.value)!="" && trimAll(txt_DueDateTo.value)!="") 
    {
       if(fnCompareDt(txt_DueDate.value,hid_CurrDt.value)==1)
          strerrmsg="Due Date From should be Less than or equal to Current Date\n";
       else if(fnCompareDt(txt_DueDateTo.value,hid_CurrDt.value)==1)
               strerrmsg="Due Date To should be Less than or equal to Current Date\n";
       else if(fnCompareDt(txt_DueDate.value,txt_DueDateTo.value)==1)
               strerrmsg="Due Date From should be less than Due Date To\n";
          
    }
 
if(trimAll(VoucherNoFrm.value)!="" && trimAll(VoucherNoTo.value)!="") 
{
if (parseInt(VoucherNoFrm.value) > parseInt(VoucherNoTo.value))
     strerrmsg=("Voucher No From Should be less than Voucher No To");
    }   
          
    if(strerrmsg!="")
    {
        alert(strerrmsg);
        return false;
    }
    else
    {
    return true;
}
}