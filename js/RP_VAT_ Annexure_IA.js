// JScript File

var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var pageCtrlStr=masterctrl +"_" + contentholder+"_";

var hidFromDate;
var hidToDate;
var txt_DtFrom;
var txt_DtTo;

function fnelement()
{
    hidFromDate =document.getElementById(pageCtrlStr+"hidFromDate");
    hidToDate =document.getElementById(pageCtrlStr+"hidToDate");  
    txt_DtFrom=document.getElementById(pageCtrlStr+"txtDateFrom");
    txt_DtTo=document.getElementById(pageCtrlStr+"txtDateTo");
}
function btnSearch_Click()
{
  var strErrMsg;
  var strErrdt;
  strErrMsg="";
  fnelement();
  hidFromDate.value=txt_DtFrom.value;
  hidToDate.value=txt_DtTo.value;
     
   if (trimAll(txt_DtFrom.value)=="")
    strErrMsg  = strErrMsg + "From Date \n";

   if (trimAll(txt_DtFrom.value)=="")
    strErrMsg  = strErrMsg + "To Date \n";

   if(trimAll(txt_DtFrom.value)!="" && trimAll(txt_DtTo.value)!="" ) 
    if(fnCompareDt(txt_DtFrom.value,txt_DtTo.value)==1)
        strErrMsg+="From date should be less than or equal to To Date\n";
    else
    {
        var strErrdt=fnChkFinDate(txt_DtFrom.value,"From");
        if(strErrdt!="1")
            strErrMsg += strErrdt; 
            
        var strErrdt=fnChkFinDate(txt_DtTo.value,"To");
        if(strErrdt!="1")
            strErrMsg +=strErrdt;
    }
    
      
  if (strErrMsg!="")
  {
    alert("Enter valid data for\n" + strErrMsg);
    return false;
  }
  
  return true;
}


