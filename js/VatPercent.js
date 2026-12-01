// JScript File

  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_";
  
  var txtDateFrom;
  var txtDateTo;
function fnElements()
{
  txtDateFrom=document.getElementById(pageCtrlBaseStr+"txtDateFrom");
  txtDateTo=document.getElementById(pageCtrlBaseStr+"txtDateTo");
}
function fnDtValidate() 
{
  fnElements();
 
     var strErrMsg;
     var strErrdt;
     strErrMsg="";
     
 
       if(trimAll(txtDateFrom.value)!="" && trimAll(txtDateTo.value)!="" ) 
        if(fnCompareDt(txtDateFrom.value,txtDateTo.value)==1)
            strErrMsg+="From date should be less than or equal to To Date\n";
        else
        {
            var strErrdt=fnChkFinDate(txtDateFrom.value,"From");
            if(strErrdt!="1")
                strErrMsg += strErrdt; 
                
            var strErrdt=fnChkFinDate(txtDateTo.value,"To");
            if(strErrdt!="1")
                strErrMsg +=strErrdt;
        }
  
     if (strErrMsg!="")
     {
      alert("Validation\n" + strErrMsg);
      return false;
     }
      return true;

}