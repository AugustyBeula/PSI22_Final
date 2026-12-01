// JScript File
var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var pageCtrlStr=masterctrl +"_" + contentholder+"_";

var hidFinStartDate;
var hidFinEndDate;
var txtDate;
var cboBranch;
var hidCostCentreID; 

function fnelement()
{
    txtDate = document.getElementById(pageCtrlStr+"txtDate");
    cboBranch = document.getElementById(pageCtrlStr+"cboBranch");
    hidFinStartDate = document.getElementById(pageCtrlStr+"hidFinStartDate");
    hidFinEndDate = document.getElementById(pageCtrlStr+"hidFinEndDate");
    UsrCtrlCostCentre=document.getElementById(pageCtrlStr+"UsrCtrlCostCentre_txtsearch");
    UsrCtrlCostCentreID=document.getElementById(pageCtrlStr+"UsrCtrlCostCentre_id");
    hidCostCentreID=document.getElementById(pageCtrlStr+"hidCostCentreID");
    hidCostCentre = document.getElementById(pageCtrlStr+"hidCostCentre");
    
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
    
    if (UsrCtrlCostCentre.value =="" || UsrCtrlCostCentreID.value =="")
    {
        hidCostCentre.value = UsrCtrlCostCentre.value;
        hidCostCentreID.value=UsrCtrlCostCentreID.value;
        alert("Select CostCentre details\n");
        return false;
    }
        
    if(fnCompareDt(txtDate.value,hidFinStartDate.value)==2 || fnCompareDt(txtDate.value,hidFinEndDate.value)==1)
    {
         alert("Date is Outside the Acceptable Range. Should be Between " + hidFinStartDate.value + " and " + hidFinEndDate.value);
         return false;
    }
    
    return true;
}


//function fnCostCentrechange()
//{
//    fnelement();
//    
//    if (UsrCtrlCostCentreID.value =="")
//    {
//        hidCostCentreID.value="";
//        hidCostCentre.value="";
//    }
//}

function fnCostCentreselected()
{
    fnelement();
    if (UsrCtrlCostCentreID.value !="")
    {
        hidCostCentre.value = UsrCtrlCostCentre.value;
        hidCostCentreID.value=UsrCtrlCostCentreID.value;
    }
    else
    {
        hidCostCentreID.value="";
        hidCostCentre.value="";
////        txtCostCentre.value = UsrCtrlCostCentre.value;
////        txtCostCentreID.value = UsrCtrlCostCentreID.value;
    }
}