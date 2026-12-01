var strerrmsg;
var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var pageCtrlBaseStr1=masterctrl +"_" + contentholder+"_"  ;
var VoucherNoFrm;
var VoucherNoTo;
var hid_CurrDt;

function fnElements10()
{    
     hid_CurrDt=document.getElementById(pageCtrlBaseStr1+"hidCurrDt");
     VoucherNoFrm = document.getElementById(pageCtrlBaseStr1 + "txtVoucherFrom");
     VoucherNoTo = document.getElementById(pageCtrlBaseStr1 + "txtVoucherTo");
     txt_DateTo=document.getElementById(pageCtrlBaseStr1+"txtDateTo"); 
     txt_Date=document.getElementById(pageCtrlBaseStr1+"txtDateFrom"); 
 }  
function fntxtVnoSelected()
{
    fnElements10();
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