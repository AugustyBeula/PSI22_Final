// JScript File
var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var pageCtrlStr=masterctrl +"_" + contentholder+"_";

var hidFinStartDate;
var hidFinEndDate;
var txtDate;
var cboBranch;
var ChkBranchwise;
 
function fnelement()
{
    txtDate = document.getElementById(pageCtrlStr+"txtDate");
    cboBranch = document.getElementById(pageCtrlStr+"cboBranch");
    ChkBranchwise = document.getElementById(pageCtrlStr+"ChkBranchwise");
    hidFinStartDate = document.getElementById(pageCtrlStr+"hidFinStartDate");
    hidFinEndDate = document.getElementById(pageCtrlStr+"hidFinEndDate");
}

function fnFormatGrid()
{

}
function fnGeneral()
{

}

function fnValidate()
{
    fnelement();
    
    if(fnCompareDt(txtDate.value,hidFinStartDate.value)==2 || fnCompareDt(txtDate.value,hidFinEndDate.value)==1)
    {
         alert("Date is Outside the Acceptable Range. Should be Between " + hidFinStartDate.value + " and " + hidFinEndDate.value);
         return false;
    }
    
    return true;
}

function fnChkBranchwiseChanged()
{
   fnelement();
   if(ChkBranchwise.checked)
    {
        cboBranch.value = -1;
        cboBranch.disabled = true;
    }
    else
        cboBranch.disabled = false;
}