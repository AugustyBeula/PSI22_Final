// JScript File

var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var pageCtrlStr=masterctrl +"_" + contentholder+"_";

var cbo_Branch;
var AsOnDate;
var hid_CurrDt;

function fnElements()
{
    cbo_Branch=document.getElementById(pageCtrlStr+"cboBranch");
    AsOnDate=document.getElementById(pageCtrlStr+"txtDateFrom");
    hid_CurrDt=document.getElementById(pageCtrlStr+"hidCurrDt");
}

function fnDtValidate()
{
    fnElements();
    var strErrMsg="";
    if(trimAll(AsOnDate.value)=="")
    {
     strErrMsg = "Date \n";
    }
    if(trimAll(AsOnDate.value)!="" )//&& trimAll(txt_DateTo.value)!="" 
    {
        if(fnCompareDt(AsOnDate.value,hid_CurrDt.value)==1)
            strErrMsg += "Date  should be Less than or equal to Current Date\n";
    } 
    if(strErrMsg !="")
    {
    alert("Enter Valid Data for\n" + strErrMsg);
    return false;
    }
}
