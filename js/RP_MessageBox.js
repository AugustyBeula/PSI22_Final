    var masterctrl="IdeatecTransaction";
    var contentholder="ContentPlaceHolder1";
    var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
    var ctrlBasestrDollar=masterctrl +"$" + contentholder+"$" ;
    var ctrlBasestr=masterctrl +"_" + contentholder+"_"  ;


function fnMessegeBox()
{
    hidMsg=document.getElementById(pageCtrlBaseStr+"hidMsg");
    alert("Unable to open because " + hidMsg.value + " voucher not in current financial year");
}