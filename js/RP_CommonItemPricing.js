// JScript File
var strerrmsg;
var transactionctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var ctrlstr=transactionctrl +"_" + contentholder+"_";

var AsOnDate;
var hid_CurrDt;


function RequestHandlerload()
  {
  
  }
function fnGeneral()
  {
  
  } 
  
function fnElements()
  {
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
    if(trimAll(AsOnDate.value)!="" )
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
