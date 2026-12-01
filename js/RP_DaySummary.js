// JScript File

var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var pageCtrlStr=masterctrl +"_" + contentholder+"_";

var cbo_Branch;
var txt_DtFrom;
var txt_DtTo;
var lblDateFrom;
var lblDateTo;
var btnDtTo;

function fnelement()
 {
     cbo_Branch=document.getElementById(pageCtrlStr+"cboBranch");
     lblDateFrom = document.getElementById(pageCtrlStr+"lblDateFrom");
     lblDateTo=document.getElementById(pageCtrlStr+"lblDateTo");     
     txt_DtFrom=document.getElementById(pageCtrlStr+"txtDtFrom");
     txt_DtTo=document.getElementById(pageCtrlStr+"txtDtTo");
     btnDtTo = document.getElementById("btnDtTo");
 }

function fnValidate() 
{
  fnelement();
 
     var strErrMsg;
     var strErrdt;
     strErrMsg="";
     
     /*
     if (cbo_Branch.value=="-1")
       {
            alert("Validation\n" + "Branch must be selected.");
            return false;
       }
     */
    
     if (trimAll(txt_DtFrom.value)=="")
      strErrMsg  = strErrMsg + "From Date \n";

     if (trimAll(txt_DtFrom.value)=="")
        strErrMsg  = strErrMsg + "To Date \n";
        
    if (cbo_Branch.value=="-1")
    {
       if(trimAll(txt_DtFrom.value)!="" && trimAll(txt_DtTo.value)!="" ) 
        if(fnCompareDt(txt_DtFrom.value,txt_DtTo.value)!=0)
            strErrMsg+="From date and To date should be same if Branch is 'All'\n";
    }
  
       if(trimAll(txt_DtFrom.value)!="" && trimAll(txt_DtTo.value)!="" ) 
        if(fnCompareDt(txt_DtFrom.value,txt_DtTo.value)==1)
            strErrMsg+="From date should be less than or equal to To Date\n";
/*                    
        else
        {

            var strErrdt=fnChkFinDate(txt_DtFrom.value,"From");
            if(strErrdt!="1")
                strErrMsg += strErrdt; 
                
            var strErrdt=fnChkFinDate(txt_DtTo.value,"To");
            if(strErrdt!="1")
                strErrMsg +=strErrdt;
        }
  */
     if (strErrMsg!="")
     {
      alert("Enter valid Data for\n" + strErrMsg);
      return false;
     }
      return true;

}
    function fnFormatGrid()
            {
                          
            }
         
     function fnGeneral()
            {
              
            }

    function fnbranch()
    {
     fnelement();
     if (cbo_Branch.value=="-1")
     {
        lblDateFrom.innerHTML = "Date"
        //lblDateTo.style.display ="none";
        //lblDateTo.style.display ="none";
        //txt_DtTo.style.display ="none";
        //btnDtTo.style.display ="none";
        lblDateTo.disabled = true;
        txt_DtTo.disabled=true;
        btnDtTo.disabled =true;
     }
     else
     {
        lblDateFrom.innerHTML = "Date From"
        //lblDateTo.style.display ="table-cell";
        //lblDateTo.style.display ="table-cell";
        //txt_DtTo.style.display ="table-cell";        
        //btnDtTo.style.display ="table-cell";
        lblDateTo.disabled = false;
        txt_DtTo.disabled=false;
        btnDtTo.disabled =false;
     }
    }
    
    function fnDisplayMsg(str)
    {
       document.getElementById(pageCtrlStr+"lblerrmsg").innerHTML = str;
    }