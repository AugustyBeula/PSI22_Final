// JScript File

//function SetHyperLinkTarget(Qty,jobID,jobDetailID)
//{
//if (Qty!=0)
//    {
//        return window.open('RP_FinishedGoodsReceiptsReport.aspx?JobID='+jobID+'&JobDetailID='+jobDetailID);
//    }
//}
var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_";


var cboJobStatus;
var txtDtFrom;
var txtDtTo;
var hidCurrDt;
var hidFinStartDate;
var hidFinEndDate;
var hidDefaultEndDate;

function RequestHandlerload()
{

}

function fnGeneral()
{
}

function fnElements()
{
    cboJobStatus=document.getElementById(pageCtrlBaseStr+"cboJobStatus");
    txtDtFrom=document.getElementById(pageCtrlBaseStr+"txtDtFrom");
    txtDtTo=document.getElementById(pageCtrlBaseStr+"txtDtTo");
    hidCurrDt=document.getElementById(pageCtrlBaseStr+"hidCurrDt");
    hidFinStartDate=document.getElementById(pageCtrlBaseStr+"hidFinStartDate");
    hidFinEndDate=document.getElementById(pageCtrlBaseStr+"hidFinEndDate");
    hidDefaultEndDate=document.getElementById(pageCtrlBaseStr+"hidDefaultEndDate");
}

//function fngetdate()
//{
// txtDtFrom.value=document.getElementById(pageCtrlBaseStr+"txtDtFrom").value;
// txtDtTo.value=document.getElementById(pageCtrlBaseStr+"txtDtTo").value;
//}


function fnvalidate()
{
 fnElements();
// fngetdate();
 var strErrMsg="";
 
//       if(fnRestrictSplChars()==false)
//         return false;  
 
 if(trimAll(txtDtFrom.value)=="")
        strErrMsg+="From Date ";
 if(trimAll(txtDtTo.value)=="")
        strErrMsg+="To Date";
        
 if(trimAll(txtDtFrom.value)!="")
    {
        if(fnCompareDt(txtDtFrom.value,hidCurrDt.value)==1)
                strErrMsg+="From Date should be Less than or equal to Current Date\n";
        else
            {
            var strErrdt=fnChkFinDate(txtDtFrom.value,"From");
            if(strErrdt!="1")
            strErrMsg +=strErrdt;
             }        
    }
 if(trimAll(txtDtTo.value)!="")
    {
     if(fnCompareDt(txtDtTo.value,hidCurrDt.value)==1)
                strErrMsg+="To Date should be Less than or equal to Current Date\n";
     else
        {
        var strErrdt=fnChkFinDate(txtDtTo.value,"To");
        if(strErrdt!="1")
        strErrMsg +=strErrdt; 
        }
    }
 if(trimAll(txtDtTo.value)!="" && trimAll(txtDtFrom.value)!="")
   {
    if(fnCompareDt(txtDtFrom.value,txtDtTo.value)==1)
        strErrMsg += "To Date should be Greater than or Equal to From Date\n";
   }
 if(strErrMsg!="")
    {
    alert("Enter Valid Data For :\n"+strErrMsg);
    return false;
    }
 else
    return true;              
}

function fnClearProductionReport()  
{
fnElements();
txtDtFrom.value=hidFinStartDate.value;
txtDtTo.value=hidDefaultEndDate.value;
} 
function fnClear()
{
fnElements();
txtDtFrom.value=hidFinStartDate.value;
txtDtTo.value=hidDefaultEndDate.value;
cboJobStatus.value="-1";
}   


