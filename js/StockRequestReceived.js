// JScript File
var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_";

var hidCurrDt;
var hidFinStartDate;
var hidFinEndDate;
var hidDefaultEndDate;
var txtDtFrom;
var txtDtTo;
var cboRqStatus;
var cboBalQty;


function fnGeneral()
{
}
function RequestHandlerload()
{
}
 
function fnElements()
{
 txtDtFrom=document.getElementById(pageCtrlBaseStr+"txtDtFrom");
 txtDtTo=document.getElementById(pageCtrlBaseStr+"txtDtTo");
 
 hidCurrDt=document.getElementById(pageCtrlBaseStr+"hidCurrDt");
 hidFinStartDate=document.getElementById(pageCtrlBaseStr+"hidFinStartDate");
 hidFinEndDate=document.getElementById(pageCtrlBaseStr+"hidFinEndDate");
 hidDefaultEndDate=document.getElementById(pageCtrlBaseStr+"hidDefaultEndDate");
    
 cboRqStatus=document.getElementById(pageCtrlBaseStr+"cboRqStatus");
 cboBalQty=document.getElementById(pageCtrlBaseStr+"cboBalQty");   
}   
function fnvalidate()
{
 fnElements();
 var strErrMsg="";
 if(trimAll(txtDtFrom.value)=="")
        strErrMsg+="RQ From Date ";
 if(trimAll(txtDtTo.value)=="")
        strErrMsg+="RQ To Date";
        
 if(trimAll(txtDtFrom.value)!="")
    {
        if(fnCompareDt(txtDtFrom.value,hidCurrDt.value)==1)
                strErrMsg+="RQ From Date should be Less than or equal to Current Date\n";
        else
            {
            var strErrdt=fnChkFinDate(txtDtFrom.value,"RQ From");
            if(strErrdt!="1")
            strErrMsg +=strErrdt;
            }        
    }
 if(trimAll(txtDtTo.value)!="")
    {
     if(fnCompareDt(txtDtTo.value,hidCurrDt.value)==1)
                strErrMsg+="RQ To Date should be Less than or equal to Current Date\n";
     else
        {
        var strErrdt=fnChkFinDate(txtDtTo.value,"RQ To");
        if(strErrdt!="1")
        strErrMsg +=strErrdt; 
        }
    }
 if(trimAll(txtDtTo.value)!="" && trimAll(txtDtFrom.value)!="")
   {
    if(fnCompareDt(txtDtFrom.value,txtDtTo.value)==1)
        strErrMsg += "RQ To Date should be Greater than or Equal to RQ From Date\n";
   }
 if(strErrMsg!="")
    {
    alert("Enter Valid Data For :\n"+strErrMsg);
    return false;
    }

    return true;           
}

function fnClear()
    {
    fnElements();
    txtDtFrom.value=hidFinStartDate.value;
    txtDtTo.value=hidDefaultEndDate.value;
    cboRqStatus.value="-1";
    cboBalQty.value="-1";
    postBackHiddenField(pageCtrlBaseStr+"hidClear");

    }