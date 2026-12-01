// JScript File

var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_";


var txtDtFrom;
var cboStatus;
var txtDtTo;
var hidCurrDt;
var hidFinStartDate;
var hidFinEndDate;
var hidDefaultEndDate;
var cboBalQty;
var cboWoStatus;

function fnElements()
    { 
    txtDtFrom=document.getElementById(pageCtrlBaseStr+"txtDtFrom");
    txtDtTo=document.getElementById(pageCtrlBaseStr+"txtDtTo");
    hidCurrDt=document.getElementById(pageCtrlBaseStr+"hidCurrDt");
    hidFinStartDate=document.getElementById(pageCtrlBaseStr+"hidFinStartDate");
    hidFinEndDate=document.getElementById(pageCtrlBaseStr+"hidFinEndDate");
    hidDefaultEndDate=document.getElementById(pageCtrlBaseStr+"hidDefaultEndDate");
    cboBalQty=document.getElementById(pageCtrlBaseStr+"cboBalQty");
    cboWoStatus=document.getElementById(pageCtrlBaseStr+"cboWoStatus");
    }

function RequestHandlerload()
{
}
function fnGeneral()
{
}

function btnSCW_Click(s, e)
    {
    if(gvwWorkOrderReg.IsCustomizationWindowVisible())
        gvwWorkOrderReg.HideCustomizationWindow();
    else
        gvwWorkOrderReg.ShowCustomizationWindow();
    UpdateButtonText();

    }
    
function grid_CustomizationWindowCloseUp(s, e) 
    {
    UpdateButtonText();
    }
    

function UpdateButtonText() 
    {
    var text = gvwWorkOrderReg.IsCustomizationWindowVisible() ? "Hide" : "Show";
    text += " Customization Window";
    btnSCW.SetText(text);
    }
    
function fnCustomizationWindowClear() {
    
    gvwWorkOrderReg.HideCustomizationWindow();
    UpdateButtonText();
}

    
function fnvalidate()
{
    
    fnElements();
    fnCustomizationWindowClear();
 var strErrMsg="";
 
//       if(fnRestrictSplChars()==false)
//         return false;  
 
 if(trimAll(txtDtFrom.value)=="")
        strErrMsg+="WorkOrder From Date ";
 if(trimAll(txtDtTo.value)=="")
        strErrMsg+="WorkOrder To Date";
        
 if(trimAll(txtDtFrom.value)!="")
    {
        if(fnCompareDt(txtDtFrom.value,hidCurrDt.value)==1)
                strErrMsg+="WorkOrder From Date should be Less than or equal to Current Date\n";
        else
            {
            var strErrdt=fnChkFinDate(txtDtFrom.value,"WorkOrder From");
            if(strErrdt!="1")
            strErrMsg +=strErrdt;
            }        
    }
 if(trimAll(txtDtTo.value)!="")
    {
     if(fnCompareDt(txtDtTo.value,hidCurrDt.value)==1)
                strErrMsg+="WorkOrder To Date should be Less than or equal to Current Date\n";
     else
        {
        var strErrdt=fnChkFinDate(txtDtTo.value,"WorkOrder To");
        if(strErrdt!="1")
        strErrMsg +=strErrdt; 
        }
    }
 if(trimAll(txtDtTo.value)!="" && trimAll(txtDtFrom.value)!="")
   {
    if(fnCompareDt(txtDtFrom.value,txtDtTo.value)==1)
        strErrMsg += "WorkOrder To Date should be Greater than or Equal to WorkOrder From Date\n";
   }
 if(strErrMsg!="")
    {
    alert("Enter Valid Data For :\n"+strErrMsg);
    return false;
    }
 else
    return true;              
}

function fnWkClear()
{
fnElements();
txtDtFrom.value=hidFinStartDate.value;
txtDtTo.value=hidDefaultEndDate.value;
//cboBalQty.value="0";
cboWoStatus.value="-1";
postBackHiddenField(pageCtrlBaseStr+"hidClear");
return true;
}    

